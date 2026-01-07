using System;
using System.IO;

// Token: 0x0200004A RID: 74
internal class e5 : d3
{
	// Token: 0x060002C0 RID: 704 RVA: 0x0001A3CE File Offset: 0x000193CE
	internal new void a(ev A_0)
	{
		this.b = A_0;
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x0001A3E8 File Offset: 0x000193E8
	public e5() : base(e5.a)
	{
		base.b(null);
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x0001A3FC File Offset: 0x000193FC
	public e5(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(e5.a, A_0, A_1)
	{
		this.a(A_0, A_1);
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x0001A413 File Offset: 0x00019413
	protected override int a()
	{
		if (this.m() == null)
		{
			this.b();
			return this.c.Length;
		}
		return this.m().Length + this.d;
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x0001A43B File Offset: 0x0001943B
	protected override void a(BinaryWriter A_0)
	{
		this.b();
		A_0.Write(this.c);
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x0001A450 File Offset: 0x00019450
	private new void a(BinaryReader A_0)
	{
		dl dl = new dl();
		int num = 0;
		dl.a(this.b, 0, 0, 8224);
		num += 8224;
		int num4;
		do
		{
			ushort num2 = A_0.ReadUInt16();
			ushort num3 = A_0.ReadUInt16();
			this.d += 4;
			num4 = (int)((num2 == 60 || num2 == 235) ? num3 : 0);
			dl.a(A_0.ReadBytes(num4), num, 0, num4);
			num += num4;
		}
		while (num4 == 8224);
		this.b = dl.b();
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x0001A4DE File Offset: 0x000194DE
	private new void a(int A_0, BinaryReader A_1)
	{
		if (A_0 == 8224)
		{
			this.a(A_1);
		}
		this.e = base.y();
		this.b = (this.e[0] as ev);
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x0001A510 File Offset: 0x00019510
	private new void b()
	{
		if (this.c != null)
		{
			return;
		}
		b4 a_ = new b4();
		byte[] array = this.b.b(a_);
		if (array.Length < 8224)
		{
			this.c = array;
			return;
		}
		this.a(array.Length, array);
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x0001A558 File Offset: 0x00019558
	private new void a(int A_0, byte[] A_1)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		dl dl = new dl();
		while (A_0 > 8224)
		{
			A_0 -= 8224;
			dl.a(A_1, num2, num, 8224);
			num += 8224;
			num2 += 8224;
			ushort a_ = (num3 == 0) ? 235 : 3;
			dl.a(a_, num2);
			num2 += 2;
			ushort a_2 = (ushort)((A_0 > 8224) ? 8224 : A_0);
			dl.a(a_2, num2);
			num2 += 2;
			num3++;
		}
		dl.a(A_1, num2, num, A_0);
		this.c = dl.b();
	}

	// Token: 0x04000215 RID: 533
	private new static a6 a = eq.a("MSODRAWINGGROUP");

	// Token: 0x04000216 RID: 534
	private new ev b;

	// Token: 0x04000217 RID: 535
	private new byte[] c;

	// Token: 0x04000218 RID: 536
	private new int d;

	// Token: 0x04000219 RID: 537
	internal new object[] e;
}
