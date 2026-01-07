using System;

namespace Leadtools
{
	/// <summary>Indicates the kind of grayscale palette, if any, that an image has. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x02000229 RID: 553
	public enum RasterGrayscaleMode
	{
		/// <summary>
		///       Unordered grayscale
		///       </summary>
		// Token: 0x040005FA RID: 1530
		NotOrdered = 3,
		/// <summary>
		///       Reverse ordered grayscale (light to dark)
		///       </summary>
		// Token: 0x040005FB RID: 1531
		OrderedInverse = 2,
		/// <summary>
		///       Normally ordered grayscale (dark to light)
		///       </summary>
		// Token: 0x040005FC RID: 1532
		OrderedNormal = 1,
		/// <summary>
		///       Not grayscale
		///       </summary>
		// Token: 0x040005FD RID: 1533
		None = 0
	}
}
