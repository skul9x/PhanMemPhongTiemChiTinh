using System;
using System.Collections;
using System.Drawing;
using Aspose.Words.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS035;
using Aspose.Words.NS037;
using Aspose.Words.NS054;

namespace Aspose.Words.NS036
{
	// Token: 0x02000351 RID: 849
	internal class c0000f0
	{
		// Token: 0x06001DE1 RID: 7649 RVA: 0x0009E054 File Offset: 0x0009C254
		internal c0000f0(c0004c1 reader)
		{
			this.f000053 = reader;
		}

		// Token: 0x06001DE2 RID: 7650 RVA: 0x0009E064 File Offset: 0x0009C264
		internal ShapeBase m0002d1()
		{
			this.f00059d = new c0001be();
			this.f00059d.SetAttr(4135, true);
			this.f00012c = null;
			while (this.p0000a5.m000238("drawing"))
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null)
				{
					if (p0001e == "anchor")
					{
						this.m0002d2(WrapType.None);
						continue;
					}
					if (p0001e == "inline")
					{
						this.m0002d2(WrapType.Inline);
						continue;
					}
				}
				this.p0000a5.m00087d();
			}
			return this.f00012c;
		}

		// Token: 0x06001DE3 RID: 7651 RVA: 0x0009E0FC File Offset: 0x0009C2FC
		private void m0002d2(WrapType p0)
		{
			this.f00059d.SetAttr(4097, p0);
			bool flag = false;
			while (this.p0000a5.m000881())
			{
				string p0001e;
				switch (p0001e = this.p0000a5.p0001e3)
				{
				case "allowOverlap":
					this.f00059d.SetAttr(950, c0001b6.m0005f1(this.p0000a5.p000158));
					break;
				case "behindDoc":
					this.f00059d.SetAttr(954, c0001b6.m0005f1(this.p0000a5.p000158));
					break;
				case "distB":
					this.f00059d.SetAttr(903, c000239.m00076c(this.p0000a5.p000158));
					break;
				case "distL":
					this.f00059d.SetAttr(900, c000239.m00076c(this.p0000a5.p000158));
					break;
				case "distR":
					this.f00059d.SetAttr(902, c000239.m00076c(this.p0000a5.p000158));
					break;
				case "distT":
					this.f00059d.SetAttr(901, c000239.m00076c(this.p0000a5.p000158));
					break;
				case "hidden":
					this.f00059d.SetAttr(958, c0001b6.m0005f1(this.p0000a5.p000158));
					break;
				case "layoutInCell":
					this.f00059d.SetAttr(944, c0001b6.m0005f1(this.p0000a5.p000158));
					break;
				case "locked":
					this.f00059d.SetAttr(4099, c0001b6.m0005f1(this.p0000a5.p000158));
					break;
				case "relativeHeight":
					this.f00059d.SetAttr(4133, c000239.m00076c(this.p0000a5.p000158));
					break;
				case "simplePos":
					flag = c0001b6.m0005f1(this.p0000a5.p000158);
					break;
				}
			}
			this.p0000a5.m000880();
			string p0001e2 = this.p0000a5.p0001e3;
			while (this.p0000a5.m000238(p0001e2))
			{
				string p0001e3;
				switch (p0001e3 = this.p0000a5.p0001e3)
				{
				case "cNvGraphicFramePr":
					this.m0002d5();
					continue;
				case "docPr":
					this.m0002d6();
					continue;
				case "effectExtent":
					this.m0002d3();
					continue;
				case "extent":
				{
					Size size = c0000ee.m0002ce(this.p0000a5);
					this.f00059d.SetAttr(4131, c00026e.m00080d(size.Width));
					this.f00059d.SetAttr(4132, c00026e.m00080d(size.Height));
					continue;
				}
				case "graphic":
					this.m0002d8();
					continue;
				case "positionH":
					this.m0002da();
					continue;
				case "positionV":
					this.m0002db();
					continue;
				case "simplePos":
					if (flag)
					{
						this.m0002dc();
						continue;
					}
					this.p0000a5.m00087d();
					continue;
				case "wrapNone":
					this.m0002dd(WrapType.None);
					continue;
				case "wrapSquare":
					this.m0002dd(WrapType.Square);
					continue;
				case "wrapThrough":
					this.m0002dd(WrapType.Through);
					continue;
				case "wrapTight":
					this.m0002dd(WrapType.Tight);
					continue;
				case "wrapTopAndBottom":
					this.m0002dd(WrapType.TopBottom);
					continue;
				}
				this.p0000a5.m00087d();
			}
		}

		// Token: 0x06001DE4 RID: 7652 RVA: 0x0009E60C File Offset: 0x0009C80C
		private void m0002d3()
		{
			Rectangle rectangle = c0000ee.m0002cf(this.p0000a5);
			this.f00059d.SetAttr(4143, rectangle.Left);
			this.f00059d.SetAttr(4144, rectangle.Top);
			this.f00059d.SetAttr(4145, rectangle.Right);
			this.f00059d.SetAttr(4146, rectangle.Bottom);
		}

		// Token: 0x06001DE5 RID: 7653 RVA: 0x0009E698 File Offset: 0x0009C898
		private void m0002d4()
		{
			ArrayList arrayList = new ArrayList();
			while (this.p0000a5.m000238("wrapPolygon"))
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null && (p0001e == "start" || p0001e == "lineTo"))
				{
					arrayList.Add(c0000ee.m0002cd(this.p0000a5));
				}
				else
				{
					this.p0000a5.m00087d();
				}
			}
			Point point = (Point)arrayList[0];
			Point point2 = (Point)arrayList[arrayList.Count - 1];
			if (point.Equals(point2))
			{
				arrayList.RemoveAt(arrayList.Count - 1);
			}
			c0002a3[] array = new c0002a3[arrayList.Count];
			for (int i = 0; i < arrayList.Count; i++)
			{
				array[i] = new c0002a3((Point)arrayList[i]);
			}
			this.f00059d.SetAttr(899, array);
		}

		// Token: 0x06001DE6 RID: 7654 RVA: 0x0009E7A4 File Offset: 0x0009C9A4
		private void m0002d5()
		{
			while (this.p0000a5.m000238("cNvGraphicFramePr"))
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null)
				{
					if (p0001e == "extLst")
					{
						continue;
					}
					if (p0001e == "graphicFrameLocks")
					{
						c0000ee.m0002d0(this.p0000a5, this.f00059d);
						continue;
					}
				}
				this.p0000a5.m00087d();
			}
		}

		// Token: 0x06001DE7 RID: 7655 RVA: 0x0009E80C File Offset: 0x0009CA0C
		private void m0002d6()
		{
			while (this.p0000a5.m000881())
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null)
				{
					if (!(p0001e == "descr"))
					{
						if (!(p0001e == "hidden"))
						{
							if (!(p0001e == "id"))
							{
								if (p0001e == "name")
								{
									this.f00059d.SetAttr(896, this.p0000a5.p000158);
								}
							}
							else
							{
								this.f00059d.SetAttr(4124, c000239.m00076c(this.p0000a5.p000158));
							}
						}
						else
						{
							this.f00059d.SetAttr(958, c0001b6.m0005f1(this.p0000a5.p000158));
						}
					}
					else
					{
						this.f00059d.SetAttr(897, this.p0000a5.p000158);
					}
				}
			}
			while (this.p0000a5.m000238("docPr"))
			{
				string p0001e2;
				if ((p0001e2 = this.p0000a5.p0001e3) != null)
				{
					if (p0001e2 == "hlinkClick")
					{
						this.m0002d7();
						continue;
					}
					if (!(p0001e2 == "extLst") && !(p0001e2 == "hlinkHover"))
					{
					}
				}
				this.p0000a5.m00087d();
			}
		}

		// Token: 0x06001DE8 RID: 7656 RVA: 0x0009E960 File Offset: 0x0009CB60
		private void m0002d7()
		{
			while (this.p0000a5.m000881())
			{
				string p0001e;
				switch (p0001e = this.p0000a5.p0001e3)
				{
				case "id":
					this.f00059d.SetAttr(898, this.f000053.m0004a6(this.p0000a5.p000158));
					break;
				case "tgtFrame":
					this.f00059d.SetAttr(4120, this.p0000a5.p000158);
					break;
				case "tooltip":
					this.f00059d.SetAttr(909, this.p0000a5.p000158);
					break;
				}
			}
			while (this.p0000a5.m000238("hlinkClick"))
			{
				string p0001e2;
				if ((p0001e2 = this.p0000a5.p0001e3) != null && !(p0001e2 == "extLst"))
				{
					p0001e2 == "snd";
				}
				this.p0000a5.m00087d();
			}
		}

		// Token: 0x06001DE9 RID: 7657 RVA: 0x0009EAF0 File Offset: 0x0009CCF0
		private void m0002d8()
		{
			while (this.p0000a5.m000238("graphic"))
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null && p0001e == "graphicData")
				{
					this.m0002d9();
				}
				else
				{
					this.p0000a5.m00087d();
				}
			}
		}

		// Token: 0x06001DEA RID: 7658 RVA: 0x0009EB40 File Offset: 0x0009CD40
		private void m0002d9()
		{
			while (this.p0000a5.m000881())
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null)
				{
					p0001e == "uri";
				}
			}
			while (this.p0000a5.m000238("graphicData"))
			{
				string p0001e2;
				if ((p0001e2 = this.p0000a5.p0001e3) != null)
				{
					if (p0001e2 == "pic")
					{
						this.f00059d.SetAttr(4134, ShapeType.Image);
						Shape shape = new Shape(this.f000053.p00001f);
						shape.p00027b = this.f00059d;
						c0000f5.m0002fd(this.f000053, shape);
						this.f00012c = shape;
						continue;
					}
					if (p0001e2 == "chart")
					{
						this.p0000a5.m00087d();
						continue;
					}
					if (p0001e2 == "relIds")
					{
						this.p0000a5.m00087d();
						continue;
					}
				}
				this.p0000a5.m00087d();
			}
		}

		// Token: 0x06001DEB RID: 7659 RVA: 0x0009EC3C File Offset: 0x0009CE3C
		private void m0002da()
		{
			while (this.p0000a5.m000881())
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null && p0001e == "relativeFrom")
				{
					this.f00059d.SetAttr(912, c0000ec.m0002b1(this.p0000a5.p000158));
				}
			}
			while (this.p0000a5.m000238("positionH"))
			{
				string p0001e2;
				if ((p0001e2 = this.p0000a5.p0001e3) != null)
				{
					if (p0001e2 == "align")
					{
						this.f00059d.SetAttr(911, c0000ec.m0002b5(this.p0000a5.m000545()));
						continue;
					}
					if (p0001e2 == "posOffset")
					{
						this.f00059d.SetAttr(4129, c00026e.m00080d(c000239.m00076c(this.p0000a5.m000545())));
						continue;
					}
				}
				this.p0000a5.m00087d();
			}
		}

		// Token: 0x06001DEC RID: 7660 RVA: 0x0009ED34 File Offset: 0x0009CF34
		private void m0002db()
		{
			while (this.p0000a5.m000881())
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null && p0001e == "relativeFrom")
				{
					this.f00059d.SetAttr(914, c0000ec.m0002b3(this.p0000a5.p000158));
				}
			}
			while (this.p0000a5.m000238("positionV"))
			{
				string p0001e2;
				if ((p0001e2 = this.p0000a5.p0001e3) != null)
				{
					if (p0001e2 == "align")
					{
						this.f00059d.SetAttr(913, c0000ec.m0002b7(this.p0000a5.m000545()));
						continue;
					}
					if (p0001e2 == "posOffset")
					{
						this.f00059d.SetAttr(4130, c00026e.m00080d(c000239.m00076c(this.p0000a5.m000545())));
						continue;
					}
				}
				this.p0000a5.m00087d();
			}
		}

		// Token: 0x06001DED RID: 7661 RVA: 0x0009EE2C File Offset: 0x0009D02C
		private void m0002dc()
		{
			this.f00059d.SetAttr(912, RelativeHorizontalPosition.Page);
			this.f00059d.SetAttr(911, HorizontalAlignment.None);
			this.f00059d.SetAttr(914, RelativeVerticalPosition.Page);
			this.f00059d.SetAttr(913, VerticalAlignment.None);
			Point point = c0000ee.m0002cd(this.p0000a5);
			this.f00059d.SetAttr(4129, c00026e.m00080d(point.X));
			this.f00059d.SetAttr(4130, c00026e.m00080d(point.Y));
		}

		// Token: 0x06001DEE RID: 7662 RVA: 0x0009EEE0 File Offset: 0x0009D0E0
		private void m0002dd(WrapType p0)
		{
			this.f00059d.SetAttr(4097, p0);
			while (this.p0000a5.m000881())
			{
				string p0001e;
				if ((p0001e = this.p0000a5.p0001e3) != null)
				{
					if (!(p0001e == "distB"))
					{
						if (!(p0001e == "distL"))
						{
							if (!(p0001e == "distR"))
							{
								if (!(p0001e == "distT"))
								{
									if (p0001e == "wrapText")
									{
										this.f00059d.SetAttr(4098, c0000ec.m0002b9(this.p0000a5.p000158));
									}
								}
								else
								{
									this.f00059d.SetAttr(901, c000239.m00076c(this.p0000a5.p000158));
								}
							}
							else
							{
								this.f00059d.SetAttr(902, c000239.m00076c(this.p0000a5.p000158));
							}
						}
						else
						{
							this.f00059d.SetAttr(900, c000239.m00076c(this.p0000a5.p000158));
						}
					}
					else
					{
						this.f00059d.SetAttr(903, c000239.m00076c(this.p0000a5.p000158));
					}
				}
			}
			this.p0000a5.m000880();
			string p0001e2 = this.p0000a5.p0001e3;
			while (this.p0000a5.m000238(p0001e2))
			{
				string p0001e3;
				if ((p0001e3 = this.p0000a5.p0001e3) != null)
				{
					if (p0001e3 == "effectExtent")
					{
						this.m0002d3();
						continue;
					}
					if (p0001e3 == "wrapPolygon")
					{
						this.m0002d4();
						continue;
					}
				}
				this.p0000a5.m00087d();
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06001DEF RID: 7663 RVA: 0x0009F0A8 File Offset: 0x0009D2A8
		private c0004c6 p0000a5
		{
			get
			{
				return this.f000053.p0000a5;
			}
		}

		// Token: 0x040019A9 RID: 6569
		private readonly c0004c1 f000053;

		// Token: 0x040019AA RID: 6570
		private c0001be f00059d;

		// Token: 0x040019AB RID: 6571
		private ShapeBase f00012c;
	}
}
