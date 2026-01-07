using System;

namespace Aspose.Words.NS022
{
	// Token: 0x020002A0 RID: 672
	internal class c000088
	{
		// Token: 0x06001715 RID: 5909 RVA: 0x00064A64 File Offset: 0x00062C64
		static c000088()
		{
			c000088.m000064();
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x00064A74 File Offset: 0x00062C74
		internal static void m000064()
		{
			c000088.f0001d1 = 48;
			c000088.f0001d2 = true;
			c000088.f0001d4 = 0;
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x00064A8C File Offset: 0x00062C8C
		internal static int m000170()
		{
			if (c000088.f0001d1 == 128 && !c000088.f0001d2)
			{
				return 256;
			}
			return 4096;
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06001719 RID: 5913 RVA: 0x00064AAC File Offset: 0x00062CAC
		// (set) Token: 0x0600171A RID: 5914 RVA: 0x00064AB4 File Offset: 0x00062CB4
		internal static int p00004a
		{
			get
			{
				return c000088.f0001d4;
			}
			set
			{
				c000088.f0001d4 = value;
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x0600171B RID: 5915 RVA: 0x00064ABC File Offset: 0x00062CBC
		// (set) Token: 0x0600171C RID: 5916 RVA: 0x00064AC4 File Offset: 0x00062CC4
		internal static int p00004b
		{
			get
			{
				return c000088.f0001d1;
			}
			set
			{
				c000088.f0001d1 = value;
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x0600171D RID: 5917 RVA: 0x00064ACC File Offset: 0x00062CCC
		// (set) Token: 0x0600171E RID: 5918 RVA: 0x00064AD4 File Offset: 0x00062CD4
		internal static bool p00004c
		{
			get
			{
				return c000088.f0001d2;
			}
			set
			{
				c000088.f0001d2 = value;
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x0600171F RID: 5919 RVA: 0x00064ADC File Offset: 0x00062CDC
		// (set) Token: 0x06001720 RID: 5920 RVA: 0x00064AE4 File Offset: 0x00062CE4
		internal static bool p00004d
		{
			get
			{
				return c000088.f0001d3;
			}
			set
			{
				c000088.f0001d3 = value;
			}
		}

		// Token: 0x04001622 RID: 5666
		private static int f0001d1;

		// Token: 0x04001623 RID: 5667
		private static bool f0001d2;

		// Token: 0x04001624 RID: 5668
		private static bool f0001d3;

		// Token: 0x04001625 RID: 5669
		private static int f0001d4;
	}
}
