using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Codecs
{
	/// <summary>Provides options specifically for loading TEXT files as raster images. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
	/// <remarks>
	///   <para>Text files have no physical width or height in pixels. You can use
	///       the <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentOptions" /> to control
	///       how the final document is rendered as a raster image. For more information, refer to <see cref="T:Leadtools.Codecs.CodecsRasterizeDocumentLoadOptions" />.</para>
	/// </remarks>
	/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTxtOptions" />.</example>
	// Token: 0x0200026D RID: 621
	public class CodecsTxtLoadOptions
	{
		// Token: 0x060009CC RID: 2508 RVA: 0x0002585C File Offset: 0x00024C5C
		internal CodecsTxtLoadOptions(CodecsOptions owner)
		{
			this._owner = owner;
		}

		// Token: 0x060009CD RID: 2509 RVA: 0x0001BD48 File Offset: 0x0001B148
		private CodecsTxtLoadOptions()
		{
		}

		// Token: 0x060009CE RID: 2510 RVA: 0x00025250 File Offset: 0x00024650
		internal unsafe void WriteXml(Dictionary<string, string> dic)
		{
			bool value = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 792L) != 0;
			CodecsOptionsSerializer.WriteOption(dic, "Txt.Load.Enabled", value);
			RasterColor value2 = RasterColor.FromColorRef((uint)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 796L)));
			CodecsOptionsSerializer.WriteOption(dic, "Txt.Load.FontColor", value2);
			RasterColor value3 = RasterColor.FromColorRef((uint)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 800L)));
			CodecsOptionsSerializer.WriteOption(dic, "Txt.Load.Highlight", value3);
			CodecsOptionsSerializer.WriteOption(dic, "Txt.Load.FontSize", *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 804L));
			string value4 = new string(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / 2L + 808L);
			CodecsOptionsSerializer.WriteOption(dic, "Txt.Load.FaceName", value4);
			bool value5 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 872L) != 0;
			CodecsOptionsSerializer.WriteOption(dic, "Txt.Load.Bold", value5);
			bool value6 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 876L) != 0;
			CodecsOptionsSerializer.WriteOption(dic, "Txt.Load.Italic", value6);
			bool value7 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 880L) != 0;
			CodecsOptionsSerializer.WriteOption(dic, "Txt.Load.Underline", value7);
			bool value8 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 884L) != 0;
			CodecsOptionsSerializer.WriteOption(dic, "Txt.Load.Strikethrough", value8);
			bool value9 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 888L) != 0;
			CodecsOptionsSerializer.WriteOption(dic, "Txt.Load.UseSystemLocale", value9);
			RasterColor value10 = RasterColor.FromColorRef((uint)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 892L)));
			CodecsOptionsSerializer.WriteOption(dic, "Txt.Load.BackColor", value10);
		}

		// Token: 0x060009CF RID: 2511 RVA: 0x0002547C File Offset: 0x0002487C
		internal unsafe void ReadXml(Dictionary<string, string> dic)
		{
			bool defaultValue = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 792L) != 0;
			int num = CodecsOptionsSerializer.ReadOption(dic, "Txt.Load.Enabled", defaultValue) ? 1 : 0;
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 792L) = num;
			RasterColor defaultValue2 = RasterColor.FromColorRef((uint)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 796L)));
			RasterColor rasterColor = CodecsOptionsSerializer.ReadOption(dic, "Txt.Load.FontColor", defaultValue2);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 796L) = (int)rasterColor.ColorRef;
			RasterColor defaultValue3 = RasterColor.FromColorRef((uint)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 800L)));
			RasterColor rasterColor2 = CodecsOptionsSerializer.ReadOption(dic, "Txt.Load.Highlight", defaultValue3);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 800L) = (int)rasterColor2.ColorRef;
			int defaultValue4 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 804L);
			int num2 = CodecsOptionsSerializer.ReadOption(dic, "Txt.Load.FontSize", defaultValue4);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 804L) = num2;
			string defaultValue5 = new string(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / 2L + 808L);
			Tools.CopyString(CodecsOptionsSerializer.ReadOption(dic, "Txt.Load.FaceName", defaultValue5), *(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / 2L + 808L, 32UL);
			bool defaultValue6 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 872L) != 0;
			int num3 = CodecsOptionsSerializer.ReadOption(dic, "Txt.Load.Bold", defaultValue6) ? 1 : 0;
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 872L) = num3;
			bool defaultValue7 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 876L) != 0;
			int num4 = CodecsOptionsSerializer.ReadOption(dic, "Txt.Load.Italic", defaultValue7) ? 1 : 0;
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 876L) = num4;
			bool defaultValue8 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 880L) != 0;
			int num5 = CodecsOptionsSerializer.ReadOption(dic, "Txt.Load.Underline", defaultValue8) ? 1 : 0;
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 880L) = num5;
			bool defaultValue9 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 884L) != 0;
			int num6 = CodecsOptionsSerializer.ReadOption(dic, "Txt.Load.Strikethrough", defaultValue9) ? 1 : 0;
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 884L) = num6;
			bool defaultValue10 = *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 888L) != 0;
			int num7 = CodecsOptionsSerializer.ReadOption(dic, "Txt.Load.UseSystemLocale", defaultValue10) ? 1 : 0;
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 888L) = num7;
			RasterColor defaultValue11 = RasterColor.FromColorRef((uint)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 892L)));
			RasterColor rasterColor3 = CodecsOptionsSerializer.ReadOption(dic, "Txt.Load.BackColor", defaultValue11);
			*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 892L) = (int)rasterColor3.ColorRef;
		}

		/// <summary>Enables or disables the LEADTOOLS Txt codec. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> to enable the LEADTOOLS Txt codecs (Leadtools.Codecs.Txt.dll), <strong>false</strong> to disable it. Default is <strong>false</strong>.</value>
		/// <remarks>
		///   <para>When this property is set to false, LEADTOOLS will not attempt to load TEXT files and rasterize them and the Leadtools.Codecs.Txt codecs
		///       will not be used.</para>
		///   <para>Enabling the TEXT code will generally hender performance when the <see cref="T:Leadtools.Codecs.RasterCodecs" /> object is attempting to load a file on disk
		///       with a wrong or missing a file header.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTxtOptions" />.</example>
		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x0001B79C File Offset: 0x0001AB9C
		// (set) Token: 0x060009D1 RID: 2513 RVA: 0x0001B7D0 File Offset: 0x0001ABD0
		public unsafe bool Enabled
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 792L) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int num = value ? 1 : 0;
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 792L) = num;
			}
		}

		/// <summary>Gets or sets the text font color. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The text font color.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTxtOptions" />.</example>
		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x0001B808 File Offset: 0x0001AC08
		// (set) Token: 0x060009D3 RID: 2515 RVA: 0x0001B838 File Offset: 0x0001AC38
		public unsafe RasterColor FontColor
		{
			get
			{
				return RasterColor.FromColorRef((uint)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 796L)));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 796L) = (int)value.ColorRef;
			}
		}

		/// <summary>Gets or sets the text highlight color. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The text highlight color.</value>
		/// <remarks>
		///   <para>Highlight is the color used as background for the text paragraphs found in the file. If you do not want to show the highlight
		///       color, set its value to the same as <see cref="P:Leadtools.Codecs.CodecsTxtLoadOptions.FontColor" /> or <see cref="P:Leadtools.Codecs.CodecsTxtLoadOptions.BackColor" />.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTxtOptions" />.</example>
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x0001B86C File Offset: 0x0001AC6C
		// (set) Token: 0x060009D5 RID: 2517 RVA: 0x0001B89C File Offset: 0x0001AC9C
		public unsafe RasterColor Highlight
		{
			get
			{
				return RasterColor.FromColorRef((uint)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 800L)));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 800L) = (int)value.ColorRef;
			}
		}

		/// <summary>Gets or sets the text font size in points. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The text font size in points.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTxtOptions" />.</example>
		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x0001B8D0 File Offset: 0x0001ACD0
		// (set) Token: 0x060009D7 RID: 2519 RVA: 0x0001B8FC File Offset: 0x0001ACFC
		public unsafe int FontSize
		{
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 804L);
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 804L) = value;
			}
		}

		/// <summary>Gets or sets the text font face name. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The text font face name.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTxtOptions" />.</example>
		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x0001B928 File Offset: 0x0001AD28
		// (set) Token: 0x060009D9 RID: 2521 RVA: 0x0001B954 File Offset: 0x0001AD54
		public unsafe string FaceName
		{
			get
			{
				return new string(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / 2L + 808L);
			}
			set
			{
				Tools.CopyString(value, *(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) / 2L + 808L, 32UL);
			}
		}

		/// <summary>Indicates whether or not the text font should be bold. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to use bold font for the text, false to use normal font.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTxtOptions" />.</example>
		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060009DA RID: 2522 RVA: 0x0001B984 File Offset: 0x0001AD84
		// (set) Token: 0x060009DB RID: 2523 RVA: 0x0001B9B8 File Offset: 0x0001ADB8
		public unsafe bool Bold
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 872L) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int num = value ? 1 : 0;
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 872L) = num;
			}
		}

		/// <summary>Indicates whether or not the text font should be italic. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to use italic font for the text, false to use normal font.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTxtOptions" />.</example>
		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060009DC RID: 2524 RVA: 0x0001B9F0 File Offset: 0x0001ADF0
		// (set) Token: 0x060009DD RID: 2525 RVA: 0x0001BA24 File Offset: 0x0001AE24
		public unsafe bool Italic
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 876L) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int num = value ? 1 : 0;
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 876L) = num;
			}
		}

		/// <summary>Indicates whether or not the text font should be underlined. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to use underlinded font for the text, false to use normal font.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTxtOptions" />.</example>
		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060009DE RID: 2526 RVA: 0x0001BA5C File Offset: 0x0001AE5C
		// (set) Token: 0x060009DF RID: 2527 RVA: 0x0001BA90 File Offset: 0x0001AE90
		public unsafe bool Underline
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 880L) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int num = value ? 1 : 0;
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 880L) = num;
			}
		}

		/// <summary>Indicates whether or not the text font should use strikethrough style. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>true to use strikethrough font for the text, false to use normal font.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTxtOptions" />.</example>
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060009E0 RID: 2528 RVA: 0x0001BAC8 File Offset: 0x0001AEC8
		// (set) Token: 0x060009E1 RID: 2529 RVA: 0x0001BAFC File Offset: 0x0001AEFC
		public unsafe bool Strikethrough
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 884L) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int num = value ? 1 : 0;
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 884L) = num;
			}
		}

		/// <summary>Indicates whether to use the current Windows locale (code page) when rendering text files. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>
		///   <strong>true</strong> to use the current Windows locale (code page) when rendering text files, otherwise; <strong>false</strong>.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTxtOptions" />.</example>
		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060009E2 RID: 2530 RVA: 0x0001BB34 File Offset: 0x0001AF34
		// (set) Token: 0x060009E3 RID: 2531 RVA: 0x0001BB68 File Offset: 0x0001AF68
		public unsafe bool UseSystemLocale
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return *(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 888L) != 0;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				int num = value ? 1 : 0;
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 888L) = num;
			}
		}

		/// <summary>Gets or sets the text background color. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a></summary>
		/// <value>The text background color.</value>
		/// <remarks>
		///   <para>Background is the color used to fill the resulting image before rendering the text on top of it.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.Codecs.CodecsTxtOptions" />.</example>
		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060009E4 RID: 2532 RVA: 0x0001BBA0 File Offset: 0x0001AFA0
		// (set) Token: 0x060009E5 RID: 2533 RVA: 0x0001BBD0 File Offset: 0x0001AFD0
		public unsafe RasterColor BackColor
		{
			get
			{
				return RasterColor.FromColorRef((uint)(*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 892L)));
			}
			set
			{
				*(*(long*)(this._owner.ThreadData + 152L / (long)sizeof(_THREADDATA)) + 892L) = (int)value.ColorRef;
			}
		}

		// Token: 0x04000886 RID: 2182
		private CodecsOptions _owner;
	}
}
