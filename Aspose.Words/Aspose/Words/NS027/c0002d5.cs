using System;
using System.Drawing;
using System.Reflection;
using Aspose.Words.Drawing;
using Aspose.Words.NS067;
using Aspose.Words.NS069;

namespace Aspose.Words.NS027
{
	// Token: 0x020002D7 RID: 727
	[DefaultMember("Item")]
	internal class c0002d5 : c0002c7
	{
		// Token: 0x060019A8 RID: 6568 RVA: 0x00076D40 File Offset: 0x00074F40
		internal c0002d5(c00057e part, Point delta) : base(part)
		{
			this.f000f69 = delta;
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x00076D50 File Offset: 0x00074F50
		internal override void m0005dd(c0002d0 p0)
		{
			p0.m000927(this);
			c00057a[] array = ((c0005a0)this.f000f20).m000f7b(null, null);
			c00057a[] array2 = array;
			int i = 0;
			while (i < array2.Length)
			{
				c00057a c00057a = array2[i];
				int num = c00057a.p000238;
				if (num <= 9217)
				{
					if (num != 0)
					{
						if (num != 9217)
						{
							goto IL_C0;
						}
						goto IL_6D;
					}
					else if (c00057a is c0005d7)
					{
						new c0002d9(c00057a).m0005dd(p0);
					}
				}
				else
				{
					if (num == 10754)
					{
						goto IL_6D;
					}
					if (num != 12803)
					{
						if (num != 25604)
						{
							goto IL_C0;
						}
						if (c00057a.p00027b.p000326 == WrapType.Inline)
						{
							new c0002d8(c00057a).m0005dd(p0);
						}
					}
					else
					{
						new c0002d7(c00057a).m0005dd(p0);
					}
				}
				IL_FC:
				i++;
				continue;
				IL_6D:
				new c0002d6(c00057a).m0005dd(p0);
				goto IL_FC;
				IL_C0:
				if (c00057a.p000238.p0001f0)
				{
					new c0002da(c00057a).m0005dd(p0);
					goto IL_FC;
				}
				if (c00057a.p000238.p0001ef)
				{
					new c0002dc(c00057a).m0005dd(p0);
					goto IL_FC;
				}
				goto IL_FC;
			}
			p0.m000928(this);
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x060019AA RID: 6570 RVA: 0x00076E70 File Offset: 0x00075070
		internal c0002d4 p000013
		{
			get
			{
				return new c0002d4(((c0005a0)this.f000f20).m000f7b(null, null)[p0]);
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x060019AB RID: 6571 RVA: 0x00076E8C File Offset: 0x0007508C
		internal int p000006
		{
			get
			{
				return ((c0005a0)this.f000f20).m000f7b(null, null).Length;
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x060019AC RID: 6572 RVA: 0x00076EA4 File Offset: 0x000750A4
		internal float p00023e
		{
			get
			{
				return c000603.m00109b(((c0005a0)this.f000f20).p00023e);
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x060019AD RID: 6573 RVA: 0x00076EBC File Offset: 0x000750BC
		internal float p00023f
		{
			get
			{
				return c000603.m00109b(((c0005a0)this.f000f20).p000428);
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x060019AE RID: 6574 RVA: 0x00076ED4 File Offset: 0x000750D4
		internal override float p000171
		{
			get
			{
				return c000603.m00109b(this.f000f20.p0003ed - this.f000f69.X);
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x060019AF RID: 6575 RVA: 0x00076EF4 File Offset: 0x000750F4
		internal override float p000172
		{
			get
			{
				return c000603.m00109b(this.f000f20.p0003ee - this.f000f69.Y);
			}
		}

		// Token: 0x040017D1 RID: 6097
		private Point f000f69;
	}
}
