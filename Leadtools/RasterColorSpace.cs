using System;

namespace Leadtools
{
	/// <summary>Provides support for converting buffered image data from one color space to another. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para>This example will load an image, resizes each line then saves the resized image back to disk.</para>
	///   <code lang="VB">        Public Sub RasterColorSpaceExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    ' load an image
	///    Dim fileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim image As RasterImage = codecs.Load(fileName)
	///
	///    ' Allocate the input buffer for 24-bit RGB data 
	///    Dim inBuffer As Byte() = New Byte(image.Width * 3 - 1) {}
	///
	///    ' Allocate the output buffer for 32-bit CMYK data
	///    Dim outBuffer As Byte() = New Byte(image.Width * 4 - 1) {}
	///
	///    ' Get one row of data from the bitmap
	///    image.Access()
	///    image.GetRow(0, inBuffer, 0, image.BytesPerLine)
	///    image.Release()
	///
	///    ' Convert the data from RGB in inBuffer to CMYK in outBuffer
	///    RasterColorSpace.Convert8(inBuffer, 0, outBuffer, 0, image.Width, RasterColorSpaceFormat8.Rgb, RasterColorSpaceFormat8.Cmyk)
	///
	///    ' Cleanup
	///    image.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void RasterColorSpaceExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    // load an image
	///    string fileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    RasterImage image = codecs.Load(fileName);
	///
	///    // Allocate the input buffer for 24-bit RGB data 
	///    byte[] inBuffer = new byte[image.Width * 3];
	///
	///    // Allocate the output buffer for 32-bit CMYK data
	///    byte[] outBuffer = new byte[image.Width * 4];
	///
	///    // Get one row of data from the bitmap
	///    image.Access();
	///    image.GetRow(0, inBuffer, 0, image.BytesPerLine);
	///    image.Release();
	///
	///    // Convert the data from RGB in inBuffer to CMYK in outBuffer
	///    RasterColorSpace.Convert8(inBuffer, 0, outBuffer, 0, image.Width, RasterColorSpaceFormat8.Rgb, RasterColorSpaceFormat8.Cmyk);
	///
	///    // Cleanup
	///    image.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void RasterColorSpaceExample(RasterImage image)
	/// {
	///    // Allocate the input buffer for 24-bit RGB data 
	///    byte[] inBuffer = new byte[image.Width * 3];
	///    // Allocate the output buffer for 32-bit CMYK data
	///    byte[] outBuffer = new byte[image.Width * 4];
	///
	///    // Get one row of data from the bitmap
	///    image.Access();
	///    image.GetRow(0, inBuffer, 0, image.BytesPerLine);
	///    image.Release();
	///
	///    // Convert the data from RGB in inBuffer to CMYK in outBuffer
	///    RasterColorSpace.Convert8(inBuffer, 0, outBuffer, 0, image.Width, RasterColorSpaceFormat8.Rgb, RasterColorSpaceFormat8.Cmyk);
	///
	///    // Cleanup
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub RasterColorSpaceExample(ByVal image As RasterImage)
	///    ' Allocate the input buffer for 24-bit RGB data 
	///    Dim inBuffer As Byte() = New Byte(image.Width * 3 - 1){}
	///    ' Allocate the output buffer for 32-bit CMYK data
	///    Dim outBuffer As Byte() = New Byte(image.Width * 4 - 1){}
	///
	///    ' Get one row of data from the bitmap
	///    image.Access()
	///    image.GetRow(0, inBuffer, 0, image.BytesPerLine)
	///    image.Release()
	///
	///    ' Convert the data from RGB in inBuffer to CMYK in outBuffer
	///    RasterColorSpace.Convert8(inBuffer, 0, outBuffer, 0, image.Width, RasterColorSpaceFormat8.Rgb, RasterColorSpaceFormat8.Cmyk)
	///
	///    ' Cleanup
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x02000298 RID: 664
	public static class RasterColorSpace
	{
		/// <summary>Converts 8-bit unmanaged image data from one color space to another. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="inBuffer">An unmanaged pointer containing the source image data</param>
		/// <param name="outBuffer">An array of bytes to be filled with the converted image data</param>
		/// <param name="width">Image width, in pixels</param>
		/// <param name="inFormat">The format of the input data</param>
		/// <param name="outFormat">The desired format of the converted data</param>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterColorSpace" />.
		///       </example>
		// Token: 0x06000956 RID: 2390 RVA: 0x00013A84 File Offset: 0x00012E84
		public unsafe static void Convert8(IntPtr inBuffer, IntPtr outBuffer, int width, RasterColorSpaceFormat8 inFormat, RasterColorSpaceFormat8 outFormat)
		{
			byte* ptr = (byte*)outBuffer.ToPointer();
			RasterException.CheckErrorCode(<Module>.L_ConvertColorSpace((byte*)inBuffer.ToPointer(), ptr, width, (int)inFormat, (int)outFormat));
		}

		/// <summary>Converts 8-bit image data from one color space to another. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="inBuffer">An array of bytes containing the source image data</param>
		/// <param name="inBufferOffset">Zero-based index into <paramref name="inBuffer" /></param>
		/// <param name="outBuffer">An array of bytes to be filled with the converted image data</param>
		/// <param name="outBufferOffset">Zero-based index into <paramref name="outBuffer" /></param>
		/// <param name="width">Image width, in pixels</param>
		/// <param name="inFormat">The format of the input data</param>
		/// <param name="outFormat">The desired format of the converted data</param>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterColorSpace" />.
		///       </example>
		// Token: 0x06000957 RID: 2391 RVA: 0x00013A3C File Offset: 0x00012E3C
		public unsafe static void Convert8(byte[] inBuffer, int inBufferOffset, byte[] outBuffer, int outBufferOffset, int width, RasterColorSpaceFormat8 inFormat, RasterColorSpaceFormat8 outFormat)
		{
			ref byte byte& = (inBuffer == null) ? 0L : ref inBuffer[0];
			ref byte byte&2 = (outBuffer == null) ? 0L : ref outBuffer[0];
			byte* ptr = ref byte&2 + outBufferOffset;
			RasterException.CheckErrorCode(<Module>.L_ConvertColorSpace(ref byte& + inBufferOffset, ptr, width, (int)inFormat, (int)outFormat));
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x00013A1C File Offset: 0x00012E1C
		private unsafe static void a(byte* A_0, byte* A_1, int A_2, RasterColorSpaceFormat8 A_3, RasterColorSpaceFormat8 A_4)
		{
			RasterException.CheckErrorCode(<Module>.L_ConvertColorSpace(A_0, A_1, A_2, (int)A_3, (int)A_4));
		}

		/// <summary>Converts 16-bit unmanaged image data from one color space to another. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="inBuffer">An unmanaged pointer containing the source image data</param>
		/// <param name="outBuffer">An array of bytes to be filled with the converted image data</param>
		/// <param name="width">Image width, in pixels</param>
		/// <param name="inFormat">The format of the input data</param>
		/// <param name="outFormat">The desired format of the converted data</param>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterColorSpace" />.
		///       </example>
		// Token: 0x06000959 RID: 2393 RVA: 0x00013A84 File Offset: 0x00012E84
		public unsafe static void Convert16(IntPtr inBuffer, IntPtr outBuffer, int width, RasterColorSpaceFormat16 inFormat, RasterColorSpaceFormat16 outFormat)
		{
			byte* ptr = (byte*)outBuffer.ToPointer();
			RasterException.CheckErrorCode(<Module>.L_ConvertColorSpace((byte*)inBuffer.ToPointer(), ptr, width, (int)inFormat, (int)outFormat));
		}

		/// <summary>Converts 16-bit image data from one color space to another. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="inBuffer">An array of bytes containing the source image data</param>
		/// <param name="inBufferOffset">Zero-based index into <paramref name="inBuffer" /></param>
		/// <param name="outBuffer">An array of bytes to be filled with the converted image data</param>
		/// <param name="outBufferOffset">Zero-based index into <paramref name="outBuffer" /></param>
		/// <param name="width">Image width, in pixels</param>
		/// <param name="inFormat">The format of the input data</param>
		/// <param name="outFormat">The desired format of the converted data</param>
		/// <noremarks />
		/// <example>
		///       For an example, refer to <see cref="T:Leadtools.RasterColorSpace" />.
		///       </example>
		// Token: 0x0600095A RID: 2394 RVA: 0x00013A3C File Offset: 0x00012E3C
		public unsafe static void Convert16(byte[] inBuffer, int inBufferOffset, byte[] outBuffer, int outBufferOffset, int width, RasterColorSpaceFormat16 inFormat, RasterColorSpaceFormat16 outFormat)
		{
			ref byte byte& = (inBuffer == null) ? 0L : ref inBuffer[0];
			ref byte byte&2 = (outBuffer == null) ? 0L : ref outBuffer[0];
			byte* ptr = ref byte&2 + outBufferOffset;
			RasterException.CheckErrorCode(<Module>.L_ConvertColorSpace(ref byte& + inBufferOffset, ptr, width, (int)inFormat, (int)outFormat));
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x00013A1C File Offset: 0x00012E1C
		private unsafe static void a(byte* A_0, byte* A_1, int A_2, RasterColorSpaceFormat16 A_3, RasterColorSpaceFormat16 A_4)
		{
			RasterException.CheckErrorCode(<Module>.L_ConvertColorSpace(A_0, A_1, A_2, (int)A_3, (int)A_4));
		}
	}
}
