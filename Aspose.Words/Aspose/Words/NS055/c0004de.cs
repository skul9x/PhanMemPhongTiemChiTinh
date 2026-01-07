using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.NS055
{
	// Token: 0x02000465 RID: 1125
	internal class c0004de
	{
		// Token: 0x06002860 RID: 10336 RVA: 0x000DED2C File Offset: 0x000DCF2C
		internal c0004de()
		{
		}

		// Token: 0x06002861 RID: 10337 RVA: 0x000DED40 File Offset: 0x000DCF40
		internal static c0004de m000171(string p0)
		{
			c0004de c0004de = new c0004de();
			c0004d6 c0004d = new c0004d6(p0);
			c0004d.m000ca3();
			while (!c0004d.p000381)
			{
				if (c0004d.p000382)
				{
					char c = c0004d.m000ca6();
					if (c != '*')
					{
						switch (c)
						{
						case 'c':
							c0004d.m000ca5();
							break;
						case 'd':
							c0004de.p000387 = true;
							break;
						default:
							if (c != 'z')
							{
							}
							break;
						}
					}
					else
					{
						c0004d.m000ca5();
					}
				}
				else
				{
					c0004de.p000386 = c00007f.m00013a(c0004d.m000ca4());
				}
				c0004d.m000ca3();
			}
			return c0004de;
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06002862 RID: 10338 RVA: 0x000DEDCC File Offset: 0x000DCFCC
		// (set) Token: 0x06002863 RID: 10339 RVA: 0x000DEDD4 File Offset: 0x000DCFD4
		internal string p000386
		{
			get
			{
				return this.f001754;
			}
			set
			{
				c0001c3.m000650(value, "value");
				this.f001754 = value;
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06002864 RID: 10340 RVA: 0x000DEDE8 File Offset: 0x000DCFE8
		// (set) Token: 0x06002865 RID: 10341 RVA: 0x000DEDF0 File Offset: 0x000DCFF0
		internal bool p000387
		{
			get
			{
				return this.f001755;
			}
			set
			{
				this.f001755 = value;
			}
		}

		// Token: 0x040020EA RID: 8426
		private string f001754 = string.Empty;

		// Token: 0x040020EB RID: 8427
		private bool f001755;
	}
}
