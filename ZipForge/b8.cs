using System;

// Token: 0x02000058 RID: 88
internal class b8
{
	// Token: 0x06000352 RID: 850 RVA: 0x000140FB File Offset: 0x000130FB
	public void a(uint A_0)
	{
		this.c = 3;
		this.b = (ushort)(A_0 << (int)this.c);
		this.d = 7;
	}

	// Token: 0x06000353 RID: 851 RVA: 0x00014120 File Offset: 0x00013120
	public uint b()
	{
		uint num = (uint)(this.b >> (int)this.c);
		this.b = (ushort)((uint)this.b - num);
		return (uint)((ulong)num + (ulong)((num == 0U) ? 1L : 0L));
	}

	// Token: 0x06000354 RID: 852 RVA: 0x0001415C File Offset: 0x0001315C
	public void a()
	{
		if (this.c < 7 && (this.d -= 1) == 0)
		{
			this.b += this.b;
			int num = 3;
			byte b;
			this.c = (b = this.c) + 1;
			this.d = num << (int)(b & 31);
		}
	}

	// Token: 0x040002A5 RID: 677
	private const byte a = 7;

	// Token: 0x040002A6 RID: 678
	public ushort b;

	// Token: 0x040002A7 RID: 679
	public byte c;

	// Token: 0x040002A8 RID: 680
	public byte d;
}
