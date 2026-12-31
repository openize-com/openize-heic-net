/*
 * Openize.HEIC 
 * Copyright (c) 2024-2026 Openize Pty Ltd. 
 *
 * This file is part of Openize.HEIC.
 *
 * Openize.HEIC is available under Openize license, which is
 * available along with Openize.HEIC sources.
 */

using Openize.Heic.Decoder.IO;

namespace Openize.Heic.Decoder
{
    internal class scaling_list_data
    {
        // Table 7-3 – Specification of sizeId
        //
        // sizeId   Size of quantization matrix
        // 0        4x4
        // 1        8x8
        // 2        16x16
        // 3        32x32

        // Table 7-4 – Specification of matrixId according to sizeId, prediction mode and colour component 
        //
        // sizeId       CuPredMode   cIdx   matrixId
        // 0, 1, 2, 3   MODE_INTRA  0 (Y)   0
        // 0, 1, 2, 3   MODE_INTRA  1 (Cb)  1
        // 0, 1, 2, 3   MODE_INTRA  2 (Cr)  2
        // 0, 1, 2, 3   MODE_INTER  0 (Y)   3
        // 0, 1, 2, 3   MODE_INTER  1 (Cb)  4
        // 0, 1, 2, 3   MODE_INTER  2 (Cr)  5

        // Table 7-5 – Specification of default values of ScalingList[0][matrixId][i] with i = 0..15
        static readonly int[] scaling_list_4x4 = {
            16,16,16,16,
            16,16,16,16,
            16,16,16,16,
            16,16,16,16
        };

        // Table 7-6 – Specification of default values of ScalingList[1..3][matrixId][i] with i = 0..63 and matrixId = 0..2
        static readonly int[] scaling_list_8x8_intra = {
            16,16,16,16,16,16,16,16,
            16,16,17,16,17,16,17,18,
            17,18,18,17,18,21,19,20,
            21,20,19,21,24,22,22,24,
            24,22,22,24,25,25,27,30,
            27,25,25,29,31,35,35,31,
            29,36,41,44,41,36,47,54,
            54,47,65,70,65,88,88,115
        };

        // Table 7-6 – Specification of default values of ScalingList[1..3][matrixId][i] with i = 0..63 and matrixId = 3..5
        static readonly int[] scaling_list_8x8_inter = {
            16,16,16,16,16,16,16,16,
            16,16,17,17,17,17,17,18,
            18,18,18,18,18,20,20,20,
            20,20,20,20,24,24,24,24,
            24,24,24,24,25,25,25,25,
            25,25,25,28,28,28,28,28,
            28,33,33,33,33,33,41,41,
            41,41,54,54,54,71,71,91
        };

        private readonly int[][] scaling_list_dc_coef;

        private readonly int[,][] scaling_list;
        internal int[][][,] ScalingFactor { get; private set; }
        private long scalingFactorChromaArrayType = -1;
        private readonly object _locker = new object();

        internal static readonly scaling_list_data DEFAULT = new scaling_list_data();
        
        public scaling_list_data(BitStreamWithNalSupport stream)
        {
            scaling_list_dc_coef = new int[2][];
            scaling_list = new int[4, 6][];

            for (int sizeId = 0; sizeId < 4; sizeId++)
            {
                if (sizeId > 1)
                    scaling_list_dc_coef[sizeId - 2] = new int[6];

                for (int matrixId = 0; matrixId < 6; matrixId += (sizeId == 3 ? 3 : 1))
                {
                    bool scaling_list_pred_mode_flag = stream.ReadFlag();
                    if (!scaling_list_pred_mode_flag) 
                    {
                        int scaling_list_pred_matrix_id_delta = (int)stream.ReadUev();
                        if (scaling_list_pred_matrix_id_delta == 0)
                        {
                            setDefault(sizeId, matrixId);
                        }
                        else
                        {
                            int refMatrixId = matrixId - scaling_list_pred_matrix_id_delta * (sizeId == 3 ? 3 : 1);
                            scaling_list[sizeId, matrixId] = (int[])scaling_list[sizeId, refMatrixId].Clone();
                            if (sizeId > 1)
                                scaling_list_dc_coef[sizeId - 2][matrixId] = scaling_list_dc_coef[sizeId - 2][refMatrixId];
                        }
                    }
                    else
                    {
                        int nextCoef = 8;
                        int coefNum = 1 << (4 + (sizeId << 1));
                        coefNum = coefNum < 64 ? coefNum : 64;
                        scaling_list[sizeId, matrixId] = new int[coefNum];

                        if (sizeId > 1)
                        {
                            scaling_list_dc_coef[sizeId-2][matrixId] = stream.ReadSev() + 8;
                            nextCoef = (int)scaling_list_dc_coef[sizeId-2][matrixId];
                        }

                        for (int i = 0; i < coefNum; i++)
                        {
                            int scaling_list_delta_coef = stream.ReadSev();
                            nextCoef = (nextCoef + scaling_list_delta_coef + 256) % 256;
                            scaling_list[sizeId, matrixId][i] = (byte)nextCoef;
                        }
                    }
                }
            }
        }

        private scaling_list_data()
        {
            scaling_list_dc_coef = new int[2][];
            scaling_list = new int[4, 6][];

            for (int sizeId = 2; sizeId < 4; sizeId++)
                scaling_list_dc_coef[sizeId - 2] = new int[6];

            for (int sizeId = 0; sizeId < 4; sizeId++)
                for (int matrixId = 0; matrixId < 6; matrixId++)
                    setDefault(sizeId, matrixId);
        }

        private void setDefault(int sizeId, int matrixId)
        {
            if (sizeId == 0)
            {
                scaling_list[sizeId, matrixId] = (int[])scaling_list_4x4.Clone();
            }
            else
            {
                scaling_list[sizeId, matrixId] = (int[])(matrixId < 3 ? scaling_list_8x8_intra : scaling_list_8x8_inter).Clone();
            }

            if (sizeId > 1)
                scaling_list_dc_coef[sizeId - 2][matrixId] = 16;
        }

        internal int[][][,] GetScalingFactor(seq_parameter_set_rbsp sps)
        {
            lock (_locker)
            {
                if (ScalingFactor != null && scalingFactorChromaArrayType == sps.ChromaArrayType)
                    return ScalingFactor;

                int x = 0, y = 0;

                int[][][,] factor = new int[4][][,];

                for (int i = 0; i < 4; i++)
                    factor[i] = new int[6][,];

                for (int matrixId = 0; matrixId < 6; matrixId++)
                {
                    factor[0][matrixId] = new int[4, 4];   // sizeId = 0
                    factor[1][matrixId] = new int[8, 8];   // sizeId = 1
                    factor[2][matrixId] = new int[16, 16]; // sizeId = 2
                    factor[3][matrixId] = new int[32, 32]; // sizeId = 3

                    bool chromaType3 = matrixId == 0 || matrixId == 3;

                    for (int i = 0; i < 16; i++)
                    {
                        x = Scans.ScanOrder[2][0][i][0];
                        y = Scans.ScanOrder[2][0][i][1];
                        factor[0][matrixId][x, y] = scaling_list[0, matrixId][i];
                    }

                    for (int i = 0; i < 64; i++)
                    {
                        x = Scans.ScanOrder[3][0][i][0];
                        y = Scans.ScanOrder[3][0][i][1];

                        factor[1][matrixId][x, y] = scaling_list[1, matrixId][i];

                        for (int j = 0; j < 2; j++)
                            for (int k = 0; k < 2; k++)
                                factor[2][matrixId][x * 2 + k, y * 2 + j] = scaling_list[2, matrixId][i];

                        for (int j = 0; j < 4; j++)
                            for (int k = 0; k < 4; k++)
                                factor[3][matrixId][x * 4 + k, y * 4 + j] = scaling_list[chromaType3 ? 3 : 2, matrixId][i];
                    }

                    factor[2][matrixId][0, 0] = scaling_list_dc_coef[0][matrixId];
                    factor[3][matrixId][0, 0] = scaling_list_dc_coef[chromaType3 ? 1 : 0][matrixId];
                }

                ScalingFactor = factor;
                scalingFactorChromaArrayType = sps.ChromaArrayType;

                return factor;
            }
        }
    }
}
