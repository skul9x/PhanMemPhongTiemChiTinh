using System;

// Token: 0x02000008 RID: 8
internal class df : c8
{
	// Token: 0x06000035 RID: 53 RVA: 0x00004FF2 File Offset: 0x00003FF2
	public ushort c()
	{
		return this.a;
	}

	// Token: 0x06000036 RID: 54 RVA: 0x00004FFA File Offset: 0x00003FFA
	public df() : base(bo.ae, 3, e8.d)
	{
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00005006 File Offset: 0x00004006
	public override void a(object[] A_0)
	{
		this.a = (ushort)A_0[0];
	}

	// Token: 0x06000038 RID: 56 RVA: 0x00005016 File Offset: 0x00004016
	public override void a(byte[] A_0, int A_1)
	{
		this.a = BitConverter.ToUInt16(A_0, A_1);
	}

	// Token: 0x06000039 RID: 57 RVA: 0x00005028 File Offset: 0x00004028
	public override byte[] b()
	{
		byte[] array = base.b();
		BitConverter.GetBytes(this.c()).CopyTo(array, 1);
		return array;
	}

	// Token: 0x0600003A RID: 58 RVA: 0x0000504F File Offset: 0x0000404F
	public override string a()
	{
		return this.a.ToString();
	}

	// Token: 0x0400001A RID: 26
	private new ushort a;
}
