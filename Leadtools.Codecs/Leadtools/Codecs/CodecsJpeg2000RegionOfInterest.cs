using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates which region of interest to use. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ProgrammingWithJpeg2000Features">Programming With JPEG 2000 Features</seealso>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsJpeg2000Options" />.</example>
	// Token: 0x02000281 RID: 641
	public enum CodecsJpeg2000RegionOfInterest
	{
		/// <summary>
		///       Use the region specified by <see cref="P:Leadtools.Codecs.CodecsJpeg2000SaveOptions.RegionOfInterestRectangle" />.
		///       </summary>
		// Token: 0x040008B7 RID: 2231
		UseOptionRectangle = 1,
		/// <summary>
		///       Use the region stored in the <see cref="T:Leadtools.RasterImage" />.
		///       </summary>
		// Token: 0x040008B8 RID: 2232
		UseLeadRegion = 0
	}
}
