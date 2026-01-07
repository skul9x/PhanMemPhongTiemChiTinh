using System;

namespace Leadtools.Codecs
{
	/// <summary>Provides information for the <see cref="E:Leadtools.Codecs.RasterCodecs.LoadPage">RasterCodecs.LoadPage</see> event. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <noremarks />
	/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadPage">RasterCodecs.LoadPage</see>.</example>
	// Token: 0x02000206 RID: 518
	public class CodecsPageEventArgs : EventArgs
	{
		// Token: 0x06000512 RID: 1298 RVA: 0x000160A8 File Offset: 0x000154A8
		internal CodecsPageEventArgs()
		{
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00005E64 File Offset: 0x00005264
		internal void Init(RasterImage image, int page, int pageCount, string fileName, CodecsPageEventState state)
		{
			this._image = image;
			this._page = page;
			this._pageCount = pageCount;
			this._fileName = fileName;
			this._state = state;
			this._command = CodecsPageEventCommand.Continue;
		}

		/// <summary>Gets the object being loaded from the image file page or the image that is being saved. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A <see cref="T:Leadtools.RasterImage" /> that specifies the object being loaded from the image file page or the image that
		///       is being saved.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadPage">RasterCodecs.LoadPage</see>.</example>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x00005DD8 File Offset: 0x000051D8
		public RasterImage Image
		{
			get
			{
				return this._image;
			}
		}

		/// <summary>Gets the page number of the image being loaded or saved. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The 1-based index page number of the image being loaded or saved.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadPage">RasterCodecs.LoadPage</see>.</example>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000515 RID: 1301 RVA: 0x00005DEC File Offset: 0x000051EC
		public int Page
		{
			get
			{
				return this._page;
			}
		}

		/// <summary>Gets the number of pages being loaded or saved. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The number of pages being loaded or saved.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadPage">RasterCodecs.LoadPage</see>.</example>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x00005E00 File Offset: 0x00005200
		public int PageCount
		{
			get
			{
				return this._pageCount;
			}
		}

		/// <summary>Gets the name of the file being loaded or saved. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The name of the file being loaded or saved.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadPage">RasterCodecs.LoadPage</see>.</example>
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x00005E14 File Offset: 0x00005214
		public string FileName
		{
			get
			{
				return this._fileName;
			}
		}

		/// <summary>Gets the state of the load or save process. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The state of the load or save process.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadPage">RasterCodecs.LoadPage</see>.</example>
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00005E28 File Offset: 0x00005228
		public CodecsPageEventState State
		{
			get
			{
				return this._state;
			}
		}

		/// <summary>Gets or sets a value indicating how the load or save process should continue. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>A value indicating how the load or save process should continue.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="E:Leadtools.Codecs.RasterCodecs.LoadPage">RasterCodecs.LoadPage</see>.</example>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x00005E3C File Offset: 0x0000523C
		// (set) Token: 0x0600051A RID: 1306 RVA: 0x00005E50 File Offset: 0x00005250
		public CodecsPageEventCommand Command
		{
			get
			{
				return this._command;
			}
			set
			{
				this._command = value;
			}
		}

		// Token: 0x040006F1 RID: 1777
		private RasterImage _image;

		// Token: 0x040006F2 RID: 1778
		private int _page;

		// Token: 0x040006F3 RID: 1779
		private int _pageCount;

		// Token: 0x040006F4 RID: 1780
		private string _fileName;

		// Token: 0x040006F5 RID: 1781
		private CodecsPageEventCommand _command;

		// Token: 0x040006F6 RID: 1782
		private CodecsPageEventState _state;
	}
}
