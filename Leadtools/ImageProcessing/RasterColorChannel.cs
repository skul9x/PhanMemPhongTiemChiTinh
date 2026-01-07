using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Indicates the channel that will be used in image processing methods. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x02000278 RID: 632
	public enum RasterColorChannel
	{
		/// <summary>
		///       Blue channel only.
		///       </summary>
		// Token: 0x04000A59 RID: 2649
		Blue = 3,
		/// <summary>
		///       Green channel only.
		///       </summary>
		// Token: 0x04000A5A RID: 2650
		Green = 2,
		/// <summary>
		///       Red channel only.
		///       </summary>
		// Token: 0x04000A5B RID: 2651
		Red = 1,
		/// <summary>
		///       All channels.
		///       </summary>
		// Token: 0x04000A5C RID: 2652
		Master = 0
	}
}
