using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing
{
	/// <summary>Crops the image, resulting in an image that is the size of the specified rectangle. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Trim|Crop|Cropping</keywords>
	/// <remarks>
	///   <para>If a region is defined for the image, the region is also cropped if necessary.</para>
	///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
	/// </remarks>
	/// <example>
	///   <para>This example trims 100 pixels off of each side of an image.</para>
	///   <code lang="VB">        Public Sub CropCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "CropCommand.bmp")
	///
	///    ' Load the source image from disk
	///    Dim image As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Crop 100 pixels from each side of the image
	///    Dim command As CropCommand = New CropCommand()
	///    command.Rectangle = New LeadRect(100, 100, image.Width - 100, image.Height - 100)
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
	///   <code lang="CS">      public void CropCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "CropCommand.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage image = codecs.Load(srcFileName);
	///
	///    // Crop 100 pixels from each side of the image
	///    CropCommand command = new CropCommand();
	///    command.Rectangle = new LeadRect(
	///       100,
	///       100,
	///       image.Width - 100,
	///       image.Height - 100);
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
	///   <code lang="SilverlightCSharp">      public void CropCommandExample(RasterImage image, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Crop 100 pixels from each side of the image
	///    CropCommand command = new CropCommand();
	///    command.Rectangle = new LeadRect(
	///       100,
	///       100,
	///       image.Width - 100,
	///       image.Height - 100);
	///    command.Run(image);
	///
	///    // Save it to disk
	///    codecs.Save(image, destStream, RasterImageFormat.Bmp, 24);
	///
	///    // Clean Up
	///    image.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub CropCommandExample(ByVal image As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Crop 100 pixels from each side of the image
	///    Dim command As CropCommand = New CropCommand()
	///    command.Rectangle = New LeadRect(100, 100, image.Width - 100, image.Height - 100)
	///    command.Run(image)
	///
	///    ' Save it to disk
	///    codecs.Save(image, destStream, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean Up
	///    image.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x020002BE RID: 702
	public class CropCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.CopyDataCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="rc">The rectangle area to which the image will be cropped.</param>
		/// <remarks>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CropCommand" />.</example>
		// Token: 0x060009E3 RID: 2531 RVA: 0x00019DB8 File Offset: 0x000191B8
		public CropCommand(LeadRect rc)
		{
			this.a = rc;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.CropCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CropCommand" />.</example>
		// Token: 0x060009E4 RID: 2532 RVA: 0x00019D90 File Offset: 0x00019190
		public CropCommand()
		{
			LeadRect leadRect = new LeadRect(0, 0, 0, 0);
			LeadRect leadRect2 = leadRect;
			this.a = leadRect2;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060009E5 RID: 2533 RVA: 0x00019D50 File Offset: 0x00019150
		public override string ToString()
		{
			return "Crop";
		}

		/// <summary>Gets or sets the rectangle area to which the image will be cropped. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The rectangle area to which the image will be cropped.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CropCommand" />.</example>
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060009E6 RID: 2534 RVA: 0x00019D64 File Offset: 0x00019164
		// (set) Token: 0x060009E7 RID: 2535 RVA: 0x00019D7C File Offset: 0x0001917C
		public LeadRect Rectangle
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
		// Token: 0x060009E8 RID: 2536 RVA: 0x00019DD4 File Offset: 0x000191D4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int result;
			try
			{
				LeadRect leadRect = this.a;
				if (leadRect.X > leadRect.Right || leadRect.Y > leadRect.Bottom)
				{
					int y = leadRect.Y;
					int x = leadRect.X;
					int y2 = leadRect.Y;
					leadRect = LeadRect.FromLTRB(Math.Min(leadRect.X, leadRect.Right), Math.Min(y2, leadRect.Bottom), Math.Max(x, leadRect.Right), Math.Max(y, leadRect.Bottom));
				}
				_BITMAPHANDLE* ptr = (_BITMAPHANDLE*)bitmap.ToPointer();
				int y3 = leadRect.Y;
				int x2 = leadRect.X;
				result = <Module>.L_TrimBitmap(ptr, x2, y3, (uint)leadRect.Width, (uint)leadRect.Height);
			}
			finally
			{
				changedFlags |= (RasterImageChangedFlags.Data | RasterImageChangedFlags.Size);
			}
			return result;
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x00098E78 File Offset: 0x00098278
		internal override bool UseCopyStatusCallback
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return true;
			}
		}

		// Token: 0x04000B38 RID: 2872
		private LeadRect a;
	}
}
