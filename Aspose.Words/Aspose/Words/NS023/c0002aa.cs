using System;
using Aspose.Words.NS013;
using Aspose.Words.NS014;
using Aspose.Words.NS037;
using Aspose.Words.NS045;

namespace Aspose.Words.NS023
{
	// Token: 0x020002B3 RID: 691
	internal class c0002aa
	{
		// Token: 0x0600183B RID: 6203 RVA: 0x0006E124 File Offset: 0x0006C324
		internal c0002aa(i0001a4 context, c000367 builder)
		{
			this.f00012d = builder;
			this.f000129 = context;
		}

		// Token: 0x0600183C RID: 6204 RVA: 0x0006E13C File Offset: 0x0006C33C
		internal void m000131(int p0, object p1)
		{
			this.f000173++;
			switch (p0)
			{
			case 1280:
				this.f000e9a = c000185.m00052e((enum000294)p1);
				this.f000173--;
				return;
			case 1281:
				this.f0006f4 = c000239.m00076b((int)p1);
				return;
			case 1282:
			case 1283:
				break;
			case 1284:
				this.f000ea0 = (c0001c6[])p1;
				break;
			case 1285:
				this.f000e9b = c000239.m00076b((int)p1);
				return;
			case 1286:
				this.f000e9c = c000239.m00076b((int)p1);
				return;
			case 1287:
				this.f0001a5 = c000239.m00076b((int)p1);
				return;
			case 1288:
				this.f000e9d = c0001b6.m0005f3((int[])p1);
				return;
			default:
				switch (p0)
				{
				case 1340:
					this.f000e9e = c0002a1.m00088c(p1);
					return;
				case 1341:
					this.f000e9f = c0002a1.m00088c(p1);
					return;
				default:
					return;
				}
				break;
			}
		}

		// Token: 0x0600183D RID: 6205 RVA: 0x0006E240 File Offset: 0x0006C440
		internal void m0008ac()
		{
			if (this.f000173 > 0)
			{
				this.f00012d.m000708("o:diagram");
				this.f00012d.m000a3a("v:ext", "edit");
				this.f00012d.m000a3a("dgmstyle", this.f0006f4);
				this.f00012d.m000a3a("dgmscalex", this.f000e9b);
				this.f00012d.m000a3a("dgmscaley", this.f000e9c);
				this.f00012d.m000a3a("dgmfontsize", this.f0001a5);
				this.f00012d.m000a3a("constrainbounds", this.f000e9d);
				this.f00012d.m000a3a("autoformat", this.f000e9e);
				this.f00012d.m000a3a("reverse", this.f000e9f);
				if (this.f000ea0 != null && this.f000ea0.Length > 0)
				{
					this.f00012d.m000708("o:relationtable");
					this.f00012d.m000a3a("v:ext", "edit");
					foreach (c0001c6 c0001c in this.f000ea0)
					{
						this.f00012d.m000708("o:rel");
						this.f00012d.m000a3a("v:ext", "edit");
						this.f00012d.m000a3a("idsrc", this.f000129.m0005ad(c0001c.f000944));
						this.f00012d.m000a3a("iddest", this.f000129.m0005ad(c0001c.f000945));
						this.f00012d.m000a3a("idcntr", this.f000129.m0005ad(c0001c.f000946));
						this.f00012d.m000709();
					}
					this.f00012d.m000709();
				}
				this.f00012d.m000709();
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x0600183E RID: 6206 RVA: 0x0006E42C File Offset: 0x0006C62C
		internal string p0001e7
		{
			get
			{
				return this.f000e9a;
			}
		}

		// Token: 0x040016E9 RID: 5865
		private c000367 f00012d;

		// Token: 0x040016EA RID: 5866
		private i0001a4 f000129;

		// Token: 0x040016EB RID: 5867
		private string f000e9a;

		// Token: 0x040016EC RID: 5868
		private int f000173;

		// Token: 0x040016ED RID: 5869
		private string f0006f4;

		// Token: 0x040016EE RID: 5870
		private string f000e9b;

		// Token: 0x040016EF RID: 5871
		private string f000e9c;

		// Token: 0x040016F0 RID: 5872
		private string f0001a5;

		// Token: 0x040016F1 RID: 5873
		private string f000e9d;

		// Token: 0x040016F2 RID: 5874
		private string f000e9e;

		// Token: 0x040016F3 RID: 5875
		private string f000e9f;

		// Token: 0x040016F4 RID: 5876
		private c0001c6[] f000ea0;
	}
}
