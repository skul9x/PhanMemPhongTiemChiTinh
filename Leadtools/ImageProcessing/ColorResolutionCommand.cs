using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing
{
	/// <summary>Converts an image from any bits-per-pixel to any bits-per-pixel. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Binarize | Color reduction | Down sampling | Color resolution | Intensity detection | Bitonal images | Dithering | Palettes | Bits per pixel | Color space | Color order|Resolution|Bit-depth|Grayscale</keywords>
	/// <remarks>
	///   <para>This class provides flexibility in specifying the output destination and in specifying the palette to use.</para>
	///   <para>For general information about dithering, refer to <see cref="T:Leadtools.Topics.IntroductionColorResolutionandDithering">Color Resolution and Dithering</see> 
	///       and <see cref="T:Leadtools.Topics.DitheringMethods">Dithering Methods</see>.</para>
	///   <para>You can convert the image in place or create a new converted image.</para>
	///   <para>In specifying a palette, you can use simple palette options, or you can specify a palette that is tailored to your needs. The tailored
	///       palette can be any size that you specify. It can include specific colors, reserved blank entries, and open entries that this method fills with
	///       optimized colors.</para>
	///   <para>If you use the same tailored palette more than once, you can improve performance by creating a table, using
	///       <see cref="T:Leadtools.ImageProcessing.RasterUserMatchTable" />.</para>
	///   <para>NOTE: Using this class to change the color order of a 24-bit or 32-bit image (i.e. RGB to BGR) will have no effect on the image when 
	///       painting or saving (to a file). If you want to change the visual appearance, you can simply swap the color order using the <see cref="P:Leadtools.RasterImage.Order">RasterImage.Order</see> property.</para>
	///   <para>When converting to 32 and 64-bit images, you can control whether to initialize the alpha channel values to all 0's or 1's through the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommand.InitAlpha" /> property.</para>
	///   <para>This class does not support signed data images. An exception will be thrown if a signed data image is passed to this class.</para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.IntroductionPaletteHandling">Introduction - Palette Handling</see>.</para>
	/// </remarks>
	/// <example>
	///   <para>This example will run the ColorResolutionCommand on an image to convert it to 8 and 4 bits/pixel.</para>
	///   <code lang="VB">        Public Sub ColorResolutionCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName1 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_colorres8.bmp")
	///    Dim destFileName2 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_colorres4.bmp")
	///
	///    ' Load the source image from disk
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' First color-res it to 8 bits per pixel  using the Netscape palette into a seperate image
	///    Dim cmd As ColorResolutionCommand = New ColorResolutionCommand()
	///    cmd.Mode = ColorResolutionCommandMode.CreateDestinationImage
	///    cmd.BitsPerPixel = 8
	///    cmd.Order = RasterByteOrder.Rgb
	///    cmd.DitheringMethod = RasterDitheringMethod.None
	///    cmd.PaletteFlags = ColorResolutionCommandPaletteFlags.UsePalette
	///    cmd.SetPalette(RasterPalette.Netscape())
	///    cmd.Run(image)
	///
	///    Dim destImage As RasterImage = cmd.DestinationImage
	///    Debug.Assert(destImage.BitsPerPixel = 8)
	///
	///    ' Save it to disk
	///    codecs.Save(destImage, destFileName1, RasterImageFormat.Bmp, 8)
	///    destImage.Dispose()
	///
	///    ' Now color-res the image in-place to 4-bits per pixel using the Optimized palette
	///    cmd.Mode = ColorResolutionCommandMode.InPlace
	///    cmd.BitsPerPixel = 4
	///    cmd.Order = RasterByteOrder.Rgb
	///    cmd.DitheringMethod = RasterDitheringMethod.None
	///    cmd.PaletteFlags = ColorResolutionCommandPaletteFlags.Optimized
	///    cmd.Run(image)
	///    Debug.Assert(image.BitsPerPixel = 4)
	///
	///    ' Save it to disk
	///    codecs.Save(image, destFileName2, RasterImageFormat.Bmp, 4)
	///    destImage.Dispose()
	///
	///    ' Clean Up
	///    image.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void ColorResolutionCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName1 = Path.Combine(LEAD_VARS.ImagesDir, "Image1_colorres8.bmp");
	///    string destFileName2 = Path.Combine(LEAD_VARS.ImagesDir, "Image1_colorres4.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // First color-res it to 8 bits per pixel  using the Netscape palette into a seperate image
	///    ColorResolutionCommand cmd = new ColorResolutionCommand();
	///    cmd.Mode = ColorResolutionCommandMode.CreateDestinationImage;
	///    cmd.BitsPerPixel = 8;
	///    cmd.Order = RasterByteOrder.Rgb;
	///    cmd.DitheringMethod = RasterDitheringMethod.None;
	///    cmd.PaletteFlags = ColorResolutionCommandPaletteFlags.UsePalette;
	///    cmd.SetPalette(RasterPalette.Netscape());
	///    cmd.Run(image);
	///
	///    RasterImage destImage = cmd.DestinationImage;
	///    Debug.Assert(destImage.BitsPerPixel == 8);
	///
	///    // Save it to disk
	///    codecs.Save(destImage, destFileName1, RasterImageFormat.Bmp, 8);
	///    destImage.Dispose();
	///
	///    // Now color-res the image in-place to 4-bits per pixel using the Optimized palette
	///    cmd.Mode = ColorResolutionCommandMode.InPlace;
	///    cmd.BitsPerPixel = 4;
	///    cmd.Order = RasterByteOrder.Rgb;
	///    cmd.DitheringMethod = RasterDitheringMethod.None;
	///    cmd.PaletteFlags = ColorResolutionCommandPaletteFlags.Optimized;
	///    cmd.Run(image);
	///    Debug.Assert(image.BitsPerPixel == 4);
	///
	///    // Save it to disk
	///    codecs.Save(image, destFileName2, RasterImageFormat.Bmp, 4);
	///    destImage.Dispose();
	///
	///    // Clean Up
	///    image.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void ColorResolutionCommandExample(RasterImage image, Stream destStream8, Stream destStream4)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // First color-res it to 8 bits per pixel  using the Netscape palette into a seperate image
	///    ColorResolutionCommand cmd = new ColorResolutionCommand();
	///    cmd.Mode = ColorResolutionCommandMode.CreateDestinationImage;
	///    cmd.BitsPerPixel = 8;
	///    cmd.Order = RasterByteOrder.Rgb;
	///    cmd.DitheringMethod = RasterDitheringMethod.None;
	///    cmd.PaletteFlags = ColorResolutionCommandPaletteFlags.UsePalette;
	///    cmd.SetPalette(RasterPalette.Netscape());
	///    cmd.Run(image);
	///
	///    RasterImage destImage = cmd.DestinationImage;
	///    Debug.Assert(destImage.BitsPerPixel == 8);
	///
	///    // Save it to disk
	///    codecs.Save(destImage, destStream8, RasterImageFormat.Bmp, 8);
	///    destImage.Dispose();
	///
	///    // Now color-res the image in-place to 4-bits per pixel using the Optimized palette
	///    cmd.Mode = ColorResolutionCommandMode.InPlace;
	///    cmd.BitsPerPixel = 4;
	///    cmd.Order = RasterByteOrder.Rgb;
	///    cmd.DitheringMethod = RasterDitheringMethod.None;
	///    cmd.PaletteFlags = ColorResolutionCommandPaletteFlags.Optimized;
	///    cmd.Run(image);
	///    Debug.Assert(image.BitsPerPixel == 4);
	///
	///    // Save it to disk
	///    codecs.Save(image, destStream4, RasterImageFormat.Bmp, 4);
	///    destImage.Dispose();
	///
	///    // Clean Up
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub ColorResolutionCommandExample(ByVal image As RasterImage, ByVal destStream8 As Stream, ByVal destStream4 As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' First color-res it to 8 bits per pixel  using the Netscape palette into a seperate image
	///    Dim cmd As ColorResolutionCommand = New ColorResolutionCommand()
	///    cmd.Mode = ColorResolutionCommandMode.CreateDestinationImage
	///    cmd.BitsPerPixel = 8
	///    cmd.Order = RasterByteOrder.Rgb
	///    cmd.DitheringMethod = RasterDitheringMethod.None
	///    cmd.PaletteFlags = ColorResolutionCommandPaletteFlags.UsePalette
	///    cmd.SetPalette(RasterPalette.Netscape())
	///    cmd.Run(image)
	///
	///    Dim destImage As RasterImage = cmd.DestinationImage
	///    Debug.Assert(destImage.BitsPerPixel = 8)
	///
	///    ' Save it to disk
	///    codecs.Save(destImage, destStream8, RasterImageFormat.Bmp, 8)
	///    destImage.Dispose()
	///
	///    ' Now color-res the image in-place to 4-bits per pixel using the Optimized palette
	///    cmd.Mode = ColorResolutionCommandMode.InPlace
	///    cmd.BitsPerPixel = 4
	///    cmd.Order = RasterByteOrder.Rgb
	///    cmd.DitheringMethod = RasterDitheringMethod.None
	///    cmd.PaletteFlags = ColorResolutionCommandPaletteFlags.Optimized
	///    cmd.Run(image)
	///    Debug.Assert(image.BitsPerPixel = 4)
	///
	///    ' Save it to disk
	///    codecs.Save(image, destStream4, RasterImageFormat.Bmp, 4)
	///    destImage.Dispose()
	///
	///    ' Clean Up
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	/// <seealso cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</seealso>
	/// <seealso cref="T:Leadtools.Topics.DitheringMethods">Dithering Methods</seealso>
	/// <seealso cref="P:Leadtools.Codecs.CodecsThumbnailOptions.DitheringMethod">Codecs.CodecsThumbnailOptions.DitheringMethod property</seealso>
	/// <seealso cref="P:Leadtools.ImageProcessing.ColorResolutionCommand.DitheringMethod">ImageProcessing.ColorResolutionCommand.DitheringMethod property</seealso>
	/// <seealso cref="T:Leadtools.RasterDitheringMethod">RasterDitheringMethod enumeration</seealso>
	/// <seealso cref="P:Leadtools.RasterDefaults.DitheringMethod">RasterDefaults.DitheringMethod property</seealso>
	/// <seealso cref="P:Leadtools.RasterImage.DitheringMethod">RasterImage.DitheringMethod property</seealso>
	/// <seealso cref="M:Leadtools.RasterImage.DitherLine(System.Byte[],System.Int32,System.Byte[],System.Int32)">RasterImage.DitherLine method</seealso>
	/// <seealso cref="M:Leadtools.RasterImage.StartDithering(Leadtools.RasterColor[],System.Int32)">RasterImage.StartDithering method</seealso>
	/// <seealso cref="M:Leadtools.RasterImage.StopDithering">RasterImage.StopDithering method</seealso>
	/// <seealso cref="M:Leadtools.RasterBufferConverter.Convert(System.Byte[],System.Int32,System.Int32,System.Int32,System.Int32,Leadtools.RasterByteOrder,Leadtools.RasterByteOrder,Leadtools.RasterColor[],Leadtools.RasterColor[],System.Int32,System.Int32,System.Int32,Leadtools.RasterConvertBufferFlags)">RasterBufferConverter.Convert</seealso>
	/// <seealso cref="M:Leadtools.RasterBufferConverter.Convert(System.Byte[],System.Int32,System.Int32,System.Int32,System.Int32,Leadtools.RasterByteOrder,Leadtools.RasterByteOrder,Leadtools.RasterColor[],Leadtools.RasterColor[],System.Int32,System.Int32,System.Int32,Leadtools.RasterConvertBufferFlags)">Convert</seealso>
	// Token: 0x02000268 RID: 616
	public class ColorResolutionCommand : RasterCommand
	{
		// Token: 0x1400000B RID: 11
		// (add) Token: 0x060008E9 RID: 2281 RVA: 0x00006D08 File Offset: 0x00006108
		// (remove) Token: 0x060008EA RID: 2282 RVA: 0x00006D2C File Offset: 0x0000612C
		private event EventHandler<ColorResolutionCommandDataEventArgs> _data
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (EventHandler<ColorResolutionCommandDataEventArgs>)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (EventHandler<ColorResolutionCommandDataEventArgs>)Delegate.Remove(this.a, value);
			}
		}

		/// <summary>Occurs during the <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" />, to provide the converted data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <event>
		///       The event handler receives an argument of type <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandDataEventArgs" /> containing data related to this event.
		///       </event>
		/// <remarks>
		///       You can use this event to handle the converted image data that the <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /> has written to a buffer.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /></example>
		// Token: 0x1400000A RID: 10
		// (add) Token: 0x060008EC RID: 2284 RVA: 0x00018EB4 File Offset: 0x000182B4
		// (remove) Token: 0x060008ED RID: 2285 RVA: 0x00018ED8 File Offset: 0x000182D8
		public event EventHandler<ColorResolutionCommandDataEventArgs> Data
		{
			add
			{
				this._data += value;
				this.c++;
			}
			remove
			{
				this._data -= value;
				this.c--;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="mode">Flags which control the behaviour of the command.</param>
		/// <param name="bitsPerPixel">The number of bits per pixel to for the conversion.
		///       Valid values are 1, 2, 3, 4, 5, 6, 7, 8, 12, 16, 24, 32, 48 and 64.</param>
		/// <param name="order">The desired color order for the conversion.</param>
		/// <param name="ditheringMethod">
		///       Dithering options, useful only when the resulting image requires a palette (when it is 8 bits per pixel or less).</param>
		/// <param name="paletteFlags">
		///       Palette options, useful only when the resulting image requires a palette (when it is 8 bits per pixel or less).</param>
		/// <param name="palette">The palette used when converting the image if <paramref name="paletteFlags" /> includes the 
		///       <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandPaletteFlags">ColorResolutionCommandPaletteFlags.UsePalette</see> flag.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /></example>
		// Token: 0x060008EF RID: 2287 RVA: 0x00018E58 File Offset: 0x00018258
		public ColorResolutionCommand(ColorResolutionCommandMode mode, int bitsPerPixel, RasterByteOrder order, RasterDitheringMethod ditheringMethod, ColorResolutionCommandPaletteFlags paletteFlags, RasterColor[] palette)
		{
			this.a = null;
			this.a = mode;
			this.a = bitsPerPixel;
			this.a = order;
			this.a = ditheringMethod;
			this.a = paletteFlags;
			this.a = palette;
			this.b = 0;
			this.a = true;
			this.c = 0;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /></example>
		// Token: 0x060008F0 RID: 2288 RVA: 0x00018DF4 File Offset: 0x000181F4
		public ColorResolutionCommand()
		{
			this.a = null;
			this.a = ColorResolutionCommandMode.InPlace;
			this.a = 24;
			this.a = RasterByteOrder.Bgr;
			this.a = RasterDitheringMethod.None;
			this.a = ColorResolutionCommandPaletteFlags.Optimized;
			this.a = null;
			this.b = 0;
			this.a = true;
			this.b = null;
			this.c = 0;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060008F1 RID: 2289 RVA: 0x00006D50 File Offset: 0x00006150
		public override string ToString()
		{
			return "Color Resolution";
		}

		/// <summary>Gets the resulting image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The resulting <see cref="T:Leadtools.RasterImage" />.</value>
		/// <remarks>If the value of the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommand.Mode" /> property is set to
		///       <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandMode">ColorResolutionCommandMode.CreateDestinationImage</see>, then this property
		///       will contain the resulting converted image.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /></example>
		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060008F2 RID: 2290 RVA: 0x00006D64 File Offset: 0x00006164
		public RasterImage DestinationImage
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets or sets the the behaviour of the command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandMode" /> enumeration value that control the behaviour of the command.</value>
		/// <remarks>
		///   <para>The <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /> can convert an image inplace, can create a new image for the conversion or can be used to
		///       get the converted data only.  The <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommand.Mode" /> property controls what happens when the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method is executed.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandMode" />.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /></example>
		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x00006D78 File Offset: 0x00006178
		// (set) Token: 0x060008F4 RID: 2292 RVA: 0x00006D8C File Offset: 0x0000618C
		public ColorResolutionCommandMode Mode
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		/// <summary>Gets or sets the number of bits per pixel for the conversion. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The number of bits per pixel for the conversion. Valid values are 1, 2, 3, 4, 5, 6, 7, 8, 12, 16, 24, 32, 48 and 64.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /></example>
		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x00006DA0 File Offset: 0x000061A0
		// (set) Token: 0x060008F6 RID: 2294 RVA: 0x00006DB4 File Offset: 0x000061B4
		public int BitsPerPixel
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		/// <summary>Gets or sets the desired color order for the conversion. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The desired color order for the conversion.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /></example>
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x00006DC8 File Offset: 0x000061C8
		// (set) Token: 0x060008F8 RID: 2296 RVA: 0x00006DDC File Offset: 0x000061DC
		public RasterByteOrder Order
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		/// <summary>Gets or sets the dithering options used when converted the image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The dithering option used when converted the image.</value>
		/// <remarks>
		///       The dithering method is useful only when the resulting image requires a palette (when it is 8 bits per pixel or less).
		///       </remarks>
		/// <seealso cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</seealso>
		/// <seealso cref="T:Leadtools.Topics.DitheringMethods">Dithering Methods</seealso>
		/// <seealso cref="P:Leadtools.Codecs.CodecsThumbnailOptions.DitheringMethod">Codecs.CodecsThumbnailOptions.DitheringMethod property</seealso>
		/// <seealso cref="T:Leadtools.RasterDitheringMethod">RasterDitheringMethod enumeration</seealso>
		/// <seealso cref="P:Leadtools.RasterDefaults.DitheringMethod">RasterDefaults.DitheringMethod property</seealso>
		/// <seealso cref="P:Leadtools.RasterImage.DitheringMethod">RasterImage.DitheringMethod property</seealso>
		/// <seealso cref="M:Leadtools.RasterImage.DitherLine(System.Byte[],System.Int32,System.Byte[],System.Int32)">RasterImage.DitherLine method</seealso>
		/// <seealso cref="M:Leadtools.RasterImage.StartDithering(Leadtools.RasterColor[],System.Int32)">RasterImage.StartDithering method</seealso>
		/// <seealso cref="M:Leadtools.RasterImage.StopDithering">RasterImage.StopDithering method</seealso>
		/// <seealso cref="M:Leadtools.RasterBufferConverter.Convert(System.Byte[],System.Int32,System.Int32,System.Int32,System.Int32,Leadtools.RasterByteOrder,Leadtools.RasterByteOrder,Leadtools.RasterColor[],Leadtools.RasterColor[],System.Int32,System.Int32,System.Int32,Leadtools.RasterConvertBufferFlags)">RasterBufferConverter.Convert</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /></example>
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060008F9 RID: 2297 RVA: 0x00006DF0 File Offset: 0x000061F0
		// (set) Token: 0x060008FA RID: 2298 RVA: 0x00006E04 File Offset: 0x00006204
		public RasterDitheringMethod DitheringMethod
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		/// <summary>Gets or sets the Palette options used when converted the image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The palette options used when converted the image.</value>
		/// <remarks>
		///   <para>The palette options are useful only when the resulting image requires a palette (when it is 8 bits per pixel or less).</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.IntroductionPaletteHandling">Introduction: Palette Handling</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /></example>
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060008FB RID: 2299 RVA: 0x00006E18 File Offset: 0x00006218
		// (set) Token: 0x060008FC RID: 2300 RVA: 0x00006E2C File Offset: 0x0000622C
		public ColorResolutionCommandPaletteFlags PaletteFlags
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		/// <summary>Gets the custom palette to use when converting the image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>The custom palette to use when converting the image.</returns>
		/// <remarks>
		///   <para>Use the <see cref="M:Leadtools.ImageProcessing.ColorResolutionCommand.SetPalette(Leadtools.RasterColor[])" /> method to set the palette to use.</para>
		///   <para>The custom palette to use. Specify this parameter as follows:
		///       <list><item><description>
		///       If you want to use the fixed palette or a fully optimized palette, pass a null reference (Nothing in Visual Basic) in this property.
		///       </description></item><item><description>
		///       If you want to supply the entire palette, specify <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandPaletteFlags">ColorResolutionCommandPaletteFlags.UsePalette</see>
		///       in the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommand.PaletteFlags" /> property and set this property. <see cref="T:Leadtools.Topics.ColorResolutionCommandPaletteUsePalette">Click here</see>
		///       to see how to fill in the palette.
		///       </description></item><item><description>
		///       If you want the command to fill part of your palette with optimized colors, specify <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandPaletteFlags">ColorResolutionCommandPaletteFlags.Optimized</see> in 
		///       the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommand.PaletteFlags" /> property and set this property. <see cref="T:Leadtools.Topics.ColorResolutionCommandPaletteOptimized">Click here</see>
		///       to see how to fill in the palette.
		///       </description></item></list></para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /></example>
		// Token: 0x060008FD RID: 2301 RVA: 0x00006E40 File Offset: 0x00006240
		public RasterColor[] GetPalette()
		{
			return this.a;
		}

		/// <summary>Sets the custom palette to use when converting the image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="value">The palette to use.</param>
		/// <remarks>
		///   <para>Use the <see cref="M:Leadtools.ImageProcessing.ColorResolutionCommand.GetPalette" /> method to get the palette to use.</para>
		///   <para>The custom palette to use. Specify this parameter as follows:
		///       <list><item><description>
		///       If you want to use the fixed palette or a fully optimized palette, pass a null reference (Nothing in Visual Basic) in this property.
		///       </description></item><item><description>
		///       If you want to supply the entire palette, specify <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandPaletteFlags">ColorResolutionCommandPaletteFlags.UsePalette</see>
		///       in the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommand.PaletteFlags" /> property and set this property. <see cref="T:Leadtools.Topics.ColorResolutionCommandPaletteUsePalette">Click here</see>
		///       to see how to fill in the palette.
		///       </description></item><item><description>
		///       If you want the command to fill part of your palette with optimized colors, specify <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandPaletteFlags">ColorResolutionCommandPaletteFlags.Optimized</see> in 
		///       the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommand.PaletteFlags" /> property and set this property. <see cref="T:Leadtools.Topics.ColorResolutionCommandPaletteOptimized">Click here</see>
		///       to see how to fill in the palette.
		///       </description></item></list></para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /></example>
		// Token: 0x060008FE RID: 2302 RVA: 0x00006E54 File Offset: 0x00006254
		public void SetPalette(RasterColor[] value)
		{
			this.a = value;
		}

		/// <summary>Gets or sets the number of colors to use in the palette <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       An integer value that indicates the number of colors to use in the palette.
		///       </value>
		/// <remarks>
		///   <para>If you specify a palette in the <see cref="M:Leadtools.ImageProcessing.ColorResolutionCommand.SetPalette(Leadtools.RasterColor[])" /> method, pass the number of entries in your palette (including reserved entries). The value of the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommand.Colors" /> property is not used.</para>
		///   <para>If you pass nullptr to the <see cref="M:Leadtools.ImageProcessing.ColorResolutionCommand.SetPalette(Leadtools.RasterColor[])" /> method or leave it uninitialized and you specify <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommandPaletteFlags">ColorResolutionCommandPaletteFlags.Optimized</see>
		///       in the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommand.PaletteFlags" /> property, you can use the <see cref="P:Leadtools.ImageProcessing.ColorResolutionCommand.Colors" /> property to limit the number of colors that the command maps in the optimized palette.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /></example>
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x00006E68 File Offset: 0x00006268
		// (set) Token: 0x06000900 RID: 2304 RVA: 0x00006E7C File Offset: 0x0000627C
		public int Colors
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value <= 256)
				{
					this.b = value;
					return;
				}
				throw new ArgumentException("Must be a value between 0 and 256", "Colors");
			}
		}

		/// <summary>Indicates whether to initialize the alpha channel values when converting to 32 or 64-bit images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> to initialize the alpha channel values to all 1's (0xFF for 32-bit and OxFFFF for 64-bit) when conversting to 32 or
		///       64-bit images, or <strong>false</strong> to leave the alpha channel values uninitialized to all 0's. Default value is <strong>true</strong>.
		///       </value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /></example>
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x00006EAC File Offset: 0x000062AC
		// (set) Token: 0x06000902 RID: 2306 RVA: 0x00006EC0 File Offset: 0x000062C0
		public bool InitAlpha
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this.a;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this.a = value;
			}
		}

		/// <summary>Overrides <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="image">The image on which the image processing command should be performed.</param>
		/// <returns>
		///   <see cref="T:Leadtools.RasterImageChangedFlags" /> flags which indicate the changes made to the specified
		///       image.</returns>
		/// <remarks>
		///   <para>Call this method to start the color resolution image processing command. For more information, refer to <see cref="M:Leadtools.ImageProcessing.IRasterCommand.Run(Leadtools.RasterImage)">IRasterCommand.Run</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ColorResolutionCommand" /></example>
		// Token: 0x06000903 RID: 2307 RVA: 0x00018F1C File Offset: 0x0001831C
		public unsafe override RasterImageChangedFlags Run(RasterImage image)
		{
			if (image == null)
			{
				throw new ArgumentNullException("image");
			}
			ColorResolutionCommandMode colorResolutionCommandMode = this.a;
			if (colorResolutionCommandMode == ColorResolutionCommandMode.AllPages && image.PageCount != 1)
			{
				this.a = null;
				image.DisableEvents();
				tagRGBQUAD* ptr = null;
				method system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Int32,System.Void*) = 0L;
				void* ptr2 = null;
				bool flag = false;
				RasterCommandThunk value = ((IntPtr)GCHandle.Alloc(this)).ToPointer();
				RasterImageChangedFlags result;
				try
				{
					if (base.HasProgress)
					{
						flag = true;
						<Module>.L_SetStatusCallBack(<Module>.__unep@?StatusCallback@RasterCommandThunk@ImageProcessing@Leadtools@@$$FSAHHPEAX@Z, null, &system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Int32,System.Void*), &ptr2);
					}
					try
					{
						uint num = this.a();
						RasterColor[] array = this.a;
						int num2;
						if (array != null)
						{
							num2 = array.Length;
						}
						else
						{
							num2 = this.b;
						}
						if (num2 > 0)
						{
							ptr = (tagRGBQUAD*)RasterColor.Convert(array).ToPointer();
						}
						IntPtr bitmapList = image.BitmapList;
						int num3 = this.a;
						int num4 = <Module>.L_ColorResBitmapList((HBITMAPLIST__*)bitmapList.ToPointer(), num3, num, ptr, null, (uint)num2);
						image.GetCurrentBitmapHandle();
						if (num4 != 1 && num4 != 2 && num4 != -100)
						{
							RasterException.CheckErrorCode(num4);
						}
						result = RasterImageChangedFlags.None;
					}
					finally
					{
						if (flag)
						{
							<Module>.L_SetStatusCallBack(system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(System.Int32,System.Void*), ptr2, null, null);
						}
						image.EnableEvents();
						if (ptr != null)
						{
							<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 120, (char*)(&<Module>.??_C@_1EI@DCOMMAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAR?$AAe?$AAs?$AAo?$AAl?$AAu?$AAt?$AAi?$AAo?$AAn?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4@));
							<Module>.delete[]((void*)ptr);
						}
						image.OnChanged(new RasterImageChangedEventArgs(RasterImageChangedFlags.Data | RasterImageChangedFlags.Palette));
					}
				}
				catch
				{
					<Module>.___CxxCallUnwindDtor(ldftn(Leadtools.ImageProcessing.RasterCommandThunk.{dtor}), (void*)(&value));
					throw;
				}
				IntPtr value2 = new IntPtr(value);
				((GCHandle)value2).Free();
				return result;
			}
			return base.Run(image);
		}

		/// <exclude />
		// Token: 0x06000904 RID: 2308 RVA: 0x000190CC File Offset: 0x000184CC
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			this.a = null;
			tagRGBQUAD* ptr = null;
			int result;
			try
			{
				_BITMAPHANDLE* ptr2 = (_BITMAPHANDLE*)bitmap.ToPointer();
				_BITMAPHANDLE bitmaphandle;
				<Module>.LT_Namespace.L_SetMemory<struct\u0020_BITMAPHANDLE>(&bitmaphandle, 0, 284UL);
				RasterImage rasterImage = null;
				_BITMAPHANDLE* ptr3 = null;
				ColorResolutionCommandMode colorResolutionCommandMode = this.a;
				if (colorResolutionCommandMode != ColorResolutionCommandMode.InPlace)
				{
					if (colorResolutionCommandMode == ColorResolutionCommandMode.CreateDestinationImage)
					{
						ptr3 = &bitmaphandle;
						this.b = rasterImage;
						goto IL_6B;
					}
					if (colorResolutionCommandMode == ColorResolutionCommandMode.OnlyData)
					{
						ptr3 = null;
						this.b = image;
						goto IL_6B;
					}
					if (colorResolutionCommandMode != ColorResolutionCommandMode.AllPages)
					{
						goto IL_6B;
					}
				}
				ptr3 = ptr2;
				this.b = image;
				IL_6B:
				uint num = this.a();
				RasterColor[] array = this.a;
				int num2;
				if (array != null)
				{
					num2 = array.Length;
				}
				else
				{
					num2 = this.b;
				}
				if (num2 > 0)
				{
					ptr = (tagRGBQUAD*)RasterColor.Convert(array).ToPointer();
				}
				ColorResolutionCommandThunk colorResolutionCommandThunk;
				<Module>.Leadtools.ImageProcessing.ColorResolutionCommandThunk.{ctor}(ref colorResolutionCommandThunk, this);
				int num4;
				try
				{
					method system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(_BITMAPHANDLE*,System.Byte*,System.Int32,System.Void*);
					if (this.c > 0)
					{
						system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(_BITMAPHANDLE*,System.Byte*,System.Int32,System.Void*) = <Module>.__unep@?ColorResCallback@ColorResolutionCommandThunk@ImageProcessing@Leadtools@@$$FSAHPEAU_BITMAPHANDLE@@PEAEHPEAX@Z;
					}
					else
					{
						system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(_BITMAPHANDLE*,System.Byte*,System.Int32,System.Void*) = 0L;
					}
					int num3 = this.a;
					num4 = <Module>.L_ColorResBitmap(ptr2, ptr3, 284U, num3, num, ptr, null, (uint)num2, system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(_BITMAPHANDLE*,System.Byte*,System.Int32,System.Void*), (void*)(&colorResolutionCommandThunk));
					ColorResolutionCommandMode colorResolutionCommandMode2 = this.a;
					if (colorResolutionCommandMode2 == ColorResolutionCommandMode.CreateDestinationImage)
					{
						IntPtr bitmapHandle = new IntPtr((void*)(&bitmaphandle));
						this.a = RasterImage.CreateFromBitmapHandle(bitmapHandle);
					}
				}
				catch
				{
					<Module>.___CxxCallUnwindDtor(ldftn(Leadtools.ImageProcessing.ColorResolutionCommandThunk.{dtor}), (void*)(&colorResolutionCommandThunk));
					throw;
				}
				<Module>.Leadtools.ImageProcessing.ColorResolutionCommandThunk.{dtor}(ref colorResolutionCommandThunk);
				result = num4;
			}
			finally
			{
				if (ptr != null)
				{
					<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 189, (char*)(&<Module>.??_C@_1EI@DCOMMAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAR?$AAe?$AAs?$AAo?$AAl?$AAu?$AAt?$AAi?$AAo?$AAn?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4@));
					<Module>.delete[]((void*)ptr);
				}
				if (this.a == ColorResolutionCommandMode.InPlace)
				{
					changedFlags |= (RasterImageChangedFlags.Data | RasterImageChangedFlags.Palette);
				}
			}
			return result;
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x00019268 File Offset: 0x00018668
		internal unsafe int DoCallback(_BITMAPHANDLE* bitmap, byte* buffer, int lines)
		{
			int num = 1;
			if (this.c > 0)
			{
				IntPtr data = new IntPtr((void*)buffer);
				ColorResolutionCommandDataEventArgs colorResolutionCommandDataEventArgs = new ColorResolutionCommandDataEventArgs(this.b, lines, data);
				EventHandler<ColorResolutionCommandDataEventArgs> eventHandler = this.a;
				if (eventHandler != null)
				{
					eventHandler(this, colorResolutionCommandDataEventArgs);
				}
				num = (colorResolutionCommandDataEventArgs.Cancel ? -100 : num);
			}
			return num;
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x000192B8 File Offset: 0x000186B8
		private uint a()
		{
			uint num = 0U;
			RasterByteOrder rasterByteOrder = this.a;
			if (rasterByteOrder != RasterByteOrder.Rgb)
			{
				if (rasterByteOrder != RasterByteOrder.Bgr)
				{
					if (rasterByteOrder != RasterByteOrder.Gray)
					{
						if (rasterByteOrder != RasterByteOrder.Romm)
						{
							if (rasterByteOrder == RasterByteOrder.Rgb565)
							{
								num = 16384U;
							}
						}
						else
						{
							num = 2048U;
						}
					}
					else
					{
						num = 128U;
					}
				}
				else
				{
					num = 4U;
				}
			}
			switch (this.a)
			{
			case RasterDitheringMethod.FloydStein:
				num |= 65536U;
				break;
			case RasterDitheringMethod.Stucki:
				num |= 131072U;
				break;
			case RasterDitheringMethod.Burkes:
				num |= 196608U;
				break;
			case RasterDitheringMethod.Sierra:
				num |= 262144U;
				break;
			case RasterDitheringMethod.StevensonArce:
				num |= 327680U;
				break;
			case RasterDitheringMethod.Jarvis:
				num |= 393216U;
				break;
			case RasterDitheringMethod.Ordered:
				num |= 458752U;
				break;
			case RasterDitheringMethod.Clustered:
				num |= 524288U;
				break;
			}
			num |= (uint)this.a;
			if (this.a)
			{
				num |= 16777216U;
			}
			return num;
		}

		// Token: 0x04000855 RID: 2133
		private RasterImage a;

		// Token: 0x04000856 RID: 2134
		private ColorResolutionCommandMode a;

		// Token: 0x04000857 RID: 2135
		private int a;

		// Token: 0x04000858 RID: 2136
		private RasterByteOrder a;

		// Token: 0x04000859 RID: 2137
		private RasterDitheringMethod a;

		// Token: 0x0400085A RID: 2138
		private ColorResolutionCommandPaletteFlags a;

		// Token: 0x0400085B RID: 2139
		private RasterColor[] a;

		// Token: 0x0400085C RID: 2140
		private int b;

		// Token: 0x0400085D RID: 2141
		private bool a;

		// Token: 0x0400085E RID: 2142
		private RasterImage b;

		// Token: 0x0400085F RID: 2143
		private EventHandler<ColorResolutionCommandDataEventArgs> a;

		// Token: 0x04000860 RID: 2144
		private int c;
	}
}
