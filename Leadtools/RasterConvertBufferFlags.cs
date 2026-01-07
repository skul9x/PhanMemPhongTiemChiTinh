using System;

namespace Leadtools
{
	/// <summary>Options for the <see cref="M:Leadtools.RasterBufferConverter.Convert(System.Byte[],System.Int32,System.Int32,System.Int32,System.Int32,Leadtools.RasterByteOrder,Leadtools.RasterByteOrder,Leadtools.RasterColor[],Leadtools.RasterColor[],System.Int32,System.Int32,System.Int32,Leadtools.RasterConvertBufferFlags)">RasterBufferConverter.Convert</see> method. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <noexample />
	// Token: 0x02000295 RID: 661
	[Flags]
	public enum RasterConvertBufferFlags
	{
		/// <summary>
		///       Initialize the alpha values when destination buffer is 32 or 64 bits or pixels
		///       </summary>
		// Token: 0x04000A84 RID: 2692
		AlphaInit = 32,
		/// <summary>
		///       LowBit and HighBit apply to the destination image
		///       </summary>
		// Token: 0x04000A85 RID: 2693
		DestinationUseBits = 8,
		/// <summary>
		///       LowBit and HighBit apply to the source image
		///       </summary>
		// Token: 0x04000A86 RID: 2694
		SourceUseBits = 4,
		/// <summary>
		///       Destination buffer has grayscale data
		///       </summary>
		// Token: 0x04000A87 RID: 2695
		DestinationGray = 2,
		/// <summary>
		///       Source buffer has grayscale data
		///       </summary>
		// Token: 0x04000A88 RID: 2696
		SourceGray = 1,
		/// <summary>
		///       Default
		///       </summary>
		// Token: 0x04000A89 RID: 2697
		None = 0
	}
}
