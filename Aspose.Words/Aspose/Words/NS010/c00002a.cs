using System;
using Aspose.Words.BuildingBlocks;
using Aspose.Words.Drawing;
using Aspose.Words.Markup;
using Aspose.Words.NS012;
using Aspose.Words.NS014;
using Aspose.Words.NS019;
using Aspose.Words.Tables;

namespace Aspose.Words.NS010
{
	// Token: 0x020000F1 RID: 241
	internal class c00002a : DocumentVisitor
	{
		// Token: 0x060009F1 RID: 2545 RVA: 0x000276E0 File Offset: 0x000258E0
		internal void m00124e(Document p0)
		{
			p0.Accept(this);
			if (p0.GlossaryDocument != null)
			{
				p0.GlossaryDocument.Accept(this);
			}
		}

		// Token: 0x060009F2 RID: 2546 RVA: 0x00027700 File Offset: 0x00025900
		public override VisitorAction VisitDocumentStart(Document doc)
		{
			c00002a.m00124f(doc.Styles);
			return VisitorAction.Continue;
		}

		// Token: 0x060009F3 RID: 2547 RVA: 0x00027710 File Offset: 0x00025910
		public override VisitorAction VisitGlossaryDocumentStart(GlossaryDocument glossary)
		{
			c00002a.m00124f(glossary.Styles);
			return VisitorAction.Continue;
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x00027720 File Offset: 0x00025920
		private static void m00124f(StyleCollection p0)
		{
			p0.m000c60();
			foreach (object obj in p0)
			{
				Style p = (Style)obj;
				c00002a.m001250(p);
				c00002a.m001251(p);
				c00002a.m001252(p);
				c00002a.m001253(p);
			}
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0002778C File Offset: 0x0002598C
		private static void m001250(Style p0)
		{
			if (p0.Type == StyleType.Paragraph && p0.p00017e.p0002ee == p0.p0002ee)
			{
				p0.p00017e.m000071(50);
			}
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x000277B8 File Offset: 0x000259B8
		private static void m001251(Style p0)
		{
			if (p0.p00033e != 4095 && p0.Styles.m000c6b(p0.p00033e, false) == null)
			{
				p0.p00033e = 4095;
			}
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x000277E8 File Offset: 0x000259E8
		private static void m001252(Style p0)
		{
			p0.p00017d.m000071(1125);
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x000277FC File Offset: 0x000259FC
		private static void m001253(Style p0)
		{
			c00002a.m001253(p0.p00017e, 190);
			c00002a.m001253(p0.p00017e, 350);
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x00027820 File Offset: 0x00025A20
		private static void m001253(c0001fe p0, int p1)
		{
			object obj = p0.m0006ed(p1);
			if (obj != null && (int)obj == 3276)
			{
				p0.m000071(p1);
			}
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x0002784C File Offset: 0x00025A4C
		public override VisitorAction VisitSectionStart(Section section)
		{
			section.p0000ae.m0012e1();
			return VisitorAction.Continue;
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x0002785C File Offset: 0x00025A5C
		public override VisitorAction VisitShapeStart(Shape shape)
		{
			c00002a.m001254(shape);
			return VisitorAction.Continue;
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x00027868 File Offset: 0x00025A68
		private static void m001254(Shape p0)
		{
			if (p0.p0001bb)
			{
				switch (p0.p0006cd)
				{
				case enum00008d.f0001e3:
				case enum00008d.f0001e5:
					if (p0.OleFormat.p0002e7 == null)
					{
						p0.m001378(ShapeType.Image);
						return;
					}
					break;
				case enum00008d.f0001e4:
					break;
				default:
					throw new InvalidOperationException(string.Intern("Unexpected OLE object type."));
				}
			}
		}

		// Token: 0x060009FD RID: 2557 RVA: 0x000278C4 File Offset: 0x00025AC4
		public override VisitorAction VisitCellStart(Cell cell)
		{
			if (cell.p000180 == null)
			{
				cell.p000180 = new c000068();
			}
			cell.p000180.m0013fa();
			return VisitorAction.Continue;
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x000278E8 File Offset: 0x00025AE8
		public override VisitorAction VisitSmartTagStart(SmartTag smartTag)
		{
			c00002a.m001255(smartTag);
			return VisitorAction.Continue;
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x000278F4 File Offset: 0x00025AF4
		private static void m001255(SmartTag p0)
		{
			SmartTag smartTag = p0.FirstChild as SmartTag;
			if (smartTag == null)
			{
				return;
			}
			if (smartTag.Element == "address" || smartTag.Element == "PersonName" || smartTag.Element == "place")
			{
				p0.m000f3b(smartTag);
			}
		}
	}
}
