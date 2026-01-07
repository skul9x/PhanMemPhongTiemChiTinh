using System;

namespace Leadtools
{
	/// <summary>Indicates the raster image data 16-bit colorspace format. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x0200029A RID: 666
	public enum RasterColorSpaceFormat16
	{
		/// <summary>
		///       Image data is in the IHS format.
		///       </summary>
		// Token: 0x04000A9F RID: 2719
		Ihs = 128,
		/// <summary>
		///       Image data is in the CMYK format.
		///       </summary>
		// Token: 0x04000AA0 RID: 2720
		Cmyk = 112,
		/// <summary>
		///       Image data is in the CMY format.
		///       </summary>
		// Token: 0x04000AA1 RID: 2721
		Cmy = 96,
		/// <summary>
		///       Image data is in the HLS format.
		///       </summary>
		// Token: 0x04000AA2 RID: 2722
		Hls = 80,
		/// <summary>
		///       Image data is in the HSV format.
		///       </summary>
		// Token: 0x04000AA3 RID: 2723
		Hsv = 64,
		/// <summary>
		///       Image data is in the YIQ format.
		///       </summary>
		// Token: 0x04000AA4 RID: 2724
		Yiq = 48,
		/// <summary>
		///       Image data is in the YUV format.
		///       </summary>
		// Token: 0x04000AA5 RID: 2725
		Yuv = 32,
		/// <summary>
		///       Image data is in the RGB format.
		///       </summary>
		// Token: 0x04000AA6 RID: 2726
		Rgb = 16
	}
}
