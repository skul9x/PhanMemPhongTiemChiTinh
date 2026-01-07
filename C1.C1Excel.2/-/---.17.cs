using System;
using C1.C1Excel.Tokens;

namespace \u0090\u009F\u0004
{
	// Token: 0x0200007D RID: 125
	internal struct \u0016\u0001\u0005
	{
		// Token: 0x0600055D RID: 1373 RVA: 0x0002DBDC File Offset: 0x0002A3DC
		public \u0016\u0001\u0005(FuncItemType fi, string name, \u008E\u0001\u0005 ret, int args, \u008E\u0001\u0005 param)
		{
			this = new \u0016\u0001\u0005(fi, name, false, ret, args, param);
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x0002DBEC File Offset: 0x0002A3EC
		public \u0016\u0001\u0005(FuncItemType fi, string name, \u008E\u0001\u0005 ret, int args, params \u008E\u0001\u0005[] pcs)
		{
			this = new \u0016\u0001\u0005(fi, name, false, ret, args, pcs);
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0002DBFC File Offset: 0x0002A3FC
		public \u0016\u0001\u0005(FuncItemType fi, string name, bool fixedFunc, \u008E\u0001\u0005 ret, int args, \u008E\u0001\u0005 param)
		{
			this.\u0002 = fi;
			this.\u0001 = fixedFunc;
			this.\u0003 = args;
			this.\u0004 = ret;
			this.\u0005 = null;
			if (args != 0)
			{
				int num = Math.Abs(args);
				this.\u0005 = new \u008E\u0001\u0005[num];
				for (int i = 0; i < num; i++)
				{
					this.\u0005[i] = param;
				}
			}
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0002DC5C File Offset: 0x0002A45C
		public \u0016\u0001\u0005(FuncItemType fi, string name, bool fixedFunc, \u008E\u0001\u0005 ret, int args, \u008E\u0001\u0005[] pcs)
		{
			this.\u0002 = fi;
			this.\u0001 = fixedFunc;
			this.\u0003 = args;
			this.\u0004 = ret;
			this.\u0005 = pcs;
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x0002DC84 File Offset: 0x0002A484
		public static \u0016\u0001\u0005 Empty
		{
			get
			{
				return new \u0016\u0001\u0005(FuncItemType.UNKNOWN, null, true, \u008E\u0001\u0005.\u0001, 0, \u008E\u0001\u0005.\u0001);
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x0002DC94 File Offset: 0x0002A494
		public static \u0016\u0001\u0005 Special
		{
			get
			{
				return new \u0016\u0001\u0005(FuncItemType.SPECIAL, "SPECIAL", true, \u008E\u0001\u0005.\u0002, 3, \u008E\u0001\u0005.\u0002);
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0002DCA8 File Offset: 0x0002A4A8
		public bool IsEmpty
		{
			get
			{
				return this.\u0002 == FuncItemType.UNKNOWN;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0002DCB4 File Offset: 0x0002A4B4
		public bool IsSpecial
		{
			get
			{
				return this.\u0002 == FuncItemType.SPECIAL;
			}
		}

		// Token: 0x04000412 RID: 1042
		public bool \u0001;

		// Token: 0x04000413 RID: 1043
		public FuncItemType \u0002;

		// Token: 0x04000414 RID: 1044
		public int \u0003;

		// Token: 0x04000415 RID: 1045
		public \u008E\u0001\u0005 \u0004;

		// Token: 0x04000416 RID: 1046
		public \u008E\u0001\u0005[] \u0005;
	}
}
