using System;
using System.Drawing;
using Aspose.Words.NS013;
using Aspose.Words.NS068;

namespace Aspose.Words.NS072
{
	// Token: 0x020005D5 RID: 1493
	internal class c000655
	{
		// Token: 0x060039CB RID: 14795 RVA: 0x001355D8 File Offset: 0x001337D8
		internal c000655(c000624 context, c00062f stream)
		{
			this.f000129 = context;
			this.f000560 = stream;
		}

		// Token: 0x060039CC RID: 14796 RVA: 0x001355F0 File Offset: 0x001337F0
		internal void m0011b1(c0005ef p0)
		{
			this.m0011b2();
			bool p = this.f000129.p0004e8.p0004d8 || !c0001c3.m000660(p0.Text) || this.f000129.p0004ea;
			c0001d4 p2 = p0.p000237;
			c000628 c = this.f000129.p0004df.m000694(p2.p0000a1, p2.p0000ce, p);
			this.f000129.p0004e9.m001151(c, p2.p00013c, this.f000560);
			this.f000129.p0004e9.m001153(p0.p00069c, this.f000560);
			this.m0011b4(c, p0);
			if (!(p0.p00069b != Color.Empty) && !c.p000504)
			{
				this.m0011b5(0);
				this.f000129.p0004e9.m000169(p0.p0000e8, false, this.f000560);
			}
			else
			{
				if (p0.p0000e8 != Color.Empty)
				{
					this.m0011b5(2);
					this.f000129.p0004e9.m000169(p0.p0000e8, false, this.f000560);
				}
				else
				{
					this.m0011b5(1);
				}
				if (c.p000504)
				{
					float p3 = p0.p000237.p00013c / 30f;
					this.f000560.m001137("{0} w", c000622.m001144(p3));
					Color p4 = (p0.p0000e8 != Color.Empty) ? p0.p0000e8 : p0.p00069b;
					this.f000129.p0004e9.m000169(p4, true, this.f000560);
				}
				else
				{
					this.f000560.m001137("{0} w", c000622.m001144(0.5f));
					this.f000129.p0004e9.m000169(p0.p00069b, true, this.f000560);
				}
			}
			this.m0007c3(p0, c, p);
			this.f001c7f.X = this.f001c7f.X + p0.p00013c.Width;
			this.f001c7d = false;
		}

		// Token: 0x060039CD RID: 14797 RVA: 0x001357F8 File Offset: 0x001339F8
		internal void m0011b2()
		{
			if (this.f001c7c)
			{
				return;
			}
			this.f000560.m001137("BT");
			this.f001c7c = true;
			this.f001c7d = true;
			this.f001c80 = "Tj";
		}

		// Token: 0x060039CE RID: 14798 RVA: 0x0013582C File Offset: 0x00133A2C
		internal void m0011b3()
		{
			if (!this.f001c7c)
			{
				return;
			}
			this.f000560.m001137("ET");
			this.f001c7c = false;
		}

		// Token: 0x060039CF RID: 14799 RVA: 0x00135850 File Offset: 0x00133A50
		private void m0011b4(c000628 p0, c0005ef p1)
		{
			if (this.f001c7d || p0.p000503 || this.f000129.p0004e9.p0004eb.p0004f5.p000503)
			{
				this.m0011b6(p0, p1);
				return;
			}
			if (p1.p0001ed == this.f001c7f)
			{
				return;
			}
			float p2 = p1.p0001ed.X - this.f001c7e.X;
			float num = p1.p0001ed.Y - this.f001c7e.Y;
			if (num == this.f000129.p0004e9.p0004eb.p0004f4)
			{
				if (p1.p0001ed.X == this.f001c7e.X)
				{
					this.f001c80 = "'";
				}
				else
				{
					this.f000560.m001137("{0} {1} Td", c000622.m001144(p2), c000622.m001144(-num));
				}
			}
			else if (p1.p0001ed.X == this.f001c7e.X)
			{
				this.f000129.p0004e9.m001150(num, this.f000560);
				this.f001c80 = "'";
			}
			else
			{
				this.f000560.m001137("{0} {1} TD", c000622.m001144(p2), c000622.m001144(-num));
				this.f000129.p0004e9.p0004eb.p0004f4 = num;
			}
			this.f001c7e = p1.p0001ed;
			this.f001c7f = p1.p0001ed;
		}

		// Token: 0x060039D0 RID: 14800 RVA: 0x001359CC File Offset: 0x00133BCC
		private void m0011b5(int p0)
		{
			this.f000129.p0004e9.m001152(p0, this.f000560);
		}

		// Token: 0x060039D1 RID: 14801 RVA: 0x001359E8 File Offset: 0x00133BE8
		private void m0011b6(c000628 p0, c0005ef p1)
		{
			float p2 = p0.p000503 ? 0.34906587f : 0f;
			float x = p1.p0001ed.X;
			float y = p1.p0001ed.Y;
			this.f000560.m00116d(1f, 0f, p2, -1f, x, y, "Tm");
			this.f001c7e = p1.p0001ed;
			this.f001c7f = p1.p0001ed;
		}

		// Token: 0x060039D2 RID: 14802 RVA: 0x00135A64 File Offset: 0x00133C64
		private void m0007c3(c0005ef p0, c000628 p1, bool p2)
		{
			this.f000560.m000006("(");
			if (p2)
			{
				this.m0011b7(p0, (c00062c)p1);
			}
			else
			{
				this.m0011b8(p0, (c00063d)p1);
			}
			this.f000560.m001137(") {0}", this.f001c80);
			this.f001c80 = "Tj";
		}

		// Token: 0x060039D3 RID: 14803 RVA: 0x00135AC4 File Offset: 0x00133CC4
		private void m0011b7(c0005ef p0, c00062c p1)
		{
			foreach (char p2 in p0.Text)
			{
				int num = p1.m001168(p2);
				if (num >= 0)
				{
					this.f000560.m00113d(num);
				}
			}
		}

		// Token: 0x060039D4 RID: 14804 RVA: 0x00135B0C File Offset: 0x00133D0C
		private void m0011b8(c0005ef p0, c00063d p1)
		{
			p1.m001182(p0.Text);
			this.f000560.m0007c3(p0.Text);
		}

		// Token: 0x04002956 RID: 10582
		private const float f001c7a = 0.34906587f;

		// Token: 0x04002957 RID: 10583
		private const float f001c7b = 0.5f;

		// Token: 0x04002958 RID: 10584
		private readonly c000624 f000129;

		// Token: 0x04002959 RID: 10585
		private readonly c00062f f000560;

		// Token: 0x0400295A RID: 10586
		private bool f001c7c;

		// Token: 0x0400295B RID: 10587
		private bool f001c7d;

		// Token: 0x0400295C RID: 10588
		private PointF f001c7e;

		// Token: 0x0400295D RID: 10589
		private PointF f001c7f;

		// Token: 0x0400295E RID: 10590
		private string f001c80;
	}
}
