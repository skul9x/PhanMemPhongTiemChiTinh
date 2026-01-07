using System;

namespace Leadtools
{
	/// <summary>Indicates the type of memory to allocate. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       For more information, refer to <see cref="T:Leadtools.Topics.MemoryStorageTypesForImages">Memory Storage Types for Images</see>.
	///       </remarks>
	/// <noexample />
	// Token: 0x0200022F RID: 559
	[Flags]
	public enum RasterMemoryFlags
	{
		/// <summary>
		///   <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> Use a Silverlight <see cref="F:Leadtools.RasterMemoryFlags.WriteableBitmap" /> for memory storage.<br /><strong>This option works only for 32-bit images.<br />This is supported only in LEADTOOLS for Silverlight.</strong>.
		///       </summary>
		// Token: 0x04000646 RID: 1606
		WriteableBitmap = 2048,
		/// <summary>
		///   <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> Allocate a CMP-compressed image. You can use this flag with <strong>None</strong> or <strong>NoDisk</strong>. <strong>This is currently not supported by LEADTOOLS for Silverlight.</strong></summary>
		// Token: 0x04000647 RID: 1607
		SuperCompressed = 1024,
		/// <summary>
		///   <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> Allocate an RLE-compressed image. You can use this flag with <strong>None</strong> or <strong>NoDisk</strong>. For more information, refer to Speeding Up 1-Bit Documents. <strong>This is currently not supported by LEADTOOLS for Silverlight.</strong></summary>
		// Token: 0x04000648 RID: 1608
		Compressed = 512,
		/// <summary>
		///       Do not swap to disk using LEAD virtual memory. Windows virtual memory is not affected.
		///       </summary>
		// Token: 0x04000649 RID: 1609
		NoDisk = 256,
		/// <summary>
		///       Do not use managed memory. Swap to disk only. <strong>This is currently not supported by LEADTOOLS for Silverlight.</strong>
		///       If the image is allocated as Disk, then the image should not be used in multiple threads.
		///       </summary>
		// Token: 0x0400064A RID: 1610
		Disk = 128,
		/// <summary>
		///       Do not allow tiled images.
		///       </summary>
		// Token: 0x0400064B RID: 1611
		NoTiled = 8,
		/// <summary>
		///       Create an image where the data pointers are maintained in tiles, useful for very large images. <strong>This is currently not supported by LEADTOOLS for Silverlight.</strong></summary>
		// Token: 0x0400064C RID: 1612
		Tiled = 4,
		/// <summary>
		///   <para>Create an image where the user maintains the data pointer.</para>
		///   <para>Some image processing commands, such as <see cref="T:Leadtools.ImageProcessing.RotateCommand" /> and
		///       <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" />, need to re-allocate the image data. If you create a bitmap with
		///       <see cref="T:Leadtools.RasterMemoryFlags">RasterMemoryFlags.User</see>, and pass it to these command, they will change the bitmap
		///       to <see cref="T:Leadtools.RasterMemoryFlags">RasterMemoryFlags.Conventional</see> and re-allocate memory.  Your original memory will no
		///       longer be used.</para>
		/// </summary>
		// Token: 0x0400064D RID: 1613
		User = 2,
		/// <summary>
		///       Use conventional memory.
		///       </summary>
		// Token: 0x0400064E RID: 1614
		Conventional = 1,
		/// <summary>
		///       No flags.
		///       </summary>
		// Token: 0x0400064F RID: 1615
		None = 0
	}
}
