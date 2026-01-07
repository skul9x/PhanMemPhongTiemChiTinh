using System;
using Aspose.Words.NS013;
using Aspose.Words.Tables;

namespace Aspose.Words.NS015
{
	// Token: 0x0200022C RID: 556
	internal class c000142
	{
		// Token: 0x0600131F RID: 4895 RVA: 0x0004EBE0 File Offset: 0x0004CDE0
		private c000142()
		{
		}

		// Token: 0x06001320 RID: 4896 RVA: 0x0004EBE8 File Offset: 0x0004CDE8
		internal static void m00001a(c0000d6 p0, CompositeNode p1)
		{
			c000142.m00001a(p0, p1, null);
		}

		// Token: 0x06001321 RID: 4897 RVA: 0x0004EBF4 File Offset: 0x0004CDF4
		internal static void m00001a(c0000d6 p0, CompositeNode p1, c000160 p2)
		{
			p0.p00008f = null;
			c000142.m0003dc(p0);
			c000160 c = (c000160)p0.p00008c.get_p000013(p0.p00008f, "table", p0.p000091, true);
			if (c == null)
			{
				c = p2;
			}
			if (c == null)
			{
				c = new c000160();
			}
			c000146 c2 = new c000146();
			c000142.m0003dd(p0, c, c2);
			c2.m0003e2();
			Table newChild = c000142.m0003db(p0, c, c2);
			if (p1 is Paragraph)
			{
				p1.ParentNode.InsertBefore(newChild, p1);
				return;
			}
			p1.AppendChild(newChild);
		}

		// Token: 0x06001322 RID: 4898 RVA: 0x0004EC7C File Offset: 0x0004CE7C
		private static Table m0003db(c0000d6 p0, c000160 p1, c000146 p2)
		{
			Table table = new Table(p0.p00001f);
			foreach (object obj in p2)
			{
				c000147 c = (c000147)obj;
				Cell cell = new Cell(p0.p00001f);
				Row row = null;
				if (table.Rows.Count != 0)
				{
					row = table.LastRow;
					cell = row.FirstCell;
				}
				table.Rows.Add(new Row(p0.p00001f, c.p0000ba));
				for (int i = 0; i < c.Count; i++)
				{
					c000145 c2 = c.get_p000013(i);
					if (c2.p000036 == null)
					{
						c2.p000036 = (Cell)cell.Clone(false);
						if (c2.p0000b8 == CellMerge.Previous && row != null && row.Cells[i] != null)
						{
							c2.p000036.CellFormat.Width = row.Cells[i].CellFormat.Width;
						}
						if (c2.p0000b7 == CellMerge.Previous)
						{
							c2.p000036.CellFormat.Width = 0.0;
						}
					}
					else if (c2.p0000b7 != CellMerge.Previous)
					{
						int num = 0;
						for (int j = 0; j < c2.p0000b5; j++)
						{
							if (p1 != null && i + j < p1.p0000e0.Count)
							{
								c000169 c3 = p1.p0000e0.get_p000013(i + j);
								if (c3 != null)
								{
									num += c3.p0000e1;
								}
							}
						}
						c2.p000036.CellFormat.Width = c00026e.m000806(num);
					}
					c2.p000036.CellFormat.HorizontalMerge = c2.p0000b7;
					c2.p000036.CellFormat.VerticalMerge = c2.p0000b8;
					table.LastRow.Cells.Add(c2.p000036);
					cell = c2.p000036;
				}
				if (c.get_p000013(0).p0000b8 == CellMerge.Previous && row != null)
				{
					table.LastRow.p0000ba.p0005d3 = row.p0000ba.p0005d3;
				}
				for (int k = 1; k < c.p0000bb; k++)
				{
					table.Rows.Add(table.LastRow.Clone(true));
				}
			}
			if (p1 != null)
			{
				foreach (object obj2 in table.Rows)
				{
					Row row2 = (Row)obj2;
					row2.RowFormat.Alignment = p1.p0000df;
				}
			}
			return table;
		}

		// Token: 0x06001323 RID: 4899 RVA: 0x0004EF70 File Offset: 0x0004D170
		private static void m0003dc(c0000d6 p0)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000881())
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "style-name")
				{
					p0.p00008f = p00008b.p000158;
				}
			}
		}

		// Token: 0x06001324 RID: 4900 RVA: 0x0004EFB4 File Offset: 0x0004D1B4
		private static void m0003dd(c0000d6 p0, c000160 p1, c000146 p2)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("table"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null)
				{
					if (p0001e == "table-column")
					{
						c000143.m00001a(p0, p1);
						continue;
					}
					if (p0001e == "table-columns")
					{
						c000142.m0003de(p0, p1);
						continue;
					}
					if (p0001e == "table-row")
					{
						c000134.m00001a(p0, p2, p1);
						continue;
					}
					if (p0001e == "table-header-rows")
					{
						c000142.m0003df(p0, p1, p2);
						continue;
					}
				}
				p00008b.m00087d();
			}
		}

		// Token: 0x06001325 RID: 4901 RVA: 0x0004F04C File Offset: 0x0004D24C
		private static void m0003de(c0000d6 p0, c000160 p1)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("table-columns"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "table-column")
				{
					c000143.m00001a(p0, p1);
				}
				else
				{
					p00008b.m00087d();
				}
			}
		}

		// Token: 0x06001326 RID: 4902 RVA: 0x0004F098 File Offset: 0x0004D298
		private static void m0003df(c0000d6 p0, c000160 p1, c000146 p2)
		{
			c0000dc p00008b = p0.p00008b;
			while (p00008b.m000238("table-header-rows"))
			{
				string p0001e;
				if ((p0001e = p00008b.p0001e3) != null && p0001e == "table-row")
				{
					c000134.m00001a(p0, p2, p1, true);
				}
				else
				{
					p00008b.m00087d();
				}
			}
		}
	}
}
