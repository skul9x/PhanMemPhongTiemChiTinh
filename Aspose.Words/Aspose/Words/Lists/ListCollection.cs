using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS026;

namespace Aspose.Words.Lists
{
	// Token: 0x02000069 RID: 105
	public class ListCollection : IEnumerable
	{
		// Token: 0x060005EE RID: 1518 RVA: 0x0000E154 File Offset: 0x0000C354
		internal ListCollection(DocumentBase document)
		{
			this.f0000cf = document;
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0000E184 File Offset: 0x0000C384
		public IEnumerator GetEnumerator()
		{
			return this.f000b85.GetEnumerator();
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0000E194 File Offset: 0x0000C394
		public List Add(ListTemplate template)
		{
			return c0000ac.m00019e(this, template);
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0000E1A0 File Offset: 0x0000C3A0
		public List Add(Style listStyle)
		{
			if (listStyle == null)
			{
				throw new ArgumentNullException("listStyle");
			}
			if (listStyle.Document != this.Document)
			{
				throw new ArgumentException(string.Intern("The list style belongs to a different document."));
			}
			if (listStyle.Type != StyleType.List)
			{
				throw new ArgumentException(string.Intern("The style is not a list style."));
			}
			List list = this.AddCopy(listStyle.List);
			list.p0002f4.p00019f = listStyle.p0002ee;
			return list;
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0000E218 File Offset: 0x0000C418
		public List AddCopy(List srcList)
		{
			if (srcList == null)
			{
				throw new ArgumentNullException("srcList");
			}
			List list;
			if (this.Document == srcList.Document)
			{
				list = srcList.m0000f3(this.f0000cf, this.m000c23());
				this.m000c18(list);
				c000236 c = srcList.p0002f4.m0000f3(this.Document, this.m000c22());
				this.m000c19(c);
				list.p00019a = c.p00019a;
			}
			else
			{
				c000293 p = new c000293(srcList.Document, this.Document, ImportFormatMode.UseDestinationStyles);
				list = this.m000c14(this.m000c1f(p, srcList.ListId, false));
			}
			list.p0002f4.p00019f = 4095;
			return list;
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0000E2C4 File Offset: 0x0000C4C4
		public List GetListByListId(int listId)
		{
			int num = listId - 1;
			if (num < 0 || num >= this.Count)
			{
				return null;
			}
			return this[num];
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0000E2EC File Offset: 0x0000C4EC
		internal List m000c14(int p0)
		{
			if (this.Count == 0)
			{
				this.m000c16(enum0001cf.f00098f);
			}
			int num = p0 - 1;
			if (num < 0)
			{
				num = 0;
			}
			else if (num >= this.Count)
			{
				num = this.Count - 1;
			}
			return this[num];
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0000E330 File Offset: 0x0000C530
		internal List m000c15(int p0)
		{
			List list = this.Document.Lists.m000c14(p0);
			if (list.IsListStyleReference)
			{
				return list.Style.List;
			}
			return list;
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0000E364 File Offset: 0x0000C564
		internal List m000c16(enum0001cf p0)
		{
			c000236 c = this.m000c17(p0, this.m000c22());
			List list = new List(this.f0000cf, this.m000c23());
			list.p00019a = c.p00019a;
			this.m000c18(list);
			return list;
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x0000E3A8 File Offset: 0x0000C5A8
		private c000236 m000c17(enum0001cf p0, int p1)
		{
			c000236 c = new c000236(this.f0000cf, p1, p0, p1);
			this.m000c19(c);
			return c;
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0000E3D0 File Offset: 0x0000C5D0
		internal void m000c18(List p0)
		{
			this.f000b85.Add(p0);
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x0000E3E0 File Offset: 0x0000C5E0
		internal void m000c19(c000236 p0)
		{
			this.f0015d5.Add(p0);
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x0000E3F0 File Offset: 0x0000C5F0
		internal c000236 m000c1a(int p0)
		{
			return (c000236)this.f0015d5[p0];
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0000E404 File Offset: 0x0000C604
		internal c000236 m000c1b(int p0)
		{
			int num = this.m000c1c(p0);
			if (num >= 0)
			{
				return this.m000c1a(num);
			}
			if (this.p0002f5 > 0)
			{
				return this.m000c1a(0);
			}
			return this.m000c17(enum0001cf.f00098f, p0);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0000E440 File Offset: 0x0000C640
		internal int m000c1c(int p0)
		{
			for (int i = 0; i < this.p0002f5; i++)
			{
				if (this.m000c1a(i).p00019a == p0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0000E470 File Offset: 0x0000C670
		internal c000236 m000c1d(int p0)
		{
			return this.m000c14(p0).p0002f4;
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0000E480 File Offset: 0x0000C680
		internal ListLevel m000c1e(int p0, int p1)
		{
			c000236 c = this.m000c1d(p0);
			return c.p0001a0.m000c1e(p1);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0000E4A4 File Offset: 0x0000C6A4
		internal ListCollection m0000f3(DocumentBase p0)
		{
			ListCollection listCollection = (ListCollection)base.MemberwiseClone();
			listCollection.f0000cf = p0;
			listCollection.f000b85 = new ArrayList();
			foreach (object obj in this.f000b85)
			{
				List list = (List)obj;
				listCollection.m000c18(list.m0000f3(p0, list.ListId));
			}
			listCollection.f0015d5 = new ArrayList();
			foreach (object obj2 in this.f0015d5)
			{
				c000236 c = (c000236)obj2;
				listCollection.m000c19(c.m0000f3(p0, c.p00019a));
			}
			listCollection.f0015d6 = new ArrayList();
			foreach (object obj3 in this.f0015d6)
			{
				Shape shape = (Shape)obj3;
				Shape shape2 = (Shape)shape.Clone(true);
				shape2.m000c36(p0);
				listCollection.m000c24(shape2);
			}
			return listCollection;
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0000E608 File Offset: 0x0000C808
		internal int m000c1f(c000293 p0, int p1)
		{
			return this.m000c1f(p0, p1, true);
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0000E614 File Offset: 0x0000C814
		private int m000c1f(c000293 p0, int p1, bool p2)
		{
			if (p0.p0001de.Contains(p1))
			{
				return (int)p0.p0001de[p1];
			}
			List listByListId = p0.p0001da.GetListByListId(p1);
			if (listByListId == null)
			{
				return 0;
			}
			List list = listByListId.m0000f3(this.f0000cf, this.m000c23());
			this.m000c18(list);
			p0.p0001de.Add(p1, list.ListId);
			if (p0.p0001df.Contains(listByListId.p00019a))
			{
				list.p00019a = (int)p0.p0001df[listByListId.p00019a];
			}
			else
			{
				c000236 c = listByListId.p0002f4.m0000f3(this.f0000cf, this.m000c22());
				this.m000c19(c);
				list.p00019a = c.p00019a;
				p0.p0001df.Add(listByListId.p00019a, list.p00019a);
				if (p2 && listByListId.Style != null)
				{
					Style style = p0.p0001d9.m000c43(p0, listByListId.Style);
					c.p00019f = style.p0002ee;
				}
				for (int i = 0; i < listByListId.ListLevels.Count; i++)
				{
					ListLevel p3 = listByListId.ListLevels[i];
					ListLevel p4 = list.ListLevels[i];
					ListCollection.m000c20(p0, p3, p4);
					ListCollection.m000c21(p0, p3, p4);
				}
			}
			return list.ListId;
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0000E79C File Offset: 0x0000C99C
		private static void m000c20(c000293 p0, ListLevel p1, ListLevel p2)
		{
			Style linkedStyle = p1.LinkedStyle;
			if (linkedStyle != null)
			{
				Style linkedStyle2;
				if (linkedStyle.Type == StyleType.Paragraph)
				{
					linkedStyle2 = p0.p0001d7.Styles.m000c43(p0, linkedStyle);
				}
				else
				{
					linkedStyle2 = null;
				}
				p2.LinkedStyle = linkedStyle2;
			}
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0000E7DC File Offset: 0x0000C9DC
		private static void m000c21(c000293 p0, ListLevel p1, ListLevel p2)
		{
			if (!p1.p0002f9)
			{
				return;
			}
			if (p0.p0001e0.Contains(p1.p0002f8))
			{
				p2.p0002f8 = (int)p0.p0001e0[p1.p0002f8];
				return;
			}
			Shape p0002fa = p1.p0002fa;
			Shape p3 = (Shape)p0.p0001d7.ImportNode(p0002fa, true);
			p2.p0002f8 = p0.p0001db.m000c24(p3);
			p0.p0001e0.Add(p1.p0002f8, p2.p0002f8);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0000E87C File Offset: 0x0000CA7C
		private int m000c22()
		{
			int num = (this.p0002f5 > 0) ? this.m000c1a(this.p0002f5 - 1).p00019a : 0;
			return num + 1;
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0000E8AC File Offset: 0x0000CAAC
		private int m000c23()
		{
			return this.Count + 1;
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000606 RID: 1542 RVA: 0x0000E8B8 File Offset: 0x0000CAB8
		public int Count
		{
			get
			{
				return this.f000b85.Count;
			}
		}

		// Token: 0x1700024F RID: 591
		public List this[int index]
		{
			get
			{
				return (List)this.f000b85[index];
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x0000E8DC File Offset: 0x0000CADC
		public DocumentBase Document
		{
			get
			{
				return this.f0000cf;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x0000E8E4 File Offset: 0x0000CAE4
		internal int p0002f5
		{
			get
			{
				return this.f0015d5.Count;
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x0000E8F4 File Offset: 0x0000CAF4
		internal int p0002f6
		{
			get
			{
				return this.f0015d6.Count;
			}
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x0000E904 File Offset: 0x0000CB04
		internal int m000c24(Shape p0)
		{
			if (p0 == null)
			{
				throw new ArgumentNullException("shape");
			}
			if (p0.ParentNode != null)
			{
				throw new ArgumentException(string.Intern("The picture bullet shape must have no parent node."));
			}
			if (p0.Document != this.f0000cf)
			{
				throw new ArgumentException(string.Intern("The picture bullet shape must belong to this document."));
			}
			p0.p000621 = true;
			return this.f0015d6.Add(p0);
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x0000E96C File Offset: 0x0000CB6C
		internal Shape m000c25(int p0)
		{
			return (Shape)this.f0015d6[p0];
		}

		// Token: 0x04000382 RID: 898
		private DocumentBase f0000cf;

		// Token: 0x04000383 RID: 899
		private ArrayList f000b85 = new ArrayList();

		// Token: 0x04000384 RID: 900
		private ArrayList f0015d5 = new ArrayList();

		// Token: 0x04000385 RID: 901
		private ArrayList f0015d6 = new ArrayList();
	}
}
