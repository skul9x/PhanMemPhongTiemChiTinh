using System;
using System.Drawing;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000170 RID: 368
	public sealed class ExcelCell : AbstractRange
	{
		// Token: 0x06000BC6 RID: 3014 RVA: 0x00045FBF File Offset: 0x00044FBF
		internal ExcelCell(ExcelWorksheet A_0) : base(A_0)
		{
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00045FC8 File Offset: 0x00044FC8
		internal ExcelCell(ExcelWorksheet A_0, ExcelCell A_1) : base(A_0)
		{
			this.a = A_1.ValueInternal;
			this.Style = A_1.Style;
			if (A_1.c != null)
			{
				this.Comment = A_1.c;
			}
			if (A_1.d != null)
			{
				this.Hyperlink = A_1.d;
			}
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0004601C File Offset: 0x0004501C
		public override void SetBorders(MultipleBorders multipleBorders, Color lineColor, LineStyle lineStyle)
		{
			this.Style.Borders.SetBorders(multipleBorders, lineColor, lineStyle);
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x00046034 File Offset: 0x00045034
		// (set) Token: 0x06000BCA RID: 3018 RVA: 0x00046060 File Offset: 0x00045060
		public override object Value
		{
			get
			{
				object obj = this.ValueInternal;
				if (obj is a1)
				{
					obj = ((a1)obj).f();
				}
				return obj;
			}
			set
			{
				if (value != null)
				{
					ExcelFile.a(value.GetType());
				}
				object obj = this.ValueInternal;
				if (obj is a1)
				{
					((a1)obj).b(value);
					return;
				}
				this.ValueInternal = value;
				base.c(value);
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x000460A5 File Offset: 0x000450A5
		// (set) Token: 0x06000BCC RID: 3020 RVA: 0x000460CB File Offset: 0x000450CB
		internal object ValueInternal
		{
			get
			{
				if (this.a is d5)
				{
					return ((d5)this.a).a();
				}
				return this.a;
			}
			set
			{
				if (this.a is d5)
				{
					((d5)this.a).a(value);
					return;
				}
				this.a = value;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x000460F4 File Offset: 0x000450F4
		// (set) Token: 0x06000BCE RID: 3022 RVA: 0x00046148 File Offset: 0x00045148
		public override CellStyle Style
		{
			get
			{
				if (this.a is d5)
				{
					return ((d5)this.a).Style;
				}
				if (this.b == null)
				{
					this.b = new CellStyle(base.Parent.ParentExcelFile.CellStyleCache);
				}
				return this.b;
			}
			set
			{
				if (this.a is d5)
				{
					((d5)this.a).Style = value;
					return;
				}
				this.b = new CellStyle(value, base.Parent.ParentExcelFile.CellStyleCache);
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x00046185 File Offset: 0x00045185
		public override bool IsStyleDefault
		{
			get
			{
				return this.b == null || this.b.IsDefault;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x0004619C File Offset: 0x0004519C
		public CellRange MergedRange
		{
			get
			{
				if (this.a is d5)
				{
					return (d5)this.a;
				}
				return null;
			}
		}

		// Token: 0x06000BD1 RID: 3025 RVA: 0x000461B8 File Offset: 0x000451B8
		internal void b(d5 A_0)
		{
			if (A_0.Value == null && this.a != null)
			{
				A_0.a(this.a);
				if (this.b != null && !this.b.IsDefault)
				{
					A_0.Style = this.b;
				}
			}
			this.a(A_0);
		}

		// Token: 0x06000BD2 RID: 3026 RVA: 0x00046209 File Offset: 0x00045209
		internal void a(d5 A_0)
		{
			this.a = A_0;
		}

		// Token: 0x06000BD3 RID: 3027 RVA: 0x00046214 File Offset: 0x00045214
		internal void d()
		{
			d5 d = this.a as d5;
			if (d == null)
			{
				throw new Exception("Internal error: cell is not merged.");
			}
			this.a = d.a();
			this.b = new CellStyle(d.Style, base.Parent.ParentExcelFile.CellStyleCache);
		}

		// Token: 0x06000BD4 RID: 3028 RVA: 0x00046268 File Offset: 0x00045268
		public static DateTime ConvertExcelNumberToDateTime(double num, bool use1904DateSystem)
		{
			DateTime dateTime = ExcelFile.a(use1904DateSystem);
			if (double.IsNaN(num) || double.IsInfinity(num))
			{
				return dateTime;
			}
			long num2 = (long)num;
			double value = (num - (double)num2) * 86400000.0;
			DateTime result;
			try
			{
				result = dateTime.AddDays((double)num2).AddMilliseconds(value);
			}
			catch (Exception)
			{
				result = dateTime;
			}
			return result;
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x000462CC File Offset: 0x000452CC
		// (set) Token: 0x06000BD6 RID: 3030 RVA: 0x000462F0 File Offset: 0x000452F0
		public override string Formula
		{
			get
			{
				a1 a = this.ValueInternal as a1;
				if (a != null)
				{
					return a.e();
				}
				return null;
			}
			set
			{
				if (value == null || value == "")
				{
					this.ValueInternal = null;
					return;
				}
				this.ValueInternal = new a1(value, base.Parent);
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x0004631C File Offset: 0x0004531C
		internal a1 FormulaInternal
		{
			get
			{
				object obj = this.ValueInternal;
				if (obj is a1)
				{
					return (a1)obj;
				}
				return null;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x00046340 File Offset: 0x00045340
		// (set) Token: 0x06000BD9 RID: 3033 RVA: 0x00046374 File Offset: 0x00045374
		public override ExcelComment Comment
		{
			get
			{
				if (this.c == null)
				{
					this.c = new ExcelComment(null);
					base.Parent.Shapes.a(this.c);
				}
				return this.c;
			}
			set
			{
				if (this.c != null)
				{
					base.Parent.Shapes.a(this.c.Shape);
				}
				else
				{
					this.c = new ExcelComment((value == null) ? null : value.b);
				}
				if (value != null)
				{
					base.Parent.Shapes.a(this.c, new dk(value.Shape));
					return;
				}
				this.c = null;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000BDA RID: 3034 RVA: 0x000463EA File Offset: 0x000453EA
		public bool HasComment
		{
			get
			{
				return this.c != null;
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x000463F8 File Offset: 0x000453F8
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x0004642C File Offset: 0x0004542C
		public SpreadsheetHyperlink Hyperlink
		{
			get
			{
				if (this.HyperlinkInternal == null)
				{
					this.HyperlinkInternal = new SpreadsheetHyperlink();
					base.Parent.Hyperlinks.b(this.HyperlinkInternal);
				}
				return this.HyperlinkInternal;
			}
			set
			{
				if (this.HyperlinkInternal != null)
				{
					base.Parent.Hyperlinks.c(this.HyperlinkInternal);
				}
				if (value != null)
				{
					this.HyperlinkInternal = new SpreadsheetHyperlink(value);
					base.Parent.Hyperlinks.b(this.HyperlinkInternal);
					return;
				}
				this.HyperlinkInternal = null;
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x00046484 File Offset: 0x00045484
		public bool HasHyperlink
		{
			get
			{
				return this.HyperlinkInternal != null;
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000BDE RID: 3038 RVA: 0x00046492 File Offset: 0x00045492
		// (set) Token: 0x06000BDF RID: 3039 RVA: 0x000464B8 File Offset: 0x000454B8
		internal SpreadsheetHyperlink HyperlinkInternal
		{
			get
			{
				if (this.a is d5)
				{
					return ((d5)this.a).d();
				}
				return this.d;
			}
			set
			{
				if (this.a is d5)
				{
					((d5)this.a).a(value);
					return;
				}
				this.d = value;
			}
		}

		// Token: 0x04000819 RID: 2073
		private object a;

		// Token: 0x0400081A RID: 2074
		private CellStyle b;

		// Token: 0x0400081B RID: 2075
		private new ExcelComment c;

		// Token: 0x0400081C RID: 2076
		private SpreadsheetHyperlink d;
	}
}
