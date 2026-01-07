using System;
using System.IO;

// Token: 0x02000045 RID: 69
internal class bp : ICloneable
{
	// Token: 0x06000292 RID: 658 RVA: 0x00010262 File Offset: 0x0000F262
	public bp()
	{
		this.d = -1;
	}

	// Token: 0x06000293 RID: 659 RVA: 0x00010271 File Offset: 0x0000F271
	public bp(ushort A_0, ushort A_1, byte[] A_2)
	{
		if (A_2.Length != (int)A_1)
		{
			throw new ArgumentException("The actual size of data and the dataSize parameter are different");
		}
		this.a = A_0;
		this.b = A_1;
		this.c = (byte[])A_2.Clone();
		this.d = -1;
	}

	// Token: 0x06000294 RID: 660 RVA: 0x000102B0 File Offset: 0x0000F2B0
	public static bp a(Stream A_0, long A_1, z A_2)
	{
		A_0.Seek(A_1, SeekOrigin.Current);
		BinaryReader binaryReader = new BinaryReader(A_0);
		ushort a_ = binaryReader.ReadUInt16();
		ushort num = binaryReader.ReadUInt16();
		byte[] a_2 = binaryReader.ReadBytes((int)num);
		return new bp(a_, num, a_2);
	}

	// Token: 0x06000295 RID: 661 RVA: 0x000102EB File Offset: 0x0000F2EB
	public void b(int A_0)
	{
		this.d = A_0;
	}

	// Token: 0x06000296 RID: 662 RVA: 0x000102F4 File Offset: 0x0000F2F4
	public virtual void j()
	{
		this.d = -1;
	}

	// Token: 0x06000297 RID: 663 RVA: 0x00010300 File Offset: 0x0000F300
	public virtual byte[] c(bj A_0)
	{
		byte[] array = new byte[this.g(A_0)];
		BinaryWriter binaryWriter = new BinaryWriter(new MemoryStream(array));
		binaryWriter.Write(this.a);
		binaryWriter.Write(this.b);
		if (this.c != null)
		{
			binaryWriter.Write(this.c);
		}
		if (A_0 == bj.a)
		{
			this.d = -1;
		}
		return array;
	}

	// Token: 0x06000298 RID: 664 RVA: 0x00010360 File Offset: 0x0000F360
	public virtual void a(Stream A_0, long A_1, bj A_2)
	{
		A_0.Position = A_1;
		BinaryWriter binaryWriter = new BinaryWriter(A_0);
		binaryWriter.Write(this.a);
		binaryWriter.Write(this.b);
		if (this.c != null)
		{
			binaryWriter.Write(this.c);
		}
		if (A_2 == bj.a)
		{
			this.d = -1;
		}
	}

	// Token: 0x06000299 RID: 665 RVA: 0x000103B1 File Offset: 0x0000F3B1
	public virtual int b(bj A_0)
	{
		if (A_0 == bj.a && this.d >= 0)
		{
			return this.d;
		}
		return this.g(A_0);
	}

	// Token: 0x0600029A RID: 666 RVA: 0x000103CD File Offset: 0x0000F3CD
	internal int g(bj A_0)
	{
		if (this.c != null)
		{
			return (int)(4 + this.b);
		}
		return 4;
	}

	// Token: 0x0600029B RID: 667 RVA: 0x000103E1 File Offset: 0x0000F3E1
	public virtual ushort i()
	{
		return this.a;
	}

	// Token: 0x0600029C RID: 668 RVA: 0x000103E9 File Offset: 0x0000F3E9
	public virtual ushort a(bj A_0)
	{
		return this.b;
	}

	// Token: 0x0600029D RID: 669 RVA: 0x000103F1 File Offset: 0x0000F3F1
	public virtual byte[] d(bj A_0)
	{
		return this.c;
	}

	// Token: 0x0600029E RID: 670 RVA: 0x000103FC File Offset: 0x0000F3FC
	public virtual object a()
	{
		return new bp(this.a, this.b, this.c)
		{
			d = this.d
		};
	}

	// Token: 0x0400020A RID: 522
	protected ushort a;

	// Token: 0x0400020B RID: 523
	protected ushort b;

	// Token: 0x0400020C RID: 524
	protected byte[] c;

	// Token: 0x0400020D RID: 525
	protected int d;
}
