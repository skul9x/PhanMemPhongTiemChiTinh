using System;

// Token: 0x0200003F RID: 63
internal class y : fh
{
	// Token: 0x06000255 RID: 597 RVA: 0x00012CFE File Offset: 0x00011CFE
	public override void a(byte[] A_0)
	{
		this.a = new byte[(int)base.c()];
		Array.Copy(A_0, 0, this.a, 0, (int)base.c());
	}

	// Token: 0x06000256 RID: 598 RVA: 0x00012D28 File Offset: 0x00011D28
	public override byte[] a()
	{
		byte[] array = new byte[(int)(base.c() + 4)];
		this.a.CopyTo(array, 4);
		BitConverter.GetBytes(21).CopyTo(array, 0);
		BitConverter.GetBytes(base.c()).CopyTo(array, 2);
		return array;
	}

	// Token: 0x040001B0 RID: 432
	private new byte[] a;
}
