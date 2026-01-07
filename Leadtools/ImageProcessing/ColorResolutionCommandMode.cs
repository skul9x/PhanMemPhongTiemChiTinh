using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Options for the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommand.Mode">ColorResolutionCommand.Mode</see> property. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x0200027A RID: 634
	public enum ColorResolutionCommandMode
	{
		/// <summary>
		///       Process all pages in the source image.
		///       </summary>
		// Token: 0x04000A68 RID: 2664
		AllPages = 3,
		/// <summary>
		///   <para>Only provide the converted data in the <see cref="E:Leadtools.ImageProcessing.ColorResolutionCommand.Data">ColorResolutionCommand.Data</see> event.</para>
		///   <para>The source image is unchanged and no new, destination image will be created.</para>
		/// </summary>
		// Token: 0x04000A69 RID: 2665
		OnlyData = 2,
		/// <summary>
		///       Create a new image, leaving the source image unchanged.
		///       The <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommand.DestinationImage">ColorResolutionCommand.DestinationImage</see> will hold the converted
		///       <see cref="T:Leadtools.RasterImage" />.
		///       </summary>
		// Token: 0x04000A6A RID: 2666
		CreateDestinationImage = 1,
		/// <summary>
		///       Convert the source image in place (no copy is made).
		///       </summary>
		// Token: 0x04000A6B RID: 2667
		InPlace = 0
	}
}
