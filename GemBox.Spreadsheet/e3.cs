using System;
using System.IO;

// Token: 0x02000023 RID: 35
internal class e3
{
	// Token: 0x06000179 RID: 377 RVA: 0x0000C265 File Offset: 0x0000B265
	private e3()
	{
	}

	// Token: 0x0600017A RID: 378 RVA: 0x0000C290 File Offset: 0x0000B290
	public static e3 a(string A_0)
	{
		e3 e = new e3();
		if (A_0 == null)
		{
			throw new a9("This entry requires a password.");
		}
		e.b(A_0);
		return e;
	}

	// Token: 0x0600017B RID: 379 RVA: 0x0000C2BC File Offset: 0x0000B2BC
	public static e3 a(string A_0, p A_1)
	{
		Stream aq = A_1.aq;
		A_1.ap = new byte[12];
		byte[] ap = A_1.ap;
		e3 e = new e3();
		if (A_0 == null)
		{
			throw new a9("This entry requires a password.");
		}
		e.b(A_0);
		p.a(aq, ap);
		byte[] array = e.a(ap, ap.Length);
		if (array[11] != (byte)(A_1.w >> 24 & 255))
		{
			if ((A_1.m & 8) != 8)
			{
				throw new a9("The password did not match.");
			}
			if (array[11] != (byte)(A_1.u >> 8 & 255))
			{
				throw new a9("The password did not match.");
			}
		}
		return e;
	}

	// Token: 0x0600017C RID: 380 RVA: 0x0000C360 File Offset: 0x0000B360
	private byte a()
	{
		ushort num = (ushort)(this.a[2] & 65535U) | 2;
		return (byte)(num * (num ^ 1) >> 8);
	}

	// Token: 0x0600017D RID: 381 RVA: 0x0000C388 File Offset: 0x0000B388
	public byte[] a(byte[] A_0, int A_1)
	{
		if (A_0 == null)
		{
			throw new ey("Cannot decrypt.", new ArgumentException("Bad length during Decryption: cipherText must be non-null.", "cipherText"));
		}
		if (A_1 > A_0.Length)
		{
			throw new ey("Cannot decrypt.", new ArgumentException("Bad length during Decryption: the length parameter must be smaller than or equal to the size of the destination array.", "length"));
		}
		byte[] array = new byte[A_1];
		for (int i = 0; i < A_1; i++)
		{
			byte b = A_0[i] ^ this.a();
			this.a(b);
			array[i] = b;
		}
		return array;
	}

	// Token: 0x0600017E RID: 382 RVA: 0x0000C400 File Offset: 0x0000B400
	public byte[] b(byte[] A_0, int A_1)
	{
		if (A_0 == null)
		{
			throw new ey("Cannot encrypt.", new ArgumentException("Bad length during Encryption: the plainText must be non-null.", "plaintext"));
		}
		if (A_1 > A_0.Length)
		{
			throw new ey("Cannot encrypt.", new ArgumentException("Bad length during Encryption: The length parameter must be smaller than or equal to the size of the destination array.", "length"));
		}
		byte[] array = new byte[A_1];
		for (int i = 0; i < A_1; i++)
		{
			byte a_ = A_0[i];
			array[i] = (A_0[i] ^ this.a());
			this.a(a_);
		}
		return array;
	}

	// Token: 0x0600017F RID: 383 RVA: 0x0000C478 File Offset: 0x0000B478
	public void b(string A_0)
	{
		byte[] array = ak.a(A_0);
		for (int i = 0; i < A_0.Length; i++)
		{
			this.a(array[i]);
		}
	}

	// Token: 0x06000180 RID: 384 RVA: 0x0000C4A8 File Offset: 0x0000B4A8
	private void a(byte A_0)
	{
		this.a[0] = (uint)this.b.a(this.a[0], A_0);
		this.a[1] = this.a[1] + (uint)((byte)this.a[0]);
		this.a[1] = this.a[1] * 134775813U + 1U;
		this.a[2] = (uint)this.b.a(this.a[2], (byte)(this.a[1] >> 24));
	}

	// Token: 0x040000FC RID: 252
	private uint[] a = new uint[]
	{
		305419896U,
		591751049U,
		878082192U
	};

	// Token: 0x040000FD RID: 253
	private c5 b = new c5();
}
