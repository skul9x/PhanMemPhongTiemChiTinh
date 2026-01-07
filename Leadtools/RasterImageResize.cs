using System;
using System.Runtime.CompilerServices;

namespace Leadtools
{
	/// <summary>Provides support for resizing images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///       This class supports changing the color order, bits per pixel and/or palette, during the resize operation.
	///       </remarks>
	/// <example>
	///   <para>This sample loads an image and uses the RasterImageResize class to resize it to half its size.</para>
	///   <code lang="VB">        Public Sub RasterImageResizeExample()
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    codecs.ThrowExceptionsOnInvalidImages = True
	///
	///    Dim srcFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp")
	///    Dim destFileName As String = Path.Combine(LEAD_VARS.ImagesDir, "Image1_RasterImageResize.bmp")
	///
	///    ' Load the source image
	///    Dim srcImage As RasterImage = codecs.Load(srcFileName)
	///
	///    Dim resize As RasterImageResize = New RasterImageResize()
	///
	///    ' Add Handler
	///    AddHandler resize.Resize, AddressOf resize_Resize
	///
	///    ' We will resize to half the original size
	///    Dim destWidth As Integer = srcImage.Width \ 2
	///    Dim destHeight As Integer = srcImage.Height \ 2
	///
	///    ' Start the resize process
	///    resize.Start(srcImage, destWidth, destHeight, srcImage.BitsPerPixel, srcImage.Order, srcImage.DitheringMethod, RasterSizeFlags.None, srcImage.GetPalette())
	///
	///    ' Create the destination image
	///
	///    Dim destImage As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, destWidth, destHeight, srcImage.BitsPerPixel, srcImage.Order, srcImage.ViewPerspective, srcImage.GetPalette(), IntPtr.Zero, 0)
	///
	///       Dim buffer As Byte() = New Byte(destImage.BytesPerLine - 1) {}
	///
	///    ' get the rows for the resized image, one by one
	///    Dim row As Integer = 0
	///    Do While row &lt; destImage.Height
	///           resize.ResizeBuffer(row, 0, buffer, 0, destImage.BytesPerLine)
	///       destImage.SetRow(row, buffer, 0, destImage.BytesPerLine)
	///       row += 1
	///    Loop
	///
	///    resize.Stop()
	///
	///    ' save the destination image
	///    codecs.Save(destImage, destFileName, RasterImageFormat.Bmp, 24)
	///
	///    ' clean up
	///    srcImage.Dispose()
	///    destImage.Dispose()
	/// End Sub
	///
	/// Private Sub resize_Resize(ByVal sender As Object, ByVal e As RasterImageResizeEventArgs)
	///    ' e.Row should ALWAYS be less than e.Image.Height
	///    If e.Row &gt;= e.Image.Height Then
	///       e.Cancel = True ' abort the resize
	///       Return
	///    End If
	///
	///    Dim buffer As Byte() = New Byte(e.Bytes - 1) {}
	///    e.Image.Access()
	///    e.Image.GetRowColumn(e.Row, e.Column, buffer, 0, e.Bytes)
	///    e.Image.Release()
	///    Marshal.Copy(buffer, 0, e.Buffer, e.Bytes)
	///    Console.WriteLine("{0}, {1}", e.Row, e.Column)
	/// End Sub
	///
	///    Public NotInheritable Class LEAD_VARS
	/// Public Const ImagesDir As String = "C:\Users\Public\Documents\LEADTOOLS Images"
	///    End Class</code>
	///   <code lang="CS">      public void RasterImageResizeExample()
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    codecs.ThrowExceptionsOnInvalidImages = true;
	///
	///    string srcFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1.cmp");
	///    string destFileName = Path.Combine(LEAD_VARS.ImagesDir, "Image1_RasterImageResize.bmp");
	///
	///    // Load the source image
	///    RasterImage srcImage = codecs.Load(srcFileName);
	///
	///    RasterImageResize resize = new RasterImageResize();
	///
	///    // Add Handler
	///    resize.Resize += new EventHandler&lt;RasterImageResizeEventArgs&gt;(resize_Resize);
	///
	///    // We will resize to half the original size
	///    int destWidth = srcImage.Width / 2;
	///    int destHeight = srcImage.Height / 2;
	///
	///    // Start the resize process
	///    resize.Start(
	///       srcImage,
	///       destWidth,
	///       destHeight,
	///       srcImage.BitsPerPixel,
	///       srcImage.Order,
	///       srcImage.DitheringMethod,
	///       RasterSizeFlags.None,
	///       srcImage.GetPalette());
	///
	///    // Create the destination image
	///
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
	///    byte[] buffer = new byte[destImage.BytesPerLine];
	///
	///    // get the rows for the resized image, one by one
	///    for(int row = 0; row &lt; destImage.Height; row++)
	///    {
	///       resize.ResizeBuffer(row, 0, buffer, 0, destImage.BytesPerLine);
	///       destImage.SetRow(row, buffer, 0, destImage.BytesPerLine);
	///    }
	///
	///    resize.Stop();
	///
	///    // save the destination image
	///    codecs.Save(destImage, destFileName, RasterImageFormat.Bmp, 24);
	///
	///    // clean up
	///    srcImage.Dispose();
	///    destImage.Dispose();
	/// }
	///
	/// private void resize_Resize(object sender, RasterImageResizeEventArgs e)
	/// {
	///    // e.Row should ALWAYS be less than e.Image.Height
	///    if(e.Row &gt;= e.Image.Height)
	///    {
	///       e.Cancel = true; // abort the resize
	///       return;
	///    }
	///
	///    byte[] buffer = new byte[e.Bytes];
	///    e.Image.Access();
	///    e.Image.GetRowColumn(e.Row, e.Column, buffer, 0, e.Bytes);
	///    e.Image.Release();
	///    Marshal.Copy(buffer, 0, e.Buffer, e.Bytes);
	///    Console.WriteLine("{0}, {1}", e.Row, e.Column);
	/// }
	///
	///    static class LEAD_VARS
	///    {
	/// public const string ImagesDir = @"C:\Users\Public\Documents\LEADTOOLS Images";
	///    }</code>
	///   <code lang="SilverlightCSharp">      public void RasterImageResizeExample(RasterImage srcImage, Stream destStream)
	/// {
	///    RasterCodecs codecs = new RasterCodecs();
	///    codecs.ThrowExceptionsOnInvalidImages = true;
	///    RasterImageResize resize = new RasterImageResize();
	///
	///    // Add Handler
	///    resize.Resize += new EventHandler&lt;RasterImageResizeEventArgs&gt;(resize_Resize);
	///
	///    // We will resize to half the original size
	///    int destWidth = srcImage.Width / 2;
	///    int destHeight = srcImage.Height / 2;
	///
	///    // Start the resize process
	///    resize.Start(
	///       srcImage,
	///       destWidth,
	///       destHeight,
	///       srcImage.BitsPerPixel,
	///       srcImage.Order,
	///       srcImage.DitheringMethod,
	///       RasterSizeFlags.None,
	///       srcImage.GetPalette());
	///
	///    // Create the destination image
	///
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
	///    byte[] buffer = new byte[destImage.BytesPerLine];
	///
	///    // get the rows for the resized image, one by one
	///    for (int row = 0; row &lt; destImage.Height; row++)
	///    {
	///       resize.ResizeBuffer(row, 0, buffer, 0, destImage.BytesPerLine);
	///       destImage.SetRow(row, buffer, 0, destImage.BytesPerLine);
	///    }
	///
	///    resize.Stop();
	///
	///    // save the destination image
	///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 24);
	///
	///    // clean up
	///    srcImage.Dispose();
	///    destImage.Dispose();
	/// }
	///
	/// private void resize_Resize(object sender, RasterImageResizeEventArgs e)
	/// {
	///    // e.Row should ALWAYS be less than e.Image.Height
	///    if (e.Row &gt;= e.Image.Height)
	///    {
	///       e.Cancel = true; // abort the resize
	///       return;
	///    }
	///
	///    byte[] buffer = new byte[e.Bytes];
	///    e.Image.Access();
	///    e.Image.GetRowColumn(e.Row, e.Column, buffer, 0, e.Bytes);
	///    e.Image.Release();
	///    Buffer.BlockCopy(buffer, 0, e.BufferArray, 0, e.Bytes);
	///    Console.WriteLine("{0}, {1}", e.Row, e.Column);
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub RasterImageResizeExample(ByVal srcImage As RasterImage, ByVal destStream As Stream)
	///    Dim codecs As RasterCodecs = New RasterCodecs()
	///    codecs.ThrowExceptionsOnInvalidImages = True
	///    Dim resize As RasterImageResize = New RasterImageResize()
	///
	///    ' Add Handler
	///    AddHandler resize.Resize, AddressOf resize_Resize
	///
	///    ' We will resize to half the original size
	///    Dim destWidth As Integer = srcImage.Width / 2
	///    Dim destHeight As Integer = srcImage.Height / 2
	///
	///    ' Start the resize process
	///    resize.Start(srcImage, destWidth, destHeight, srcImage.BitsPerPixel, srcImage.Order, srcImage.DitheringMethod, RasterSizeFlags.None, srcImage.GetPalette())
	///
	///    ' Create the destination image
	///
	///    Dim destImage As RasterImage = New RasterImage(RasterMemoryFlags.Conventional, destWidth, destHeight, srcImage.BitsPerPixel, srcImage.Order, srcImage.ViewPerspective, srcImage.GetPalette(), Nothing, 0)
	///
	///    Dim buffer As Byte() = New Byte(destImage.BytesPerLine - 1){}
	///
	///    ' get the rows for the resized image, one by one
	///    Dim row As Integer = 0
	///    Do While row &lt; destImage.Height
	///       resize.ResizeBuffer(row, 0, buffer, 0, destImage.BytesPerLine)
	///       destImage.SetRow(row, buffer, 0, destImage.BytesPerLine)
	///       row += 1
	///    Loop
	///
	///    resize.Stop()
	///
	///    ' save the destination image
	///    codecs.Save(destImage, destStream, RasterImageFormat.Bmp, 24)
	///
	///    ' clean up
	///    srcImage.Dispose()
	///    destImage.Dispose()
	/// End Sub
	///
	/// Private Sub resize_Resize(ByVal sender As Object, ByVal e As RasterImageResizeEventArgs)
	///    ' e.Row should ALWAYS be less than e.Image.Height
	///    If e.Row &gt;= e.Image.Height Then
	///       e.Cancel = True ' abort the resize
	///       Return
	///    End If
	///
	///    Dim buffer As Byte() = New Byte(e.Bytes - 1){}
	///    e.Image.Access()
	///    e.Image.GetRowColumn(e.Row, e.Column, buffer, 0, e.Bytes)
	///    e.Image.Release()
	///    System.Buffer.BlockCopy(buffer, 0, e.BufferArray, 0, e.Bytes)
	///    Console.WriteLine("{0}, {1}", e.Row, e.Column)
	/// End Sub</code>
	/// </example>
	// Token: 0x0200029C RID: 668
	public class RasterImageResize
	{
		/// <summary>Retrieves resized data in an unmanaged buffer, one line at a time. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <param name="row">The number of the row to retrieve. The first row is 0, and the last row is 1 less than the image <see cref="P:Leadtools.RasterImage.Height" />.</param>
		/// <param name="column">The column offset within the row to retrieve. The first column offset is 0, and the last column offset is 1 less than the image <see cref="P:Leadtools.RasterImage.Width" />.</param>
		/// <param name="buffer">The unmanaged buffer to hold the image data that this method gets.</param>
		/// <param name="bytes">
		///   <para>The number of bytes to retrieve. Consider the <see cref="P:Leadtools.RasterImage.BitsPerPixel" />, and avoid specifying
		///       a number that goes  past the end of the row.
		///       <list type="bullet"><item><description>For a 1-bit image, each byte represents 8 pixels.</description></item><item><description>For a 4-bit image, each byte represents 2 pixels.</description></item><item><description>For an 8-bit image, each byte represents 1 pixel.</description></item><item><description>For a 16-bit image, every 2 bytes represents one pixel.</description></item><item><description>For a 24-bit image, every three bytes represents one pixel.</description></item><item><description>For a 32-bit image, every four bytes represents one pixel.</description></item><item><description>For a 48-bit image, every six bytes represents one pixel.</description></item><item><description>For a 64-bit image, every eight bytes represents one pixel.</description></item></list></para>
		///   <para>You can use the <see cref="P:Leadtools.RasterImage.BitsPerPixel" /> property with integer math to calculate 
		///       the number of bytes needed for a particular number of pixels. For example:</para>
		///   <para>
		///     <code>
		///       NumberOfBytes = (Image.BitsPerPixel * NumberOfPixels) / 8;
		///       if ((Image.BitsPerPixel * NumberOfPixels) % 8)
		///        ++NumberOfBytes; // Round up if necessary for a 1- or 4-bit image
		///       </code>
		///   </para>
		/// </param>
		/// <remarks>
		///   <para>By using this low-level method to get any part of a row, you can write a procedure that accesses a single 
		///       pixel or a rectangular area within the image.</para>
		///   <para>This method accepts an offset parameter (<paramref name="column" />) in pixels and a length (<paramref name="bytes" />) in bytes. 
		///       Therefore, you must consider the <see cref="P:Leadtools.RasterImage.BitsPerPixel" /> of the image when 
		///       specifying these parameters. The following table describes the rules:</para>
		///   <para>
		///     <table>
		///       <tr>
		///         <th>BitsPerPixel</th>
		///         <th>Column Offset (in Pixels)</th>
		///         <th>Bytes to Get</th>
		///       </tr>
		///       <tr>
		///         <td>1</td>
		///         <td>Must be a multiple of 8 (such as 0,8, or 16).</td>
		///         <td>Can be any number up to the end of the row. Consider that there are 8 pixels per byte.</td>
		///       </tr>
		///       <tr>
		///         <td>4</td>
		///         <td>Must be an even number (such as 0, 2, or 4).</td>
		///         <td>Can be any number up to the end of the row. Consider that there are 2 pixels per byte.</td>
		///       </tr>
		///       <tr>
		///         <td>8</td>
		///         <td>Can be any column within the image.</td>
		///         <td>Can be any number up to the end of the row. Consider that there is 1 pixel per byte.</td>
		///       </tr>
		///       <tr>
		///         <td>16</td>
		///         <td>Can be any column within the image.</td>
		///         <td>Must be a multiple of 2 (such as 2, 4, or 6), because there are 2 bytes per pixel.</td>
		///       </tr>
		///       <tr>
		///         <td>24</td>
		///         <td>Can be any column within the image.</td>
		///         <td>Must be a multiple of 3 (such as 3, 6, or 9), because there are 3 bytes per pixel.</td>
		///       </tr>
		///       <tr>
		///         <td>32</td>
		///         <td>Can be any column within the image.</td>
		///         <td>Must be a multiple of 4 (such as 4, 8, or 12), because there are 4 bytes per pixel.</td>
		///       </tr>
		///       <tr>
		///         <td>48</td>
		///         <td>Can be any column within the image.</td>
		///         <td>Must be a multiple of 6 (such as 6, 12, or 18), because there are 6 bytes per pixel.</td>
		///       </tr>
		///       <tr>
		///         <td>64</td>
		///         <td>Can be any column within the image.</td>
		///         <td>Must be a multiple of 8 (such as 8, 16, or 24), because there are 8 bytes per pixel.</td>
		///       </tr>
		///     </table>
		///   </para>
		///   <para>
		///       Do not pass a value in <paramref name="bytes" /> that goes past the end of the row.
		///       The process is faster when rows are retrieved sequentially, either top-down or bottom-up.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
		/// </remarks>
		/// <example>Refer to <see cref="T:Leadtools.RasterImageResize" />.</example>
		// Token: 0x06000966 RID: 2406 RVA: 0x00014268 File Offset: 0x00013668
		public unsafe void ResizeBuffer(int row, int column, IntPtr buffer, long bytes)
		{
			this.a(row, column, (byte*)buffer.ToPointer(), bytes);
		}

		/// <summary>Retrieves resized data, one line at a time. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="row">The number of the row to retrieve. The first row is 0, and the last row is 1 less than the image <see cref="P:Leadtools.RasterImage.Height" />.</param>
		/// <param name="column">The column offset within the row to retrieve. The first column offset is 0, and the last column offset is 1 less than the image <see cref="P:Leadtools.RasterImage.Width" />.</param>
		/// <param name="buffer">The buffer to hold the image data that this method gets.</param>
		/// <param name="bufferOffset">The zero-based index into <paramref name="buffer" /> where retrieving should start.</param>
		/// <param name="bytes">
		///   <para>The number of bytes to retrieve. Consider the <see cref="P:Leadtools.RasterImage.BitsPerPixel" />, and avoid specifying
		///       a number that goes  past the end of the row.
		///       <list type="bullet"><item><description>For a 1-bit image, each byte represents 8 pixels.</description></item><item><description>For a 4-bit image, each byte represents 2 pixels.</description></item><item><description>For an 8-bit image, each byte represents 1 pixel.</description></item><item><description>For a 16-bit image, every 2 bytes represents one pixel.</description></item><item><description>For a 24-bit image, every three bytes represents one pixel.</description></item><item><description>For a 32-bit image, every four bytes represents one pixel.</description></item><item><description>For a 48-bit image, every six bytes represents one pixel.</description></item><item><description>For a 64-bit image, every eight bytes represents one pixel.</description></item></list></para>
		///   <para>You can use the <see cref="P:Leadtools.RasterImage.BitsPerPixel" /> property with integer math to calculate 
		///       the number of bytes needed for a particular number of pixels. For example:</para>
		///   <para>
		///     <code>
		///       NumberOfBytes = (Image.BitsPerPixel * NumberOfPixels) / 8;
		///       if ((Image.BitsPerPixel * NumberOfPixels) % 8)
		///        ++NumberOfBytes; // Round up if necessary for a 1- or 4-bit image
		///       </code>
		///   </para>
		/// </param>
		/// <remarks>
		///   <para>By using this low-level method to get any part of a row, you can write a procedure that accesses a single 
		///       pixel or a rectangular area within the image.</para>
		///   <para>This method accepts an offset parameter (<paramref name="column" />) in pixels and a length (<paramref name="bytes" />) in bytes. 
		///       Therefore, you must consider the <see cref="P:Leadtools.RasterImage.BitsPerPixel" /> of the image when 
		///       specifying these parameters. The following table describes the rules:</para>
		///   <para>
		///     <table>
		///       <tr>
		///         <th>BitsPerPixel</th>
		///         <th>Column Offset (in Pixels)</th>
		///         <th>Bytes to Get</th>
		///       </tr>
		///       <tr>
		///         <td>1</td>
		///         <td>Must be a multiple of 8 (such as 0,8, or 16).</td>
		///         <td>Can be any number up to the end of the row. Consider that there are 8 pixels per byte.</td>
		///       </tr>
		///       <tr>
		///         <td>4</td>
		///         <td>Must be an even number (such as 0, 2, or 4).</td>
		///         <td>Can be any number up to the end of the row. Consider that there are 2 pixels per byte.</td>
		///       </tr>
		///       <tr>
		///         <td>8</td>
		///         <td>Can be any column within the image.</td>
		///         <td>Can be any number up to the end of the row. Consider that there is 1 pixel per byte.</td>
		///       </tr>
		///       <tr>
		///         <td>16</td>
		///         <td>Can be any column within the image.</td>
		///         <td>Must be a multiple of 2 (such as 2, 4, or 6), because there are 2 bytes per pixel.</td>
		///       </tr>
		///       <tr>
		///         <td>24</td>
		///         <td>Can be any column within the image.</td>
		///         <td>Must be a multiple of 3 (such as 3, 6, or 9), because there are 3 bytes per pixel.</td>
		///       </tr>
		///       <tr>
		///         <td>32</td>
		///         <td>Can be any column within the image.</td>
		///         <td>Must be a multiple of 4 (such as 4, 8, or 12), because there are 4 bytes per pixel.</td>
		///       </tr>
		///       <tr>
		///         <td>48</td>
		///         <td>Can be any column within the image.</td>
		///         <td>Must be a multiple of 6 (such as 6, 12, or 18), because there are 6 bytes per pixel.</td>
		///       </tr>
		///       <tr>
		///         <td>64</td>
		///         <td>Can be any column within the image.</td>
		///         <td>Must be a multiple of 8 (such as 8, 16, or 24), because there are 8 bytes per pixel.</td>
		///       </tr>
		///     </table>
		///   </para>
		///   <para>
		///       Do not pass a value in <paramref name="bytes" /> that goes past the end of the row.
		///       The process is faster when rows are retrieved sequentially, either top-down or bottom-up.</para>
		///   <para>For more information, refer to <see cref="T:Leadtools.Topics.ProcessingAnImage">Introduction to Image Processing With LEADTOOLS</see>.</para>
		/// </remarks>
		/// <example>Refer to <see cref="T:Leadtools.RasterImageResize" />.</example>
		// Token: 0x06000967 RID: 2407 RVA: 0x0001423C File Offset: 0x0001363C
		public void ResizeBuffer(int row, int column, byte[] buffer, int bufferOffset, int bytes)
		{
			ref byte byte& = (buffer == null) ? 0L : ref buffer[0];
			this.a(row, column, ref byte& + bufferOffset, (long)bytes);
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x000141F0 File Offset: 0x000135F0
		private unsafe void a(int A_1, int A_2, byte* A_3, long A_4)
		{
			if (this.a == IntPtr.Zero)
			{
				throw new InvalidOperationException("Resize operation has not started yet");
			}
			RasterException.CheckErrorCode(<Module>.L_GetResizedRowCol(this.a.ToPointer(), A_3, A_1, A_2, (ulong)A_4));
		}

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000969 RID: 2409 RVA: 0x00013EB0 File Offset: 0x000132B0
		// (remove) Token: 0x0600096A RID: 2410 RVA: 0x00013ED4 File Offset: 0x000132D4
		private event EventHandler<RasterImageResizeEventArgs> _resize
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (EventHandler<RasterImageResizeEventArgs>)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (EventHandler<RasterImageResizeEventArgs>)Delegate.Remove(this.a, value);
			}
		}

		/// <summary>Occurs during image resize. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <event>
		///       The event handler receives an argument of type <see cref="T:Leadtools.RasterImageResizeEventArgs" /> containing data related to this event.
		///       </event>
		/// <noremarks />
		/// <example>Refer to <see cref="T:Leadtools.RasterImageResize" />.</example>
		// Token: 0x1400000E RID: 14
		// (add) Token: 0x0600096C RID: 2412 RVA: 0x00013F48 File Offset: 0x00013348
		// (remove) Token: 0x0600096D RID: 2413 RVA: 0x00013F6C File Offset: 0x0001336C
		public virtual event EventHandler<RasterImageResizeEventArgs> Resize
		{
			add
			{
				this._resize += value;
				this.a++;
			}
			remove
			{
				this._resize -= value;
				this.a--;
			}
		}

		/// <summary>Constructs a new instance of the <see cref="T:Leadtools.RasterImageResize" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>Refer to <see cref="T:Leadtools.RasterImageResize" />.</example>
		// Token: 0x0600096F RID: 2415 RVA: 0x00013F90 File Offset: 0x00013390
		public RasterImageResize()
		{
			this.a = IntPtr.Zero;
			this.a = null;
			this.a = null;
		}

		/// <summary>Sets up information for the <see cref="M:Leadtools.RasterImageResize.ResizeBuffer(System.Int32,System.Int32,System.Byte[],System.Int32,System.Int32)" /> method. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="image">Image to be resized.</param>
		/// <param name="width">New width of the image data.</param>
		/// <param name="height">New height of the image data.</param>
		/// <param name="bitsPerPixel">Output bits per pixel. Use 0 for 8-bit grayscale. Possible values are: 0, 1, 2, 3, 4, 5, 6, 7, 8, 12, 16, 24,
		///       32, 48 and 64.</param>
		/// <param name="order">Output color order.</param>
		/// <param name="ditheringMethod">Flags that indicate the type of dithering, if <paramref name="bitsPerPixel" /> is not the same as the source
		///       image.</param>
		/// <param name="sizeFlags">Flags that indicate the type of resizing.</param>
		/// <param name="palette">The palette to dither to if <paramref name="bitsPerPixel" /> is less than or equal to 8. Pass a null reference
		///       (Nothing in Visual Basic) to dither to the fixed palette or if no palette is required.</param>
		/// <remarks>
		///   <para>
		///     <paramref name="ditheringMethod" /> is used when dithering is needed to produce the output bits per pixel. The 
		///       interpolation usually requires that the input data be converted to 24-bit or 48-bit and then back to the 
		///       desired bits per pixel. So some dithering might be required if the output bits/pixel are less than or equal to 8.</para>
		///   <para>The <see cref="M:Leadtools.RasterImageResize.Start(Leadtools.RasterImage,System.Int32,System.Int32,System.Int32,Leadtools.RasterByteOrder,Leadtools.RasterDitheringMethod,Leadtools.RasterSizeFlags,Leadtools.RasterColor[])" /> method starts the resizing process. This will be followed by calls to 
		///       <see cref="M:Leadtools.RasterImageResize.ResizeBuffer(System.Int32,System.Int32,System.Byte[],System.Int32,System.Int32)" /> to retrieve the resized data and by a call to 
		///       <see cref="M:Leadtools.RasterImageResize.Stop" />, to end the resize process and clean up any allocated resources.</para>
		/// </remarks>
		/// <example>Refer to <see cref="T:Leadtools.RasterImageResize" />.</example>
		// Token: 0x06000970 RID: 2416 RVA: 0x00013FC0 File Offset: 0x000133C0
		public unsafe void Start(RasterImage image, int width, int height, int bitsPerPixel, RasterByteOrder order, RasterDitheringMethod ditheringMethod, RasterSizeFlags sizeFlags, RasterColor[] palette)
		{
			if (this.a != IntPtr.Zero)
			{
				throw new InvalidOperationException("Resize operation already started");
			}
			RasterImageResizeThunk* ptr = <Module>.@new(8UL, ref <Module>.std.nothrow);
			RasterImageResizeThunk* ptr2;
			try
			{
				if (ptr != null)
				{
					ptr2 = <Module>.Leadtools.RasterImageResizeThunk.{ctor}(ptr, this);
				}
				else
				{
					ptr2 = 0L;
				}
			}
			catch
			{
				<Module>.delete((void*)ptr, ref <Module>.std.nothrow);
				throw;
			}
			if (ptr2 != null)
			{
				<Module>.L_ResourceAdd((RESOURCE_TYPE)4, ptr2, 52, (char*)(&<Module>.??_C@_1DO@ENJNPKFH@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAI?$AAm?$AAa?$AAg?$AAe?$AAR?$AAe?$AAs?$AAi?$AAz?$AAe?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			}
			this.a = ptr2;
			if (ptr2 == null)
			{
				throw new RasterException(RasterExceptionCode.NoMemory);
			}
			this.a = IntPtr.Zero;
			this.a = image;
			_BITMAPHANDLE* ptr3 = (_BITMAPHANDLE*)image.CurrentBitmapHandle.ToPointer();
			int num;
			if (palette != null)
			{
				num = palette.Length;
			}
			else
			{
				num = 0;
			}
			tagRGBQUAD* ptr4 = (tagRGBQUAD*)RasterColor.Convert(palette).ToPointer();
			try
			{
				uint num2 = 0U;
				if (order != RasterByteOrder.Rgb)
				{
					if (order != RasterByteOrder.Bgr)
					{
						if (order != RasterByteOrder.Gray)
						{
							if (order != RasterByteOrder.Romm)
							{
								if (order == RasterByteOrder.Rgb565)
								{
									num2 = 16384U;
								}
							}
							else
							{
								num2 = 2048U;
							}
						}
						else
						{
							num2 = 128U;
						}
					}
					else
					{
						num2 = 4U;
					}
				}
				else
				{
					num2 = 0U;
				}
				switch (ditheringMethod)
				{
				case RasterDitheringMethod.None:
					num2 = num2;
					break;
				case RasterDitheringMethod.FloydStein:
					num2 |= 65536U;
					break;
				case RasterDitheringMethod.Stucki:
					num2 |= 131072U;
					break;
				case RasterDitheringMethod.Burkes:
					num2 |= 196608U;
					break;
				case RasterDitheringMethod.Sierra:
					num2 |= 262144U;
					break;
				case RasterDitheringMethod.StevensonArce:
					num2 |= 327680U;
					break;
				case RasterDitheringMethod.Jarvis:
					num2 |= 393216U;
					break;
				case RasterDitheringMethod.Ordered:
					num2 |= 458752U;
					break;
				case RasterDitheringMethod.Clustered:
					num2 |= 524288U;
					break;
				}
				if ((sizeFlags & RasterSizeFlags.Resample) == RasterSizeFlags.Resample)
				{
					num2 |= 16U;
				}
				if ((sizeFlags & RasterSizeFlags.Bicubic) == RasterSizeFlags.Bicubic)
				{
					num2 |= 32U;
				}
				void* value = null;
				method system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(_BITMAPHANDLE*,System.Byte*,System.Int32,System.Int32,System.UInt64,System.Void*);
				if (this.a > 0)
				{
					system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(_BITMAPHANDLE*,System.Byte*,System.Int32,System.Int32,System.UInt64,System.Void*) = <Module>.__unep@?SizeCallback@RasterImageResizeThunk@Leadtools@@$$FSAHPEAU_BITMAPHANDLE@@PEAEHH_KPEAX@Z;
				}
				else
				{
					system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(_BITMAPHANDLE*,System.Byte*,System.Int32,System.Int32,System.UInt64,System.Void*) = 0L;
				}
				int code = <Module>.L_StartResizeBitmap(ptr3, width, height, bitsPerPixel, ptr4, num, num2, system.Int32_u0020modopt(System.Runtime.CompilerServices.CallConvCdecl)_u0020(_BITMAPHANDLE*,System.Byte*,System.Int32,System.Int32,System.UInt64,System.Void*), (void*)this.a, &value);
				IntPtr intPtr = new IntPtr(value);
				this.a = intPtr;
				RasterException.CheckErrorCode(code);
			}
			finally
			{
				image.UpdateCurrentBitmapHandle();
				if (ptr4 != null)
				{
					<Module>.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr4, 119, (char*)(&<Module>.??_C@_1DO@ENJNPKFH@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAI?$AAm?$AAa?$AAg?$AAe?$AAR?$AAe?$AAs?$AAi?$AAz?$AAe?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
					<Module>.delete[]((void*)ptr4);
				}
			}
		}

		/// <summary>Cleans up all data variables and buffers allocated by <see cref="M:Leadtools.RasterImageResize.Start(Leadtools.RasterImage,System.Int32,System.Int32,System.Int32,Leadtools.RasterByteOrder,Leadtools.RasterDitheringMethod,Leadtools.RasterSizeFlags,Leadtools.RasterColor[])" /> and resets all internal variables to their default settings. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>Refer to <see cref="T:Leadtools.RasterImageResize" />.</example>
		// Token: 0x06000971 RID: 2417 RVA: 0x00014288 File Offset: 0x00013688
		public unsafe void Stop()
		{
			if (this.a != IntPtr.Zero)
			{
				int code = <Module>.L_StopResizeBitmap(this.a.ToPointer());
				this.a = IntPtr.Zero;
				this.a = null;
				RasterImageResizeThunk* ptr = this.a;
				if (ptr != null)
				{
					<Module>.LT_Namespace.DeleteSingle<class\u0020Leadtools::RasterImageResizeThunk>(164, (char*)(&<Module>.??_C@_1DO@ENJNPKFH@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAR?$AAa?$AAs?$AAt?$AAe?$AAr?$AAI?$AAm?$AAa?$AAg?$AAe?$AAR?$AAe?$AAs?$AAi?$AAz?$AAe?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@), ptr);
					this.a = null;
				}
				RasterException.CheckErrorCode(code);
			}
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x000142F8 File Offset: 0x000136F8
		internal unsafe int DoResize(_BITMAPHANDLE* bitmap, byte* buffer, int row, int col, ulong bytes)
		{
			int num = 1;
			if (this.a > 0)
			{
				IntPtr buffer2 = new IntPtr((void*)buffer);
				RasterImageResizeEventArgs rasterImageResizeEventArgs = new RasterImageResizeEventArgs(this.a, row, col, buffer2, (long)bytes);
				this.raise_Resize(this, rasterImageResizeEventArgs);
				num = (rasterImageResizeEventArgs.Cancel ? -100 : num);
			}
			return num;
		}

		// Token: 0x04000AAE RID: 2734
		private IntPtr a;

		// Token: 0x04000AAF RID: 2735
		private RasterImage a;

		// Token: 0x04000AB0 RID: 2736
		private unsafe RasterImageResizeThunk* a;

		// Token: 0x04000AB1 RID: 2737
		private EventHandler<RasterImageResizeEventArgs> a;

		// Token: 0x04000AB2 RID: 2738
		private int a;
	}
}
