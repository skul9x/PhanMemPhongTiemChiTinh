using System;

namespace Leadtools
{
	/// <summary>Indicates the data type for a metadata comment. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>For more information, refer to <see cref="T:L.Topics.IPTCComments">IPTC Comments</see>.</para>
	///   <para>For more information, refer to <see cref="T:L.Topics.JPEGAndLEADFileComments">JPEG and LEAD File Comments</see>.</para>
	/// </remarks>
	/// <noexample />
	// Token: 0x0200026F RID: 623
	public enum RasterCommentMetadataDataType
	{
		/// <summary>
		///       Rational
		///       </summary>
		// Token: 0x040009A7 RID: 2471
		Rational = 2,
		/// <summary>
		///       Unsigned rational
		///       </summary>
		// Token: 0x040009A8 RID: 2472
		URational = 1,
		/// <summary>
		///       ASCII character string
		///       </summary>
		// Token: 0x040009A9 RID: 2473
		Ascii = 0,
		/// <summary>
		///       16-bit integer
		///       </summary>
		// Token: 0x040009AA RID: 2474
		Int16 = 4,
		/// <summary>
		///       Byte
		///       </summary>
		// Token: 0x040009AB RID: 2475
		Byte = 3
	}
}
