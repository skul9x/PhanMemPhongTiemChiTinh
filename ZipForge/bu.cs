using System;
using System.IO;

// Token: 0x02000048 RID: 72
internal class bu : bp
{
	// Token: 0x060002BD RID: 701 RVA: 0x0001088F File Offset: 0x0000F88F
	public bu() : this(0, 0, 0)
	{
	}

	// Token: 0x060002BE RID: 702 RVA: 0x0001089C File Offset: 0x0000F89C
	public bu(ushort A_0, byte A_1, ushort A_2)
	{
		this.e = new byte[]
		{
			65,
			69
		};
		this.a = 39169;
		this.c = A_1;
		switch (A_1)
		{
		case 1:
			this.b = 128;
			break;
		case 2:
			this.b = 192;
			break;
		case 3:
			this.b = 256;
			break;
		}
		this.a = A_0;
		this.d = A_2;
		this.b();
	}

	// Token: 0x060002BF RID: 703 RVA: 0x0001092C File Offset: 0x0000F92C
	public new static bu a(Stream A_0, long A_1, z A_2)
	{
		A_0.Seek(A_1, SeekOrigin.Current);
		BinaryReader binaryReader = new BinaryReader(A_0);
		binaryReader.ReadUInt16();
		binaryReader.ReadUInt16();
		ushort a_ = binaryReader.ReadUInt16();
		binaryReader.ReadUInt16();
		byte a_2 = binaryReader.ReadByte();
		ushort a_3 = binaryReader.ReadUInt16();
		A_2.g(99);
		return new bu(a_, a_2, a_3);
	}

	// Token: 0x060002C0 RID: 704 RVA: 0x00010984 File Offset: 0x0000F984
	public override object a()
	{
		return new bu(this.a, this.c, this.d)
		{
			d = this.d
		};
	}

	// Token: 0x060002C1 RID: 705 RVA: 0x000109B6 File Offset: 0x0000F9B6
	public ushort e()
	{
		return this.a;
	}

	// Token: 0x060002C2 RID: 706 RVA: 0x000109BE File Offset: 0x0000F9BE
	public new void b(ushort A_0)
	{
		this.a = A_0;
		this.b();
	}

	// Token: 0x060002C3 RID: 707 RVA: 0x000109CD File Offset: 0x0000F9CD
	public int f()
	{
		return this.b;
	}

	// Token: 0x060002C4 RID: 708 RVA: 0x000109D8 File Offset: 0x0000F9D8
	public new void a(int A_0)
	{
		this.b = A_0;
		int num = this.b;
		if (num != 128)
		{
			if (num != 192)
			{
				if (num == 256)
				{
					this.c = 3;
				}
			}
			else
			{
				this.c = 2;
			}
		}
		else
		{
			this.c = 1;
		}
		this.b();
	}

	// Token: 0x060002C5 RID: 709 RVA: 0x00010A2C File Offset: 0x0000FA2C
	public ushort g()
	{
		return this.d;
	}

	// Token: 0x060002C6 RID: 710 RVA: 0x00010A34 File Offset: 0x0000FA34
	public new void a(ushort A_0)
	{
		this.d = A_0;
		this.b();
	}

	// Token: 0x060002C7 RID: 711 RVA: 0x00010A43 File Offset: 0x0000FA43
	private new ushort d()
	{
		return 7;
	}

	// Token: 0x060002C8 RID: 712 RVA: 0x00010A48 File Offset: 0x0000FA48
	private new byte[] c()
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(this.a);
		binaryWriter.Write(this.e);
		binaryWriter.Write(this.c);
		binaryWriter.Write(this.d);
		return memoryStream.ToArray();
	}

	// Token: 0x060002C9 RID: 713 RVA: 0x00010A98 File Offset: 0x0000FA98
	private new void b()
	{
		this.b = this.d();
		this.c = this.c();
	}

	// Token: 0x04000217 RID: 535
	private new ushort a;

	// Token: 0x04000218 RID: 536
	private new int b;

	// Token: 0x04000219 RID: 537
	private new byte c;

	// Token: 0x0400021A RID: 538
	private new ushort d;

	// Token: 0x0400021B RID: 539
	private byte[] e;
}
