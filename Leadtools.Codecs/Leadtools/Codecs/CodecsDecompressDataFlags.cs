using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the state of the decompression engine. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x020001FB RID: 507
	[Flags]
	public enum CodecsDecompressDataFlags
	{
		/// <summary>
		///       Undefined.
		///       </summary>
		// Token: 0x040006AC RID: 1708
		None = 0,
		/// <summary>
		///       Completed.
		///       </summary>
		// Token: 0x040006AD RID: 1709
		Complete = 3,
		/// <summary>
		///       Stopped.
		///       </summary>
		// Token: 0x040006AE RID: 1710
		End = 2,
		/// <summary>
		///       Started.
		///       </summary>
		// Token: 0x040006AF RID: 1711
		Start = 1
	}
}
