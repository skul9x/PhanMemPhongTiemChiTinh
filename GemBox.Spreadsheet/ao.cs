using System;
using System.IO;

// Token: 0x0200007B RID: 123
internal abstract class ao : en
{
	// Token: 0x0600044D RID: 1101
	protected new abstract a6 b();

	// Token: 0x0600044E RID: 1102 RVA: 0x000251BB File Offset: 0x000241BB
	public ao(int A_0, BinaryReader A_1, en A_2, bf A_3)
	{
		this.a = A_1.ReadBytes(this.b().g);
	}

	// Token: 0x0600044F RID: 1103 RVA: 0x000251DA File Offset: 0x000241DA
	public ao()
	{
		this.a = new byte[this.b().g];
	}

	// Token: 0x06000450 RID: 1104 RVA: 0x000251F8 File Offset: 0x000241F8
	protected new void a(byte[] A_0, ref int A_1)
	{
		foreach (byte b in A_0)
		{
			this.a[A_1] = b;
			A_1++;
		}
	}

	// Token: 0x06000451 RID: 1105 RVA: 0x00025229 File Offset: 0x00024229
	internal override int g()
	{
		return this.b().f;
	}

	// Token: 0x06000452 RID: 1106 RVA: 0x00025236 File Offset: 0x00024236
	protected override int a()
	{
		return this.b().g;
	}

	// Token: 0x06000453 RID: 1107 RVA: 0x00025243 File Offset: 0x00024243
	public override string h()
	{
		return this.b().e;
	}

	// Token: 0x06000454 RID: 1108 RVA: 0x00025250 File Offset: 0x00024250
	protected override void a(BinaryWriter A_0)
	{
		A_0.Write(this.a);
	}

	// Token: 0x04000371 RID: 881
	protected new byte[] a;
}
