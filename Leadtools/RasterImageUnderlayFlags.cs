using System;

namespace Leadtools
{
	/// <summary>Indicators of how the underlying image is to be positioned. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The underlying image can either be stretched or tiled to fill the target image, as shown in the following illustration:</para>
	///   <para>
	///     <img src="Underlay.gif" />
	///   </para>
	/// </remarks>
	/// <noexample />
	// Token: 0x02000233 RID: 563
	[Flags]
	public enum RasterImageUnderlayFlags
	{
		/// <summary>
		///       Stretch the underlay to fit the dimensions of the target image
		///       </summary>
		// Token: 0x0400065C RID: 1628
		Stretch = 1,
		/// <summary>
		///       Tile the underlay. This repeats the underlying image, so that it fills the target image. This function does not do any resizing; you are responsible for the size of the tiles
		///       </summary>
		// Token: 0x0400065D RID: 1629
		None = 0
	}
}
