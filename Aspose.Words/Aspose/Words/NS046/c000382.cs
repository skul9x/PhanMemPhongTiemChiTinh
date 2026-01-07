using System;
using System.Collections.Generic;

namespace Aspose.Words.NS046
{
	// Token: 0x020003DA RID: 986
	internal class c000382
	{
		// Token: 0x06002315 RID: 8981 RVA: 0x000BE650 File Offset: 0x000BC850
		internal c000382(c000395 context)
		{
			this.f000129 = context;
		}

		// Token: 0x06002316 RID: 8982 RVA: 0x000BE660 File Offset: 0x000BC860
		internal bool m00001a(c000389 p0)
		{
			return this.m000a70(p0);
		}

		// Token: 0x06002317 RID: 8983 RVA: 0x000BE670 File Offset: 0x000BC870
		private bool m000a70(c000389 p0)
		{
			string key;
			if ((key = p0.m000a76()) != null)
			{
				if (c000341.f0012e4 == null)
				{
					c000341.f0012e4 = new Dictionary<string, int>(8)
					{
						{
							"\\sect",
							0
						},
						{
							"\\par",
							1
						},
						{
							"\\\r",
							2
						},
						{
							"\\\n",
							3
						},
						{
							"\\cell",
							4
						},
						{
							"\\nestcell",
							5
						},
						{
							"\\row",
							6
						},
						{
							"\\nestrow",
							7
						}
					};
				}
				int num;
				if (c000341.f0012e4.TryGetValue(key, out num))
				{
					switch (num)
					{
					case 0:
						this.p000277.m0005bc(false);
						break;
					case 1:
					case 2:
					case 3:
						this.p000277.m0005c4();
						break;
					case 4:
					case 5:
						this.p000277.m000aba();
						break;
					case 6:
					case 7:
						this.m00073f();
						break;
					default:
						return false;
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002318 RID: 8984 RVA: 0x000BE76C File Offset: 0x000BC96C
		private void m00073f()
		{
			if (this.f000129.p000289.p00028e)
			{
				this.p000277.m0005d5();
				return;
			}
			this.p000277.m000ab6();
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06002319 RID: 8985 RVA: 0x000BE798 File Offset: 0x000BC998
		internal c00039a p000277
		{
			get
			{
				return this.f000129.p000277;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x0600231A RID: 8986 RVA: 0x000BE7A8 File Offset: 0x000BC9A8
		internal c00039c p000261
		{
			get
			{
				return this.f000129.p000287.p000261;
			}
		}

		// Token: 0x04001DD6 RID: 7638
		private readonly c000395 f000129;
	}
}
