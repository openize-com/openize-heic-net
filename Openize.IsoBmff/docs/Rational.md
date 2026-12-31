# Openize.IsoBmff.Rational

Represents a rational number as a fraction of a numerator over a denominator.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**Numerator** | **long** | Gets the numerator of the rational number. | 
**Denominator** | **long** | Gets the denominator of the rational number. | 
**IsValidDenominator** | **bool** | Gets a value indicating whether the denominator is non-zero. | 

## Constructors

Name | Description | Parameters
------------ | ------------- | ------------- 
**Rational** | Initializes a new instance of the Rational struct. | long <b>numerator</b> - The numerator of the fraction.<br />long <b>denominator</b> - The denominator of the fraction.

## Operators

Name | Type | Description | Parameters
------------ | ------------- | ------------- | -------------
**==** | **bool** | Determines whether two Rational values are equal. | Rational <b>left</b> - The first rational number.<br />Rational <b>right</b> - The second rational number.
**!=** | **bool** | Determines whether two Rational values are not equal. | Rational <b>left</b> - The first rational number.<br />Rational <b>right</b> - The second rational number.

## Methods

Name | Type | Description | Parameters
------------ | ------------- | ------------- | -------------
**Equals** | **bool** | Determines whether the current instance is equal to another Rational value. | object <b>obj</b> - The object to compare.<br />Rational <b>other</b> - The rational number to compare with.
**GetHashCode** | **int** | Returns the hash code for this instance. | 
**ToDouble** | **double** | Converts the rational number to a double value. | 
**ToDecimal** | **decimal** | Converts the rational number to a decimal value. | 
**ToString** | **string** | Returns the string representation of the fraction in Numerator/Denominator format. | 

[[Back to API_README]](API_README.md)
