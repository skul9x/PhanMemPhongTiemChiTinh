using System;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000159 RID: 345
	public class ExcelComment
	{
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x06000B29 RID: 2857 RVA: 0x00043D32 File Offset: 0x00042D32
		// (set) Token: 0x06000B2A RID: 2858 RVA: 0x00043D3F File Offset: 0x00042D3F
		public string Text
		{
			get
			{
				return this.a.e();
			}
			set
			{
				this.a.a(value);
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x00043D4D File Offset: 0x00042D4D
		// (set) Token: 0x06000B2C RID: 2860 RVA: 0x00043D5A File Offset: 0x00042D5A
		public string Author
		{
			get
			{
				return this.a.g();
			}
			set
			{
				this.a.b(value);
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x00043D68 File Offset: 0x00042D68
		// (set) Token: 0x06000B2E RID: 2862 RVA: 0x00043D75 File Offset: 0x00042D75
		public bool IsVisible
		{
			get
			{
				return this.a.h();
			}
			set
			{
				this.a.a(value);
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x00043D84 File Offset: 0x00042D84
		// (set) Token: 0x06000B30 RID: 2864 RVA: 0x00043DF8 File Offset: 0x00042DF8
		public AnchorCell TopLeftCell
		{
			get
			{
				dk dk = this.Shape;
				if (this.b != null)
				{
					return new AnchorCell(this.b.Columns[dk.j()], this.b.Rows[dk.r()], (long)((double)dk.k() * 9520.5), (long)((double)dk.p() * 9520.5));
				}
				return null;
			}
			set
			{
				dk dk = this.Shape;
				if (value == null)
				{
					this.b = null;
					dk.j = false;
					return;
				}
				this.b = value.Column.Parent.Parent;
				dk.i(value.Column.Index);
				dk.j(Convert.ToInt32((double)value.ColumnOffset / 9520.5));
				dk.l(value.Row.Index);
				dk.g(Convert.ToInt32((double)value.RowOffset / 9520.5));
				dk.j = true;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x00043E98 File Offset: 0x00042E98
		// (set) Token: 0x06000B32 RID: 2866 RVA: 0x00043F0C File Offset: 0x00042F0C
		public AnchorCell BottomRightCell
		{
			get
			{
				dk dk = this.Shape;
				if (this.b != null)
				{
					return new AnchorCell(this.b.Columns[dk.n()], this.b.Rows[dk.s()], (long)((double)dk.q() * 9520.5), (long)((double)dk.l() * 9520.5));
				}
				return null;
			}
			set
			{
				dk dk = this.Shape;
				if (value == null)
				{
					this.b = null;
					dk.j = false;
					return;
				}
				this.b = value.Column.Parent.Parent;
				dk.m(value.Column.Index);
				dk.k(Convert.ToInt32((double)value.ColumnOffset / 9520.5));
				dk.f(value.Row.Index);
				dk.h(Convert.ToInt32((double)value.RowOffset / 9520.5));
				dk.j = true;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000B33 RID: 2867 RVA: 0x00043FA9 File Offset: 0x00042FA9
		// (set) Token: 0x06000B34 RID: 2868 RVA: 0x00043FB1 File Offset: 0x00042FB1
		internal dk Shape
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

		// Token: 0x06000B35 RID: 2869 RVA: 0x00043FBA File Offset: 0x00042FBA
		internal ExcelComment(ExcelWorksheet A_0)
		{
			this.b = A_0;
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x00043FC9 File Offset: 0x00042FC9
		internal void b(int A_0)
		{
			this.a.c((int)((ushort)A_0));
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x00043FD8 File Offset: 0x00042FD8
		internal void a(int A_0)
		{
			this.a.d((int)((ushort)A_0));
		}

		// Token: 0x040007B7 RID: 1975
		private dk a;

		// Token: 0x040007B8 RID: 1976
		internal ExcelWorksheet b;
	}
}
