using System;
using Aspose.Words.Lists;
using Aspose.Words.NS026;

namespace Aspose.Words.NS046
{
	// Token: 0x020003DE RID: 990
	internal class c000386 : c00036c
	{
		// Token: 0x06002329 RID: 9001 RVA: 0x000BEC18 File Offset: 0x000BCE18
		internal c000386(c000395 context, List list) : base(context)
		{
			this.f000af5 = list;
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x000BEC28 File Offset: 0x000BCE28
		internal override void m000a49(c000389 p0)
		{
			int count = this.f000af5.p0002f3.Count;
			this.f0013c0 = new c000237(base.p00001f, count);
			this.f000af5.p0002f3.Add(this.f0013c0);
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x000BEC70 File Offset: 0x000BCE70
		internal override void m000a4d(c000389 p0)
		{
			string a;
			if ((a = p0.m000a76()) != null)
			{
				if (a == "\\listoverridestartat")
				{
					this.f0013c0.f000b52 = true;
					return;
				}
				if (a == "\\levelstartat")
				{
					this.f0013c0.f000b51 = p0.m000a81();
					return;
				}
				if (!(a == "\\listoverrideformat"))
				{
					return;
				}
				this.f0013c0.f000b53 = true;
			}
		}

		// Token: 0x0600232C RID: 9004 RVA: 0x000BECDC File Offset: 0x000BCEDC
		internal override c00036c m000a4f(c00039e p0)
		{
			enum00039f p00000a = p0.p00000a;
			if (p00000a == enum00039f.f000acd)
			{
				return new c000393(base.p000275, this.f0013c0.p000093);
			}
			return null;
		}

		// Token: 0x04001DDD RID: 7645
		private readonly List f000af5;

		// Token: 0x04001DDE RID: 7646
		private c000237 f0013c0;
	}
}
