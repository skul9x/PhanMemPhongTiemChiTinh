using System;
using System.IO;
using System.Security.Cryptography;

// Token: 0x02000044 RID: 68
internal class az : Stream
{
	// Token: 0x06000268 RID: 616 RVA: 0x0001319C File Offset: 0x0001219C
	internal az(Stream A_0, ad A_1, long A_2, ef A_3) : this(A_0, A_1, A_3)
	{
		this.m = A_2;
	}

	// Token: 0x06000269 RID: 617 RVA: 0x000131B0 File Offset: 0x000121B0
	internal az(Stream A_0, ad A_1, ef A_2)
	{
		this.b = A_1;
		this.c = A_0;
		this.d = A_2;
		this.e = 1;
		if (this.b == null)
		{
			throw new a9("Supply a password to use AES encryption.");
		}
		int num = this.b.e().Length * 8;
		if (num != 256 && num != 128 && num != 192)
		{
			throw new Exception("Invalid key size");
		}
		this.h = new HMACSHA1(this.b.f());
		this.i = new RijndaelManaged();
		this.i.BlockSize = 128;
		this.i.KeySize = num;
		this.i.Mode = CipherMode.ECB;
		this.i.Padding = PaddingMode.None;
		byte[] rgbIV = new byte[16];
		this.j = this.i.CreateEncryptor(this.b.e(), rgbIV);
		if (this.d == ef.a)
		{
			this.o = new byte[16];
		}
	}

	// Token: 0x0600026A RID: 618 RVA: 0x000132D0 File Offset: 0x000122D0
	private int c(byte[] A_0, int A_1, int A_2)
	{
		if (this.f)
		{
			throw new Exception("The final block has already been transformed.");
		}
		int num = A_2 - A_1;
		int num2 = (num > 16) ? 16 : num;
		Array.Copy(BitConverter.GetBytes(this.e++), 0, this.k, 0, 4);
		if (num2 == A_2 - A_1)
		{
			if (this.g)
			{
				this.l = this.j.TransformFinalBlock(this.k, 0, 16);
				this.f = true;
			}
			else if (A_0 != this.o || num2 != 16)
			{
				Array.Copy(A_0, A_1, this.o, this.p, num2);
				this.p += num2;
				this.e--;
				return 0;
			}
		}
		if (!this.f)
		{
			this.j.TransformBlock(this.k, 0, 16, this.l, 0);
		}
		for (int i = 0; i < num2; i++)
		{
			A_0[A_1 + i] = (this.l[i] ^ A_0[A_1 + i]);
		}
		if (this.f)
		{
			this.h.TransformFinalBlock(A_0, A_1, num2);
		}
		else
		{
			this.h.TransformBlock(A_0, A_1, num2, null, 0);
		}
		return num2;
	}

	// Token: 0x0600026B RID: 619 RVA: 0x00013404 File Offset: 0x00012404
	private int b(byte[] A_0, int A_1, int A_2)
	{
		if (this.f)
		{
			throw new NotSupportedException();
		}
		int num = A_2 - A_1;
		int num2 = (num > 16) ? 16 : num;
		if (this.m > 0L && this.n + (long)A_2 == this.m && num2 == num)
		{
			this.g = true;
		}
		Array.Copy(BitConverter.GetBytes(this.e++), 0, this.k, 0, 4);
		if (this.g && num2 == A_2 - A_1)
		{
			this.h.TransformFinalBlock(A_0, A_1, num2);
			this.l = this.j.TransformFinalBlock(this.k, 0, 16);
			this.f = true;
		}
		else
		{
			this.h.TransformBlock(A_0, A_1, num2, null, 0);
			this.j.TransformBlock(this.k, 0, 16, this.l, 0);
		}
		for (int i = 0; i < num2; i++)
		{
			A_0[A_1 + i] = (this.l[i] ^ A_0[A_1 + i]);
		}
		return num2;
	}

	// Token: 0x0600026C RID: 620 RVA: 0x00013508 File Offset: 0x00012508
	private void a(byte[] A_0, int A_1, int A_2)
	{
		int num = A_1;
		while (num < A_0.Length && num < A_2 + A_1)
		{
			if (this.d == ef.a)
			{
				this.c(A_0, num, A_2 + A_1);
			}
			else
			{
				this.b(A_0, num, A_2 + A_1);
			}
			num += 16;
		}
	}

	// Token: 0x0600026D RID: 621 RVA: 0x0001354C File Offset: 0x0001254C
	public virtual int e(byte[] A_0, int A_1, int A_2)
	{
		if (this.d == ef.a)
		{
			throw new NotSupportedException();
		}
		if (A_0 == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (A_1 < 0 || A_2 < 0)
		{
			throw new ArgumentException("Invalid parameters");
		}
		if (A_0.Length < A_1 + A_2)
		{
			throw new ArgumentException("The buffer is too small");
		}
		int num = A_2;
		if (this.n >= this.m)
		{
			return 0;
		}
		long num2 = this.m - this.n;
		if (num2 < (long)A_2)
		{
			num = (int)num2;
		}
		int num3 = this.c.Read(A_0, A_1, num);
		this.a(A_0, A_1, num);
		this.n += (long)num3;
		return num3;
	}

	// Token: 0x0600026E RID: 622 RVA: 0x000135EC File Offset: 0x000125EC
	public byte[] f()
	{
		if (this.f)
		{
			byte[] array = new byte[10];
			Array.Copy(this.h.Hash, 0, array, 0, 10);
			return array;
		}
		if (this.n != 0L)
		{
			throw new Exception("The final hash has not been computed.");
		}
		return new byte[10];
	}

	// Token: 0x0600026F RID: 623 RVA: 0x00013640 File Offset: 0x00012640
	public virtual void d(byte[] A_0, int A_1, int A_2)
	{
		if (this.d == ef.b)
		{
			throw new NotSupportedException();
		}
		if (A_0 == null)
		{
			throw new ArgumentNullException("buffer");
		}
		if (A_1 < 0 || A_2 < 0)
		{
			throw new ArgumentException("Invalid parameters");
		}
		if (A_0.Length < A_1 + A_2)
		{
			throw new ArgumentException("The offset and count are too large");
		}
		if (A_2 == 0)
		{
			return;
		}
		if (this.p != 0)
		{
			if (A_2 + this.p <= 16)
			{
				Array.Copy(A_0, A_1, this.o, this.p, A_2);
				this.p += A_2;
				return;
			}
			int num = 16 - this.p;
			Array.Copy(A_0, A_1, this.o, this.p, num);
			this.p = 0;
			A_1 += num;
			A_2 -= num;
			this.c(this.o, 0, 16);
			this.c.Write(this.o, 0, 16);
			this.n += 16L;
		}
		this.a(A_0, A_1, A_2);
		this.c.Write(A_0, A_1, A_2 - this.p);
		this.n += (long)(A_2 - this.p);
	}

	// Token: 0x06000270 RID: 624 RVA: 0x00013768 File Offset: 0x00012768
	public virtual void d()
	{
		if (this.p != 0)
		{
			this.g = true;
			this.c(this.o, 0, this.p);
			this.c.Write(this.o, 0, this.p);
			this.n += (long)this.p;
		}
		this.c.Close();
	}

	// Token: 0x06000271 RID: 625 RVA: 0x000137CF File Offset: 0x000127CF
	public virtual bool h()
	{
		return this.d == ef.b;
	}

	// Token: 0x06000272 RID: 626 RVA: 0x000137DD File Offset: 0x000127DD
	public virtual bool c()
	{
		return false;
	}

	// Token: 0x06000273 RID: 627 RVA: 0x000137E0 File Offset: 0x000127E0
	public virtual bool b()
	{
		return this.d == ef.a;
	}

	// Token: 0x06000274 RID: 628 RVA: 0x000137EB File Offset: 0x000127EB
	public virtual void e()
	{
		this.c.Flush();
	}

	// Token: 0x06000275 RID: 629 RVA: 0x000137F8 File Offset: 0x000127F8
	public virtual long g()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06000276 RID: 630 RVA: 0x000137FF File Offset: 0x000127FF
	public virtual long a()
	{
		throw new NotImplementedException();
	}

	// Token: 0x06000277 RID: 631 RVA: 0x00013806 File Offset: 0x00012806
	public virtual void b(long A_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06000278 RID: 632 RVA: 0x0001380D File Offset: 0x0001280D
	public virtual long a(long A_0, SeekOrigin A_1)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06000279 RID: 633 RVA: 0x00013814 File Offset: 0x00012814
	public virtual void a(long A_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x040001C8 RID: 456
	private const int a = 16;

	// Token: 0x040001C9 RID: 457
	private ad b;

	// Token: 0x040001CA RID: 458
	private Stream c;

	// Token: 0x040001CB RID: 459
	private ef d;

	// Token: 0x040001CC RID: 460
	private int e;

	// Token: 0x040001CD RID: 461
	private bool f;

	// Token: 0x040001CE RID: 462
	private bool g;

	// Token: 0x040001CF RID: 463
	internal HMACSHA1 h;

	// Token: 0x040001D0 RID: 464
	internal RijndaelManaged i;

	// Token: 0x040001D1 RID: 465
	internal ICryptoTransform j;

	// Token: 0x040001D2 RID: 466
	private byte[] k = new byte[16];

	// Token: 0x040001D3 RID: 467
	private byte[] l = new byte[16];

	// Token: 0x040001D4 RID: 468
	private long m;

	// Token: 0x040001D5 RID: 469
	private long n;

	// Token: 0x040001D6 RID: 470
	private byte[] o;

	// Token: 0x040001D7 RID: 471
	private int p;
}
