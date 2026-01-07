using System;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS035;
using Aspose.Words.NS045;

namespace Aspose.Words.NS018
{
	// Token: 0x02000276 RID: 630
	internal class c000085
	{
		// Token: 0x0600152C RID: 5420 RVA: 0x0005CCB8 File Offset: 0x0005AEB8
		internal c000085(i0001a5 context)
		{
			this.f000129 = context;
		}

		// Token: 0x0600152D RID: 5421 RVA: 0x0005CCC8 File Offset: 0x0005AEC8
		internal void m000153(Shape p0, c0002a8 p1, c000367 p2)
		{
			this.f00012c = p0;
			this.f00012a = p1;
			this.f00012d = p2;
			this.f00012d.m000708("pic:pic");
			this.f00012d.m000a3a("xmlns:pic", "http://schemas.openxmlformats.org/drawingml/2006/picture");
			this.m000154();
			this.m000158();
			this.m000160();
			this.f00012d.m000709();
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x0005CD2C File Offset: 0x0005AF2C
		private void m000154()
		{
			this.f00012d.m000708("pic:nvPicPr");
			this.m000155();
			this.m000156();
			this.f00012d.m000709();
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x0005CD58 File Offset: 0x0005AF58
		private void m000155()
		{
			this.f00012d.m000708("pic:cNvPr");
			this.f00012d.m000a3a("id", 0);
			this.f00012d.m000a3a("name", this.f00012a.f000e1d, "Picture");
			this.f00012d.m000a3a("descr", this.f00012a.f000e6d);
			this.f00012d.m000a3a("hidden", this.f00012a.f000e48);
			this.f00012d.m000709();
		}

		// Token: 0x06001530 RID: 5424 RVA: 0x0005CDE8 File Offset: 0x0005AFE8
		private void m000156()
		{
			this.f00012d.m000708("pic:cNvPicPr");
			this.f00012d.m000a3a("preferRelativeResize", this.f00012a.f000e0c);
			this.m000157();
			this.f00012d.m000709();
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x0005CE28 File Offset: 0x0005B028
		private void m000157()
		{
			this.f00012d.m000708("a:picLocks");
			this.f00012d.m000a3a("noAdjustHandles", this.f00012a.f000cf0);
			this.f00012d.m000a3a("noChangeAspect", this.f00012a.f000cea);
			this.f00012d.m000a3a("noChangeArrowheads", this.f00012a.f000e89);
			this.f00012d.m000a3a("noChangeShapeType", this.f00012a.f000e0d);
			this.f00012d.m000a3a("noCrop", this.f00012a.f000ced);
			this.f00012d.m000a3a("noEditPoints", this.f00012a.f000cee);
			this.f00012d.m000a3a("noGrp", this.f00012a.f000cf1);
			this.f00012d.m000a3a("noMove", this.f00012a.f000ceb);
			this.f00012d.m000a3a("noResize", this.f00012a.f000e8a);
			this.f00012d.m000a3a("noRot", this.f00012a.f000ce9);
			this.f00012d.m000a3a("noSelect", this.f00012a.f000cec);
			this.f00012d.m000709();
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x0005CF7C File Offset: 0x0005B17C
		private void m000158()
		{
			this.f00012d.m000708("pic:blipFill");
			this.f00012d.m000a3a("rotWithShape", this.f00012a.f000d74);
			this.m000159();
			this.m00015d();
			this.m00015f();
			this.f00012d.m000709();
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x0005CFD4 File Offset: 0x0005B1D4
		private void m000159()
		{
			this.f00012d.m000708("a:blip");
			if (this.f00012a.f000e6c != null)
			{
				this.f00012d.m000a3a("r:embed", this.f000129.m0005ae((byte[])this.f00012a.f000e6c));
			}
			if (this.f00012a.f000e6e != null)
			{
				this.f00012d.m000a3a("r:link", this.f000129.m0005af((string)this.f00012a.f000e6e));
			}
			this.m00015a();
			this.m00015b();
			this.m00015c();
			this.f00012d.m000709();
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x0005D080 File Offset: 0x0005B280
		private void m00015a()
		{
			if (this.f00012a.f000d1f == null)
			{
				return;
			}
			this.f00012d.m000708("a:clrChange");
			Color color = (Color)this.f00012a.f000d1f;
			c000086.m000169("a:clrFrom", color, this.f00012d);
			Color p = Color.FromArgb(0, color);
			c000086.m000169("a:clrTo", p, this.f00012d);
			this.f00012d.m000709();
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x0005D0F4 File Offset: 0x0005B2F4
		private void m00015b()
		{
			if (this.f00012a.f000d21 == null && this.f00012a.f000d20 == null)
			{
				return;
			}
			this.f00012d.m000708("a:lum");
			if (this.f00012a.f000d21 != null)
			{
				this.f00012d.m000a3a("bright", c0000f1.m0002e3((int)this.f00012a.f000d21));
			}
			if (this.f00012a.f000d20 != null)
			{
				this.f00012d.m000a3a("contrast", c0000f1.m0002e5((int)this.f00012a.f000d20));
			}
			this.f00012d.m000709();
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x0005D19C File Offset: 0x0005B39C
		private void m00015c()
		{
			if (this.f00012a.f000d31 != null && (bool)this.f00012a.f000d31)
			{
				this.f00012d.m00070c("a:grayscl");
			}
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x0005D1D0 File Offset: 0x0005B3D0
		private void m00015d()
		{
			if (this.f00012a.f000d1d == null && this.f00012a.f000d1b == null && this.f00012a.f000d1e == null && this.f00012a.f000d1c == null)
			{
				return;
			}
			this.f00012d.m000708("a:srcRect");
			this.m00015e("l", this.f00012a.f000d1d);
			this.m00015e("t", this.f00012a.f000d1b);
			this.m00015e("r", this.f00012a.f000d1e);
			this.m00015e("b", this.f00012a.f000d1c);
			this.f00012d.m000709();
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x0005D288 File Offset: 0x0005B488
		private void m00015e(string p0, object p1)
		{
			if (p1 != null)
			{
				this.f00012d.m000a3a(p0, c0000f1.m0002e1((int)p1));
			}
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x0005D2A4 File Offset: 0x0005B4A4
		private void m00015f()
		{
			this.f00012d.m000708("a:stretch");
			this.f00012d.m00070c("a:fillRect");
			this.f00012d.m000709();
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x0005D2D4 File Offset: 0x0005B4D4
		private void m000160()
		{
			this.f00012d.m000708("pic:spPr");
			if (this.f00012a.f000e00 != null)
			{
				this.f00012d.m000a3a("bwMode", c0000ec.m0002aa((enum0001a6)this.f00012a.f000e00));
			}
			this.m000161();
			this.m000162();
			this.m000163();
			this.m000164();
			this.f00012d.m000709();
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x0005D348 File Offset: 0x0005B548
		private void m000161()
		{
			this.f00012d.m000708("a:xfrm");
			if (this.f00012a.f000e68 != null)
			{
				FlipOrientation flipOrientation = (FlipOrientation)this.f00012a.f000e68;
				if ((flipOrientation & FlipOrientation.Horizontal) != FlipOrientation.None)
				{
					this.f00012d.m000a3a("flipH", true);
				}
				if ((flipOrientation & FlipOrientation.Vertical) != FlipOrientation.None)
				{
					this.f00012d.m000a3a("flipV", true);
				}
			}
			if (this.f00012a.f000ce7 != null)
			{
				this.f00012d.m000a3a("rot", c0000f6.m000310((int)this.f00012a.f000ce7));
			}
			c000086.m00016a("a:off", 0, 0, this.f00012d);
			c000086.m00016b("a:ext", c00026e.m00080c((double)this.f00012a.f000a46), c00026e.m00080c((double)this.f00012a.f000c1c), this.f00012d);
			this.f00012d.m000709();
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x0005D438 File Offset: 0x0005B638
		private void m000162()
		{
			this.f00012d.m000708("a:prstGeom");
			this.f00012d.m000a3a("prst", "rect");
			this.f00012d.m00070c("a:avLst");
			this.f00012d.m000709();
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x0005D488 File Offset: 0x0005B688
		private void m000163()
		{
			bool flag = this.f00012a.f000d75 == null || (bool)this.f00012a.f000d75;
			if (flag)
			{
				this.m000168(this.f00012a.f0007ab);
				return;
			}
			this.f00012d.m00070c("a:noFill");
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x0005D4DC File Offset: 0x0005B6DC
		private void m000164()
		{
			if (this.f00012a.f000d9e == null && this.f00012a.f000d83 == null && this.f00012a.f000a2f == null && this.f00012a.f0007ac == null)
			{
				return;
			}
			this.f00012d.m000708("a:ln");
			this.f00012d.m000a3a("w", this.f00012a.f000d83);
			if (this.f00012a.f000a2f != null)
			{
				this.f00012d.m000a3a("cmpd", c0000ec.m0002ac((ShapeLineStyle)this.f00012a.f000a2f));
			}
			if (this.f00012a.f000d8e != null)
			{
				this.f00012d.m000a3a("cap", c0000ec.m0002ae((EndCap)this.f00012a.f000d8e));
			}
			if (this.f00012a.f000d9b != null)
			{
				this.f00012d.m000a3a("align", c0000ec.m0002b0((bool)this.f00012a.f000d9b));
			}
			bool flag = this.f00012a.f000d9e == null || (bool)this.f00012a.f000d9e;
			if (flag)
			{
				this.m000168(this.f00012a.f0007ac);
			}
			else
			{
				this.f00012d.m00070c("a:noFill");
			}
			this.m000165();
			this.m000166();
			this.m000167("a:headEnd", this.f00012a.f000d87, this.f00012a.f000d8a, this.f00012a.f000d89);
			this.m000167("a:tailEnd", this.f00012a.f000d88, this.f00012a.f000d8c, this.f00012a.f000d8b);
			this.f00012d.m000709();
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x0005D6A0 File Offset: 0x0005B8A0
		private void m000165()
		{
			if (this.f00012a.f000d85 == null)
			{
				return;
			}
			this.f00012d.m000708("a:prstDash");
			this.f00012d.m000a3a("val", c0000ec.m0002c0((DashStyle)this.f00012a.f000d85));
			this.f00012d.m000709();
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x0005D6FC File Offset: 0x0005B8FC
		private void m000166()
		{
			if (this.f00012a.f000d8d == null)
			{
				return;
			}
			switch ((JoinStyle)this.f00012a.f000d8d)
			{
			case JoinStyle.Bevel:
				this.f00012d.m00070c("a:bevel");
				return;
			case JoinStyle.Miter:
				this.f00012d.m000708("a:miter");
				if (this.f00012a.f000d84 != null)
				{
					this.f00012d.m000a3a("lim", c0000f1.m0002e1((int)this.f00012a.f000d84));
				}
				this.f00012d.m000709();
				return;
			case JoinStyle.Round:
				this.f00012d.m00070c("a:round");
				return;
			default:
				throw new InvalidOperationException("Unknown line join style.");
			}
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x0005D7BC File Offset: 0x0005B9BC
		private void m000167(string p0, object p1, object p2, object p3)
		{
			if (p1 == null && p2 == null && p3 == null)
			{
				return;
			}
			this.f00012d.m000708(p0);
			if (p1 != null)
			{
				this.f00012d.m000a3a("type", c0000ec.m0002c6((ArrowType)p1));
			}
			if (p2 != null)
			{
				this.f00012d.m000a3a("len", c0000ec.m0002c4((ArrowLength)p2));
			}
			if (p3 != null)
			{
				this.f00012d.m000a3a("w", c0000ec.m0002c2((ArrowWidth)p3));
			}
			this.f00012d.m000709();
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x0005D848 File Offset: 0x0005BA48
		private void m000168(object p0)
		{
			if (p0 != null)
			{
				c000086.m000169("a:solidFill", (Color)p0, this.f00012d);
			}
		}

		// Token: 0x04001570 RID: 5488
		private readonly i0001a5 f000129;

		// Token: 0x04001571 RID: 5489
		private c000367 f00012d;

		// Token: 0x04001572 RID: 5490
		private Shape f00012c;

		// Token: 0x04001573 RID: 5491
		private c0002a8 f00012a;
	}
}
