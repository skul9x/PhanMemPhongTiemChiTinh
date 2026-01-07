using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the overlay callback mode. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x020001E1 RID: 481
	public enum CodecsOverlayCallbackMode
	{
		/// <summary>
		///       Try to load the overlay image from disk. If the load fails, there is no overlay.
		///       </summary>
		// Token: 0x04000647 RID: 1607
		LoadOnly = 4,
		/// <summary>
		///       Call the <see cref="T:Leadtools.Codecs.CodecsOverlayCallback" /> method. If there is no <see cref="T:Leadtools.Codecs.CodecsOverlayCallback" /> method passed, there
		///       is no overlay image.
		///       </summary>
		// Token: 0x04000648 RID: 1608
		CallOnly = 3,
		/// <summary>
		///       First, call the <see cref="T:Leadtools.Codecs.CodecsOverlayCallback" /> method. If the handler did not supply an overlay image, try loading the
		///       overlay image from disk.
		///       </summary>
		// Token: 0x04000649 RID: 1609
		CallLoad = 2,
		/// <summary>
		///       First, try loading the overlay image from disk. If the load fails, the <see cref="T:Leadtools.Codecs.CodecsOverlayCallback" /> method will be
		///       asked to provide the overlay image.
		///       </summary>
		// Token: 0x0400064A RID: 1610
		LoadCall = 1
	}
}
