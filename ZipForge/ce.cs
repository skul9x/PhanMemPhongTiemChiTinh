using System;
using System.IO;
using System.Security.Cryptography;
using ComponentAce.Encryption;

// Token: 0x02000038 RID: 56
internal class ce : bb
{
	// Token: 0x060001F9 RID: 505 RVA: 0x0000C01E File Offset: 0x0000B01E
	public ce(int A_0, ushort A_1, ushort A_2)
	{
		this.e = (ushort)(A_0 / 8);
		this.l = A_1;
		this.m = A_2;
	}

	// Token: 0x060001FA RID: 506 RVA: 0x0000C03E File Offset: 0x0000B03E
	public static ce a(bu A_0)
	{
		return new ce(A_0.f() / 8, A_0.e(), A_0.g());
	}

	// Token: 0x060001FB RID: 507 RVA: 0x0000C05C File Offset: 0x0000B05C
	public override void a(string A_0)
	{
		this.i = A_0;
		if (base.l() == au.b && this.j != null)
		{
			this.b = new x(this.i, this.j, 1000);
		}
		else
		{
			this.b = new x(this.i, (int)(this.e / 2), 1000);
			this.j = this.b.d();
		}
		this.i();
	}

	// Token: 0x060001FC RID: 508 RVA: 0x0000C0D4 File Offset: 0x0000B0D4
	private void i()
	{
		this.b = new x(this.i, this.j, 1000);
		this.g = this.b.b((int)this.e);
		this.f = this.b.b((int)this.e);
		this.c = new HMACSHA1(this.f);
		this.d = new r(this.g);
		this.d.a(CipherBlockMode.CTR);
		this.h = this.b.b(2);
	}

	// Token: 0x060001FD RID: 509 RVA: 0x0000C16C File Offset: 0x0000B16C
	public override bool a(string A_0, z A_1)
	{
		x x = new x(A_0, this.j, 1000);
		x.b((int)this.e);
		x.b((int)this.e);
		byte[] array = x.b(2);
		return this.h[0] == array[0] && this.h[0] == array[0];
	}

	// Token: 0x060001FE RID: 510 RVA: 0x0000C1CC File Offset: 0x0000B1CC
	public override bool a(z A_0, uint A_1)
	{
		if (base.l() != au.b)
		{
			throw new Exception("The directory item corruption test is only possible in the decryption mode");
		}
		if (this.l == 1)
		{
			return A_1 != A_0.al();
		}
		this.c.TransformFinalBlock(new byte[0], 0, 0);
		for (int i = 0; i < 10; i++)
		{
			if (this.c.Hash[i] != this.k[i])
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060001FF RID: 511 RVA: 0x0000C23E File Offset: 0x0000B23E
	public override byte[] c()
	{
		return (byte[])this.g.Clone();
	}

	// Token: 0x06000200 RID: 512 RVA: 0x0000C250 File Offset: 0x0000B250
	public override string h()
	{
		return this.i;
	}

	// Token: 0x06000201 RID: 513 RVA: 0x0000C258 File Offset: 0x0000B258
	public override void a(au A_0, z A_1)
	{
		base.a(A_0, A_1);
	}

	// Token: 0x06000202 RID: 514 RVA: 0x0000C262 File Offset: 0x0000B262
	public override void a()
	{
		this.i = null;
		this.e = 0;
		this.g = null;
		this.f = null;
		this.b = null;
		this.h = null;
		this.j = null;
		this.d = null;
	}

	// Token: 0x06000203 RID: 515 RVA: 0x0000C29C File Offset: 0x0000B29C
	public override int a(byte[] A_0, int A_1, int A_2, byte[] A_3, int A_4)
	{
		byte[] array = new byte[A_2];
		Array.Copy(A_0, A_1, array, 0, A_2);
		this.d.b(array, array, A_2);
		Array.Copy(array, 0, A_3, A_4, A_2);
		this.c.TransformBlock(array, 0, A_2, A_3, A_4);
		return A_2;
	}

	// Token: 0x06000204 RID: 516 RVA: 0x0000C2E8 File Offset: 0x0000B2E8
	public override int b(byte[] A_0, int A_1, int A_2, byte[] A_3, int A_4)
	{
		this.c.TransformBlock(A_0, A_1, A_2, A_3, A_4);
		byte[] array = new byte[A_2];
		Array.Copy(A_3, A_4, array, 0, A_2);
		this.d.a(array, array, A_2);
		Array.Copy(array, 0, A_3, A_4, A_2);
		return A_2;
	}

	// Token: 0x06000205 RID: 517 RVA: 0x0000C338 File Offset: 0x0000B338
	public override bp g()
	{
		byte a_ = 0;
		ushort num = this.e;
		if (num != 16)
		{
			if (num != 24)
			{
				if (num == 32)
				{
					a_ = 3;
				}
			}
			else
			{
				a_ = 2;
			}
		}
		else
		{
			a_ = 1;
		}
		return new bu(this.l, a_, this.m);
	}

	// Token: 0x06000206 RID: 518 RVA: 0x0000C37C File Offset: 0x0000B37C
	public override byte[] d()
	{
		if (this.j == null || this.h == null)
		{
			throw new Exception("The encryption key hasn'newDirItem been generated yet");
		}
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(this.j);
		binaryWriter.Write(this.h);
		return memoryStream.ToArray();
	}

	// Token: 0x06000207 RID: 519 RVA: 0x0000C3D0 File Offset: 0x0000B3D0
	public override void b(Stream A_0, long A_1)
	{
		int count = (int)(this.e / 2);
		A_0.Position = A_1;
		BinaryReader binaryReader = new BinaryReader(A_0);
		this.j = binaryReader.ReadBytes(count);
		this.i();
		this.h = binaryReader.ReadBytes(2);
	}

	// Token: 0x06000208 RID: 520 RVA: 0x0000C414 File Offset: 0x0000B414
	public override int b()
	{
		return (int)(this.e / 2 + 2);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x0000C420 File Offset: 0x0000B420
	public override byte[] e()
	{
		if (this.l != 1)
		{
			this.c.TransformFinalBlock(new byte[0], 0, 0);
			this.k = new byte[10];
			Array.Copy(this.c.Hash, 0, this.k, 0, 10);
			return (byte[])this.k.Clone();
		}
		return new byte[0];
	}

	// Token: 0x0600020A RID: 522 RVA: 0x0000C488 File Offset: 0x0000B488
	public override void a(Stream A_0, long A_1)
	{
		if (this.l != 1)
		{
			A_0.Position = A_1;
			BinaryReader binaryReader = new BinaryReader(A_0);
			this.k = binaryReader.ReadBytes(10);
		}
	}

	// Token: 0x0600020B RID: 523 RVA: 0x0000C4BA File Offset: 0x0000B4BA
	public override int f()
	{
		if (this.l != 1)
		{
			return 10;
		}
		return 0;
	}

	// Token: 0x04000180 RID: 384
	public new const int a = 10;

	// Token: 0x04000181 RID: 385
	private new x b;

	// Token: 0x04000182 RID: 386
	private new HMACSHA1 c;

	// Token: 0x04000183 RID: 387
	private new r d;

	// Token: 0x04000184 RID: 388
	private new ushort e;

	// Token: 0x04000185 RID: 389
	private new byte[] f;

	// Token: 0x04000186 RID: 390
	private new byte[] g;

	// Token: 0x04000187 RID: 391
	private new byte[] h;

	// Token: 0x04000188 RID: 392
	private string i;

	// Token: 0x04000189 RID: 393
	private byte[] j;

	// Token: 0x0400018A RID: 394
	private byte[] k;

	// Token: 0x0400018B RID: 395
	private ushort l;

	// Token: 0x0400018C RID: 396
	private ushort m;
}
