using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS034;

namespace Aspose.Words.NS062
{
	// Token: 0x020004DA RID: 1242
	internal class c000552
	{
		// Token: 0x06002D2E RID: 11566 RVA: 0x00105A24 File Offset: 0x00103C24
		internal c000552(c000539 writer)
		{
			this.f0000c2 = writer;
			this.f001961 = new c000551(this.f0000c2);
			this.f001969 = new c000544(this.f0000c2);
			this.f0019dd = new c000553(this.f0000c2);
		}

		// Token: 0x06002D2F RID: 11567 RVA: 0x00105A74 File Offset: 0x00103C74
		internal VisitorAction m0001c1(Shape p0)
		{
			Paragraph parentParagraph = p0.ParentParagraph;
			if ((parentParagraph == null || parentParagraph.ParentNode is Comment || !parentParagraph.p00064f) && this.f0000c2.p0003bf)
			{
				return VisitorAction.Continue;
			}
			if (this.f0000c2.p0003c0)
			{
				if (p0.IsInline && p0.IsTopLevel)
				{
					this.f001969.m00079a(p0);
				}
				this.f001969.m00079a(p0);
			}
			else
			{
				c00053c p = this.f0000c2.p000277;
				if (p0.IsInline && p0.IsTopLevel)
				{
					this.f001961.m000e5c();
				}
				if (p0.ShapeType == ShapeType.Line)
				{
					this.m000e69(p0);
				}
				else if (p0.ShapeType == ShapeType.Rectangle)
				{
					this.m000e6a(p0, "draw:rect");
				}
				else if (p0.ShapeType == ShapeType.Ellipse)
				{
					this.m000e6a(p0, "draw:ellipse");
				}
				else
				{
					p.m000df5("draw:frame");
					if (!p0.IsInline)
					{
						p.m000df7("svg:x", c000158.m000407(p0.Left - (p0.Stroked ? p0.StrokeWeight : 0.0)));
						bool flag = p0.p00027b.m000067(914) && (RelativeVerticalPosition)p0.p00027b.m0006ed(914) == RelativeVerticalPosition.Line;
						double num = p0.Top - (p0.Stroked ? p0.StrokeWeight : 0.0);
						if (flag)
						{
							num = -num;
						}
						p.m000df7("svg:y", c000158.m000407(num));
					}
					p.m000df7("svg:width", c000158.m000407(p0.Width + (p0.Stroked ? (p0.StrokeWeight * 2.0) : 0.0)));
					p.m000df7("svg:height", c000158.m000407(p0.Height + (p0.Stroked ? (p0.StrokeWeight * 2.0) : 0.0)));
				}
				p.m000df7("draw:style-name", this.f001969.m000e3a());
				this.m000e68(p0);
				p.m000df8("draw:z-index", p0.ZOrder.ToString());
				if (c000552.m000e67(p0))
				{
					p.m000708("draw:text-box");
				}
				if (p0.IsImage || p0.p0001bb)
				{
					this.f0019dd.m000e6b(p0);
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002D30 RID: 11568 RVA: 0x00105CE4 File Offset: 0x00103EE4
		private static bool m000e67(Shape p0)
		{
			return p0.ShapeType == ShapeType.TextBox || (p0.TextBox != null && p0.HasChildNodes);
		}

		// Token: 0x06002D31 RID: 11569 RVA: 0x00105D08 File Offset: 0x00103F08
		internal void m000e68(Shape p0)
		{
			c00053c p = this.f0000c2.p000277;
			if (p0.IsInline)
			{
				p.m000df7("text:anchor-type", "as-char");
				return;
			}
			if (p0.IsImage || p0.ShapeType == ShapeType.TextBox)
			{
				p.m000df7("text:anchor-type", "char");
				return;
			}
			if (p0.RelativeVerticalPosition == RelativeVerticalPosition.Page)
			{
				p.m000df7("text:anchor-type", "page");
			}
		}

		// Token: 0x06002D32 RID: 11570 RVA: 0x00105D7C File Offset: 0x00103F7C
		internal VisitorAction m0001c2(Shape p0)
		{
			c00053c p = this.f0000c2.p000277;
			Paragraph parentParagraph = p0.ParentParagraph;
			if (((parentParagraph != null && !(parentParagraph.ParentNode is Comment) && parentParagraph.p00064f) || !this.f0000c2.p0003bf) && !this.f0000c2.p0003c0)
			{
				if (c000552.m000e67(p0))
				{
					p.m000709();
				}
				if (p0.ShapeType == ShapeType.Line)
				{
					p.m000df6("draw:line");
				}
				else if (p0.ShapeType == ShapeType.Rectangle)
				{
					p.m000df6("draw:rect");
				}
				else if (p0.ShapeType == ShapeType.Ellipse)
				{
					p.m000df6("draw:ellipse");
				}
				else
				{
					p.m000df6("draw:frame");
				}
				if (p0.IsInline && p0.IsTopLevel)
				{
					this.f001961.m000e5d();
				}
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002D33 RID: 11571 RVA: 0x00105E4C File Offset: 0x0010404C
		private void m000e69(Shape p0)
		{
			double num = p0.Left;
			double num2 = p0.Left;
			double num3 = p0.Top;
			double num4 = p0.Top;
			switch (p0.FlipOrientation)
			{
			case FlipOrientation.Horizontal:
				num += p0.Width;
				num4 += p0.Height;
				break;
			case FlipOrientation.Vertical:
				num2 += p0.Width;
				num3 += p0.Height;
				break;
			case FlipOrientation.Both:
				num += p0.Width;
				num3 += p0.Height;
				break;
			default:
				num2 += p0.Width;
				num4 += p0.Height;
				break;
			}
			c00053c p = this.f0000c2.p000277;
			p.m000df5("draw:line");
			p.m000df7("svg:x1", c000158.m000407(num));
			p.m000df7("svg:y1", c000158.m000407(num3));
			p.m000df7("svg:x2", c000158.m000407(num2));
			p.m000df7("svg:y2", c000158.m000407(num4));
		}

		// Token: 0x06002D34 RID: 11572 RVA: 0x00105F44 File Offset: 0x00104144
		private void m000e6a(Shape p0, string p1)
		{
			c00053c p2 = this.f0000c2.p000277;
			p2.m000df5(p1);
			p2.m000df7("svg:x", c000158.m000407(p0.Left));
			p2.m000df7("svg:y", c000158.m000407(p0.Top));
			p2.m000df7("svg:width", c000158.m000407(p0.Width));
			p2.m000df7("svg:height", c000158.m000407(p0.Height));
		}

		// Token: 0x040024A9 RID: 9385
		private readonly c000539 f0000c2;

		// Token: 0x040024AA RID: 9386
		private readonly c000551 f001961;

		// Token: 0x040024AB RID: 9387
		private readonly c000544 f001969;

		// Token: 0x040024AC RID: 9388
		private readonly c000553 f0019dd;
	}
}
