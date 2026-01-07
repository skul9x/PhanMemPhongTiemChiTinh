using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;

// Token: 0x02000103 RID: 259
internal static class er
{
	// Token: 0x060008BB RID: 2235 RVA: 0x0003CEFC File Offset: 0x0003BEFC
	static er()
	{
		fl[] array = new fl[13];
		fl[] array2 = array;
		int num = 0;
		string a_ = "bool";
		Type typeFromHandle = typeof(bool);
		if (er.d == null)
		{
			er.d = new ay(er.z);
		}
		ay a_2 = er.d;
		if (er.e == null)
		{
			er.e = new dr(er.m);
		}
		dr a_3 = er.e;
		if (er.f == null)
		{
			er.f = new ay(er.y);
		}
		array2[num] = new fl(a_, typeFromHandle, a_2, a_3, er.f);
		fl[] array3 = array;
		int num2 = 1;
		string a_4 = "filetime";
		Type typeFromHandle2 = typeof(DateTime);
		if (er.g == null)
		{
			er.g = new ay(er.x);
		}
		ay a_5 = er.g;
		if (er.h == null)
		{
			er.h = new dr(er.l);
		}
		dr a_6 = er.h;
		if (er.i == null)
		{
			er.i = new ay(er.w);
		}
		array3[num2] = new fl(a_4, typeFromHandle2, a_5, a_6, er.i);
		fl[] array4 = array;
		int num3 = 2;
		string a_7 = "lpwstr";
		Type typeFromHandle3 = typeof(string);
		if (er.j == null)
		{
			er.j = new ay(er.v);
		}
		ay a_8 = er.j;
		if (er.k == null)
		{
			er.k = new dr(er.k);
		}
		dr a_9 = er.k;
		if (er.l == null)
		{
			er.l = new ay(er.u);
		}
		array4[num3] = new fl(a_7, typeFromHandle3, a_8, a_9, er.l);
		fl[] array5 = array;
		int num4 = 3;
		string a_10 = "i1";
		Type typeFromHandle4 = typeof(sbyte);
		if (er.m == null)
		{
			er.m = new ay(er.t);
		}
		ay a_11 = er.m;
		if (er.n == null)
		{
			er.n = new dr(er.j);
		}
		dr a_12 = er.n;
		if (er.o == null)
		{
			er.o = new ay(er.s);
		}
		array5[num4] = new fl(a_10, typeFromHandle4, a_11, a_12, er.o);
		fl[] array6 = array;
		int num5 = 4;
		string a_13 = "ui1";
		Type typeFromHandle5 = typeof(byte);
		if (er.p == null)
		{
			er.p = new ay(er.r);
		}
		ay a_14 = er.p;
		if (er.q == null)
		{
			er.q = new dr(er.i);
		}
		dr a_15 = er.q;
		if (er.r == null)
		{
			er.r = new ay(er.q);
		}
		array6[num5] = new fl(a_13, typeFromHandle5, a_14, a_15, er.r);
		fl[] array7 = array;
		int num6 = 5;
		string a_16 = "i2";
		Type typeFromHandle6 = typeof(short);
		if (er.s == null)
		{
			er.s = new ay(er.p);
		}
		ay a_17 = er.s;
		if (er.t == null)
		{
			er.t = new dr(er.h);
		}
		dr a_18 = er.t;
		if (er.u == null)
		{
			er.u = new ay(er.o);
		}
		array7[num6] = new fl(a_16, typeFromHandle6, a_17, a_18, er.u);
		fl[] array8 = array;
		int num7 = 6;
		string a_19 = "ui2";
		Type typeFromHandle7 = typeof(ushort);
		if (er.v == null)
		{
			er.v = new ay(er.n);
		}
		ay a_20 = er.v;
		if (er.w == null)
		{
			er.w = new dr(er.g);
		}
		dr a_21 = er.w;
		if (er.x == null)
		{
			er.x = new ay(er.m);
		}
		array8[num7] = new fl(a_19, typeFromHandle7, a_20, a_21, er.x);
		fl[] array9 = array;
		int num8 = 7;
		string a_22 = "i4";
		Type typeFromHandle8 = typeof(int);
		if (er.y == null)
		{
			er.y = new ay(er.l);
		}
		ay a_23 = er.y;
		if (er.z == null)
		{
			er.z = new dr(er.f);
		}
		dr a_24 = er.z;
		if (er.aa == null)
		{
			er.aa = new ay(er.k);
		}
		array9[num8] = new fl(a_22, typeFromHandle8, a_23, a_24, er.aa);
		fl[] array10 = array;
		int num9 = 8;
		string a_25 = "ui4";
		Type typeFromHandle9 = typeof(uint);
		if (er.ab == null)
		{
			er.ab = new ay(er.j);
		}
		ay a_26 = er.ab;
		if (er.ac == null)
		{
			er.ac = new dr(er.e);
		}
		dr a_27 = er.ac;
		if (er.ad == null)
		{
			er.ad = new ay(er.i);
		}
		array10[num9] = new fl(a_25, typeFromHandle9, a_26, a_27, er.ad);
		fl[] array11 = array;
		int num10 = 9;
		string a_28 = "i8";
		Type typeFromHandle10 = typeof(long);
		if (er.ae == null)
		{
			er.ae = new ay(er.h);
		}
		ay a_29 = er.ae;
		if (er.af == null)
		{
			er.af = new dr(er.d);
		}
		dr a_30 = er.af;
		if (er.ag == null)
		{
			er.ag = new ay(er.g);
		}
		array11[num10] = new fl(a_28, typeFromHandle10, a_29, a_30, er.ag);
		fl[] array12 = array;
		int num11 = 10;
		string a_31 = "ui8";
		Type typeFromHandle11 = typeof(ulong);
		if (er.ah == null)
		{
			er.ah = new ay(er.f);
		}
		ay a_32 = er.ah;
		if (er.ai == null)
		{
			er.ai = new dr(er.c);
		}
		dr a_33 = er.ai;
		if (er.aj == null)
		{
			er.aj = new ay(er.e);
		}
		array12[num11] = new fl(a_31, typeFromHandle11, a_32, a_33, er.aj);
		fl[] array13 = array;
		int num12 = 11;
		string a_34 = "r4";
		Type typeFromHandle12 = typeof(float);
		if (er.ak == null)
		{
			er.ak = new ay(er.d);
		}
		ay a_35 = er.ak;
		if (er.al == null)
		{
			er.al = new dr(er.b);
		}
		dr a_36 = er.al;
		if (er.am == null)
		{
			er.am = new ay(er.c);
		}
		array13[num12] = new fl(a_34, typeFromHandle12, a_35, a_36, er.am);
		fl[] array14 = array;
		int num13 = 12;
		string a_37 = "r8";
		Type typeFromHandle13 = typeof(double);
		if (er.an == null)
		{
			er.an = new ay(er.b);
		}
		ay a_38 = er.an;
		if (er.ao == null)
		{
			er.ao = new dr(er.a);
		}
		dr a_39 = er.ao;
		if (er.ap == null)
		{
			er.ap = new ay(er.a);
		}
		array14[num13] = new fl(a_37, typeFromHandle13, a_38, a_39, er.ap);
		er.c = array;
	}

	// Token: 0x060008BC RID: 2236 RVA: 0x0003D4B4 File Offset: 0x0003C4B4
	public static fl n(string A_0)
	{
		foreach (fl fl in er.c)
		{
			if (fl.c().Equals(A_0))
			{
				return fl;
			}
		}
		return null;
	}

	// Token: 0x060008BD RID: 2237 RVA: 0x0003D510 File Offset: 0x0003C510
	public static fl a(Type A_0)
	{
		foreach (fl fl in er.c)
		{
			if (fl.a().Equals(A_0))
			{
				return fl;
			}
		}
		return null;
	}

	// Token: 0x060008BE RID: 2238 RVA: 0x0003D56C File Offset: 0x0003C56C
	[CompilerGenerated]
	private static string z(object A_0)
	{
		return "bool";
	}

	// Token: 0x060008BF RID: 2239 RVA: 0x0003D573 File Offset: 0x0003C573
	[CompilerGenerated]
	private static object m(string A_0)
	{
		return bool.Parse(A_0);
	}

	// Token: 0x060008C0 RID: 2240 RVA: 0x0003D580 File Offset: 0x0003C580
	[CompilerGenerated]
	private static string y(object A_0)
	{
		return A_0.ToString().ToLowerInvariant();
	}

	// Token: 0x060008C1 RID: 2241 RVA: 0x0003D58D File Offset: 0x0003C58D
	[CompilerGenerated]
	private static string x(object A_0)
	{
		return "filetime";
	}

	// Token: 0x060008C2 RID: 2242 RVA: 0x0003D594 File Offset: 0x0003C594
	[CompilerGenerated]
	private static object l(string A_0)
	{
		return DateTime.ParseExact(A_0, "yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal);
	}

	// Token: 0x060008C3 RID: 2243 RVA: 0x0003D5B0 File Offset: 0x0003C5B0
	[CompilerGenerated]
	private static string w(object A_0)
	{
		return ((DateTime)A_0).ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture);
	}

	// Token: 0x060008C4 RID: 2244 RVA: 0x0003D5DD File Offset: 0x0003C5DD
	[CompilerGenerated]
	private static string v(object A_0)
	{
		return "lpwstr";
	}

	// Token: 0x060008C5 RID: 2245 RVA: 0x0003D5E4 File Offset: 0x0003C5E4
	[CompilerGenerated]
	private static object k(string A_0)
	{
		return A_0;
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x0003D5E7 File Offset: 0x0003C5E7
	[CompilerGenerated]
	private static string u(object A_0)
	{
		return A_0.ToString();
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x0003D5EF File Offset: 0x0003C5EF
	[CompilerGenerated]
	private static string t(object A_0)
	{
		if ((sbyte)A_0 < 0)
		{
			return "r8";
		}
		return "i4";
	}

	// Token: 0x060008C8 RID: 2248 RVA: 0x0003D605 File Offset: 0x0003C605
	[CompilerGenerated]
	private static object j(string A_0)
	{
		return sbyte.Parse(A_0, CultureInfo.InvariantCulture);
	}

	// Token: 0x060008C9 RID: 2249 RVA: 0x0003D618 File Offset: 0x0003C618
	[CompilerGenerated]
	private static string s(object A_0)
	{
		return ((sbyte)A_0).ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x060008CA RID: 2250 RVA: 0x0003D638 File Offset: 0x0003C638
	[CompilerGenerated]
	private static string r(object A_0)
	{
		return "i4";
	}

	// Token: 0x060008CB RID: 2251 RVA: 0x0003D63F File Offset: 0x0003C63F
	[CompilerGenerated]
	private static object i(string A_0)
	{
		return byte.Parse(A_0, CultureInfo.InvariantCulture);
	}

	// Token: 0x060008CC RID: 2252 RVA: 0x0003D654 File Offset: 0x0003C654
	[CompilerGenerated]
	private static string q(object A_0)
	{
		return ((byte)A_0).ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x0003D674 File Offset: 0x0003C674
	[CompilerGenerated]
	private static string p(object A_0)
	{
		if ((short)A_0 < 0)
		{
			return "r8";
		}
		return "i4";
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x0003D68A File Offset: 0x0003C68A
	[CompilerGenerated]
	private static object h(string A_0)
	{
		return short.Parse(A_0, CultureInfo.InvariantCulture);
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x0003D69C File Offset: 0x0003C69C
	[CompilerGenerated]
	private static string o(object A_0)
	{
		return ((short)A_0).ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x060008D0 RID: 2256 RVA: 0x0003D6BC File Offset: 0x0003C6BC
	[CompilerGenerated]
	private static string n(object A_0)
	{
		return "i4";
	}

	// Token: 0x060008D1 RID: 2257 RVA: 0x0003D6C3 File Offset: 0x0003C6C3
	[CompilerGenerated]
	private static object g(string A_0)
	{
		return ushort.Parse(A_0, CultureInfo.InvariantCulture);
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x0003D6D8 File Offset: 0x0003C6D8
	[CompilerGenerated]
	private static string m(object A_0)
	{
		return ((ushort)A_0).ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x060008D3 RID: 2259 RVA: 0x0003D6F8 File Offset: 0x0003C6F8
	[CompilerGenerated]
	private static string l(object A_0)
	{
		if ((int)A_0 < 0)
		{
			return "r8";
		}
		return "i4";
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x0003D70E File Offset: 0x0003C70E
	[CompilerGenerated]
	private static object f(string A_0)
	{
		return int.Parse(A_0, CultureInfo.InvariantCulture);
	}

	// Token: 0x060008D5 RID: 2261 RVA: 0x0003D720 File Offset: 0x0003C720
	[CompilerGenerated]
	private static string k(object A_0)
	{
		return ((int)A_0).ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x060008D6 RID: 2262 RVA: 0x0003D740 File Offset: 0x0003C740
	[CompilerGenerated]
	private static string j(object A_0)
	{
		if ((uint)A_0 > 2147483647U)
		{
			return "r8";
		}
		return "i4";
	}

	// Token: 0x060008D7 RID: 2263 RVA: 0x0003D75A File Offset: 0x0003C75A
	[CompilerGenerated]
	private static object e(string A_0)
	{
		return uint.Parse(A_0, CultureInfo.InvariantCulture);
	}

	// Token: 0x060008D8 RID: 2264 RVA: 0x0003D76C File Offset: 0x0003C76C
	[CompilerGenerated]
	private static string i(object A_0)
	{
		return ((uint)A_0).ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x060008D9 RID: 2265 RVA: 0x0003D78C File Offset: 0x0003C78C
	[CompilerGenerated]
	private static string h(object A_0)
	{
		if ((long)A_0 < 0L || (long)A_0 > 2147483647L)
		{
			return "r8";
		}
		return "i4";
	}

	// Token: 0x060008DA RID: 2266 RVA: 0x0003D7B1 File Offset: 0x0003C7B1
	[CompilerGenerated]
	private static object d(string A_0)
	{
		return long.Parse(A_0, CultureInfo.InvariantCulture);
	}

	// Token: 0x060008DB RID: 2267 RVA: 0x0003D7C4 File Offset: 0x0003C7C4
	[CompilerGenerated]
	private static string g(object A_0)
	{
		return ((long)A_0).ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x060008DC RID: 2268 RVA: 0x0003D7E4 File Offset: 0x0003C7E4
	[CompilerGenerated]
	private static string f(object A_0)
	{
		if ((ulong)A_0 > 2147483647UL)
		{
			return "r8";
		}
		return "i4";
	}

	// Token: 0x060008DD RID: 2269 RVA: 0x0003D7FF File Offset: 0x0003C7FF
	[CompilerGenerated]
	private static object c(string A_0)
	{
		return ulong.Parse(A_0, CultureInfo.InvariantCulture);
	}

	// Token: 0x060008DE RID: 2270 RVA: 0x0003D814 File Offset: 0x0003C814
	[CompilerGenerated]
	private static string e(object A_0)
	{
		return ((ulong)A_0).ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x060008DF RID: 2271 RVA: 0x0003D834 File Offset: 0x0003C834
	[CompilerGenerated]
	private static string d(object A_0)
	{
		return "r8";
	}

	// Token: 0x060008E0 RID: 2272 RVA: 0x0003D83B File Offset: 0x0003C83B
	[CompilerGenerated]
	private static object b(string A_0)
	{
		return float.Parse(A_0, CultureInfo.InvariantCulture);
	}

	// Token: 0x060008E1 RID: 2273 RVA: 0x0003D850 File Offset: 0x0003C850
	[CompilerGenerated]
	private static string c(object A_0)
	{
		return ((float)A_0).ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x060008E2 RID: 2274 RVA: 0x0003D870 File Offset: 0x0003C870
	[CompilerGenerated]
	private static string b(object A_0)
	{
		return "r8";
	}

	// Token: 0x060008E3 RID: 2275 RVA: 0x0003D877 File Offset: 0x0003C877
	[CompilerGenerated]
	private static object a(string A_0)
	{
		return double.Parse(A_0, CultureInfo.InvariantCulture);
	}

	// Token: 0x060008E4 RID: 2276 RVA: 0x0003D88C File Offset: 0x0003C88C
	[CompilerGenerated]
	private static string a(object A_0)
	{
		return ((double)A_0).ToString(CultureInfo.InvariantCulture);
	}

	// Token: 0x040005B2 RID: 1458
	internal const string a = "http://schemas.openxmlformats.org/officeDocument/2006/custom-properties";

	// Token: 0x040005B3 RID: 1459
	internal const string b = "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes";

	// Token: 0x040005B4 RID: 1460
	private static IList<fl> c;

	// Token: 0x040005B5 RID: 1461
	[CompilerGenerated]
	private static ay d;

	// Token: 0x040005B6 RID: 1462
	[CompilerGenerated]
	private static dr e;

	// Token: 0x040005B7 RID: 1463
	[CompilerGenerated]
	private static ay f;

	// Token: 0x040005B8 RID: 1464
	[CompilerGenerated]
	private static ay g;

	// Token: 0x040005B9 RID: 1465
	[CompilerGenerated]
	private static dr h;

	// Token: 0x040005BA RID: 1466
	[CompilerGenerated]
	private static ay i;

	// Token: 0x040005BB RID: 1467
	[CompilerGenerated]
	private static ay j;

	// Token: 0x040005BC RID: 1468
	[CompilerGenerated]
	private static dr k;

	// Token: 0x040005BD RID: 1469
	[CompilerGenerated]
	private static ay l;

	// Token: 0x040005BE RID: 1470
	[CompilerGenerated]
	private static ay m;

	// Token: 0x040005BF RID: 1471
	[CompilerGenerated]
	private static dr n;

	// Token: 0x040005C0 RID: 1472
	[CompilerGenerated]
	private static ay o;

	// Token: 0x040005C1 RID: 1473
	[CompilerGenerated]
	private static ay p;

	// Token: 0x040005C2 RID: 1474
	[CompilerGenerated]
	private static dr q;

	// Token: 0x040005C3 RID: 1475
	[CompilerGenerated]
	private static ay r;

	// Token: 0x040005C4 RID: 1476
	[CompilerGenerated]
	private static ay s;

	// Token: 0x040005C5 RID: 1477
	[CompilerGenerated]
	private static dr t;

	// Token: 0x040005C6 RID: 1478
	[CompilerGenerated]
	private static ay u;

	// Token: 0x040005C7 RID: 1479
	[CompilerGenerated]
	private static ay v;

	// Token: 0x040005C8 RID: 1480
	[CompilerGenerated]
	private static dr w;

	// Token: 0x040005C9 RID: 1481
	[CompilerGenerated]
	private static ay x;

	// Token: 0x040005CA RID: 1482
	[CompilerGenerated]
	private static ay y;

	// Token: 0x040005CB RID: 1483
	[CompilerGenerated]
	private static dr z;

	// Token: 0x040005CC RID: 1484
	[CompilerGenerated]
	private static ay aa;

	// Token: 0x040005CD RID: 1485
	[CompilerGenerated]
	private static ay ab;

	// Token: 0x040005CE RID: 1486
	[CompilerGenerated]
	private static dr ac;

	// Token: 0x040005CF RID: 1487
	[CompilerGenerated]
	private static ay ad;

	// Token: 0x040005D0 RID: 1488
	[CompilerGenerated]
	private static ay ae;

	// Token: 0x040005D1 RID: 1489
	[CompilerGenerated]
	private static dr af;

	// Token: 0x040005D2 RID: 1490
	[CompilerGenerated]
	private static ay ag;

	// Token: 0x040005D3 RID: 1491
	[CompilerGenerated]
	private static ay ah;

	// Token: 0x040005D4 RID: 1492
	[CompilerGenerated]
	private static dr ai;

	// Token: 0x040005D5 RID: 1493
	[CompilerGenerated]
	private static ay aj;

	// Token: 0x040005D6 RID: 1494
	[CompilerGenerated]
	private static ay ak;

	// Token: 0x040005D7 RID: 1495
	[CompilerGenerated]
	private static dr al;

	// Token: 0x040005D8 RID: 1496
	[CompilerGenerated]
	private static ay am;

	// Token: 0x040005D9 RID: 1497
	[CompilerGenerated]
	private static ay an;

	// Token: 0x040005DA RID: 1498
	[CompilerGenerated]
	private static dr ao;

	// Token: 0x040005DB RID: 1499
	[CompilerGenerated]
	private static ay ap;
}
