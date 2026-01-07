using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the photometric interpretation value for TIFF images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x020001E2 RID: 482
	public enum CodecsTiffPhotometricInterpretation
	{
		/// <summary>
		///       1976 CIE L*a*b* image.
		///       </summary>
		// Token: 0x0400064C RID: 1612
		CieLab = 8,
		/// <summary>
		///       CCIR 601 YcbCr image.
		///       </summary>
		// Token: 0x0400064D RID: 1613
		YcbCr = 6,
		/// <summary>
		///       color separations (usually CMYK).
		///       </summary>
		// Token: 0x0400064E RID: 1614
		Separated = 5,
		/// <summary>
		///       color map indexed (palletized).
		///       </summary>
		// Token: 0x0400064F RID: 1615
		Palette = 3,
		/// <summary>
		///       RGB color model.
		///       </summary>
		// Token: 0x04000650 RID: 1616
		Rgb = 2,
		/// <summary>
		///       Grayscale image, minimum value is black.
		///       </summary>
		// Token: 0x04000651 RID: 1617
		MinimumIsBlack = 1,
		/// <summary>
		///       Grayscale image, minimum value is white.
		///       </summary>
		// Token: 0x04000652 RID: 1618
		MinimumIsWhite = 0,
		/// <summary>
		///       1-bit transparency mask.
		///       </summary>
		// Token: 0x04000653 RID: 1619
		Mask = 4
	}
}
