using System;

namespace Leadtools
{
	/// <summary>Indicates how the range is used to fill and type of the the lookup table and whether it contains signed or unsigned data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       These flags have a <see cref="T:System.FlagsAttribute" /> attribute that allows a bitwise combination of its member values.
	///       <para>You can use a bitwise OR (|) to specify one flag from each group.</para><table><tr><td><b>Group</b></td><td><b>Flags</b></td></tr><tr><td>Flags that indicate how the range is used to fill the LUT</td><td>Inside, Outside</td></tr><tr><td>Flags that indicate the LUT type</td><td>Linear, Exponential, Logarithmic, Sigmoid</td></tr><tr><td>Flags that indicate whether the LUT contains signed or unsigned data</td><td>Signed</td></tr><tr><td>Flag that indicate whether to fill the LUT only using the <paramref name="startColor" /> and <paramref name="endColor" /> colors parameters of <see cref="M:Leadtools.RasterPalette.WindowLevelFillLookupTable(Leadtools.RasterColor[],Leadtools.RasterColor,Leadtools.RasterColor,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,Leadtools.RasterPaletteWindowLevelFlags)" /> as used in DICOM
	///       applications.</td><td>DicomStyle</td></tr></table></remarks>
	/// <noexample />
	// Token: 0x020002A3 RID: 675
	[Flags]
	public enum RasterPaletteWindowLevelFlags
	{
		/// <summary>
		///       Fill using the <paramref name="startColor" /> and <paramref name="endColor" /> parameters of
		///       <see cref="M:Leadtools.RasterPalette.WindowLevelFillLookupTable(Leadtools.RasterColor[],Leadtools.RasterColor,Leadtools.RasterColor,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,Leadtools.RasterPaletteWindowLevelFlags)" /> colors only.
		///       </summary>
		// Token: 0x04000AB9 RID: 2745
		DicomStyle = 4096,
		/// <summary>
		///       Lookup table is sigmoid
		///       </summary>
		// Token: 0x04000ABA RID: 2746
		Sigmoid = 64,
		/// <summary>
		///       Lookup table is logarithmic
		///       </summary>
		// Token: 0x04000ABB RID: 2747
		Logarithmic = 48,
		/// <summary>
		///       Lookup table is exponential
		///       </summary>
		// Token: 0x04000ABC RID: 2748
		Exponential = 32,
		/// <summary>
		///       Lookup table is linear
		///       </summary>
		// Token: 0x04000ABD RID: 2749
		Linear = 16,
		/// <summary>
		///       Fill the LUT below the <paramref name="low" /> and above <paramref name="high" /> parameters of
		///       <see cref="M:Leadtools.RasterPalette.WindowLevelFillLookupTable(Leadtools.RasterColor[],Leadtools.RasterColor,Leadtools.RasterColor,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,System.Int32,Leadtools.RasterPaletteWindowLevelFlags)" /> and everything in between.
		///       </summary>
		// Token: 0x04000ABE RID: 2750
		Outside = 2,
		/// <summary>
		///       Fill the lookup table between Low and High. ( inside the Low...High range )
		///       </summary>
		// Token: 0x04000ABF RID: 2751
		Inside = 1,
		/// <summary>
		///       Default
		///       </summary>
		// Token: 0x04000AC0 RID: 2752
		None = 0,
		/// <summary>
		///       The lookup table data is signed
		///       </summary>
		// Token: 0x04000AC1 RID: 2753
		Signed = 256
	}
}
