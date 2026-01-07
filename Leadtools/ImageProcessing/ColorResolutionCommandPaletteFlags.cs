using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Palette options, for the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommand.PaletteFlags">ColorResolutionCommand.PaletteFlags</see> property. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The palette options are useful only when the resulting image requires a palette (when it is 8 bits per pixel or less).</para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.IntroductionPaletteHandling">Introduction: Palette Handling</see>.</para>
	/// </remarks>
	/// <noexample />
	// Token: 0x02000279 RID: 633
	[Flags]
	public enum ColorResolutionCommandPaletteFlags
	{
		/// <summary>
		///       Default.
		///       </summary>
		// Token: 0x04000A5E RID: 2654
		None = 0,
		/// <summary>
		///       Insert the Windows system palette.
		///       </summary>
		// Token: 0x04000A5F RID: 2655
		Identity = 8,
		/// <summary>
		///       Give colors that occur frequently in the image palette entries of their own in the optimized palette.
		///       </summary>
		// Token: 0x04000A60 RID: 2656
		FavorPureColors = 1024,
		/// <summary>
		///       Use with <strong>Optimized</strong> to use a slower but more accurate matching process.
		///       </summary>
		// Token: 0x04000A61 RID: 2657
		SlowMatch = 512,
		/// <summary>
		///       Use the fixed palette that is employed by Netscape Navigator and by Microsoft Internet Explorer.
		///       </summary>
		// Token: 0x04000A62 RID: 2658
		Netscape = 64,
		/// <summary>
		///       Use a predefined table to speed conversion using your own palette. Refer to <see cref="T:Leadtools.ImageProcessing.RasterUserMatchTable" />.
		///       </summary>
		// Token: 0x04000A63 RID: 2659
		FastMatch = 32,
		/// <summary>
		///       Use the palette specified in <see cref="M:Leadtools.ImageProcessing.ColorResolutionCommand.SetPalette(Leadtools.RasterColor[])">ColorResolutionCommand.SetPalette</see>, without supplying optimized colors.
		///       </summary>
		// Token: 0x04000A64 RID: 2660
		UsePalette = 16,
		/// <summary>
		///       Create an optimized palette, or if you supply a palette in <see cref="M:Leadtools.ImageProcessing.ColorResolutionCommand.SetPalette(Leadtools.RasterColor[])">ColorResolutionCommand.SetPalette</see>, supply optimized
		///       colors for specified entries in the palette.
		///       </summary>
		// Token: 0x04000A65 RID: 2661
		Optimized = 2,
		/// <summary>
		///       Use the LEAD Fixed palette.
		///       </summary>
		// Token: 0x04000A66 RID: 2662
		Fixed = 1
	}
}
