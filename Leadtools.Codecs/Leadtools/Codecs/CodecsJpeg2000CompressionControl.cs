using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the compression control method. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
	// Token: 0x0200027F RID: 639
	public enum CodecsJpeg2000CompressionControl
	{
		/// <summary>
		///       Compress the file based on the value of the <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.TargetFileSize" />.
		///       </summary>
		// Token: 0x040008AC RID: 2220
		TargetSize = 2,
		/// <summary>
		///       Compress the file based on the value of the <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.CompressionRatio" />.
		///       </summary>
		// Token: 0x040008AD RID: 2221
		Ratio = 1,
		/// <summary>
		///       Compress the file based on the value of the <see cref="P:Leadtools.Codecs.CodecsJpegSaveOptions.QualityFactor" />.
		///       </summary>
		// Token: 0x040008AE RID: 2222
		QualityFactor = 3,
		/// <summary>
		///       Lossless compression.
		///       </summary>
		// Token: 0x040008AF RID: 2223
		Lossless = 0
	}
}
