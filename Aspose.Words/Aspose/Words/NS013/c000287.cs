using System;
using System.Collections;

namespace Aspose.Words.NS013
{
	// Token: 0x020001BE RID: 446
	internal class c000287
	{
		// Token: 0x0600107C RID: 4220 RVA: 0x0003DF50 File Offset: 0x0003C150
		private c000287()
		{
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x0003DF58 File Offset: 0x0003C158
		static c000287()
		{
			c000287.f000c80.Add(0, 1252);
			c000287.f000c80.Add(1, 1252);
			c000287.f000c80.Add(77, 10000);
			c000287.f000c80.Add(78, 10001);
			c000287.f000c80.Add(79, 10003);
			c000287.f000c80.Add(80, 10008);
			c000287.f000c80.Add(81, 10002);
			c000287.f000c80.Add(83, 10005);
			c000287.f000c80.Add(84, 10004);
			c000287.f000c80.Add(85, 10006);
			c000287.f000c80.Add(86, 10081);
			c000287.f000c80.Add(87, 10021);
			c000287.f000c80.Add(88, 10029);
			c000287.f000c80.Add(89, 10007);
			c000287.f000c80.Add(128, 932);
			c000287.f000c80.Add(129, 949);
			c000287.f000c80.Add(130, 1361);
			c000287.f000c80.Add(134, 936);
			c000287.f000c80.Add(136, 950);
			c000287.f000c80.Add(161, 1253);
			c000287.f000c80.Add(162, 1254);
			c000287.f000c80.Add(163, 1258);
			c000287.f000c80.Add(177, 1255);
			c000287.f000c80.Add(178, 1256);
			c000287.f000c80.Add(186, 1257);
			c000287.f000c80.Add(204, 1251);
			c000287.f000c80.Add(222, 874);
			c000287.f000c80.Add(238, 1250);
			c000287.f000c80.Add(254, 437);
			c000287.f000c80.Add(255, 850);
		}

		// Token: 0x0600107E RID: 4222 RVA: 0x0003E2E0 File Offset: 0x0003C4E0
		public static int m000865(int p0, int p1)
		{
			object obj = c000287.f000c80[p0];
			if (obj == null)
			{
				return p1;
			}
			return (int)obj;
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x0600107F RID: 4223 RVA: 0x0003E30C File Offset: 0x0003C50C
		public static byte[] p0001cf
		{
			get
			{
				return c000287.f000c81;
			}
		}

		// Token: 0x04000EF2 RID: 3826
		public const int f000c75 = 2;

		// Token: 0x04000EF3 RID: 3827
		public const int f000c76 = 437;

		// Token: 0x04000EF4 RID: 3828
		public const int f000c77 = 850;

		// Token: 0x04000EF5 RID: 3829
		public const int f000c78 = 1200;

		// Token: 0x04000EF6 RID: 3830
		public const int f000c79 = 1201;

		// Token: 0x04000EF7 RID: 3831
		public const int f000c7a = 1252;

		// Token: 0x04000EF8 RID: 3832
		public const int f000c7b = 10000;

		// Token: 0x04000EF9 RID: 3833
		public const int f000c7c = 12000;

		// Token: 0x04000EFA RID: 3834
		public const int f000c7d = 12001;

		// Token: 0x04000EFB RID: 3835
		public const int f000c7e = 65000;

		// Token: 0x04000EFC RID: 3836
		public const int f000c7f = 65001;

		// Token: 0x04000EFD RID: 3837
		private static readonly Hashtable f000c80 = new Hashtable();

		// Token: 0x04000EFE RID: 3838
		private static readonly byte[] f000c81 = new byte[]
		{
			43,
			47,
			118,
			56,
			45
		};
	}
}
