using System;
using System.Drawing;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x020000B5 RID: 181
internal class ae : MsoBaseRecord
{
	// Token: 0x0600064E RID: 1614 RVA: 0x0002CFA4 File Offset: 0x0002BFA4
	public int s()
	{
		return (int)((this.b & 4294901760U) >> 16);
	}

	// Token: 0x0600064F RID: 1615 RVA: 0x0002CFB5 File Offset: 0x0002BFB5
	public void f(int A_0)
	{
		this.b = cj.a(this.b, 4294901760U, (uint)((uint)A_0 << 16)) + 1U;
	}

	// Token: 0x06000650 RID: 1616 RVA: 0x0002CFD3 File Offset: 0x0002BFD3
	public int p()
	{
		return (int)((this.c & 4294901760U) >> 16);
	}

	// Token: 0x06000651 RID: 1617 RVA: 0x0002CFE4 File Offset: 0x0002BFE4
	public new void b(int A_0)
	{
		this.c = cj.a(this.c, 4294901760U, (uint)((uint)A_0 << 16)) + 1U;
	}

	// Token: 0x06000652 RID: 1618 RVA: 0x0002D002 File Offset: 0x0002C002
	public int t()
	{
		return (int)((this.d & 4294901760U) >> 16);
	}

	// Token: 0x06000653 RID: 1619 RVA: 0x0002D013 File Offset: 0x0002C013
	public void g(int A_0)
	{
		this.d = cj.a(this.d, 4294901760U, (uint)((uint)A_0 << 16)) + 1U;
	}

	// Token: 0x06000654 RID: 1620 RVA: 0x0002D031 File Offset: 0x0002C031
	public int u()
	{
		return (int)((this.e & 4294901760U) >> 16);
	}

	// Token: 0x06000655 RID: 1621 RVA: 0x0002D042 File Offset: 0x0002C042
	public new void d(int A_0)
	{
		this.e = cj.a(this.e, 4294901760U, (uint)((uint)A_0 << 16)) + 1U;
	}

	// Token: 0x06000656 RID: 1622 RVA: 0x0002D060 File Offset: 0x0002C060
	public int r()
	{
		return (int)((this.b & 65535U) + 1U);
	}

	// Token: 0x06000657 RID: 1623 RVA: 0x0002D070 File Offset: 0x0002C070
	public new void a(int A_0)
	{
		this.b = cj.a(this.b, 65535U, (uint)(A_0 - 1));
	}

	// Token: 0x06000658 RID: 1624 RVA: 0x0002D08B File Offset: 0x0002C08B
	public int o()
	{
		return (int)((this.c & 65535U) + 1U);
	}

	// Token: 0x06000659 RID: 1625 RVA: 0x0002D09B File Offset: 0x0002C09B
	public void h(int A_0)
	{
		this.c = cj.a(this.c, 65535U, (uint)(A_0 - 1));
	}

	// Token: 0x0600065A RID: 1626 RVA: 0x0002D0B6 File Offset: 0x0002C0B6
	public int l()
	{
		return (int)((this.d & 65535U) + 1U);
	}

	// Token: 0x0600065B RID: 1627 RVA: 0x0002D0C6 File Offset: 0x0002C0C6
	public new void c(int A_0)
	{
		this.d = cj.a(this.d, 65535U, (uint)(A_0 - 1));
	}

	// Token: 0x0600065C RID: 1628 RVA: 0x0002D0E1 File Offset: 0x0002C0E1
	public int n()
	{
		return (int)((this.e & 65535U) + 1U);
	}

	// Token: 0x0600065D RID: 1629 RVA: 0x0002D0F1 File Offset: 0x0002C0F1
	public void e(int A_0)
	{
		this.e = cj.a(this.e, 65535U, (uint)(A_0 - 1));
	}

	// Token: 0x0600065E RID: 1630 RVA: 0x0002D10C File Offset: 0x0002C10C
	public Rectangle q()
	{
		return this.k();
	}

	// Token: 0x06000660 RID: 1632 RVA: 0x0002D125 File Offset: 0x0002C125
	public ae() : base(ae.a, a4.v)
	{
		base.b(null);
	}

	// Token: 0x06000661 RID: 1633 RVA: 0x0002D13E File Offset: 0x0002C13E
	public ae(BinaryReader A_0) : base(ae.a, A_0, a4.v)
	{
	}

	// Token: 0x06000662 RID: 1634 RVA: 0x0002D154 File Offset: 0x0002C154
	public override int a(BinaryReader A_0)
	{
		int result = base.a(A_0);
		A_0.ReadUInt16();
		this.b = A_0.ReadUInt32();
		this.c = A_0.ReadUInt32();
		this.d = A_0.ReadUInt32();
		this.e = A_0.ReadUInt32();
		return result;
	}

	// Token: 0x06000663 RID: 1635 RVA: 0x0002D1A4 File Offset: 0x0002C1A4
	protected override byte[] a(b4 A_0)
	{
		byte[] array = new byte[18];
		BitConverter.GetBytes(0).CopyTo(array, 0);
		BitConverter.GetBytes(this.b).CopyTo(array, 2);
		BitConverter.GetBytes(this.c).CopyTo(array, 6);
		BitConverter.GetBytes(this.d).CopyTo(array, 10);
		BitConverter.GetBytes(this.e).CopyTo(array, 14);
		return array;
	}

	// Token: 0x06000664 RID: 1636 RVA: 0x0002D211 File Offset: 0x0002C211
	private Rectangle k()
	{
		return new Rectangle(this.j(), this.i(), this.f(), this.b());
	}

	// Token: 0x06000665 RID: 1637 RVA: 0x0002D230 File Offset: 0x0002C230
	private int j()
	{
		return this.b(1, 0, this.r(), this.s());
	}

	// Token: 0x06000666 RID: 1638 RVA: 0x0002D246 File Offset: 0x0002C246
	private int i()
	{
		return this.a(1, 0, this.o(), this.p());
	}

	// Token: 0x06000667 RID: 1639 RVA: 0x0002D25C File Offset: 0x0002C25C
	private new int b(int A_0, int A_1, int A_2, int A_3)
	{
		int a_ = 64;
		int a_2 = 64;
		int num = this.b(a_, Math.Min(A_1, 1024));
		int num2 = this.b(a_2, Math.Min(A_3, 1024));
		int num3 = num2 - num;
		for (int i = A_0; i < A_2; i++)
		{
			num3 += 64;
		}
		return num3;
	}

	// Token: 0x06000668 RID: 1640 RVA: 0x0002D2B4 File Offset: 0x0002C2B4
	private new int a(int A_0, int A_1, int A_2, int A_3)
	{
		int a_ = 17;
		int a_2 = 17;
		int num = this.a(a_, A_1);
		int num2 = this.a(a_2, A_3);
		int num3 = num2 - num;
		for (int i = A_0; i < A_2; i++)
		{
			num3 += 17;
		}
		return num3;
	}

	// Token: 0x06000669 RID: 1641 RVA: 0x0002D2F8 File Offset: 0x0002C2F8
	private new int b(int A_0, int A_1)
	{
		return (int)Math.Round((double)(A_1 * A_0) / 1024.0);
	}

	// Token: 0x0600066A RID: 1642 RVA: 0x0002D30E File Offset: 0x0002C30E
	private new int a(int A_0, int A_1)
	{
		return (int)Math.Round((double)(A_1 * A_0) / 256.0);
	}

	// Token: 0x0600066B RID: 1643 RVA: 0x0002D324 File Offset: 0x0002C324
	private int f()
	{
		return this.b(this.r(), this.s(), this.l(), this.t());
	}

	// Token: 0x0600066C RID: 1644 RVA: 0x0002D344 File Offset: 0x0002C344
	private new int b()
	{
		return this.a(this.o(), this.p(), this.n(), this.u());
	}

	// Token: 0x04000420 RID: 1056
	private new static a6 a = eq.a("MSOFBTCLIENTANCHOR");

	// Token: 0x04000421 RID: 1057
	private new uint b;

	// Token: 0x04000422 RID: 1058
	private new uint c;

	// Token: 0x04000423 RID: 1059
	private new uint d;

	// Token: 0x04000424 RID: 1060
	private new uint e;
}
