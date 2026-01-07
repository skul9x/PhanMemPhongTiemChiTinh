using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the action to take regarding the load/save operation. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x02000207 RID: 519
	public enum CodecsPageEventCommand
	{
		/// <summary>
		///       Abort the process.
		///       </summary>
		// Token: 0x040006F8 RID: 1784
		Stop = 2,
		/// <summary>
		///       Continue normally.
		///       </summary>
		// Token: 0x040006F9 RID: 1785
		Continue = 0,
		/// <summary>
		///       Skip the current page.
		///       </summary>
		// Token: 0x040006FA RID: 1786
		Skip
	}
}
