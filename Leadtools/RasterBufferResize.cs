using System;

namespace Leadtools
{
	/// <summary>Provides support for resizing image data buffers. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>
	///   <para>This example will load an image, resizes each line then saves the resized image back to disk.</para>
	///   <code lang="VB">        Public Sub RasterBufferResizeExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    codecs.ThrowExceptionsOnInvalidImages = True
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_resized.bmp")
	///
	///    ' Load the source image
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    Dim destWidth As Integer = srcImage.Width \ 2
	///    Dim destHeight As Integer = srcImage.Height \ 2
	///
	///    ' Create the destination image
	///    Dim destImage As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, destWidth, destHeight, srcImage.BitsPerPixel, srcImage.Order, srcImage.ViewPerspective, srcImage.GetPalette(), IntPtr.Zero, 0)
	///
	///    ' allocate buffer for one scanline from source image
	///    Dim scanLine As Byte() = New Byte(srcImage.BytesPerLine - 1) {}
	///
	///    ' resize it
	///    Dim bufferResize As RasterBufferResize = New RasterBufferResize()
	///
	///    ' Initialize the resize process.
	///    bufferResize.Start(srcImage.Width, srcImage.Height, destImage.Width, destImage.Height)
	///
	///    srcImage.Access()
	///    destImage.Access()
	///
	///    ' Current destination row number
	///    Dim destRow As Integer = 0
	///    Dim i As Integer = 0
	///    Do While i &lt; srcImage.Height
	///       ' Get a scanline from the source image and resize it
	///       srcImage.GetRow(i, scanLine, 0, srcImage.BytesPerLine)
	///       bufferResize.ResizeBuffer(scanLine, 0, i, srcImage.BitsPerPixel)
	///
	///       ' Output as many or as few rows as ResizeBuffer supplies
	///       Dim j As Integer = 0
	///       Do While j &lt; bufferResize.CopyRepetitions
	///          destImage.SetRow(destRow, scanLine, 0, bufferResize.LineWidth * 3)
	///          destRow += 1
	///          j += 1
	///       Loop
	///       i += 1
	///    Loop
	///
	///    destImage.Release()
	///    srcImage.Release()
	///
	///    bufferResize.Stop()
	///
	///    ' Save the destination image
	///    codecs.Save(destImage, destFileName, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	///    destImage.Dispose()
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void RasterBufferResizeExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    codecs.ThrowExceptionsOnInvalidImages = true;
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir,"Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir,"Image1_resized.bmp");
	///
	///    // Load the source image
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    int destWidth = srcImage.Width / 2;
	///    int destHeight = srcImage.Height / 2;
	///
	///    // Create the destination image
	///    RasterImage destImage = new RasterImage(
	///       RasterMemoryFlags.Conventional,
	///       destWidth,
	///       destHeight,
	///       srcImage.BitsPerPixel,
	///       srcImage.Order,
	///       srcImage.ViewPerspective,
	///       srcImage.GetPalette(),
	///       IntPtr.Zero,
	///       0);
	///
	///    // allocate buffer for one scanline from source image
	///    byte[] scanLine = new byte[srcImage.BytesPerLine];
	///
	///    // resize it
	///    RasterBufferResize bufferResize = new RasterBufferResize();
	///
	///    // Initialize the resize process.
	///    bufferResize.Start(srcImage.Width, srcImage.Height, destImage.Width, destImage.Height);
	///
	///    srcImage.Access();
	///    destImage.Access();
	///
	///    // Current destination row number
	///    int destRow = 0;
	///    for(int i = 0; i &lt; srcImage.Height; i++)
	///    {
	///       // Get a scanline from the source image and resize it
	///       srcImage.GetRow(i, scanLine, 0, srcImage.BytesPerLine);
	///       bufferResize.ResizeBuffer(scanLine, 0, i, srcImage.BitsPerPixel);
	///
	///       // Output as many or as few rows as ResizeBuffer supplies
	///       for(int j = 0; j &lt; bufferResize.CopyRepetitions; j++)
	///       {
	///          destImage.SetRow(destRow, scanLine, 0, bufferResize.LineWidth * 3);
	///          destRow++;
	///       }
	///    }
	///
	///    destImage.Release();
	///    srcImage.Release();
	///
	///    bufferResize.Stop();
	///
	///    // Save the destination image
	///    codecs.Save(destImage, destFileName, RasterImageFormat.Bmp, 24);
	///
	///    // Clean up
	///    srcImage.Dispose();
	///    destImage.Dispose();
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void RasterBufferResizeExample(RasterImage srcImage, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    codecs.ThrowExceptionsOnInvalidImages = true;
	///    int destWidth = srcImage.Width / 2;
	///    int destHeight = srcImage.Height / 2;
	///
	///    // Create the destination image
	///    RasterImage destImage = new RasterImage(
	///       RasterMemoryFlags.Conventional,
	///       destWidth,
	///       destHeight,
	///       srcImage.BitsPerPixel,
	///       srcImage.Order,
	///       srcImage.ViewPerspective,
	///       srcImage.GetPalette(),
	///       null,
	///       0);
	///
	///    // allocate buffer for one scanline from source image
	///    byte[] scanLine = new byte[srcImage.BytesPerLine];
	///
	///    // resize it
	///    RasterBufferResize bufferResize = new RasterBufferResize();
	///
	///    // Initialize the resize process.
	///    bufferResize.Start(srcImage.Width, srcImage.Height, destImage.Width, destImage.Height);
	///
	///    srcImage.Access();
	///    destImage.Access();
	///
	///    // Current destination row number
	///    int destRow = 0;
	///    for(int i = 0; i &lt; srcImage.Height; i++)
	///    {
	///       // Get a scanline from the source image and resize it
	///       srcImage.GetRow(i, scanLine, 0, srcImage.BytesPerLine);
	///       bufferResize.ResizeBuffer(scanLine, 0, i, srcImage.BitsPerPixel);
	///
	///       // Output as many or as few rows as ResizeBuffer supplies
	///       for(int j = 0; j &lt; bufferResize.CopyRepetitions; j++)
	///       {
	///          destImage.SetRow(destRow, scanLine, 0, bufferResize.LineWidth * 3);
	///          destRow++;
	///       }
	///    }
	///
	///    destImage.Release();
	///    srcImage.Release();
	///
	///    bufferResize.Stop();
	///
	///    // Save the destination image
	///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 24);
	///
	///    // Clean up
	///    srcImage.Dispose();
	///    destImage.Dispose();
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub RasterBufferResizeExample(ByVal srcImage As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    codecs.ThrowExceptionsOnInvalidImages = True
	///    Dim destWidth As Integer = srcImage.Width / 2
	///    Dim destHeight As Integer = srcImage.Height / 2
	///
	///    ' Create the destination image
	///    Dim destImage As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, destWidth, destHeight, srcImage.BitsPerPixel, srcImage.Order, srcImage.ViewPerspective, srcImage.GetPalette(), Nothing, 0)
	///
	///    ' allocate buffer for one scanline from source image
	///    Dim scanLine As Byte() = New Byte(srcImage.BytesPerLine - 1){}
	///
	///    ' resize it
	///    Dim bufferResize As RasterBufferResize = New RasterBufferResize()
	///
	///    ' Initialize the resize process.
	///    bufferResize.Start(srcImage.Width, srcImage.Height, destImage.Width, destImage.Height)
	///
	///    srcImage.Access()
	///    destImage.Access()
	///
	///    ' Current destination row number
	///    Dim destRow As Integer = 0
	///    Dim i As Integer = 0
	///    Do While i &lt; srcImage.Height
	///       ' Get a scanline from the source image and resize it
	///       srcImage.GetRow(i, scanLine, 0, srcImage.BytesPerLine)
	///       bufferResize.ResizeBuffer(scanLine, 0, i, srcImage.BitsPerPixel)
	///
	///       ' Output as many or as few rows as ResizeBuffer supplies
	///       Dim j As Integer = 0
	///       Do While j &lt; bufferResize.CopyRepetitions
	///          destImage.SetRow(destRow, scanLine, 0, bufferResize.LineWidth * 3)
	///          destRow += 1
	///          j += 1
	///       Loop
	///       i += 1
	///    Loop
	///
	///    destImage.Release()
	///    srcImage.Release()
	///
	///    bufferResize.Stop()
	///
	///    ' Save the destination image
	///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 24)
	///
	///    ' Clean up
	///    srcImage.Dispose()
	///    destImage.Dispose()
	/// End Sub</code>
	/// </example>
	// Token: 0x02000297 RID: 663
	public class RasterBufferResize
	{
		/// <summary>Resizes an unmanaged buffer to the new size specified with the <see cref="M:Leadtools.RasterBufferResize.Start(System.Int32,System.Int32,System.Int32,System.Int32)" /> method. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="buffer">The unmanaged buffer containing the original scanline to resized.</param>
		/// <param name="row">Current row of the original bitmap.</param>
		/// <param name="bitsPerPixel">Bits per pixel, which is the same for the original and the resized bitmap.</param>
		/// <remarks>
		///   <para>
		///     <paramref name="buffer" /> contains the buffer containing a line from the original image to be resized. Your code must allocate the
		///       buffer and copy the data into it before calling this method.</para>
		///   <para>The same buffer holds the data before and after it is resized. Therefore, the buffer must be big enough to hold whichever is
		///       larger. (The original line is larger when reducing an image; the resulting line is larger when enlarging the image.)</para>
		///   <para>Before calling this function, you must call the <see cref="M:Leadtools.RasterBufferResize.Start(System.Int32,System.Int32,System.Int32,System.Int32)" /> method.</para>
		///   <para>When all lines have been processed, you must call the <see cref="M:Leadtools.RasterBufferResize.Stop" /> method.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterBufferResize" />.</example>
		// Token: 0x0600094E RID: 2382 RVA: 0x00013570 File Offset: 0x00012970
		public unsafe void ResizeBuffer(IntPtr buffer, int row, int bitsPerPixel)
		{
			this.a((byte*)buffer.ToPointer(), row, bitsPerPixel);
		}

		/// <summary>Resizes a buffer to the new size specified with the <see cref="M:Leadtools.RasterBufferResize.Start(System.Int32,System.Int32,System.Int32,System.Int32)" /> method. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="buffer">The buffer containing the original scanline to resized.</param>
		/// <param name="bufferOffset">Zero-based index into <paramref name="buffer" />.</param>
		/// <param name="row">Current row of the original bitmap.</param>
		/// <param name="bitsPerPixel">Bits per pixel, which is the same for the original and the resized bitmap.</param>
		/// <remarks>
		///   <para>
		///     <paramref name="buffer" /> contains the buffer containing a line from the original image to be resized. Your code must allocate the
		///       buffer and copy the data into it before calling this method.</para>
		///   <para>The same buffer holds the data before and after it is resized. Therefore, the buffer must be big enough to hold whichever is
		///       larger. (The original line is larger when reducing an image; the resulting line is larger when enlarging the image.)</para>
		///   <para>Before calling this function, you must call the <see cref="M:Leadtools.RasterBufferResize.Start(System.Int32,System.Int32,System.Int32,System.Int32)" /> method.</para>
		///   <para>When all lines have been processed, you must call the <see cref="M:Leadtools.RasterBufferResize.Stop" /> method.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterBufferResize" />.</example>
		// Token: 0x0600094F RID: 2383 RVA: 0x00013544 File Offset: 0x00012944
		public void ResizeBuffer(byte[] buffer, int bufferOffset, int row, int bitsPerPixel)
		{
			ref byte byte& = (buffer == null) ? 0L : ref buffer[0];
			this.a(ref byte& + bufferOffset, row, bitsPerPixel);
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x000134F8 File Offset: 0x000128F8
		private unsafe void a(byte* A_1, int A_2, int A_3)
		{
			void* ptr = this.a;
			if (ptr == null)
			{
				throw new InvalidOperationException("You must start the resize operation first");
			}
			int num = 0;
			int num2 = 0;
			int num3 = <Module>.L_Resize(A_1, A_2, A_3, &num, &num2, ptr);
			if (num3 < 0)
			{
				RasterException.CheckErrorCode(num3);
			}
			this.a = num;
			this.b = num2;
		}

		/// <summary>Initializes a new <see cref="T:Leadtools.RasterBufferResize" /> object. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterBufferResize" />.</example>
		// Token: 0x06000951 RID: 2385 RVA: 0x00013490 File Offset: 0x00012890
		public RasterBufferResize()
		{
			this.a = null;
			this.a = 0;
			this.b = 0;
		}

		/// <summary>Sets up information for the <see cref="M:Leadtools.RasterBufferResize.ResizeBuffer(System.Byte[],System.Int32,System.Int32,System.Int32)" /> method. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="oldWidth">Specifies the original width of the image.</param>
		/// <param name="oldHeight">Specifies the original height of the image.</param>
		/// <param name="newWidth">Specifies the new width for the image.</param>
		/// <param name="newHeight">Specifies the new height for the image.</param>
		/// <remarks>
		///       For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.
		///       </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterBufferResize" />.</example>
		// Token: 0x06000952 RID: 2386 RVA: 0x000134BC File Offset: 0x000128BC
		public unsafe void Start(int oldWidth, int oldHeight, int newWidth, int newHeight)
		{
			if (this.a != null)
			{
				throw new InvalidOperationException("Resize operation already started");
			}
			void* ptr = null;
			RasterException.CheckErrorCode(<Module>.L_StartResize(oldWidth, oldHeight, newWidth, newHeight, &ptr));
			this.a = ptr;
		}

		/// <summary>Cleans up all data variables and buffers allocated by the <see cref="M:Leadtools.RasterBufferResize.Start(System.Int32,System.Int32,System.Int32,System.Int32)" /> method. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///   <para>You must call the <see cref="M:Leadtools.RasterBufferResize.Stop" /> method when all resizing operations is completed.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterBufferResize" />.</example>
		// Token: 0x06000953 RID: 2387 RVA: 0x0001358C File Offset: 0x0001298C
		public unsafe void Stop()
		{
			void* ptr = this.a;
			if (ptr != null)
			{
				int code = <Module>.L_StopResize(ptr);
				this.a = null;
				RasterException.CheckErrorCode(code);
			}
		}

		/// <summary>Holds the resulting line width of the resized image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The resulting line width of the resized image data.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterBufferResize" />.</example>
		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x00013450 File Offset: 0x00012850
		public int LineWidth
		{
			get
			{
				return (this.a == null) ? 0 : this.a;
			}
		}

		/// <summary>Holds the required number of copy repetitions. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The number of times needed to copy the new resized line buffer to the new image.
		///       </value>
		/// <remarks>
		///   <para>When an image is being enlarged, some lines must be copied more than once. When an image is being 
		///       reduced, some lines must be eliminated (not copied at all).</para>
		///   <para>For example:
		///       <list type="bullet"><item><description>A value of 0 means that the line should not be copied.</description></item><item><description>A value of 1 means that the line should be copied once.</description></item><item><description>A value of 2 means that the line should be copied twice.</description></item><item><description>And so on ....</description></item></list></para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterBufferResize" />.</example>
		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x06000955 RID: 2389 RVA: 0x00013470 File Offset: 0x00012870
		public int CopyRepetitions
		{
			get
			{
				return (this.a == null) ? 0 : this.b;
			}
		}

		// Token: 0x04000A8A RID: 2698
		private unsafe void* a;

		// Token: 0x04000A8B RID: 2699
		private int a;

		// Token: 0x04000A8C RID: 2700
		private int b;
	}
}
