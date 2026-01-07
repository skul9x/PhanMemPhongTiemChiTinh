using System;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides a callback method that gets called when compressed data is available. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <param name="width">The image being compressed width in pixels.</param>
	/// <param name="height">The image being compressed height in pixels.</param>
	/// <param name="bitsPerPixel">The image being compressed bits/pixel value.</param>
	/// <param name="order">The image being compressed byte order.</param>
	/// <param name="viewPerspective">The image being compressed view perspective value.</param>
	/// <param name="buffer">A pointer to the memory buffer containing compressed data.</param>
	/// <returns>true to continue compressing the data, false to abort.</returns>
	/// <remarks>
	///       The <see cref="T:Leadtools.Codecs.CodecsCompressDataCallback" /> delegate is passed to
	///       <see cref="M:Leadtools.Codecs.RasterCodecs.StartCompress(System.Int32,System.Int32,System.Int32,Leadtools.RasterByteOrder,Leadtools.RasterViewPerspective,System.Int32,System.Byte[],System.Int32,System.Int32,Leadtools.Codecs.CodecsCompression,Leadtools.Codecs.CodecsCompressDataCallback)">RasterCodecs.StartCompress</see> and will get called compressed data is available.
	///       </remarks>
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartCompress(System.Int32,System.Int32,System.Int32,Leadtools.RasterByteOrder,Leadtools.RasterViewPerspective,System.Int32,System.Byte[],System.Int32,System.Int32,Leadtools.Codecs.CodecsCompression,Leadtools.Codecs.CodecsCompressDataCallback)">RasterCodecs.StartCompress</see>.</example>
	// Token: 0x02000216 RID: 534
	// (Invoke) Token: 0x06000611 RID: 1553
	[return: MarshalAs(UnmanagedType.U1)]
	public delegate bool CodecsCompressDataCallback(int width, int height, int bitsPerPixel, RasterByteOrder order, RasterViewPerspective viewPerspective, RasterNativeBuffer buffer);
}
