using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the pre-defined quality factor for saving images using LEAD Advanced Bitonal Compression (ABC). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///       For more information and an example, refer to <see cref="T:Leadtools.Codecs.CodecsAbcOptions" /> and <see cref="T:Leadtools.Topics.CompressionQualityFactors">Compression Quality Factors</see>.
	///       </remarks>
	/// <noexample />
	// Token: 0x0200023F RID: 575
	public enum CodecsAbcQualityFactor
	{
		/// <summary>
		///       Same as <strong>Modified3</strong> without the border remove or image clean processes.
		///       </summary>
		// Token: 0x04000831 RID: 2097
		Modified3Fast = 9,
		/// <summary>
		///       Lossy compression. Provdes faster encode and decode speed than <strong>Modified1</strong> or <strong>Modified2</strong>.
		///       if one exists and compresses it at a smaller file size than <strong>Modified1</strong> or <strong>Modified2</strong>.
		///       Provides the maximum compression.
		///       </summary>
		// Token: 0x04000832 RID: 2098
		Modified3 = 8,
		/// <summary>
		///       Lossy compression. This option compresses the image at a smaller file size than <strong>Modified1</strong>.
		///       However, it may distort some text or straight lines. Maximum compression.
		///       </summary>
		// Token: 0x04000833 RID: 2099
		Modified2Fast = 7,
		/// <summary>
		///       Lossy compression. This option cleans up the image, removes its border
		///       if it exists and compresses it at a smaller file size than <strong>Modified1</strong>.
		///       However, it may distort some text or straight lines. Maximum compression.
		///       </summary>
		// Token: 0x04000834 RID: 2100
		Modified2 = 6,
		/// <summary>
		///       Same as <strong>Modified1</strong> without the border remove or image clean processes.
		///       </summary>
		// Token: 0x04000835 RID: 2101
		Modified1Fast = 5,
		/// <summary>
		///       Lossy compression. This option cleans up the image, removes its
		///       border if it exists and compresses it at a smaller file size than <strong>Enhance</strong>.
		///       However, it may distort some text or straight lines.
		///       </summary>
		// Token: 0x04000836 RID: 2102
		Modified1 = 4,
		/// <summary>
		///       Lossy compression. This option cleans up the image, removes its border if it exists and
		///       compresses it at a smaller file size than <strong>RemoveBorder</strong>.
		///       </summary>
		// Token: 0x04000837 RID: 2103
		Enhance = 3,
		/// <summary>
		///       Lossy compression. This option removes image border if it exists
		///       and compresses it at a smaller file size than <strong>VirtualLossless</strong>.
		///       </summary>
		// Token: 0x04000838 RID: 2104
		RemoveBorder = 2,
		/// <summary>
		///       Lossy compression. This option removes image noisy pixels and
		///       compresses it at a smaller file size than <strong>Lossless</strong>.
		///       </summary>
		// Token: 0x04000839 RID: 2105
		VirtualLossless = 1,
		/// <summary>
		///       Lossy compression.  This is the fastest ABC lossy compression option.  Does not produce compression 
		///       ratios as high as the other lossy options.
		///       </summary>
		// Token: 0x0400083A RID: 2106
		LossyFast = 11,
		/// <summary>
		///       Faster lossless compression than <strong>Lossless</strong>. This option compresses a 1-bit file and maintains 
		///       image data unchanged.  Highest quality.  Does not produce compression ratios as high as 
		///       <b>Lossless</b>.
		///       </summary>
		// Token: 0x0400083B RID: 2107
		LosslessFast = 10,
		/// <summary>
		///       Lossless compression. This option compresses a 1-bit file and maintains image data unchanged. Highest quality.
		///       </summary>
		// Token: 0x0400083C RID: 2108
		Lossless = 0
	}
}
