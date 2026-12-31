# Openize.IsoBmff.FileTypeBox

This box identifies the specifications to which this file complies.

## Properties

Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**major_brand** | **uint** | A brand identifier. Each brand is a printable four-character code, registered with ISO, that identifies a precise specification. | 
**minor_version** | **uint** | An informative integer for the minor version of the major brand. Each brand is a printable four-character code, registered with ISO, that identifies a precise specification. | 
**compatible_brands** | **uint[]** | A list of compatible brands. Each brand is a printable four-character code, registered with ISO, that identifies a precise specification. | 

## Constructors

Name | Description | Parameters
------------ | ------------- | ------------- 
**FileTypeBox** | Create the box object from the bitstream and box size. | BitStreamReader <b>stream</b> - File stream.<br />ulong <b>size</b> - Box size in bytes.

## Methods

Name | Type | Description | Parameters
------------ | ------------- | ------------- | -------------
**IsBrandSupported** | **bool** | Checks if specified brand is supported. | uint <b>brand</b> - The specified brand.

[[Back to API_README]](API_README.md)
