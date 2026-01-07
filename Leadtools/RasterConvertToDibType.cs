using System;

namespace Leadtools
{
	/// <summary>Options for converting image to Windows Device Independent Bitmap (DIB). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x02000232 RID: 562
	public enum RasterConvertToDibType
	{
		/// <summary>
		///       DIB that uses a BITMAPV5HEADER (Introduced in Windows 2000 and Windows 98).
		///       </summary>
		// Token: 0x04000658 RID: 1624
		BitmapV5Header = 2,
		/// <summary>
		///       DIB that uses a BITMAPV4HEADER. (Introduced in Windows 95 and Windows NT 4.0).
		///       </summary>
		// Token: 0x04000659 RID: 1625
		BitmapV4Header = 1,
		/// <summary>
		///       DIB that uses a BITMAPINFOHEADER.
		///       </summary>
		// Token: 0x0400065A RID: 1626
		BitmapInfoHeader = 0
	}
}
