using System;

namespace Leadtools
{
	/// <summary>Indicates the compression type for the image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x02000231 RID: 561
	public enum RasterCompression
	{
		/// <summary>
		///       Image data is compressed in memory using LEAD propriatary compression.
		///       </summary>
		// Token: 0x04000654 RID: 1620
		Super = 2,
		/// <summary>
		///       Image data is RLE compressed in memory.
		///       </summary>
		// Token: 0x04000655 RID: 1621
		Rle = 1,
		/// <summary>
		///       Image data is not compressed in memory.
		///       </summary>
		// Token: 0x04000656 RID: 1622
		None = 0
	}
}
