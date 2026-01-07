using System;
using System.Drawing;
using Aspose.Words.NS012;
using Aspose.Words.NS019;
using Aspose.Words.NS047;
using Aspose.Words.NS051;
using Aspose.Words.Tables;

namespace Aspose.Words.NS043
{
	// Token: 0x020003B3 RID: 947
	internal class c000338
	{
		// Token: 0x06002180 RID: 8576 RVA: 0x000B1454 File Offset: 0x000AF654
		internal c000338(DocumentBuilder builder, bool isCentered, i00033b nodeProcessor)
		{
			this.f00012d = builder;
			this.f00123e = isCentered;
			this.f00123f = nodeProcessor;
		}

		// Token: 0x06002181 RID: 8577 RVA: 0x000B1474 File Offset: 0x000AF674
		internal void m0009db(c0003d3 p0, bool p1)
		{
			this.f001240 = new c000339(p0);
			if (this.f001240.Count == 0 || this.f001240.p0000b9 == 0)
			{
				return;
			}
			Table table = this.f00012d.StartTable();
			this.f00012d.ParagraphFormat.ClearFormatting();
			for (int i = 0; i < this.f001240.Count; i++)
			{
				this.m0009dd(this.f001240.get_p000013(i));
			}
			this.f00012d.EndTable();
			if (this.f001240.p000266 != null)
			{
				table.p000030 = this.f001240.p000266;
			}
			c0003b5.m000b18(c00033c.m000a09(p0), table);
			if (p1)
			{
				table.m0013a0();
			}
			c000338.m0009dc(table);
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x000B1534 File Offset: 0x000AF734
		private static void m0009dc(Table p0)
		{
			Row lastRow = p0.LastRow;
			if (lastRow != null && lastRow.RowFormat.HeightRule != HeightRule.Auto && lastRow.RowFormat.Height == 0.0)
			{
				lastRow.Remove();
			}
		}

		// Token: 0x06002183 RID: 8579 RVA: 0x000B1578 File Offset: 0x000AF778
		private void m0009dd(c00033e p0)
		{
			this.f001241 = p0;
			for (int i = 0; i < p0.Count; i++)
			{
				this.m0009df(p0.get_p000013(i));
			}
			RowFormat rowFormat = this.f00012d.RowFormat;
			rowFormat.ClearFormatting();
			if (this.f001240.p0000e6 > 0.0)
			{
				BorderCollection borders = rowFormat.Borders;
				double p = ConvertUtil.PixelToPoint(this.f001240.p0000e6);
				c000338.m0009de(borders[BorderType.Left], p);
				c000338.m0009de(borders[BorderType.Top], p);
				c000338.m0009de(borders[BorderType.Bottom], p);
				c000338.m0009de(borders[BorderType.Right], p);
			}
			double num = ConvertUtil.PixelToPoint(this.f001240.p000267);
			rowFormat.LeftPadding = num;
			rowFormat.RightPadding = num;
			rowFormat.TopPadding = num;
			rowFormat.BottomPadding = num;
			double num2 = ConvertUtil.PixelToPoint(this.f001240.p000268 / 2.0);
			if (num2 != 0.0)
			{
				rowFormat.CellSpacing = num2;
			}
			rowFormat.AllowAutoFit = true;
			c0001b8 c0001b = c0003bf.m000b3d(p0.p00020a.m000b8f("height", ""));
			if (c0001b != null && c0001b.p000105)
			{
				rowFormat.Height = c0001b.p0004a2;
				rowFormat.HeightRule = HeightRule.AtLeast;
			}
			if (this.f00123e)
			{
				rowFormat.Alignment = RowAlignment.Center;
			}
			c0003b5.m000b15(c00033c.m000a09(p0.p00020a), rowFormat);
			this.f00012d.EndRow();
		}

		// Token: 0x06002184 RID: 8580 RVA: 0x000B16F4 File Offset: 0x000AF8F4
		private static void m0009de(Border p0, double p1)
		{
			p0.LineStyle = LineStyle.Outset;
			p0.Color = c00019b.f00009e;
			p0.m000bc8(p1);
		}

		// Token: 0x06002185 RID: 8581 RVA: 0x000B1710 File Offset: 0x000AF910
		private void m0009df(c00033d p0)
		{
			this.f00012d.InsertCell();
			this.f00012d.CellFormat.m000c74();
			this.f00012d.CellFormat.HorizontalMerge = p0.p0000b7;
			this.f00012d.CellFormat.VerticalMerge = p0.p0000b8;
			Cell cell = this.f00012d.CurrentParagraph.ParentNode as Cell;
			if (p0.p000266 != null)
			{
				cell.CellFormat.p000030 = p0.p000266;
			}
			if (this.f001240.p0000e6 > 0.0)
			{
				cell.CellFormat.Borders.LineStyle = LineStyle.Outset;
				cell.CellFormat.Borders.LineWidth = 0.75;
				cell.CellFormat.Borders.Color = c00019b.f00009e;
			}
			CellVerticalAlignment verticalAlignment = CellVerticalAlignment.Center;
			if (!c0003bf.m000b39(p0.p00020a, ref verticalAlignment))
			{
				c0003bf.m000b39(this.f001241.p00020a, ref verticalAlignment);
			}
			this.f00012d.CellFormat.VerticalAlignment = verticalAlignment;
			Color f00009e = c00019b.f00009e;
			if (!c0003bf.m000b10(p0.p00020a, "bgcolor", ref f00009e) && !c0003bf.m000b10(this.f001241.p00020a, "bgcolor", ref f00009e))
			{
				c0003bf.m000b10(this.f001240.p00020a, "bgcolor", ref f00009e);
			}
			this.f00012d.CellFormat.Shading.BackgroundPatternColor = f00009e;
			if (p0.p00020a != null)
			{
				c0003b5.m000b12(c00033c.m000a09(p0.p00020a), cell.CellFormat);
				this.f00123f.m0009e0(p0.p00020a);
			}
		}

		// Token: 0x04001D22 RID: 7458
		private readonly DocumentBuilder f00012d;

		// Token: 0x04001D23 RID: 7459
		private readonly bool f00123e;

		// Token: 0x04001D24 RID: 7460
		private readonly i00033b f00123f;

		// Token: 0x04001D25 RID: 7461
		private c000339 f001240;

		// Token: 0x04001D26 RID: 7462
		private c00033e f001241;
	}
}
