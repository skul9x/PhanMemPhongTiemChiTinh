using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing
{
	/// <summary>Copies a portion of an image to create another image that is the size of the rectangle that you specify. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <keywords>Copying images|Palettes|Image coordinates|View perspective</keywords>
	/// <remarks>
	///   <para>This command duplicates the original image palette, if one is required in the new image.</para>
	///   <para>This command uses image coordinates to specify the area to be copied. Therefore, you must account for the 
	///       <see cref="P:Leadtools.RasterImage.ViewPerspective">RasterImage.ViewPerspective</see> of the image. For information about image coordinates, 
	///       refer to <see cref="T:Leadtools.Topics.AccountingForViewPerspective">Accounting for View Perspective</see>.</para>
	///   <para>If a region is defined for the source image, the region is also copied, and the region is clipped if necessary.</para>
	///   <para>The <see cref="T:Leadtools.ImageProcessing.CopyRectangleCommand" /> command works by creating a new image in the <see cref="P:Leadtools.ImageProcessing.CopyRectangleCommand.DestinationImage" /> property from
	///       the image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method.</para>
	/// </remarks>
	/// <example>
	///   <para>This example will create a new image from the top left portion of an existing image.</para>
	///   <code lang="VB">        Public Sub CopyRectangleCommandExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "CopyRectangleCommand.bmp")
	///
	///    ' Load the source image from disk
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    ' Create an image from the top/right portion of this image
	///    Dim command As CopyRectangleCommand = New CopyRectangleCommand()
	///    command.Rectangle = New LeadRect(srcImage.Width \ 8, srcImage.Height \ 8, srcImage.Width \ 3, srcImage.Height \ 3)
	///    command.CreateFlags = RasterMemoryFlags.Conventional
	///    command.Run(srcImage)
	///
	///    Dim destImage As RasterImage = command.DestinationImage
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
	///   <code lang="CS">      public void CopyRectangleCommandExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "CopyRectangleCommand.bmp");
	///
	///    // Load the source image from disk
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    // Create an image from the top/right portion of this image
	///    CopyRectangleCommand command = new CopyRectangleCommand();
	///    command.Rectangle = new LeadRect(
	///       srcImage.Width / 8,
	///       srcImage.Height / 8,
	///       srcImage.Width / 3,
	///       srcImage.Height / 3);
	///    command.CreateFlags = RasterMemoryFlags.Conventional;
	///    command.Run(srcImage);
	///
	///    RasterImage destImage = command.DestinationImage;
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
	///   <code lang="SilverlightCSharp">      public void CopyRectangleCommandExample(RasterImage srcImage, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    // Create an image from the top/right portion of this image
	///    CopyRectangleCommand command = new CopyRectangleCommand();
	///    command.Rectangle = new LeadRect(
	///       srcImage.Width / 8,
	///       srcImage.Height / 8,
	///       srcImage.Width / 3,
	///       srcImage.Height / 3);
	///    command.CreateFlags = RasterMemoryFlags.Conventional;
	///    command.Run(srcImage);
	///
	///    RasterImage destImage = command.DestinationImage;
	///
	///    // Save it to disk
	///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 24);
	///
	///    // Clean Up
	///    srcImage.Dispose();
	///    destImage.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub CopyRectangleCommandExample(ByVal srcImage As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    ' Create an image from the top/right portion of this image
	///    Dim command As CopyRectangleCommand = New CopyRectangleCommand()
	///    command.Rectangle = New LeadRect(srcImage.Width / 8, srcImage.Height / 8, srcImage.Width / 3, srcImage.Height / 3)
	///    command.CreateFlags = RasterMemoryFlags.Conventional
	///    command.Run(srcImage)
	///
	///    Dim destImage As RasterImage = command.DestinationImage
	///
	///    ' Save it to disk
	///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean Up
	///    srcImage.Dispose()
	///    destImage.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x02000265 RID: 613
	public class CopyRectangleCommand : RasterCommand
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.CopyRectangleCommand" /> class with explicit parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="rc">The rectangle to copy (in pixels).</param>
		/// <param name="createFlags">Flags that control memory allocation for the destination image.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CopyRectangleCommand" />.</example>
		// Token: 0x060008C6 RID: 2246 RVA: 0x00019A38 File Offset: 0x00018E38
		public CopyRectangleCommand(LeadRect rc, RasterMemoryFlags createFlags)
		{
			this.a = null;
			this.a = rc;
			this.a = createFlags;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.ImageProcessing.CopyRectangleCommand" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CopyRectangleCommand" />.</example>
		// Token: 0x060008C7 RID: 2247 RVA: 0x00019A00 File Offset: 0x00018E00
		public CopyRectangleCommand()
		{
			this.a = null;
			LeadRect leadRect = new LeadRect(0, 0, 0, 0);
			LeadRect leadRect2 = leadRect;
			this.a = leadRect2;
			this.a = RasterMemoryFlags.Conventional;
		}

		/// <summary>Overridden. Returns a meaningful name for this command. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>string that is the name of this method.</returns>
		/// <noremarks />
		/// <noexample />
		// Token: 0x060008C8 RID: 2248 RVA: 0x00006C24 File Offset: 0x00006024
		public override string ToString()
		{
			return "Copy Rectangle";
		}

		/// <summary>Gets the resulting image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The resulting <see cref="T:Leadtools.RasterImage" />.</value>
		/// <remarks>
		///   <para>The <see cref="T:Leadtools.ImageProcessing.CopyRectangleCommand" /> command works by creating a new image in the <see cref="P:Leadtools.ImageProcessing.CopyRectangleCommand.DestinationImage" /> property from
		///       the image passed to the <see cref="M:Leadtools.ImageProcessing.RasterCommand.Run(Leadtools.RasterImage)" /> method.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CopyRectangleCommand" />.</example>
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x00006C38 File Offset: 0x00006038
		public RasterImage DestinationImage
		{
			get
			{
				return this.a;
			}
		}

		/// <summary>Gets or sets the rectangle area to copy (in pixels). <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The rectangle area to copy (in pixels).</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CopyRectangleCommand" />.</example>
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x00006C4C File Offset: 0x0000604C
		// (set) Token: 0x060008CB RID: 2251 RVA: 0x00006C64 File Offset: 0x00006064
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

		/// <summary>Gets or sets the flags that control memory allocation for the destination image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>Flags that control memory allocation for the destination image.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.ImageProcessing.CopyRectangleCommand" />.</example>
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x00006C78 File Offset: 0x00006078
		// (set) Token: 0x060008CD RID: 2253 RVA: 0x00006C8C File Offset: 0x0000608C
		public RasterMemoryFlags CreateFlags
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
		// Token: 0x060008CE RID: 2254 RVA: 0x00019A60 File Offset: 0x00018E60
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			this.a = null;
			int result;
			try
			{
				_BITMAPHANDLE* ptr = (_BITMAPHANDLE*)bitmap.ToPointer();
				_BITMAPHANDLE bitmaphandle;
				<Module>.LT_Namespace.L_SetMemory<struct\u0020_BITMAPHANDLE>(&bitmaphandle, 0, 284UL);
				LeadRect leadRect = this.a;
				if (leadRect.X > leadRect.Right || leadRect.Y > leadRect.Bottom)
				{
					int y = leadRect.Y;
					int x = leadRect.X;
					int y2 = leadRect.Y;
					leadRect = LeadRect.FromLTRB(Math.Min(leadRect.X, leadRect.Right), Math.Min(y2, leadRect.Bottom), Math.Max(x, leadRect.Right), Math.Max(y, leadRect.Bottom));
				}
				RasterMemoryFlags rasterMemoryFlags = this.a;
				int num;
				if (rasterMemoryFlags == RasterMemoryFlags.None)
				{
					int y3 = leadRect.Y;
					int x2 = leadRect.X;
					num = <Module>.L_CopyBitmapRect(&bitmaphandle, ptr, 284U, x2, y3, (uint)leadRect.Width, (uint)leadRect.Height);
				}
				else
				{
					RasterMemoryFlags rasterMemoryFlags2 = rasterMemoryFlags;
					int y4 = leadRect.Y;
					int x3 = leadRect.X;
					num = <Module>.L_CopyBitmapRect2(&bitmaphandle, ptr, 284U, x3, y4, (uint)leadRect.Width, (uint)leadRect.Height, (uint)rasterMemoryFlags2);
				}
				if (num == 1)
				{
					IntPtr bitmapHandle = new IntPtr((void*)(&bitmaphandle));
					this.a = RasterImage.CreateFromBitmapHandle(bitmapHandle);
				}
				else
				{
					<Module>.L_FreeBitmap(&bitmaphandle);
				}
				result = num;
			}
			finally
			{
			}
			return result;
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x00098E78 File Offset: 0x00098278
		internal override bool UseCopyStatusCallback
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return true;
			}
		}

		// Token: 0x0400084D RID: 2125
		private RasterImage a;

		// Token: 0x0400084E RID: 2126
		private LeadRect a;

		// Token: 0x0400084F RID: 2127
		private RasterMemoryFlags a;
	}
}
