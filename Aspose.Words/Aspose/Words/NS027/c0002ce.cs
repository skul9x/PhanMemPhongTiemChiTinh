using System;
using System.Collections;
using System.Drawing;
using System.Text;
using Aspose.Words.NS067;
using Aspose.Words.NS069;

namespace Aspose.Words.NS027
{
	// Token: 0x020002D0 RID: 720
	internal class c0002ce : c0002c7
	{
		// Token: 0x06001940 RID: 6464 RVA: 0x00075C20 File Offset: 0x00073E20
		internal c0002ce(c00057e part) : base(part)
		{
		}

		// Token: 0x06001941 RID: 6465 RVA: 0x00075C34 File Offset: 0x00073E34
		internal override void m0005dd(c0002d0 p0)
		{
			p0.m00091f(this);
			bool flag = false;
			this.f0001cb = this.p00022d;
			while (!flag && this.f0001cb != null)
			{
				new c0002d5(this.f0001cb, this.f000f20.p0003f1).m0005dd(p0);
				flag = this.f0001cb.p0003ec;
				this.f0001cb = this.f0001cb.m000f29();
			}
			p0.m000920(this);
		}

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001942 RID: 6466 RVA: 0x00075CA4 File Offset: 0x00073EA4
		internal Shading p000218
		{
			get
			{
				return c0005a8.m000fb3(this.p00022b.p000218);
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06001943 RID: 6467 RVA: 0x00075CB8 File Offset: 0x00073EB8
		internal c0002cf p000219
		{
			get
			{
				if (this.f000f5f == null && this.p00022a)
				{
					string description = c0002ce.m000914(this.p00022d.p000212);
					this.f000f5f = new c0002cf((int)this.p00022b.p0005db, description);
				}
				return this.f000f5f;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001944 RID: 6468 RVA: 0x00075D04 File Offset: 0x00073F04
		internal bool p00021a
		{
			get
			{
				return this.p00022e.p000427;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001945 RID: 6469 RVA: 0x00075D14 File Offset: 0x00073F14
		internal bool p00021b
		{
			get
			{
				return this.p00022e.p000425;
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001946 RID: 6470 RVA: 0x00075D24 File Offset: 0x00073F24
		internal TabStopCollection p00021c
		{
			get
			{
				TabStopCollection tabStopCollection = new TabStopCollection();
				c00058e p00022b = this.p00022b;
				if (0 < p00022b.p000682)
				{
					ArrayList arrayList = new ArrayList(p00022b.p00067f);
					for (int i = 0; i < arrayList.Count; i++)
					{
						arrayList[i] = c000603.m00109b((int)arrayList[i]);
					}
					float[] array = arrayList.ToArray(typeof(float)) as float[];
					TabLeader[] p = p00022b.p000681;
					TabAlignment[] p2 = p00022b.p000680;
					for (int j = 0; j < p00022b.p000682; j++)
					{
						tabStopCollection.Add((double)array[j], p2[j], p[j]);
					}
				}
				return tabStopCollection;
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x06001947 RID: 6471 RVA: 0x00075DD8 File Offset: 0x00073FD8
		internal Border p00021d
		{
			get
			{
				if (this.f000f5b == null)
				{
					this.f000f5b = (this.p00022c ? Border.f0014c8 : c0005a8.m00039f(this.p00022b.p000452.get_p000013(BorderType.Left)));
				}
				return this.f000f5b;
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x06001948 RID: 6472 RVA: 0x00075E14 File Offset: 0x00074014
		internal Border p00021e
		{
			get
			{
				if (this.f000f5c == null)
				{
					this.f000f5c = (this.p00022c ? Border.f0014c8 : c0005a8.m00039f(this.p00022b.p000452.get_p000013(BorderType.Right)));
				}
				return this.f000f5c;
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x06001949 RID: 6473 RVA: 0x00075E50 File Offset: 0x00074050
		internal Border p00021f
		{
			get
			{
				if (this.f000f5d == null)
				{
					if (!this.p00022d.p000432 || this.p00022d.p000426 || (this.p00022e.p000424 && !this.p00022d.p0003e9))
					{
						this.f000f5d = Border.f0014c8;
					}
					else
					{
						this.f000f5d = c0005a8.m00039f(this.p00022b.p000452.get_p000013(BorderType.Top));
					}
				}
				return this.f000f5d;
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x0600194A RID: 6474 RVA: 0x00075EC8 File Offset: 0x000740C8
		internal Border p000220
		{
			get
			{
				if (this.f000f5e == null)
				{
					if (!this.p000228 || this.p00022d.p000426)
					{
						this.f000f5e = Border.f0014c8;
					}
					else if (this.p00022e.p000425 && !c0005a0.m000f81(this.p00022d).p0003ea)
					{
						this.f000f5e = c0005a8.m00039f(this.p00022e.p00022b.p000452.get_p000013(BorderType.Horizontal));
					}
					else
					{
						this.f000f5e = c0005a8.m00039f(this.p00022e.p00022b.p000452.get_p000013(BorderType.Bottom));
					}
				}
				return this.f000f5e;
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x0600194B RID: 6475 RVA: 0x00075F6C File Offset: 0x0007416C
		internal RectangleF p000221
		{
			get
			{
				return new RectangleF(this.p000223, this.p000224, this.p000225, this.p000222);
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x0600194C RID: 6476 RVA: 0x00075F8C File Offset: 0x0007418C
		internal float p000222
		{
			get
			{
				if (0f > this.f000f59)
				{
					c0005a0 c0005a = c0005a0.m000f81(this.p00022d);
					int p = c0005a.p0003ee + c0005a.p00023e + c0005a.p000429;
					this.f000f59 = c000603.m00109b(p) - this.p000224 + this.p000220.p0002c5;
				}
				return this.f000f59;
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x0600194D RID: 6477 RVA: 0x00075FEC File Offset: 0x000741EC
		internal float p000223
		{
			get
			{
				int p = Math.Min(this.p00022d.p0003ed, this.p00022e.p00041e.p0003ed);
				return c000603.m00109b(p) - this.p00021d.p0002c5;
			}
		}

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x0600194E RID: 6478 RVA: 0x0007602C File Offset: 0x0007422C
		internal float p000224
		{
			get
			{
				return c000603.m00109b(this.p00022d.p0003ee + this.p00022d.p00023e - this.p00022d.p000428 - this.p00022d.p00021f.p0000e9);
			}
		}

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x0600194F RID: 6479 RVA: 0x00076068 File Offset: 0x00074268
		internal float p000225
		{
			get
			{
				int p = Math.Max(this.p00022d.p000173, this.p00022e.p00041e.p000173);
				return c000603.m00109b(p) - this.p000223 + this.p00021e.p0002c5;
			}
		}

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06001950 RID: 6480 RVA: 0x000760B0 File Offset: 0x000742B0
		internal RectangleF p000226
		{
			get
			{
				if (this.f000f5a.IsEmpty)
				{
					this.f000f5a = this.p000221;
					this.f000f5a.X = this.f000f5a.X + this.p00021d.p0000e6;
					this.f000f5a.Width = this.f000f5a.Width - (this.p00021d.p0000e6 + this.p00021e.p0000e6);
					this.f000f5a.Y = this.f000f5a.Y + this.p00021f.p0000e6;
					this.f000f5a.Height = this.f000f5a.Height - (this.p00021f.p0000e6 + this.p000220.p0000e6);
				}
				return this.f000f5a;
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06001951 RID: 6481 RVA: 0x0007616C File Offset: 0x0007436C
		internal bool p000227
		{
			get
			{
				return this.p00022d.p0003eb;
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06001952 RID: 6482 RVA: 0x0007617C File Offset: 0x0007437C
		internal bool p000228
		{
			get
			{
				return c0005a0.m000f81(this.p00022d).p0003ec;
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06001953 RID: 6483 RVA: 0x00076190 File Offset: 0x00074390
		internal bool p000229
		{
			get
			{
				return this.p000227 && (this.p00022e.p00022b.p00067b || this.p00022e.p00022b.p00067a || this.p00022e.p00022b.p00057d);
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06001954 RID: 6484 RVA: 0x000761E0 File Offset: 0x000743E0
		private bool p00022a
		{
			get
			{
				bool p0003eb = this.p00022d.p0003eb;
				bool flag = this.p00022b.p0005db != OutlineLevel.BodyText;
				return p0003eb && flag;
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001955 RID: 6485 RVA: 0x00076214 File Offset: 0x00074414
		private c00058e p00022b
		{
			get
			{
				return this.p00022e.p00022b;
			}
		}

		// Token: 0x06001956 RID: 6486 RVA: 0x00076224 File Offset: 0x00074424
		private static string m000914(c00059f p0)
		{
			c00057a c00057a = p0.p00041f;
			StringBuilder stringBuilder = new StringBuilder();
			while (c00057a != null && c00057a.p000212 == p0.p00041f.p000212)
			{
				int num = c00057a.p000238;
				if (num != 9217 && num != 10754)
				{
					if (num != 12803)
					{
						if (c00057a.p000238.p0001f0)
						{
							stringBuilder.Append(' ');
						}
					}
					else
					{
						stringBuilder.Append(' ');
					}
				}
				else
				{
					stringBuilder.Append(c00057a.p00007c);
				}
				c00057a = c00057a.p0003e8;
			}
			return stringBuilder.ToString(0, Math.Min(stringBuilder.Length, 100));
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06001957 RID: 6487 RVA: 0x000762D0 File Offset: 0x000744D0
		private bool p00022c
		{
			get
			{
				return this.p00022d.p0003fb.p000238.p0001f3 || ((!(21788 != this.p00022d.p0003fb.p000238) || !(21779 != this.p00022d.p0003fb.p000238)) && (this.p00022d.f001a2f.f001a3f != this.p00022d || this.p00022d.f001a2f.f001a40 != this.p00022d));
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06001958 RID: 6488 RVA: 0x00076370 File Offset: 0x00074570
		private c0005a0 p00022d
		{
			get
			{
				return (c0005a0)this.f000f20;
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06001959 RID: 6489 RVA: 0x00076380 File Offset: 0x00074580
		private c00059f p00022e
		{
			get
			{
				return this.p00022d.p000212;
			}
		}

		// Token: 0x040017BC RID: 6076
		private const int f000f58 = 100;

		// Token: 0x040017BD RID: 6077
		private float f000f59 = float.MinValue;

		// Token: 0x040017BE RID: 6078
		private RectangleF f000f5a;

		// Token: 0x040017BF RID: 6079
		private Border f000f5b;

		// Token: 0x040017C0 RID: 6080
		private Border f000f5c;

		// Token: 0x040017C1 RID: 6081
		private Border f000f5d;

		// Token: 0x040017C2 RID: 6082
		private Border f000f5e;

		// Token: 0x040017C3 RID: 6083
		private c0002cf f000f5f;
	}
}
