using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides information for the <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>The <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Buffer" /> property works as the input and output buffer containing the image data to save. If
	///        the value of <see cref="P:Leadtools.Codecs.CodecsSaveOptions.RetrieveDataFromImage" /> is set to <strong>false</strong> (the default), then the user
	///        is always responsible for providing the image data by setting in <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Buffer" />. If the value of <see cref="P:Leadtools.Codecs.CodecsSaveOptions.RetrieveDataFromImage" /> is set to
	///        <strong>true</strong>, then the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will populate the <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Buffer" /> prior to raising this event. The user
	///        can then inspect or modify the scanlines data or simple ignore it to save the original image data as is.</para>
	///   <para>Notice that on either case, the user must provide the scanline data in the source image original format (stored in the <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Image" />
	///        property. The <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will then convert this data to the appropriate output format if needed, for example, if
	///        the user instructed the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object to save the image in a different file format than the original image.</para>
	///   <para>This event can also be used to provide feedback to the user on the save operation progression and a chance for cancellation. To understand
	///        the various page and percentages, consider the following example.</para>
	///   <para>File Ocr.tif is a multi-page TIF file containing 4 pages. We want to save pages 2 through 4 (a total of 3 pages). We make the following call:</para>
	///   <para>
	///     <code>
	///        private void Test(RasterCodecs rasterCodecsObject)
	///        {
	///           // Load the image
	///           RasterImage image = rasterCodecsObject.Load(@"C:\Users\Public\Documents\LEADTOOLS Images\Ocr.tif");
	///
	///           // Tell the RasterCodecs object to automatically set the image data to save from the source image
	///           rasterCodecsObject.Options.Save.RetrieveDataFromImage = true;
	///
	///           // Subscribe to the SaveImage event
	///           rasterCodecsObject.SaveImage += new EventHandler&lt;CodecsSaveImageEventArgs&gt;(rasterCodecsObject_SaveImage);
	///
	///           // Save pages 2 through 4 (total of 3 pages)
	///           int firstImagePage = 2;
	///           int lastImagePage = 4;
	///           int firstFilePage = 1;
	///
	///           // Save
	///           rasterCodecsObject.Save(
	///              image,
	///              @"C:\Users\Public\Documents\LEADTOOLS Images\Ocr_pages2through4.tif",
	///              RasterImageFormat.Tif,
	///              1,
	///              firstImagePage,
	///              lastImagePage,
	///              firstFilePage,
	///              CodecsSavePageMode.Overwrite);
	///
	///           // Unsubscribe to the LoadImage event
	///           rasterCodecsObject.SaveImage -= new EventHandler&lt;CodecsSaveImageEventArgs&gt;(rasterCodecsObject_SaveImage);
	///
	///           image.Dispose();
	///        }
	///
	///        private void rasterCodecsObject_SaveImage(object sender, CodecsSaveImageEventArgs e)
	///        {
	///        }
	///        </code>
	///   </para>
	///   <para>Inside the event handler, we will have the following values:
	///        <list type="table"><listheader><term>Member</term><description>Values</description></listheader><item><term><see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.FirstPage" /></term><description>Will always be 1 since we specified 1 as the first file page number.</description></item><item><term><see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Page" /></term><description>Will go from 1 through 3 since we are saving 3 pages total starting as destination (file) page number 1.</description></item><item><term><see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.LastPage" /></term><description>Will always be 3 since we are saving 3 pages from 1 to 3.</description></item><item><term><see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.ImagePage" /></term><description>Will go from 2 through 4 since we are saving existing pages 2, 3, and 4.</description></item><item><term><see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.PagePercent" /></term><description>Will go from 0 to 100 three times since we are saving three pages. This value will reset back to zero whenever <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Page" /> and <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.ImagePage" /> changes.</description></item><item><term><see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.TotalPercent" /></term><description>Will go from 0 to 100 during the whole saving operation. When this value is 100, all the pages are saved and the method returns.</description></item></list></para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
	// Token: 0x02000213 RID: 531
	public class CodecsSaveImageEventArgs : EventArgs
	{
		// Token: 0x060005DD RID: 1501 RVA: 0x000160A8 File Offset: 0x000154A8
		internal CodecsSaveImageEventArgs()
		{
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00016140 File Offset: 0x00015540
		internal void Init(int row, int lines, IntPtr buffer)
		{
			this._row = row;
			this._lines = lines;
			RasterImage image = this._image;
			int num;
			if (image != null)
			{
				num = image.BytesPerLine * lines;
			}
			else
			{
				num = 0;
			}
			RasterNativeBuffer buffer2 = new RasterNativeBuffer(buffer, (long)num);
			this._buffer = buffer2;
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x000160BC File Offset: 0x000154BC
		internal void Init(RasterImage image, string fileName, Stream stream, [MarshalAs(UnmanagedType.U1)] bool offsetValid, long offset, int firstPage, int page, int lastPage, int imagePage)
		{
			this._image = image;
			this._fileName = fileName;
			this._stream = stream;
			this._offsetValid = offsetValid;
			this._offset = offset;
			this._page = page;
			this._row = 0;
			this._lines = 0;
			this._cancel = false;
			this._firstPage = firstPage;
			this._lastPage = lastPage;
			this._imagePage = imagePage;
			this._pagePercent = 0;
			this._totalPercent = 0;
			RasterNativeBuffer empty = RasterNativeBuffer.Empty;
			this._buffer = empty;
		}

		/// <summary>Gets the <see cref="T:Leadtools.RasterImage" /> object being saved. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The <see cref="T:Leadtools.RasterImage" /> object being saved.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x00006B0C File Offset: 0x00005F0C
		public RasterImage Image
		{
			get
			{
				return this._image;
			}
		}

		/// <summary>Gets the name of the file currently being saved. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.String" /> containing the name of the file currently being saved.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00006B20 File Offset: 0x00005F20
		public string FileName
		{
			get
			{
				return this._fileName;
			}
		}

		/// <summary>Gets the stream object currently being saved. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Stream" /> object currently being saved.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x00006B34 File Offset: 0x00005F34
		public Stream Stream
		{
			get
			{
				return this._stream;
			}
		}

		/// <summary>Gets a value that determines whether the <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Offset" /> property is valid. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true if the value in the <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Offset" /> property is valid, false if it is being ignored.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00006B48 File Offset: 0x00005F48
		public bool OffsetValid
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._offsetValid;
			}
		}

		/// <summary>Gets the offset to the start of the image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The offset to the start of the image data.</value>
		/// <remarks>
		///   <para>This is only valid if <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.OffsetValid" /> is true.</para>
		///   <para>This is the same value passed to the <see cref="M:Leadtools.Codecs.RasterCodecs.Save(Leadtools.RasterImage,System.String,Leadtools.RasterImageFormat,System.Int32)">RasterCodecs.Save</see> methods that accepts a
		///       <paramref name="offset" /> parameter.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x00006B5C File Offset: 0x00005F5C
		public long Offset
		{
			get
			{
				return this._offset;
			}
		}

		/// <summary>Gets the page number currently being saved. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The 1-based page number currently being saved.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x00006B70 File Offset: 0x00005F70
		public int Page
		{
			get
			{
				return this._page;
			}
		}

		/// <summary>Gets the index of the first page being saved. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The 1-based index of the first page being saved.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x00006B84 File Offset: 0x00005F84
		public int FirstPage
		{
			get
			{
				return this._firstPage;
			}
		}

		/// <summary>Gets the index of the last page being saved. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The 1-based index of the last page being saved.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x00006B98 File Offset: 0x00005F98
		public int LastPage
		{
			get
			{
				return this._lastPage;
			}
		}

		/// <summary>Gets the index of the <see cref="P:Leadtools.RasterImage.Page">RasterImage.Page</see> currently being saved. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The 1-based index of the <see cref="P:Leadtools.RasterImage.Page">RasterImage.Page</see> currently being saved.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00006BAC File Offset: 0x00005FAC
		public int ImagePage
		{
			get
			{
				return this._imagePage;
			}
		}

		/// <summary>Gets the save completion percentage of the current page. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A number between 0 and 100 that indicates the completion percentage of the save operation of the current page.</value>
		/// <remarks>
		///   <para>Using the <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.PagePercent" /> and <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.TotalPercent" /> properties, you can use the <see cref="T:Leadtools.Codecs.CodecsSaveImageEventArgs" /> to show
		///       a progress bar of the current save operation.</para>
		///   <para>When saving a multi-page file, <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.PagePercent" /> will go from 0 to 100 for each page saved while <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.TotalPercent" /> will go
		///       from 0 to 100 only once during the whole page operation. Usually, you will use <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.TotalPercent" /> to show an overall save progress if the multi-page
		///       image is considered to be one document. If however, individual progress is required for each page, then you can track the <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.PagePercent" /> property
		///       as well.</para>
		///   <para>When saving a single page file or one page to a multi-page file, both <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.PagePercent" /> and <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.TotalPercent" /> will go from
		///       0 to 100 simultunasouly.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00006BC0 File Offset: 0x00005FC0
		public int PagePercent
		{
			get
			{
				return this._pagePercent;
			}
		}

		/// <summary>Gets the overall completion percentage for the save soperation. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A number between 0 and 100 that indicates the overall completion percentage of the save operation.</value>
		/// <remarks>
		///   <para>Using the <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.PagePercent" /> and <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.TotalPercent" /> properties, you can use the <see cref="T:Leadtools.Codecs.CodecsSaveImageEventArgs" /> to show
		///       a progress bar of the current save operation.</para>
		///   <para>When saving a multi-page file, <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.PagePercent" /> will go from 0 to 100 for each page saved while <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.TotalPercent" /> will go
		///       from 0 to 100 only once during the whole page operation. Usually, you will use <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.TotalPercent" /> to show an overall save progress if the multi-page
		///       image is considered to be one document. If however, individual progress is required for each page, then you can track the <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.PagePercent" /> property
		///       as well.</para>
		///   <para>When saving a single page file or one page to a multi-page file, both <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.PagePercent" /> and <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.TotalPercent" /> will go from
		///       0 to 100 simultunasouly.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x00006BD4 File Offset: 0x00005FD4
		public int TotalPercent
		{
			get
			{
				return this._totalPercent;
			}
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00006BE8 File Offset: 0x00005FE8
		internal void SetPercentages(int pagePercent, int totalPercent)
		{
			this._pagePercent = pagePercent;
			this._totalPercent = totalPercent;
		}

		/// <summary>Gets the memory buffer containing one or more lines of output image data that the you must provide. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.RasterNativeBuffer" /> object containing one or more lines of output image data that the you must provide.</value>
		/// <remarks>
		///   <para>The <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Buffer" /> property works as the input and output buffer containing the image data to save. If
		///       the value of <see cref="P:Leadtools.Codecs.CodecsSaveOptions.RetrieveDataFromImage" /> is set to <strong>false</strong> (the default), then the user
		///       is always responsible for providing the image data by setting in <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Buffer" />. If the value of <see cref="P:Leadtools.Codecs.CodecsSaveOptions.RetrieveDataFromImage" /> is set to
		///       <strong>true</strong>, then the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will populate the <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Buffer" /> prior to raising this event. The user
		///       can then inspect or modify the scanlines data or simple ignore it to save the original image data as is.</para>
		///   <para>Notice that on either case, the user must provide the scanline data in the source image original format (stored in the <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Image" />
		///       property. The <see cref="T:Leadtools.Codecs.RasterCodecs" /> object will then convert this data to the appropriate output format if needed, for example, if
		///       the user instructed the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object to save the image in a different file format than the original image.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x00006C04 File Offset: 0x00006004
		public RasterNativeBuffer Buffer
		{
			get
			{
				return this._buffer;
			}
		}

		/// <summary>Gets or sets a value which allows the user to abort the save process. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to abort the save process, false to continue normally.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x00006C1C File Offset: 0x0000601C
		// (set) Token: 0x060005EE RID: 1518 RVA: 0x00006C30 File Offset: 0x00006030
		public bool Cancel
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._cancel;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this._cancel = value;
			}
		}

		/// <summary>Gets the current image row number of the first line in <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Buffer" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The current image row number of the first line in <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Buffer" />.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x00006C44 File Offset: 0x00006044
		public int Row
		{
			get
			{
				return this._row;
			}
		}

		/// <summary>Gets the number of lines to copy from <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Buffer" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The number of lines to copy from <see cref="P:Leadtools.Codecs.CodecsSaveImageEventArgs.Buffer" />.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.SaveImage">RasterCodecs.SaveImage</see>.</example>
		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x00006C58 File Offset: 0x00006058
		public int Lines
		{
			get
			{
				return this._lines;
			}
		}

		// Token: 0x04000770 RID: 1904
		private RasterImage _image;

		// Token: 0x04000771 RID: 1905
		private string _fileName;

		// Token: 0x04000772 RID: 1906
		private Stream _stream;

		// Token: 0x04000773 RID: 1907
		private bool _offsetValid;

		// Token: 0x04000774 RID: 1908
		private long _offset;

		// Token: 0x04000775 RID: 1909
		private int _page;

		// Token: 0x04000776 RID: 1910
		private int _row;

		// Token: 0x04000777 RID: 1911
		private int _lines;

		// Token: 0x04000778 RID: 1912
		private RasterNativeBuffer _buffer;

		// Token: 0x04000779 RID: 1913
		private int _firstPage;

		// Token: 0x0400077A RID: 1914
		private int _lastPage;

		// Token: 0x0400077B RID: 1915
		private int _imagePage;

		// Token: 0x0400077C RID: 1916
		private int _pagePercent;

		// Token: 0x0400077D RID: 1917
		private int _totalPercent;

		// Token: 0x0400077E RID: 1918
		private bool _cancel;
	}
}
