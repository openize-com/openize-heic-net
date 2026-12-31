/*
 * Openize.IsoBmff
 * Copyright (c) 2024-2026 Openize Pty Ltd. 
 *
 * This file is part of Openize.IsoBmff.
 *
 * Openize.IsoBmff is available under MIT license, which is
 * available along with Openize.IsoBmff sources.
 */

using System;

namespace Openize.IsoBmff
{
    /// <summary>
    /// Represents a rational number as a fraction of a numerator over a denominator.
    /// </summary>
    public readonly struct Rational : IEquatable<Rational>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Rational"/> struct.
        /// </summary>
        /// <param name="numerator">The numerator of the fraction.</param>
        /// <param name="denominator">The denominator of the fraction.</param>
        public Rational(long numerator, long denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
        }

        /// <summary>
        /// Gets the numerator of the rational number.
        /// </summary>
        public long Numerator { get; }

        /// <summary>
        /// Gets the denominator of the rational number.
        /// </summary>
        public long Denominator { get; }
        
        /// <summary>
        /// Gets a value indicating whether the denominator is non-zero.
        /// </summary>
        public bool IsValidDenominator => Denominator != 0;

        /// <summary>
        /// Converts the rational number to a <see cref="double"/> value.
        /// </summary>
        /// <returns>The result of dividing <see cref="Numerator"/> by <see cref="Denominator"/>.</returns>
        /// <exception cref="DivideByZeroException">Thrown when <see cref="Denominator"/> is zero.</exception>
        public double ToDouble()
        {
            if (Denominator == 0)
                throw new DivideByZeroException("Denominator cannot be zero.");

            return (double)Numerator / Denominator;
        }

        /// <summary>
        /// Converts the rational number to a <see cref="decimal"/> value.
        /// </summary>
        /// <returns>The result of dividing <see cref="Numerator"/> by <see cref="Denominator"/>.</returns>
        /// <exception cref="DivideByZeroException">Thrown when <see cref="Denominator"/> is zero.</exception>
        public decimal ToDecimal()
        {
            if (Denominator == 0)
                throw new DivideByZeroException("Denominator cannot be zero.");

            return (decimal)Numerator / Denominator;
        }

        /// <summary>
        /// Determines whether the current instance is equal to another <see cref="Rational"/> value.
        /// </summary>
        /// <param name="other">The other rational number to compare with.</param>
        /// <returns><c>true</c> if both numerators and denominators match; otherwise, <c>false</c>.</returns>
        public bool Equals(Rational other) =>
            Numerator == other.Numerator && Denominator == other.Denominator;

        /// <summary>
        /// Determines whether the current instance is equal to the specified object.
        /// </summary>
        /// <param name="obj">The object to compare with the current instance.</param>
        /// <returns><c>true</c> if <paramref name="obj"/> is a <see cref="Rational"/> and equals this instance; otherwise, <c>false</c>.</returns>
        public override bool Equals(object obj) =>
            obj is Rational other && Equals(other);

        /// <summary>
        /// Returns the hash code for this instance.
        /// </summary>
        /// <returns>A hash code computed from the numerator and denominator.</returns>
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + Numerator.GetHashCode();
                hash = hash * 31 + Denominator.GetHashCode();
                return hash;
            }
        }

        /// <summary>
        /// Returns the string representation of the fraction in <c>Numerator/Denominator</c> format.
        /// </summary>
        /// <returns>A string in the form <c>N/D</c>.</returns>
        public override string ToString() =>
            Numerator + "/" + Denominator;

        /// <summary>
        /// Determines whether two <see cref="Rational"/> values are equal.
        /// </summary>
        public static bool operator ==(Rational left, Rational right) => left.Equals(right);

        /// <summary>
        /// Determines whether two <see cref="Rational"/> values are not equal.
        /// </summary>
        public static bool operator !=(Rational left, Rational right) => !left.Equals(right);
    }
}
