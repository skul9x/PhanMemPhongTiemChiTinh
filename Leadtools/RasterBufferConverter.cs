using System;

namespace Leadtools
{
	/// <summary>Provides support for converting image data buffers. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para>This example loads an image at 24 bits per pixel, and creates a new image at 16 bits per pixel, and uses the <see cref="M:Leadtools.RasterBufferConverter.Convert(System.Byte[],System.Int32,System.Int32,System.Int32,System.Int32,Leadtools.RasterByteOrder,Leadtools.RasterByteOrder,Leadtools.RasterColor[],Leadtools.RasterColor[],System.Int32,System.Int32,System.Int32,Leadtools.RasterConvertBufferFlags)">Convert method</see> to convert data from 24 bits per pixel to 16 bits per pixel.</para>
	///   <code lang="VB">        Public Sub RasterBufferConverterExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    codecs.ThrowExceptionsOnInvalidImages = True
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_16bits.bmp")
	///
	///    ' Load the image, at 24 bit per pixel.
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName, 24, CodecsLoadByteOrder.Bgr, 1, 1)
	///    Debug.Assert(srcImage.BitsPerPixel = 24)
	///
	///    Dim buffer As Byte() = New Byte(srcImage.BytesPerLine - 1) {}
	///
	///    ' Create a new 16-bit image.
	///    Dim destImage As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, srcImage.Width, srcImage.Height, 16, srcImage.Order, srcImage.ViewPerspective, srcImage.GetPalette(), IntPtr.Zero, 0)
	///
	///    Debug.Assert(destImage.BitsPerPixel = 16)
	///
	///    ' Process each row from src to dest image
	///    srcImage.Access()
	///    destImage.Access()
	///
	///    Dim i As Integer = 0
	///    Do While i &lt; srcImage.Height
	///       srcImage.GetRow(i, buffer, 0, srcImage.BytesPerLine)
	///
	///       RasterBufferConverter.Convert(buffer, 0, srcImage.Width, srcImage.BitsPerPixel, destImage.BitsPerPixel, srcImage.Order, destImage.Order, Nothing, Nothing, 0)
	///
	///       destImage.SetRow(i, buffer, 0, destImage.BytesPerLine)
	///       i += 1
	///    Loop
	///
	///    destImage.Release()
	///    srcImage.Release()
	///
	///    ' Save the destination image back to disk
	///    codecs.Save(destImage, destFileName, RasterImageFormat.Bmp, 16)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	///    destImage.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void RasterBufferConverterExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    codecs.ThrowExceptionsOnInvalidImages = true;
	///
	///    string srcFileName =  Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp"); 
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_16bits.bmp");
	///
	///    // Load the image, at 24 bit per pixel.
	///    RasterImage srcImage = codecs.Load(srcFileName, 24, CodecsLoadByteOrder.Bgr, 1, 1);
	///    Debug.Assert(srcImage.BitsPerPixel == 24);
	///
	///    byte[] buffer  = new byte[srcImage.BytesPerLine];
	///
	///    // Create a new 16-bit image.
	///    RasterImage destImage = new RasterImage(
	///       RasterMemoryFlags.Conventional,
	///       srcImage.Width,
	///       srcImage.Height,
	///       16,
	///       srcImage.Order,
	///       srcImage.ViewPerspective,
	///       srcImage.GetPalette(),
	///       IntPtr.Zero,
	///       0);
	///
	///    Debug.Assert(destImage.BitsPerPixel == 16);
	///
	///    // Process each row from src to dest image
	///    srcImage.Access();
	///    destImage.Access();
	///
	///    for(int i = 0; i &lt; srcImage.Height; i++)
	///    {
	///       srcImage.GetRow(i, buffer, 0, srcImage.BytesPerLine);
	///
	///       RasterBufferConverter.Convert(
	///          buffer,
	///          0,
	///          srcImage.Width,
	///          srcImage.BitsPerPixel,
	///          destImage.BitsPerPixel,
	///          srcImage.Order,
	///          destImage.Order,
	///          null,
	///          null,
	///          0);
	///
	///       destImage.SetRow(i, buffer, 0, destImage.BytesPerLine);
	///    }
	///
	///    destImage.Release();
	///    srcImage.Release();
	///
	///    // Save the destination image back to disk
	///    codecs.Save(destImage, destFileName, RasterImageFormat.Bmp, 16);
	///
	///    // Clean up
	///    srcImage.Dispose();
	///    destImage.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void RasterBufferConverterExample(RasterImage srcImage, Stream destStream)
	/// {
	///    // srcImage should be 24 bits per pixel.
	///    RasterCodecs codecs = new RasterCodecs();
	///    codecs.ThrowExceptionsOnInvalidImages = true;
	///    // Load the image, at 24 bit per pixel.
	///    Debug.Assert(srcImage.BitsPerPixel == 24);
	///
	///    byte[] buffer  = new byte[srcImage.BytesPerLine];
	///
	///    // Create a new 16-bit image.
	///    RasterImage destImage = new RasterImage(
	///       RasterMemoryFlags.Conventional,
	///       srcImage.Width,
	///       srcImage.Height,
	///       16,
	///       srcImage.Order,
	///       srcImage.ViewPerspective,
	///       srcImage.GetPalette(),
	///       null,
	///       0);
	///
	///    Debug.Assert(destImage.BitsPerPixel == 16);
	///
	///    // Process each row from src to dest image
	///    srcImage.Access();
	///    destImage.Access();
	///
	///    for(int i = 0; i &lt; srcImage.Height; i++)
	///    {
	///       srcImage.GetRow(i, buffer, 0, srcImage.BytesPerLine);
	///
	///       RasterBufferConverter.Convert(
	///          buffer,
	///          0,
	///          srcImage.Width,
	///          srcImage.BitsPerPixel,
	///          destImage.BitsPerPixel,
	///          srcImage.Order,
	///          destImage.Order,
	///          null,
	///          null,
	///          0);
	///
	///       destImage.SetRow(i, buffer, 0, destImage.BytesPerLine);
	///    }
	///
	///    destImage.Release();
	///    srcImage.Release();
	///
	///    // Save the destination image back to disk
	///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 16);
	///
	///    // Clean up
	///    srcImage.Dispose();
	///    destImage.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub RasterBufferConverterExample(ByVal srcImage As RasterImage, ByVal destStream As Stream)
	///    ' srcImage should be 24 bits per pixel.
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    codecs.ThrowExceptionsOnInvalidImages = True
	///    ' Load the image, at 24 bit per pixel.
	///    Debug.Assert(srcImage.BitsPerPixel = 24)
	///
	///    Dim buffer As Byte() = New Byte(srcImage.BytesPerLine - 1){}
	///
	///    ' Create a new 16-bit image.
	///    Dim destImage As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, srcImage.Width, srcImage.Height, 16, srcImage.Order, srcImage.ViewPerspective, srcImage.GetPalette(), Nothing, 0)
	///
	///    Debug.Assert(destImage.BitsPerPixel = 16)
	///
	///    ' Process each row from src to dest image
	///    srcImage.Access()
	///    destImage.Access()
	///
	///    Dim i As Integer = 0
	///    Do While i &lt; srcImage.Height
	///       srcImage.GetRow(i, buffer, 0, srcImage.BytesPerLine)
	///
	///       RasterBufferConverter.Convert(buffer, 0, srcImage.Width, srcImage.BitsPerPixel, destImage.BitsPerPixel, srcImage.Order, destImage.Order, Nothing, Nothing, 0)
	///
	///       destImage.SetRow(i, buffer, 0, destImage.BytesPerLine)
	///       i += 1
	///    Loop
	///
	///    destImage.Release()
	///    srcImage.Release()
	///
	///    ' Save the destination image back to disk
	///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 16)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	///    destImage.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x02000294 RID: 660
	public static class RasterBufferConverter
	{
		/// <summary>Converts data in the specified unmanaged memory buffer to the specified bits per pixel and color order. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <keywords>Bits per pixel|Color order|Palette|Resolution|Bit-depth|Color resolution|Grayscale</keywords>
		/// <param name="buffer">The input buffer.</param>
		/// <param name="width">Width in pixels of the input image data.</param>
		/// <param name="inBitsPerPixel">BitsPerPixel of the input image data.</param>
		/// <param name="outBitsPerPixel">BitsPerPixel of the desired output image data.</param>
		/// <param name="inOrder">The input color order.</param>
		/// <param name="outOrder">The output color order.</param>
		/// <param name="inPalette">The palette or 8-bit LUT for the existing data, before conversion. If the input data is not palettized and not grayscale, use NULL.</param>
		/// <param name="outPalette">The palette for the converted data. If the data is converted to 16 or 24 bits per pixel color, use NULL for no palette.</param>
		/// <param name="alpha">The alpha value if the destination bits per pixel contains an alpha component</param>
		/// <remarks>
		///   <para>The conversion uses only one buffer, which must be large enough to hold the data before and after conversion.</para>
		///   <para>Image data that is 8 bits per pixel or less must use a palette, and this method can use such data as input, output, or both.
		///       Therefore, you may need to specify the palette for the input, or for the output, or both.</para>
		///   <para>If either <paramref name="inBitsPerPixel" /> or <paramref name="outBitsPerPixel" /> is 16, <paramref name="flags" /> is used to determine whether the data should be treated as
		///       color or grayscale.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
		/// </remarks>
		/// <example>Refer to <see cref="T:Leadtools.RasterBufferConverter" /> and <see cref="M:Leadtools.RasterBufferConverter.CalculateConvertSize(System.Int32,System.Int32,System.Int32,System.Int32)" /></example>
		/// <seealso cref="T:Leadtools.ImageProcessing.ColorResolutionCommand">ColorResolutionCommand</seealso>
		/// <seealso cref="T:Leadtools.Topics.IntroductionColorResolutionandDithering">Introduction: Color Resolution and Dithering</seealso>
		/// <seealso cref="T:Leadtools.Topics.DitheringMethods">Dithering Methods</seealso>
		/// <seealso cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</seealso>
		// Token: 0x06000944 RID: 2372 RVA: 0x00013428 File Offset: 0x00012828
		public unsafe static void Convert(IntPtr buffer, int width, int inBitsPerPixel, int outBitsPerPixel, RasterByteOrder inOrder, RasterByteOrder outOrder, RasterColor[] inPalette, RasterColor[] outPalette, int alpha)
		{
			RasterBufferConverter.a((byte*)buffer.ToPointer(), width, inBitsPerPixel, outBitsPerPixel, inOrder, outOrder, inPalette, outPalette, alpha);
		}

		/// <summary>Converts data in the specified unmanaged memory buffer to the specified bits per pixel and color order. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <keywords>Bits per pixel|Color order|Palette|Resolution|Bit-depth|Color resolution|Grayscale</keywords>
		/// <param name="buffer">The input buffer.</param>
		/// <param name="width">Width in pixels of the input image data.</param>
		/// <param name="inBitsPerPixel">BitsPerPixel of the input image data.</param>
		/// <param name="outBitsPerPixel">BitsPerPixel of the desired output image data.</param>
		/// <param name="inOrder">The input color order.</param>
		/// <param name="outOrder">The output color order.</param>
		/// <param name="inPalette">The palette or 8-bit LUT for the existing data, before conversion. If the input data is not palettized and not grayscale, use NULL.</param>
		/// <param name="outPalette">The palette for the converted data. If the data is converted to 16 or 24 bits per pixel color, use NULL for no palette.</param>
		/// <param name="lowBit">Value indicating the low bit in the source buffer, if the source buffer contains grayscale data.</param>
		/// <param name="highBit">Value indicating the high bit in the source buffer, if the source buffer contains grayscale data.</param>
		/// <param name="alpha">The alpha value if the destination bits per pixel contains an alpha component</param>
		/// <param name="flags">Flags indicating whether to treat 16 bit data as grayscale or color.</param>
		/// <remarks>
		///   <para>
		///     <strong>Note:</strong> This method will also work for 12 and 16-bit grayscale images, but only in the 
		///       <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Document/Medical Imaging</see> editions.  If you attempt to use this
		///       method with a 12 or 16-bit grayscale image, but you do not have a Medical Imaging edition, it will throw an exception.</para>
		///   <para>The conversion uses only one buffer, which must be large enough to hold the data before and after conversion.</para>
		///   <para>Image data that is 8 bits per pixel or less must use a palette, and this method can use such data as input, output, or both.
		///       Therefore, you may need to specify the palette for the input, or for the output, or both.</para>
		///   <para>If either <paramref name="inBitsPerPixel" /> or <paramref name="outBitsPerPixel" /> is 16, <paramref name="flags" /> is used to determine whether the data should be treated as
		///       color or grayscale.</para>
		///   <para>If nBitsPerPixelSrc is 12, it is assumed to be grayscale.  However, the <paramref name="flags" /> parameter should also reflect that it is
		///       grayscale for future compatibility. If the source is grayscale, <paramref name="inPalette" /> can be set to a palette.  The palette should contain N 
		///       entries.  If the source uses <paramref name="lowBit" /> and <paramref name="highBit" />, then N equals 2 raised to the power of 
		///       (<paramref name="highBit" /> - <paramref name="lowBit" /> + 1).  Otherwise, N equals 2 raised to the power of <paramref name="inBitsPerPixel" />.</para>
		///   <para>The <paramref name="flags" /> parameter supersedes <paramref name="inOrder" /> and <paramref name="outOrder" />.  If you specify <see cref="T:Leadtools.RasterByteOrder">RasterByteOrder.Bgr</see> for
		///       <paramref name="inOrder" />, but use <see cref="T:Leadtools.RasterConvertBufferFlags">RasterConvertBufferFlags.SourceGray</see> in <paramref name="flags" />, it will be assumed that the source buffer
		///       contains grayscale data.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
		/// </remarks>
		/// <example>Refer to <see cref="T:Leadtools.RasterBufferConverter" /> and <see cref="M:Leadtools.RasterBufferConverter.CalculateConvertSize(System.Int32,System.Int32,System.Int32,System.Int32)" /></example>
		/// <seealso cref="T:Leadtools.ImageProcessing.ColorResolutionCommand">ColorResolutionCommand</seealso>
		/// <seealso cref="T:Leadtools.Topics.IntroductionColorResolutionandDithering">Introduction: Color Resolution and Dithering</seealso>
		/// <seealso cref="T:Leadtools.Topics.DitheringMethods">Dithering Methods</seealso>
		/// <seealso cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</seealso>
		// Token: 0x06000945 RID: 2373 RVA: 0x000133FC File Offset: 0x000127FC
		public unsafe static void Convert(IntPtr buffer, int width, int inBitsPerPixel, int outBitsPerPixel, RasterByteOrder inOrder, RasterByteOrder outOrder, RasterColor[] inPalette, RasterColor[] outPalette, int lowBit, int highBit, int alpha, RasterConvertBufferFlags flags)
		{
			RasterBufferConverter.a((byte*)buffer.ToPointer(), width, inBitsPerPixel, outBitsPerPixel, inOrder, outOrder, inPalette, outPalette, lowBit, highBit, alpha, flags);
		}

		/// <summary>Converts data in the specified unmanaged memory buffer to the specified bits per pixel and color order. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <isnew>2/28/2009</isnew>
		/// <keywords>Bits per pixel|Color order|Palette|Resolution|Bit-depth|Color resolution|Grayscale</keywords>
		/// <param name="buffer">The input buffer.</param>
		/// <param name="width">Width in pixels of the input image data.</param>
		/// <param name="inBitsPerPixel">BitsPerPixel of the input image data.</param>
		/// <param name="outBitsPerPixel">BitsPerPixel of the desired output image data.</param>
		/// <param name="inOrder">The input color order.</param>
		/// <param name="outOrder">The output color order.</param>
		/// <param name="inPalette">The palette or 8-bit LUT for the existing data, before conversion. If the input data is not palettized and not grayscale, use NULL.</param>
		/// <param name="outPalette">The palette for the converted data. If the data is converted to 16 or 24 bits per pixel color, use NULL for no palette.</param>
		/// <param name="inPalette16">The 16-bit LUT for the existing data, before conversion. Use NULL for no 16-bit LUT.</param>
		/// <param name="outPalette16">The 16-bit LUT for the converted data. Reserved for future use. Use NULL.</param>
		/// <param name="lowBit">Value indicating the low bit in the source buffer, if the source buffer contains grayscale data.</param>
		/// <param name="highBit">Value indicating the high bit in the source buffer, if the source buffer contains grayscale data.</param>
		/// <param name="alpha">The alpha value if the destination bits per pixel contains an alpha component</param>
		/// <param name="flags">Flags indicating whether to treat 16 bit data as grayscale or color.</param>
		/// <remarks>
		///   <para>
		///     <strong>Note:</strong> This method will also work for 12 and 16-bit grayscale images, but only in the 
		///       <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Document/Medical Imaging</see> editions.  If you attempt to use this
		///       method with a 12 or 16-bit grayscale image, but you do not have a Medical Imaging edition, it will throw an exception.</para>
		///   <para>The conversion uses only one buffer, which must be large enough to hold the data before and after conversion.</para>
		///   <para>Image data that is 8 bits per pixel or less must use a palette, and this method can use such data as input, output, or both.
		///       Therefore, you may need to specify the palette for the input, or for the output, or both.</para>
		///   <para>If either <paramref name="inBitsPerPixel" /> or <paramref name="outBitsPerPixel" /> is 16, <paramref name="flags" /> is used to determine whether the data should be treated as
		///       color or grayscale.</para>
		///   <para>If nBitsPerPixelSrc is 12, it is assumed to be grayscale.  However, the <paramref name="flags" /> parameter should also reflect that it is
		///       grayscale for future compatibility. If the source is grayscale, <paramref name="inPalette" /> can be set to a palette.  The palette should contain N 
		///       entries.  If the source uses <paramref name="lowBit" /> and <paramref name="highBit" />, then N equals 2 raised to the power of 
		///       (<paramref name="highBit" /> - <paramref name="lowBit" /> + 1).  Otherwise, N equals 2 raised to the power of <paramref name="inBitsPerPixel" />.</para>
		///   <para>The <paramref name="flags" /> parameter supersedes <paramref name="inOrder" /> and <paramref name="outOrder" />.  If you specify <see cref="T:Leadtools.RasterByteOrder">RasterByteOrder.Bgr</see> for
		///       <paramref name="inOrder" />, but use <see cref="T:Leadtools.RasterConvertBufferFlags">RasterConvertBufferFlags.SourceGray</see> in <paramref name="flags" />, it will be assumed that the source buffer
		///       contains grayscale data.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
		/// </remarks>
		/// <example>Refer to <see cref="T:Leadtools.RasterBufferConverter" /> and <see cref="M:Leadtools.RasterBufferConverter.CalculateConvertSize(System.Int32,System.Int32,System.Int32,System.Int32)" /></example>
		/// <seealso cref="T:Leadtools.ImageProcessing.ColorResolutionCommand">ColorResolutionCommand</seealso>
		/// <seealso cref="T:Leadtools.Topics.IntroductionColorResolutionandDithering">Introduction: Color Resolution and Dithering</seealso>
		/// <seealso cref="T:Leadtools.Topics.DitheringMethods">Dithering Methods</seealso>
		/// <seealso cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</seealso>
		// Token: 0x06000946 RID: 2374 RVA: 0x000133CC File Offset: 0x000127CC
		public unsafe static void Convert(IntPtr buffer, int width, int inBitsPerPixel, int outBitsPerPixel, RasterByteOrder inOrder, RasterByteOrder outOrder, RasterColor[] inPalette, RasterColor[] outPalette, RasterColor16[] inPalette16, RasterColor16[] outPalette16, int lowBit, int highBit, int alpha, RasterConvertBufferFlags flags)
		{
			RasterBufferConverter.a((byte*)buffer.ToPointer(), width, inBitsPerPixel, outBitsPerPixel, inOrder, outOrder, inPalette, outPalette, inPalette16, outPalette16, lowBit, highBit, alpha, flags);
		}

		/// <summary>Converts data in the specified buffer to the specified bits per pixel and color order. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <keywords>Bits per pixel|Color order|Palette|Resolution|Bit-depth|Color resolution|Grayscale</keywords>
		/// <param name="buffer">The input buffer.</param>
		/// <param name="bufferOffset">The zero-based offset into the <paramref name="buffer" /> where conversion should start.</param>
		/// <param name="width">Width in pixels of the input image data.</param>
		/// <param name="inBitsPerPixel">BitsPerPixel of the input image data.</param>
		/// <param name="outBitsPerPixel">BitsPerPixel of the desired output image data.</param>
		/// <param name="inOrder">The input color order.</param>
		/// <param name="outOrder">The output color order.</param>
		/// <param name="inPalette">The palette or 8-bit LUT for the existing data, before conversion. If the input data is not palettized and not grayscale, use NULL.</param>
		/// <param name="outPalette">The palette for the converted data. If the data is converted to 16 or 24 bits per pixel color, use NULL for no palette.</param>
		/// <param name="alpha">The alpha value if the destination bits per pixel contains an alpha component</param>
		/// <remarks>
		///   <para>The conversion uses only one buffer, which must be large enough to hold the data before and after conversion.</para>
		///   <para>Image data that is 8 bits per pixel or less must use a palette, and this method can use such data as input, output, or both.
		///       Therefore, you may need to specify the palette for the input, or for the output, or both.</para>
		///   <para>If either <paramref name="inBitsPerPixel" /> or <paramref name="outBitsPerPixel" /> is 16, <paramref name="flags" /> is used to determine whether the data should be treated as
		///       color or grayscale.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
		/// </remarks>
		/// <example>Refer to <see cref="T:Leadtools.RasterBufferConverter" /> and <see cref="M:Leadtools.RasterBufferConverter.CalculateConvertSize(System.Int32,System.Int32,System.Int32,System.Int32)" /></example>
		/// <seealso cref="T:Leadtools.ImageProcessing.ColorResolutionCommand">ColorResolutionCommand</seealso>
		/// <seealso cref="T:Leadtools.Topics.IntroductionColorResolutionandDithering">Introduction: Color Resolution and Dithering</seealso>
		/// <seealso cref="T:Leadtools.Topics.DitheringMethods">Dithering Methods</seealso>
		/// <seealso cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</seealso>
		// Token: 0x06000947 RID: 2375 RVA: 0x00013398 File Offset: 0x00012798
		public static void Convert(byte[] buffer, int bufferOffset, int width, int inBitsPerPixel, int outBitsPerPixel, RasterByteOrder inOrder, RasterByteOrder outOrder, RasterColor[] inPalette, RasterColor[] outPalette, int alpha)
		{
			ref byte byte& = (buffer == null) ? 0L : ref buffer[0];
			RasterBufferConverter.a(ref byte& + bufferOffset, width, inBitsPerPixel, outBitsPerPixel, inOrder, outOrder, inPalette, outPalette, alpha);
		}

		/// <summary>Converts data in the specified buffer to the specified bits per pixel and color order. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <keywords>Bits per pixel|Color order|Palette|Resolution|Bit-depth|Color resolution|Grayscale</keywords>
		/// <param name="buffer">The input buffer.</param>
		/// <param name="bufferOffset">The zero-based offset into the <paramref name="buffer" /> where conversion should start.</param>
		/// <param name="width">Width in pixels of the input image data.</param>
		/// <param name="inBitsPerPixel">BitsPerPixel of the input image data.</param>
		/// <param name="outBitsPerPixel">BitsPerPixel of the desired output image data.</param>
		/// <param name="inOrder">The input color order.</param>
		/// <param name="outOrder">The output color order.</param>
		/// <param name="inPalette">The palette or 8-bit LUT for the existing data, before conversion. If the input data is not palettized and not grayscale, use NULL.</param>
		/// <param name="outPalette">The palette for the converted data. If the data is converted to 16 or 24 bits per pixel color, use NULL for no palette.</param>
		/// <param name="lowBit">Value indicating the low bit in the source buffer, if the source buffer contains grayscale data.</param>
		/// <param name="highBit">Value indicating the high bit in the source buffer, if the source buffer contains grayscale data.</param>
		/// <param name="alpha">The alpha value if the destination bits per pixel contains an alpha component</param>
		/// <param name="flags">Flags indicating whether to treat 16 bit data as grayscale or color.</param>
		/// <remarks>
		///   <para>
		///     <strong>Note:</strong> This method will also work for 12 and 16-bit grayscale images, but only in the 
		///       <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Document/Medical Imaging</see> editions.  If you attempt to use this
		///       method with a 12 or 16-bit grayscale image, but you do not have a Medical Imaging edition, it will throw an exception.</para>
		///   <para>The conversion uses only one buffer, which must be large enough to hold the data before and after conversion.</para>
		///   <para>Image data that is 8 bits per pixel or less must use a palette, and this method can use such data as input, output, or both.
		///       Therefore, you may need to specify the palette for the input, or for the output, or both.</para>
		///   <para>If either <paramref name="inBitsPerPixel" /> or <paramref name="outBitsPerPixel" /> is 16, <paramref name="flags" /> is used to determine whether the data should be treated as
		///       color or grayscale.</para>
		///   <para>If nBitsPerPixelSrc is 12, it is assumed to be grayscale.  However, the <paramref name="flags" /> parameter should also reflect that it is
		///       grayscale for future compatibility. If the source is grayscale, <paramref name="inPalette" /> can be set to a palette.  The palette should contain N 
		///       entries.  If the source uses <paramref name="lowBit" /> and <paramref name="highBit" />, then N equals 2 raised to the power of 
		///       (<paramref name="highBit" /> - <paramref name="lowBit" /> + 1).  Otherwise, N equals 2 raised to the power of <paramref name="inBitsPerPixel" />.</para>
		///   <para>The <paramref name="flags" /> parameter supersedes <paramref name="inOrder" /> and <paramref name="outOrder" />.  If you specify <see cref="T:Leadtools.RasterByteOrder">RasterByteOrder.Bgr</see> for
		///       <paramref name="inOrder" />, but use <see cref="T:Leadtools.RasterConvertBufferFlags">RasterConvertBufferFlags.SourceGray</see> in <paramref name="flags" />, it will be assumed that the source buffer
		///       contains grayscale data.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
		/// </remarks>
		/// <example>Refer to <see cref="T:Leadtools.RasterBufferConverter" /> and <see cref="M:Leadtools.RasterBufferConverter.CalculateConvertSize(System.Int32,System.Int32,System.Int32,System.Int32)" /></example>
		/// <seealso cref="T:Leadtools.ImageProcessing.ColorResolutionCommand">ColorResolutionCommand</seealso>
		/// <seealso cref="T:Leadtools.Topics.IntroductionColorResolutionandDithering">Introduction: Color Resolution and Dithering</seealso>
		/// <seealso cref="T:Leadtools.Topics.DitheringMethods">Dithering Methods</seealso>
		/// <seealso cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</seealso>
		// Token: 0x06000948 RID: 2376 RVA: 0x0001335C File Offset: 0x0001275C
		public static void Convert(byte[] buffer, int bufferOffset, int width, int inBitsPerPixel, int outBitsPerPixel, RasterByteOrder inOrder, RasterByteOrder outOrder, RasterColor[] inPalette, RasterColor[] outPalette, int lowBit, int highBit, int alpha, RasterConvertBufferFlags flags)
		{
			ref byte byte& = (buffer == null) ? 0L : ref buffer[0];
			RasterBufferConverter.a(ref byte& + bufferOffset, width, inBitsPerPixel, outBitsPerPixel, inOrder, outOrder, inPalette, outPalette, lowBit, highBit, alpha, flags);
		}

		/// <summary>Converts data in the specified buffer to the specified bits per pixel and color order. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <isnew>2/28/2009</isnew>
		/// <keywords>Bits per pixel|Color order|Palette|Resolution|Bit-depth|Color resolution|Grayscale</keywords>
		/// <param name="buffer">The input buffer.</param>
		/// <param name="bufferOffset">The zero-based offset into the <paramref name="buffer" /> where conversion should start.</param>
		/// <param name="width">Width in pixels of the input image data.</param>
		/// <param name="inBitsPerPixel">BitsPerPixel of the input image data.</param>
		/// <param name="outBitsPerPixel">BitsPerPixel of the desired output image data.</param>
		/// <param name="inOrder">The input color order.</param>
		/// <param name="outOrder">The output color order.</param>
		/// <param name="inPalette">The palette or 8-bit LUT for the existing data, before conversion. If the input data is not palettized and not grayscale, use NULL.</param>
		/// <param name="outPalette">The palette for the converted data. If the data is converted to 16 or 24 bits per pixel color, use NULL for no palette.</param>
		/// <param name="inPalette16">The 16-bit LUT for the existing data, before conversion. Use NULL for no 16-bit LUT.</param>
		/// <param name="outPalette16">The 16-bit LUT for the converted data. Reserved for future use. Use NULL.</param>
		/// <param name="lowBit">Value indicating the low bit in the source buffer, if the source buffer contains grayscale data.</param>
		/// <param name="highBit">Value indicating the high bit in the source buffer, if the source buffer contains grayscale data.</param>
		/// <param name="alpha">The alpha value if the destination bits per pixel contains an alpha component</param>
		/// <param name="flags">Flags indicating whether to treat 16 bit data as grayscale or color.</param>
		/// <remarks>
		///   <para>
		///     <strong>Note:</strong> This method will also work for 12 and 16-bit grayscale images, but only in the 
		///       <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Document/Medical Imaging</see> editions.  If you attempt to use this
		///       method with a 12 or 16-bit grayscale image, but you do not have a Medical Imaging edition, it will throw an exception.</para>
		///   <para>The conversion uses only one buffer, which must be large enough to hold the data before and after conversion.</para>
		///   <para>Image data that is 8 bits per pixel or less must use a palette, and this method can use such data as input, output, or both.
		///       Therefore, you may need to specify the palette for the input, or for the output, or both.</para>
		///   <para>If either <paramref name="inBitsPerPixel" /> or <paramref name="outBitsPerPixel" /> is 16, <paramref name="flags" /> is used to determine whether the data should be treated as
		///       color or grayscale.</para>
		///   <para>If nBitsPerPixelSrc is 12, it is assumed to be grayscale.  However, the <paramref name="flags" /> parameter should also reflect that it is
		///       grayscale for future compatibility. If the source is grayscale, <paramref name="inPalette" /> can be set to a palette.  The palette should contain N 
		///       entries.  If the source uses <paramref name="lowBit" /> and <paramref name="highBit" />, then N equals 2 raised to the power of 
		///       (<paramref name="highBit" /> - <paramref name="lowBit" /> + 1).  Otherwise, N equals 2 raised to the power of <paramref name="inBitsPerPixel" />.</para>
		///   <para>The <paramref name="flags" /> parameter supersedes <paramref name="inOrder" /> and <paramref name="outOrder" />.  If you specify <see cref="T:Leadtools.RasterByteOrder">RasterByteOrder.Bgr</see> for
		///       <paramref name="inOrder" />, but use <see cref="T:Leadtools.RasterConvertBufferFlags">RasterConvertBufferFlags.SourceGray</see> in <paramref name="flags" />, it will be assumed that the source buffer
		///       contains grayscale data.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
		/// </remarks>
		/// <example>Refer to <see cref="T:Leadtools.RasterBufferConverter" /> and <see cref="M:Leadtools.RasterBufferConverter.CalculateConvertSize(System.Int32,System.Int32,System.Int32,System.Int32)" /></example>
		/// <seealso cref="T:Leadtools.ImageProcessing.ColorResolutionCommand">ColorResolutionCommand</seealso>
		/// <seealso cref="T:Leadtools.Topics.IntroductionColorResolutionandDithering">Introduction: Color Resolution and Dithering</seealso>
		/// <seealso cref="T:Leadtools.Topics.DitheringMethods">Dithering Methods</seealso>
		/// <seealso cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</seealso>
		// Token: 0x06000949 RID: 2377 RVA: 0x0001331C File Offset: 0x0001271C
		public static void Convert(byte[] buffer, int bufferOffset, int width, int inBitsPerPixel, int outBitsPerPixel, RasterByteOrder inOrder, RasterByteOrder outOrder, RasterColor[] inPalette, RasterColor[] outPalette, RasterColor16[] inPalette16, RasterColor16[] outPalette16, int lowBit, int highBit, int alpha, RasterConvertBufferFlags flags)
		{
			ref byte byte& = (buffer == null) ? 0L : ref buffer[0];
			RasterBufferConverter.a(ref byte& + bufferOffset, width, inBitsPerPixel, outBitsPerPixel, inOrder, outOrder, inPalette, outPalette, inPalette16, outPalette16, lowBit, highBit, alpha, flags);
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00013264 File Offset: 0x00012664
		private unsafe static void a(byte* A_0, int A_1, int A_2, int A_3, RasterByteOrder A_4, RasterByteOrder A_5, RasterColor[] A_6, RasterColor[] A_7, int A_8)
		{
			tagRGBQUAD* ptr = (tagRGBQUAD*)RasterColor.Convert(A_6).ToPointer();
			tagRGBQUAD* ptr2 = (tagRGBQUAD*)RasterColor.Convert(A_7).ToPointer();
			try
			{
				int num = <Module>.L_ConvertBuffer(A_0, A_1, A_2, A_3, (int)A_4, (int)A_5, ptr, ptr2);
				if (num == 1 && A_8 != 65535)
				{
					<Module>.L_SetRowAlphaValues(A_3, A_0, (uint)(A_1 * A_3 + 31) >> 3 & 536870908U, (ushort)A_8);
				}
				RasterException.CheckErrorCode(num);
			}
			finally
			{
				if (ptr != null)
				{
					<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 113, (char*)(&<Module>.??_C@_1EG@JFFIJNBI@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAB?$AAu?$AAf?$AAf?$AAe?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAt?$AAe?$AAr?$AA?4?$AAc@));
					<Module>.delete[]((void*)ptr);
				}
				if (ptr2 != null)
				{
					<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr2, 115, (char*)(&<Module>.??_C@_1EG@JFFIJNBI@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAB?$AAu?$AAf?$AAf?$AAe?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAt?$AAe?$AAr?$AA?4?$AAc@));
					<Module>.delete[]((void*)ptr2);
				}
			}
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x000131A4 File Offset: 0x000125A4
		private unsafe static void a(byte* A_0, int A_1, int A_2, int A_3, RasterByteOrder A_4, RasterByteOrder A_5, RasterColor[] A_6, RasterColor[] A_7, int A_8, int A_9, int A_10, RasterConvertBufferFlags A_11)
		{
			tagRGBQUAD* ptr = (tagRGBQUAD*)RasterColor.Convert(A_6).ToPointer();
			tagRGBQUAD* ptr2 = (tagRGBQUAD*)RasterColor.Convert(A_7).ToPointer();
			try
			{
				int num = <Module>.L_ConvertBufferExt(A_0, A_1, A_2, A_3, (int)A_4, (int)A_5, ptr, ptr2, (uint)(A_11 | RasterConvertBufferFlags.AlphaInit), A_8, A_9);
				if (num == 1 && A_10 != 65535)
				{
					<Module>.L_SetRowAlphaValues(A_3, A_0, (uint)(A_1 * A_3 + 31) >> 3 & 536870908U, (ushort)A_10);
				}
				RasterException.CheckErrorCode(num);
			}
			finally
			{
				if (ptr != null)
				{
					<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 83, (char*)(&<Module>.??_C@_1EG@JFFIJNBI@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAB?$AAu?$AAf?$AAf?$AAe?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAt?$AAe?$AAr?$AA?4?$AAc@));
					<Module>.delete[]((void*)ptr);
				}
				if (ptr2 != null)
				{
					<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr2, 85, (char*)(&<Module>.??_C@_1EG@JFFIJNBI@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAB?$AAu?$AAf?$AAf?$AAe?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAt?$AAe?$AAr?$AA?4?$AAc@));
					<Module>.delete[]((void*)ptr2);
				}
			}
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0001308C File Offset: 0x0001248C
		private unsafe static void a(byte* A_0, int A_1, int A_2, int A_3, RasterByteOrder A_4, RasterByteOrder A_5, RasterColor[] A_6, RasterColor[] A_7, RasterColor16[] A_8, RasterColor16[] A_9, int A_10, int A_11, int A_12, RasterConvertBufferFlags A_13)
		{
			tagRGBQUAD* ptr = (tagRGBQUAD*)RasterColor.Convert(A_6).ToPointer();
			tagRGBQUAD* ptr2 = (tagRGBQUAD*)RasterColor.Convert(A_7).ToPointer();
			tagL_RGBQUAD16* ptr3 = (tagL_RGBQUAD16*)RasterColor16.Convert(A_8).ToPointer();
			tagL_RGBQUAD16* ptr4 = (tagL_RGBQUAD16*)RasterColor16.Convert(A_9).ToPointer();
			try
			{
				int num = <Module>.L_ConvertBufferExt2(A_0, A_1, A_2, A_3, (int)A_4, (int)A_5, ptr, ptr2, ptr3, ptr4, (uint)(A_13 | RasterConvertBufferFlags.AlphaInit), A_10, A_11);
				if (num == 1 && A_12 != 65535)
				{
					<Module>.L_SetRowAlphaValues(A_3, A_0, (uint)(A_1 * A_3 + 31) >> 3 & 536870908U, (ushort)A_12);
				}
				RasterException.CheckErrorCode(num);
			}
			finally
			{
				if (ptr != null)
				{
					<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 45, (char*)(&<Module>.??_C@_1EG@JFFIJNBI@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAB?$AAu?$AAf?$AAf?$AAe?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAt?$AAe?$AAr?$AA?4?$AAc@));
					<Module>.delete[]((void*)ptr);
				}
				if (ptr2 != null)
				{
					<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr2, 47, (char*)(&<Module>.??_C@_1EG@JFFIJNBI@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAB?$AAu?$AAf?$AAf?$AAe?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAt?$AAe?$AAr?$AA?4?$AAc@));
					<Module>.delete[]((void*)ptr2);
				}
				if (ptr3 != null)
				{
					<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr3, 49, (char*)(&<Module>.??_C@_1EG@JFFIJNBI@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAB?$AAu?$AAf?$AAf?$AAe?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAt?$AAe?$AAr?$AA?4?$AAc@));
					<Module>.delete[]((void*)ptr3);
				}
				if (ptr4 != null)
				{
					<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr4, 51, (char*)(&<Module>.??_C@_1EG@JFFIJNBI@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAB?$AAu?$AAf?$AAf?$AAe?$AAr?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAt?$AAe?$AAr?$AA?4?$AAc@));
					<Module>.delete[]((void*)ptr4);
				}
			}
		}

		/// <summary>Calculates the size required for output buffer. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="inWidth">Width in pixels of the input image data.</param>
		/// <param name="inBitsPerPixel">BitsPerPixel of the input image data.</param>
		/// <param name="outWidth">Width in pixels of the desired output image data.</param>
		/// <param name="outBitsPerPixel">BitsPerPixel of the desired output image data.</param>
		/// <returns>The size in bytes of the required output buffer.</returns>
		/// <remarks>
		///       You can use this method to calculate the required size of the output buffer for image data conversions.
		///       </remarks>
		/// <example>
		///   <para>This example loads an image at 24 bits per pixel, and creates a new image at 4 bits per pixel, and uses the <see cref="M:Leadtools.RasterBufferConverter.Convert(System.Byte[],System.Int32,System.Int32,System.Int32,System.Int32,Leadtools.RasterByteOrder,Leadtools.RasterByteOrder,Leadtools.RasterColor[],Leadtools.RasterColor[],System.Int32,System.Int32,System.Int32,Leadtools.RasterConvertBufferFlags)">Convert method</see> to convert data from 24 bits per pixel to 4 bits per pixel.</para>
		///   <code lang="VB">        Public Sub CalculateConvertSizeExample()
		///    Dim codecs As RasterCodecs = New RasterCodecs()
		///    codecs.ThrowExceptionsOnInvalidImages = True
		///
		///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
		///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_4bits.bmp")
		///
		///    ' Load the image, at 24 bit per pixel.
		///    Dim srcImage As RasterImage = codecs.Load(srcFileName, 24, CodecsLoadByteOrder.Bgr, 1, 1)
		///    Debug.Assert(srcImage.BitsPerPixel = 24)
		///
		///    ' Create a new 4-bit image.
		///    Dim destImage As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, srcImage.Width, srcImage.Height, 4, srcImage.Order, srcImage.ViewPerspective, srcImage.GetPalette(), IntPtr.Zero, 0)
		///    Debug.Assert(destImage.BitsPerPixel = 4)
		///
		///    Dim bufferSize As Integer = RasterBufferConverter.CalculateConvertSize(srcImage.Width, srcImage.BitsPerPixel, destImage.Width, destImage.BitsPerPixel)
		///
		///    ' Allocate the buffer in unmanaged memory
		///    Dim buffer As IntPtr = Marshal.AllocHGlobal(bufferSize)
		///
		///    ' Process each row from srcImage to destImage.
		///    srcImage.Access()
		///    destImage.Access()
		///
		///    Dim i As Integer = 0
		///    Do While i &lt; srcImage.Height
		///       srcImage.GetRow(i, buffer, srcImage.BytesPerLine)
		///       RasterBufferConverter.Convert(buffer, srcImage.Width, srcImage.BitsPerPixel, destImage.BitsPerPixel, srcImage.Order, destImage.Order, Nothing, Nothing, 0, 8, 0, RasterConvertBufferFlags.None)
		///       destImage.SetRow(i, buffer, destImage.BytesPerLine)
		///       i += 1
		///    Loop
		///
		///    destImage.Release()
		///    srcImage.Release()
		///
		///    ' Save the destination image back to disk
		///    codecs.Save(destImage, destFileName, RasterImageFormat.Bmp, 4)
		///
		///    ' Clean up
		///    Marshal.FreeHGlobal(buffer)
		///    srcImage.Dispose()
		///    destImage.Dispose()
		/// End Sub
		///
		///    Public NotInheritable Class LEAD_VARS
		/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
		///    End Class</code>
		///   <code lang="CS">      public void CalculateConvertSizeExample()
		/// {
		///    RasterCodecs codecs = new RasterCodecs();
		///    codecs.ThrowExceptionsOnInvalidImages = true;
		///
		///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
		///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_4bits.bmp");
		///
		///    // Load the image, at 24 bit per pixel.
		///    RasterImage srcImage = codecs.Load(srcFileName, 24, CodecsLoadByteOrder.Bgr, 1, 1);
		///    Debug.Assert(srcImage.BitsPerPixel == 24);
		///
		///    // Create a new 4-bit image.
		///    RasterImage destImage = new RasterImage(
		///       RasterMemoryFlags.Conventional,
		///       srcImage.Width,
		///       srcImage.Height,
		///       4,
		///       srcImage.Order,
		///       srcImage.ViewPerspective,
		///       srcImage.GetPalette(),
		///       IntPtr.Zero,
		///       0);
		///    Debug.Assert(destImage.BitsPerPixel == 4);
		///
		///    int bufferSize = RasterBufferConverter.CalculateConvertSize(
		///       srcImage.Width,
		///       srcImage.BitsPerPixel,
		///       destImage.Width,
		///       destImage.BitsPerPixel);
		///
		///    // Allocate the buffer in unmanaged memory
		///    IntPtr buffer = Marshal.AllocHGlobal(bufferSize);
		///
		///    // Process each row from srcImage to destImage.
		///    srcImage.Access();
		///    destImage.Access();
		///
		///    for(int i = 0; i &lt; srcImage.Height; i++)
		///    {
		///       srcImage.GetRow(i, buffer, srcImage.BytesPerLine);
		///       RasterBufferConverter.Convert(
		///          buffer,
		///          srcImage.Width,
		///          srcImage.BitsPerPixel,
		///          destImage.BitsPerPixel,
		///          srcImage.Order,
		///          destImage.Order,
		///          null,
		///          null,
		///          0,
		///          8,
		///          0,
		///          RasterConvertBufferFlags.None);
		///       destImage.SetRow(i, buffer, destImage.BytesPerLine);
		///    }
		///
		///    destImage.Release();
		///    srcImage.Release();
		///
		///    // Save the destination image back to disk
		///    codecs.Save(destImage, destFileName, RasterImageFormat.Bmp, 4);
		///
		///    // Clean up
		///    Marshal.FreeHGlobal(buffer);
		///    srcImage.Dispose();
		///    destImage.Dispose();
		/// }
		///
		///    static class LEAD_VARS
		///    {
		/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
		///    }</code>
		///   <code lang="SilverlightCSharp">      public void CalculateConvertSizeExample(RasterImage srcImage, Stream destStream)
		/// {
		///    // srcImage should be 24 bits per pixel.
		///    RasterCodecs codecs = new RasterCodecs();
		///    codecs.ThrowExceptionsOnInvalidImages = true;
		///    // Create a new 4-bit image.
		///    RasterImage destImage = new RasterImage(
		///       RasterMemoryFlags.Conventional,
		///       srcImage.Width,
		///       srcImage.Height,
		///       4,
		///       srcImage.Order,
		///       srcImage.ViewPerspective,
		///       srcImage.GetPalette(),
		///       null,
		///       0);
		///    Debug.Assert(destImage.BitsPerPixel == 4);
		///
		///    int bufferSize = RasterBufferConverter.CalculateConvertSize(
		///       srcImage.Width,
		///       srcImage.BitsPerPixel,
		///       destImage.Width,
		///       destImage.BitsPerPixel);
		///
		///    // Allocate the buffer
		///    byte[] buffer = new byte[bufferSize];
		///
		///    // Process each row from srcImage to destImage.
		///    srcImage.Access();
		///    destImage.Access();
		///
		///    for(int i = 0; i &lt; srcImage.Height; i++)
		///    {
		///       srcImage.GetRow(i, buffer, 0, srcImage.BytesPerLine);
		///       RasterBufferConverter.Convert(
		///          buffer,
		///          0,
		///          srcImage.Width,
		///          srcImage.BitsPerPixel,
		///          destImage.BitsPerPixel,
		///          srcImage.Order,
		///          destImage.Order,
		///          null,
		///          null,
		///          0,
		///          8,
		///          0,
		///          RasterConvertBufferFlags.None);
		///       destImage.SetRow(i, buffer, 0, destImage.BytesPerLine);
		///    }
		///
		///    destImage.Release();
		///    srcImage.Release();
		///
		///    // Save the destination image back to disk
		///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 4);
		///
		///    // Clean up
		///    srcImage.Dispose();
		///    destImage.Dispose();
		/// }</code>
		///   <code lang="SilverlightVB">      Public Sub CalculateConvertSizeExample(ByVal srcImage As RasterImage, ByVal destStream As Stream)
		///    ' srcImage should be 24 bits per pixel.
		///    Dim codecs As RasterCodecs = New RasterCodecs()
		///    codecs.ThrowExceptionsOnInvalidImages = True
		///    ' Create a new 4-bit image.
		///    Dim destImage As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, srcImage.Width, srcImage.Height, 4, srcImage.Order, srcImage.ViewPerspective, srcImage.GetPalette(), Nothing, 0)
		///    Debug.Assert(destImage.BitsPerPixel = 4)
		///
		///    Dim bufferSize As Integer = RasterBufferConverter.CalculateConvertSize(srcImage.Width, srcImage.BitsPerPixel, destImage.Width, destImage.BitsPerPixel)
		///
		///    ' Allocate the buffer
		///    Dim buffer As Byte() = New Byte(bufferSize - 1){}
		///
		///    ' Process each row from srcImage to destImage.
		///    srcImage.Access()
		///    destImage.Access()
		///
		///    Dim i As Integer = 0
		///    Do While i &lt; srcImage.Height
		///       srcImage.GetRow(i, buffer, 0, srcImage.BytesPerLine)
		///       RasterBufferConverter.Convert(buffer, 0, srcImage.Width, srcImage.BitsPerPixel, destImage.BitsPerPixel, srcImage.Order, destImage.Order, Nothing, Nothing, 0, 8, 0, RasterConvertBufferFlags.None)
		///       destImage.SetRow(i, buffer, 0, destImage.BytesPerLine)
		///       i += 1
		///    Loop
		///
		///    destImage.Release()
		///    srcImage.Release()
		///
		///    ' Save the destination image back to disk
		///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 4)
		///
		///    ' Clean up
		///    srcImage.Dispose()
		///    destImage.Dispose()
		/// End Sub</code>
		/// </example>
		// Token: 0x0600094D RID: 2381 RVA: 0x00013074 File Offset: 0x00012474
		public static int CalculateConvertSize(int inWidth, int inBitsPerPixel, int outWidth, int outBitsPerPixel)
		{
			return <Module>.L_CalcConvertSize(inWidth, inBitsPerPixel, outWidth, outBitsPerPixel);
		}
	}
}
