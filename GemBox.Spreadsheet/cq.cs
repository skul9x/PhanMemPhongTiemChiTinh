using System;

// Token: 0x0200002A RID: 42
internal class cq : c8
{
	// Token: 0x060001C9 RID: 457 RVA: 0x0000E849 File Offset: 0x0000D849
	public cc d()
	{
		return this.a;
	}

	// Token: 0x060001CA RID: 458 RVA: 0x0000E851 File Offset: 0x0000D851
	public byte c()
	{
		return this.b;
	}

	// Token: 0x060001CB RID: 459 RVA: 0x0000E859 File Offset: 0x0000D859
	public cq(bo A_0) : base(A_0, 4, e8.e)
	{
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0000E864 File Offset: 0x0000D864
	public override void a(object[] A_0)
	{
		this.a = bz.a().b(A_0[0] as string);
		this.b = (byte)A_0[1];
	}

	// Token: 0x060001CD RID: 461 RVA: 0x0000E88C File Offset: 0x0000D88C
	public override void a(byte[] A_0, int A_1)
	{
		this.b = A_0[A_1];
		ushort a_ = BitConverter.ToUInt16(A_0, A_1 + 1);
		this.a = bz.a().a(a_);
	}

	// Token: 0x060001CE RID: 462 RVA: 0x0000E8C0 File Offset: 0x0000D8C0
	public override byte[] b()
	{
		byte[] array = base.b();
		array[1] = this.b;
		byte[] bytes = BitConverter.GetBytes(this.a.e());
		bytes.CopyTo(array, 2);
		return array;
	}

	// Token: 0x060001CF RID: 463 RVA: 0x0000E8F7 File Offset: 0x0000D8F7
	public override string a()
	{
		return this.a.d().ToUpper();
	}

	// Token: 0x0400016E RID: 366
	private new cc a;

	// Token: 0x0400016F RID: 367
	private new byte b;
}
