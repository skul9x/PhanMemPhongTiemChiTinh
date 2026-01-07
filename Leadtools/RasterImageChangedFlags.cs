using System;

namespace Leadtools
{
	/// <summary>Indicates the type(s) of change that has occurred in a <see cref="T:Leadtools.RasterImage">RasterImage</see>. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x0200022A RID: 554
	[Flags]
	public enum RasterImageChangedFlags
	{
		/// <summary>
		///       Image data changed
		///       </summary>
		// Token: 0x040005FF RID: 1535
		Data = 1,
		/// <summary>
		///       Format changedd
		///       </summary>
		// Token: 0x04000600 RID: 1536
		Format = 134217728,
		/// <summary>
		///       Tag changed
		///       </summary>
		// Token: 0x04000601 RID: 1537
		Tag = 8388608,
		/// <summary>
		///       Region changed
		///       </summary>
		// Token: 0x04000602 RID: 1538
		Region = 128,
		/// <summary>
		///       Dimension (width and/or height) changed
		///       </summary>
		// Token: 0x04000603 RID: 1539
		Size = 2,
		// Token: 0x04000604 RID: 1540
		LinkImage = 1073741824,
		// Token: 0x04000605 RID: 1541
		PremultiplyAlpha = 536870912,
		/// <summary>
		///       Any of the Animation properties has changed
		///       </summary>
		// Token: 0x04000606 RID: 1542
		AnimationProperties = 268435456,
		/// <summary>
		///       Geo keys changed
		///       </summary>
		// Token: 0x04000607 RID: 1543
		GeoKey = 67108864,
		/// <summary>
		///       Marker changed
		///       </summary>
		// Token: 0x04000608 RID: 1544
		Marker = 33554432,
		/// <summary>
		///       Comment changed
		///       </summary>
		// Token: 0x04000609 RID: 1545
		Comment = 16777216,
		/// <summary>
		///       Number of pages changed
		///       </summary>
		// Token: 0x0400060A RID: 1546
		PageCount = 4194304,
		/// <summary>
		///       Current page changed
		///       </summary>
		// Token: 0x0400060B RID: 1547
		Page = 2097152,
		/// <summary>
		///       Animation play parameters changed
		///       </summary>
		// Token: 0x0400060C RID: 1548
		PlayParameters = 524288,
		/// <summary>
		///       Overlay information changed
		///       </summary>
		// Token: 0x0400060D RID: 1549
		OverlaysInfo = 262144,
		/// <summary>
		///       Transparent color changed
		///       </summary>
		// Token: 0x0400060E RID: 1550
		TransparentColor = 131072,
		/// <summary>
		///       Use of paint palette lookup table (LUT) changed
		///       </summary>
		// Token: 0x0400060F RID: 1551
		UsePaintLookupTable = 65536,
		/// <summary>
		///       Use of palette lookup table (LUT) changed
		///       </summary>
		// Token: 0x04000610 RID: 1552
		UseLookupTable = 32768,
		/// <summary>
		///       Dithering method changed
		///       </summary>
		// Token: 0x04000611 RID: 1553
		DitheringMethod = 16384,
		/// <summary>
		///       Paint Parameters changed
		///       </summary>
		// Token: 0x04000612 RID: 1554
		PaintParameters = 8192,
		/// <summary>
		///       Paint lookup table (LUT) changed
		///       </summary>
		// Token: 0x04000613 RID: 1555
		PaintLookupTable = 4096,
		/// <summary>
		///       For internal use
		///       </summary>
		// Token: 0x04000614 RID: 1556
		NoRegionClip = 2048,
		/// <summary>
		///       Minimum value and/or maximum value changed
		///       </summary>
		// Token: 0x04000615 RID: 1557
		MinMaxValue = 1024,
		/// <summary>
		///       Low bit and/or High bit changed
		///       </summary>
		// Token: 0x04000616 RID: 1558
		LowHighBit = 512,
		/// <summary>
		///       Resolution (DPI) changed
		///       </summary>
		// Token: 0x04000617 RID: 1559
		Resolution = 256,
		/// <summary>
		///       Palette lookup table (LUT) changed
		///       </summary>
		// Token: 0x04000618 RID: 1560
		LookupTablePalette = 64,
		/// <summary>
		///       Palette changed
		///       </summary>
		// Token: 0x04000619 RID: 1561
		Palette = 32,
		/// <summary>
		///       Color order changed
		///       </summary>
		// Token: 0x0400061A RID: 1562
		Order = 16,
		/// <summary>
		///       View perspective changed
		///       </summary>
		// Token: 0x0400061B RID: 1563
		ViewPerspective = 8,
		/// <summary>
		///       Bits/Pixel changed
		///       </summary>
		// Token: 0x0400061C RID: 1564
		BitsPerPixel = 4,
		/// <summary>
		///       No change
		///       </summary>
		// Token: 0x0400061D RID: 1565
		None = 0
	}
}
