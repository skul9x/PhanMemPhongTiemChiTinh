using System;
using GemBox.Spreadsheet;

// Token: 0x020000B8 RID: 184
internal sealed class cp
{
	// Token: 0x0600067D RID: 1661 RVA: 0x0002D4D8 File Offset: 0x0002C4D8
	public static c8 a(ExcelWorksheet A_0, byte[] A_1, int A_2)
	{
		byte a_ = A_1[A_2];
		c8 c = cp.a(A_0, a_);
		c.a(A_1, A_2 + 1);
		return c;
	}

	// Token: 0x0600067E RID: 1662 RVA: 0x0002D4FC File Offset: 0x0002C4FC
	public static c8 a(string A_0, x A_1, byte A_2)
	{
		c8 c = null;
		if (bz.a().b(A_0).b())
		{
			switch (A_1)
			{
			case x.a:
				c = new cf(bo.u);
				break;
			case x.b:
				c = new cf(bo.v);
				break;
			case x.c:
				c = new cf(bo.w);
				break;
			}
			c.a(new object[]
			{
				A_0
			});
		}
		else
		{
			switch (A_1)
			{
			case x.a:
				c = new cq(bo.x);
				break;
			case x.b:
				c = new cq(bo.y);
				break;
			case x.c:
				c = new cq(bo.z);
				break;
			}
			c.a(new object[]
			{
				A_0,
				A_2
			});
		}
		return c;
	}

	// Token: 0x0600067F RID: 1663 RVA: 0x0002D5B8 File Offset: 0x0002C5B8
	public static c8 a(ExcelWorksheet A_0, bo A_1)
	{
		switch (A_1)
		{
		case bo.ba:
		case bo.bb:
		case bo.bd:
			return new by(A_1);
		case bo.f:
		case bo.g:
		case bo.h:
		case bo.i:
		case bo.j:
		case bo.k:
		case bo.l:
		case bo.m:
		case bo.n:
		case bo.o:
		case bo.p:
		case bo.q:
		case bo.r:
		case bo.s:
		case bo.t:
			return new b(A_1);
		case bo.b:
		case bo.c:
		case bo.d:
		case bo.e:
			return new e9(A_1);
		case bo.aa:
			return new dj();
		case bo.ab:
			return new ew();
		case bo.bc:
		case bo.be:
		case bo.bf:
		case (bo)38:
		case (bo)39:
		case (bo)40:
		case (bo)41:
		case (bo)43:
		case (bo)44:
		case (bo)45:
		case (bo)46:
		case (bo)47:
		case (bo)48:
		case (bo)49:
		case (bo)50:
		case (bo)51:
		case (bo)52:
		case (bo)53:
		case (bo)54:
		case (bo)55:
		case (bo)56:
		case bo.av:
		case (bo)62:
		case (bo)63:
		case (bo)70:
		case (bo)71:
		case (bo)72:
		case (bo)73:
		case (bo)75:
		case (bo)76:
		case (bo)77:
		case (bo)78:
		case (bo)79:
		case (bo)80:
		case (bo)81:
		case (bo)82:
		case (bo)83:
		case (bo)84:
		case (bo)85:
		case (bo)86:
		case (bo)87:
		case (bo)88:
		case bo.aw:
		case (bo)94:
		case (bo)95:
		case (bo)102:
		case (bo)103:
		case (bo)104:
		case (bo)105:
			goto IL_2A9;
		case bo.ac:
			return new dn();
		case bo.ad:
			return new dy();
		case bo.ae:
			return new df();
		case bo.af:
			return new bn();
		case bo.ag:
		case bo.ah:
		case bo.ai:
			return new bl(A_1);
		case bo.u:
		case bo.v:
		case bo.w:
			return new cf(A_1);
		case bo.x:
		case bo.y:
		case bo.z:
			return new cq(A_1);
		case bo.@as:
		case bo.at:
		case bo.au:
			return new av(A_1, A_0);
		case bo.aj:
		case bo.ak:
		case bo.al:
			return new dp(A_1);
		case bo.ap:
		case bo.aq:
		case bo.ar:
			return new t(A_1);
		case bo.am:
		case bo.an:
		case bo.ao:
			return new a7(A_1);
		case bo.ay:
		case bo.az:
			break;
		case bo.a1:
		case bo.a2:
			goto IL_254;
		case bo.a4:
		case bo.a5:
			goto IL_269;
		case bo.a7:
		case bo.a8:
			goto IL_272;
		default:
			switch (A_1)
			{
			case bo.a0:
				break;
			case bo.a3:
				goto IL_254;
			case bo.a6:
				goto IL_269;
			case bo.a9:
				goto IL_272;
			default:
				goto IL_2A9;
			}
			break;
		}
		return new f(A_0, A_1);
		IL_254:
		return new aa(A_1, (A_0 == null) ? null : A_0.Parent);
		IL_269:
		return new z(A_1);
		IL_272:
		return new a5(A_1);
		IL_2A9:
		throw new ArgumentException("We don't support specified formula token: " + A_1);
	}

	// Token: 0x06000680 RID: 1664 RVA: 0x0002D885 File Offset: 0x0002C885
	public static c8 a(ExcelWorksheet A_0, byte A_1)
	{
		return cp.a(A_0, (bo)A_1);
	}

	// Token: 0x06000681 RID: 1665 RVA: 0x0002D88E File Offset: 0x0002C88E
	private cp()
	{
	}
}
