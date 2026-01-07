using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Flags for the <see cref="P:Leadtools.ImageProcessing.RotateCommand.Flags">RotateCommand.Flags</see> property. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>
	///     <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Resample</see> and <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags..Bicubic</see> can be combined
	///       with <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Resize</see>, but they can not be combined with each other. Therefore, you can pass
	///       <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Resample</see> Or <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Resize</see>,
	///       but not <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Resample</see> | <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags..Bicubic</see>.</para>
	///   <para>If <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Resize</see> is set, then the image is resized. Otherwise, the image is cropped.</para>
	/// </remarks>
	/// <noexample />
	// Token: 0x020002C7 RID: 711
	[Flags]
	public enum RotateCommandFlags
	{
		/// <summary>
		///       Perform bicubic interpolation when rotating.
		///       </summary>
		// Token: 0x04000B44 RID: 2884
		Bicubic = 4,
		/// <summary>
		///        Perform bilinear interpolation when rotating.
		///       </summary>
		// Token: 0x04000B45 RID: 2885
		Resample = 2,
		/// <summary>
		///       Default, do not resize the image, crop it.
		///       </summary>
		// Token: 0x04000B46 RID: 2886
		None = 0,
		/// <summary>
		///       Size resulting image as needed.
		///       </summary>
		// Token: 0x04000B47 RID: 2887
		Resize = 1
	}
}
