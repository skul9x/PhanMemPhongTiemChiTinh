using System;

namespace Leadtools.Codecs
{
	/// <summary>Indicates the desired byte order when loading image files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x020001DE RID: 478
	public enum CodecsLoadByteOrder
	{
		/// <summary>
		///       Load the image as red, green, blue OR as a 12 or 16-bit grayscale image OR as ROMM. ROMM only supports 24 and 48-bit color
		///       images.
		///       </summary>
		// Token: 0x04000637 RID: 1591
		BgrOrGrayOrRomm = 6,
		/// <summary>
		///       ROMM order. ROMM only supports 24 and 48-bit images.
		///       </summary>
		// Token: 0x04000638 RID: 1592
		Romm = 5,
		/// <summary>
		///       Load the image as blue, green, red OR as a 12 or 16-bit grayscale image.
		///       </summary>
		// Token: 0x04000639 RID: 1593
		BgrOrGray = 4,
		/// <summary>
		///       Load the image as red, green, blue OR as a 12 or 16-bit grayscale image.
		///       </summary>
		// Token: 0x0400063A RID: 1594
		RgbOrGray = 3,
		/// <summary>
		///       12 or 16-bit grayscale image.
		///       </summary>
		// Token: 0x0400063B RID: 1595
		Gray = 2,
		/// <summary>
		///       Blue-green-red order.
		///       </summary>
		// Token: 0x0400063C RID: 1596
		Bgr = 1,
		/// <summary>
		///       Red-green-blue order.
		///       </summary>
		// Token: 0x0400063D RID: 1597
		Rgb = 0
	}
}
