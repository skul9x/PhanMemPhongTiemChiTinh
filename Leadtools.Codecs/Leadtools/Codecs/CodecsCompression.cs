using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the compression type. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x02000222 RID: 546
	public enum CodecsCompression
	{
		/// <summary>
		///       JPEG 2000 stream
		///       </summary>
		// Token: 0x04000812 RID: 2066
		Jp2 = 8,
		/// <summary>
		///       JPEG 2000 file
		///       </summary>
		// Token: 0x04000813 RID: 2067
		J2k = 7,
		/// <summary>
		///       CCITT Group 4 two dimensional.
		///       </summary>
		// Token: 0x04000814 RID: 2068
		TiffCcittG4Fax = 6,
		/// <summary>
		///       CCITT Group 3 two dimensional.
		///       </summary>
		// Token: 0x04000815 RID: 2069
		TiffCcittG3Fax2Dim = 5,
		/// <summary>
		///       CCITT Group 3 one dimensional.
		///       </summary>
		// Token: 0x04000816 RID: 2070
		TiffCcittG3Fax1Dim = 4,
		/// <summary>
		///       TIFF CCITT.
		///       </summary>
		// Token: 0x04000817 RID: 2071
		TiffCcitt = 3,
		/// <summary>
		///       LEAD 1 bit, excellent compression.
		///       </summary>
		// Token: 0x04000818 RID: 2072
		Lead1 = 1,
		/// <summary>
		///       LEAD 1 bit, lossless compression.
		///       </summary>
		// Token: 0x04000819 RID: 2073
		Lead0 = 0,
		/// <summary>
		///       TIFF with JPEG 4:2:2.
		///       </summary>
		// Token: 0x0400081A RID: 2074
		TifJpeg422 = 6,
		/// <summary>
		///       JPEG 4:2:2.
		///       </summary>
		// Token: 0x0400081B RID: 2075
		Jpeg422 = 5,
		/// <summary>
		///       TIFF with JPEG 4:1:1.
		///       </summary>
		// Token: 0x0400081C RID: 2076
		TifJpeg411 = 4,
		/// <summary>
		///       JPEG 4:1:1.
		///       </summary>
		// Token: 0x0400081D RID: 2077
		Jpeg411 = 3,
		/// <summary>
		///       TIFF with JPEG 4:4:4.
		///       </summary>
		// Token: 0x0400081E RID: 2078
		TifJpeg444 = 2,
		/// <summary>
		///       JPEG 4:4:4.
		///       </summary>
		// Token: 0x0400081F RID: 2079
		Jpeg444 = 1,
		/// <summary>
		///       LEAD CMP.
		///       </summary>
		// Token: 0x04000820 RID: 2080
		Cmp = 0
	}
}
