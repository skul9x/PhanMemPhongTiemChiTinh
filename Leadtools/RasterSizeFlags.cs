using System;

namespace Leadtools
{
	/// <summary>Flags which control the behaviour of image resize methods. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x0200023A RID: 570
	[Flags]
	public enum RasterSizeFlags
	{
		// Token: 0x04000682 RID: 1666
		ScaleToGray = 8,
		/// <summary>
		///       Use bicubic interpolation and averaging to produce a higher quality image. This is slower than <strong>Resample</strong></summary>
		// Token: 0x04000683 RID: 1667
		Bicubic = 4,
		/// <summary>
		///       Use linear interpolation and averaging to produce a higher-quality image
		///       </summary>
		// Token: 0x04000684 RID: 1668
		Resample = 2,
		/// <summary>
		///   <para>
		///     <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> Preserve black objects when making the image smaller. This option
		///       affects only 1-bit, black-and-white images, where it prevents the disappearance of thin lines. You can use a bitwise OR ( | ) to combine
		///       this flag with another one. For example, <c><strong>Resample</strong> | <strong>FavorBlack</strong></c> causes color images to be resampled, 
		///       but applies the favor-black option to 1-bit, black-and-white images.</para>
		///   <para>If you apply this flag to an image that has more than 1 bit per pixel, then the behavior is undefined.</para>
		/// </summary>
		// Token: 0x04000685 RID: 1669
		FavorBlack = 1,
		/// <summary>
		///       Resize normally
		///       </summary>
		// Token: 0x04000686 RID: 1670
		None = 0
	}
}
