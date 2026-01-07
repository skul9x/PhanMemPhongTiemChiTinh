using System;
using System.Collections;
using ComponentAce.Encryption;

// Token: 0x02000053 RID: 83
internal class g : TProtection
{
	// Token: 0x0600031F RID: 799 RVA: 0x00011F17 File Offset: 0x00010F17
	protected byte[] e()
	{
		return this.h;
	}

	// Token: 0x06000320 RID: 800 RVA: 0x00011F1F File Offset: 0x00010F1F
	protected byte[] c()
	{
		return this.e;
	}

	// Token: 0x06000321 RID: 801 RVA: 0x00011F27 File Offset: 0x00010F27
	protected int i()
	{
		return this.d;
	}

	// Token: 0x06000322 RID: 802 RVA: 0x00011F2F File Offset: 0x00010F2F
	public CipherBlockMode g()
	{
		return this.a;
	}

	// Token: 0x06000323 RID: 803 RVA: 0x00011F37 File Offset: 0x00010F37
	public void a(CipherBlockMode A_0)
	{
		this.a = A_0;
	}

	// Token: 0x06000324 RID: 804 RVA: 0x00011F40 File Offset: 0x00010F40
	public int h()
	{
		return this.b;
	}

	// Token: 0x06000325 RID: 805 RVA: 0x00011F48 File Offset: 0x00010F48
	public int d()
	{
		return this.c;
	}

	// Token: 0x06000326 RID: 806 RVA: 0x00011F50 File Offset: 0x00010F50
	public bool j()
	{
		return this.i;
	}

	// Token: 0x06000327 RID: 807 RVA: 0x00011F58 File Offset: 0x00010F58
	public void a(bool A_0)
	{
		this.i = A_0;
	}

	// Token: 0x06000328 RID: 808 RVA: 0x00011F61 File Offset: 0x00010F61
	public byte[] m()
	{
		return this.f;
	}

	// Token: 0x06000329 RID: 809 RVA: 0x00011F69 File Offset: 0x00010F69
	public byte[] n()
	{
		return this.g;
	}

	// Token: 0x0600032A RID: 810 RVA: 0x00011F71 File Offset: 0x00010F71
	protected void a(int A_0)
	{
		this.i = false;
		this.f();
	}

	// Token: 0x0600032B RID: 811 RVA: 0x00011F80 File Offset: 0x00010F80
	protected virtual void b(byte[] A_0)
	{
		if (A_0 == null)
		{
			this.a(this.m(), 0);
		}
		else
		{
			A_0.CopyTo(this.m(), 0);
		}
		this.m().CopyTo(this.n(), 0);
		this.a(true);
	}

	// Token: 0x0600032C RID: 812 RVA: 0x00011FBA File Offset: 0x00010FBA
	public virtual void a(ref int A_0, ref int A_1, ref int A_2)
	{
		A_0 = 0;
		A_1 = 0;
		A_2 = 0;
	}

	// Token: 0x0600032D RID: 813 RVA: 0x00011FC5 File Offset: 0x00010FC5
	public virtual byte[] b()
	{
		return DecUtil.GetTestVector();
	}

	// Token: 0x0600032E RID: 814 RVA: 0x00011FCC File Offset: 0x00010FCC
	protected virtual void a(byte[] A_0, int A_1)
	{
	}

	// Token: 0x0600032F RID: 815 RVA: 0x00011FCE File Offset: 0x00010FCE
	protected virtual void b(byte[] A_0, int A_1)
	{
	}

	// Token: 0x06000330 RID: 816 RVA: 0x00011FD0 File Offset: 0x00010FD0
	public g(byte[] A_0)
	{
		this.a(ref this.c, ref this.b, ref this.d);
		this.f = new byte[this.c];
		this.g = new byte[this.c];
		this.e = new byte[this.c];
		this.h = new byte[this.d];
		this.f();
		if (A_0 != null)
		{
			this.a(A_0, null);
		}
		this.k = new byte[this.c];
		this.l = new byte[this.c];
		this.j = this.c;
	}

	// Token: 0x06000331 RID: 817 RVA: 0x00012080 File Offset: 0x00011080
	protected virtual void k()
	{
		try
		{
			this.f();
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x06000332 RID: 818 RVA: 0x000120AC File Offset: 0x000110AC
	public int l()
	{
		int result = 0;
		int num = 0;
		this.a(ref num, ref result, ref num);
		return result;
	}

	// Token: 0x06000333 RID: 819 RVA: 0x000120CA File Offset: 0x000110CA
	public static bool a()
	{
		return true;
	}

	// Token: 0x06000334 RID: 820 RVA: 0x000120CD File Offset: 0x000110CD
	public virtual void a(byte[] A_0, int A_1, byte[] A_2)
	{
	}

	// Token: 0x06000335 RID: 821 RVA: 0x000120D0 File Offset: 0x000110D0
	public void a(byte[] A_0, byte[] A_1)
	{
		int num = A_0.Length;
		if (num > this.b)
		{
			num = this.b;
		}
		this.a(A_0, num, A_1);
		this.b(A_0, A_0, A_0.Length);
		this.o();
		this.i = true;
	}

	// Token: 0x06000336 RID: 822 RVA: 0x00012112 File Offset: 0x00011112
	public virtual void o()
	{
		this.g.CopyTo(this.e, 0);
		this.f.CopyTo(this.g, 0);
	}

	// Token: 0x06000337 RID: 823 RVA: 0x00012138 File Offset: 0x00011138
	public virtual void f()
	{
		this.i = false;
		for (int i = 0; i < this.c; i++)
		{
			this.f[i] = byte.MaxValue;
		}
		for (int j = 0; j < this.c; j++)
		{
			this.g[j] = byte.MaxValue;
		}
	}

	// Token: 0x06000338 RID: 824 RVA: 0x00012188 File Offset: 0x00011188
	public void b(byte[] A_0, byte[] A_1, int A_2)
	{
		int num = 0;
		int num2 = 0;
		byte[] array = new byte[this.c];
		if (!this.j())
		{
			throw new NotImplementedException();
		}
		switch (this.a)
		{
		case CipherBlockMode.CTS:
			while (A_2 >= this.c)
			{
				DecUtil.XORBuffers(A_0, num, this.g, 0, this.c, A_1, num2);
				this.a(A_1, num2);
				DecUtil.XORBuffers(A_1, num2, this.g, 0, this.c, this.g, 0);
				num += this.c;
				num2 += this.c;
				A_2 -= this.c;
			}
			if (A_2 > 0)
			{
				this.g.CopyTo(this.e, 0);
				this.a(this.e, 0);
				DecUtil.XORBuffers(A_0, num, this.e, 0, A_2, A_1, num2);
				DecUtil.XORBuffers(this.e, 0, this.g, 0, this.c, this.g, 0);
				return;
			}
			break;
		case CipherBlockMode.CTR:
			A_0.CopyTo(A_1, num);
			for (int i = 0; i < A_2; i++)
			{
				if (this.j == this.c)
				{
					for (int j = 0; j < 8; j++)
					{
						if (this.l[j] < 255)
						{
							this.l[j] = this.l[j] + 1;
							break;
						}
						this.l[j] = 0;
					}
					this.l.CopyTo(this.k, 0);
					this.a(this.k, 0);
					this.j = 0;
				}
				int num3 = this.j;
				this.j++;
				A_1[i] ^= this.k[num3];
			}
			break;
		case CipherBlockMode.CBC:
		case CipherBlockMode.CFB:
		case CipherBlockMode.OFB:
		case CipherBlockMode.CTSMAC:
		case CipherBlockMode.CBCMAC:
		case CipherBlockMode.CFBMAC:
			break;
		case CipherBlockMode.ECB:
			if (A_0 != A_1)
			{
				A_0.CopyTo(A_1, num);
			}
			while (A_2 >= this.c)
			{
				Array.Copy(A_1, num, array, 0, this.c);
				this.a(array, 0);
				Array.Copy(array, 0, A_1, num, this.c);
				num += this.c;
				A_2 -= this.c;
			}
			if (A_2 > 0)
			{
				array = new byte[this.c().Length];
				A_1.CopyTo(array, num);
				this.a(array, 0);
				Array.Copy(array, 0, A_1, num, A_2);
				return;
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x06000339 RID: 825 RVA: 0x000123D4 File Offset: 0x000113D4
	public void a(byte[] A_0, byte[] A_1, int A_2)
	{
		int num = 0;
		byte[] array = new byte[this.c().Length];
		byte[] array2 = new byte[this.c().Length];
		int num2 = this.c().Length;
		if (!this.j())
		{
			throw new Exception("not initialized");
		}
		switch (this.a)
		{
		case CipherBlockMode.CTS:
			A_0.CopyTo(A_1, 0);
			this.g.CopyTo(array, 0);
			this.c().CopyTo(array2, 0);
			while (A_2 >= this.c)
			{
				DecUtil.XORBuffers(A_1, num, array, 0, this.c, this.e, 0);
				this.b(A_1, num);
				DecUtil.XORBuffers(A_1, num, array, 0, this.c, A_1, num);
				array.CopyTo(array2, 0);
				this.e.CopyTo(array, 0);
				num += this.c;
				A_2 -= this.c;
			}
			array.CopyTo(this.g, 0);
			if (A_2 > 0)
			{
				this.g.CopyTo(this.e, 0);
				this.a(this.e, 0);
				DecUtil.XORBuffers(this.e, 0, A_1, num, A_2, A_1, num);
				DecUtil.XORBuffers(this.e, 0, this.g, 0, this.c, this.g, 0);
				return;
			}
			break;
		case CipherBlockMode.CTR:
			A_0.CopyTo(A_1, num);
			for (int i = 0; i < A_2; i++)
			{
				if (this.j == this.c)
				{
					for (int j = 0; j < 8; j++)
					{
						if (this.l[j] < 255)
						{
							this.l[j] = this.l[j] + 1;
							break;
						}
						this.l[j] = 0;
					}
					this.l.CopyTo(this.k, 0);
					this.a(this.k, 0);
					this.j = 0;
				}
				int num3 = this.j;
				this.j++;
				A_1[i] ^= this.k[num3];
			}
			return;
		case CipherBlockMode.CBC:
		case CipherBlockMode.CFB:
		case CipherBlockMode.OFB:
			break;
		case CipherBlockMode.ECB:
			if (A_0 != A_1)
			{
				A_0.CopyTo(A_1, num);
			}
			while (A_2 >= this.c)
			{
				Array.Copy(A_1, num, array, 0, this.c);
				this.b(array, 0);
				Array.Copy(array, 0, A_1, num, this.c);
				num += this.c;
				A_2 -= this.c;
			}
			if (A_2 > 0)
			{
				array = new byte[this.c().Length];
				A_1.CopyTo(array, num);
				this.b(array, 0);
				Array.Copy(array, 0, A_1, num, A_2);
				return;
			}
			break;
		case CipherBlockMode.CTSMAC:
		case CipherBlockMode.CBCMAC:
		case CipherBlockMode.CFBMAC:
			this.b(A_0, A_1, A_2);
			break;
		default:
			return;
		}
	}

	// Token: 0x0600033A RID: 826 RVA: 0x00012678 File Offset: 0x00011678
	protected virtual void b(TPAction A_0)
	{
	}

	// Token: 0x0600033B RID: 827 RVA: 0x0001267A File Offset: 0x0001167A
	protected virtual void a(TPAction A_0)
	{
	}

	// Token: 0x0600033C RID: 828 RVA: 0x0001267C File Offset: 0x0001167C
	protected virtual void a(byte[] A_0, int A_1, TPAction A_2)
	{
		if (A_2 == TPAction.paDecode)
		{
			if (new ArrayList(base.Actions).Contains(A_2))
			{
				this.a(A_0, A_0, A_1);
			}
			base.CodeBuf(A_0, A_1, A_2);
			return;
		}
		base.CodeBuf(A_0, A_1, A_2);
		if (new ArrayList(base.Actions).Contains(A_2))
		{
			this.b(A_0, A_0, A_1);
		}
	}

	// Token: 0x0400027F RID: 639
	private CipherBlockMode a;

	// Token: 0x04000280 RID: 640
	private int b;

	// Token: 0x04000281 RID: 641
	private int c;

	// Token: 0x04000282 RID: 642
	private int d;

	// Token: 0x04000283 RID: 643
	private byte[] e;

	// Token: 0x04000284 RID: 644
	private byte[] f;

	// Token: 0x04000285 RID: 645
	private byte[] g;

	// Token: 0x04000286 RID: 646
	private byte[] h;

	// Token: 0x04000287 RID: 647
	private bool i;

	// Token: 0x04000288 RID: 648
	private int j;

	// Token: 0x04000289 RID: 649
	private byte[] k;

	// Token: 0x0400028A RID: 650
	private byte[] l;
}
