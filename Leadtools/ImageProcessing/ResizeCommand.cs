using System;

namespace Leadtools.ImageProcessing
{
	/// <summary>Resizes the image from an existing image, and puts the resized image into a destination image, leaving the original image intact. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Resizing</keywords>
	/// <remarks>
	///   <para>The <see cref="T:Leadtools.ImageProcessing.ResizeCommand" /> command works by resizing the image data passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method into the image
	///       passed to the <see cref="P:Leadtools.ImageProcessing.ResizeCommand.DestinationImage" /> property.</para>
	///   <para>The destination image must be intialized with the correct <see cref="P:Leadtools.RasterImage.Width">RasterImage.Width</see> and
	///       <see cref="P:Leadtools.RasterImage.Height">RasterImage.Height</see> of the new, resized image.</para>
	///   <para>This command does not change the source image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method. If you want to resize an image without creating
	///       a new version, use the <see cref="T:Leadtools.ImageProcessing.SizeCommand" />.</para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
	/// </remarks>
	/// <example>
	///   <para>This example will load an image then resize into an existing smaller image</para>
	///   <code lang="VB">        Public Sub ResizeCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "ResizeCommand.bmp")
	///
	///    ' Load the source image from disk
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Create the destination image
	///    Dim destImage As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, 100, 100, srcImage.BitsPerPixel, srcImage.Order, srcImage.ViewPerspective, srcImage.GetPalette(), IntPtr.Zero, 0)
	///
	///    ' Resize the source image into the destination image
	///    Dim command As ResizeCommand = New ResizeCommand()
	///    command.DestinationImage = destImage
	///    command.Flags = RasterSizeFlags.Bicubic
	///    command.Run(srcImage)
	///
	///    ' Save it to disk
	///    codecs.Save(destImage, destFileName, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean Up
	///    srcImage.Dispose()
	///    destImage.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void ResizeCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "ResizeCommand.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    // Create the destination image
	///    RasterImage destImage = new RasterImage(
	///       RasterMemoryFlags.Conventional,
	///       100,
	///       100,
	///       srcImage.BitsPerPixel,
	///       srcImage.Order,
	///       srcImage.ViewPerspective,
	///       srcImage.GetPalette(),
	///       IntPtr.Zero,
	///       0);
	///
	///    // Resize the source image into the destination image
	///    ResizeCommand command = new ResizeCommand();
	///    command.DestinationImage = destImage;
	///    command.Flags = RasterSizeFlags.Bicubic;
	///    command.Run(srcImage);
	///
	///    // Save it to disk
	///    codecs.Save(destImage, destFileName, RasterImageFormat.Bmp, 24);
	///
	///    // Clean Up
	///    srcImage.Dispose();
	///    destImage.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void ResizeCommandExample(RasterImage srcImage, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Create the destination image
	///    RasterImage destImage = new RasterImage(
	///       RasterMemoryFlags.Conventional,
	///       100,
	///       100,
	///       srcImage.BitsPerPixel,
	///       srcImage.Order,
	///       srcImage.ViewPerspective,
	///       srcImage.GetPalette(),
	///       null,
	///       0);
	///
	///    // Resize the source image into the destination image
	///    ResizeCommand command = new ResizeCommand();
	///    command.DestinationImage = destImage;
	///    command.Flags = RasterSizeFlags.Bicubic;
	///    command.Run(srcImage);
	///
	///    // Save it to disk
	///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 24);
	///
	///    // Clean Up
	///    srcImage.Dispose();
	///    destImage.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub ResizeCommandExample(ByVal srcImage As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Create the destination image
	///    Dim destImage As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, 100, 100, srcImage.BitsPerPixel, srcImage.Order, srcImage.ViewPerspective, srcImage.GetPalette(), Nothing, 0)
	///
	///    ' Resize the source image into the destination image
	///    Dim command As ResizeCommand = New ResizeCommand()
	///    command.DestinationImage = destImage
	///    command.Flags = RasterSizeFlags.Bicubic
	///    command.Run(srcImage)
	///
	///    ' Save it to disk
	///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean Up
	///    srcImage.Dispose()
	///    destImage.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x020002C5 RID: 709
	public class ResizeCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.ResizeCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="destinationImage">The destination image for the resize.</param>
		/// <param name="flags">Flags that determine resizing options.</param>
		/// <remarks>
		///   <para>The <see cref="T:Leadtools.ImageProcessing.ResizeCommand" /> command works by resizing the image data passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method into the image
		///       passed to <paramref name="destinationImage" />.</para>
		///   <para>The destination image must be intialized with the correct <see cref="P:Leadtools.RasterImage.Width">RasterImage.Width</see> and
		///       <see cref="P:Leadtools.RasterImage.Height">RasterImage.Height</see> of the new, resized image.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ResizeCommand" />.</example>
		// Token: 0x06000A06 RID: 2566 RVA: 0x0001A424 File Offset: 0x00019824
		public ResizeCommand(RasterImage destinationImage, RasterSizeFlags flags)
		{
			this.a = destinationImage;
			this.a = flags;
		}

		/// <summary>Initializes a instance of the <see cref="T:Leadtools.ImageProcessing.ResizeCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ResizeCommand" />.</example>
		// Token: 0x06000A07 RID: 2567 RVA: 0x0001A400 File Offset: 0x00019800
		public ResizeCommand()
		{
			this.a = null;
			this.a = RasterSizeFlags.Bicubic;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000A08 RID: 2568 RVA: 0x0001A39C File Offset: 0x0001979C
		public override string ToString()
		{
			return "Resize";
		}

		/// <summary>Gets or sets the destination image for the resize. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The destination image for the resize.</value>
		/// <remarks>
		///   <para>The <see cref="T:Leadtools.ImageProcessing.ResizeCommand" /> command works by resizing the image data passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method into the image
		///       passed to <see cref="P:Leadtools.ImageProcessing.ResizeCommand.DestinationImage" /> property.</para>
		///   <para>The destination image must be intialized with the correct <see cref="P:Leadtools.RasterImage.Width">RasterImage.Width</see> and
		///       <see cref="P:Leadtools.RasterImage.Height">RasterImage.Height</see> of the new, resized image.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ResizeCommand" />.</example>
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000A09 RID: 2569 RVA: 0x0001A3B0 File Offset: 0x000197B0
		// (set) Token: 0x06000A0A RID: 2570 RVA: 0x0001A3C4 File Offset: 0x000197C4
		public RasterImage DestinationImage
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

		/// <summary>Flags that determine resizing options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>Flags that determine resizing options.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.ResizeCommand" />.</example>
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000A0B RID: 2571 RVA: 0x0001A3D8 File Offset: 0x000197D8
		// (set) Token: 0x06000A0C RID: 2572 RVA: 0x0001A3EC File Offset: 0x000197EC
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
		// Token: 0x06000A0D RID: 2573 RVA: 0x0001A448 File Offset: 0x00019848
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			RasterImage rasterImage = this.a;
			if (rasterImage == null)
			{
				throw new ArgumentNullException("DestinationImage");
			}
			RasterImage rasterImage2 = rasterImage;
			_BITMAPHANDLE* ptr = (_BITMAPHANDLE*)rasterImage2.CurrentBitmapHandle.ToPointer();
			rasterImage2.DisableEvents();
			int result;
			try
			{
				_BITMAPHANDLE* ptr2 = (_BITMAPHANDLE*)bitmap.ToPointer();
				RasterSizeFlags rasterSizeFlags = this.a;
				result = <Module>.L_ResizeBitmap(ptr2, ptr, (uint)rasterSizeFlags);
			}
			finally
			{
				rasterImage2.UpdateCurrentBitmapHandle();
				rasterImage2.EnableEvents();
				rasterImage2.OnChanged(new RasterImageChangedEventArgs(RasterImageChangedFlags.Data));
			}
			return result;
		}

		// Token: 0x04000B3E RID: 2878
		private RasterImage a;

		// Token: 0x04000B3F RID: 2879
		private RasterSizeFlags a;
	}
}
