using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing
{
	/// <summary>Copies image data from one image to another. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Combining images|Copying</keywords>
	/// <remarks>
	///   <para>The destination image must accurately identify the copied data. Therefore, the following properties must specify the same values for 
	///       both the source and destination images:</para>
	///   <para>
	///     <list>
	///       <item>
	///         <description>
	///           <see cref="P:Leadtools.RasterImage.BitsPerPixel">RasterImage.BitsPerPixel</see>
	///         </description>
	///       </item>
	///       <item>
	///         <description>
	///           <see cref="P:Leadtools.RasterImage.Width">RasterImage.Width</see>
	///         </description>
	///       </item>
	///       <item>
	///         <description>
	///           <see cref="P:Leadtools.RasterImage.Height">RasterImage.Height</see>
	///         </description>
	///       </item>
	///     </list>
	///   </para>
	///   <para>The <see cref="T:Leadtools.ImageProcessing.CopyDataCommand" /> works by copying the image data from the image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method to the image
	///       passed in the <see cref="P:Leadtools.ImageProcessing.CopyDataCommand.DestinationImage" /> property.</para>
	/// </remarks>
	/// <example>
	///   <para>This example will use the CopyDataCommand to copy the image data from a source image to an existing image</para>
	///   <code lang="VB">        Public Sub CopyDataCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "CopyDataCommand.bmp")
	///
	///    ' Load the source image from disk
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Create the destination image with same dimension as the source image
	///    Dim destImage As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, srcImage.Width, srcImage.Height, srcImage.BitsPerPixel, srcImage.Order, srcImage.ViewPerspective, srcImage.GetPalette(), IntPtr.Zero, 0)
	///
	///    ' Copy the image data from the source image to the destination image
	///    Dim command As CopyDataCommand = New CopyDataCommand()
	///    command.DestinationImage = destImage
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
	///   <code lang="CS">      public void CopyDataCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "CopyDataCommand.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    // Create the destination image with same dimension as the source image
	///    RasterImage destImage = new RasterImage(
	///       RasterMemoryFlags.Conventional,
	///       srcImage.Width,
	///       srcImage.Height,
	///       srcImage.BitsPerPixel,
	///       srcImage.Order,
	///       srcImage.ViewPerspective,
	///       srcImage.GetPalette(),
	///       IntPtr.Zero,
	///       0);
	///
	///    // Copy the image data from the source image to the destination image
	///    CopyDataCommand command = new CopyDataCommand();
	///    command.DestinationImage = destImage;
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
	///   <code lang="SilverlightCSharp">      public void CopyDataCommandExample(RasterImage srcImage, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Create the destination image with same dimension as the source image
	///    RasterImage destImage = new RasterImage(
	///       RasterMemoryFlags.Conventional,
	///       srcImage.Width,
	///       srcImage.Height,
	///       srcImage.BitsPerPixel,
	///       srcImage.Order,
	///       srcImage.ViewPerspective,
	///       srcImage.GetPalette(),
	///       null,
	///       0);
	///
	///    // Copy the image data from the source image to the destination image
	///    CopyDataCommand command = new CopyDataCommand();
	///    command.DestinationImage = destImage;
	///    command.Run(srcImage);
	///
	///    // Save it to disk
	///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 24);
	///
	///    // Clean Up
	///    srcImage.Dispose();
	///    destImage.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub CopyDataCommandExample(ByVal srcImage As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Create the destination image with same dimension as the source image
	///    Dim destImage As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, srcImage.Width, srcImage.Height, srcImage.BitsPerPixel, srcImage.Order, srcImage.ViewPerspective, srcImage.GetPalette(), Nothing, 0)
	///
	///    ' Copy the image data from the source image to the destination image
	///    Dim command As CopyDataCommand = New CopyDataCommand()
	///    command.DestinationImage = destImage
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
	// Token: 0x020002BC RID: 700
	public class CopyDataCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.CopyDataCommand" /> with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="destinationImage">The destination image for the copy.</param>
		/// <remarks>
		///   <paramref name="destinationImage" /> will hold the result of copying the image data from the image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CopyDataCommand" />.</example>
		// Token: 0x060009D1 RID: 2513 RVA: 0x0001995C File Offset: 0x00018D5C
		public CopyDataCommand(RasterImage destinationImage)
		{
			this.a = destinationImage;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.CopyDataCommand" /> with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CopyDataCommand" />.</example>
		// Token: 0x060009D2 RID: 2514 RVA: 0x00019940 File Offset: 0x00018D40
		public CopyDataCommand()
		{
			this.a = null;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060009D3 RID: 2515 RVA: 0x00019904 File Offset: 0x00018D04
		public override string ToString()
		{
			return "Copy Data";
		}

		/// <summary>Gets or sets the destination image <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The destination <see cref="T:Leadtools.RasterImage" />.</value>
		/// <remarks>
		///   <para>The source image data (the image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method) will be copied into this image.</para>
		///   <para>The destination image must accurately identify the copied data. Therefore, the following properties must specify the same values for 
		///       both the source and destination images:</para>
		///   <para>
		///     <list>
		///       <item>
		///         <description>
		///           <see cref="P:Leadtools.RasterImage.BitsPerPixel">RasterImage.BitsPerPixel</see>
		///         </description>
		///       </item>
		///       <item>
		///         <description>
		///           <see cref="P:Leadtools.RasterImage.Width">RasterImage.Width</see>
		///         </description>
		///       </item>
		///       <item>
		///         <description>
		///           <see cref="P:Leadtools.RasterImage.Height">RasterImage.Height</see>
		///         </description>
		///       </item>
		///     </list>
		///   </para>
		///   <para>The <see cref="T:Leadtools.ImageProcessing.CopyDataCommand" /> works by copying the image data from the image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method to the image
		///       passed in the <see cref="P:Leadtools.ImageProcessing.CopyDataCommand.DestinationImage" /> property.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CopyDataCommand" />.</example>
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x00019918 File Offset: 0x00018D18
		// (set) Token: 0x060009D5 RID: 2517 RVA: 0x0001992C File Offset: 0x00018D2C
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

		/// <exclude />
		// Token: 0x060009D6 RID: 2518 RVA: 0x00019978 File Offset: 0x00018D78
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
				result = <Module>.L_CopyBitmapData(ptr, ptr2);
			}
			finally
			{
				rasterImage2.UpdateCurrentBitmapHandle();
				rasterImage2.EnableEvents();
				rasterImage2.OnChanged(new RasterImageChangedEventArgs(RasterImageChangedFlags.Data));
			}
			return result;
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x00098E78 File Offset: 0x00098278
		internal override bool UseCopyStatusCallback
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return true;
			}
		}

		// Token: 0x04000B33 RID: 2867
		private RasterImage a;
	}
}
