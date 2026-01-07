using System;

namespace Leadtools
{
	/// <summary>Indicates the dithering method used for the image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x0200022D RID: 557
	public enum RasterDitheringMethod
	{
		/// <summary>
		///       Clustered dithering
		///       </summary>
		// Token: 0x04000634 RID: 1588
		Clustered = 8,
		/// <summary>
		///       Ordered dithering, which is faster than other methods but is lower in quality
		///       </summary>
		// Token: 0x04000635 RID: 1589
		Ordered = 7,
		/// <summary>
		///       Jarvis method
		///       </summary>
		// Token: 0x04000636 RID: 1590
		Jarvis = 6,
		/// <summary>
		///       Stevenson-Arce method
		///       </summary>
		// Token: 0x04000637 RID: 1591
		StevensonArce = 5,
		/// <summary>
		///       Sierra method
		///       </summary>
		// Token: 0x04000638 RID: 1592
		Sierra = 4,
		/// <summary>
		///       Burkes method
		///       </summary>
		// Token: 0x04000639 RID: 1593
		Burkes = 3,
		/// <summary>
		///       Stucki method
		///       </summary>
		// Token: 0x0400063A RID: 1594
		Stucki = 2,
		/// <summary>
		///       Floyd-Steinberg method
		///       </summary>
		// Token: 0x0400063B RID: 1595
		FloydStein = 1,
		/// <summary>
		///       No dithering
		///       </summary>
		// Token: 0x0400063C RID: 1596
		None = 0
	}
}
