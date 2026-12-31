# Openize.Heic.Decoder.Rectangle

Stores a set of four integers that represent the location and sizes of a rectangle.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**X** | **int** | Gets or sets the x-coordinate of the upper-left corner of the rectangular region. | 
**Y** | **int** | Gets or sets the y-coordinate of the upper-left corner of the rectangular region. | 
**Width** | **int** | Gets or sets the width of the rectangular region. | 
**Height** | **int** | Gets or sets the height of the rectangular region. | 

## Static Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**IsEmpty** | **bool** | Returns true if all the numeric properties of this Rectangle have values of zero. | 

## Static Methods

Name | Type | Description | Parameters
------------ | ------------- | ------------- | -------------
**FromLTRB** | **Rectangle** | Creates a new Rectangle with the specified location and size. | int <b>left</b> - The x-coordinate of the left edge of the rectangle.<br />int <b>top</b> - The y-coordinate of the top edge of the rectangle.<br />int <b>right</b> - The x-coordinate of the right edge of the rectangle.<br />int <b>bottom</b> - The y-coordinate of the bottom edge of the rectangle.

## Delegates

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------

## Constructors

Name | Description | Parameters
------------ | ------------- | ------------- 
**Rectangle** | Initializes a new instance of the Rectangle with the specified location and size. | int <b>x</b> - The x-coordinate of the upper-left corner of the rectangle.<br />int <b>y</b> - The y-coordinate of the upper-left corner of the rectangle.<br />int <b>width</b> - The width of the rectangle.<br />int <b>height</b> - The height of the rectangle.

## Operators

Name | Type | Description | Parameters
------------ | ------------- | ------------- | -------------
**==** | **bool** | Tests whether two Rectangle objects have equal location and size. | Rectangle <b>left</b> - The first rectangle.<br />Rectangle <b>right</b> - The second rectangle.
**!=** | **bool** | Tests whether two Rectangle objects differ in location or size. | Rectangle <b>left</b> - The first rectangle.<br />Rectangle <b>right</b> - The second rectangle.

## Methods

Name | Type | Description | Parameters
------------ | ------------- | ------------- | -------------
**Equals** | **bool** | Tests whether the current Rectangle is equal to another Rectangle. | object <b>obj</b> - The object to compare.<br />Rectangle <b>other</b> - The rectangle to compare.
**GetHashCode** | **int** | Returns the hash code for this Rectangle. | 
**ToString** | **string** | Converts the attributes of this Rectangle to a human readable string. | 

[[Back to API_README]](API_README.md)
