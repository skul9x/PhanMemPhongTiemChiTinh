using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Rotates an image by the number of degrees specified. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Rotating</keywords>
	/// <remarks>
	///   <para>This command has the following features:</para>
	///   <list type="bullet">
	///     <item>
	///       <description>It uses the center of the image as the center of
	///                   rotation.</description>
	///     </item>
	///     <item>
	///       <description>It can rotate the image clockwise or counterclockwise up to
	///                   360 degrees in 100th-degree increments.</description>
	///     </item>
	///     <item>
	///       <description>It can resize the image to accommodate the rotated height and
	///                   width, or it can retain the original height and width, cropping the image
	///                   as necessary.</description>
	///     </item>
	///     <item>
	///       <description>
	///                       It uses <see cref="P:Leadtools.ImageProcessing.RotateCommand.FillColor" /> as the background
	///                       color to fill any new area created by the rotation.
	///                   </description>
	///     </item>
	///   </list>
	///   <para>
	///     <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Resample</see> and
	///               <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Bicubic</see> can be combined
	///               with <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Resize</see>, but they
	///               can not be combined with each other.
	///           </para>
	///   <para>
	///               If <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Resize</see> is set, then
	///               the image is resized. Otherwise, the image is cropped.
	///           </para>
	///   <para>
	///               Interpolation can be done while rotating certain images. This produces superior
	///               output, eliminating the jaggedness occurring when rotating images at angles
	///               that are not multiples of 90. (ie when
	///               <see cref="P:Leadtools.ImageProcessing.RotateCommand.Angle">RotateCommand.Angle</see> is not a multiple of
	///               9000).
	///           </para>
	///   <para>The only images that are interpolated are:</para>
	///   <list type="bullet">
	///     <item>
	///       <description>
	///                       8-bit grayscale images (for best results, all gray values should be in
	///                       the image palette). If the rotation doesn not give the expected
	///                       results, you can use <see cref="T:Leadtools.ImageProcessing.GrayscaleCommand" /> with
	///                       <see cref="P:Leadtools.ImageProcessing.GrayscaleCommand.BitsPerPixel">GrayscaleCommand.BitsPerPixel</see>
	///                       = 8 to change the image into a proper grayscale image.
	///                   </description>
	///     </item>
	///     <item>
	///       <description>
	///                       12-bit and 16-bit grayscale images that do not have a palette.
	///                       Grayscale image can have a palette if they have been loaded from
	///                       certain DICOM images or if the <see cref="T:Leadtools.ImageProcessing.Core.WindowLevelCommand" />
	///                       has been used. Use <see cref="T:Leadtools.ImageProcessing.GrayscaleCommand" /> with
	///                       <see cref="P:Leadtools.ImageProcessing.GrayscaleCommand.BitsPerPixel">GrayscaleCommand.BitsPerPixel</see>
	///                       = 12 or <see cref="T:Leadtools.ImageProcessing.GrayscaleCommand" /> with
	///                       <see cref="P:Leadtools.ImageProcessing.GrayscaleCommand.BitsPerPixel">GrayscaleCommand.BitsPerPixel</see>
	///                       = 16 if <see cref="T:Leadtools.ImageProcessing.RotateCommand" /> does not seem to do any
	///                       interpolation during the rotation.
	///                   </description>
	///     </item>
	///     <item>
	///       <description>16-bit color images</description>
	///     </item>
	///     <item>
	///       <description>24-bit, 32-bit, 48-bit and 64-bit color images</description>
	///     </item>
	///   </list>
	///   <para>
	///               For all other images, <see cref="T:Leadtools.ImageProcessing.RotateCommand" /> ignores the resampling
	///               flags and the rotate is performed without interpolation.
	///           </para>
	///   <para>
	///               For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Processing an
	///               Image</see>.
	///           </para>
	/// </remarks>
	/// <example>
	///   <para>This example will load an image, rotate it by 45 degrees and then save it back to disk</para>
	///   <code lang="VB">        Public Sub RotateCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "RotateCommand.bmp")
	///
	///    ' Load the source image from disk
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Rotate the image by 45 degrees
	///    Dim command As RotateCommand = New RotateCommand()
	///    command.Angle = 45 * 100
	///    command.FillColor = New RasterColor(255, 255, 255)
	///    command.Flags = RotateCommandFlags.Bicubic
	///    command.Run(image)
	///
	///    ' Save it to disk
	///    codecs.Save(image, destFileName, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean Up
	///    image.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void RotateCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "RotateCommand.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // Rotate the image by 45 degrees
	///    RotateCommand command = new RotateCommand();
	///    command.Angle = 45 * 100;
	///    command.FillColor = new RasterColor(255, 255, 255);
	///    command.Flags = RotateCommandFlags.Bicubic;
	///    command.Run(image);
	///
	///    // Save it to disk
	///    codecs.Save(image, destFileName, RasterImageFormat.Bmp, 24);
	///
	///    // Clean Up
	///    image.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void RotateCommandExample(RasterImage image, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Rotate the image by 45 degrees
	///    RotateCommand command = new RotateCommand();
	///    command.Angle = 45 * 100;
	///    command.FillColor = new RasterColor(255, 255, 255);
	///    command.Flags = RotateCommandFlags.Bicubic;
	///    command.Run(image);
	///
	///    // Save it to disk
	///    codecs.Save(image, destStream, RasterImageFormat.Bmp, 24);
	///
	///    // Clean Up
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub RotateCommandExample(ByVal image As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Rotate the image by 45 degrees
	///    Dim command As RotateCommand = New RotateCommand()
	///    command.Angle = 45 * 100
	///    command.FillColor = New RasterColor(255, 255, 255)
	///    command.Flags = RotateCommandFlags.Bicubic
	///    command.Run(image)
	///
	///    ' Save it to disk
	///    codecs.Save(image, destStream, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean Up
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x020002C6 RID: 710
	public class RotateCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.RotateCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="angle">Hundredths of degrees to rotate (+/-). This can be a number from 1 to 36,000. 
		///       A positive value will rotate the image in a clockwise rotation, while a negative value will rotate 
		///       the image in a counter-clockwise rotation.</param>
		/// <param name="flags">Flag to keep the resulting image the same size as the original image or to resize 
		///       according to the rotation direction specified.</param>
		/// <param name="fillColor">The background fill color.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.RotateCommand" />.</example>
		// Token: 0x06000A0E RID: 2574 RVA: 0x0001A59C File Offset: 0x0001999C
		public RotateCommand(int angle, RotateCommandFlags flags, RasterColor fillColor)
		{
			this.a = angle;
			this.a = flags;
			this.a = fillColor;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.RotateCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.RotateCommand" />.</example>
		// Token: 0x06000A0F RID: 2575 RVA: 0x0001A568 File Offset: 0x00019968
		public RotateCommand()
		{
			this.a = 4500;
			this.a = (RotateCommandFlags.Bicubic | RotateCommandFlags.Resize);
			RasterColor rasterColor = RasterColor.FromColorRef(0U);
			this.a = rasterColor;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000A10 RID: 2576 RVA: 0x0001A4D8 File Offset: 0x000198D8
		public override string ToString()
		{
			return "Rotate";
		}

		/// <summary>Gets or sets the rotation angle <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>Hundredths of degrees to rotate (+/-). This can be a number from 1 to 36,000. 
		///       A positive value will rotate the image in a clockwise rotation, while a negative value will rotate 
		///       the image in a counter-clockwise rotation.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.RotateCommand" />.</example>
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x0001A4EC File Offset: 0x000198EC
		// (set) Token: 0x06000A12 RID: 2578 RVA: 0x0001A500 File Offset: 0x00019900
		public int Angle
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

		/// <summary>Gets or sets the flag to keep the resulting image the same size as the original image or to resize 
		///       according to the rotation direction specified. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>Flag to keep the resulting image the same size as the original image or to resize 
		///       according to the rotation direction specified.</value>
		/// <remarks>
		///   <para>
		///     <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Resample</see> and <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags..Bicubic</see> can be combined
		///       with <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Resize</see>, but they can not be combined with each other. Therefore, you can pass
		///       <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Resample</see> Or <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Resize</see>,
		///       but not <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Resample</see> | <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags..Bicubic</see>.</para>
		///   <para>If <see cref="T:Leadtools.ImageProcessing.RotateCommandFlags">RotateCommandFlags.Resize</see> is set, then the image is resized. Otherwise, the image is cropped.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.RotateCommand" />.</example>
		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x0001A514 File Offset: 0x00019914
		// (set) Token: 0x06000A14 RID: 2580 RVA: 0x0001A528 File Offset: 0x00019928
		public RotateCommandFlags Flags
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

		/// <summary>Gets or sets the background fill color. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The background fill color.</value>
		/// <remarks>Used to fill any new area created by the rotation.</remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.RotateCommand" />.</example>
		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x0001A53C File Offset: 0x0001993C
		// (set) Token: 0x06000A16 RID: 2582 RVA: 0x0001A554 File Offset: 0x00019954
		public RasterColor FillColor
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
		// Token: 0x06000A17 RID: 2583 RVA: 0x0001A5C4 File Offset: 0x000199C4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				RasterColor rasterColor = this.a;
				RotateCommandFlags rotateCommandFlags = this.a;
				int num = this.a;
				result = <Module>.L_RotateBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), num, (uint)rotateCommandFlags, rasterColor.ColorRef);
			}
			finally
			{
				changedFlags |= (RasterImageChangedFlags.Data | RasterImageChangedFlags.Size);
				if (image.HasRegion)
				{
					changedFlags |= RasterImageChangedFlags.Region;
				}
			}
			return result;
		}

		// Token: 0x04000B40 RID: 2880
		private int a;

		// Token: 0x04000B41 RID: 2881
		private RotateCommandFlags a;

		// Token: 0x04000B42 RID: 2882
		private RasterColor a;
	}
}
