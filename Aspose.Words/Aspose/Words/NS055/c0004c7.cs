using System;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.NS055
{
	// Token: 0x02000450 RID: 1104
	internal class c0004c7
	{
		// Token: 0x060027A7 RID: 10151 RVA: 0x000DD610 File Offset: 0x000DB810
		internal c0004c7()
		{
		}

		// Token: 0x060027A8 RID: 10152 RVA: 0x000DD624 File Offset: 0x000DB824
		internal static c0004c7 m000171(string p0)
		{
			c0004c7 c0004c = new c0004c7();
			c0004d6 c0004d = new c0004d6(p0);
			c0004d.m000ca3();
			while (!c0004d.p000381)
			{
				if (c0004d.p000382)
				{
					char c = c0004d.m000ca6();
					if (c != 'a')
					{
						switch (c)
						{
						case 'f':
							c0004c.f00172b = c00007f.m000138(c0004d.m000ca5());
							break;
						case 'g':
						case 'h':
						case 'i':
						case 'j':
							break;
						default:
							switch (c)
							{
							case 's':
								c0001c3.m000654(c0004d.m000ca5(), out c0004c.f0001a5);
								break;
							}
							break;
						}
					}
				}
				else
				{
					c0001c3.m000657(c0004d.m000ca4(), out c0004c.f00172a);
				}
				c0004d.m000ca3();
			}
			return c0004c;
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x060027A9 RID: 10153 RVA: 0x000DD6E0 File Offset: 0x000DB8E0
		internal int p000359
		{
			get
			{
				return this.f00172a;
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x060027AA RID: 10154 RVA: 0x000DD6E8 File Offset: 0x000DB8E8
		internal char p00035a
		{
			get
			{
				return (char)this.f00172a;
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x060027AB RID: 10155 RVA: 0x000DD6F4 File Offset: 0x000DB8F4
		internal string p00035b
		{
			get
			{
				return this.f00172b;
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x060027AC RID: 10156 RVA: 0x000DD6FC File Offset: 0x000DB8FC
		internal double p00035c
		{
			get
			{
				return this.f0001a5;
			}
		}

		// Token: 0x040020B0 RID: 8368
		private int f00172a;

		// Token: 0x040020B1 RID: 8369
		private string f00172b = string.Empty;

		// Token: 0x040020B2 RID: 8370
		private double f0001a5;
	}
}
