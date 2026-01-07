using System;
using System.Collections;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000135 RID: 309
	public sealed class CellStyle
	{
		// Token: 0x06000A2F RID: 2607 RVA: 0x00040BFE File Offset: 0x0003FBFE
		internal CellStyle(be A_0)
		{
			this.a = (d0)A_0.b();
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x00040C18 File Offset: 0x0003FC18
		internal CellStyle(CellStyle A_0, el A_1)
		{
			this.a = A_0.a;
			if (!this.a.d() || this.a.b() != A_1)
			{
				this.a(A_1);
				this.a();
			}
			this.b = A_0.b;
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x00040C6B File Offset: 0x0003FC6B
		public CellStyle()
		{
			this.a = new d0(null, false, "Arial", 200);
		}

		// Token: 0x06000A32 RID: 2610 RVA: 0x00040C8A File Offset: 0x0003FC8A
		public CellStyle(ExcelFile ef)
		{
			this.a = new d0(null, false, ef.DefaultFontName, ef.DefaultFontSize);
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000A33 RID: 2611 RVA: 0x00040CAB File Offset: 0x0003FCAB
		internal d0 Element
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x00040CB3 File Offset: 0x0003FCB3
		public bool IsDefault
		{
			get
			{
				return object.ReferenceEquals(this.a, this.a.b().b());
			}
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x00040CD0 File Offset: 0x0003FCD0
		internal void d()
		{
			if (this.a.d())
			{
				this.a(this.a.b());
				this.a();
			}
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x00040CF6 File Offset: 0x0003FCF6
		private void a(el A_0)
		{
			this.a = (d0)this.a.a(A_0);
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x00040D10 File Offset: 0x0003FD10
		private void a()
		{
			el el = this.a.b();
			Queue queue = el.c();
			if (queue.Count >= el.e)
			{
				((CellStyle)queue.Dequeue()).c();
			}
			queue.Enqueue(this);
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x00040D58 File Offset: 0x0003FD58
		internal void a(CellStyle A_0)
		{
			this.d();
			d0 d = this.a;
			d0 d2 = A_0.a;
			if ((this.b & d0.a.b) == d0.a.a)
			{
				d.b = d2.b;
			}
			if ((this.b & d0.a.c) == d0.a.a)
			{
				d.c = d2.c;
			}
			if ((this.b & d0.a.d) == d0.a.a)
			{
				d.d = d2.d;
			}
			if ((this.b & d0.a.e) == d0.a.a)
			{
				d.e = d2.e;
			}
			if ((this.b & d0.a.f) == d0.a.a)
			{
				d.f = d2.f;
			}
			if ((this.b & d0.a.g) == d0.a.a)
			{
				d.g = d2.g;
			}
			if ((this.b & d0.a.h) == d0.a.a)
			{
				d.h = d2.h;
			}
			if ((this.b & d0.a.i) == d0.a.a)
			{
				d.i = d2.i;
			}
			if ((this.b & d0.a.j) == d0.a.a)
			{
				d.j = d2.j;
			}
			if ((this.b & d0.a.k) == d0.a.a)
			{
				d.k = d2.k;
			}
			if ((this.b & d0.a.l) == d0.a.a)
			{
				d.l = d2.l;
			}
			if ((this.b & d0.a.m) == d0.a.a)
			{
				d.m = d2.m;
			}
			if ((this.b & d0.a.n) == d0.a.a)
			{
				d.n.b = d2.n.b;
			}
			if ((this.b & d0.a.o) == d0.a.a)
			{
				d.n.d = d2.n.d;
			}
			if ((this.b & d0.a.p) == d0.a.a)
			{
				d.n.e = d2.n.e;
			}
			if ((this.b & d0.a.q) == d0.a.a)
			{
				d.n.c = d2.n.c;
			}
			if ((this.b & d0.a.r) == d0.a.a)
			{
				d.n.f = d2.n.f;
			}
			if ((this.b & d0.a.s) == d0.a.a)
			{
				d.n.g = d2.n.g;
			}
			if ((this.b & d0.a.t) == d0.a.a)
			{
				d.n.h = d2.n.h;
			}
			if ((this.b & d0.a.u) == d0.a.a)
			{
				d.n.i = d2.n.i;
			}
			for (int i = 0; i < 4; i++)
			{
				if ((d.q & CellBorder.b((IndividualBorder)i)) == MultipleBorders.None)
				{
					d.o[i] = d2.o[i];
					d.p[i] = d2.p[i];
				}
			}
			if ((d.q & MultipleBorders.Diagonal) == MultipleBorders.None)
			{
				d.o[4] = d2.o[4];
				d.p[4] = d2.p[4];
			}
			d.q |= d2.q;
			this.b |= A_0.b;
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x00041068 File Offset: 0x00040068
		internal void c()
		{
			this.a = (d0)this.a.c();
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x00041080 File Offset: 0x00040080
		// (set) Token: 0x06000A3B RID: 2619 RVA: 0x0004108D File Offset: 0x0004008D
		public HorizontalAlignmentStyle HorizontalAlignment
		{
			get
			{
				return this.a.b;
			}
			set
			{
				this.d();
				this.a.b = value;
				this.b |= d0.a.b;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x000410AF File Offset: 0x000400AF
		// (set) Token: 0x06000A3D RID: 2621 RVA: 0x000410BC File Offset: 0x000400BC
		public VerticalAlignmentStyle VerticalAlignment
		{
			get
			{
				return this.a.c;
			}
			set
			{
				this.d();
				this.a.c = value;
				this.b |= d0.a.c;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x000410DE File Offset: 0x000400DE
		// (set) Token: 0x06000A3F RID: 2623 RVA: 0x000410E6 File Offset: 0x000400E6
		public ExcelFillPattern FillPattern
		{
			get
			{
				return new ExcelFillPattern(this);
			}
			set
			{
				this.d();
				value.a(this);
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x000410F5 File Offset: 0x000400F5
		// (set) Token: 0x06000A41 RID: 2625 RVA: 0x00041102 File Offset: 0x00040102
		public int Indent
		{
			get
			{
				return this.a.g;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("value", value, "Indent must be greater or equal to 0.");
				}
				this.d();
				this.a.g = value;
				this.b |= d0.a.g;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x0004113F File Offset: 0x0004013F
		// (set) Token: 0x06000A43 RID: 2627 RVA: 0x00041158 File Offset: 0x00040158
		public int Rotation
		{
			get
			{
				if (this.IsTextVertical)
				{
					return 0;
				}
				return this.a.h;
			}
			set
			{
				if (value == this.Rotation)
				{
					return;
				}
				if (value < -90 || value > 90)
				{
					throw new ArgumentOutOfRangeException("value", value, "Rotation must be between -90 and 90.");
				}
				this.d();
				this.a.h = value;
				this.b |= d0.a.h;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x000411B0 File Offset: 0x000401B0
		// (set) Token: 0x06000A45 RID: 2629 RVA: 0x000411C4 File Offset: 0x000401C4
		public bool IsTextVertical
		{
			get
			{
				return this.a.h == 255;
			}
			set
			{
				if (this.IsTextVertical)
				{
					if (!value)
					{
						this.Rotation = 0;
						return;
					}
				}
				else if (value)
				{
					this.d();
					this.a.h = 255;
					this.b |= d0.a.h;
				}
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x00041201 File Offset: 0x00040201
		// (set) Token: 0x06000A47 RID: 2631 RVA: 0x0004120E File Offset: 0x0004020E
		public bool Locked
		{
			get
			{
				return this.a.i;
			}
			set
			{
				this.d();
				this.a.i = value;
				this.b |= d0.a.i;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x00041234 File Offset: 0x00040234
		// (set) Token: 0x06000A49 RID: 2633 RVA: 0x00041241 File Offset: 0x00040241
		public bool FormulaHidden
		{
			get
			{
				return this.a.j;
			}
			set
			{
				this.d();
				this.a.j = value;
				this.b |= d0.a.j;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x00041267 File Offset: 0x00040267
		// (set) Token: 0x06000A4B RID: 2635 RVA: 0x00041274 File Offset: 0x00040274
		public bool WrapText
		{
			get
			{
				return this.a.k;
			}
			set
			{
				this.d();
				this.a.k = value;
				this.b |= d0.a.k;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x0004129A File Offset: 0x0004029A
		// (set) Token: 0x06000A4D RID: 2637 RVA: 0x000412A7 File Offset: 0x000402A7
		public bool ShrinkToFit
		{
			get
			{
				return this.a.l;
			}
			set
			{
				this.d();
				this.a.l = value;
				this.b |= d0.a.l;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x000412CD File Offset: 0x000402CD
		// (set) Token: 0x06000A4F RID: 2639 RVA: 0x000412DA File Offset: 0x000402DA
		public string NumberFormat
		{
			get
			{
				return this.a.m;
			}
			set
			{
				this.d();
				if (value == null)
				{
					value = string.Empty;
				}
				this.a.m = value;
				this.b |= d0.a.m;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x0004130A File Offset: 0x0004030A
		// (set) Token: 0x06000A51 RID: 2641 RVA: 0x00041312 File Offset: 0x00040312
		public ExcelFont Font
		{
			get
			{
				return new ExcelFont(this);
			}
			set
			{
				this.d();
				value.a(this);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000A52 RID: 2642 RVA: 0x00041321 File Offset: 0x00040321
		// (set) Token: 0x06000A53 RID: 2643 RVA: 0x00041329 File Offset: 0x00040329
		public CellBorders Borders
		{
			get
			{
				return new CellBorders(this);
			}
			set
			{
				this.d();
				value.a(this);
			}
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x00041338 File Offset: 0x00040338
		internal static CellStyle a(RowColumnResolutionMethod A_0, ExcelRow A_1, ExcelColumn A_2, d5 A_3, CellStyle A_4)
		{
			if (A_3 == null)
			{
				CellStyle cellStyle;
				if (!A_1.IsStyleDefault)
				{
					cellStyle = A_1.Style;
				}
				else
				{
					cellStyle = null;
				}
				CellStyle cellStyle2;
				if (!A_2.IsStyleDefault)
				{
					cellStyle2 = A_2.Style;
				}
				else
				{
					cellStyle2 = null;
				}
				CellStyle a_;
				if (A_0 == RowColumnResolutionMethod.RowOverColumn)
				{
					a_ = CellStyle.a(cellStyle, cellStyle2);
				}
				else
				{
					a_ = CellStyle.a(cellStyle2, cellStyle);
				}
				A_4 = CellStyle.a(A_4, a_);
			}
			return A_4;
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x00041390 File Offset: 0x00040390
		private static CellStyle a(CellStyle A_0, CellStyle A_1)
		{
			if (A_0 == null)
			{
				return A_1;
			}
			if (A_1 == null)
			{
				return A_0;
			}
			CellStyle cellStyle;
			if (A_0.Element.d())
			{
				cellStyle = new CellStyle(A_0, A_0.Element.b());
			}
			else
			{
				cellStyle = A_0;
			}
			cellStyle.a(A_1);
			return cellStyle;
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x000413D4 File Offset: 0x000403D4
		internal static CellStyle a(ExcelWorksheet A_0, int A_1, int A_2, d5 A_3, object A_4, CellStyle A_5)
		{
			ExcelFile excelFile = A_0.ParentExcelFile;
			A_5 = CellStyle.a(excelFile.RowColumnResolutionMethod, A_0.Rows[A_1], A_0.Columns[A_2], A_3, A_5);
			CellStyle.a(A_4, ref A_5, excelFile);
			if (A_5 != null && !A_5.Element.d())
			{
				excelFile.CellStyleCache.a();
			}
			return A_5;
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x0004143C File Offset: 0x0004043C
		private static void a(object A_0, ref CellStyle A_1, ExcelFile A_2)
		{
			if (A_0 is DateTime && (A_1 == null || A_1.NumberFormat == null || A_1.NumberFormat.Length == 0))
			{
				if (A_1 == null)
				{
					A_1 = new CellStyle(A_2.CellStyleCache);
				}
				else if (A_1.Element.d())
				{
					A_1 = new CellStyle(A_1, A_1.Element.b());
				}
				A_1.NumberFormat = "yyyy-m-d hh:mm";
			}
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x000414B0 File Offset: 0x000404B0
		internal static object a(object A_0, CellStyle A_1, bool A_2)
		{
			if (A_1 != null && (A_0 is double || A_0 is int))
			{
				int f = A_1.Element.a.f;
				if ((f >= 14 && f <= 22) || d7.b(A_1.Element.m))
				{
					if (A_0 is int)
					{
						A_0 = (double)((int)A_0);
					}
					A_0 = ExcelCell.ConvertExcelNumberToDateTime((double)A_0, A_2);
				}
			}
			return A_0;
		}

		// Token: 0x040006CE RID: 1742
		private d0 a;

		// Token: 0x040006CF RID: 1743
		internal d0.a b;
	}
}
