using System;

namespace Leadtools
{
	/// <summary>Used for the disposal methods used after rendering each frame in an animated image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The <see cref="T:Leadtools.RasterImageAnimator" /> class will take care of interpreting the value of the disposal method and update the target image accordingly.</para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="P:Leadtools.RasterImage.AnimationOffset">RasterImage.AnimationOffset</see></example>
	/// <seealso cref="P:Leadtools.RasterImage.AnimationWaitUserInput">RasterImage.AnimationWaitUserInput</seealso>
	/// <seealso cref="P:Leadtools.RasterImage.AnimationOffset">RasterImage.AnimationOffset</seealso>
	/// <seealso cref="P:Leadtools.RasterImage.AnimationDelay">RasterImage.AnimationDelay</seealso>
	/// <seealso cref="P:Leadtools.RasterImage.AnimationBackground">RasterImage.AnimationBackground</seealso>
	/// <seealso cref="P:Leadtools.RasterImage.AnimationDisposalMethod">RasterImage.AnimationDisposalMethod</seealso>
	/// <seealso cref="P:Leadtools.RasterImage.AnimationGlobalLoop">RasterImage.AnimationGlobalLoop</seealso>
	/// <seealso cref="P:Leadtools.RasterImage.AnimationGlobalSize">RasterImage.AnimationGlobalSize</seealso>
	/// <seealso cref="P:Leadtools.RasterImage.AnimationGlobalBackground">RasterImage.AnimationGlobalSize</seealso>
	/// <seealso cref="T:Leadtools.RasterImageAnimator">RasterImageAnimator</seealso>
	/// <seealso cref="T:Leadtools.Topics.ImplementingAnimation">Implementing Animation</seealso>
	// Token: 0x0200023B RID: 571
	public enum RasterImageAnimationDisposalMethod
	{
		/// <summary>
		///       Restore the previous frame
		///       </summary>
		// Token: 0x04000688 RID: 1672
		RestorePrevious = 3,
		/// <summary>
		///       Restore the background
		///       </summary>
		// Token: 0x04000689 RID: 1673
		RestoreBackground = 2,
		/// <summary>
		///       Leave the target image as is
		///       </summary>
		// Token: 0x0400068A RID: 1674
		Leave = 1,
		/// <summary>
		///       Do nothing
		///       </summary>
		// Token: 0x0400068B RID: 1675
		None = 0
	}
}
