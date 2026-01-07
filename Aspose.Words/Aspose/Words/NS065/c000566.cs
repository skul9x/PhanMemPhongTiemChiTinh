using System;
using System.Collections;
using System.Drawing;

namespace Aspose.Words.NS065
{
	// Token: 0x020004EF RID: 1263
	internal class c000566
	{
		// Token: 0x06002E21 RID: 11809 RVA: 0x0010A8F4 File Offset: 0x00108AF4
		internal c000566(c000564 docWriter)
		{
			this.f0019fa = new Hashtable();
			this.f0004df = docWriter;
			this.f00012d = docWriter.p000277;
		}

		// Token: 0x06002E22 RID: 11810 RVA: 0x0010A91C File Offset: 0x00108B1C
		internal void m0008b4(Section p0)
		{
			this.f0019e9 = p0;
			this.f0019f9 = this.f0019e9.PageSetup;
			BorderCollection borders = this.f0019f9.Borders;
			bool flag = false;
			if (borders.p000235)
			{
				flag = this.f0019f9.BorderAlwaysInFront;
				if (!flag)
				{
					this.m000a3e(borders);
				}
			}
			this.m0008b5(HeaderFooterType.HeaderEven);
			this.m0008b5(HeaderFooterType.HeaderPrimary);
			this.m0008b5(HeaderFooterType.FooterEven);
			this.m0008b5(HeaderFooterType.FooterPrimary);
			this.m0008b5(HeaderFooterType.HeaderFirst);
			this.m0008b5(HeaderFooterType.FooterFirst);
			if (flag)
			{
				this.m000a3e(borders);
			}
		}

		// Token: 0x06002E23 RID: 11811 RVA: 0x0010A9A4 File Offset: 0x00108BA4
		private HeaderFooter m000ed0(HeaderFooterType p0)
		{
			HeaderFooter headerFooter = this.f0019e9.HeadersFooters[p0];
			if (headerFooter != null && headerFooter.HasChildNodes)
			{
				this.f0019fa[headerFooter.HeaderFooterType] = headerFooter;
			}
			else
			{
				headerFooter = (HeaderFooter)this.f0019fa[p0];
			}
			return headerFooter;
		}

		// Token: 0x06002E24 RID: 11812 RVA: 0x0010AA00 File Offset: 0x00108C00
		private void m0008b5(HeaderFooter p0)
		{
			if (p0 != null)
			{
				this.m000ed1(p0);
				p0.Accept(this.f0004df);
				this.m000ed4(p0);
			}
		}

		// Token: 0x06002E25 RID: 11813 RVA: 0x0010AA20 File Offset: 0x00108C20
		private void m0008b5(HeaderFooterType p0)
		{
			this.m0008b5(this.m000ed0(p0));
		}

		// Token: 0x06002E26 RID: 11814 RVA: 0x0010AA30 File Offset: 0x00108C30
		private void m000ed1(HeaderFooter p0)
		{
			switch (p0.HeaderFooterType)
			{
			case HeaderFooterType.HeaderEven:
				if (!this.f0019f9.OddAndEvenPagesHeaderFooter)
				{
					this.f0004df.m000bf7();
					return;
				}
				this.m000ed2();
				this.f00012d.m0009c8("Type", "even");
				if (this.f0019f9.DifferentFirstPageHeaderFooter)
				{
					this.f00012d.m0009c8("IsSubsequentPagesOnly", true);
					return;
				}
				break;
			case HeaderFooterType.HeaderPrimary:
				this.m000ed2();
				if (this.f0019f9.OddAndEvenPagesHeaderFooter)
				{
					this.f00012d.m0009c8("Type", "odd");
				}
				if (this.f0019f9.DifferentFirstPageHeaderFooter)
				{
					this.f00012d.m0009c8("IsSubsequentPagesOnly", true);
					return;
				}
				break;
			case HeaderFooterType.FooterEven:
				if (!this.f0019f9.OddAndEvenPagesHeaderFooter)
				{
					this.f0004df.m000bf7();
					return;
				}
				this.m000ed3();
				this.f00012d.m0009c8("Type", "even");
				if (this.f0019f9.DifferentFirstPageHeaderFooter)
				{
					this.f00012d.m0009c8("IsSubsequentPagesOnly", true);
					return;
				}
				break;
			case HeaderFooterType.FooterPrimary:
				this.m000ed3();
				if (this.f0019f9.OddAndEvenPagesHeaderFooter)
				{
					this.f00012d.m0009c8("Type", "odd");
				}
				if (this.f0019f9.DifferentFirstPageHeaderFooter)
				{
					this.f00012d.m0009c8("IsSubsequentPagesOnly", true);
					return;
				}
				break;
			case HeaderFooterType.HeaderFirst:
				if (this.f0019f9.DifferentFirstPageHeaderFooter)
				{
					this.m000ed2();
					this.f00012d.m0009c8("IsFirstPageOnly", true);
					return;
				}
				this.f0004df.m000bf7();
				return;
			case HeaderFooterType.FooterFirst:
				if (this.f0019f9.DifferentFirstPageHeaderFooter)
				{
					this.m000ed3();
					this.f00012d.m0009c8("IsFirstPageOnly", true);
					return;
				}
				this.f0004df.m000bf7();
				return;
			default:
				throw new InvalidOperationException(string.Intern("Unknown header/footer type."));
			}
		}

		// Token: 0x06002E27 RID: 11815 RVA: 0x0010AC1C File Offset: 0x00108E1C
		private void m000ed2()
		{
			this.f00012d.m000abb("Header");
			this.f00012d.m0009c8("DistanceFromEdge", this.f0019f9.HeaderDistance);
		}

		// Token: 0x06002E28 RID: 11816 RVA: 0x0010AC4C File Offset: 0x00108E4C
		private void m000ed3()
		{
			this.f00012d.m000abb("Footer");
			this.f00012d.m0009c8("DistanceFromEdge", this.f0019f9.FooterDistance);
		}

		// Token: 0x06002E29 RID: 11817 RVA: 0x0010AC7C File Offset: 0x00108E7C
		private void m000ed4(HeaderFooter p0)
		{
			switch (p0.HeaderFooterType)
			{
			case HeaderFooterType.HeaderEven:
			case HeaderFooterType.FooterEven:
				if (this.f0019f9.OddAndEvenPagesHeaderFooter)
				{
					this.f00012d.m000abd(true);
					return;
				}
				this.f0004df.m000bf8();
				return;
			case HeaderFooterType.HeaderPrimary:
			case HeaderFooterType.FooterPrimary:
				this.f00012d.m000abd(true);
				return;
			case HeaderFooterType.HeaderFirst:
			case HeaderFooterType.FooterFirst:
				if (this.f0019f9.DifferentFirstPageHeaderFooter)
				{
					this.f00012d.m000abd(true);
					return;
				}
				this.f0004df.m000bf8();
				return;
			default:
				return;
			}
		}

		// Token: 0x06002E2A RID: 11818 RVA: 0x0010AD08 File Offset: 0x00108F08
		private void m000a3e(BorderCollection p0)
		{
			Border left = p0.Left;
			Border right = p0.Right;
			Border top = p0.Top;
			Border bottom = p0.Bottom;
			double num = c000566.m000ed7(left);
			double num2 = c000566.m000ed7(right);
			double num3 = c000566.m000ed7(top);
			double num4 = c000566.m000ed7(bottom);
			if (this.f0019f9.BorderDistanceFrom == PageBorderDistanceFrom.Text)
			{
				bool flag = this.f0019f9.BorderSurroundsHeader && this.m000ed0(HeaderFooterType.HeaderPrimary) != null;
				bool flag2 = this.f0019f9.BorderSurroundsFooter && this.m000ed0(HeaderFooterType.FooterPrimary) != null;
				num = this.f0019f9.LeftMargin - num;
				num2 = this.f0019f9.RightMargin - num2;
				num3 = (flag ? this.f0019f9.HeaderDistance : this.f0019f9.TopMargin) - num3;
				num4 = (flag2 ? this.f0019f9.FooterDistance : this.f0019f9.BottomMargin) - num4;
			}
			double num5 = this.f0019f9.PageWidth - num - num2;
			double num6 = this.f0019f9.PageHeight - num3 - num4;
			this.f00012d.m000abb("Header");
			PageBorderAppliesTo borderAppliesTo = this.f0019f9.BorderAppliesTo;
			if (borderAppliesTo == PageBorderAppliesTo.FirstPage)
			{
				this.f00012d.m0009c8("IsFirstPageOnly", true);
			}
			else if (borderAppliesTo == PageBorderAppliesTo.OtherPages)
			{
				this.f00012d.m0009c8("IsSubsequentPagesOnly", true);
			}
			bool shadow = right.Shadow;
			bool shadow2 = bottom.Shadow;
			if (shadow || shadow2)
			{
				double num7 = (double)right.p0000e6;
				double num8 = num7 / 2.0;
				double num9 = (double)bottom.p0000e6;
				double num10 = num9 / 2.0;
				this.m000ed5(num5 + num8, num6 + num10, num + num8, num3 + num10);
				this.f00012d.m000abb("Border");
				if (shadow2)
				{
					this.f00012d.m000ec4("Bottom", Color.Black, num9, LineStyle.Single);
				}
				if (shadow)
				{
					this.f00012d.m000ec4("Right", Color.Black, num7, LineStyle.Single);
				}
				this.f00012d.m000abd();
				this.m000ed6();
			}
			this.m000ed5(num5, num6, num, num3);
			this.f00012d.m000ec2("Border", top, left, bottom, right);
			this.m000ed6();
			this.f00012d.m000abd();
		}

		// Token: 0x06002E2B RID: 11819 RVA: 0x0010AF64 File Offset: 0x00109164
		private void m000ed5(double p0, double p1, double p2, double p3)
		{
			this.f00012d.m000abb("FloatingBox");
			this.f00012d.m0009c8("Width", p0);
			this.f00012d.m0009c8("Height", p1);
			this.f00012d.m0009c8("BoxHorizontalPositioning", "Page");
			this.f00012d.m0009c8("BoxVerticalPositioning", "Page");
			this.f00012d.m0009c8("Left", p2);
			this.f00012d.m0009c8("Top", p3);
			this.f00012d.m000abb("Table");
			this.f00012d.m0009c8("ColumnWidths", p0);
			this.f00012d.m000abb("Row");
			this.f00012d.m0009c8("FixedRowHeight", p1);
			this.f00012d.m000abb("Cell");
		}

		// Token: 0x06002E2C RID: 11820 RVA: 0x0010B044 File Offset: 0x00109244
		private void m000ed6()
		{
			this.f00012d.m000abd();
			this.f00012d.m000abd();
			this.f00012d.m000abd();
			this.f00012d.m000abd();
		}

		// Token: 0x06002E2D RID: 11821 RVA: 0x0010B074 File Offset: 0x00109274
		private static double m000ed7(Border p0)
		{
			return (double)(p0.p0000e6 / 2f) + p0.DistanceFromText;
		}

		// Token: 0x040024FE RID: 9470
		private readonly c000564 f0004df;

		// Token: 0x040024FF RID: 9471
		private readonly c000565 f00012d;

		// Token: 0x04002500 RID: 9472
		private Section f0019e9;

		// Token: 0x04002501 RID: 9473
		private PageSetup f0019f9;

		// Token: 0x04002502 RID: 9474
		private readonly Hashtable f0019fa;
	}
}
