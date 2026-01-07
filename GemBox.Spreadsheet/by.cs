using System;

// Token: 0x02000095 RID: 149
internal class by : c8
{
	// Token: 0x0600053C RID: 1340 RVA: 0x00027529 File Offset: 0x00026529
	public ushort c()
	{
		return this.a;
	}

	// Token: 0x0600053D RID: 1341 RVA: 0x00027531 File Offset: 0x00026531
	public by(bo A_0) : base(A_0, 5, e8.f)
	{
	}

	// Token: 0x0600053E RID: 1342 RVA: 0x0002753C File Offset: 0x0002653C
	public override void a(byte[] A_0, int A_1)
	{
		if (base.o() == 25)
		{
			this.c = new byte[3];
			this.c[0] = A_0[A_1];
			this.c[1] = A_0[A_1 + 1];
			this.c[2] = A_0[A_1 + 2];
			return;
		}
		this.b = BitConverter.ToUInt16(A_0, A_1);
		this.a = BitConverter.ToUInt16(A_0, A_1 + 2);
	}

	// Token: 0x0600053F RID: 1343 RVA: 0x000275A4 File Offset: 0x000265A4
	public override byte[] b()
	{
		byte[] array = base.b();
		if (this.c != null)
		{
			this.c.CopyTo(array, 1);
		}
		else
		{
			byte[] bytes = BitConverter.GetBytes(this.b);
			bytes.CopyTo(array, 1);
			byte[] bytes2 = BitConverter.GetBytes(this.c());
			bytes2.CopyTo(array, 3);
		}
		return array;
	}

	// Token: 0x06000540 RID: 1344 RVA: 0x000275F8 File Offset: 0x000265F8
	public override int e()
	{
		if (base.o() != 25)
		{
			return 5;
		}
		return 4;
	}

	// Token: 0x06000541 RID: 1345 RVA: 0x00027607 File Offset: 0x00026607
	public override string a()
	{
		if (base.o() != 25 || this.c == null || this.c.Length <= 0 || this.c[0] != 16)
		{
			return base.a();
		}
		return "SUM";
	}

	// Token: 0x040003AB RID: 939
	private new ushort a;

	// Token: 0x040003AC RID: 940
	private new ushort b;

	// Token: 0x040003AD RID: 941
	private byte[] c;
}
