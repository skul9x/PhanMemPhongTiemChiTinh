using System;

namespace Leadtools
{
	/// <summary>Indicates the data type for a metadata tag. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>For more information, refer to <see cref="T:Leadtools.RasterCommentMetadata">RasterCommentMetadataType Enumeration</see>.</para>
	///   <para>For more information, refer to <see cref="T:L.Topics.NotesOnExifData">Notes on Exif Data</see>.</para>
	/// </remarks>
	/// <noexample />
	// Token: 0x0200026E RID: 622
	public enum RasterTagMetadataDataType
	{
		/// <summary>
		///       Rational
		///       </summary>
		// Token: 0x0400099A RID: 2458
		Rational = 10,
		/// <summary>
		///       Unsigned rational
		///       </summary>
		// Token: 0x0400099B RID: 2459
		URational = 5,
		/// <summary>
		///       Undefined
		///       </summary>
		// Token: 0x0400099C RID: 2460
		Undefined = 7,
		/// <summary>
		///       ASCII character string
		///       </summary>
		// Token: 0x0400099D RID: 2461
		Ascii = 2,
		/// <summary>
		///       Double precision float
		///       </summary>
		// Token: 0x0400099E RID: 2462
		Double = 12,
		/// <summary>
		///       Single precision float
		///       </summary>
		// Token: 0x0400099F RID: 2463
		Single = 11,
		/// <summary>
		///       Signed 32-bit integer
		///       </summary>
		// Token: 0x040009A0 RID: 2464
		Int32 = 9,
		/// <summary>
		///       Unsigned 32-bit integer
		///       </summary>
		// Token: 0x040009A1 RID: 2465
		UInt32 = 4,
		/// <summary>
		///       Signed 16-bit integer
		///       </summary>
		// Token: 0x040009A2 RID: 2466
		Int16 = 8,
		/// <summary>
		///       Unsigned 16-bit integer
		///       </summary>
		// Token: 0x040009A3 RID: 2467
		UInt16 = 3,
		/// <summary>
		///       Signed byte
		///       </summary>
		// Token: 0x040009A4 RID: 2468
		SByte = 6,
		/// <summary>
		///       Byte
		///       </summary>
		// Token: 0x040009A5 RID: 2469
		Byte = 1
	}
}
