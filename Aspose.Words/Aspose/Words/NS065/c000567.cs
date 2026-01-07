using System;
using System.Collections;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS019;
using Aspose.Words.NS044;
using Aspose.Words.Tables;

namespace Aspose.Words.NS065
{
	// Token: 0x020004F0 RID: 1264
	internal class c000567
	{
		// Token: 0x06002E2E RID: 11822 RVA: 0x0010B08C File Offset: 0x0010928C
		internal c000567(c000564 docWriter)
		{
			this.f0004df = docWriter;
			this.f00012d = docWriter.p000277;
			this.f0019de = new Stack();
		}

		// Token: 0x06002E2F RID: 11823 RVA: 0x0010B0B4 File Offset: 0x001092B4
		internal VisitorAction m000e77(Table p0, string p1)
		{
			if (this.f0004df.p0002da)
			{
				return VisitorAction.Continue;
			}
			if (!p0.HasChildNodes)
			{
				return VisitorAction.SkipThisNode;
			}
			bool flag = !this.p00028b;
			c000363 c = new c000363(p0, true, true);
			this.f0019de.Push(c);
			c.m000a1d();
			c000066 p0000ba = p0.FirstRow.p0000ba;
			if (this.f0004df.p00001f.SaveOptions.PdfExportFloatingTables && !p0.p000572 && p0000ba.p0005e7)
			{
				this.f00012d.m000abb("FloatingBox");
				this.f00012d.m0009c8("Width", c00026e.m000806(c.p00026e));
				this.f00012d.m0009c8("Height", 0);
				bool flag2 = c0001c3.m00064e(p1);
				HorizontalAlignment p2 = p0000ba.p000322;
				VerticalAlignment p0002ef = p0000ba.p0002ef;
				this.f00012d.m0009c8("BoxHorizontalAlignment", c000565.m000ecb(p2));
				this.f00012d.m0009c8("BoxHorizontalPositioning", c000565.m000eca(p0000ba.p000324));
				RelativeVerticalPosition p3 = p0000ba.p000325;
				this.f00012d.m0009c8("BoxVerticalAlignment", c000565.m000ecc(p0002ef));
				if (flag2 || p3 != RelativeVerticalPosition.Paragraph)
				{
					this.f00012d.m0009c8("BoxVerticalPositioning", c000565.m000ec9(p3));
				}
				if (p2 == HorizontalAlignment.None)
				{
					this.f00012d.m0009c8("Left", c00026e.m000806(p0000ba.p00031f));
				}
				if (p0002ef == VerticalAlignment.None)
				{
					this.f00012d.m0009c8("Top", c00026e.m000806(p0000ba.p000320));
				}
				if (flag2 && c000568.m000ef8(p0000ba.p000325))
				{
					this.f00012d.m0009c8("ReferenceParagraphID", p1);
				}
			}
			this.f00012d.m000abb("Table");
			int[] array = c.m000a22();
			float[] array2 = new float[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = (float)c00026e.m000806(array[i]);
			}
			this.f00012d.m0009c8("ColumnWidths", array2);
			this.f00012d.m0009c8("MarginLeft", this.m000e82());
			if (p0000ba.p00066e != 0)
			{
				this.f00012d.m0009c8("DefaultCellPaddingTop", c00026e.m000806(p0000ba.p00066e));
			}
			if (p0000ba.p000670 != 0)
			{
				this.f00012d.m0009c8("DefaultCellPaddingBottom", c00026e.m000806(p0000ba.p000670));
			}
			if (p0000ba.p00066d != 0)
			{
				this.f00012d.m0009c8("DefaultCellPaddingLeft", c00026e.m000806(p0000ba.p00066d));
			}
			if (p0000ba.p00066f != 0)
			{
				this.f00012d.m0009c8("DefaultCellPaddingRight", c00026e.m000806(p0000ba.p00066f));
			}
			if (flag)
			{
				int num = p0.m0013a2();
				if (num > 0)
				{
					this.f00012d.m0009c8("RepeatingRows", num);
				}
			}
			this.f00012d.m000ec2("Border", p0000ba.p0000c4, p0000ba.p0000c6, p0000ba.p0000c5, p0000ba.p0000c7);
			return VisitorAction.Continue;
		}

		// Token: 0x06002E30 RID: 11824 RVA: 0x0010B3A4 File Offset: 0x001095A4
		internal VisitorAction m000e79(Table p0)
		{
			if (this.f0004df.p0002da)
			{
				return VisitorAction.Continue;
			}
			this.f00012d.m000abd();
			this.f0019de.Pop();
			c000066 p0000ba = p0.FirstRow.p0000ba;
			if (this.f0004df.p00001f.SaveOptions.PdfExportFloatingTables && !p0.p000572 && p0000ba.p0005e7)
			{
				this.f00012d.m000abd();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002E31 RID: 11825 RVA: 0x0010B418 File Offset: 0x00109618
		internal VisitorAction m000e7a(Row p0)
		{
			if (this.f0004df.p0002da)
			{
				return VisitorAction.Continue;
			}
			this.f00012d.m000abb("Row");
			c000066 p0000ba = p0.p0000ba;
			if (p0000ba.p0000b3 != 0)
			{
				this.f00012d.m0009c8("FixedRowHeight", c00026e.m000806(p0000ba.p0000b3));
			}
			if (!p0000ba.p0006a9)
			{
				this.f00012d.m0009c8("IsBroken", false);
			}
			c000363 p0003d = this.p0003d9;
			p0003d.m000a1f();
			while (p0003d.p00026f != null && p0003d.p00026f.p000274)
			{
				this.m0003c2(p0003d.p00026f, p0000ba);
				this.m0003c3(p0003d.p00026f);
				p0003d.m000a20();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002E32 RID: 11826 RVA: 0x0010B4CC File Offset: 0x001096CC
		internal VisitorAction m000e7b(Row p0)
		{
			if (this.f0004df.p0002da)
			{
				return VisitorAction.Continue;
			}
			c000363 p0003d = this.p0003d9;
			while (p0003d.p00026f != null)
			{
				this.m0003c2(p0003d.p00026f, p0.p0000ba);
				this.m0003c3(p0003d.p00026f);
				p0003d.m000a20();
			}
			this.f00012d.m000abd();
			p0003d.m000a1e();
			return VisitorAction.Continue;
		}

		// Token: 0x06002E33 RID: 11827 RVA: 0x0010B530 File Offset: 0x00109730
		internal VisitorAction m000e7c(Cell p0)
		{
			if (p0.p000180.p0006b2)
			{
				return VisitorAction.SkipThisNode;
			}
			if (this.f0004df.p0002da)
			{
				return VisitorAction.Continue;
			}
			if (p0.p000180.p0000e9 == 0)
			{
				return VisitorAction.SkipThisNode;
			}
			this.m0003c2(this.p0003d9.p00026f, p0.ParentRow.p0000ba);
			return VisitorAction.Continue;
		}

		// Token: 0x06002E34 RID: 11828 RVA: 0x0010B588 File Offset: 0x00109788
		internal VisitorAction m000e7d(Cell p0)
		{
			if (this.f0004df.p0002da)
			{
				return VisitorAction.Continue;
			}
			c000363 p0003d = this.p0003d9;
			this.m0003c3(p0003d.p00026f);
			p0003d.m000a20();
			return VisitorAction.Continue;
		}

		// Token: 0x06002E35 RID: 11829 RVA: 0x0010B5C0 File Offset: 0x001097C0
		private double m000e82()
		{
			c000363 p0003d = this.p0003d9;
			Row p = p0003d.p000269.p000272;
			switch (p.RowFormat.Alignment)
			{
			case RowAlignment.Center:
			{
				double num = c00026e.m000806(p0003d.p00026e);
				return (this.m000e83() - num) / 2.0;
			}
			case RowAlignment.Right:
			{
				double num2 = c00026e.m000806(p0003d.p00026e);
				return this.m000e83() - num2;
			}
			}
			return c00026e.m000806(p0003d.m000a23(0));
		}

		// Token: 0x06002E36 RID: 11830 RVA: 0x0010B644 File Offset: 0x00109844
		private double m000e83()
		{
			c000363 p0003d = this.p0003d9;
			Table p00026d = p0003d.p00026d;
			if (p00026d.ParentNode.NodeType == NodeType.Cell)
			{
				Cell cell = (Cell)p00026d.ParentNode;
				CellFormat cellFormat = cell.CellFormat;
				return cellFormat.Width - cellFormat.LeftPadding - cellFormat.RightPadding;
			}
			Section section = (Section)p00026d.GetAncestor(typeof(Section));
			PageSetup pageSetup = section.PageSetup;
			return pageSetup.PageWidth - pageSetup.LeftMargin - pageSetup.RightMargin;
		}

		// Token: 0x06002E37 RID: 11831 RVA: 0x0010B6CC File Offset: 0x001098CC
		private void m0003c2(c000366 p0, c000066 p1)
		{
			this.f00012d.m000abb("Cell");
			c000068 p2 = p0.p000180;
			if (p0.p0000b5 > 1)
			{
				this.f00012d.m0009c8("ColumnsSpan", p0.p0000b5);
			}
			if (p0.p0000b6 > 1)
			{
				this.f00012d.m0009c8("RowSpan", p0.p0000b6);
			}
			if (p2.p0002ef != CellVerticalAlignment.Top)
			{
				this.f00012d.m0009c8("VerticalAlignment", p2.p0002ef);
			}
			if (p2.m000067(3070))
			{
				this.f00012d.m0009c8("PaddingTop", c00026e.m000806(p2.p00066e));
			}
			if (p2.m000067(3080))
			{
				this.f00012d.m0009c8("PaddingBottom", c00026e.m000806(p2.p000670));
			}
			int p00066d = p1.p00066d;
			if (p2.m000067(3090))
			{
				p00066d = p2.p00066d;
				this.f00012d.m0009c8("PaddingLeft", c00026e.m000806(p00066d));
			}
			int p00066f = p1.p00066f;
			if (p2.m000067(3100))
			{
				p00066f = p2.p00066f;
				this.f00012d.m0009c8("PaddingRight", c00026e.m000806(p00066f));
			}
			if (p2.p0000e9 <= p00066d + p00066f)
			{
				this.f00012d.m0009c8("PaddingLeft", 0);
				this.f00012d.m0009c8("PaddingRight", 0);
			}
			this.m000ed8(p2.p00058a);
			this.f00012d.m000ebd(p2.p000218);
			this.f00012d.m000ec3("Border", p2.p0000c4, p2.p0000c6, p2.p0000c5, p2.p0000c7);
		}

		// Token: 0x06002E38 RID: 11832 RVA: 0x0010B870 File Offset: 0x00109A70
		private void m0003c3(c000366 p0)
		{
			this.f00012d.m000727(p0.p000180.p000218);
			this.f00012d.m000abd();
		}

		// Token: 0x06002E39 RID: 11833 RVA: 0x0010B894 File Offset: 0x00109A94
		private void m000ed8(TextOrientation p0)
		{
			switch (p0)
			{
			case TextOrientation.Downward:
			case TextOrientation.VerticalFarEast:
				this.f00012d.m0009c8("RotationAngle", "ClockWise");
				break;
			case (TextOrientation)2:
			case TextOrientation.HorizontalRotatedFarEast:
				break;
			case TextOrientation.Upward:
				this.f00012d.m0009c8("RotationAngle", "AntiClockWise");
				return;
			default:
				return;
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06002E3A RID: 11834 RVA: 0x0010B8EC File Offset: 0x00109AEC
		private c000363 p0003d9
		{
			get
			{
				return this.f0019de.Peek() as c000363;
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06002E3B RID: 11835 RVA: 0x0010B900 File Offset: 0x00109B00
		internal bool p00028b
		{
			get
			{
				return this.f0019de.Count > 0;
			}
		}

		// Token: 0x04002503 RID: 9475
		private readonly c000564 f0004df;

		// Token: 0x04002504 RID: 9476
		private readonly c000565 f00012d;

		// Token: 0x04002505 RID: 9477
		private readonly Stack f0019de;
	}
}
