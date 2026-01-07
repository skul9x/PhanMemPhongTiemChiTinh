using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Resizes an image to a new width and height. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Resizing</keywords>
	/// <remarks>
	///   <para>This command resizes the image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method. If you want to keep the original-size image and create a new 
	///       resized version, use <see cref="T:Leadtools.ImageProcessing.ResizeCommand" />.</para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
	/// </remarks>
	/// <example>
	///   <para>This example will convert an image to a thumbnail size before saving it to disk.</para>
	///   <code lang="VB">        Public Sub SizeCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "SizeCommand.bmp")
	///
	///    ' Load the source image from disk
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///    Dim command As SizeCommand = New SizeCommand()
	///    command.Width = 128
	///    command.Height = 128
	///    command.Flags = RasterSizeFlags.Resample
	///    command.Run(image)
	///
	///    ' Save the image back to disk
	///    codecs.Save(image, destFileName, RasterImageFormat.Bmp, 8)
	///
	///    ' Clean Up
	///    image.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void SizeCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir,"SizeCommand.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage image = codecs.Load(srcFileName);
	///    SizeCommand command = new SizeCommand();
	///    command.Width = 128;
	///    command.Height = 128;
	///    command.Flags = RasterSizeFlags.Resample;
	///    command.Run(image);
	///
	///    // Save the image back to disk
	///    codecs.Save(image, destFileName, RasterImageFormat.Bmp, 8);
	///
	///    // Clean Up
	///    image.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void SizeCommandExample(RasterImage image, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    SizeCommand command = new SizeCommand();
	///    command.Width = 128;
	///    command.Height = 128;
	///    command.Flags = RasterSizeFlags.Resample;
	///    command.Run(image);
	///
	///    // Save the image back to disk
	///    codecs.Save(image, destStream, RasterImageFormat.Bmp, 8);
	///
	///    // Clean Up
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub SizeCommandExample(ByVal image As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    Dim command As SizeCommand = New SizeCommand()
	///    command.Width = 128
	///    command.Height = 128
	///    command.Flags = RasterSizeFlags.Resample
	///    command.Run(image)
	///
	///    ' Save the image back to disk
	///    codecs.Save(image, destStream, RasterImageFormat.Bmp, 8)
	///
	///    ' Clean Up
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x0200026A RID: 618
	public class SizeCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.SizeCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="width">New image width in pixels.</param>
		/// <param name="height">New image height in pixels.</param>
		/// <param name="flags">Flags that control the behavior when resizing the image.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.SizeCommand" />.</example>
		// Token: 0x06000910 RID: 2320 RVA: 0x0001AA2C File Offset: 0x00019E2C
		public SizeCommand(int width, int height, RasterSizeFlags flags)
		{
			this.a = width;
			this.b = height;
			this.a = flags;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.SizeCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.SizeCommand" />.</example>
		// Token: 0x06000911 RID: 2321 RVA: 0x0001AA04 File Offset: 0x00019E04
		public SizeCommand()
		{
			this.a = 0;
			this.b = 0;
			this.a = RasterSizeFlags.None;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000912 RID: 2322 RVA: 0x00006F4C File Offset: 0x0000634C
		public override string ToString()
		{
			return "Size";
		}

		/// <summary>Gets or sets the new image width in pixels. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>New image width in pixels.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.SizeCommand" />.</example>
		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x00006F60 File Offset: 0x00006360
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x00006F74 File Offset: 0x00006374
		public int Width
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

		/// <summary>Gets or sets the new image height in pixels. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>New image height in pixels.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.SizeCommand" />.</example>
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x00006F88 File Offset: 0x00006388
		// (set) Token: 0x06000916 RID: 2326 RVA: 0x00006F9C File Offset: 0x0000639C
		public int Height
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

		/// <summary>Gets or sets the flags that control the behavior when resizing the image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>Flags that control the behavior when resizing the image.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.SizeCommand" />.</example>
		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x00006FB0 File Offset: 0x000063B0
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x00006FC4 File Offset: 0x000063C4
		public RasterSizeFlags Flags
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
		// Token: 0x06000919 RID: 2329 RVA: 0x0001AA54 File Offset: 0x00019E54
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				RasterSizeFlags rasterSizeFlags = this.a;
				int num = this.b;
				int num2 = this.a;
				result = <Module>.L_SizeBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), num2, num, (uint)rasterSizeFlags);
			}
			finally
			{
				changedFlags |= (RasterImageChangedFlags.Data | RasterImageChangedFlags.Size);
			}
			return result;
		}

		// Token: 0x04000864 RID: 2148
		private int a;

		// Token: 0x04000865 RID: 2149
		private int b;

		// Token: 0x04000866 RID: 2150
		private RasterSizeFlags a;
	}
}
