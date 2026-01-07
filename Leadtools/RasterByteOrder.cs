using System;

namespace Leadtools
{
	/// <summary>Indicates the color byte order of the image data <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x0200022C RID: 556
	public enum RasterByteOrder
	{
		/// <summary>
		///       Grayscale
		///       </summary>
		// Token: 0x0400062E RID: 1582
		Gray = 2,
		// Token: 0x0400062F RID: 1583
		Rgb565 = 7,
		/// <summary>
		///       ROMM (BGR)
		///       </summary>
		// Token: 0x04000630 RID: 1584
		Romm = 5,
		/// <summary>
		///       BGR (inverse of RGB)
		///       </summary>
		// Token: 0x04000631 RID: 1585
		Bgr = 1,
		/// <summary>
		///       RGB
		///       </summary>
		// Token: 0x04000632 RID: 1586
		Rgb = 0
	}
}
