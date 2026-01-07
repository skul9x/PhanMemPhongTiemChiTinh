using System;
using Aspose.Words.NS012;
using Aspose.Words.NS034;

namespace Aspose.Words.NS062
{
	// Token: 0x020004D4 RID: 1236
	internal class c00054b
	{
		// Token: 0x06002D01 RID: 11521 RVA: 0x00103E78 File Offset: 0x00102078
		internal c00054b(c000539 writer)
		{
			this.f0000c2 = writer;
		}

		// Token: 0x06002D02 RID: 11522 RVA: 0x00103E88 File Offset: 0x00102088
		internal void m000006(Section p0)
		{
			c00053c p = this.f0000c2.p000277;
			this.m000e48(p0.p0000ae);
			if (this.f0019cf.f000127 != null)
			{
				this.m000e48(this.f0019cf.f000127.p0005ca);
			}
			if (this.f0019cf.f000128 > 0)
			{
				p.m000708("style:section-properties");
				p.m000a3a("text:dont-balance-text-columns", this.f0019cf.f0019d3);
				this.m000e46();
				p.m000709();
			}
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x00103F10 File Offset: 0x00102110
		internal void m000e46()
		{
			c00053c p = this.f0000c2.p000277;
			p.m000708("style:columns");
			p.m000a3a("fo:column-count", this.f0019cf.f0019d0.ToString());
			if (this.f0019cf.f00113b == null || this.f0019cf.f00113b.p000006 == 0 || this.f0019cf.f001139)
			{
				p.m000a3a("fo:column-gap", this.f0019cf.f0019d1);
			}
			if (this.f0019cf.f0019d2)
			{
				p.m00070c("style:column-sep");
			}
			if (this.f0019cf.f00113b != null)
			{
				for (int i = 0; i < this.f0019cf.f00113b.p000006; i++)
				{
					this.m000e47(this.f0019cf.f00113b.get_p000013(i), i);
				}
			}
			p.m000709();
		}

		// Token: 0x06002D04 RID: 11524 RVA: 0x00103FF0 File Offset: 0x001021F0
		internal void m000e47(TextColumn p0, int p1)
		{
			int num = 0;
			int num2 = 0;
			if (p1 > 0)
			{
				num = this.f0019cf.f00113b.get_p000013(p1 - 1).p00034d / 2;
			}
			if (p1 < this.f0019cf.f00113b.p000006 - 1)
			{
				num2 = p0.p00034d / 2;
			}
			this.f0000c2.p000277.m000a37("style:column", new object[]
			{
				"style:rel-width",
				string.Format("{0}*", p0.p00034c + num + num2),
				"fo:start-indent",
				(num != 0) ? c000158.m000403(num) : null,
				"fo:end-indent",
				(num2 != 0) ? c000158.m000403(num2) : null
			});
		}

		// Token: 0x06002D05 RID: 11525 RVA: 0x001040B8 File Offset: 0x001022B8
		internal c00054c m000e48(c00009f p0)
		{
			this.f0019cf = new c00054c();
			this.f0019cf.f001139 = false;
			int i = 0;
			while (i < p0.p000006)
			{
				int num = p0.m00006c(i);
				object obj = p0.m00006b(i);
				this.f0019cf.f000128++;
				int num2 = num;
				if (num2 <= 2360)
				{
					if (num2 != 2060)
					{
						if (num2 != 2350)
						{
							if (num2 != 2360)
							{
								goto IL_FD;
							}
							this.f0019cf.f001139 = (bool)obj;
						}
						else
						{
							this.f0019cf.f0019d0 = (int)obj;
						}
					}
					else
					{
						this.f0019cf.f0019d2 = (bool)obj;
					}
				}
				else if (num2 != 2370)
				{
					if (num2 != 2380)
					{
						if (num2 != 10010)
						{
							goto IL_FD;
						}
						this.f0019cf.f000127 = (c00026c)obj;
					}
					else
					{
						this.f0019cf.f00113b = (c0001df)obj;
					}
				}
				else
				{
					this.f0019cf.f0019d1 = c000158.m000403(obj);
				}
				IL_110:
				i++;
				continue;
				IL_FD:
				this.f0019cf.f000128--;
				goto IL_110;
			}
			if (this.f0019cf.f0019d1 == null)
			{
				this.f0019cf.f0019d1 = c000158.m000403(c0001e0.m0012dd(2370));
				this.f0019cf.f000128++;
			}
			if (this.f0000c2.p00001f.CompatibilityOptions.NoColumnBalance)
			{
				this.f0019cf.f0019d3 = "true";
				this.f0019cf.f000128++;
			}
			return this.f0019cf;
		}

		// Token: 0x04002490 RID: 9360
		private c00054c f0019cf;

		// Token: 0x04002491 RID: 9361
		private readonly c000539 f0000c2;
	}
}
