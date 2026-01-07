using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Converts a 1-, 4-, 8-, 16-, 24-, or 32-bit image to an 8-bit, 12-bit, or 16-bit grayscale image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Converting|Grayscale images|Lookup tables|LUTs|RGB</keywords>
	/// <remarks>
	///   <para>Support for 12 and 16-bit grayscale images is available only in the
	///       <see cref="T:Leadtools.Topics.DocumentMedicalEditionSupportAndLicensingRequirements">Document/Medical Imaging</see> editions.</para>
	///   <para>The resulting image can be an 8-bit, 12-bit, or 16-bit grayscale image. Once the function is complete, the 
	///       <see cref="P:Leadtools.RasterImage.GrayscaleMode">RasterImage.GrayscaleMode</see> property will indicate the type of grayscale image.</para>
	///   <para>When converting to 12-bit or 16-bit grayscale, the <see cref="M:Leadtools.RasterImage.GetLookupTable">RasterImage.GetLookupTable</see> is not used.
	///       When converting to 8-bit grayscale, the <see cref="M:Leadtools.RasterImage.GetLookupTable">RasterImage.GetLookupTable</see> is used to get the RGB for each
	///       input pixel.  The grayscale value corresponding to that RGB triple is used in the destination image.</para>
	///   <p>
	///       This method does not support signed images.
	///       </p>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.GrayScaleImages">Grayscale Images</see>.</para>
	/// </remarks>
	/// <example>
	///   <para>This example will load a 24-bit image then convert it to a grayscale image with 8, 12 and 16 bits/pixel</para>
	///   <code lang="VB">        Public Sub GrayscaleCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName8 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_grayscale8.jpg")
	///    Dim destFileName12 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_grayscale12.jpg")
	///    Dim destFileName16 As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_grayscale16.jpg")
	///
	///    ' Load the source image from disk as 24-bits/pixel
	///    Dim image As RasterImage = codecs.Load(srcFileName, 24, CodecsLoadByteOrder.Bgr, 1, 1)
	///
	///    ' Check the grayscale mode
	///    Console.WriteLine("Grsyscale mode of original image = {0}", image.GrayscaleMode)
	///
	///    ' Convert to 8-bit grayscale
	///    Dim command As GrayscaleCommand = New GrayscaleCommand()
	///    command.BitsPerPixel = 8
	///    command.Run(image)
	///
	///    ' Check the grayscale mode
	///    Console.WriteLine("Grsyscale mode after grayscale command with 8 bpp = {0}", image.GrayscaleMode)
	///
	///    ' Save it to disk
	///
	///    codecs.Options.Jpeg.Save.QualityFactor = 2
	///    codecs.Save(image, destFileName8, RasterImageFormat.Jpeg, 8)
	///    image.Dispose()
	///
	///    ' Load the image again this time grayscale to 12-bits/pixel
	///    image = codecs.Load(srcFileName, 24, CodecsLoadByteOrder.Bgr, 1, 1)
	///    command.BitsPerPixel = 12
	///    command.Run(image)
	///    Console.WriteLine("Grsyscale mode after grayscale command with 12 bpp = {0}", image.GrayscaleMode)
	///    codecs.Options.Jpeg.Save.QualityFactor = 2
	///    codecs.Save(image, destFileName12, RasterImageFormat.Jpeg, 12)
	///    image.Dispose()
	///
	///    ' Load the image again this time grayscale to 16-bits/pixel
	///    image = codecs.Load(srcFileName, 24, CodecsLoadByteOrder.Bgr, 1, 1)
	///    command.BitsPerPixel = 16
	///    command.Run(image)
	///    Console.WriteLine("Grsyscale mode after grayscale command with 16 bpp = {0}", image.GrayscaleMode)
	///
	///    ' When saving 16-bit jpegs, you must use lossless quality factor
	///    codecs.Options.Jpeg.Save.QualityFactor = 0
	///    codecs.Save(image, destFileName16, RasterImageFormat.Jpeg, 16)
	///    image.Dispose()
	///
	///    ' Clean Up
	///    image.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void GrayscaleCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName8 = Path.Combine(LEAD_VARS.ImagesDir,"Image1_grayscale8.jpg");
	///    string destFileName12 = Path.Combine(LEAD_VARS.ImagesDir, "Image1_grayscale12.jpg");
	///    string destFileName16 = Path.Combine(LEAD_VARS.ImagesDir, "Image1_grayscale16.jpg");
	///
	///    // Load the source image from disk as 24-bits/pixel
	///    RasterImage image = codecs.Load(srcFileName, 24, CodecsLoadByteOrder.Bgr, 1, 1);
	///
	///    // Check the grayscale mode
	///    Console.WriteLine("Grsyscale mode of original image = {0}", image.GrayscaleMode);
	///
	///    // Convert to 8-bit grayscale
	///    GrayscaleCommand command = new GrayscaleCommand();
	///    command.BitsPerPixel = 8;
	///    command.Run(image);
	///
	///    // Check the grayscale mode
	///    Console.WriteLine("Grsyscale mode after grayscale command with 8 bpp = {0}", image.GrayscaleMode);
	///
	///    // Save it to disk
	///
	///    codecs.Options.Jpeg.Save.QualityFactor = 2;
	///    codecs.Save(image, destFileName8, RasterImageFormat.Jpeg, 8);
	///    image.Dispose();
	///
	///    // Load the image again this time grayscale to 12-bits/pixel
	///    image = codecs.Load(srcFileName, 24, CodecsLoadByteOrder.Bgr, 1, 1);
	///    command.BitsPerPixel = 12;
	///    command.Run(image);
	///    Console.WriteLine("Grsyscale mode after grayscale command with 12 bpp = {0}", image.GrayscaleMode);
	///    codecs.Options.Jpeg.Save.QualityFactor = 2;
	///    codecs.Save(image, destFileName12, RasterImageFormat.Jpeg, 12);
	///    image.Dispose();
	///
	///    // Load the image again this time grayscale to 16-bits/pixel
	///    image = codecs.Load(srcFileName, 24, CodecsLoadByteOrder.Bgr, 1, 1);
	///    command.BitsPerPixel = 16;
	///    command.Run(image);
	///    Console.WriteLine("Grsyscale mode after grayscale command with 16 bpp = {0}", image.GrayscaleMode);
	///
	///    // When saving 16-bit jpegs, you must use lossless quality factor
	///    codecs.Options.Jpeg.Save.QualityFactor = 0;
	///    codecs.Save(image, destFileName16, RasterImageFormat.Jpeg, 16);
	///    image.Dispose();
	///
	///    // Clean Up
	///    image.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void GrayscaleCommandExample(RasterImage image, Stream destStream8, Stream destStream12, Stream destStream16)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    RasterImage temp = image.Clone();
	///    // Check the grayscale mode
	///    Debug.WriteLine("Grsyscale mode of original image = {0}", image.GrayscaleMode);
	///
	///    // Convert to 8-bit grayscale
	///    GrayscaleCommand command = new GrayscaleCommand();
	///    command.BitsPerPixel = 8;
	///    command.Run(image);
	///
	///    // Check the grayscale mode
	///    Debug.WriteLine("Grsyscale mode after grayscale command with 8 bpp = {0}", image.GrayscaleMode);
	///    Debug.Assert(image.GrayscaleMode == RasterGrayscaleMode.OrderedInverse || image.GrayscaleMode == RasterGrayscaleMode.OrderedNormal);
	///
	///    // Save it to disk
	///    codecs.Options.Jpeg.Save.QualityFactor = 2;
	///    codecs.Save(image, destStream8, RasterImageFormat.Jpeg, 8);
	///    image.Dispose();
	///
	///    // this time grayscale to 12-bits/pixel
	///    image = temp.Clone();
	///    command.BitsPerPixel = 12;
	///    command.Run(image);
	///    Debug.WriteLine("Grsyscale mode after grayscale command with 12 bpp = {0}", image.GrayscaleMode);
	///    codecs.Options.Jpeg.Save.QualityFactor = 2;
	///    codecs.Save(image, destStream12, RasterImageFormat.Jpeg, 12);
	///    image.Dispose();
	///
	///    // this time grayscale to 16-bits/pixel
	///    image = temp.Clone();
	///    command.BitsPerPixel = 16;
	///    command.Run(image);
	///    Debug.WriteLine("Grsyscale mode after grayscale command with 16 bpp = {0}", image.GrayscaleMode);
	///
	///    // When saving 16-bit jpegs, you must use lossless quality factor
	///    codecs.Options.Jpeg.Save.QualityFactor = 0;
	///    codecs.Save(image, destStream16, RasterImageFormat.Jpeg, 16);
	///    image.Dispose();
	///
	///    // Clean Up
	///    temp.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub GrayscaleCommandExample(ByVal image As RasterImage, ByVal destStream8 As Stream, ByVal destStream12 As Stream, ByVal destStream16 As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    Dim temp As RasterImage = image.Clone()
	///    ' Check the grayscale mode
	///    Debug.WriteLine("Grsyscale mode of original image = {0}", image.GrayscaleMode)
	///
	///    ' Convert to 8-bit grayscale
	///    Dim command As GrayscaleCommand = New GrayscaleCommand()
	///    command.BitsPerPixel = 8
	///    command.Run(image)
	///
	///    ' Check the grayscale mode
	///    Debug.WriteLine("Grsyscale mode after grayscale command with 8 bpp = {0}", image.GrayscaleMode)
	///    Debug.Assert(image.GrayscaleMode = RasterGrayscaleMode.OrderedInverse OrElse image.GrayscaleMode = RasterGrayscaleMode.OrderedNormal)
	///
	///    ' Save it to disk
	///    codecs.Options.Jpeg.Save.QualityFactor = 2
	///    codecs.Save(image, destStream8, RasterImageFormat.Jpeg, 8)
	///    image.Dispose()
	///
	///    ' this time grayscale to 12-bits/pixel
	///    image = temp.Clone()
	///    command.BitsPerPixel = 12
	///    command.Run(image)
	///    Debug.WriteLine("Grsyscale mode after grayscale command with 12 bpp = {0}", image.GrayscaleMode)
	///    codecs.Options.Jpeg.Save.QualityFactor = 2
	///    codecs.Save(image, destStream12, RasterImageFormat.Jpeg, 12)
	///    image.Dispose()
	///
	///    ' this time grayscale to 16-bits/pixel
	///    image = temp.Clone()
	///    command.BitsPerPixel = 16
	///    command.Run(image)
	///    Debug.WriteLine("Grsyscale mode after grayscale command with 16 bpp = {0}", image.GrayscaleMode)
	///
	///    ' When saving 16-bit jpegs, you must use lossless quality factor
	///    codecs.Options.Jpeg.Save.QualityFactor = 0
	///    codecs.Save(image, destStream16, RasterImageFormat.Jpeg, 16)
	///    image.Dispose()
	///
	///    ' Clean Up
	///    temp.Dispose()
	/// End Sub</code>
	/// </example>
	/// <seealso cref="T:Leadtools.Drawing.RasterPaintCallbacks" />
	/// <seealso cref="T:Leadtools.Topics.ImplementingCustomPaint">Implementing custom paint</seealso>
	// Token: 0x020002C2 RID: 706
	public class GrayscaleCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.GrayscaleCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="bitsPerPixel">Value indicating the number of bits in the destination image.  Valid values are 8, 12, or 16.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.GrayscaleCommand" />.</example>
		// Token: 0x060009FA RID: 2554 RVA: 0x0001A19C File Offset: 0x0001959C
		public GrayscaleCommand(int bitsPerPixel)
		{
			this.a = bitsPerPixel;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.GrayscaleCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.GrayscaleCommand" />.</example>
		// Token: 0x060009FB RID: 2555 RVA: 0x0001A180 File Offset: 0x00019580
		public GrayscaleCommand()
		{
			this.a = 16;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060009FC RID: 2556 RVA: 0x0001A144 File Offset: 0x00019544
		public override string ToString()
		{
			return "Grayscale";
		}

		/// <summary>Gets or sets a value indicating the number of bits in the destination image.  Valid values are 8, 12, or 16. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A value indicating the number of bits in the destination image.  Valid values are 8, 12, or 16.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.GrayscaleCommand" />.</example>
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060009FD RID: 2557 RVA: 0x0001A158 File Offset: 0x00019558
		// (set) Token: 0x060009FE RID: 2558 RVA: 0x0001A16C File Offset: 0x0001956C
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

		/// <exclude />
		// Token: 0x060009FF RID: 2559 RVA: 0x0001A1B8 File Offset: 0x000195B8
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				int num = this.a;
				result = <Module>.L_GrayScaleBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), num);
			}
			finally
			{
				changedFlags |= (RasterImageChangedFlags.Data | RasterImageChangedFlags.LookupTablePalette | RasterImageChangedFlags.Palette | RasterImageChangedFlags.BitsPerPixel);
				if (image.HasRegion)
				{
					changedFlags |= RasterImageChangedFlags.Region;
				}
			}
			return result;
		}

		// Token: 0x04000B3C RID: 2876
		private int a;
	}
}
