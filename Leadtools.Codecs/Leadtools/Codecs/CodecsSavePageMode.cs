using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the operation to perform when saving multipage files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x020001E0 RID: 480
	public enum CodecsSavePageMode
	{
		/// <summary>
		///       Overwrite the entire file.
		///       </summary>
		// Token: 0x04000642 RID: 1602
		Overwrite = 3,
		/// <summary>
		///       Replace the page at the specified index.
		///       </summary>
		// Token: 0x04000643 RID: 1603
		Replace = 2,
		/// <summary>
		///       Append the page to the end of the file.
		///       </summary>
		// Token: 0x04000644 RID: 1604
		Append = 0,
		/// <summary>
		///       Insert the page at the specified index.
		///       </summary>
		// Token: 0x04000645 RID: 1605
		Insert
	}
}
