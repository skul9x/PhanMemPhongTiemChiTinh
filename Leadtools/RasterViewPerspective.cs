using System;

namespace Leadtools
{
	/// <summary>Indicates the view perspective of the image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x0200022B RID: 555
	public enum RasterViewPerspective
	{
		/// <summary>
		///   <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> Same as <strong>RightBottom</strong>, which is <strong>BottomLeft</strong> rotated clockwise by 270 degrees.
		///       </summary>
		// Token: 0x0400061F RID: 1567
		BottomLeft270 = 7,
		/// <summary>
		///   <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> First row is the right side, first column is the bottom side.
		///       </summary>
		// Token: 0x04000620 RID: 1568
		RightBottom = 7,
		/// <summary>
		///   <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> Same as <strong>LeftTop</strong>, which is <strong>BottomLeft</strong> rotated clockwise by 90 degrees.
		///       </summary>
		// Token: 0x04000621 RID: 1569
		BottomLeft90 = 5,
		/// <summary>
		///   <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> First row is the left side, first column is the top side.
		///       </summary>
		// Token: 0x04000622 RID: 1570
		LeftTop = 5,
		/// <summary>
		///   <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> Same as <strong>LeftBottom</strong>, which is <strong>TopLeft</strong> rotated clockwise by 270 degrees.
		///       </summary>
		// Token: 0x04000623 RID: 1571
		TopLeft270 = 8,
		/// <summary>
		///   <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> First row is the left side, first column is top side.
		///       </summary>
		// Token: 0x04000624 RID: 1572
		LeftBottom = 8,
		/// <summary>
		///   <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> Same as <strong>RightTop</strong>, which is <strong>TopLeft</strong> rotated clockwise by 90 degrees.
		///       </summary>
		// Token: 0x04000625 RID: 1573
		TopLeft90 = 6,
		/// <summary>
		///   <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> First row is the right side, first column is top side.
		///       </summary>
		// Token: 0x04000626 RID: 1574
		RightTop = 6,
		/// <summary>
		///   <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> Same as <strong>BottomRight</strong>, which is <strong>TopLeft</strong> rotated clockwise by 180 degrees.
		///       </summary>
		// Token: 0x04000627 RID: 1575
		TopLeft180 = 3,
		/// <summary>
		///   <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> First row is the right side, first column is the bottom side.
		///       </summary>
		// Token: 0x04000628 RID: 1576
		BottomRight = 3,
		/// <summary>
		///   <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> Same as <strong>TopLeft</strong>, which is <strong>BottomLeft</strong> rotated clockwise by 180 degrees.
		///       </summary>
		// Token: 0x04000629 RID: 1577
		BottomLeft180 = 2,
		/// <summary>
		///   <see cref="T:Leadtools.Topics.RasterProDocMed">(Document/Medical only)</see> First row is the right side, first column is top side.
		///       </summary>
		// Token: 0x0400062A RID: 1578
		TopRight = 2,
		/// <summary>
		///       Bottom-left of image is first in memory.
		///       </summary>
		// Token: 0x0400062B RID: 1579
		BottomLeft = 4,
		/// <summary>
		///       Top-left of image is first in memory.
		///       </summary>
		// Token: 0x0400062C RID: 1580
		TopLeft = 1
	}
}
