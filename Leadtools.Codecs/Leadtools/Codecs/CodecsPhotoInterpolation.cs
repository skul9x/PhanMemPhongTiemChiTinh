using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates color information. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x02000202 RID: 514
	public enum CodecsPhotoInterpolation
	{
		/// <summary>
		///       1976 CIE L*a*b.
		///       </summary>
		// Token: 0x040006E3 RID: 1763
		CieLab = 8,
		/// <summary>
		///       YC b C r color space.
		///       </summary>
		// Token: 0x040006E4 RID: 1764
		YcbCr = 6,
		/// <summary>
		///       Separated CMYK.
		///       </summary>
		// Token: 0x040006E5 RID: 1765
		Cmyk = 5,
		/// <summary>
		///       There is no color map (RGB).
		///       </summary>
		// Token: 0x040006E6 RID: 1766
		NoColorMap = 2,
		/// <summary>
		///       Black is Zero.
		///       </summary>
		// Token: 0x040006E7 RID: 1767
		BlackIsZero = 1,
		/// <summary>
		///       White is Zero.
		///       </summary>
		// Token: 0x040006E8 RID: 1768
		WhiteIsZero = 0
	}
}
