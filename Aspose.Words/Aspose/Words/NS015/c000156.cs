using System;
using Aspose.Words.NS012;
using Aspose.Words.NS034;

namespace Aspose.Words.NS015
{
	// Token: 0x02000235 RID: 565
	internal class c000156 : c00015a
	{
		// Token: 0x06001361 RID: 4961 RVA: 0x0004F56C File Offset: 0x0004D76C
		internal c000156()
		{
			this.f000ada = new c00028a();
			this.f001e57 = 0.0;
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x0004F590 File Offset: 0x0004D790
		internal c0001fe m000871(c00015e p0)
		{
			c0001fe c0001fe = null;
			if (p0 != null && p0.p00017e != null)
			{
				c0001fe = (c0001fe)p0.p00017e.Clone();
			}
			if (this.f000adb != null)
			{
				if (c0001fe == null)
				{
					c0001fe = (c0001fe)this.f000adb.Clone();
				}
				else
				{
					this.f000adb.m0006ef(c0001fe);
				}
			}
			if (c0001fe == null)
			{
				c0001fe = new c0001fe();
			}
			return c0001fe;
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001363 RID: 4963 RVA: 0x0004F5F0 File Offset: 0x0004D7F0
		// (set) Token: 0x06001364 RID: 4964 RVA: 0x0004F5F8 File Offset: 0x0004D7F8
		internal c0001fe p00017e
		{
			get
			{
				return this.f000adb;
			}
			set
			{
				this.f000adb = value;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001365 RID: 4965 RVA: 0x0004F604 File Offset: 0x0004D804
		// (set) Token: 0x06001366 RID: 4966 RVA: 0x0004F60C File Offset: 0x0004D80C
		internal c00028a p00017d
		{
			get
			{
				return this.f000ada;
			}
			set
			{
				this.f000ada = value;
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001367 RID: 4967 RVA: 0x0004F618 File Offset: 0x0004D818
		// (set) Token: 0x06001368 RID: 4968 RVA: 0x0004F620 File Offset: 0x0004D820
		internal double p000579
		{
			get
			{
				return this.f001e57;
			}
			set
			{
				this.f001e57 = value;
			}
		}

		// Token: 0x04001489 RID: 5257
		private double f001e57;

		// Token: 0x0400148A RID: 5258
		private c0001fe f000adb;

		// Token: 0x0400148B RID: 5259
		private c00028a f000ada;
	}
}
