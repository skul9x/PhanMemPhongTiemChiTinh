using System;

namespace Leadtools.Codecs
{
	/// <summary>Describes whether this is the first or last call of the event, and whether the buffer contains first or last row of image
	///       data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x02000200 RID: 512
	[Flags]
	public enum CodecsLoadImageFlags
	{
		/// <summary>
		///       The data in the buffer is 1-bit compressed data, which you can handle as explained in <see cref="T:FO.Topics.SpeedingUp1BitDocuments">Speeding Up 1-Bit Documents</see>.
		///       </summary>
		// Token: 0x040006CE RID: 1742
		Compressed = 16,
		/// <summary>
		///       Default.
		///       </summary>
		// Token: 0x040006CF RID: 1743
		None = 0,
		/// <summary>
		///       The last row of the buffer is the last row of the image.
		///       </summary>
		// Token: 0x040006D0 RID: 1744
		LastRow = 8,
		/// <summary>
		///       The first row of the buffer is the first row of the image.
		///       </summary>
		// Token: 0x040006D1 RID: 1745
		FirstRow = 4,
		/// <summary>
		///       This is the last pass through a progressive JPEG or CMP file.
		///       </summary>
		// Token: 0x040006D2 RID: 1746
		LastPass = 2,
		/// <summary>
		///       This is the first pass through a progressive JPEG or CMP file.
		///       </summary>
		// Token: 0x040006D3 RID: 1747
		FirstPass = 1
	}
}
