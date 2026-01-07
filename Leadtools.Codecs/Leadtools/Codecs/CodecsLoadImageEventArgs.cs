using System;
using System.IO;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides information for the <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>To understand the various page and percentages, consider the following example.</para>
	///   <para>File Ocr.tif is a multi-page TIF file containing 4 pages. We want to load pages 2 through 4 (a total of 3 pages). We make the following call:</para>
	///   <para>
	///     <code>
	///        private RasterImage Test(RasterCodecs rasterCodecsObject)
	///        {
	///           // Subscribe to the LoadImage event
	///           rasterCodecsObject.LoadImage += new EventHandler&lt;CodecsLoadImageEventArgs&gt;(rasterCodecsObject_LoadImage);
	///           // Load pages 2 through 4 (total of 3 pages)
	///           RasterImage image = rasterCodecsObject.Load(@"C:\Users\Public\Documents\LEADTOOLS Images\Ocr.tif", 0, CodecsLoadByteOrder.BgrOrGray, 2, 4);
	///           // Unsubscribe to the LoadImage event
	///           rasterCodecsObject.LoadImage -= new EventHandler&lt;CodecsLoadImageEventArgs&gt;(rasterCodecsObject_LoadImage);
	///           return image;
	///        }
	///
	///        private void rasterCodecsObject_LoadImage(object sender, CodecsLoadImageEventArgs e)
	///        {
	///        }
	///        </code>
	///   </para>
	///   <para>Inside the event handler, we will have the following values:
	///        <list type="table"><listheader><term>Member</term><description>Values</description></listheader><item><term><see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.FirstPage" /></term><description>Will always be 2 since we specified 2 as the first page to load.</description></item><item><term><see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.Page" /></term><description>Will go from 2 through 4 since we are loading pages 2, 3 and 4.</description></item><item><term><see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.LastPage" /></term><description>Will always be 4 since we specified 4 as the last page to load.</description></item><item><term><see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.ImagePage" /></term><description>Will go from 1 through 3 since we are loading new pages 1, 2 and 3.</description></item><item><term><see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.PagePercent" /></term><description>Will go from 0 to 100 three times since we are loading three pages. This value will reset back to zero whenever <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.Page" /> and <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.ImagePage" /> changes.</description></item><item><term><see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.TotalPercent" /></term><description>Will go from 0 to 100 during the whole loading operation. When this value is 100, all the pages are loaded and the method returns.</description></item></list></para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
	// Token: 0x020001FF RID: 511
	public class CodecsLoadImageEventArgs : EventArgs
	{
		// Token: 0x060004B8 RID: 1208 RVA: 0x000160A8 File Offset: 0x000154A8
		internal CodecsLoadImageEventArgs()
		{
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x000052D8 File Offset: 0x000046D8
		internal unsafe void Init(_FILEINFO* fileInfo, IntPtr buffer, uint flags, int row, int lines)
		{
			if (this._info == null)
			{
				IntPtr fileInfo2 = new IntPtr((void*)fileInfo);
				this._info = CodecsImageInfo.FromUnmanaged(fileInfo2);
				RasterImage image = this._image;
				if (image != null)
				{
					this._info.SetPalette(image.GetPalette());
				}
			}
			this._flags = (CodecsLoadImageFlags)(flags & 4294967199U);
			this._row = row;
			this._lines = lines;
			RasterNativeBuffer buffer2 = new RasterNativeBuffer(buffer, (long)(this._info.BytesPerLine * lines));
			this._buffer = buffer2;
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0000523C File Offset: 0x0000463C
		internal void Init(RasterImage image, int firstPage, int page, int lastPage, int imagePage, string fileName, Stream stream, [MarshalAs(UnmanagedType.U1)] bool offsetValid, long offset, long offsetCount, [MarshalAs(UnmanagedType.U1)] bool tileValid, LeadRect tile)
		{
			this._image = image;
			this._firstPage = firstPage;
			this._page = page;
			this._lastPage = lastPage;
			this._imagePage = imagePage;
			this._fileName = fileName;
			this._stream = stream;
			this._offsetValid = offsetValid;
			this._offset = offset;
			this._offsetCount = offsetCount;
			this._tileValid = tileValid;
			this._tile = tile;
			this._cancel = false;
			this._info = null;
			this._flags = CodecsLoadImageFlags.None;
			this._row = 0;
			this._lines = 0;
			RasterNativeBuffer empty = RasterNativeBuffer.Empty;
			this._buffer = empty;
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00005354 File Offset: 0x00004754
		internal void SetImage(RasterImage image)
		{
			this._image = image;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00005368 File Offset: 0x00004768
		internal void FreeImageInfo()
		{
			CodecsImageInfo info = this._info;
			if (info != null)
			{
				Tools.Dispose(info);
				this._info = null;
			}
		}

		/// <summary>Gets the <see cref="T:Leadtools.RasterImage" /> object into which the image data is being loaded. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The <see cref="T:Leadtools.RasterImage" /> object into which the image data is being loaded.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x00005074 File Offset: 0x00004474
		public RasterImage Image
		{
			get
			{
				return this._image;
			}
		}

		/// <summary>Gets the index of the first page being loaded. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The 1-based index of the first page being loaded.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060004BE RID: 1214 RVA: 0x00005088 File Offset: 0x00004488
		public int FirstPage
		{
			get
			{
				return this._firstPage;
			}
		}

		/// <summary>Gets the index of the page currently being loaded. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The 1-based index of the page currently being loaded.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060004BF RID: 1215 RVA: 0x0000509C File Offset: 0x0000449C
		public int Page
		{
			get
			{
				return this._page;
			}
		}

		/// <summary>Gets the index of the last page being loaded. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The 1-based index of the last page being loaded.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x000050B0 File Offset: 0x000044B0
		public int LastPage
		{
			get
			{
				return this._lastPage;
			}
		}

		/// <summary>Gets the index of the <see cref="P:Leadtools.RasterImage.Page">RasterImage.Page</see> into which the image data is being loaded. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The 1-based index of the <see cref="P:Leadtools.RasterImage.Page">RasterImage.Page</see> into which the image
		///       data is being loaded.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060004C1 RID: 1217 RVA: 0x000050C4 File Offset: 0x000044C4
		public int ImagePage
		{
			get
			{
				return this._imagePage;
			}
		}

		/// <summary>Gets the load completion percentage of the current page. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A number between 0 and 100 that indicates the completion percentage of the load operation of the current page.</value>
		/// <remarks>
		///   <para>Using the <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.PagePercent" /> and <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.TotalPercent" /> properties, you can use the <see cref="T:Leadtools.Codecs.CodecsLoadImageEventArgs" /> to show
		///       a progress bar of the current load operation.</para>
		///   <para>When loading a multi-page file, <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.PagePercent" /> will go from 0 to 100 for each page loaded while <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.TotalPercent" /> will go
		///       from 0 to 100 only once during the whole page operation. Usually, you will use <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.TotalPercent" /> to show an overall load progress if the multi-page
		///       image is considered to be one document. If however, individual progress is required for each page, then you can track the <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.PagePercent" /> property
		///       as well.</para>
		///   <para>When loading a single page file or one page from a multi-page file, both <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.PagePercent" /> and <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.TotalPercent" /> will go from
		///       0 to 100 simultunasouly.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x000050D8 File Offset: 0x000044D8
		public int PagePercent
		{
			get
			{
				return this._pagePercent;
			}
		}

		/// <summary>Gets the overall completion percentage for the load operation. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A number between 0 and 100 that indicates the overall completion percentage of the load operation.</value>
		/// <remarks>
		///   <para>Using the <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.PagePercent" /> and <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.TotalPercent" /> properties, you can use the <see cref="T:Leadtools.Codecs.CodecsLoadImageEventArgs" /> to show
		///       a progress bar of the current load operation.</para>
		///   <para>When loading a multi-page file, <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.PagePercent" /> will go from 0 to 100 for each page loaded while <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.TotalPercent" /> will go
		///       from 0 to 100 only once during the whole page operation. Usually, you will use <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.TotalPercent" /> to show an overall load progress if the multi-page
		///       image is considered to be one document. If however, individual progress is required for each page, then you can track the <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.PagePercent" /> property
		///       as well.</para>
		///   <para>When loading a single page file or one page from a multi-page file, both <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.PagePercent" /> and <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.TotalPercent" /> will go from
		///       0 to 100 simultunasouly.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060004C3 RID: 1219 RVA: 0x000050EC File Offset: 0x000044EC
		public int TotalPercent
		{
			get
			{
				return this._totalPercent;
			}
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00005100 File Offset: 0x00004500
		internal void SetPercentages(int pagePercent, int totalPercent)
		{
			this._pagePercent = pagePercent;
			this._totalPercent = totalPercent;
		}

		/// <summary>Gets the name of the file currently being loaded. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:System.String" /> containing the name of the file currently being loaded.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x0000511C File Offset: 0x0000451C
		public string FileName
		{
			get
			{
				return this._fileName;
			}
		}

		/// <summary>Gets the <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.Stream" /> associated with the file load process. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.Stream" /> associated with the file load process.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x00005130 File Offset: 0x00004530
		public Stream Stream
		{
			get
			{
				return this._stream;
			}
		}

		/// <summary>Determines whether the <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.Offset" /> property is valid. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true if the value of the <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.Offset" /> property is valid, false if it is being ignored.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00005144 File Offset: 0x00004544
		public bool OffsetValid
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._offsetValid;
			}
		}

		/// <summary>Gets the offset in bytes from the beginning of the file at which the image data begins. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The offset in bytes to the start of the image data.</value>
		/// <remarks>
		///   <para>This is only valid if <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.OffsetValid" /> is true.</para>
		///   <para>This is the same value passed to the <see cref="M:Leadtools.Codecs.RasterCodecs.Load(System.String)" /> methods that takes a
		///       <paramref name="offset" /> parameter</para>.
		///       </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x00005158 File Offset: 0x00004558
		public long Offset
		{
			get
			{
				return this._offset;
			}
		}

		/// <summary>Gets the number of bytes that make up the actual image data being loaded. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The number of bytes that make up the actual image data being loaded.</value>
		/// <remarks>
		///   <para>This is only valid if <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.OffsetValid" /> is true.</para>
		///   <para>This is the same value passed to the <see cref="M:Leadtools.Codecs.RasterCodecs.Load(System.String)" /> methods that takes a
		///       <paramref name="offsetCount" /> parameter</para>.
		///       </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0000516C File Offset: 0x0000456C
		public long OffsetCount
		{
			get
			{
				return this._offsetCount;
			}
		}

		/// <summary>Determines whether the <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.Tile" /> property is valid. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the value in the <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.Tile" /> property is valid, false if it is being ignored.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x00005180 File Offset: 0x00004580
		public bool TileValid
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._tileValid;
			}
		}

		/// <summary>Gets the rectangular area of the image being loaded. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The rectangular area of the image being loaded.</value>
		/// <remarks>
		///   <para>This is only valid if <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.OffsetValid" /> is true.</para>
		///   <para>This is the same value passed to the <see cref="M:Leadtools.Codecs.RasterCodecs.Load(System.String)" /> or <see cref="M:Leadtools.Codecs.RasterCodecs.LoadAsync(System.String,Leadtools.LeadRect,System.Int32,Leadtools.Codecs.CodecsLoadByteOrder,System.Int32,System.Int32,System.Object)" /> methods that takes a
		///       <paramref name="tile" /> parameter</para>.
		///       </remarks>
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x00005194 File Offset: 0x00004594
		public LeadRect Tile
		{
			get
			{
				return this._tile;
			}
		}

		/// <summary>Gets or sets a value which allows the user to abort the load process. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true to abort the load process, false to continue normally.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x000051AC File Offset: 0x000045AC
		// (set) Token: 0x060004CD RID: 1229 RVA: 0x000051C0 File Offset: 0x000045C0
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

		/// <summary>Gets a <see cref="T:Leadtools.Codecs.CodecsImageInfo" /> object that contains information about the image file being loaded. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsImageInfo" /> object that contains information about the image file being loaded.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x000051D4 File Offset: 0x000045D4
		public CodecsImageInfo Info
		{
			get
			{
				return this._info;
			}
		}

		/// <summary>Gets a value which describes whether this is the first or last call of the event, and whether the buffer contains
		///       first or last row of image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.Codecs.CodecsLoadImageFlags" /> enumeration combination flags that describe whether this is the first or
		///       last call of the event, and whether the buffer contains first or last row of image data.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x000051E8 File Offset: 0x000045E8
		public CodecsLoadImageFlags Flags
		{
			get
			{
				return this._flags;
			}
		}

		/// <summary>Gets the current image row number of the first line in <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.Buffer" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The current image row number of the first line in <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.Buffer" />.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x000051FC File Offset: 0x000045FC
		public int Row
		{
			get
			{
				return this._row;
			}
		}

		/// <summary>Gets the number of lines in <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.Buffer" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The number of lines in <see cref="P:Leadtools.Codecs.CodecsLoadImageEventArgs.Buffer" />.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x00005210 File Offset: 0x00004610
		public int Lines
		{
			get
			{
				return this._lines;
			}
		}

		/// <summary>Gets the memory buffer containing one or more lines of output image data. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.RasterNativeBuffer" /> object containing one or more lines of output image data. The buffer has
		///       has already processed (read or decompressed).</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadImage">RasterCodecs.LoadImage</see>.</example>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x00005224 File Offset: 0x00004624
		public RasterNativeBuffer Buffer
		{
			get
			{
				return this._buffer;
			}
		}

		// Token: 0x040006B9 RID: 1721
		private RasterImage _image;

		// Token: 0x040006BA RID: 1722
		private int _firstPage;

		// Token: 0x040006BB RID: 1723
		private int _page;

		// Token: 0x040006BC RID: 1724
		private int _lastPage;

		// Token: 0x040006BD RID: 1725
		private int _imagePage;

		// Token: 0x040006BE RID: 1726
		private int _pagePercent;

		// Token: 0x040006BF RID: 1727
		private int _totalPercent;

		// Token: 0x040006C0 RID: 1728
		private string _fileName;

		// Token: 0x040006C1 RID: 1729
		private Stream _stream;

		// Token: 0x040006C2 RID: 1730
		private bool _offsetValid;

		// Token: 0x040006C3 RID: 1731
		private long _offset;

		// Token: 0x040006C4 RID: 1732
		private long _offsetCount;

		// Token: 0x040006C5 RID: 1733
		private bool _tileValid;

		// Token: 0x040006C6 RID: 1734
		private LeadRect _tile;

		// Token: 0x040006C7 RID: 1735
		private bool _cancel;

		// Token: 0x040006C8 RID: 1736
		private CodecsImageInfo _info;

		// Token: 0x040006C9 RID: 1737
		private CodecsLoadImageFlags _flags;

		// Token: 0x040006CA RID: 1738
		private int _row;

		// Token: 0x040006CB RID: 1739
		private int _lines;

		// Token: 0x040006CC RID: 1740
		private RasterNativeBuffer _buffer;
	}
}
