using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Aspose.Words.NS072
{
	// Token: 0x020005AB RID: 1451
	internal class c000625
	{
		// Token: 0x0600383F RID: 14399 RVA: 0x00130330 File Offset: 0x0012E530
		internal c000625(c000624 context)
		{
			this.f000129 = context;
		}

		// Token: 0x06003840 RID: 14400 RVA: 0x0013034C File Offset: 0x0012E54C
		internal void m00114b()
		{
			this.f001bb3 = new c000626();
		}

		// Token: 0x06003841 RID: 14401 RVA: 0x0013035C File Offset: 0x0012E55C
		internal void m00114c(c00062f p0)
		{
			p0.m001137("q");
			this.f001bb4.Push(this.f001bb3.m0000f3());
		}

		// Token: 0x06003842 RID: 14402 RVA: 0x00130380 File Offset: 0x0012E580
		internal void m00114d(c00062f p0)
		{
			p0.m001137("Q");
			this.f001bb3 = (this.f001bb4.Pop() as c000626);
		}

		// Token: 0x06003843 RID: 14403 RVA: 0x001303A4 File Offset: 0x0012E5A4
		internal void m00114e(Matrix p0, c00062f p1)
		{
			p1.m00116d(p0, "cm");
			this.f001bb3.p0004ed.Multiply(p0);
		}

		// Token: 0x06003844 RID: 14404 RVA: 0x001303C4 File Offset: 0x0012E5C4
		internal void m00114f(c000627 p0, bool p1, c00062f p2)
		{
			if (p1)
			{
				if (p0 == this.f001bb3.p0004ee)
				{
					return;
				}
				this.f001bb3.p0004ee = p0;
			}
			else
			{
				if (p0 == this.f001bb3.p0004ef)
				{
					return;
				}
				this.f001bb3.p0004ef = p0;
			}
			p2.m001137("/{0} {1}", p0.p000500, p1 ? "CS" : "cs");
		}

		// Token: 0x06003845 RID: 14405 RVA: 0x0013042C File Offset: 0x0012E62C
		internal void m000169(Color p0, bool p1, c00062f p2)
		{
			if (p1)
			{
				if (this.f001bb3.p0004ee == c000627.p0004fd && p0.ToArgb() == this.f001bb3.p0004f0.ToArgb())
				{
					return;
				}
				this.f001bb3.p0004ee = c000627.p0004fd;
				this.f001bb3.p0004f0 = p0;
			}
			else
			{
				if (this.f001bb3.p0004ef == c000627.p0004fd && p0.ToArgb() == this.f001bb3.p0004f3.ToArgb())
				{
					return;
				}
				this.f001bb3.p0004ef = c000627.p0004fd;
				this.f001bb3.p0004f3 = p0;
			}
			if (p0.A < 255)
			{
				c000641 c = this.f000129.p0004df.m001160();
				float num = (float)p0.A / 255f;
				if (p1)
				{
					this.f001bb3.p0004f1 = num;
				}
				else
				{
					this.f001bb3.p0004f2 = num;
				}
				c.p00050c = this.f001bb3.p0004f2;
				c.p0004f1 = this.f001bb3.p0004f1;
				c000625.m001159(c, p2);
				this.f001bb1 = true;
				this.f001bb2 = true;
			}
			else if (this.f001bb2)
			{
				this.f001bb2 = false;
				c000641 c2 = this.f000129.p0004df.m001160();
				if (p1)
				{
					this.f001bb3.p0004f1 = 1f;
				}
				else
				{
					this.f001bb3.p0004f2 = 1f;
				}
				c2.p00050c = this.f001bb3.p0004f2;
				c2.p0004f1 = this.f001bb3.p0004f1;
				c000625.m001159(c2, p2);
			}
			p2.m001137("{0} {1}", c000622.m001146(p0), p1 ? "RG" : "rg");
		}

		// Token: 0x06003846 RID: 14406 RVA: 0x001305EC File Offset: 0x0012E7EC
		internal void m001150(float p0, c00062f p1)
		{
			if (p0 == this.f001bb3.p0004f4)
			{
				return;
			}
			this.f001bb3.p0004f4 = p0;
			p1.m001137("{0} TL", c000622.m001144(p0));
		}

		// Token: 0x06003847 RID: 14407 RVA: 0x0013061C File Offset: 0x0012E81C
		internal void m001151(c000628 p0, float p1, c00062f p2)
		{
			if (p0 == this.f001bb3.p0004f5 && p1 == this.f001bb3.p0004f6)
			{
				return;
			}
			this.f001bb3.p0004f5 = p0;
			this.f001bb3.p0004f6 = p1;
			p2.m001137("/{0} {1} Tf", p0.p0004e6, c000622.m001144(p1));
		}

		// Token: 0x06003848 RID: 14408 RVA: 0x00130678 File Offset: 0x0012E878
		internal void m001152(int p0, c00062f p1)
		{
			if (p0 == this.f001bb3.p0004f7)
			{
				return;
			}
			this.f001bb3.p0004f7 = p0;
			p1.m001137("{0} Tr", p0);
		}

		// Token: 0x06003849 RID: 14409 RVA: 0x001306A8 File Offset: 0x0012E8A8
		internal void m001153(float p0, c00062f p1)
		{
			if (p0 == this.f001bb3.p0004f8)
			{
				return;
			}
			this.f001bb3.p0004f8 = p0;
			p1.m001137("{0} Tc", p0);
		}

		// Token: 0x0600384A RID: 14410 RVA: 0x001306D8 File Offset: 0x0012E8D8
		internal void m001154(float p0, c00062f p1)
		{
			if (p0 == this.f001bb3.p00041a)
			{
				return;
			}
			this.f001bb3.p00041a = p0;
			p1.m001137("{0} w", c000622.m001144(p0));
		}

		// Token: 0x0600384B RID: 14411 RVA: 0x00130708 File Offset: 0x0012E908
		internal void m001155(int p0, c00062f p1)
		{
			if (p0 == this.f001bb3.p0004f9)
			{
				return;
			}
			this.f001bb3.p0004f9 = p0;
			p1.m001137("{0} J", p0);
		}

		// Token: 0x0600384C RID: 14412 RVA: 0x00130738 File Offset: 0x0012E938
		internal void m001156(int p0, c00062f p1)
		{
			if (p0 == this.f001bb3.p0004fa)
			{
				return;
			}
			this.f001bb3.p0004fa = p0;
			p1.m001137("{0} j", p0);
		}

		// Token: 0x0600384D RID: 14413 RVA: 0x00130768 File Offset: 0x0012E968
		internal void m001157(float p0, c00062f p1)
		{
			if (p0 == this.f001bb3.p0004fb)
			{
				return;
			}
			this.f001bb3.p0004fb = p0;
			p1.m001137("{0} M", c000622.m001144(p0));
		}

		// Token: 0x0600384E RID: 14414 RVA: 0x00130798 File Offset: 0x0012E998
		internal static void m001158(float[] p0, float p1, c00062f p2)
		{
			p2.m001137("[{0}] {1} d", c000622.m001145(p0), c000622.m001144(p1));
		}

		// Token: 0x0600384F RID: 14415 RVA: 0x001307B4 File Offset: 0x0012E9B4
		private static void m001159(c000641 p0, c00062f p1)
		{
			p1.m001137("/{0} gs", p0.p0004e6);
		}

		// Token: 0x06003850 RID: 14416 RVA: 0x001307C8 File Offset: 0x0012E9C8
		internal RectangleF m000027(RectangleF p0)
		{
			PointF[] array = new PointF[]
			{
				new PointF(p0.Left, p0.Top),
				new PointF(p0.Right, p0.Bottom)
			};
			this.f001bb3.p0004ed.TransformPoints(array);
			return new RectangleF
			{
				X = Math.Min(array[0].X, array[1].X),
				Y = Math.Min(array[0].Y, array[1].Y),
				Width = Math.Abs(array[0].X - array[1].X),
				Height = Math.Abs(array[0].Y - array[1].Y)
			};
		}

		// Token: 0x06003851 RID: 14417 RVA: 0x001308C8 File Offset: 0x0012EAC8
		internal PointF m000027(PointF p0)
		{
			PointF[] array = new PointF[]
			{
				p0
			};
			this.f001bb3.p0004ed.TransformPoints(array);
			return array[0];
		}

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x06003852 RID: 14418 RVA: 0x00130908 File Offset: 0x0012EB08
		internal c000626 p0004eb
		{
			get
			{
				return this.f001bb3;
			}
		}

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x06003853 RID: 14419 RVA: 0x00130910 File Offset: 0x0012EB10
		internal bool p0004ec
		{
			get
			{
				return this.f001bb1;
			}
		}

		// Token: 0x0400287E RID: 10366
		private bool f001bb1;

		// Token: 0x0400287F RID: 10367
		private bool f001bb2;

		// Token: 0x04002880 RID: 10368
		private readonly c000624 f000129;

		// Token: 0x04002881 RID: 10369
		private c000626 f001bb3;

		// Token: 0x04002882 RID: 10370
		private readonly Stack f001bb4 = new Stack();
	}
}
