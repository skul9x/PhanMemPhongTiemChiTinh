using System;

namespace Leadtools
{
	/// <summary>The <see cref="T:Leadtools.RasterImageAnimator" /> state. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///       This enumeration is used as the state of the <see cref="T:Leadtools.RasterImageAnimator" />. It is used as the value of the
	///       <see cref="P:Leadtools.RasterImageAnimator.State">RasterImageAnimator.State</see> property and the return value of the
	///       <see cref="M:Leadtools.RasterImageAnimator.Process">RasterImageAnimator.Process</see> method.
	///       </remarks>
	/// <example>For an example, refer to <see cref="T:Leadtools.RasterImageAnimator" />.</example>
	/// <seealso cref="T:Leadtools.RasterImageAnimator" />
	// Token: 0x0200033B RID: 827
	public enum RasterImageAnimatorState
	{
		/// <summary>
		///       Indicates that the animation is past the last frame in the list (index = number of frames or pages). The animator will loop to index = 0 on the next call with the
		///       state set to <strong>PreRender</strong></summary>
		// Token: 0x04000BA0 RID: 2976
		End = 10,
		/// <summary>
		///       Indicates that the current frame has been disposed of. The index is incremented after processing this state
		///       </summary>
		// Token: 0x04000BA1 RID: 2977
		PostDispose = 9,
		/// <summary>
		///       Indicates that the current frame will be disposed of on the next call
		///       </summary>
		// Token: 0x04000BA2 RID: 2978
		PreDispose = 8,
		/// <summary>
		///       Indicates that the animation engine is waiting for user input and a delayed time before moving on to <strong>PreDispose</strong></summary>
		// Token: 0x04000BA3 RID: 2979
		WaitInputDelay = 7,
		/// <summary>
		///       Indicates that the animation engine is waiting for a delayed time before moving on to <strong>PreDispose</strong></summary>
		// Token: 0x04000BA4 RID: 2980
		WaitDelay = 6,
		/// <summary>
		///       Indicates that the animation engine is waiting for user input before moving on to <strong>PreDispose</strong></summary>
		// Token: 0x04000BA5 RID: 2981
		WaitInput = 5,
		/// <summary>
		///       Indicates that a frame is in the midst of being rendered to the target image
		///       </summary>
		// Token: 0x04000BA6 RID: 2982
		PostRender = 4,
		/// <summary>
		///       Indicates that a frame has been rendered to the target image
		///       </summary>
		// Token: 0x04000BA7 RID: 2983
		Render = 3,
		/// <summary>
		///       Indicates that the current frame will be rendered to the target image on the next call
		///       </summary>
		// Token: 0x04000BA8 RID: 2984
		PreRender = 2,
		/// <summary>
		///       Indicates that the target image has been cleared
		///       </summary>
		// Token: 0x04000BA9 RID: 2985
		PostClear = 1,
		/// <summary>
		///       The initial state of the animation (index = -1). The target image will be cleared to the
		///       <see cref="P:Leadtools.RasterImage.AnimationBackground">RasterImage.AnimationBackground</see> color of the current frame on the next call
		///       </summary>
		// Token: 0x04000BAA RID: 2986
		PreClear = 0
	}
}
