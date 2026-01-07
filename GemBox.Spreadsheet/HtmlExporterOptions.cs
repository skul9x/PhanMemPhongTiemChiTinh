using System;
using System.Runtime.CompilerServices;
using System.Xml;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000173 RID: 371
	public class HtmlExporterOptions
	{
		// Token: 0x06000BF0 RID: 3056 RVA: 0x000466F3 File Offset: 0x000456F3
		public HtmlExporterOptions()
		{
			this.p = new XmlDocument();
			this.a();
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x0004670C File Offset: 0x0004570C
		public HtmlExporterOptions(XmlDocument exportingXmlDocument)
		{
			this.p = exportingXmlDocument;
			this.a();
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00046724 File Offset: 0x00045724
		private void a()
		{
			this.a = new HtmlExporterOptions.CellValueToHtmlDelegate(DefaultHtmlExporter.DefaultCellValueToHtml);
			this.b = new HtmlExporterOptions.CellStyleToHtmlDelegate(DefaultHtmlExporter.DefaultCellStyleToHtml);
			this.c = new HtmlExporterOptions.CellToHtmlDelegate(DefaultHtmlExporter.DefaultCellToHtml);
			this.d = new HtmlExporterOptions.RowNumberToHtmlDelegate(DefaultHtmlExporter.DefaultRowNumberToHtml);
			this.e = new HtmlExporterOptions.RowToHtmlDelegate(DefaultHtmlExporter.DefaultRowToHtml);
			this.f = new HtmlExporterOptions.ColumnLetterToHtmlDelegate(DefaultHtmlExporter.DefaultColumnLetterToHtml);
			this.g = new HtmlExporterOptions.ColumnLettersToHtmlDelegate(DefaultHtmlExporter.DefaultColumnLettersToHtml);
			this.h = new HtmlExporterOptions.TableToHtmlDelegate(DefaultHtmlExporter.DefaultTableToHtml);
			this.i = new HtmlExporterOptions.PageToHtmlDelegate(DefaultHtmlExporter.DefaultPageToHtml);
			this.o = true;
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x000467DA File Offset: 0x000457DA
		// (set) Token: 0x06000BF4 RID: 3060 RVA: 0x000467E2 File Offset: 0x000457E2
		public bool ExportPictures { get; set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x000467EB File Offset: 0x000457EB
		// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x000467F3 File Offset: 0x000457F3
		public string PicturesDirectoryImgSrcPath { get; set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x000467FC File Offset: 0x000457FC
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x00046804 File Offset: 0x00045804
		public string PicturesDirectoryPath { get; set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000BF9 RID: 3065 RVA: 0x0004680D File Offset: 0x0004580D
		public XmlDocument ExportingXmlDocument
		{
			get
			{
				return this.p;
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000BFA RID: 3066 RVA: 0x00046815 File Offset: 0x00045815
		// (set) Token: 0x06000BFB RID: 3067 RVA: 0x0004681D File Offset: 0x0004581D
		public bool ShowGridLines
		{
			get
			{
				return this.o;
			}
			set
			{
				this.o = value;
			}
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000BFC RID: 3068 RVA: 0x00046826 File Offset: 0x00045826
		// (set) Token: 0x06000BFD RID: 3069 RVA: 0x0004682E File Offset: 0x0004582E
		public bool CalculateTableWidth
		{
			get
			{
				return this.l;
			}
			set
			{
				this.l = value;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000BFE RID: 3070 RVA: 0x00046837 File Offset: 0x00045837
		// (set) Token: 0x06000BFF RID: 3071 RVA: 0x0004683F File Offset: 0x0004583F
		public bool ExportHiddenRows
		{
			get
			{
				return this.m;
			}
			set
			{
				this.m = value;
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000C00 RID: 3072 RVA: 0x00046848 File Offset: 0x00045848
		// (set) Token: 0x06000C01 RID: 3073 RVA: 0x00046850 File Offset: 0x00045850
		public bool ExportHiddenColumns
		{
			get
			{
				return this.n;
			}
			set
			{
				this.n = value;
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000C02 RID: 3074 RVA: 0x00046859 File Offset: 0x00045859
		// (set) Token: 0x06000C03 RID: 3075 RVA: 0x00046861 File Offset: 0x00045861
		public bool ShowRowNumbers
		{
			get
			{
				return this.j;
			}
			set
			{
				this.j = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000C04 RID: 3076 RVA: 0x0004686A File Offset: 0x0004586A
		// (set) Token: 0x06000C05 RID: 3077 RVA: 0x00046872 File Offset: 0x00045872
		public bool ShowColumnLetters
		{
			get
			{
				return this.k;
			}
			set
			{
				this.k = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x0004687B File Offset: 0x0004587B
		// (set) Token: 0x06000C07 RID: 3079 RVA: 0x00046883 File Offset: 0x00045883
		public HtmlExporterOptions.CellValueToHtmlDelegate MethodCellValueToHtml
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000C08 RID: 3080 RVA: 0x0004688C File Offset: 0x0004588C
		// (set) Token: 0x06000C09 RID: 3081 RVA: 0x00046894 File Offset: 0x00045894
		public HtmlExporterOptions.CellStyleToHtmlDelegate MethodCellStyleToHtml
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000C0A RID: 3082 RVA: 0x0004689D File Offset: 0x0004589D
		// (set) Token: 0x06000C0B RID: 3083 RVA: 0x000468A5 File Offset: 0x000458A5
		public HtmlExporterOptions.CellToHtmlDelegate MethodCellToHtml
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000C0C RID: 3084 RVA: 0x000468AE File Offset: 0x000458AE
		// (set) Token: 0x06000C0D RID: 3085 RVA: 0x000468B6 File Offset: 0x000458B6
		public HtmlExporterOptions.RowNumberToHtmlDelegate MethodRowNumberToHtml
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000C0E RID: 3086 RVA: 0x000468BF File Offset: 0x000458BF
		// (set) Token: 0x06000C0F RID: 3087 RVA: 0x000468C7 File Offset: 0x000458C7
		public HtmlExporterOptions.RowToHtmlDelegate MethodRowToHtml
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000C10 RID: 3088 RVA: 0x000468D0 File Offset: 0x000458D0
		// (set) Token: 0x06000C11 RID: 3089 RVA: 0x000468D8 File Offset: 0x000458D8
		public HtmlExporterOptions.ColumnLetterToHtmlDelegate MethodColumnLetterToHtml
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000C12 RID: 3090 RVA: 0x000468E1 File Offset: 0x000458E1
		// (set) Token: 0x06000C13 RID: 3091 RVA: 0x000468E9 File Offset: 0x000458E9
		public HtmlExporterOptions.ColumnLettersToHtmlDelegate MethodColumnLettersToHtml
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000C14 RID: 3092 RVA: 0x000468F2 File Offset: 0x000458F2
		// (set) Token: 0x06000C15 RID: 3093 RVA: 0x000468FA File Offset: 0x000458FA
		public HtmlExporterOptions.TableToHtmlDelegate MethodTableToHtml
		{
			get
			{
				return this.h;
			}
			set
			{
				this.h = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000C16 RID: 3094 RVA: 0x00046903 File Offset: 0x00045903
		// (set) Token: 0x06000C17 RID: 3095 RVA: 0x0004690B File Offset: 0x0004590B
		public HtmlExporterOptions.PageToHtmlDelegate MethodPageToHtml
		{
			get
			{
				return this.i;
			}
			set
			{
				this.i = value;
			}
		}

		// Token: 0x04000828 RID: 2088
		private HtmlExporterOptions.CellValueToHtmlDelegate a;

		// Token: 0x04000829 RID: 2089
		private HtmlExporterOptions.CellStyleToHtmlDelegate b;

		// Token: 0x0400082A RID: 2090
		private HtmlExporterOptions.CellToHtmlDelegate c;

		// Token: 0x0400082B RID: 2091
		private HtmlExporterOptions.RowNumberToHtmlDelegate d;

		// Token: 0x0400082C RID: 2092
		private HtmlExporterOptions.RowToHtmlDelegate e;

		// Token: 0x0400082D RID: 2093
		private HtmlExporterOptions.ColumnLetterToHtmlDelegate f;

		// Token: 0x0400082E RID: 2094
		private HtmlExporterOptions.ColumnLettersToHtmlDelegate g;

		// Token: 0x0400082F RID: 2095
		private HtmlExporterOptions.TableToHtmlDelegate h;

		// Token: 0x04000830 RID: 2096
		private HtmlExporterOptions.PageToHtmlDelegate i;

		// Token: 0x04000831 RID: 2097
		private bool j;

		// Token: 0x04000832 RID: 2098
		private bool k;

		// Token: 0x04000833 RID: 2099
		private bool l;

		// Token: 0x04000834 RID: 2100
		private bool m;

		// Token: 0x04000835 RID: 2101
		private bool n;

		// Token: 0x04000836 RID: 2102
		private bool o;

		// Token: 0x04000837 RID: 2103
		private XmlDocument p;

		// Token: 0x04000838 RID: 2104
		[CompilerGenerated]
		private bool q;

		// Token: 0x04000839 RID: 2105
		[CompilerGenerated]
		private string r;

		// Token: 0x0400083A RID: 2106
		[CompilerGenerated]
		private string s;

		// Token: 0x02000174 RID: 372
		// (Invoke) Token: 0x06000C19 RID: 3097
		public delegate string CellValueToHtmlDelegate(ExcelCell cell, HtmlExportPosition position);

		// Token: 0x02000175 RID: 373
		// (Invoke) Token: 0x06000C1D RID: 3101
		public delegate string CellStyleToHtmlDelegate(ExcelCell cell, HtmlExportPosition position);

		// Token: 0x02000176 RID: 374
		// (Invoke) Token: 0x06000C21 RID: 3105
		public delegate XmlNode CellToHtmlDelegate(HtmlExporterOptions options, ExcelCell cell, HtmlExportPosition position);

		// Token: 0x02000177 RID: 375
		// (Invoke) Token: 0x06000C25 RID: 3109
		public delegate XmlNode RowNumberToHtmlDelegate(HtmlExporterOptions options, ExcelRow row, CellRange range, int htmlRowIndex);

		// Token: 0x02000178 RID: 376
		// (Invoke) Token: 0x06000C29 RID: 3113
		public delegate XmlNode RowToHtmlDelegate(HtmlExporterOptions options, ExcelRow row, CellRange range, int htmlRowIndex);

		// Token: 0x02000179 RID: 377
		// (Invoke) Token: 0x06000C2D RID: 3117
		public delegate XmlNode ColumnLetterToHtmlDelegate(HtmlExporterOptions options, ExcelColumn column, int htmlColumnIndex);

		// Token: 0x0200017A RID: 378
		// (Invoke) Token: 0x06000C31 RID: 3121
		public delegate XmlNode ColumnLettersToHtmlDelegate(HtmlExporterOptions options, ExcelColumn startColumn, ExcelColumn endColumn);

		// Token: 0x0200017B RID: 379
		// (Invoke) Token: 0x06000C35 RID: 3125
		public delegate XmlNode TableToHtmlDelegate(HtmlExporterOptions options, CellRange range);

		// Token: 0x0200017C RID: 380
		// (Invoke) Token: 0x06000C39 RID: 3129
		public delegate XmlDocument PageToHtmlDelegate(HtmlExporterOptions options, CellRange range);
	}
}
