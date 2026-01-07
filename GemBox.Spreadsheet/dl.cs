using System;

// Token: 0x02000053 RID: 83
internal class dl
{
	// Token: 0x06000336 RID: 822 RVA: 0x0001FDF9 File Offset: 0x0001EDF9
	internal byte[] b()
	{
		return this.a();
	}

	// Token: 0x06000337 RID: 823 RVA: 0x0001FE01 File Offset: 0x0001EE01
	public void a(byte[] A_0, int A_1)
	{
		this.a(A_1, A_0.Length);
		Buffer.BlockCopy(A_0, 0, this.a, A_1, A_0.Length);
	}

	// Token: 0x06000338 RID: 824 RVA: 0x0001FE1E File Offset: 0x0001EE1E
	public void a(byte[] A_0, int A_1, int A_2, int A_3)
	{
		this.a(A_1, A_3);
		Buffer.BlockCopy(A_0, A_2, this.a, A_1, A_3);
	}

	// Token: 0x06000339 RID: 825 RVA: 0x0001FE39 File Offset: 0x0001EE39
	public void a(ushort A_0, int A_1)
	{
		this.a(A_1, 2);
		Buffer.BlockCopy(BitConverter.GetBytes(A_0), 0, this.a, A_1, 2);
	}

	// Token: 0x0600033A RID: 826 RVA: 0x0001FE57 File Offset: 0x0001EE57
	public void b(int A_0, int A_1)
	{
		this.a(A_1, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(A_0), 0, this.a, A_1, 4);
	}

	// Token: 0x0600033B RID: 827 RVA: 0x0001FE75 File Offset: 0x0001EE75
	public void a(uint A_0, int A_1)
	{
		this.a(A_1, 4);
		Buffer.BlockCopy(BitConverter.GetBytes(A_0), 0, this.a, A_1, 4);
	}

	// Token: 0x0600033C RID: 828 RVA: 0x0001FE93 File Offset: 0x0001EE93
	public void a(byte A_0, int A_1)
	{
		this.a(A_1, 1);
		this.a[A_1] = A_0;
	}

	// Token: 0x0600033D RID: 829 RVA: 0x0001FEA8 File Offset: 0x0001EEA8
	private byte[] a()
	{
		byte[] array = new byte[this.b];
		Array.Copy(this.a, 0, array, 0, this.b);
		return array;
	}

	// Token: 0x0600033E RID: 830 RVA: 0x0001FED8 File Offset: 0x0001EED8
	private void a(int A_0, int A_1)
	{
		if (A_0 + A_1 > this.a.Length)
		{
			byte[] dst = new byte[A_0 * 2 + A_1];
			Buffer.BlockCopy(this.a, 0, dst, 0, this.a.Length);
			this.a = dst;
		}
		this.b += A_1;
	}

	// Token: 0x0400026D RID: 621
	private byte[] a = new byte[32];

	// Token: 0x0400026E RID: 622
	private int b;
}
