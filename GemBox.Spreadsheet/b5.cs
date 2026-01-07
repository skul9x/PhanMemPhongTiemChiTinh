using System;
using System.IO;

// Token: 0x020000B6 RID: 182
internal class b5
{
	// Token: 0x0600066D RID: 1645 RVA: 0x0002D364 File Offset: 0x0002C364
	public bu c()
	{
		return (bu)this.a;
	}

	// Token: 0x0600066E RID: 1646 RVA: 0x0002D36C File Offset: 0x0002C36C
	public void a(bu A_0)
	{
		this.a = (ushort)A_0;
	}

	// Token: 0x0600066F RID: 1647 RVA: 0x0002D376 File Offset: 0x0002C376
	public bool b()
	{
		return this.b;
	}

	// Token: 0x06000670 RID: 1648 RVA: 0x0002D37E File Offset: 0x0002C37E
	public void a(bool A_0)
	{
		this.b = A_0;
	}

	// Token: 0x06000671 RID: 1649 RVA: 0x0002D387 File Offset: 0x0002C387
	public bool e()
	{
		return this.c;
	}

	// Token: 0x06000672 RID: 1650 RVA: 0x0002D38F File Offset: 0x0002C38F
	public void b(bool A_0)
	{
		this.c = A_0;
	}

	// Token: 0x06000673 RID: 1651 RVA: 0x0002D398 File Offset: 0x0002C398
	public uint d()
	{
		return this.d;
	}

	// Token: 0x06000674 RID: 1652 RVA: 0x0002D3A0 File Offset: 0x0002C3A0
	public void a(uint A_0)
	{
		this.d = A_0;
	}

	// Token: 0x06000675 RID: 1653 RVA: 0x0002D3A9 File Offset: 0x0002C3A9
	public b5()
	{
	}

	// Token: 0x06000676 RID: 1654 RVA: 0x0002D3B4 File Offset: 0x0002C3B4
	public b5(BinaryReader A_0)
	{
		ushort num = A_0.ReadUInt16();
		this.a = (num & 16383);
		this.b = (num - 16384 == num);
		this.c = (num - 32768 == num);
		this.d = A_0.ReadUInt32();
	}

	// Token: 0x06000677 RID: 1655 RVA: 0x0002D408 File Offset: 0x0002C408
	public byte[] a()
	{
		byte[] array = new byte[6];
		ushort num = (ushort)this.c() & 16383;
		if (this.b())
		{
			num += 16384;
		}
		if (this.e())
		{
			num += 32768;
		}
		BitConverter.GetBytes(num).CopyTo(array, 0);
		BitConverter.GetBytes(this.d()).CopyTo(array, 2);
		return array;
	}

	// Token: 0x04000425 RID: 1061
	private ushort a;

	// Token: 0x04000426 RID: 1062
	private bool b;

	// Token: 0x04000427 RID: 1063
	private bool c;

	// Token: 0x04000428 RID: 1064
	private uint d;
}
