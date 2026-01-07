using System;
using Aspose.Words.Tables;

namespace Aspose.Words.NS061
{
	// Token: 0x020004BF RID: 1215
	internal class c000536
	{
		// Token: 0x06002BDB RID: 11227 RVA: 0x000FC754 File Offset: 0x000FA954
		internal c000536(c000536 parentBuilder)
		{
			this.f001940 = parentBuilder;
			if (parentBuilder != null)
			{
				this.f001942 = this.p0003b5.p0003bd;
				this.f001943 = this.p0003b5.p0003bd;
			}
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x000FC788 File Offset: 0x000FA988
		internal void m0001cf(Row p0)
		{
			this.f000161 = null;
			double p = Math.Max(p0.RowFormat.LeftIndent, 0.0);
			this.f0013eb = c000536.m000de5(p);
		}

		// Token: 0x06002BDD RID: 11229 RVA: 0x000FC7C4 File Offset: 0x000FA9C4
		internal void m0001d0()
		{
			this.f001942 = this.f001943;
		}

		// Token: 0x06002BDE RID: 11230 RVA: 0x000FC7D4 File Offset: 0x000FA9D4
		internal void m0003c2(Cell p0)
		{
			this.f000161 = p0;
			if (this.m000dde())
			{
				return;
			}
			this.p0003b5.p0003bd = this.f001942;
		}

		// Token: 0x06002BDF RID: 11231 RVA: 0x000FC7F8 File Offset: 0x000FA9F8
		internal void m0003c3()
		{
			if (this.m000dde())
			{
				return;
			}
			this.f0013eb += this.m000de3();
			this.f001943 = Math.Max(this.f001943, this.p0003b5.p0003bd);
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x000FC834 File Offset: 0x000FAA34
		private bool m000dde()
		{
			return this.f000161.CellFormat.HorizontalMerge == CellMerge.Previous || this.f000161.CellFormat.VerticalMerge == CellMerge.Previous;
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x000FC860 File Offset: 0x000FAA60
		internal void m000ddf(string p0)
		{
			SaveOptions saveOptions = this.f000161.m000c30().SaveOptions;
			if (p0 == saveOptions.TxtExportParagraphBreak)
			{
				this.f001941.p0003bd++;
				return;
			}
			if (p0.Length <= this.p0003b8)
			{
				this.m000de2(p0);
				return;
			}
			this.m000de0(p0);
		}

		// Token: 0x06002BE2 RID: 11234 RVA: 0x000FC8C0 File Offset: 0x000FAAC0
		private void m000de0(string p0)
		{
			int num;
			for (int i = 0; i < p0.Length; i += num)
			{
				num = this.m000de1(p0, i);
				string p = p0.Substring(i, num);
				this.m000de2(p);
				this.p0003b5.p0003bd++;
			}
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x000FC90C File Offset: 0x000FAB0C
		private int m000de1(string p0, int p1)
		{
			int num = 0;
			int num2 = Math.Min(p0.Length - p1, this.p0003b8);
			bool flag = !char.IsWhiteSpace(p0[p1]);
			for (int i = 0; i < num2; i++)
			{
				int num3 = p1 + i;
				char c = p0[num3];
				if (char.IsWhiteSpace(c))
				{
					if (flag)
					{
						num = num3;
						flag = false;
					}
				}
				else
				{
					flag = true;
				}
			}
			int result;
			if (num == 0)
			{
				result = num2;
			}
			else
			{
				result = num - p1;
			}
			return result;
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x000FC980 File Offset: 0x000FAB80
		private void m000de2(string p0)
		{
			if (this.p0003b6 < 0)
			{
				this.f001941.p0003bc.Append(' ', -this.p0003b6);
			}
			this.p0003b5.p0003bc.Append(p0);
		}

		// Token: 0x06002BE5 RID: 11237 RVA: 0x000FC9B8 File Offset: 0x000FABB8
		private int m000de3()
		{
			if (this.f000161 == null)
			{
				return 0;
			}
			double p = this.m000de4();
			return Math.Max(c000536.m000de5(p), 1);
		}

		// Token: 0x06002BE6 RID: 11238 RVA: 0x000FC9E4 File Offset: 0x000FABE4
		private double m000de4()
		{
			CellFormat cellFormat = this.f000161.CellFormat;
			if (cellFormat.HorizontalMerge == CellMerge.None)
			{
				return cellFormat.Width;
			}
			double num = cellFormat.Width;
			for (Node nextSibling = this.f000161.NextSibling; nextSibling != null; nextSibling = nextSibling.NextSibling)
			{
				Cell cell = (Cell)nextSibling;
				if (cell.CellFormat.HorizontalMerge != CellMerge.Previous)
				{
					break;
				}
				num += cell.CellFormat.Width;
			}
			return num;
		}

		// Token: 0x06002BE7 RID: 11239 RVA: 0x000FCA50 File Offset: 0x000FAC50
		private static int m000de5(double p0)
		{
			return (int)(p0 / 8.0);
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06002BE8 RID: 11240 RVA: 0x000FCA60 File Offset: 0x000FAC60
		internal c000538 p0003b5
		{
			get
			{
				if (this.f001941 == null)
				{
					this.f001941 = ((this.f001940 != null) ? this.f001940.p0003b5 : new c000538());
				}
				return this.f001941;
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06002BE9 RID: 11241 RVA: 0x000FCA90 File Offset: 0x000FAC90
		private int p0003b6
		{
			get
			{
				return this.p0003b5.p0003bc.Length - this.p0003b9;
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06002BEA RID: 11242 RVA: 0x000FCAAC File Offset: 0x000FACAC
		private int p0003b7
		{
			get
			{
				return Math.Max(this.p0003b6, 0);
			}
		}

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06002BEB RID: 11243 RVA: 0x000FCABC File Offset: 0x000FACBC
		private int p0003b8
		{
			get
			{
				return this.m000de3() - this.p0003b7;
			}
		}

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06002BEC RID: 11244 RVA: 0x000FCACC File Offset: 0x000FACCC
		private int p0003b9
		{
			get
			{
				return this.p0003ba + this.f0013eb;
			}
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x06002BED RID: 11245 RVA: 0x000FCADC File Offset: 0x000FACDC
		private int p0003ba
		{
			get
			{
				if (this.f001940 == null)
				{
					return 0;
				}
				return this.f001940.p0003b9;
			}
		}

		// Token: 0x040023C1 RID: 9153
		private const double f00193f = 8.0;

		// Token: 0x040023C2 RID: 9154
		private readonly c000536 f001940;

		// Token: 0x040023C3 RID: 9155
		private c000538 f001941;

		// Token: 0x040023C4 RID: 9156
		private Cell f000161;

		// Token: 0x040023C5 RID: 9157
		private int f0013eb;

		// Token: 0x040023C6 RID: 9158
		private int f001942;

		// Token: 0x040023C7 RID: 9159
		private int f001943;
	}
}
