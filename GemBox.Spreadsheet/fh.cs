using System;

// Token: 0x0200003D RID: 61
internal abstract class fh
{
	// Token: 0x0600024C RID: 588 RVA: 0x00012C2D File Offset: 0x00011C2D
	public ushort c()
	{
		return this.a;
	}

	// Token: 0x0600024D RID: 589
	public abstract void a(byte[] A_0);

	// Token: 0x0600024E RID: 590 RVA: 0x00012C38 File Offset: 0x00011C38
	public virtual byte[] a()
	{
		byte[] array = new byte[4];
		BitConverter.GetBytes(21).CopyTo(array, 0);
		return array;
	}

	// Token: 0x040001AE RID: 430
	private ushort a;
}
