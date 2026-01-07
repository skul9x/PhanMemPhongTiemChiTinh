using System;

namespace Leadtools
{
	/// <summary>Used as a value for the <see cref="P:Leadtools.RasterException.Code">RasterException.Code</see> property. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x0200023C RID: 572
	public enum RasterExceptionCode
	{
		/// <summary>
		///       Internal error
		///       </summary>
		// Token: 0x0400068D RID: 1677
		Internal = -74,
		/// <summary>
		///       An unspecified exception occurred - could be memory access violations
		///       </summary>
		// Token: 0x0400068E RID: 1678
		Exception = -149,
		// Token: 0x0400068F RID: 1679
		SvgFileNotFlat = -783,
		// Token: 0x04000690 RID: 1680
		SvgAttributeNotFound,
		// Token: 0x04000691 RID: 1681
		SvgInvalidStringComma,
		// Token: 0x04000692 RID: 1682
		SvgInvalidCoordinatesNumber,
		// Token: 0x04000693 RID: 1683
		SvgDuplicatedID,
		// Token: 0x04000694 RID: 1684
		SvgMissingRequiredAttribute,
		// Token: 0x04000695 RID: 1685
		SvgBadCssProperty,
		// Token: 0x04000696 RID: 1686
		SvgInvalidAttributeValue,
		// Token: 0x04000697 RID: 1687
		SvgInvalidAttribute,
		// Token: 0x04000698 RID: 1688
		SvgDuplicatedAttribute,
		// Token: 0x04000699 RID: 1689
		SvgInvalidElement,
		// Token: 0x0400069A RID: 1690
		SvgRootNotFound = -771,
		// Token: 0x0400069B RID: 1691
		SvgFileSizeRead,
		/// <summary>
		///       The sepcified action is already added to the Image Viewer Cell
		///       </summary>
		// Token: 0x0400069C RID: 1692
		MedicalViewerActionAlreadyAdded = -1539,
		/// <summary>
		///       The sepcified action is not added to the Image Viewer Cell
		///       </summary>
		// Token: 0x0400069D RID: 1693
		MedicalViewerActionNotAdded,
		/// <summary>
		///       Preprocessing engine could not open choice file. Call LEAD
		///       </summary>
		// Token: 0x0400069E RID: 1694
		PreProcessCantOpenChoiceFile = -1534,
		/// <summary>
		///       Preprocessing engine error while reading edges from file. Call LEAD
		///       </summary>
		// Token: 0x0400069F RID: 1695
		PreProcessReadingEdgesFile,
		/// <summary>
		///       Preprocessing engine error reading template file. Call LEAD
		///       </summary>
		// Token: 0x040006A0 RID: 1696
		PreProcessReadingTemplateFile,
		/// <summary>
		///       Preprocessing engine bad reject mode. Call LEAD
		///       </summary>
		// Token: 0x040006A1 RID: 1697
		PreProcessBadRejectMode,
		/// <summary>
		///       Preprocessing engine bad OK mode. Call LEAD
		///       </summary>
		// Token: 0x040006A2 RID: 1698
		PreProcessBadOkMode,
		/// <summary>
		///       Preprocessing engine invalid Unicode character set. Call LEAD
		///       </summary>
		// Token: 0x040006A3 RID: 1699
		PreProcessInvalidUnicodeCharset,
		/// <summary>
		///       Preprocessing engine illegal ambiguity specification. Call LEAD
		///       </summary>
		// Token: 0x040006A4 RID: 1700
		PreProcessIllegalAmbiguitySpecification,
		/// <summary>
		///       Preprocessing engine heap size exceeded. Call LEAD
		///       </summary>
		// Token: 0x040006A5 RID: 1701
		PreProcessHeapFull,
		/// <summary>
		///       Preprocessing engine illegal number of features in set. Call LEAD
		///       </summary>
		// Token: 0x040006A6 RID: 1702
		PreProcessIllegalNumFeatures,
		/// <summary>
		///       Preprocessing engine illegal feature parameter spec. Call LEAD
		///       </summary>
		// Token: 0x040006A7 RID: 1703
		PreProcessIllegalFeatureParam,
		/// <summary>
		///       Preprocessing engine illegal short name for a feature. Call LEAD
		///       </summary>
		// Token: 0x040006A8 RID: 1704
		PreProcessIllegalShortName,
		/// <summary>
		///       Preprocessing engine illegal number of feature sets. Call LEAD
		///       </summary>
		// Token: 0x040006A9 RID: 1705
		PreProcessIllegalNumSets,
		/// <summary>
		///       Preprocessing engine illegal float specification. Call LEAD
		///       </summary>
		// Token: 0x040006AA RID: 1706
		PreProcessIllegalFloat,
		/// <summary>
		///       Preprocessing engine illegal prototype style specification. Call LEAD
		///       </summary>
		// Token: 0x040006AB RID: 1707
		PreProcessIllegalStyleSpec,
		/// <summary>
		///       Preprocessing engine illegal significance specification. Call LEAD
		///       </summary>
		// Token: 0x040006AC RID: 1708
		PreProcessIllegalSignificanceSpec,
		/// <summary>
		///       Preprocessing engine illegal prototype distribution. Call LEAD
		///       </summary>
		// Token: 0x040006AD RID: 1709
		PreProcessIllegalDistribution,
		/// <summary>
		///       Preprocessing engine illegal prototype variance. Call LEAD
		///       </summary>
		// Token: 0x040006AE RID: 1710
		PreProcessIllegalVarianceSpec,
		/// <summary>
		///       Preprocessing engine illegal prototype mean. Call LEAD
		///       </summary>
		// Token: 0x040006AF RID: 1711
		PreProcessIllegalMeadnSpec,
		/// <summary>
		///       Preprocessing engine illegal sample count. Call LEAD
		///       </summary>
		// Token: 0x040006B0 RID: 1712
		PreProcessIllegalSampleCount,
		/// <summary>
		///       Preprocessing engine illegal min or max specification. Call LEAD
		///       </summary>
		// Token: 0x040006B1 RID: 1713
		PreProcessIllegalMinMaxSpec,
		/// <summary>
		///       Preprocessing engine illegal essential/non-essential specification. Call LEAD
		///       </summary>
		// Token: 0x040006B2 RID: 1714
		PreProcessIllegalEssentialSpec,
		/// <summary>
		///       Preprocessing engine illegal circular/linear specification. Call LEAD
		///       </summary>
		// Token: 0x040006B3 RID: 1715
		PreProcessIllegalCircularSpec,
		/// <summary>
		///       Preprocessing engine illegal sample size. Call LEAD
		///       </summary>
		// Token: 0x040006B4 RID: 1716
		PreProcessIllegalSampleSize,
		/// <summary>
		///       Preprocessing engine illegal sum of chain codes. Call LEAD
		///       </summary>
		// Token: 0x040006B5 RID: 1717
		PreProcessCodesIllegalsum,
		/// <summary>
		///       Preprocessing engine unmatched block right remaining. Call LEAD
		///       </summary>
		// Token: 0x040006B6 RID: 1718
		PreProcessUnmatchedBlockRightRemaining,
		/// <summary>
		///       Preprocessing engine unmatched block left. Call LEAD
		///       </summary>
		// Token: 0x040006B7 RID: 1719
		PreProcessUnmatchedBlockLeft,
		/// <summary>
		///       Preprocessing engine unmatched block right. Call LEAD
		///       </summary>
		// Token: 0x040006B8 RID: 1720
		PreProcessUnmatchedBlockRight,
		/// <summary>
		///       Preprocessing engine cannot find point band. Call LEAD
		///       </summary>
		// Token: 0x040006B9 RID: 1721
		PreProcessCantFindPointBand,
		/// <summary>
		///       Preprocessing engine word does not have blobs of that type. Call LEAD
		///       </summary>
		// Token: 0x040006BA RID: 1722
		PreProcessWrongWord,
		/// <summary>
		///       Preprocessing engine attempted to scale an edge steps format word. Call LEAD
		///       </summary>
		// Token: 0x040006BB RID: 1723
		PreProcessCantScaleEdgeSteps,
		/// <summary>
		///       Preprocessing engine initialization error or no appropriate license. Call LEAD
		///       </summary>
		// Token: 0x040006BC RID: 1724
		PreProcessInit,
		/// <summary>
		///       Preprocessing engine is in bad state. Call LEAD
		///       </summary>
		// Token: 0x040006BD RID: 1725
		PreProcessBadState,
		// Token: 0x040006BE RID: 1726
		PdfBadInterpageLinks = -1599,
		/// <summary>
		///       PDF Error - Either the files required for initializing the PDF engine were not found or they were found but incorrect
		///       </summary>
		// Token: 0x040006BF RID: 1727
		PdfBadInitializationFiles = -729,
		/// <summary>
		///       PDF Error - File is corrupted
		///       </summary>
		// Token: 0x040006C0 RID: 1728
		PdfBadContent,
		/// <summary>
		///       PDF Error - Cannot insert, delete, append or replace pages
		///       </summary>
		// Token: 0x040006C1 RID: 1729
		PdfCannotEditFile,
		/// <summary>
		///       PDF Error - Could not find Fonts directory
		///       </summary>
		// Token: 0x040006C2 RID: 1730
		PdfFontsDirectoryNotFound,
		/// <summary>
		///       PDF Error - Invalid Document Structuring comments (Ps and EPS)
		///       </summary>
		// Token: 0x040006C3 RID: 1731
		PdfInvDocStructuringComments,
		/// <summary>
		///       PDF Error - JPEG support is required for this operation
		///       </summary>
		// Token: 0x040006C4 RID: 1732
		PdfJpegNotEnabled,
		/// <summary>
		///       PDF Error - FAX support is required for this operation
		///       </summary>
		// Token: 0x040006C5 RID: 1733
		PdfFaxNotEnabled,
		/// <summary>
		///       PDF Error - Invalid password specified
		///       </summary>
		// Token: 0x040006C6 RID: 1734
		PdfInvalidPassword,
		/// <summary>
		///       PDF Error - The file is encrypted and password is not supplied
		///       </summary>
		// Token: 0x040006C7 RID: 1735
		PdfFileEncrypted,
		/// <summary>
		///       Color Conversion - An error has occured while decoding the profile
		///       </summary>
		// Token: 0x040006C8 RID: 1736
		DecodingProfile = -813,
		/// <summary>
		///       Color Conversion - The ICC profile was invalid
		///       </summary>
		// Token: 0x040006C9 RID: 1737
		CorruptProfile = -817,
		/// <summary>
		///       Color Conversion - The ICC profile was not found
		///       </summary>
		// Token: 0x040006CA RID: 1738
		NoProfile = -812,
		/// <summary>
		///       Color Conversion - Invalid ICC profile
		///       </summary>
		// Token: 0x040006CB RID: 1739
		ICCImageNotSupported = -1154,
		/// <summary>
		///       Color Conversion - Invalid ICC profile
		///       </summary>
		// Token: 0x040006CC RID: 1740
		InvalidICCProfile,
		/// <summary>
		///       Color Conversion - Unknown ICC profile Tag and Type
		///       </summary>
		// Token: 0x040006CD RID: 1741
		ICCUnknownTagAndType,
		/// <summary>
		///       Color Conversion - Unknown ICC profile Type
		///       </summary>
		// Token: 0x040006CE RID: 1742
		ICCUnknownType,
		/// <summary>
		///       Color Conversion - Unknown ICC profile Tag
		///       </summary>
		// Token: 0x040006CF RID: 1743
		ICCUnknownTag,
		/// <summary>
		///       Color Conversion - Truncate width and height
		///       </summary>
		// Token: 0x040006D0 RID: 1744
		TruncateWidthAndHeight = -797,
		/// <summary>
		///       Color Conversion - Truncate width
		///       </summary>
		// Token: 0x040006D1 RID: 1745
		TruncateWidth,
		/// <summary>
		///       Color Conversion - Truncate height
		///       </summary>
		// Token: 0x040006D2 RID: 1746
		TruncateHeight,
		/// <summary>
		///       Color Conversion - Unsupported conversion
		///       </summary>
		// Token: 0x040006D3 RID: 1747
		UnsupportedConversion,
		/// <summary>
		///       Color Conversion - Planar alignment not supported
		///       </summary>
		// Token: 0x040006D4 RID: 1748
		PlanarAlignmentNotSupported,
		/// <summary>
		///       No non planar vertical sub sampling supported
		///       </summary>
		// Token: 0x040006D5 RID: 1749
		NoNonplanarVerticalSubsamplingSupported,
		/// <summary>
		///       Color Conversion - U and V not multiples
		///       </summary>
		// Token: 0x040006D6 RID: 1750
		UVNotMultiples,
		/// <summary>
		///       Color Conversion - Invalid color profile
		///       </summary>
		// Token: 0x040006D7 RID: 1751
		InvalidColorProfile = -788,
		/// <summary>
		///       Color Conversion - Error opening profile
		///       </summary>
		// Token: 0x040006D8 RID: 1752
		OpeningProfile,
		/// <summary>
		///       Color Conversion - Method not supported
		///       </summary>
		// Token: 0x040006D9 RID: 1753
		UnsupportedMethod,
		/// <summary>
		///       Color Conversion - Invalid format
		///       </summary>
		// Token: 0x040006DA RID: 1754
		InvalidFormat,
		/// <summary>
		///       Color Conversion Error - Invalid colorspace
		///       </summary>
		// Token: 0x040006DB RID: 1755
		InvalidColorspace = -918,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006DC RID: 1756
		CompressedDataFailure = -62,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006DD RID: 1757
		CUFailure = -59,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006DE RID: 1758
		CUNoSupport,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006DF RID: 1759
		InvalidAbortion,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006E0 RID: 1760
		InvalidSubImage,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006E1 RID: 1761
		TooManyACCodeTables,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006E2 RID: 1762
		TooManyDCCodeTables,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006E3 RID: 1763
		MissingFunctionPointer,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006E4 RID: 1764
		InsufficientData,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006E5 RID: 1765
		InvalidACCodeTable,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006E6 RID: 1766
		InvalidDCCodeTable,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006E7 RID: 1767
		InvalidQVisTable,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006E8 RID: 1768
		InvalidSubsampling,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006E9 RID: 1769
		SegmentOverflow,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006EA RID: 1770
		InvalidPixBufferDimensions,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006EB RID: 1771
		InvalidTileDimension,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006EC RID: 1772
		InvalidImageDimensions,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006ED RID: 1773
		InvalidPixelSampling = -41,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006EE RID: 1774
		InvalidPixelType,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006EF RID: 1775
		InvalidComponentNumber,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006F0 RID: 1776
		InvalidCompressedType,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006F1 RID: 1777
		InvalidData,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006F2 RID: 1778
		InvalidQValue,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006F3 RID: 1779
		MissingTileData,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006F4 RID: 1780
		InvalidBuffer,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006F5 RID: 1781
		InvalidTableType = -32,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040006F6 RID: 1782
		CUBusy,
		/// <summary>
		///       Tag not found
		///       </summary>
		// Token: 0x040006F7 RID: 1783
		TagMissing = -404,
		/// <summary>
		///       Bad TIFF tag
		///       </summary>
		// Token: 0x040006F8 RID: 1784
		BadTag = -140,
		/// <summary>
		///       The compact method was finished without copying all the pages
		///       </summary>
		// Token: 0x040006F9 RID: 1785
		CompactAborted = -917,
		/// <summary>
		///       Unknown compression format
		///       </summary>
		// Token: 0x040006FA RID: 1786
		UnknownCompression = -15,
		/// <summary>
		///       Not enough images
		///       </summary>
		// Token: 0x040006FB RID: 1787
		NotEnoughImages = -92,
		/// <summary>
		///       Invalid password
		///       </summary>
		// Token: 0x040006FC RID: 1788
		InvalidPassword = -912,
		/// <summary>
		///       There is no message
		///       </summary>
		// Token: 0x040006FD RID: 1789
		NoMessage,
		/// <summary>
		///       Image size not sufficient
		///       </summary>
		// Token: 0x040006FE RID: 1790
		ImageSize,
		/// <summary>
		///       The image has not changed
		///       </summary>
		// Token: 0x040006FF RID: 1791
		NoChange = -145,
		/// <summary>
		///       This file does not contain Exif extensions
		///       </summary>
		// Token: 0x04000700 RID: 1792
		ExtensionsMissing = -810,
		/// <summary>
		///       The audio data is not present
		///       </summary>
		// Token: 0x04000701 RID: 1793
		AudioMissing = -802,
		/// <summary>
		///       The marker index is invalid (too big)
		///       </summary>
		// Token: 0x04000702 RID: 1794
		MarkerIndex = -811,
		/// <summary>
		///       The required JPEG marker is missing
		///       </summary>
		// Token: 0x04000703 RID: 1795
		MarkerMissing = -809,
		/// <summary>
		///       The size of the JPEG marker cannot exceed 64K
		///       </summary>
		// Token: 0x04000704 RID: 1796
		MarkerSizeTooBig,
		/// <summary>
		///       Bad JPEG Resync marker
		///       </summary>
		// Token: 0x04000705 RID: 1797
		BadResyncMarker = -806,
		/// <summary>
		///       Bad JPEG marker
		///       </summary>
		// Token: 0x04000706 RID: 1798
		BadMarker = -801,
		/// <summary>
		///       Stamp is present but data is corrupted
		///       </summary>
		// Token: 0x04000707 RID: 1799
		BadStamp = -142,
		/// <summary>
		///       Stamp size is too big or invalid bits/pixel, etc
		///       </summary>
		// Token: 0x04000708 RID: 1800
		InvalidStampSize,
		/// <summary>
		///       Stamp not found
		///       </summary>
		// Token: 0x04000709 RID: 1801
		NoStamp = -65,
		/// <summary>
		///       The required J2K box is not available
		///       </summary>
		// Token: 0x0400070A RID: 1802
		J2kBoxNotAvailable = -1501,
		/// <summary>
		///       J2K file has image with more than 30 bits per component
		///       </summary>
		// Token: 0x0400070B RID: 1803
		J2kUnsupported = -540,
		/// <summary>
		///       Decoder could not translate J2K marker - file is corrupt or invalid
		///       </summary>
		// Token: 0x0400070C RID: 1804
		J2kMarkerValue,
		/// <summary>
		///       Specified Wavelet decomposition level was too high
		///       </summary>
		// Token: 0x0400070D RID: 1805
		J2kDecompositionLevel,
		/// <summary>
		///       Compression ratio, target file size, or tile size was too small for encoder
		///       </summary>
		// Token: 0x0400070E RID: 1806
		J2kLowTargetSize,
		/// <summary>
		///       Invalid save options were specified or file includes invalid encoded values
		///       </summary>
		// Token: 0x0400070F RID: 1807
		J2kInformationSet,
		/// <summary>
		///       File contains complete header but no compressed image data
		///       </summary>
		// Token: 0x04000710 RID: 1808
		J2kNoSot,
		/// <summary>
		///       File header does not contain SOC marker
		///       </summary>
		// Token: 0x04000711 RID: 1809
		J2kNoSoc,
		/// <summary>
		///       Invalid save options were specified to the encoder
		///       </summary>
		// Token: 0x04000712 RID: 1810
		J2kFailure,
		/// <summary>
		///       JP2 file has a feature that is unsupported
		///       </summary>
		// Token: 0x04000713 RID: 1811
		Jp2Unsupported,
		/// <summary>
		///       The header does not match the JP2 signature - not a JP2 file
		///       </summary>
		// Token: 0x04000714 RID: 1812
		Jp2Signature,
		/// <summary>
		///       Error in JP2 Box values
		///       </summary>
		// Token: 0x04000715 RID: 1813
		Jp2Failure,
		/// <summary>
		///       The PSD Channel is missing
		///       </summary>
		// Token: 0x04000716 RID: 1814
		ChannelMissing = -1492,
		/// <summary>
		///       bad version number
		///       </summary>
		// Token: 0x04000717 RID: 1815
		VersionNumber = -78,
		/// <summary>
		///       Invalid compression format
		///       </summary>
		// Token: 0x04000718 RID: 1816
		OutputType = -23,
		/// <summary>
		///       The PSD Layer is missing
		///       </summary>
		// Token: 0x04000719 RID: 1817
		LayerMissing = -800,
		/// <summary>
		///       premature end-of-line code
		///       </summary>
		// Token: 0x0400071A RID: 1818
		BadDecodeState = -77,
		/// <summary>
		///       Image format recognized, but sub-type not supported
		///       </summary>
		// Token: 0x0400071B RID: 1819
		ImageType = -12,
		/// <summary>
		///       You cannot delete a page from a file containing only one page
		///       </summary>
		// Token: 0x0400071C RID: 1820
		DeleteLastPage = -311,
		/// <summary>
		///       Page not found
		///       </summary>
		// Token: 0x0400071D RID: 1821
		PageNotFound,
		/// <summary>
		///       Invalid codec name
		///       </summary>
		// Token: 0x0400071E RID: 1822
		InvalidCodecName = -1353,
		/// <summary>
		///       Invalid window size
		///       </summary>
		// Token: 0x0400071F RID: 1823
		WindowSize = -28,
		/// <summary>
		///       Something is wrong with the overlay index
		///       </summary>
		// Token: 0x04000720 RID: 1824
		OverlayIndex = -816,
		/// <summary>
		///       The overlay does not exist
		///       </summary>
		// Token: 0x04000721 RID: 1825
		NoOverlay,
		// Token: 0x04000722 RID: 1826
		XmpCodecMissing = -1776,
		// Token: 0x04000723 RID: 1827
		PstCodecMissing = -1773,
		// Token: 0x04000724 RID: 1828
		IngCodecMissing = -1598,
		// Token: 0x04000725 RID: 1829
		PubCodecMissing,
		// Token: 0x04000726 RID: 1830
		MobCodecMissing,
		// Token: 0x04000727 RID: 1831
		HtmCodecMissing,
		/// <summary>
		///       DCF codec is needed to use this method
		///       </summary>
		// Token: 0x04000728 RID: 1832
		DcfCodecMissing = -1589,
		/// <summary>
		///       JLS codec is needed to use this method
		///       </summary>
		// Token: 0x04000729 RID: 1833
		JlsCodecMissing,
		/// <summary>
		///       JXR codec is needed to use this method
		///       </summary>
		// Token: 0x0400072A RID: 1834
		JxrCodecMissing,
		/// <summary>
		///       VFF codec is needed to use this method
		///       </summary>
		// Token: 0x0400072B RID: 1835
		VffCodecMissing,
		/// <summary>
		///       ITG codec is needed to use this method
		///       </summary>
		// Token: 0x0400072C RID: 1836
		ItgCodecMissing,
		/// <summary>
		///       XWD codec is needed to use this method
		///       </summary>
		// Token: 0x0400072D RID: 1837
		XwdCodecMissing,
		/// <summary>
		///       XPS codec is needed to use this method
		///       </summary>
		// Token: 0x0400072E RID: 1838
		XpsCodecMissing,
		/// <summary>
		///       WPG codec is needed to use this method
		///       </summary>
		// Token: 0x0400072F RID: 1839
		WpgCodecMissing,
		/// <summary>
		///       WMZ codec is needed to use this method
		///       </summary>
		// Token: 0x04000730 RID: 1840
		WmzCodecMissing,
		/// <summary>
		///       WFX codec is needed to use this method
		///       </summary>
		// Token: 0x04000731 RID: 1841
		WfxCodecMissing,
		/// <summary>
		///       VPG codec is needed to use this method
		///       </summary>
		// Token: 0x04000732 RID: 1842
		VpgCodecMissing,
		/// <summary>
		///       VEC codec is needed to use this method
		///       </summary>
		// Token: 0x04000733 RID: 1843
		VecCodecMissing,
		/// <summary>
		///       TGA codec is needed to use this method
		///       </summary>
		// Token: 0x04000734 RID: 1844
		TgaCodecMissing,
		/// <summary>
		///       TDB codec is needed to use this method
		///       </summary>
		// Token: 0x04000735 RID: 1845
		TdbCodecMissing,
		/// <summary>
		///       SVG codec is needed to use this method
		///       </summary>
		// Token: 0x04000736 RID: 1846
		SvgCodecMissing,
		/// <summary>
		///       SNP codec is needed to use this method
		///       </summary>
		// Token: 0x04000737 RID: 1847
		SnpCodecMissing,
		/// <summary>
		///       SHP codec is needed to use this method
		///       </summary>
		// Token: 0x04000738 RID: 1848
		ShpCodecMissing = -1572,
		/// <summary>
		///       SGM codec is needed to use this method
		///       </summary>
		// Token: 0x04000739 RID: 1849
		SgmCodecMissing,
		/// <summary>
		///       SGI codec is needed to use this method
		///       </summary>
		// Token: 0x0400073A RID: 1850
		SgiCodecMissing,
		/// <summary>
		///       SFF codec is needed to use this method
		///       </summary>
		// Token: 0x0400073B RID: 1851
		SffCodecMissing,
		/// <summary>
		///       RAS codec is needed to use this method
		///       </summary>
		// Token: 0x0400073C RID: 1852
		RasCodecMissing,
		/// <summary>
		///       PSP codec is needed to use this method
		///       </summary>
		// Token: 0x0400073D RID: 1853
		PspCodecMissing,
		/// <summary>
		///       PSD codec is needed to use this method
		///       </summary>
		// Token: 0x0400073E RID: 1854
		PsdCodecMissing,
		/// <summary>
		///       PCX codec is needed to use this method
		///       </summary>
		// Token: 0x0400073F RID: 1855
		PcxCodecMissing,
		/// <summary>
		///       PCD codec is needed to use this method
		///       </summary>
		// Token: 0x04000740 RID: 1856
		PcdCodecMissing,
		/// <summary>
		///       NTF codec is needed to use this method
		///       </summary>
		// Token: 0x04000741 RID: 1857
		NtfCodecMissing,
		/// <summary>
		///       MSP codec is needed to use this method
		///       </summary>
		// Token: 0x04000742 RID: 1858
		MspCodecMissing,
		/// <summary>
		///       MNG codec is needed to use this method
		///       </summary>
		// Token: 0x04000743 RID: 1859
		MngCodecMissing,
		/// <summary>
		///       MIF codec is needed to use this method
		///       </summary>
		// Token: 0x04000744 RID: 1860
		MifCodecMissing,
		/// <summary>
		///       LMB codec is needed to use this method
		///       </summary>
		// Token: 0x04000745 RID: 1861
		LmbCodecMissing,
		/// <summary>
		///       CIN codec is needed to use this method
		///       </summary>
		// Token: 0x04000746 RID: 1862
		CinCodecMissing,
		/// <summary>
		///       JPM codec is needed to use this method
		///       </summary>
		// Token: 0x04000747 RID: 1863
		JpmCodecMissing,
		/// <summary>
		///       JP2 codec is needed to use this method
		///       </summary>
		// Token: 0x04000748 RID: 1864
		Jp2CodecMissing,
		/// <summary>
		///       IFF codec is needed to use this method
		///       </summary>
		// Token: 0x04000749 RID: 1865
		IffCodecMissing,
		/// <summary>
		///       HDP codec is needed to use this method
		///       </summary>
		// Token: 0x0400074A RID: 1866
		HdpCodecMissing,
		/// <summary>
		///       GIF codec is needed to use this method
		///       </summary>
		// Token: 0x0400074B RID: 1867
		GifCodecMissing,
		/// <summary>
		///       FLC codec is needed to use this method
		///       </summary>
		// Token: 0x0400074C RID: 1868
		FlcCodecMissing,
		/// <summary>
		///       FIT codec is needed to use this method
		///       </summary>
		// Token: 0x0400074D RID: 1869
		FitCodecMissing,
		/// <summary>
		///       EPS codec is needed to use this method
		///       </summary>
		// Token: 0x0400074E RID: 1870
		EpsCodecMissing,
		/// <summary>
		///       DWG codec is needed to use this method
		///       </summary>
		// Token: 0x0400074F RID: 1871
		DwgCodecMissing,
		/// <summary>
		///       DWF codec is needed to use this method
		///       </summary>
		// Token: 0x04000750 RID: 1872
		DwfCodecMissing,
		/// <summary>
		///       DRW codec is needed to use this method
		///       </summary>
		// Token: 0x04000751 RID: 1873
		DrwCodecMissing,
		/// <summary>
		///       CRW codec is needed to use this method
		///       </summary>
		// Token: 0x04000752 RID: 1874
		CrwCodecMissing = -1545,
		/// <summary>
		///       CLP codec is needed to use this method
		///       </summary>
		// Token: 0x04000753 RID: 1875
		ClpCodecMissing,
		/// <summary>
		///       CGM codec is needed to use this method
		///       </summary>
		// Token: 0x04000754 RID: 1876
		CgmCodecMissing,
		/// <summary>
		///       Leadtools.PdfEngine.dll assembly is not found
		///       </summary>
		// Token: 0x04000755 RID: 1877
		PdfEngineMissing = -1540,
		/// <summary>
		///       RTF codec is missing
		///       </summary>
		// Token: 0x04000756 RID: 1878
		RtfCodecMissing = -1537,
		/// <summary>
		///       Leadtools.ColorConversion.dll assembly is not loaded
		///       </summary>
		// Token: 0x04000757 RID: 1879
		ClrCodecMissing = -900,
		/// <summary>
		///       RAW codec is missing
		///       </summary>
		// Token: 0x04000758 RID: 1880
		RawCodecMissing = -1497,
		/// <summary>
		///       BMP codec is missing
		///       </summary>
		// Token: 0x04000759 RID: 1881
		BmpCodecMissing,
		/// <summary>
		///       Image Processing DLL is missing
		///       </summary>
		// Token: 0x0400075A RID: 1882
		ImageProcessingDllMissing = -1480,
		/// <summary>
		///       Annotation DLL is missing
		///       </summary>
		// Token: 0x0400075B RID: 1883
		AnnotationDllMissing,
		/// <summary>
		///       Segmentation DLL is missing
		///       </summary>
		// Token: 0x0400075C RID: 1884
		SegmentationDllMissing = -818,
		/// <summary>
		///       Vector kernel DLL is needed to use this method
		///       </summary>
		// Token: 0x0400075D RID: 1885
		VectorKernelMissing = -353,
		/// <summary>
		///       Color conversion DLL is missing
		///       </summary>
		// Token: 0x0400075E RID: 1886
		ColorConversionDllMissing = -807,
		/// <summary>
		///       PNG codec is needed to use this method
		///       </summary>
		// Token: 0x0400075F RID: 1887
		PngCodecMissing = -825,
		/// <summary>
		///       J2K codec is needed to use this method
		///       </summary>
		// Token: 0x04000760 RID: 1888
		J2kCodecMissing = -541,
		/// <summary>
		///       JB2 (JBIG2) codec is needed to use this method
		///       </summary>
		// Token: 0x04000761 RID: 1889
		Jb2CodecMissing = -824,
		/// <summary>
		///       ABI (ABIC) codec is needed to use this method
		///       </summary>
		// Token: 0x04000762 RID: 1890
		AbiCodecMissing,
		/// <summary>
		///       ABC codec is needed to use this method
		///       </summary>
		// Token: 0x04000763 RID: 1891
		AbcCodecMissing,
		/// <summary>
		///       DCS codec is needed to use this method
		///       </summary>
		// Token: 0x04000764 RID: 1892
		DcsCodecMissing,
		/// <summary>
		///       KDC codec is needed to use this method
		///       </summary>
		// Token: 0x04000765 RID: 1893
		KdcCodecMissing,
		/// <summary>
		///       DCR codec is needed to use this method
		///       </summary>
		// Token: 0x04000766 RID: 1894
		DcrCodecMissing,
		/// <summary>
		///       TIF codec is needed to use this method
		///       </summary>
		// Token: 0x04000767 RID: 1895
		TifCodecMissing = -359,
		/// <summary>
		///       PDF codec is needed to use this method
		///       </summary>
		// Token: 0x04000768 RID: 1896
		PdfCodecMissing,
		/// <summary>
		///       FAX codec is needed to use this method
		///       </summary>
		// Token: 0x04000769 RID: 1897
		FaxCodecMissing,
		/// <summary>
		///       CMP codec is needed to use this method
		///       </summary>
		// Token: 0x0400076A RID: 1898
		CmpCodecMissing,
		/// <summary>
		///       CMW codec is needed to use this method
		///       </summary>
		// Token: 0x0400076B RID: 1899
		CmwCodecMissing,
		/// <summary>
		///       WMF codec is needed to use this method
		///       </summary>
		// Token: 0x0400076C RID: 1900
		WmfCodecMissing = -349,
		/// <summary>
		///       The JBIG codec is needed to use this method
		///       </summary>
		// Token: 0x0400076D RID: 1901
		JbigCodecMissing = -319,
		/// <summary>
		///       The DXF codec is needed to use this method
		///       </summary>
		// Token: 0x0400076E RID: 1902
		DxfCodecMissing = -309,
		/// <summary>
		///       Error creating file
		///       </summary>
		// Token: 0x0400076F RID: 1903
		FileCreate = -1490,
		/// <summary>
		///       Invalid filename specified
		///       </summary>
		// Token: 0x04000770 RID: 1904
		InvalidFileName = -8,
		/// <summary>
		///       Invalid file format
		///       </summary>
		// Token: 0x04000771 RID: 1905
		FileFormat = -9,
		/// <summary>
		///       File is read-only. Cannot open file with write access
		///       </summary>
		// Token: 0x04000772 RID: 1906
		FileReadOnly = -805,
		/// <summary>
		///       not enough disk space
		///       </summary>
		// Token: 0x04000773 RID: 1907
		DiskIsFull = -295,
		/// <summary>
		///       Error seeking to position 
		///       </summary>
		// Token: 0x04000774 RID: 1908
		FileSeek = -4,
		/// <summary>
		///       Error reading file
		///       </summary>
		// Token: 0x04000775 RID: 1909
		FileRead = -7,
		/// <summary>
		///       File not present - abort
		///       </summary>
		// Token: 0x04000776 RID: 1910
		FileGone,
		/// <summary>
		///       Error writing file
		///       </summary>
		// Token: 0x04000777 RID: 1911
		FileWrite,
		/// <summary>
		///       Not able to open file
		///       </summary>
		// Token: 0x04000778 RID: 1912
		FileOpen = -14,
		/// <summary>
		///       File not found
		///       </summary>
		// Token: 0x04000779 RID: 1913
		FileNotFound = -10,
		// Token: 0x0400077A RID: 1914
		ServerLicenseNotActivated = -1759,
		// Token: 0x0400077B RID: 1915
		ConnectionToLicenseServerFailed,
		// Token: 0x0400077C RID: 1916
		AppNotRegisteredForServerLicense,
		// Token: 0x0400077D RID: 1917
		UserNotRegisteredForServerLicense,
		// Token: 0x0400077E RID: 1918
		InvalidServerLicense,
		// Token: 0x0400077F RID: 1919
		InvalidLicense,
		// Token: 0x04000780 RID: 1920
		NoServerLicense = -1752,
		// Token: 0x04000781 RID: 1921
		BasicNotEnabled,
		// Token: 0x04000782 RID: 1922
		AppStoreNotEnabled,
		// Token: 0x04000783 RID: 1923
		LeadPrinterNetworkNotEnabled = -1628,
		/// <summary>
		///       LEADTOOLS Printer Driver Server is required to use this function
		///       </summary>
		// Token: 0x04000784 RID: 1924
		LeadPrinterServerNotEnabled = -1536,
		/// <summary>
		///       LEADTOOLS Printer Driver capability is required to use this function
		///       </summary>
		// Token: 0x04000785 RID: 1925
		LeadPrinterNotEnabled,
		/// <summary>
		///       Document Writer PDF support is locked
		///       </summary>
		// Token: 0x04000786 RID: 1926
		DocumentWritersPdfNotEnabled = -1495,
		/// <summary>
		///       Media writer capability is required to use this method
		///       </summary>
		// Token: 0x04000787 RID: 1927
		MediaWriterNotEnabled,
		/// <summary>
		///       Document Writers capability is required to use this method
		///       </summary>
		// Token: 0x04000788 RID: 1928
		DocumentWritersNotEnabled,
		/// <summary>
		///       Forms support is locked
		///       </summary>
		// Token: 0x04000789 RID: 1929
		FormsLocked = -1478,
		/// <summary>
		///       JPEP support is locked
		///       </summary>
		// Token: 0x0400078A RID: 1930
		JpipLocked,
		/// <summary>
		///       DICOM support is required to use this method
		///       </summary>
		// Token: 0x0400078B RID: 1931
		DicomNotEnabled = -803,
		/// <summary>
		///       NITF support is locked
		///       </summary>
		// Token: 0x0400078C RID: 1932
		NitfLocked = -1363,
		/// <summary>
		///       Medical Network Express capability is required to use this method
		///       </summary>
		// Token: 0x0400078D RID: 1933
		MedicalNetNotEnabled = -318,
		/// <summary>
		///       ABC file format is locked
		///       </summary>
		// Token: 0x0400078E RID: 1934
		AbcLocked = -1361,
		/// <summary>
		///       The CMW support is locked
		///       </summary>
		// Token: 0x0400078F RID: 1935
		CmwLocked = -354,
		/// <summary>
		///       PDF capability is required to use this method
		///       </summary>
		// Token: 0x04000790 RID: 1936
		PdfNotEnabled = -408,
		/// <summary>
		///       J2K support is locked
		///       </summary>
		// Token: 0x04000791 RID: 1937
		J2kLocked = -542,
		/// <summary>
		///       JBIG2 file format is locked
		///       </summary>
		// Token: 0x04000792 RID: 1938
		Jbig2Locked = -1362,
		/// <summary>
		///       JBIG capability is required to use this method
		///       </summary>
		// Token: 0x04000793 RID: 1939
		JbigNotEnabled = -315,
		/// <summary>
		///       The LZW capabilities are locked
		///       </summary>
		// Token: 0x04000794 RID: 1940
		LzwLocked = -146,
		/// <summary>
		///       LEADTOOLS Pro Features are not enabled
		///       </summary>
		// Token: 0x04000795 RID: 1941
		ProNotEnabled = -930,
		/// <summary>
		///       Extended grayscale support is required to use this method
		///       </summary>
		// Token: 0x04000796 RID: 1942
		ExtGrayNotEnabled = -804,
		/// <summary>
		///       Medical Express capability is required to use this method
		///       </summary>
		// Token: 0x04000797 RID: 1943
		MedicalNotEnabled = -314,
		/// <summary>
		///       Document capability is required to use this method
		///       </summary>
		// Token: 0x04000798 RID: 1944
		DocumentNotEnabled = -143,
		/// <summary>
		///       Feature not supported
		///       </summary>
		// Token: 0x04000799 RID: 1945
		FeatureNotSupported = -16,
		/// <summary>
		///       Not enough memory available
		///       </summary>
		// Token: 0x0400079A RID: 1946
		MemoryTooLow = -3,
		/// <summary>
		///       Not enough memory available
		///       </summary>
		// Token: 0x0400079B RID: 1947
		NoMemory = -1,
		/// <summary>
		///       Escape key pressed - or user aborted operation
		///       </summary>
		// Token: 0x0400079C RID: 1948
		NormalAbort = -29,
		/// <summary>
		///       User has aborted operation
		///       </summary>
		// Token: 0x0400079D RID: 1949
		UserAbort = -100,
		/// <summary>
		///       Method successful. You can quit now
		///       </summary>
		// Token: 0x0400079E RID: 1950
		SuccessAbort = 2,
		/// <summary>
		///       The bitmap format is not supported
		///       </summary>
		// Token: 0x0400079F RID: 1951
		BitmapFormatUnsupported = -1541,
		/// <summary>
		///       The DIB is invalid
		///       </summary>
		// Token: 0x040007A0 RID: 1952
		InvalidDib = -1491,
		/// <summary>
		///       The LUT length is invalid. LUT Length should be 1 &lt;&lt; (<see cref="P:Leadtools.RasterImage.HighBit" /> - <see cref="P:Leadtools.RasterImage.LowBit" /> + 1)
		///       </summary>
		/// <isnew>2/28/2009</isnew>
		// Token: 0x040007A1 RID: 1953
		InvalidLutLength = -1486,
		/// <summary>
		///       32-bit Grayscale images not supported
		///       </summary>
		// Token: 0x040007A2 RID: 1954
		Gray32Unsupported = -1364,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040007A3 RID: 1955
		BadPointer = -60,
		/// <summary>
		///       Invalid handle
		///       </summary>
		// Token: 0x040007A4 RID: 1956
		InvalidHandle = -261,
		/// <summary>
		///       Invalid QFactor specified
		///       </summary>
		// Token: 0x040007A5 RID: 1957
		QFactor = -21,
		/// <summary>
		///       Image is empty
		///       </summary>
		// Token: 0x040007A6 RID: 1958
		ImageEmpty = -144,
		/// <summary>
		///       There is nothing to do.  No items was found
		///       </summary>
		// Token: 0x040007A7 RID: 1959
		NothingToDo = -351,
		/// <summary>
		///       The buffer size is too small
		///       </summary>
		// Token: 0x040007A8 RID: 1960
		BufferTooSmall = -290,
		/// <summary>
		///       Signed image data not supported
		///       </summary>
		// Token: 0x040007A9 RID: 1961
		SignedDataNotSupported = -1360,
		/// <summary>
		///       Internal error - call LEAD
		///       </summary>
		// Token: 0x040007AA RID: 1962
		NotInitialized = -30,
		/// <summary>
		///       A NULL pointer was passed
		///       </summary>
		// Token: 0x040007AB RID: 1963
		NullPointer = -814,
		/// <summary>
		///       Invalid bitmap handle
		///       </summary>
		// Token: 0x040007AC RID: 1964
		NoImage = -2,
		// Token: 0x040007AD RID: 1965
		IncorrectWidthAdjusted = -1753,
		/// <summary>
		///       Invalid width/height
		///       </summary>
		// Token: 0x040007AE RID: 1966
		InvalidRange = -11,
		/// <summary>
		///       Invalid bits/pixel
		///       </summary>
		// Token: 0x040007AF RID: 1967
		BitsPerPixel = -27,
		/// <summary>
		///       The structure size is invalid
		///       </summary>
		// Token: 0x040007B0 RID: 1968
		InvalidStructSize = -789,
		/// <summary>
		///       Invalid parameter passed
		///       </summary>
		// Token: 0x040007B1 RID: 1969
		InvalidParameter = -13,
		/// <summary>
		///       The LEADTOOLS Kernel has expired
		///       </summary>
		// Token: 0x040007B2 RID: 1970
		KernelExpired = -1591,
		/// <summary>
		///       Method called recursively. A least one call was successful, but some failed
		///       </summary>
		// Token: 0x040007B3 RID: 1971
		SuccessPartialFailure = 8,
		/// <summary>
		///       Successful. Retry doing the failed operation
		///       </summary>
		// Token: 0x040007B4 RID: 1972
		SuccessRetry = 4,
		/// <summary>
		///       Successful. Delete file before quitting
		///       </summary>
		// Token: 0x040007B5 RID: 1973
		SuccessDelete = 3,
		/// <summary>
		///       Not successful
		///       </summary>
		// Token: 0x040007B6 RID: 1974
		Failure = 0,
		/// <summary>
		///       Successful.  No errors.
		///       </summary>
		// Token: 0x040007B7 RID: 1975
		Success
	}
}
