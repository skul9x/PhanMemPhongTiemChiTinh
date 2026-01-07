using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Fills the image alpha values, while preserving the other image components. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Alpha|Transparency</keywords>
	/// <remarks>
	///       This command only works with images that are 32 or 64-bit bits per pixel.
	///       </remarks>
	/// <example>
	///   <para>This example will load an image, convert it to 32-bit/pixel and then set the alpha values to half the maximum allowed</para>
	///   <code lang="VB">        Public Sub SetAlphaValuesCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "SetAlphaValuesCommand.bmp")
	///
	///    ' Load the source image from disk
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Convert the image to 32-bits/pixel
	///    Dim colorResolution As ColorResolutionCommand = New ColorResolutionCommand(ColorResolutionCommandMode.InPlace, 32, RasterByteOrder.Bgr, RasterDitheringMethod.None, ColorResolutionCommandPaletteFlags.None, Nothing)
	///    colorResolution.Run(image)
	///    Debug.Assert(image.BitsPerPixel = 32)
	///
	///    ' Set the alpha values
	///    Dim setAlphaValues As SetAlphaValuesCommand = New SetAlphaValuesCommand()
	///    setAlphaValues.Alpha = 128
	///    setAlphaValues.Run(image)
	///
	///    ' Save the image back to disk
	///    codecs.Save(image, destFileName, RasterImageFormat.Bmp, 32)
	///
	///    ' Clean Up
	///    image.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void SetAlphaValuesCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "SetAlphaValuesCommand.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // Convert the image to 32-bits/pixel
	///    ColorResolutionCommand colorResolution = new ColorResolutionCommand(
	///       ColorResolutionCommandMode.InPlace,
	///       32,
	///       RasterByteOrder.Bgr,
	///       RasterDitheringMethod.None,
	///       ColorResolutionCommandPaletteFlags.None,
	///       null);
	///    colorResolution.Run(image);
	///    Debug.Assert(image.BitsPerPixel == 32);
	///
	///    // Set the alpha values
	///    SetAlphaValuesCommand setAlphaValues = new SetAlphaValuesCommand();
	///    setAlphaValues.Alpha = 128;
	///    setAlphaValues.Run(image);
	///
	///    // Save the image back to disk
	///    codecs.Save(image, destFileName, RasterImageFormat.Bmp, 32);
	///
	///    // Clean Up
	///    image.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void SetAlphaValuesCommandExample(RasterImage image, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Convert the image to 32-bits/pixel
	///    ColorResolutionCommand colorResolution = new ColorResolutionCommand(
	///       ColorResolutionCommandMode.InPlace,
	///       32,
	///       RasterByteOrder.Bgr,
	///       RasterDitheringMethod.None,
	///       ColorResolutionCommandPaletteFlags.None,
	///       null);
	///    colorResolution.Run(image);
	///    Debug.Assert(image.BitsPerPixel == 32);
	///
	///    // Set the alpha values
	///    SetAlphaValuesCommand setAlphaValues = new SetAlphaValuesCommand();
	///    setAlphaValues.Alpha = 128;
	///    setAlphaValues.Run(image);
	///
	///    // Save the image back to disk
	///    codecs.Save(image, destStream, RasterImageFormat.Bmp, 32);
	///
	///    // Clean Up
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub SetAlphaValuesCommandExample(ByVal image As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Convert the image to 32-bits/pixel
	///    Dim colorResolution As ColorResolutionCommand = New ColorResolutionCommand(ColorResolutionCommandMode.InPlace, 32, RasterByteOrder.Bgr, RasterDitheringMethod.None, ColorResolutionCommandPaletteFlags.None, Nothing)
	///    colorResolution.Run(image)
	///    Debug.Assert(image.BitsPerPixel = 32)
	///
	///    ' Set the alpha values
	///    Dim setAlphaValues As SetAlphaValuesCommand = New SetAlphaValuesCommand()
	///    setAlphaValues.Alpha = 128
	///    setAlphaValues.Run(image)
	///
	///    ' Save the image back to disk
	///    codecs.Save(image, destStream, RasterImageFormat.Bmp, 32)
	///
	///    ' Clean Up
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x020002CA RID: 714
	public class SetAlphaValuesCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.SetAlphaValuesCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="alpha">Alpha value to set.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.SetAlphaValuesCommand" />.</example>
		// Token: 0x06000A22 RID: 2594 RVA: 0x0001A838 File Offset: 0x00019C38
		public SetAlphaValuesCommand(int alpha)
		{
			this.a = alpha;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.SetAlphaValuesCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.SetAlphaValuesCommand" />.</example>
		// Token: 0x06000A23 RID: 2595 RVA: 0x0001A818 File Offset: 0x00019C18
		public SetAlphaValuesCommand()
		{
			this.a = 65535;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000A24 RID: 2596 RVA: 0x0001A7DC File Offset: 0x00019BDC
		public override string ToString()
		{
			return "Set Alpha Values";
		}

		/// <summary>Gets or sets the alpha component value. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The alpha component value</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.SetAlphaValuesCommand" />.</example>
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000A25 RID: 2597 RVA: 0x0001A7F0 File Offset: 0x00019BF0
		// (set) Token: 0x06000A26 RID: 2598 RVA: 0x0001A804 File Offset: 0x00019C04
		public int Alpha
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
		// Token: 0x06000A27 RID: 2599 RVA: 0x0001A854 File Offset: 0x00019C54
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				int num = this.a;
				result = <Module>.L_SetBitmapAlphaValues((_BITMAPHANDLE*)bitmap.ToPointer(), (ushort)num);
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x04000B57 RID: 2903
		private int a;
	}
}
