using System;
using Aspose.Words.NS012;

namespace Aspose.Words.NS019
{
	// Token: 0x02000282 RID: 642
	internal class c0002eb : c0002ea, i000270
	{
		// Token: 0x06001607 RID: 5639 RVA: 0x0005F368 File Offset: 0x0005D568
		protected override void DoExpand(enum0001b4 type)
		{
			c000215 c = this.f000f8b.m00130e(type);
			if (c == null || c.p000180 == null)
			{
				return;
			}
			this.f000041 = type;
			c.p000180.m0006ef(this.f000f8c, this);
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x0005F3A8 File Offset: 0x0005D5A8
		void i000270.m00024e(int p0, object p1)
		{
			switch (this.f000041)
			{
			case enum0001b4.f00090b:
			case enum0001b4.f00090d:
			{
				bool flag = this.m000941(p0, p1);
				if (!flag && this.f000f8b.p0005f9 > 1)
				{
					flag = this.m000943(p0, p1, 3200, 3110, 3130, this.f000f8b.p0005f5, this.f000f8b.p0005f6);
				}
				if (flag)
				{
					return;
				}
				break;
			}
			case enum0001b4.f00090c:
			case enum0001b4.f00090e:
			{
				bool flag2 = this.m000942(p0, p1);
				if (!flag2 && this.f000f8b.p0005fa > 1)
				{
					flag2 = this.m000943(p0, p1, 3210, 3120, 3140, this.f000f8b.p0005f7, this.f000f8b.p0005f8);
				}
				if (flag2)
				{
					return;
				}
				break;
			}
			case enum0001b4.f000130:
			case enum0001b4.f000131:
				if (this.m000942(p0, p1))
				{
					return;
				}
				break;
			case enum0001b4.f00012e:
			case enum0001b4.f00012f:
				if (this.m000941(p0, p1))
				{
					return;
				}
				break;
			}
			this.f000f8c.set_p000013(p0, p1);
		}

		// Token: 0x06001609 RID: 5641 RVA: 0x0005F4AC File Offset: 0x0005D6AC
		private bool m000941(int p0, object p1)
		{
			return this.m000943(p0, p1, 3210, 3120, 3140, this.f000f8b.p0005f2, this.f000f8b.p0005f3);
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x0005F4E8 File Offset: 0x0005D6E8
		private bool m000942(int p0, object p1)
		{
			return this.m000943(p0, p1, 3200, 3110, 3130, this.f000f8b.p0005f4, this.f000f8b.p00028e);
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x0005F524 File Offset: 0x0005D724
		private bool m000943(int p0, object p1, int p2, int p3, int p4, bool p5, bool p6)
		{
			if (p0 == p3)
			{
				if (p5)
				{
					this.f000f8c.set_p000013(p3, p1);
				}
				return true;
			}
			if (p0 == p4)
			{
				if (p6)
				{
					this.f000f8c.set_p000013(p4, p1);
				}
				return true;
			}
			if (p0 == p2)
			{
				bool flag = false;
				if (!p6)
				{
					this.f000f8c.set_p000013(p4, p1);
					flag = true;
				}
				if (!p5)
				{
					object p7 = flag ? ((Border)p1).m0000f3() : p1;
					this.f000f8c.set_p000013(p3, p7);
				}
				return true;
			}
			return false;
		}

		// Token: 0x040015A4 RID: 5540
		private enum0001b4 f000041;
	}
}
