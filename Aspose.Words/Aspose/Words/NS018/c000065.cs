using System;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS017;
using Aspose.Words.NS035;
using Aspose.Words.NS045;

namespace Aspose.Words.NS018
{
	// Token: 0x02000275 RID: 629
	internal class c000065
	{
		// Token: 0x0600151A RID: 5402 RVA: 0x0005C254 File Offset: 0x0005A454
		internal c000065(i0001a5 context)
		{
			this.f000129 = context;
			this.f00012a = new c0002a8();
			this.f00012b = new c000085(context);
		}

		// Token: 0x0600151B RID: 5403 RVA: 0x0005C27C File Offset: 0x0005A47C
		internal void m0000e2(Shape p0, c000367 p1)
		{
			this.f00012c = p0;
			this.f00012d = p1;
			this.f00012d.m000708("w:drawing");
			this.f00012a.m0000c3();
			this.f00012a.m0008ab(p0.p00027b);
			this.f00012d.m000708(p0.IsInline ? "wp:inline" : "wp:anchor");
			this.f00012d.m000a3a("distT", this.f00012a.f000e22);
			this.f00012d.m000a3a("distB", this.f00012a.f000e24);
			this.f00012d.m000a3a("distL", this.f00012a.f000e21);
			this.f00012d.m000a3a("distR", this.f00012a.f000e23);
			if (!p0.IsInline)
			{
				this.f00012d.m000a3a("simplePos", false);
				this.f00012d.m000a3a("relativeHeight", p0.p000627);
				this.f00012d.m000a3a("behindDoc", this.f00012a.f000e44, false);
				this.f00012d.m000a3a("locked", this.f00012a.f000e6b, false);
				this.f00012d.m000a3a("layoutInCell", this.f00012a.f000e3a, true);
				this.f00012d.m000a3a("allowOverlap", this.f00012a.f000e40, true);
				this.f00012d.m000a3a("hidden", this.f00012a.f000e48);
				c000086.m00016a("wp:simplePos", 0, 0, this.f00012d);
				this.m0000e3();
				this.m0000e4();
			}
			this.m0000ed();
			this.m0000ee();
			this.m0000e5();
			this.m0000ea();
			this.m0000ef();
			this.m0000f1();
		}

		// Token: 0x0600151C RID: 5404 RVA: 0x0005C464 File Offset: 0x0005A664
		private void m0000e3()
		{
			this.f00012d.m000708("wp:positionH");
			this.f00012d.m000a3a("relativeFrom", c0000ec.m0002b2(this.f00012a.f000e29));
			if (this.f00012a.f000e28 != null && (HorizontalAlignment)this.f00012a.f000e28 != HorizontalAlignment.None)
			{
				this.f00012d.m00070d("wp:align", c0000ec.m0002b6(this.f00012a.f000e28));
			}
			else
			{
				int p = (this.f00012a.f0007d2 != null) ? c00026e.m00080c((double)this.f00012a.f0007d2) : 0;
				this.f00012d.m00070d("wp:posOffset", c000239.m00076b(p));
			}
			this.f00012d.m000709();
		}

		// Token: 0x0600151D RID: 5405 RVA: 0x0005C52C File Offset: 0x0005A72C
		private void m0000e4()
		{
			this.f00012d.m000708("wp:positionV");
			this.f00012d.m000a3a("relativeFrom", c0000ec.m0002b4(this.f00012a.f000e2b));
			if (this.f00012a.f000e2a != null && (VerticalAlignment)this.f00012a.f000e2a != VerticalAlignment.None)
			{
				this.f00012d.m00070d("wp:align", c0000ec.m0002b8(this.f00012a.f000e2a));
			}
			else
			{
				int p = (this.f00012a.f000098 != null) ? c00026e.m00080c((double)this.f00012a.f000098) : 0;
				this.f00012d.m00070d("wp:posOffset", c000239.m00076b(p));
			}
			this.f00012d.m000709();
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x0005C5F4 File Offset: 0x0005A7F4
		private void m0000e5()
		{
			switch ((WrapType)((this.f00012a.f000e69 != null) ? this.f00012a.f000e69 : WrapType.None))
			{
			case WrapType.Inline:
				break;
			case WrapType.TopBottom:
				this.f00012d.m000708("wp:wrapTopAndBottom");
				this.f00012d.m000709();
				break;
			case WrapType.Square:
				this.f00012d.m000708("wp:wrapSquare");
				this.m0000e6();
				this.f00012d.m000709();
				return;
			case WrapType.None:
				this.f00012d.m00070c("wp:wrapNone");
				return;
			case WrapType.Tight:
				this.f00012d.m000708("wp:wrapTight");
				this.m0000e6();
				this.m0000e7();
				this.f00012d.m000709();
				return;
			case WrapType.Through:
				this.f00012d.m000708("wp:wrapThrough");
				this.m0000e6();
				this.m0000e7();
				this.f00012d.m000709();
				return;
			default:
				return;
			}
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x0005C6E8 File Offset: 0x0005A8E8
		private void m0000e6()
		{
			if (this.f00012a.f000e6a != null)
			{
				this.f00012d.m000a3a("wrapText", c0000ec.m0002ba((WrapSide)this.f00012a.f000e6a));
			}
		}

		// Token: 0x06001520 RID: 5408 RVA: 0x0005C71C File Offset: 0x0005A91C
		private void m0000e7()
		{
			this.f00012d.m000708("wp:wrapPolygon");
			this.f00012d.m000a3a("edited", this.f00012a.f000e43);
			if (this.f00012a.f000e20 != null)
			{
				c0002a3[] array = (c0002a3[])this.f00012a.f000e20;
				this.m0000e8(array[0]);
				for (int i = 1; i < array.Length; i++)
				{
					this.m0000e9(array[i]);
				}
				this.m0000e9(array[0]);
			}
			else
			{
				c000086.m00016a("wp:start", -389, 0, this.f00012d);
				c000086.m00016a("wp:lineTo", -389, 21340, this.f00012d);
				c000086.m00016a("wp:lineTo", 21795, 21340, this.f00012d);
				c000086.m00016a("wp:lineTo", 21795, 0, this.f00012d);
				c000086.m00016a("wp:lineTo", -389, 0, this.f00012d);
			}
			this.f00012d.m000709();
		}

		// Token: 0x06001521 RID: 5409 RVA: 0x0005C83C File Offset: 0x0005AA3C
		private void m0000e8(c0002a3 p0)
		{
			c000086.m00016a("wp:start", p0.f000cdc.f00075f, p0.f000cdd.f00075f, this.f00012d);
		}

		// Token: 0x06001522 RID: 5410 RVA: 0x0005C868 File Offset: 0x0005AA68
		private void m0000e9(c0002a3 p0)
		{
			c000086.m00016a("wp:lineTo", p0.f000cdc.f00075f, p0.f000cdd.f00075f, this.f00012d);
		}

		// Token: 0x06001523 RID: 5411 RVA: 0x0005C894 File Offset: 0x0005AA94
		private void m0000ea()
		{
			this.f00012d.m000708("wp:docPr");
			this.f00012d.m000a3a("id", this.f00012a.f000e81, 0);
			this.f00012d.m000a3a("name", this.f00012a.f000e1d, "Picture");
			this.f00012d.m000a3a("descr", this.f00012a.f000e1e);
			this.f00012d.m000a3a("hidden", this.f00012a.f000e48);
			this.m0000eb();
			this.f00012d.m000709();
		}

		// Token: 0x06001524 RID: 5412 RVA: 0x0005C93C File Offset: 0x0005AB3C
		private void m0000eb()
		{
			if (this.f00012a.f000e1f == null)
			{
				return;
			}
			this.f00012d.m000708("a:hlinkClick");
			this.f00012d.m000a3a("xmlns:a", "http://schemas.openxmlformats.org/drawingml/2006/main");
			this.f00012d.m000a3a("r:id", this.f000129.m0005b0((string)this.f00012a.f000e1f));
			this.f00012d.m000a3a("tgtFrame", this.f00012a.f000e7d);
			this.f00012d.m000a3a("tooltip", this.f00012a.f000e26);
			this.f00012d.m000709();
		}

		// Token: 0x06001525 RID: 5413 RVA: 0x0005C9E8 File Offset: 0x0005ABE8
		internal void m0000ec(Shape p0, c00005f p1)
		{
			this.f00012d = p1;
			this.f00012d.m000709();
			this.f00012d.m000709();
		}

		// Token: 0x06001526 RID: 5414 RVA: 0x0005CA08 File Offset: 0x0005AC08
		private void m0000ed()
		{
			c000086.m00016b("wp:extent", c00026e.m00080c(this.f00012c.Width), c00026e.m00080c(this.f00012c.Height), this.f00012d);
		}

		// Token: 0x06001527 RID: 5415 RVA: 0x0005CA3C File Offset: 0x0005AC3C
		private void m0000ee()
		{
			if (this.f00012a.f000e8c == null && this.f00012a.f000e8d == null && this.f00012a.f000e8e == null && this.f00012a.f000e8f == null)
			{
				return;
			}
			this.f00012d.m000708("wp:effectExtent");
			this.f00012d.m000a3a("l", this.f00012a.f000e8c, 0);
			this.f00012d.m000a3a("t", this.f00012a.f000e8d, 0);
			this.f00012d.m000a3a("r", this.f00012a.f000e8e, 0);
			this.f00012d.m000a3a("b", this.f00012a.f000e8f, 0);
			this.f00012d.m000709();
		}

		// Token: 0x06001528 RID: 5416 RVA: 0x0005CB20 File Offset: 0x0005AD20
		private void m0000ef()
		{
			this.f00012d.m000708("wp:cNvGraphicFramePr");
			this.m0000f0();
			this.f00012d.m000709();
		}

		// Token: 0x06001529 RID: 5417 RVA: 0x0005CB44 File Offset: 0x0005AD44
		private void m0000f0()
		{
			this.f00012d.m000708("a:graphicFrameLocks");
			this.f00012d.m000a3a("xmlns:a", "http://schemas.openxmlformats.org/drawingml/2006/main");
			this.f00012d.m000a3a("noChangeAspect", this.f00012a.f000cea);
			this.f00012d.m000a3a("noGrp", this.f00012a.f000cf1);
			this.f00012d.m000a3a("noMove", this.f00012a.f000ceb);
			this.f00012d.m000a3a("noSelect", this.f00012a.f000cec);
			this.f00012d.m000a3a("noDrilldown", this.f00012a.f000e8b);
			this.f00012d.m000a3a("noResize", this.f00012a.f000e8a);
			this.f00012d.m000709();
		}

		// Token: 0x0600152A RID: 5418 RVA: 0x0005CC24 File Offset: 0x0005AE24
		private void m0000f1()
		{
			this.f00012d.m000708("a:graphic");
			this.f00012d.m000a3a("xmlns:a", "http://schemas.openxmlformats.org/drawingml/2006/main");
			this.m0000f2();
			this.f00012d.m000709();
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x0005CC5C File Offset: 0x0005AE5C
		private void m0000f2()
		{
			this.f00012d.m000708("a:graphicData");
			this.f00012d.m000a3a("uri", "http://schemas.openxmlformats.org/drawingml/2006/picture");
			this.f00012b.m000153(this.f00012c, this.f00012a, this.f00012d);
			this.f00012d.m000709();
		}

		// Token: 0x0400156B RID: 5483
		private readonly i0001a5 f000129;

		// Token: 0x0400156C RID: 5484
		private readonly c0002a8 f00012a;

		// Token: 0x0400156D RID: 5485
		private readonly c000085 f00012b;

		// Token: 0x0400156E RID: 5486
		private Shape f00012c;

		// Token: 0x0400156F RID: 5487
		private c000367 f00012d;
	}
}
