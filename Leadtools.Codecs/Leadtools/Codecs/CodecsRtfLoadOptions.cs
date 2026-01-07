using System;
using System.Collections.Generic;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading RTF files as raster images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///   <para>Rich Text Format (RTF) files have no physical width or height in pixels. You can use
	///       the <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" /> to control
	///       how the final document is rendered as a raster image. For more information, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRtfOptions" />.</example>
	// Token: 0x02000266 RID: 614
	public class CodecsRtfLoadOptions
	{
		// Token: 0x06000981 RID: 2433 RVA: 0x000246C0 File Offset: 0x00023AC0
		internal CodecsRtfLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x06000982 RID: 2434 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsRtfLoadOptions()
		{
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x0002461C File Offset: 0x00023A1C
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			RasterColor value = RasterColor.FromColorRef((uint)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 784L)));
			CodecsOptionsSerializer.WriteOption(dic, "Rtf.Load.BackColor", value);
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x0002465C File Offset: 0x00023A5C
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			RasterColor defaultValue = RasterColor.FromColorRef((uint)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 784L)));
			RasterColor rasterColor = CodecsOptionsSerializer.ReadOption(dic, "Rtf.Load.BackColor", defaultValue);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 784L) = (int)rasterColor.ColorRef;
		}

		/// <summary>Gets or sets the background color used when rendering RTF documents. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The background color used when rendering RTF documents. Default value is "white".</value>
		/// <remarks>
		///   <para>Background is the color used to fill the resulting image before rendering the RTF contents on top of it.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsRtfOptions" />.</example>
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000985 RID: 2437 RVA: 0x0001AE6C File Offset: 0x0001A26C
		// (set) Token: 0x06000986 RID: 2438 RVA: 0x0001AE9C File Offset: 0x0001A29C
		public unsafe RasterColor BackColor
		{
			get
			{
				return RasterColor.FromColorRef((uint)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 784L)));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 784L) = (int)value.ColorRef;
			}
		}

		// Token: 0x0400087B RID: 2171
		private CodecsOptions _owner;
	}
}
