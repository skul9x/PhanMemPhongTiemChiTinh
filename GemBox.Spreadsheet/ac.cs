using System;

// Token: 0x0200003E RID: 62
internal class ac : fh
{
	// Token: 0x06000250 RID: 592 RVA: 0x00012C63 File Offset: 0x00011C63
	public ushort b()
	{
		return this.a;
	}

	// Token: 0x06000251 RID: 593 RVA: 0x00012C6B File Offset: 0x00011C6B
	public void a(ushort A_0)
	{
		this.a = A_0;
	}

	// Token: 0x06000253 RID: 595 RVA: 0x00012C7C File Offset: 0x00011C7C
	public override void a(byte[] A_0)
	{
		this.a = BitConverter.ToUInt16(A_0, 2);
	}

	// Token: 0x06000254 RID: 596 RVA: 0x00012C8C File Offset: 0x00011C8C
	public override byte[] a()
	{
		byte[] array = new byte[22];
		BitConverter.GetBytes(21).CopyTo(array, 0);
		BitConverter.GetBytes(18).CopyTo(array, 2);
		BitConverter.GetBytes(25).CopyTo(array, 4);
		BitConverter.GetBytes(this.a).CopyTo(array, 6);
		BitConverter.GetBytes(0).CopyTo(array, 8);
		byte[] array2 = new byte[12];
		byte[] array3 = array2;
		array3.CopyTo(array, 10);
		return array;
	}

	// Token: 0x040001AF RID: 431
	private new ushort a;
}
