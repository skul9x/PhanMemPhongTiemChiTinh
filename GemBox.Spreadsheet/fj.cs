using System;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x0200005F RID: 95
internal sealed class fj
{
	// Token: 0x0600038E RID: 910 RVA: 0x00022F77 File Offset: 0x00021F77
	private fj()
	{
	}

	// Token: 0x0600038F RID: 911 RVA: 0x00022F80 File Offset: 0x00021F80
	public static ev a(BinaryReader A_0, a4 A_1)
	{
		ev result;
		switch (A_1)
		{
		case a4.b:
			result = new ev(eq.a("MSOFBTDGGCONTAINER"), A_0, A_1);
			break;
		case a4.h:
			result = new ev(eq.a("MSOFBTBSTORECONTAINER"), A_0, A_1);
			break;
		case a4.j:
			result = new ev(eq.a("MSOFBTDGCONTAINER"), A_0, A_1);
			break;
		case a4.n:
			result = new ev(eq.a("MSOFBTSPGRCONTAINER"), A_0, A_1);
			break;
		case a4.o:
			result = new ev(eq.a("MSOFBTSPCONTAINER"), A_0, A_1);
			break;
		default:
			throw new ArgumentException("Unallowed mso type for recreation mso container.");
		}
		return result;
	}

	// Token: 0x06000390 RID: 912 RVA: 0x00023024 File Offset: 0x00022024
	public static ev a(a4 A_0)
	{
		ev result;
		switch (A_0)
		{
		case a4.b:
			result = new ev(eq.a("MSOFBTDGGCONTAINER"), A_0);
			break;
		case a4.h:
			result = new ev(eq.a("MSOFBTBSTORECONTAINER"), A_0);
			break;
		case a4.j:
			result = new ev(eq.a("MSOFBTDGCONTAINER"), A_0);
			break;
		case a4.n:
			result = new ev(eq.a("MSOFBTSPGRCONTAINER"), A_0);
			break;
		case a4.o:
			result = new ev(eq.a("MSOFBTSPCONTAINER"), A_0);
			break;
		default:
			throw new ArgumentException("Unallowed mso type for recreation mso container.");
		}
		return result;
	}

	// Token: 0x06000391 RID: 913 RVA: 0x000230C4 File Offset: 0x000220C4
	public static MsoBaseRecord b(BinaryReader A_0)
	{
		MsoBaseRecord result = null;
		ushort a_ = A_0.ReadUInt16();
		uint num = (uint)A_0.ReadUInt16();
		a4 a = (a4)num;
		a4 a2 = a;
		switch (a2)
		{
		case a4.b:
		case a4.h:
		case a4.j:
		case a4.n:
		case a4.o:
			return fj.a(A_0, a);
		case a4.z:
		case a4.r:
		case a4.s:
		case a4.t:
		case a4.u:
			break;
		case a4.c:
			return new cm(A_0);
		case a4.i:
			return new fc(A_0, a_);
		case a4.k:
			return new au(A_0);
		case a4.p:
			return new ab(A_0);
		case a4.q:
			return new j(A_0);
		case a4.e:
			return new ap(A_0);
		case a4.v:
			return new ae(A_0);
		case a4.w:
			return new bw(A_0);
		default:
			if (a2 == a4.g)
			{
				return new dc(a, A_0);
			}
			break;
		}
		fj.a(A_0);
		return result;
	}

	// Token: 0x06000392 RID: 914 RVA: 0x000231AC File Offset: 0x000221AC
	private static void a(BinaryReader A_0)
	{
		int count = A_0.ReadInt32();
		A_0.ReadBytes(count);
	}
}
