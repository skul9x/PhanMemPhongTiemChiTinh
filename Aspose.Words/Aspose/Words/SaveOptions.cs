using System;
using System.Runtime.CompilerServices;
using System.Text;
using Aspose.Words.NS013;

namespace Aspose.Words
{
	// Token: 0x02000656 RID: 1622
	public class SaveOptions
	{
		// Token: 0x06003E27 RID: 15911 RVA: 0x00144848 File Offset: 0x00142A48
		internal SaveOptions()
		{
		}

		// Token: 0x06003E28 RID: 15912 RVA: 0x00144928 File Offset: 0x00142B28
		internal SaveOptions m0000f3()
		{
			return (SaveOptions)base.MemberwiseClone();
		}

		// Token: 0x06003E29 RID: 15913 RVA: 0x00144938 File Offset: 0x00142B38
		internal void m000c53()
		{
			this.ExportPrettyFormat = true;
			this.p000333 = false;
			this.p000334 = false;
			this.HtmlExportXhtmlTransitional = true;
		}

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06003E2A RID: 15914 RVA: 0x00144958 File Offset: 0x00142B58
		// (set) Token: 0x06003E2B RID: 15915 RVA: 0x00144960 File Offset: 0x00142B60
		internal bool p000333
		{
			get
			{
				return this.f00162b;
			}
			set
			{
				this.f00162b = value;
			}
		}

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06003E2C RID: 15916 RVA: 0x0014496C File Offset: 0x00142B6C
		// (set) Token: 0x06003E2D RID: 15917 RVA: 0x00144974 File Offset: 0x00142B74
		internal bool p000334
		{
			get
			{
				return this.f00162c;
			}
			set
			{
				this.f00162c = value;
			}
		}

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06003E2E RID: 15918 RVA: 0x00144980 File Offset: 0x00142B80
		// (set) Token: 0x06003E2F RID: 15919 RVA: 0x00144988 File Offset: 0x00142B88
		public bool ExportPrettyFormat
		{
			get
			{
				return this.f001485;
			}
			set
			{
				this.f001485 = value;
			}
		}

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06003E30 RID: 15920 RVA: 0x00144994 File Offset: 0x00142B94
		// (set) Token: 0x06003E31 RID: 15921 RVA: 0x0014499C File Offset: 0x00142B9C
		[Obsolete("Use HtmlExportImagesFolder or PdfExportImagesFolder instead.")]
		public string ExportImagesFolder
		{
			get
			{
				return this.PdfExportImagesFolder;
			}
			set
			{
				this.PdfExportImagesFolder = value;
				this.HtmlExportImagesFolder = value;
			}
		}

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06003E32 RID: 15922 RVA: 0x001449AC File Offset: 0x00142BAC
		// (set) Token: 0x06003E33 RID: 15923 RVA: 0x001449B4 File Offset: 0x00142BB4
		public string HtmlExportImagesFolder
		{
			get
			{
				return this.f00162d;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f00162d = value;
			}
		}

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06003E34 RID: 15924 RVA: 0x001449C8 File Offset: 0x00142BC8
		// (set) Token: 0x06003E35 RID: 15925 RVA: 0x001449D0 File Offset: 0x00142BD0
		public string HtmlExportImagesFolderAlias
		{
			get
			{
				return this.f00162e;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f00162e = value;
			}
		}

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06003E36 RID: 15926 RVA: 0x001449E4 File Offset: 0x00142BE4
		// (set) Token: 0x06003E37 RID: 15927 RVA: 0x001449EC File Offset: 0x00142BEC
		public string HtmlExportCssStyleSheetFileName
		{
			get
			{
				return this.f00162f;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f00162f = value;
			}
		}

		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x06003E38 RID: 15928 RVA: 0x00144A00 File Offset: 0x00142C00
		// (set) Token: 0x06003E39 RID: 15929 RVA: 0x00144A08 File Offset: 0x00142C08
		public bool HtmlExportTextInputFormFieldAsText
		{
			get
			{
				return this.f001630;
			}
			set
			{
				this.f001630 = value;
			}
		}

		// Token: 0x17000E9E RID: 3742
		// (get) Token: 0x06003E3A RID: 15930 RVA: 0x00144A14 File Offset: 0x00142C14
		// (set) Token: 0x06003E3B RID: 15931 RVA: 0x00144A1C File Offset: 0x00142C1C
		public bool HtmlExportHeadersFooters
		{
			get
			{
				return this.f001631;
			}
			set
			{
				this.f001631 = value;
			}
		}

		// Token: 0x17000E9F RID: 3743
		// (get) Token: 0x06003E3C RID: 15932 RVA: 0x00144A28 File Offset: 0x00142C28
		// (set) Token: 0x06003E3D RID: 15933 RVA: 0x00144A30 File Offset: 0x00142C30
		public bool HtmlExportAllowNegativeLeftIndent
		{
			get
			{
				return this.f001632;
			}
			set
			{
				this.f001632 = value;
			}
		}

		// Token: 0x17000EA0 RID: 3744
		// (get) Token: 0x06003E3E RID: 15934 RVA: 0x00144A3C File Offset: 0x00142C3C
		// (set) Token: 0x06003E3F RID: 15935 RVA: 0x00144A44 File Offset: 0x00142C44
		public bool HtmlExportXhtmlTransitional
		{
			get
			{
				return this.f001633;
			}
			set
			{
				this.f001633 = value;
			}
		}

		// Token: 0x17000EA1 RID: 3745
		// (get) Token: 0x06003E40 RID: 15936 RVA: 0x00144A50 File Offset: 0x00142C50
		// (set) Token: 0x06003E41 RID: 15937 RVA: 0x00144A58 File Offset: 0x00142C58
		public bool HtmlExportDocumentProperties
		{
			get
			{
				return this.f001634;
			}
			set
			{
				this.f001634 = value;
			}
		}

		// Token: 0x17000EA2 RID: 3746
		// (get) Token: 0x06003E42 RID: 15938 RVA: 0x00144A64 File Offset: 0x00142C64
		// (set) Token: 0x06003E43 RID: 15939 RVA: 0x00144A6C File Offset: 0x00142C6C
		public bool HtmlExportMetafileAsRaster
		{
			get
			{
				return this.f001635;
			}
			set
			{
				this.f001635 = value;
			}
		}

		// Token: 0x17000EA3 RID: 3747
		// (get) Token: 0x06003E44 RID: 15940 RVA: 0x00144A78 File Offset: 0x00142C78
		// (set) Token: 0x06003E45 RID: 15941 RVA: 0x00144A80 File Offset: 0x00142C80
		public bool HtmlExportScaleImageToShapeSize
		{
			get
			{
				return this.f001636;
			}
			set
			{
				this.f001636 = value;
			}
		}

		// Token: 0x17000EA4 RID: 3748
		// (get) Token: 0x06003E46 RID: 15942 RVA: 0x00144A8C File Offset: 0x00142C8C
		// (set) Token: 0x06003E47 RID: 15943 RVA: 0x00144A94 File Offset: 0x00142C94
		public int HtmlExportImageResolution
		{
			get
			{
				return this.f001637;
			}
			set
			{
				this.f001637 = SaveOptions.m000c56(value, "HtmlExportImageResolution");
			}
		}

		// Token: 0x17000EA5 RID: 3749
		// (get) Token: 0x06003E48 RID: 15944 RVA: 0x00144AA8 File Offset: 0x00142CA8
		// (set) Token: 0x06003E49 RID: 15945 RVA: 0x00144AB0 File Offset: 0x00142CB0
		[Obsolete("Use HtmlExportImageResolution instead.")]
		public int HtmlExportMetafileResolution
		{
			get
			{
				return this.HtmlExportImageResolution;
			}
			set
			{
				this.HtmlExportImageResolution = value;
			}
		}

		// Token: 0x17000EA6 RID: 3750
		// (get) Token: 0x06003E4A RID: 15946 RVA: 0x00144ABC File Offset: 0x00142CBC
		// (set) Token: 0x06003E4B RID: 15947 RVA: 0x00144AC4 File Offset: 0x00142CC4
		public CssStyleSheetType HtmlExportCssStyleSheetType
		{
			get
			{
				return this.f001638;
			}
			set
			{
				this.f001638 = value;
			}
		}

		// Token: 0x17000EA7 RID: 3751
		// (get) Token: 0x06003E4C RID: 15948 RVA: 0x00144AD0 File Offset: 0x00142CD0
		// (set) Token: 0x06003E4D RID: 15949 RVA: 0x00144AD8 File Offset: 0x00142CD8
		public bool HtmlExportPageSetup
		{
			get
			{
				return this.f001639;
			}
			set
			{
				this.f001639 = value;
			}
		}

		// Token: 0x17000EA8 RID: 3752
		// (get) Token: 0x06003E4E RID: 15950 RVA: 0x00144AE4 File Offset: 0x00142CE4
		// (set) Token: 0x06003E4F RID: 15951 RVA: 0x00144AEC File Offset: 0x00142CEC
		public Encoding HtmlExportEncoding
		{
			get
			{
				return this.f00163a;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.f00163a = value;
			}
		}

		// Token: 0x17000EA9 RID: 3753
		// (get) Token: 0x06003E50 RID: 15952 RVA: 0x00144B04 File Offset: 0x00142D04
		// (set) Token: 0x06003E51 RID: 15953 RVA: 0x00144B0C File Offset: 0x00142D0C
		internal string p000335
		{
			get
			{
				return this.f00163b;
			}
			set
			{
				this.f00163b = value;
			}
		}

		// Token: 0x17000EAA RID: 3754
		// (get) Token: 0x06003E52 RID: 15954 RVA: 0x00144B18 File Offset: 0x00142D18
		// (set) Token: 0x06003E53 RID: 15955 RVA: 0x00144B20 File Offset: 0x00142D20
		internal bool p000336
		{
			get
			{
				return this.f00163c;
			}
			set
			{
				this.f00163c = value;
			}
		}

		// Token: 0x17000EAB RID: 3755
		// (get) Token: 0x06003E54 RID: 15956 RVA: 0x00144B2C File Offset: 0x00142D2C
		// (set) Token: 0x06003E55 RID: 15957 RVA: 0x00144B34 File Offset: 0x00142D34
		internal bool p000337
		{
			get
			{
				return this.f00163d;
			}
			set
			{
				this.f00163d = value;
			}
		}

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06003E56 RID: 15958 RVA: 0x00144B40 File Offset: 0x00142D40
		// (remove) Token: 0x06003E57 RID: 15959 RVA: 0x00144B5C File Offset: 0x00142D5C
		public event ExportImageSavingEventHandler HtmlExportImageSaving
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.f001629 = (ExportImageSavingEventHandler)Delegate.Combine(this.f001629, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.f001629 = (ExportImageSavingEventHandler)Delegate.Remove(this.f001629, value);
			}
		}

		// Token: 0x06003E58 RID: 15960 RVA: 0x00144B78 File Offset: 0x00142D78
		internal ExportImageSavingEventHandler m000c54()
		{
			return this.f001629;
		}

		// Token: 0x17000EAC RID: 3756
		// (get) Token: 0x06003E59 RID: 15961 RVA: 0x00144B80 File Offset: 0x00142D80
		// (set) Token: 0x06003E5A RID: 15962 RVA: 0x00144B88 File Offset: 0x00142D88
		internal bool p000338
		{
			get
			{
				return this.f00163e;
			}
			set
			{
				this.f00163e = value;
			}
		}

		// Token: 0x17000EAD RID: 3757
		// (get) Token: 0x06003E5B RID: 15963 RVA: 0x00144B94 File Offset: 0x00142D94
		// (set) Token: 0x06003E5C RID: 15964 RVA: 0x00144B9C File Offset: 0x00142D9C
		public int EpubExportNavigationMapLevel
		{
			get
			{
				return this.f00163f;
			}
			set
			{
				if (value < 0 || value > 9)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.f00163f = value;
			}
		}

		// Token: 0x17000EAE RID: 3758
		// (get) Token: 0x06003E5D RID: 15965 RVA: 0x00144BBC File Offset: 0x00142DBC
		// (set) Token: 0x06003E5E RID: 15966 RVA: 0x00144BC4 File Offset: 0x00142DC4
		public string PdfExportImagesFolder
		{
			get
			{
				return this.f001640;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f001640 = value;
			}
		}

		// Token: 0x17000EAF RID: 3759
		// (get) Token: 0x06003E5F RID: 15967 RVA: 0x00144BD8 File Offset: 0x00142DD8
		// (set) Token: 0x06003E60 RID: 15968 RVA: 0x00144BE0 File Offset: 0x00142DE0
		public int PdfExportBookmarkLevel
		{
			get
			{
				return this.f001641;
			}
			set
			{
				if (value < 0 || value > 9)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.f001641 = value;
			}
		}

		// Token: 0x17000EB0 RID: 3760
		// (get) Token: 0x06003E61 RID: 15969 RVA: 0x00144C00 File Offset: 0x00142E00
		// (set) Token: 0x06003E62 RID: 15970 RVA: 0x00144C08 File Offset: 0x00142E08
		public bool PdfExportFormFieldsAsText
		{
			get
			{
				return this.f001642;
			}
			set
			{
				this.f001642 = value;
			}
		}

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x06003E63 RID: 15971 RVA: 0x00144C14 File Offset: 0x00142E14
		// (set) Token: 0x06003E64 RID: 15972 RVA: 0x00144C1C File Offset: 0x00142E1C
		public string PdfExportCheckBoxFontName
		{
			get
			{
				return this.f001643;
			}
			set
			{
				this.f001643 = value;
			}
		}

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x06003E65 RID: 15973 RVA: 0x00144C28 File Offset: 0x00142E28
		// (set) Token: 0x06003E66 RID: 15974 RVA: 0x00144C30 File Offset: 0x00142E30
		public char PdfExportCheckBoxEmptySign
		{
			get
			{
				return this.f001644;
			}
			set
			{
				this.f001644 = value;
			}
		}

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x06003E67 RID: 15975 RVA: 0x00144C3C File Offset: 0x00142E3C
		// (set) Token: 0x06003E68 RID: 15976 RVA: 0x00144C44 File Offset: 0x00142E44
		public char PdfExportCheckBoxSelectedSign
		{
			get
			{
				return this.f001645;
			}
			set
			{
				this.f001645 = value;
			}
		}

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x06003E69 RID: 15977 RVA: 0x00144C50 File Offset: 0x00142E50
		// (set) Token: 0x06003E6A RID: 15978 RVA: 0x00144C58 File Offset: 0x00142E58
		public int PdfExportMetafileResolution
		{
			get
			{
				return this.f001646;
			}
			set
			{
				this.f001646 = SaveOptions.m000c56(value, "PdfExportMetafileResolution");
			}
		}

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x06003E6B RID: 15979 RVA: 0x00144C6C File Offset: 0x00142E6C
		// (set) Token: 0x06003E6C RID: 15980 RVA: 0x00144C74 File Offset: 0x00142E74
		public bool PdfExportFloatingTables
		{
			get
			{
				return this.f001647;
			}
			set
			{
				this.f001647 = value;
			}
		}

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06003E6D RID: 15981 RVA: 0x00144C80 File Offset: 0x00142E80
		// (remove) Token: 0x06003E6E RID: 15982 RVA: 0x00144C9C File Offset: 0x00142E9C
		public event ExportImageSavingEventHandler PdfExportImageSaving
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.f00162a = (ExportImageSavingEventHandler)Delegate.Combine(this.f00162a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.f00162a = (ExportImageSavingEventHandler)Delegate.Remove(this.f00162a, value);
			}
		}

		// Token: 0x06003E6F RID: 15983 RVA: 0x00144CB8 File Offset: 0x00142EB8
		internal ExportImageSavingEventHandler m000c55()
		{
			return this.f00162a;
		}

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x06003E70 RID: 15984 RVA: 0x00144CC0 File Offset: 0x00142EC0
		// (set) Token: 0x06003E71 RID: 15985 RVA: 0x00144CC8 File Offset: 0x00142EC8
		public bool RtfExportCompactSize
		{
			get
			{
				return this.f001648;
			}
			set
			{
				this.f001648 = value;
			}
		}

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x06003E72 RID: 15986 RVA: 0x00144CD4 File Offset: 0x00142ED4
		// (set) Token: 0x06003E73 RID: 15987 RVA: 0x00144CDC File Offset: 0x00142EDC
		public bool TxtExportHeadersFooters
		{
			get
			{
				return this.f001649;
			}
			set
			{
				this.f001649 = value;
			}
		}

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x06003E74 RID: 15988 RVA: 0x00144CE8 File Offset: 0x00142EE8
		// (set) Token: 0x06003E75 RID: 15989 RVA: 0x00144CF0 File Offset: 0x00142EF0
		public Encoding TxtExportEncoding
		{
			get
			{
				return this.f00164a;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.f00164a = value;
			}
		}

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x06003E76 RID: 15990 RVA: 0x00144D08 File Offset: 0x00142F08
		// (set) Token: 0x06003E77 RID: 15991 RVA: 0x00144D10 File Offset: 0x00142F10
		public string TxtExportParagraphBreak
		{
			get
			{
				return this.f00164b;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f00164b = value;
			}
		}

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x06003E78 RID: 15992 RVA: 0x00144D24 File Offset: 0x00142F24
		// (set) Token: 0x06003E79 RID: 15993 RVA: 0x00144D2C File Offset: 0x00142F2C
		public bool TxtExportTableLayout
		{
			get
			{
				return this.f00164c;
			}
			set
			{
				this.f00164c = value;
			}
		}

		// Token: 0x06003E7A RID: 15994 RVA: 0x00144D38 File Offset: 0x00142F38
		private static int m000c56(int p0, string p1)
		{
			if (p0 <= 0)
			{
				throw new ArgumentOutOfRangeException(p1);
			}
			return p0;
		}

		// Token: 0x04002C99 RID: 11417
		private ExportImageSavingEventHandler f001629;

		// Token: 0x04002C9A RID: 11418
		private ExportImageSavingEventHandler f00162a;

		// Token: 0x04002C9B RID: 11419
		private bool f00162b = true;

		// Token: 0x04002C9C RID: 11420
		private bool f00162c = true;

		// Token: 0x04002C9D RID: 11421
		private bool f001485;

		// Token: 0x04002C9E RID: 11422
		private string f00162d = string.Empty;

		// Token: 0x04002C9F RID: 11423
		private string f00162e = string.Empty;

		// Token: 0x04002CA0 RID: 11424
		private string f00162f = string.Empty;

		// Token: 0x04002CA1 RID: 11425
		private bool f001630;

		// Token: 0x04002CA2 RID: 11426
		private bool f001631 = true;

		// Token: 0x04002CA3 RID: 11427
		private bool f001632;

		// Token: 0x04002CA4 RID: 11428
		private bool f001633;

		// Token: 0x04002CA5 RID: 11429
		private bool f001634;

		// Token: 0x04002CA6 RID: 11430
		private bool f001635 = true;

		// Token: 0x04002CA7 RID: 11431
		private bool f001636 = true;

		// Token: 0x04002CA8 RID: 11432
		private int f001637 = 96;

		// Token: 0x04002CA9 RID: 11433
		private CssStyleSheetType f001638;

		// Token: 0x04002CAA RID: 11434
		private bool f001639;

		// Token: 0x04002CAB RID: 11435
		private Encoding f00163a = Encoding.UTF8;

		// Token: 0x04002CAC RID: 11436
		private string f00163b = "text/html";

		// Token: 0x04002CAD RID: 11437
		private bool f00163c;

		// Token: 0x04002CAE RID: 11438
		private bool f00163d;

		// Token: 0x04002CAF RID: 11439
		private bool f00163e = true;

		// Token: 0x04002CB0 RID: 11440
		private int f00163f = 3;

		// Token: 0x04002CB1 RID: 11441
		private string f001640 = string.Empty;

		// Token: 0x04002CB2 RID: 11442
		private int f001641;

		// Token: 0x04002CB3 RID: 11443
		private bool f001642 = true;

		// Token: 0x04002CB4 RID: 11444
		private string f001643 = "Wingdings";

		// Token: 0x04002CB5 RID: 11445
		private char f001644 = '¨';

		// Token: 0x04002CB6 RID: 11446
		private char f001645 = 'þ';

		// Token: 0x04002CB7 RID: 11447
		private int f001646 = 300;

		// Token: 0x04002CB8 RID: 11448
		private bool f001647;

		// Token: 0x04002CB9 RID: 11449
		private bool f001648;

		// Token: 0x04002CBA RID: 11450
		private bool f001649 = true;

		// Token: 0x04002CBB RID: 11451
		private Encoding f00164a = Encoding.UTF8;

		// Token: 0x04002CBC RID: 11452
		private string f00164b = ControlChar.CrLf;

		// Token: 0x04002CBD RID: 11453
		private bool f00164c;
	}
}
