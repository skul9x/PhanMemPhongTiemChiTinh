using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the state of the page load/save process. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x02000208 RID: 520
	public enum CodecsPageEventState
	{
		/// <summary>
		///       The page has been processed.
		///       </summary>
		// Token: 0x040006FC RID: 1788
		After = 1,
		/// <summary>
		///       The page is about to be processed.
		///       </summary>
		// Token: 0x040006FD RID: 1789
		Before = 0
	}
}
