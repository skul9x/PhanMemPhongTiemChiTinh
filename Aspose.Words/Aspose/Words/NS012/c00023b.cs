using System;

namespace Aspose.Words.NS012
{
	// Token: 0x02000167 RID: 359
	internal class c00023b : i00026f
	{
		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06000E02 RID: 3586 RVA: 0x00038BF4 File Offset: 0x00036DF4
		internal bool p0005be
		{
			get
			{
				return this.p0005c0 || this.p0005bf;
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06000E03 RID: 3587 RVA: 0x00038C08 File Offset: 0x00036E08
		internal bool p0005bf
		{
			get
			{
				if (this.f001e79)
				{
					foreach (NumberStyle numberStyle in this.f001e7b)
					{
						if (numberStyle != NumberStyle.Bullet)
						{
							return true;
						}
					}
				}
				return false;
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06000E04 RID: 3588 RVA: 0x00038C44 File Offset: 0x00036E44
		// (set) Token: 0x06000E05 RID: 3589 RVA: 0x00038C4C File Offset: 0x00036E4C
		internal bool p0005c0
		{
			get
			{
				return this.f001e78;
			}
			set
			{
				this.f001e78 = value;
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06000E06 RID: 3590 RVA: 0x00038C58 File Offset: 0x00036E58
		// (set) Token: 0x06000E07 RID: 3591 RVA: 0x00038C60 File Offset: 0x00036E60
		internal bool p0005c1
		{
			get
			{
				return this.f001e79;
			}
			set
			{
				this.f001e79 = value;
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06000E08 RID: 3592 RVA: 0x00038C6C File Offset: 0x00036E6C
		// (set) Token: 0x06000E09 RID: 3593 RVA: 0x00038C74 File Offset: 0x00036E74
		internal string p0000a8
		{
			get
			{
				return this.f0005be;
			}
			set
			{
				this.f0005be = value;
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06000E0A RID: 3594 RVA: 0x00038C80 File Offset: 0x00036E80
		// (set) Token: 0x06000E0B RID: 3595 RVA: 0x00038C88 File Offset: 0x00036E88
		internal DateTime p0003a1
		{
			get
			{
				return this.f001dec;
			}
			set
			{
				this.f001dec = value;
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x00038C94 File Offset: 0x00036E94
		internal byte[] p0005c2
		{
			get
			{
				return this.f001e7a;
			}
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x00038C9C File Offset: 0x00036E9C
		internal NumberStyle[] p0005c3
		{
			get
			{
				return this.f001e7b;
			}
		}

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x00038CA4 File Offset: 0x00036EA4
		internal int[] p0005c4
		{
			get
			{
				return this.f001e7c;
			}
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x00038CAC File Offset: 0x00036EAC
		// (set) Token: 0x06000E10 RID: 3600 RVA: 0x00038CB4 File Offset: 0x00036EB4
		internal string p00035f
		{
			get
			{
				return this.f0015e2;
			}
			set
			{
				this.f0015e2 = value;
			}
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x00038CC0 File Offset: 0x00036EC0
		bool i00026f.m000813()
		{
			return false;
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x00038CC4 File Offset: 0x00036EC4
		i00026f i00026f.m0000f3()
		{
			c00023b c00023b = (c00023b)base.MemberwiseClone();
			c00023b.f001e7a = (byte[])this.f001e7a.Clone();
			c00023b.f001e7b = (NumberStyle[])this.f001e7b.Clone();
			c00023b.f001e7c = (int[])this.f001e7c.Clone();
			return c00023b;
		}

		// Token: 0x04000B2B RID: 2859
		private bool f001e78;

		// Token: 0x04000B2C RID: 2860
		private bool f001e79;

		// Token: 0x04000B2D RID: 2861
		private string f0005be = "";

		// Token: 0x04000B2E RID: 2862
		private DateTime f001dec;

		// Token: 0x04000B2F RID: 2863
		private byte[] f001e7a = new byte[9];

		// Token: 0x04000B30 RID: 2864
		private NumberStyle[] f001e7b = new NumberStyle[9];

		// Token: 0x04000B31 RID: 2865
		private int[] f001e7c = new int[9];

		// Token: 0x04000B32 RID: 2866
		private string f0015e2 = "";
	}
}
