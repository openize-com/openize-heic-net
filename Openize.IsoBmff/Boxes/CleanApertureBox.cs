/*
 * Openize.IsoBmff
 * Copyright (c) 2024-2026 Openize Pty Ltd. 
 *
 * This file is part of Openize.IsoBmff.
 *
 * Openize.IsoBmff is available under MIT license, which is
 * available along with Openize.IsoBmff sources.
 */

using Openize.IsoBmff.IO;

namespace Openize.IsoBmff
{
    /// <summary>
    /// The clean aperture transformative item property defines a cropping transformation of the input image.
    /// </summary>
    public class CleanApertureBox : Box
    {
        /// <summary>
        /// Gets the exact clean aperture width, in counted pixels, of the image.
        /// </summary>
        public Rational Width { get; }

        /// <summary>
        /// Gets the exact clean aperture height, in counted pixels, of the image.
        /// </summary>
        public Rational Height { get; }

        /// <summary>
        /// Gets the horizontal offset of the clean aperture center relative to the base image center. Typically 0.
        /// </summary>
        public Rational HorizontalOffset { get; }

        /// <summary>
        /// Gets the vertical offset of the clean aperture center relative to the base image center. Typically 0.
        /// </summary>
        public Rational VerticalOffset { get; }

        /// <summary>
        /// Text summary of the box.
        /// </summary>
        public new string ToString => $"{type} size: {size}";

        /// <summary>
        /// Create the box object from the bitstream and box size.
        /// </summary>
        /// <param name="stream">File stream.</param>
        /// <param name="size">Box size in bytes.</param>
        public CleanApertureBox(BitStreamReader stream, ulong size) : base(BoxType.clap, size)
        {
            Width = new Rational((uint)stream.Read(32), (uint)stream.Read(32));
            Height = new Rational((uint)stream.Read(32), (uint)stream.Read(32));
            HorizontalOffset = new Rational(stream.Read(32), (uint)stream.Read(32));
            VerticalOffset = new Rational(stream.Read(32), (uint)stream.Read(32));
        }
    }
}
