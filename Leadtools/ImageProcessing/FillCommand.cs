using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Fills the specified image with the specified color. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Filling|Fills|Colors</keywords>
	/// <remarks>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
	/// </remarks>
	/// <example>
	///   <para>This example will load an image then fill it with blue color</para>
	///   <code lang="VB">        Public Sub FillCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "FillCommand.bmp")
	///
	///    ' Load the source image from disk
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Fill the image with blue color
	///    Dim command As FillCommand = New FillCommand()
	///    command.Color = New RasterColor(0, 0, 255)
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
	///   <code lang="CS">      public void FillCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "FillCommand.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // Fill the image with blue color
	///    FillCommand command = new FillCommand();
	///    command.Color = new RasterColor(0, 0, 255);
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
	///   <code lang="SilverlightCSharp">      public void FillCommandExample(RasterImage image, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Fill the image with blue color
	///    FillCommand command = new FillCommand();
	///    command.Color = new RasterColor(0, 0, 255);
	///    command.Run(image);
	///
	///    // Save it to disk
	///    codecs.Save(image, destStream, RasterImageFormat.Bmp, 24);
	///
	///    // Clean Up
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub FillCommandExample(ByVal image As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Fill the image with blue color
	///    Dim command As FillCommand = New FillCommand()
	///    command.Color = New RasterColor(0, 0, 255)
	///    command.Run(image)
	///
	///    ' Save it to disk
	///    codecs.Save(image, destStream, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean Up
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x020002C0 RID: 704
	public class FillCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.FillCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="color">The fill color.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.FillCommand" />.</example>
		// Token: 0x060009EE RID: 2542 RVA: 0x00019FB8 File Offset: 0x000193B8
		public FillCommand(RasterColor color)
		{
			this.a = color;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.FillCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.FillCommand" />.</example>
		// Token: 0x060009EF RID: 2543 RVA: 0x00019F90 File Offset: 0x00019390
		public FillCommand()
		{
			RasterColor rasterColor = new RasterColor(255, 0, 0);
			this.a = rasterColor;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060009F0 RID: 2544 RVA: 0x00019F50 File Offset: 0x00019350
		public override string ToString()
		{
			return "Fill";
		}

		/// <summary>Gets or sets the fill color. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The fill color.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.FillCommand" />.</example>
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x00019F64 File Offset: 0x00019364
		// (set) Token: 0x060009F2 RID: 2546 RVA: 0x00019F7C File Offset: 0x0001937C
		public RasterColor Color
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
		// Token: 0x060009F3 RID: 2547 RVA: 0x00019FD4 File Offset: 0x000193D4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				RasterColor rasterColor = this.a;
				RasterColor rasterColor2 = this.a;
				result = <Module>.L_FillBitmap2((_BITMAPHANDLE*)bitmap.ToPointer(), rasterColor2.ColorRef, rasterColor.A);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x04000B3A RID: 2874
		private RasterColor a;
	}
}
