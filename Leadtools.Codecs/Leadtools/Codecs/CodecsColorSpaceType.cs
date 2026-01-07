using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the colorspace of the image data <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsImageInfo" />.</example>
	// Token: 0x020001DB RID: 475
	public enum CodecsColorSpaceType
	{
		/// <summary>
		///       CIELab colorspace
		///       </summary>
		// Token: 0x04000632 RID: 1586
		CieLab = 3,
		/// <summary>
		///       CMYK colorspace
		///       </summary>
		// Token: 0x04000633 RID: 1587
		Cmyk = 2,
		/// <summary>
		///       YUV colorspace
		///       </summary>
		// Token: 0x04000634 RID: 1588
		Yuv = 1,
		/// <summary>
		///       BGR colorspace
		///       </summary>
		// Token: 0x04000635 RID: 1589
		Bgr = 0
	}
}
