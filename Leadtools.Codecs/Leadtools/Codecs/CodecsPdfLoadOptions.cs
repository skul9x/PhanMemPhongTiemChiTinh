using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading PDF, PS and EPS file options. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
	/// <remarks>
	///   <para>LEADTOOLS uses the same <strong>Leadtools.Pdf.dll</strong> assembly to load Adobe Portable Document Format (PDF), PostScript (PS)
	///       and Encapsulated PostScript (EPS) files.</para>
	///   <para>PDF, PS and EPS files have no physical width or height in pixels. You can use
	///       the <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentOptions" /> to control
	///       how the final document is rendered as a raster image. For more information, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
	///   <para>To obtain extra information of a raster PDF file saved with <see cref="T:Leadtools.Codecs.RasterCodecs" />, refer to <see cref="T:Leadtools.Codecs.CodecsRasterPdfInfo" />.</para>
	/// </remarks>
	/// <seealso cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />
	/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
	/// <keywords>PDFv14|PDFv15|PDFA|PDF/A|PDF v1.4|PDF v1.5|PDF v1.6</keywords>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
	// Token: 0x0200025B RID: 603
	public class CodecsPdfLoadOptions
	{
		// Token: 0x06000909 RID: 2313 RVA: 0x00022900 File Offset: 0x00021D00
		internal CodecsPdfLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x0600090A RID: 2314 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsPdfLoadOptions()
		{
		}

		// Token: 0x0600090B RID: 2315 RVA: 0x0002223C File Offset: 0x0002163C
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			bool value = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 52L) != 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Load.UseLibFonts", value);
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Load.DisplayDepth", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 56L));
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Load.TextAlpha", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 60L));
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Load.GraphicsAlpha", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 64L));
			string value2 = Tools.CopyString(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(sbyte) + 68L, 64UL);
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Load.Password", value2);
			int num = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 1) == 1) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Load.DisableCropping", (byte)num != 0);
			int num2 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 16) == 16) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Load.DisableCieColors", (byte)num2 != 0);
			int num3 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 256) == 256) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Load.EnableInterpolate", (byte)num3 != 0);
			int num4 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 4096) == 4096) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Load.UsePdfEngine", (byte)num4 != 0);
			int num5 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 65536) == 65536) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Load.HideNoApAnnotations", (byte)num5 != 0);
			int num6 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 1048576) == 1048576) ? 1 : 0;
			CodecsOptionsSerializer.WriteOption(dic, "Pdf.Load.HideAllAnnotations", (byte)num6 != 0);
		}

		// Token: 0x0600090C RID: 2316 RVA: 0x00022468 File Offset: 0x00021868
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			bool defaultValue = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 52L) != 0;
			int num = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Load.UseLibFonts", defaultValue) ? 1 : 0;
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 52L) = num;
			int defaultValue2 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 56L);
			this.DisplayDepth = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Load.DisplayDepth", defaultValue2);
			int defaultValue3 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 60L);
			this.TextAlpha = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Load.TextAlpha", defaultValue3);
			int defaultValue4 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 64L);
			this.GraphicsAlpha = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Load.GraphicsAlpha", defaultValue4);
			string defaultValue5 = Tools.CopyString(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(sbyte) + 68L, 64UL);
			Tools.CopyString(CodecsOptionsSerializer.ReadOption(dic, "Pdf.Load.Password", defaultValue5), *(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(sbyte) + 68L, 64UL);
			int num2 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 1) == 1) ? 1 : 0;
			bool flag = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Load.DisableCropping", (byte)num2 != 0);
			CodecsOptions owner = this._owner;
			uint num3 = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L));
			if (flag)
			{
				num3 |= 1U;
			}
			else
			{
				num3 &= 4294967294U;
			}
			*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) = (int)num3;
			int num4 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 16) == 16) ? 1 : 0;
			bool flag2 = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Load.DisableCieColors", (byte)num4 != 0);
			CodecsOptions owner2 = this._owner;
			uint num5 = (uint)(*(*(long*)(owner2.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L));
			if (flag2)
			{
				num5 |= 16U;
			}
			else
			{
				num5 &= 4294967279U;
			}
			*(*(long*)(owner2.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) = (int)num5;
			int num6 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 256) == 256) ? 1 : 0;
			bool flag3 = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Load.EnableInterpolate", (byte)num6 != 0);
			CodecsOptions owner3 = this._owner;
			uint num7 = (uint)(*(*(long*)(owner3.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L));
			if (flag3)
			{
				num7 |= 256U;
			}
			else
			{
				num7 &= 4294967039U;
			}
			*(*(long*)(owner3.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) = (int)num7;
			int num8 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 4096) == 4096) ? 1 : 0;
			bool flag4 = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Load.UsePdfEngine", (byte)num8 != 0);
			CodecsOptions owner4 = this._owner;
			uint num9 = (uint)(*(*(long*)(owner4.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L));
			if (flag4)
			{
				num9 |= 4096U;
			}
			else
			{
				num9 &= 4294963199U;
			}
			*(*(long*)(owner4.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) = (int)num9;
			int num10 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 65536) == 65536) ? 1 : 0;
			bool flag5 = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Load.HideNoApAnnotations", (byte)num10 != 0);
			CodecsOptions owner5 = this._owner;
			uint num11 = (uint)(*(*(long*)(owner5.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L));
			if (flag5)
			{
				num11 |= 65536U;
			}
			else
			{
				num11 &= 4294901759U;
			}
			*(*(long*)(owner5.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) = (int)num11;
			int num12 = ((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 1048576) == 1048576) ? 1 : 0;
			bool flag6 = CodecsOptionsSerializer.ReadOption(dic, "Pdf.Load.HideAllAnnotations", (byte)num12 != 0);
			CodecsOptions owner6 = this._owner;
			uint num13 = (uint)(*(*(long*)(owner6.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L));
			if (flag6)
			{
				num13 |= 1048576U;
			}
			else
			{
				num13 &= 4293918719U;
			}
			*(*(long*)(owner6.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) = (int)num13;
		}

		/// <summary>Gets a value that indicate whether to use the library installed fonts. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> to use the library installed fonts, <strong>false</strong> to use the system fonts. Default value is <strong>true</strong>.</value>
		/// <remarks>
		///   <para>The value of this property is used only when <strong>Leadtools.PdfEngine.dll</strong> is used by the application. For more information,
		///       refer to <see cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</see>.</para>
		///   <para>This option affect pdf format when <see cref="P:Leadtools.Codecs.CodecsPdfLoadOptions.UsePdfEngine">UsePdfEngine</see> is set to true to use Leadtools.PdfEngine.dll, it still affects Postscript format.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x00019D08 File Offset: 0x00019108
		// (set) Token: 0x0600090E RID: 2318 RVA: 0x00019D3C File Offset: 0x0001913C
		public unsafe bool UseLibFonts
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 52L) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int num = value ? 1 : 0;
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 52L) = num;
			}
		}

		/// <summary>Gets or sets the resulting raster image pixel depth. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The resulting raster image pixel depth, valid values are 0, 1, 4, 8, or 24. The default value is 0 for auto-detect.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <remarks>
		///   <para>Possible values are:
		///         <list type="table"><listheader><term>Value</term><description>Description</description></listheader><item><term>0</term><description>Auto-detect. The result image will have the same bits per pixel as the requested page in the source PDF file. Internally, the
		///       toolkit will use the bits per pixel value of the first image item found on the page. If the page does not have any image items, the result will be
		///       24 bits per pixel. Use this value only when the source file is a raster PDF.</description></item><item><term>1</term><description>1 bit per pixel in the resultant image.</description></item><item><term>4</term><description>4 bit per pixel in the resultant image.</description></item><item><term>8</term><description>8 bit per pixel in the resultant image.</description></item><item><term>24</term><description>24 bit per pixel in the resultant image.</description></item></list></para>
		///   <para>Refer to <see cref="T:Leadtools.Codecs.CodecsRasterPdfInfo" /> for information on how to use
		///       <see cref="M:Leadtools.Codecs.RasterCodecs.GetRasterPdfInfo(System.String,System.Int32)">RasterCodecs.GetRasterPdfInfo</see> to obtain this value from a PDF file saved with <see cref="T:Leadtools.Codecs.RasterCodecs" />.</para>
		///   <para>This option affect pdf format when <see cref="P:Leadtools.Codecs.CodecsPdfLoadOptions.UsePdfEngine">UsePdfEngine</see> is set to true to use Leadtools.PdfEngine.dll, it still affects Postscript format.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x00019D70 File Offset: 0x00019170
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x0002291C File Offset: 0x00021D1C
		public unsafe int DisplayDepth
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 56L);
			}
			set
			{
				if (value != 0 && value != 1 && value != 4 && value != 8 && value != 24)
				{
					throw new ArgumentOutOfRangeException("DisplayDepth", "Must be 0, 1, 4, 8, or 24");
				}
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 56L) = value;
			}
		}

		/// <summary>Gets or sets a value that indicate the type of font anti-aliasing to use. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <para>The type of anti-aliasing to use. Default value is 1.</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>1</term>
		///         <description>Do not use font anti-aliasing.</description>
		///       </item>
		///       <item>
		///         <term>2</term>
		///         <description>Use 2-bit font anti-aliasing.</description>
		///       </item>
		///       <item>
		///         <term>4</term>
		///         <description>Use 4-bit font anti-aliasing.</description>
		///       </item>
		///     </list>
		///   </para>
		/// </value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <remarks>
		///   <para>The value of this property is used only when <strong>Leadtools.PdfEngine.dll</strong> is used by the application. For more information,
		///       refer to <see cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</see>.</para>
		///   <para>Aliasing is the effect on all pixel devices where diagonal and curved lines have a zigzag appearance. As pixels get larger, this effect becomes more noticeable.
		///       Anti-aliasing refers to methods designed to decrease or eliminate this effect. This is done by shading the pixels along the borders of the affected lines.</para>
		///   <para>This option affect pdf format when <see cref="P:Leadtools.Codecs.CodecsPdfLoadOptions.UsePdfEngine">UsePdfEngine</see> is set to true to use Leadtools.PdfEngine.dll, it still affects Postscript format.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x00019D98 File Offset: 0x00019198
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x0002296C File Offset: 0x00021D6C
		public unsafe int TextAlpha
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 60L);
			}
			set
			{
				if (value != 1 && value != 2 && value != 4)
				{
					throw new ArgumentOutOfRangeException("TextAlpha", "Must be 1, 2, 4");
				}
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 60L) = value;
			}
		}

		/// <summary>Gets or sets a value that indicate the type of graphics anti-aliasing to use. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <para>The type of anti-aliasing to use. Default value is 1.</para>
		///   <para>
		///     <list type="table">
		///       <listheader>
		///         <term>Value</term>
		///         <description>Meaning</description>
		///       </listheader>
		///       <item>
		///         <term>1</term>
		///         <description>Do not use graphics anti-aliasing.</description>
		///       </item>
		///       <item>
		///         <term>2</term>
		///         <description>Use 2-bit graphics anti-aliasing.</description>
		///       </item>
		///       <item>
		///         <term>4</term>
		///         <description>Use 4-bit graphics anti-aliasing.</description>
		///       </item>
		///     </list>
		///   </para>
		/// </value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <remarks>
		///   <para>The value of this property is used only when <strong>Leadtools.PdfEngine.dll</strong> is used by the application. For more information,
		///       refer to <see cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</see>.</para>
		///   <para>Aliasing is the effect on all pixel devices where diagonal and curved lines have a zigzag appearance. As pixels get larger, this effect becomes more noticeable.
		///       Anti-aliasing refers to methods designed to decrease or eliminate this effect. This is done by shading the pixels along the borders of the affected lines.</para>
		///   <para>This option affect pdf format when <see cref="P:Leadtools.Codecs.CodecsPdfLoadOptions.UsePdfEngine">UsePdfEngine</see> is set to true to use Leadtools.PdfEngine.dll, it still affects Postscript format.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x00019DC0 File Offset: 0x000191C0
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x000229B4 File Offset: 0x00021DB4
		public unsafe int GraphicsAlpha
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 64L);
			}
			set
			{
				if (value != 1 && value != 2 && value != 4)
				{
					throw new ArgumentOutOfRangeException("GraphicsAlpha", "Must be 1, 2, 4");
				}
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 64L) = value;
			}
		}

		/// <summary>Gets or sets the password to use when loading encrypted files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The password to use when loading encrypted files. Default value is an empty string.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <remarks>
		///   <para>Use an empty string a null reference (Nothing in Visual Basic) to disable the use of a password.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x00019DE8 File Offset: 0x000191E8
		// (set) Token: 0x06000916 RID: 2326 RVA: 0x00019E14 File Offset: 0x00019214
		public unsafe string Password
		{
			get
			{
				return Tools.CopyString(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(sbyte) + 68L, 64UL);
			}
			set
			{
				Tools.CopyString(value, *(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / (long)sizeof(sbyte) + 68L, 64UL);
			}
		}

		/// <summary>Gets a value that indicate whether to crop of PostScript (PS) and Encapsulated PostScript (EPS) files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> to disable cropping of PostScript (PS) and Encapsulated PostScript (EPS) files, <strong>false</strong> otherwise.
		///       Default value is <strong>false</strong>.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <remarks>
		///   <para>The PDF codecs is also used to load PostScript (PS) and Encapsulated PostScript (EPS) files. Use this option to enable/disable cropping the result raster
		///       image size to the dimensions of the actual drawing inside the PostScript file. This option is not used when loading PDF files.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x00019E44 File Offset: 0x00019244
		// (set) Token: 0x06000918 RID: 2328 RVA: 0x00019E78 File Offset: 0x00019278
		public unsafe bool DisableCropping
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 1) == 1) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L));
				if (value)
				{
					num |= 1U;
				}
				else
				{
					num &= 4294967294U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) = (int)num;
			}
		}

		/// <summary>Gets or sets a value that indicate whether CIE colors are disabled when loading PDF<a href="#PDF">*</a>, PS or EPS files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> to disable the use of CIE colors, <strong>false</strong> otherwise.
		///       Default value is <strong>false</strong>.</value>
		/// <remarks>
		///   <para>The value of this property is used only when <strong>Leadtools.PdfEngine.dll</strong> is used by the application. For more information,
		///       refer to <see cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</see>.</para>
		///   <para>Disabling the use of CIE colors will result in faster loading. This options is used when loading both PDF, PostScript (PS)
		///       and Encapsulated PostScript (EPS) files.</para>
		///   <a id="PDF">
		///   </a>
		///   <para>
		///   </para>
		///   <para>* This option affect pdf format when <see cref="P:Leadtools.Codecs.CodecsPdfLoadOptions.UsePdfEngine">UsePdfEngine</see> is set to true to use Leadtools.PdfEngine.dll, it still affects Postscript format.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x00019ED0 File Offset: 0x000192D0
		// (set) Token: 0x0600091A RID: 2330 RVA: 0x00019F04 File Offset: 0x00019304
		public unsafe bool DisableCieColors
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 16) == 16) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L));
				if (value)
				{
					num |= 16U;
				}
				else
				{
					num &= 4294967279U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) = (int)num;
			}
		}

		/// <summary>Gets or sets a value that indicate whether to use interpolation when loading PDF<a href="#PDF">*</a>, PS or EPS files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> to use interpolation when loading PDF, PS or EPS files, <strong>false</strong> otherwise.
		///       Default value is <strong>false</strong>.</value>
		/// <remarks>
		///   <para>The value of this property is used only when <strong>Leadtools.PdfEngine.dll</strong> is used by the application. For more information,
		///       refer to <see cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</see>.</para>
		///   <para>Enablabling the use of interpolation will result in slower loading but produces higher quality images. This options is used when loading both PDF, PostScript (PS)
		///       and Encapsulated PostScript (EPS) files.</para>
		///   <a id="PDF">
		///   </a>
		///   <para>
		///   </para>
		///   <para>* This option affect pdf format when <see cref="P:Leadtools.Codecs.CodecsPdfLoadOptions.UsePdfEngine">UsePdfEngine</see> is set to true to use Leadtools.PdfEngine.dll, it still affects Postscript format.</para>
		/// </remarks>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsPdfOptions" />.</example>
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x00019F5C File Offset: 0x0001935C
		// (set) Token: 0x0600091C RID: 2332 RVA: 0x00019F98 File Offset: 0x00019398
		public unsafe bool EnableInterpolate
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 256) == 256) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L));
				if (value)
				{
					num |= 256U;
				}
				else
				{
					num &= 4294967039U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) = (int)num;
			}
		}

		/// <summary>Gets or sets a value to force using the LEADTOOLS PDF Engine (<strong>Leadtools.PdfEngine.dll</strong>) when loading PDF files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> to force using the LEADTOOLS PDF Engine (<strong>Leadtools.PdfEngine.dll</strong>) when loading PDF files,
		///       otherwise; <strong>false</strong>. Default value is <strong>false</strong>.</value>
		/// <seealso cref="T:L.Topics.ImplementingPDFPluginFeatures">Implementing PDF Plug in Features</seealso>
		/// <remarks>
		///   <para>To load or save PDF documents to/from a raster image in LEADTOOLS, you use the <strong>Leadtools.Pdf.dll</strong> assembly. This is the file
		///       filter for the PDF format (as well as Postscript and Enhanced Postscript). Use this assembly as any other file filter in LEADTOOLS, such as
		///       Leadtools.Codecs.Bmp.dll for BMP support and Leadtools.Codecs.Tif.dll for TIF support.</para>
		///   <para>In addition to <strong>Leadtools.Pdf.dll</strong>, the <strong>Leadtools.PdfEngine.dll</strong> assembly is required in the following
		///       situations:</para>
		///   <list type="bullet">
		///     <item>
		///       <description>
		///         <para>When loading Postscript (PS) or Enhanced Postscript (EPS) files. This is always needed regardless of the value of the
		///       <strong>UsePdfEngine</strong> option described below.</para>
		///       </description>
		///     </item>
		///     <item>
		///       <description>
		///         <para>When using the <strong>LEADTOOLS DocumentReaders</strong> to read the objects of a PDF file (using the
		///       <strong>Leadtools.DocumentReaders.dll</strong> and <strong>Leadtools.DocumentReaders.Pdf.dll</strong> assemblies). Again,
		///       <strong>Leadtools.PdfEngine.dll</strong> is required regardless of the value of the <strong>UsePdfEngine</strong> option described below.</para>
		///       </description>
		///     </item>
		///     <item>
		///       <description>
		///         <para>When the value of <see cref="P:Leadtools.Codecs.CodecsPdfLoadOptions.UsePdfEngine">CodecsPdfLoadOptions.UsePdfEngine</see> is set to <strong>true</strong> (the
		///       default value is <strong>false</strong>). When this option is used, then LEADTOOLS will use both <strong>Leadtools.Pdf.dll</strong> and
		///       <strong>Leadtools.PdfEngine.dll</strong> when loading PDF files. This is provided for legacy support.</para>
		///       </description>
		///     </item>
		///   </list>
		///   <para>
		///     <strong>Leadtools.PdfEngine.dll</strong> contains many resources such as tables and fonts required to render a PDF image (if one of the
		///       options above is satisfied and also always for PS and EPS files). This DLL is not referenced in a direct way by the file filter; instead it is
		///       loaded dynamically and out of a process if needed. You must ensure that this DLL is present on the machine. By default, it is required to have
		///       this DLL in the same directory where the file filter is located. However, to share many instances of the
		///       <strong>Leadtools.PdfEngine.dll</strong> assembly between many applications, use the <see cref="P:Leadtools.Codecs.CodecsPdfOptions.InitialPath">CodecsPdfOptions.InitialPath</see>
		///       property.</para>
		///   <para>Note that if the application does not required PDF Engine, for example, the application is only loading and saving PDF files as raster images.
		///       Then, <strong>Leadtools.PdfEngine.dll</strong> is not required to be present on the machine. <strong>Leadtools.Pdf.dll</strong> is always
		///       required regardless. <strong>Leadtools.PdfEngine.dll</strong> is used out of process and may slow down loading PDF documents. It is
		///       recommended that you load PDF files with the <see cref="P:Leadtools.Codecs.CodecsPdfLoadOptions.UsePdfEngine" /> set to <strong>false</strong> (the default value) for maximum
		///       performance.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x0600091D RID: 2333 RVA: 0x00019FF8 File Offset: 0x000193F8
		// (set) Token: 0x0600091E RID: 2334 RVA: 0x0001A034 File Offset: 0x00019434
		public unsafe bool UsePdfEngine
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 4096) == 4096) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L));
				if (value)
				{
					num |= 4096U;
				}
				else
				{
					num &= 4294963199U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) = (int)num;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600091F RID: 2335 RVA: 0x0001A094 File Offset: 0x00019494
		// (set) Token: 0x06000920 RID: 2336 RVA: 0x0001A0D0 File Offset: 0x000194D0
		public unsafe bool HideNoApAnnotations
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 65536) == 65536) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L));
				if (value)
				{
					num |= 65536U;
				}
				else
				{
					num &= 4294901759U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) = (int)num;
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x06000921 RID: 2337 RVA: 0x0001A130 File Offset: 0x00019530
		// (set) Token: 0x06000922 RID: 2338 RVA: 0x0001A16C File Offset: 0x0001956C
		public unsafe bool HideAllAnnotations
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return (((*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) & 1048576) == 1048576) ? 1 : 0) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				CodecsOptions owner = this._owner;
				uint num = (uint)(*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L));
				if (value)
				{
					num |= 1048576U;
				}
				else
				{
					num &= 4293918719U;
				}
				*(*(long*)(owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 132L) = (int)num;
			}
		}

		// Token: 0x04000869 RID: 2153
		private CodecsOptions _owner;
	}
}
