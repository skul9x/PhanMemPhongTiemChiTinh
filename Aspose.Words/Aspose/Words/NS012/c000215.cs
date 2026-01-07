using System;
using Aspose.Words.NS019;

namespace Aspose.Words.NS012
{
	// Token: 0x0200015E RID: 350
	internal class c000215
	{
		// Token: 0x06000D87 RID: 3463 RVA: 0x00036864 File Offset: 0x00034A64
		internal c000215 m0000f3()
		{
			c000215 c = (c000215)base.MemberwiseClone();
			if (this.f000ada != null)
			{
				c.f000ada = (c00028a)this.f000ada.Clone();
			}
			if (this.f000adb != null)
			{
				c.f000adb = (c0001fe)this.f000adb.Clone();
			}
			if (this.f0006c2 != null)
			{
				c.f0006c2 = (c000066)this.f0006c2.Clone();
			}
			if (this.f000adc != null)
			{
				c.f000adc = (c000066)this.f000adc.Clone();
			}
			if (this.f000add != null)
			{
				c.f000add = (c000068)this.f000add.Clone();
			}
			return c;
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000D88 RID: 3464 RVA: 0x00036914 File Offset: 0x00034B14
		// (set) Token: 0x06000D89 RID: 3465 RVA: 0x0003691C File Offset: 0x00034B1C
		internal enum0001b4 p00000a
		{
			get
			{
				return this.f000041;
			}
			set
			{
				this.f000041 = value;
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x00036928 File Offset: 0x00034B28
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x00036930 File Offset: 0x00034B30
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

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x0003693C File Offset: 0x00034B3C
		// (set) Token: 0x06000D8D RID: 3469 RVA: 0x00036944 File Offset: 0x00034B44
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

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x00036950 File Offset: 0x00034B50
		// (set) Token: 0x06000D8F RID: 3471 RVA: 0x00036958 File Offset: 0x00034B58
		internal c000066 p0000ba
		{
			get
			{
				return this.f0006c2;
			}
			set
			{
				this.f0006c2 = value;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x00036964 File Offset: 0x00034B64
		// (set) Token: 0x06000D91 RID: 3473 RVA: 0x0003696C File Offset: 0x00034B6C
		internal c000066 p00017f
		{
			get
			{
				return this.f000adc;
			}
			set
			{
				this.f000adc = value;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x00036978 File Offset: 0x00034B78
		// (set) Token: 0x06000D93 RID: 3475 RVA: 0x00036980 File Offset: 0x00034B80
		internal c000068 p000180
		{
			get
			{
				return this.f000add;
			}
			set
			{
				this.f000add = value;
			}
		}

		// Token: 0x04000AFF RID: 2815
		private enum0001b4 f000041;

		// Token: 0x04000B00 RID: 2816
		private c00028a f000ada;

		// Token: 0x04000B01 RID: 2817
		private c0001fe f000adb;

		// Token: 0x04000B02 RID: 2818
		private c000066 f0006c2;

		// Token: 0x04000B03 RID: 2819
		private c000066 f000adc;

		// Token: 0x04000B04 RID: 2820
		private c000068 f000add;
	}
}
