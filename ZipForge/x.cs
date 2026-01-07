using System;
using System.Security.Cryptography;
using System.Text;

// Token: 0x02000033 RID: 51
internal class x
{
	// Token: 0x060001BD RID: 445 RVA: 0x0000B740 File Offset: 0x0000A740
	public x(string A_0, int A_1, int A_2)
	{
		if (A_1 < 0)
		{
			throw new ArgumentOutOfRangeException("saltSize");
		}
		this.i = new RNGCryptoServiceProvider();
		byte[] array = new byte[A_1];
		this.i.GetBytes(array);
		this.a(array);
		this.a(A_2);
		this.b = new HMACSHA1(new UTF8Encoding(false).GetBytes(A_0));
		this.a();
	}

	// Token: 0x060001BE RID: 446 RVA: 0x0000B7AB File Offset: 0x0000A7AB
	public x(string A_0, byte[] A_1, int A_2)
	{
		this.a(A_1);
		this.a(A_2);
		this.b = new HMACSHA1(new UTF8Encoding(false).GetBytes(A_0));
		this.a();
	}

	// Token: 0x060001BF RID: 447 RVA: 0x0000B7E0 File Offset: 0x0000A7E0
	private byte[] a(uint A_0)
	{
		byte[] bytes = BitConverter.GetBytes(A_0);
		byte[] result = new byte[]
		{
			bytes[3],
			bytes[2],
			bytes[1],
			bytes[0]
		};
		if (!BitConverter.IsLittleEndian)
		{
			return bytes;
		}
		return result;
	}

	// Token: 0x060001C0 RID: 448 RVA: 0x0000B820 File Offset: 0x0000A820
	public byte[] b(int A_0)
	{
		if (A_0 <= 0)
		{
			throw new ArgumentOutOfRangeException("cb");
		}
		byte[] array = new byte[A_0];
		int i = 0;
		int num = this.g - this.h;
		if (num > 0)
		{
			if (A_0 < num)
			{
				Buffer.BlockCopy(this.f, this.h, array, 0, A_0);
				this.h += A_0;
				return array;
			}
			Buffer.BlockCopy(this.f, this.h, array, 0, num);
			this.h = (this.g = 0);
			i += num;
		}
		while (i < A_0)
		{
			byte[] array2 = this.a(this.e);
			this.b.TransformBlock(this.d, 0, this.d.Length, this.d, 0);
			this.b.TransformFinalBlock(array2, 0, array2.Length);
			byte[] array3 = this.b.Hash;
			this.b.Initialize();
			byte[] array4 = array3;
			for (int j = 2; j <= this.c; j++)
			{
				array3 = this.b.ComputeHash(array3);
				for (int k = 0; k < 20; k++)
				{
					array4[k] ^= array3[k];
				}
			}
			this.e += 1U;
			byte[] src = array4;
			int num2 = A_0 - i;
			if (num2 <= 20)
			{
				Buffer.BlockCopy(src, 0, array, i, num2);
				i += num2;
				Buffer.BlockCopy(src, num2, this.f, this.h, 20 - num2);
				this.g += 20 - num2;
				return array;
			}
			Buffer.BlockCopy(src, 0, array, i, 20);
			i += 20;
		}
		return array;
	}

	// Token: 0x060001C1 RID: 449 RVA: 0x0000B9CC File Offset: 0x0000A9CC
	private void a()
	{
		if (this.f != null)
		{
			Array.Clear(this.f, 0, this.f.Length);
		}
		this.f = new byte[20];
		this.e = 1U;
		this.h = (this.g = 0);
	}

	// Token: 0x060001C2 RID: 450 RVA: 0x0000BA19 File Offset: 0x0000AA19
	public void c()
	{
		this.a();
	}

	// Token: 0x060001C3 RID: 451 RVA: 0x0000BA21 File Offset: 0x0000AA21
	public int b()
	{
		return this.c;
	}

	// Token: 0x060001C4 RID: 452 RVA: 0x0000BA29 File Offset: 0x0000AA29
	public void a(int A_0)
	{
		if (A_0 <= 0)
		{
			throw new ArgumentOutOfRangeException("value");
		}
		this.c = A_0;
		this.a();
	}

	// Token: 0x060001C5 RID: 453 RVA: 0x0000BA47 File Offset: 0x0000AA47
	public byte[] d()
	{
		return (byte[])this.d.Clone();
	}

	// Token: 0x060001C6 RID: 454 RVA: 0x0000BA59 File Offset: 0x0000AA59
	public void a(byte[] A_0)
	{
		if (A_0 == null)
		{
			throw new ArgumentNullException("value");
		}
		this.d = (byte[])A_0.Clone();
		this.a();
	}

	// Token: 0x04000170 RID: 368
	private const int a = 20;

	// Token: 0x04000171 RID: 369
	private HMACSHA1 b;

	// Token: 0x04000172 RID: 370
	private int c;

	// Token: 0x04000173 RID: 371
	private byte[] d;

	// Token: 0x04000174 RID: 372
	private uint e;

	// Token: 0x04000175 RID: 373
	private byte[] f;

	// Token: 0x04000176 RID: 374
	private int g;

	// Token: 0x04000177 RID: 375
	private int h;

	// Token: 0x04000178 RID: 376
	private RNGCryptoServiceProvider i;
}
