using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Converts a 1-, 4-, 8-, 16-, 24-, or 32-bit <see cref="T:Leadtools.RasterImage" /> to an 8-bit, 12-bit, or 16-bit grayscale image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Grayscale images|Lookup tables|LUTs|RGB</keywords>
	/// <remarks>
	///   <para>The <see cref="T:Leadtools.ImageProcessing.CreateGrayscaleImageCommand" /> command works by creating a new image in the <see cref="P:Leadtools.ImageProcessing.CreateGrayscaleImageCommand.DestinationImage" />
	///       property from the image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method.</para>
	///   <para>The destination image will have either 8, 12, or 16 bits/pixel grayscale values.</para>
	///   <para>When converting to 12-bit or 16-bit grayscale, a Lookup table (LUT) is not used. When converting to 8-bit grayscale, a
	///       LUT is used to get the RGB for each input pixel. The grayscale value corresponding to that RGB triple is used in the
	///       destination image</para>
	///   <para>
	///     <see cref="P:Leadtools.ImageProcessing.CreateGrayscaleImageCommand.LowBit" /> and <see cref="P:Leadtools.ImageProcessing.CreateGrayscaleImageCommand.HighBit" /> are used when
	///       converting to 12-bit or 16-bit grayscale, So the appropriate values must set before calling the
	///       <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method.</para>
	///   <para>This command does not support 32-bit grayscale images.</para>
	///   <para>This command does not support signed images.</para>
	/// </remarks>
	/// <seealso cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</seealso>
	/// <seealso cref="T:Leadtools.Topics.GrayScaleImages">Grayscale Images</seealso>
	/// <example>
	///   <para>This example loads an image and changes it to 16-bit grayscale.</para>
	///   <code lang="VB">      Public Sub CreateGrayscaleImageCommandExample()
	///    Dim codecs As New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_CreateGrayscaleImage.bmp")
	///
	///    ' Load the source image from disk
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Create a grayscale image
	///    Dim cmd As New CreateGrayscaleImageCommand()
	///    cmd.BitsPerPixel = 16
	///    cmd.LowBit = 0
	///    cmd.HighBit = 15
	///    cmd.Run(srcImage)
	///
	///    Dim destImage As RasterImage = cmd.DestinationImage
	///
	///    ' Save the image to disk
	///    codecs.Save( _
	///       destImage, _
	///       destFileName, _
	///       RasterImageFormat.Bmp, _
	///       16)
	///
	///    ' Clean up
	///    destImage.Dispose()
	///    srcImage.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void CreateGrayscaleImageCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_CreateGrayscaleImage.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    // Create a grayscale image
	///    CreateGrayscaleImageCommand cmd = new CreateGrayscaleImageCommand();
	///    cmd.BitsPerPixel = 16;
	///    cmd.LowBit = 0;
	///    cmd.HighBit = 15;
	///    cmd.Run(srcImage);
	///
	///    RasterImage destImage = cmd.DestinationImage;
	///
	///    // Save the image to disk
	///    codecs.Save(
	///       destImage,
	///       destFileName,
	///       RasterImageFormat.Bmp,
	///       16);
	///
	///    // Clean up
	///    destImage.Dispose();
	///    srcImage.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void CreateGrayscaleImageCommandExample(RasterImage srcImage, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Create a grayscale image
	///    CreateGrayscaleImageCommand cmd = new CreateGrayscaleImageCommand();
	///    cmd.BitsPerPixel = 16;
	///    cmd.LowBit = 0;
	///    cmd.HighBit = 15;
	///    cmd.Run(srcImage);
	///
	///    RasterImage destImage = cmd.DestinationImage;
	///
	///    // Save the image to disk
	///    codecs.Save(
	///       destImage,
	///       destStream,
	///       RasterImageFormat.Bmp,
	///       16);
	///
	///    // Clean up
	///    destImage.Dispose();
	///    srcImage.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub CreateGrayscaleImageCommandExample(ByVal srcImage As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Create a grayscale image
	///    Dim cmd As CreateGrayscaleImageCommand = New CreateGrayscaleImageCommand()
	///    cmd.BitsPerPixel = 16
	///    cmd.LowBit = 0
	///    cmd.HighBit = 15
	///    cmd.Run(srcImage)
	///
	///    Dim destImage As RasterImage = cmd.DestinationImage
	///
	///    ' Save the image to disk
	///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 16)
	///
	///    ' Clean up
	///    destImage.Dispose()
	///    srcImage.Dispose()
	/// End Sub</code>
	/// </example>
	/// <seealso cref="T:Leadtools.Drawing.RasterPaintCallbacks" />
	/// <seealso cref="T:Leadtools.Topics.ImplementingCustomPaint">Implementing custom paint</seealso>
	// Token: 0x020002BD RID: 701
	public class CreateGrayscaleImageCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.CreateGrayscaleImageCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="bitsPerPixel">Value that indicates the number of bits for the destination image. Valid values are 8, 12, or 16.</param>
		/// <param name="lowBit">Value that indicates the low bit used for window leveling when the <paramref name="bitsPerPixel" />
		///       is 12 or 16.</param>
		/// <param name="highBit">Value that indicates the high bit used for window leveling when the <paramref name="bitsPerPixel" />
		///       is 12 or 16.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CreateGrayscaleImageCommand" />.</example>
		// Token: 0x060009D8 RID: 2520 RVA: 0x00019CA8 File Offset: 0x000190A8
		public CreateGrayscaleImageCommand(int bitsPerPixel, int lowBit, int highBit)
		{
			this.a = bitsPerPixel;
			this.b = lowBit;
			this.c = highBit;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.CreateGrayscaleImageCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CreateGrayscaleImageCommand" />.</example>
		// Token: 0x060009D9 RID: 2521 RVA: 0x00019C7C File Offset: 0x0001907C
		public CreateGrayscaleImageCommand()
		{
			this.a = 16;
			this.b = 0;
			this.c = 15;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060009DA RID: 2522 RVA: 0x00019BDC File Offset: 0x00018FDC
		public override string ToString()
		{
			return "CreateGrayscaleImageCommand";
		}

		/// <summary>Gets or sets the number of bits for the destination image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The number of bits for the destination image. Valid values are 8, 12, or 16.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CreateGrayscaleImageCommand" />.</example>
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x00019BF0 File Offset: 0x00018FF0
		// (set) Token: 0x060009DC RID: 2524 RVA: 0x00019C04 File Offset: 0x00019004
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

		/// <summary>Gets or sets the low bit used for window leveling when the <see cref="P:Leadtools.ImageProcessing.CreateGrayscaleImageCommand.BitsPerPixel" /> is 12 or 16. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The low bit used for window leveling when the <see cref="P:Leadtools.ImageProcessing.CreateGrayscaleImageCommand.BitsPerPixel" /> is 12 or 16.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CreateGrayscaleImageCommand" />.</example>
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x00019C18 File Offset: 0x00019018
		// (set) Token: 0x060009DE RID: 2526 RVA: 0x00019C2C File Offset: 0x0001902C
		public int LowBit
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		/// <summary>Gets or sets the high bit used for window leveling when the <see cref="P:Leadtools.ImageProcessing.CreateGrayscaleImageCommand.BitsPerPixel" /> is 12 or 16. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The high bit used for window leveling when the <see cref="P:Leadtools.ImageProcessing.CreateGrayscaleImageCommand.BitsPerPixel" /> is 12 or 16.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CreateGrayscaleImageCommand" />.</example>
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x00019C40 File Offset: 0x00019040
		// (set) Token: 0x060009E0 RID: 2528 RVA: 0x00019C54 File Offset: 0x00019054
		public int HighBit
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		/// <summary>Gets the resulting image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The resulting <see cref="T:Leadtools.RasterImage" />.</value>
		/// <remarks>
		///   <para>The <see cref="T:Leadtools.ImageProcessing.CreateGrayscaleImageCommand" /> command works by creating a new image in the <see cref="P:Leadtools.ImageProcessing.CreateGrayscaleImageCommand.DestinationImage" /> property from
		///       the image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CreateGrayscaleImageCommand" />.</example>
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060009E1 RID: 2529 RVA: 0x00019C68 File Offset: 0x00019068
		public RasterImage DestinationImage
		{
			get
			{
				return this.a;
			}
		}

		/// <exclude />
		// Token: 0x060009E2 RID: 2530 RVA: 0x00019CD0 File Offset: 0x000190D0
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				_BITMAPHANDLE bitmaphandle;
				*(ref bitmaphandle + 132) = this.b;
				*(ref bitmaphandle + 136) = this.c;
				int num = this.a;
				int num2 = <Module>.L_CreateGrayScaleBitmap(&bitmaphandle, (_BITMAPHANDLE*)bitmap.ToPointer(), num);
				if (num2 == 1)
				{
					IntPtr bitmapHandle = new IntPtr((void*)(&bitmaphandle));
					this.a = RasterImage.CreateFromBitmapHandle(bitmapHandle);
				}
				result = num2;
			}
			finally
			{
			}
			return result;
		}

		// Token: 0x04000B34 RID: 2868
		private int a;

		// Token: 0x04000B35 RID: 2869
		private RasterImage a;

		// Token: 0x04000B36 RID: 2870
		private int b;

		// Token: 0x04000B37 RID: 2871
		private int c;
	}
}
