using System;
using System.Collections;
using Aspose.Words.NS013;
using Aspose.Words.NS034;
using Aspose.Words.NS044;
using Aspose.Words.Tables;

namespace Aspose.Words.NS062
{
	// Token: 0x020004E1 RID: 1249
	internal class c000559
	{
		// Token: 0x06002D4C RID: 11596 RVA: 0x001068B8 File Offset: 0x00104AB8
		internal c000559(c000539 writer)
		{
			this.f0000c2 = writer;
			this.f001969 = new c000544(this.f0000c2);
		}

		// Token: 0x06002D4D RID: 11597 RVA: 0x001068E4 File Offset: 0x00104AE4
		internal VisitorAction m000e77(Table p0)
		{
			c00053c p = this.f0000c2.p000277;
			if (this.f0000c2.p0002da)
			{
				return VisitorAction.Continue;
			}
			if (!p0.HasChildNodes)
			{
				return VisitorAction.SkipThisNode;
			}
			this.f0019de.Push(new c000363(p0, true, false));
			if (!this.m000e84(p0))
			{
				return VisitorAction.Continue;
			}
			this.p0003d9.m000a1d();
			int[] array = this.p0003d9.m000a22();
			Row firstRow = p0.FirstRow;
			int num = c000559.m000e78(firstRow.p0000ba.p0000c6, firstRow.FirstCell.p000180.p0000c6);
			int num2 = c000559.m000e78(firstRow.p0000ba.p0000c7, firstRow.LastCell.p000180.p0000c7);
			string p2 = c000158.m000403(this.p0003d9.p00026e + (num + num2) / 2);
			if (this.f0000c2.p0003c0)
			{
				this.f001969.m000e2d(this.m000e7e(), "table");
				this.f001969.m000e2b();
				p.m000708("style:table-properties");
				p.m000a3a("table:align", c000159.m000454(this.p0003d9.p000269.p000272.RowFormat.Alignment));
				p.m000a3a("style:width", p2);
				p.m000a3a("fo:margin-left", this.m000e82());
				p.m000709();
				p.m000709();
				for (int i = 0; i < array.Length; i++)
				{
					this.f001969.m000e2d(this.m000e7f(), "table-column");
					p.m000a37("style:table-column-properties", new object[]
					{
						"style:column-width",
						c000158.m000403(array[i])
					});
					p.m000709();
				}
			}
			if (this.f0000c2.p0003c1)
			{
				p.m000a38("table:table", new object[]
				{
					"table:style-name",
					this.m000e7e()
				});
				for (int j = 0; j < array.Length; j++)
				{
					p.m000a37("table:table-column", new object[]
					{
						"table:style-name",
						this.m000e7f()
					});
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002D4E RID: 11598 RVA: 0x00106B14 File Offset: 0x00104D14
		private static int m000e78(Border p0, Border p1)
		{
			Border border;
			if (p1 != null)
			{
				border = p1;
			}
			else
			{
				if (p0 == null)
				{
					return 0;
				}
				border = p0;
			}
			return c000158.m00040b((double)border.p0000e6);
		}

		// Token: 0x06002D4F RID: 11599 RVA: 0x00106B40 File Offset: 0x00104D40
		internal VisitorAction m000e79(Table p0)
		{
			if (this.f0000c2.p0002da)
			{
				return VisitorAction.Continue;
			}
			if (this.m000e84(p0) && this.f0000c2.p0003c1)
			{
				this.f0000c2.p000277.m000709();
			}
			this.f0019de.Pop();
			this.f0000c2.m000deb(p0, null);
			return VisitorAction.Continue;
		}

		// Token: 0x06002D50 RID: 11600 RVA: 0x00106B9C File Offset: 0x00104D9C
		internal VisitorAction m000e7a(Row p0)
		{
			c00053c p = this.f0000c2.p000277;
			if (!this.m000e84(p0.ParentTable))
			{
				return VisitorAction.Continue;
			}
			this.p0003d9.m000a1f();
			if (this.f0000c2.p0003c0)
			{
				this.f001969.m000e2d(this.m000e80(), "table-row");
				p.m000708("style:table-row-properties");
				p.m000a3a("style:min-row-height", c000158.m000403(p0.p0000ba.p0000b3));
				if (!p0.p0000ba.p0006a9)
				{
					p.m000a3a("fo:keep-together", "always");
				}
				p.m000709();
				p.m000709();
			}
			if (this.f0000c2.p0003c1)
			{
				if (p0.p0000ba.p0006aa)
				{
					p.m000708("table:table-header-rows");
				}
				p.m000a38("table:table-row", new object[]
				{
					"table:style-name",
					this.m000e80()
				});
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002D51 RID: 11601 RVA: 0x00106C94 File Offset: 0x00104E94
		internal VisitorAction m000e7b(Row p0)
		{
			c00053c p = this.f0000c2.p000277;
			if (this.m000e84(p0.ParentTable) && this.f0000c2.p0003c1)
			{
				p.m000709();
				if (p0.p0000ba.p0006aa)
				{
					p.m000709();
				}
			}
			this.p0003d9.m000a1e();
			this.f0000c2.m000deb(p0, null);
			return VisitorAction.Continue;
		}

		// Token: 0x06002D52 RID: 11602 RVA: 0x00106CFC File Offset: 0x00104EFC
		internal VisitorAction m000e7c(Cell p0)
		{
			c00053c p = this.f0000c2.p000277;
			if (p0.p000180.p0006b2)
			{
				this.f0000c2.m000bf7();
				return VisitorAction.Continue;
			}
			if (!this.m000e84(p0.p00063e))
			{
				return VisitorAction.Continue;
			}
			if (this.f0000c2.p0003c0)
			{
				this.f001969.m000e2d(this.m000e81(), "table-cell");
				c00055a c00055a = new c00055a(this.f0000c2);
				c00055a.m000006(p0);
				p.m000709();
			}
			if (this.f0000c2.p0003c1 && this.p0003d9.p00026f != null)
			{
				p.m000708("table:table-cell");
				string p2 = this.m000e81();
				p.m000a3a("table:style-name", p2);
				if (this.p0003d9.p00026f.p0000b5 > 1)
				{
					p.m000a3a("table:number-columns-spanned", this.p0003d9.p00026f.p0000b5);
				}
				if (this.p0003d9.p00026f.p0000b6 > 1)
				{
					p.m000a3a("table:number-rows-spanned", this.p0003d9.p00026f.p0000b6);
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002D53 RID: 11603 RVA: 0x00106E18 File Offset: 0x00105018
		internal VisitorAction m000e7d(Cell p0)
		{
			c00053c p = this.f0000c2.p000277;
			if (p0.p000180.p0006b2)
			{
				this.f0000c2.m000bf8();
				return VisitorAction.Continue;
			}
			if (this.f0000c2.p0002da)
			{
				return VisitorAction.Continue;
			}
			if (this.m000e84(p0.p00063e) && this.f0000c2.p0003c1)
			{
				p.m000709();
			}
			this.p0003d9.m000a20();
			this.f0000c2.m000deb(p0, null);
			return VisitorAction.Continue;
		}

		// Token: 0x06002D54 RID: 11604 RVA: 0x00106E94 File Offset: 0x00105094
		internal string m000e7e()
		{
			return string.Format("Table{0}", ++this.f0000c2.p0003c9);
		}

		// Token: 0x06002D55 RID: 11605 RVA: 0x00106EC8 File Offset: 0x001050C8
		internal string m000e7f()
		{
			return string.Format("Column{0}", ++this.f0000c2.p000037);
		}

		// Token: 0x06002D56 RID: 11606 RVA: 0x00106EFC File Offset: 0x001050FC
		internal string m000e80()
		{
			return string.Format("Row{0}", ++this.f0000c2.p0003ca);
		}

		// Token: 0x06002D57 RID: 11607 RVA: 0x00106F30 File Offset: 0x00105130
		internal string m000e81()
		{
			return string.Format("Cell{0}", ++this.f0000c2.p0003cb);
		}

		// Token: 0x06002D58 RID: 11608 RVA: 0x00106F64 File Offset: 0x00105164
		private string m000e82()
		{
			Row p = this.p0003d9.p000269.p000272;
			switch (p.RowFormat.Alignment)
			{
			case RowAlignment.Center:
				return c000158.m000403((c00026e.m00040b(this.m000e83()) - this.p0003d9.p00026e) / 2);
			case RowAlignment.Right:
				return c000158.m000403(c00026e.m00040b(this.m000e83()) - this.p0003d9.p00026e);
			default:
				return c000158.m00040d(c000158.m000409(this.p0003d9.m000a23(0)) - ((this.p0003d9.p00026d.FirstRow.p0000ba.p0000c6 != null) ? (c000158.m000408((double)this.p0003d9.p00026d.FirstRow.p0000ba.p0000c6.p0000e6) / 2.0) : 0.0));
			}
		}

		// Token: 0x06002D59 RID: 11609 RVA: 0x00107054 File Offset: 0x00105254
		private double m000e83()
		{
			Table p00026d = this.p0003d9.p00026d;
			if (p00026d.ParentNode.NodeType == NodeType.Cell)
			{
				Cell cell = (Cell)this.p0003d9.p00026d.ParentNode;
				CellFormat cellFormat = cell.CellFormat;
				return cellFormat.Width - cellFormat.LeftPadding - cellFormat.RightPadding;
			}
			Section section = (Section)p00026d.GetAncestor(typeof(Section));
			PageSetup pageSetup = section.PageSetup;
			return pageSetup.PageWidth - pageSetup.LeftMargin - pageSetup.RightMargin;
		}

		// Token: 0x06002D5A RID: 11610 RVA: 0x001070E4 File Offset: 0x001052E4
		private bool m000e84(Table p0)
		{
			bool flag = p0.ParentNode is HeaderFooter;
			return (this.f0000c2.p0003bf && !flag) || ((this.f0000c2.p0003c2 == enum00054d.f0019d8 || this.f0000c2.p0003c2 == enum00054d.f0019d9) && flag);
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06002D5B RID: 11611 RVA: 0x00107134 File Offset: 0x00105334
		private c000363 p0003d9
		{
			get
			{
				return this.f0019de.Peek() as c000363;
			}
		}

		// Token: 0x040024B5 RID: 9397
		private readonly c000539 f0000c2;

		// Token: 0x040024B6 RID: 9398
		private readonly Stack f0019de = new Stack();

		// Token: 0x040024B7 RID: 9399
		private readonly c000544 f001969;
	}
}
