using System;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Contains information about the overlay image found in the file. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <remarks>
	///   <para>An <see cref="T:Leadtools.Codecs.CodecsOverlayData" /> object is populated and passed as data to the <see cref="T:Leadtools.Codecs.CodecsOverlayCallback" />
	///       parameter passed to the <see cref="M:Leadtools.Codecs.RasterCodecs.StartOverlay(Leadtools.Codecs.CodecsOverlayCallback,Leadtools.Codecs.CodecsOverlayCallbackMode)">RasterCodecs.StartOverlay</see> method. Some members of this
	///       class are for input some are for output as follows:</para>
	///   <para>
	///     <list type="table">
	///       <listheader>
	///         <term>Member</term>
	///         <description>Description</description>
	///       </listheader>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsOverlayData.FileName" />
	///         </term>
	///         <description>(Input) The name of the file containing the overlay image</description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsOverlayData.PageNumber" />
	///         </term>
	///         <description>(Input) Page number of the requested overlay image</description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsOverlayData.Info" />
	///         </term>
	///         <description>(Input) Determines whether overlay image info or actual image is needed</description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsOverlayData.InfoWidth" />
	///         </term>
	///         <description>(Output) Overlay image width in pixels (Ignore if <see cref="P:Leadtools.Codecs.CodecsOverlayData.Info" /> is false)</description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsOverlayData.InfoHeight" />
	///         </term>
	///         <description>(Output) Overlay image height in pixels (Ignore if <see cref="P:Leadtools.Codecs.CodecsOverlayData.Info" /> is false)</description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsOverlayData.InfoXResolution" />
	///         </term>
	///         <description>(Output) Overlay image horizontal resolution in pixels per inch (Ignore if <see cref="P:Leadtools.Codecs.CodecsOverlayData.Info" /> is false)</description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsOverlayData.InfoYResolution" />
	///         </term>
	///         <description>(Output) Overlay image vertical resolution in pixels per inch (Ignore if <see cref="P:Leadtools.Codecs.CodecsOverlayData.Info" /> is false)</description>
	///       </item>
	///       <item>
	///         <term>
	///           <see cref="P:Leadtools.Codecs.CodecsOverlayData.Image" />
	///         </term>
	///         <description>(Output) The <see cref="T:Leadtools.RasterImage" /> object containing the loaded overlay image (Only <see cref="P:Leadtools.Codecs.CodecsOverlayData.Info" /> is false)</description>
	///       </item>
	///     </list>
	///   </para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartOverlay(Leadtools.Codecs.CodecsOverlayCallback,Leadtools.Codecs.CodecsOverlayCallbackMode)">RasterCodecs.StartOverlay</see></example>
	// Token: 0x02000204 RID: 516
	public class CodecsOverlayData
	{
		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.Codecs.CodecsOverlayData" /> class. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartOverlay(Leadtools.Codecs.CodecsOverlayCallback,Leadtools.Codecs.CodecsOverlayCallbackMode)">RasterCodecs.StartOverlay</see></example>
		// Token: 0x060004FF RID: 1279 RVA: 0x0001BD48 File Offset: 0x0001B148
		public CodecsOverlayData()
		{
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00005D70 File Offset: 0x00005170
		internal CodecsOverlayData(string fileName, int pageNumber, [MarshalAs(UnmanagedType.U1)] bool info)
		{
			this._fileName = fileName;
			this._pageNumber = pageNumber;
			this._info = info;
		}

		/// <summary>Gets the name of the file containing the overlay image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The name of the file containing the overlay image.</value>
		/// <remarks>
		///       This property is input only.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartOverlay(Leadtools.Codecs.CodecsOverlayCallback,Leadtools.Codecs.CodecsOverlayCallbackMode)">RasterCodecs.StartOverlay</see></example>
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x00005C94 File Offset: 0x00005094
		public string FileName
		{
			get
			{
				return this._fileName;
			}
		}

		/// <summary>Gets the page number of the requested overlay image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The 1-based index of the page number of the requested overlay image.</value>
		/// <remarks>
		///       This property is input only.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartOverlay(Leadtools.Codecs.CodecsOverlayCallback,Leadtools.Codecs.CodecsOverlayCallbackMode)">RasterCodecs.StartOverlay</see></example>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x00005CA8 File Offset: 0x000050A8
		public int PageNumber
		{
			get
			{
				return this._pageNumber;
			}
		}

		/// <summary>Gets a value that determines whether overlay image info or actual image is needed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///   <list type="table">
		///     <listheader>
		///       <term>Value</term>
		///       <description>Description</description>
		///     </listheader>
		///     <item>
		///       <term>true</term>
		///       <description>
		///            Only the information about the overlay image is needed. You must now in fill in the 
		///            <see cref="P:Leadtools.Codecs.CodecsOverlayData.InfoWidth" />, <see cref="P:Leadtools.Codecs.CodecsOverlayData.InfoHeight" />, <see cref="P:Leadtools.Codecs.CodecsOverlayData.InfoXResolution" /> and <see cref="P:Leadtools.Codecs.CodecsOverlayData.InfoYResolution" />
		///            properties of this <see cref="T:Leadtools.Codecs.CodecsOverlayData" /> object.
		///            </description>
		///     </item>
		///     <item>
		///       <term>false</term>
		///       <description>
		///            The actual overlay image is needed. You must now load the overlay image into the <see cref="P:Leadtools.Codecs.CodecsOverlayData.Image" /> property of this
		///            <see cref="T:Leadtools.Codecs.CodecsOverlayData" /> object.
		///            </description>
		///     </item>
		///   </list>
		/// </value>
		/// <remarks>
		///       This property is input only.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartOverlay(Leadtools.Codecs.CodecsOverlayCallback,Leadtools.Codecs.CodecsOverlayCallbackMode)">RasterCodecs.StartOverlay</see></example>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000503 RID: 1283 RVA: 0x00005CBC File Offset: 0x000050BC
		public bool Info
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this._info;
			}
		}

		/// <summary>Gets or sets the overlay image width in pixels. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The overlay image width in pixels. If the <see cref="P:Leadtools.Codecs.CodecsOverlayData.Info" /> property of this <see cref="T:Leadtools.Codecs.CodecsOverlayData" />
		///       object is true, you need to set this property to the overlay image width, otherwise, ignore.</value>
		/// <remarks>
		///       This property is output.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartOverlay(Leadtools.Codecs.CodecsOverlayCallback,Leadtools.Codecs.CodecsOverlayCallbackMode)">RasterCodecs.StartOverlay</see></example>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x00005CD0 File Offset: 0x000050D0
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x00005CE4 File Offset: 0x000050E4
		public int InfoWidth
		{
			get
			{
				return this._infoWidth;
			}
			set
			{
				this._infoWidth = value;
			}
		}

		/// <summary>Gets or sets the overlay image height in pixels. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The overlay image height in pixels. If the <see cref="P:Leadtools.Codecs.CodecsOverlayData.Info" /> property of this <see cref="T:Leadtools.Codecs.CodecsOverlayData" />
		///       object is true, you need to set this property to the overlay image height, otherwise, ignore.</value>
		/// <remarks>
		///       This property is output.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartOverlay(Leadtools.Codecs.CodecsOverlayCallback,Leadtools.Codecs.CodecsOverlayCallbackMode)">RasterCodecs.StartOverlay</see></example>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x00005CF8 File Offset: 0x000050F8
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x00005D0C File Offset: 0x0000510C
		public int InfoHeight
		{
			get
			{
				return this._infoHeight;
			}
			set
			{
				this._infoHeight = value;
			}
		}

		/// <summary>Gets or sets the overlay image horizontal resolution in pixels per inch. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The overlay image horizontal resolution in pixels per inch. If the <see cref="P:Leadtools.Codecs.CodecsOverlayData.Info" /> property of this
		///       <see cref="T:Leadtools.Codecs.CodecsOverlayData" /> object is true, you need to set this property to the overlay image horizontal resolution,
		///       otherwise ignore.</value>
		/// <remarks>
		///       This property is output.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartOverlay(Leadtools.Codecs.CodecsOverlayCallback,Leadtools.Codecs.CodecsOverlayCallbackMode)">RasterCodecs.StartOverlay</see></example>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x00005D20 File Offset: 0x00005120
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x00005D34 File Offset: 0x00005134
		public int InfoXResolution
		{
			get
			{
				return this._infoXResolution;
			}
			set
			{
				this._infoXResolution = value;
			}
		}

		/// <summary>Gets or sets the overlay image vertical resolution in pixels per inch. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The overlay image vertical resolution in pixels per inch. If the <see cref="P:Leadtools.Codecs.CodecsOverlayData.Info" /> property of this
		///       <see cref="T:Leadtools.Codecs.CodecsOverlayData" /> object is true, you need to set this property to the overlay image vertical resolution,
		///       otherwise ignore.</value>
		/// <remarks>
		///       This property is output.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartOverlay(Leadtools.Codecs.CodecsOverlayCallback,Leadtools.Codecs.CodecsOverlayCallbackMode)">RasterCodecs.StartOverlay</see></example>
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x00005D48 File Offset: 0x00005148
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x00005D5C File Offset: 0x0000515C
		public int InfoYResolution
		{
			get
			{
				return this._infoYResolution;
			}
			set
			{
				this._infoYResolution = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:Leadtools.RasterImage" /> object containing the loaded overlay image. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The <see cref="T:Leadtools.RasterImage" /> object containing the loaded overlay image. If the <see cref="P:Leadtools.Codecs.CodecsOverlayData.Info" /> property of this
		///       <see cref="T:Leadtools.Codecs.CodecsOverlayData" /> objet is false, you need to load the overlay image into this property. Otherwise ignore.
		///       You do not need to call <see cref="M:Leadtools.RasterImage.Dispose" /> on this image. LEADTOOLS will dispose it for you once its done
		///       overlaying it on the image.
		///       </value>
		/// <remarks>
		///       This property is output.
		///       </remarks>
		/// <example>For an example, refer to <see cref="M:Leadtools.Codecs.RasterCodecs.StartOverlay(Leadtools.Codecs.CodecsOverlayCallback,Leadtools.Codecs.CodecsOverlayCallbackMode)">RasterCodecs.StartOverlay</see></example>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x00005D98 File Offset: 0x00005198
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x00005DAC File Offset: 0x000051AC
		public RasterImage Image
		{
			get
			{
				return this._image;
			}
			set
			{
				if (value != null)
				{
					bool info = this._info;
					if (info)
					{
						throw new InvalidOperationException("Cannot set the image on info mode");
					}
				}
				this._image = value;
			}
		}

		// Token: 0x040006E9 RID: 1769
		private string _fileName;

		// Token: 0x040006EA RID: 1770
		private int _pageNumber;

		// Token: 0x040006EB RID: 1771
		private bool _info;

		// Token: 0x040006EC RID: 1772
		private int _infoWidth;

		// Token: 0x040006ED RID: 1773
		private int _infoHeight;

		// Token: 0x040006EE RID: 1774
		private int _infoXResolution;

		// Token: 0x040006EF RID: 1775
		private int _infoYResolution;

		// Token: 0x040006F0 RID: 1776
		private RasterImage _image;
	}
}
