using System;

// Token: 0x02000026 RID: 38
internal sealed class db
{
	// Token: 0x0600018D RID: 397 RVA: 0x0000C638 File Offset: 0x0000B638
	internal db()
	{
		this.bj = new short[db.ak * 2];
		this.bk = new short[122];
		this.bl = new short[78];
	}

	// Token: 0x0600018E RID: 398 RVA: 0x0000C6D4 File Offset: 0x0000B6D4
	private void c()
	{
		this.ax = 2 * this.at;
		this.az[this.a1 - 1] = 0;
		for (int i = 0; i < this.a1 - 1; i++)
		{
			this.az[i] = 0;
		}
		this.be = db.ag[(int)this.bf].b;
		this.bh = db.ag[(int)this.bf].a;
		this.bi = db.ag[(int)this.bf].c;
		this.bd = db.ag[(int)this.bf].d;
		this.a9 = 0;
		this.a5 = 0;
		this.bb = 0;
		this.a6 = (this.bc = 2);
		this.a8 = 0;
		this.a0 = 0;
	}

	// Token: 0x0600018F RID: 399 RVA: 0x0000C7AC File Offset: 0x0000B7AC
	private void b()
	{
		this.bm.w = this.bj;
		this.bm.y = global::i.j;
		this.bn.w = this.bk;
		this.bn.y = global::i.k;
		this.bo.w = this.bl;
		this.bo.y = global::i.l;
		this.b2 = 0;
		this.b3 = 0;
		this.b1 = 8;
		this.j();
	}

	// Token: 0x06000190 RID: 400 RVA: 0x0000C838 File Offset: 0x0000B838
	internal void j()
	{
		for (int i = 0; i < db.aj; i++)
		{
			this.bj[i * 2] = 0;
		}
		for (int j = 0; j < 30; j++)
		{
			this.bk[j * 2] = 0;
		}
		for (int k = 0; k < 19; k++)
		{
			this.bl[k * 2] = 0;
		}
		this.bj[512] = 1;
		this.by = (this.bz = 0);
		this.bw = (this.b0 = 0);
	}

	// Token: 0x06000191 RID: 401 RVA: 0x0000C8C0 File Offset: 0x0000B8C0
	internal void c(short[] A_0, int A_1)
	{
		int num = this.bq[A_1];
		for (int i = A_1 << 1; i <= this.br; i <<= 1)
		{
			if (i < this.br && db.a(A_0, this.bq[i + 1], this.bq[i], this.bt))
			{
				i++;
			}
			if (db.a(A_0, num, this.bq[i], this.bt))
			{
				break;
			}
			this.bq[A_1] = this.bq[i];
			A_1 = i;
		}
		this.bq[A_1] = num;
	}

	// Token: 0x06000192 RID: 402 RVA: 0x0000C94C File Offset: 0x0000B94C
	internal static bool a(short[] A_0, int A_1, int A_2, sbyte[] A_3)
	{
		short num = A_0[A_1 * 2];
		short num2 = A_0[A_2 * 2];
		return num < num2 || (num == num2 && A_3[A_1] <= A_3[A_2]);
	}

	// Token: 0x06000193 RID: 403 RVA: 0x0000C97C File Offset: 0x0000B97C
	internal void a(short[] A_0, int A_1)
	{
		int num = -1;
		int num2 = (int)A_0[1];
		int num3 = 0;
		int num4 = 7;
		int num5 = 4;
		if (num2 == 0)
		{
			num4 = 138;
			num5 = 3;
		}
		A_0[(A_1 + 1) * 2 + 1] = short.MaxValue;
		for (int i = 0; i <= A_1; i++)
		{
			int num6 = num2;
			num2 = (int)A_0[(i + 1) * 2 + 1];
			if (++num3 >= num4 || num6 != num2)
			{
				if (num3 < num5)
				{
					this.bl[num6 * 2] = (short)((int)this.bl[num6 * 2] + num3);
				}
				else if (num6 != 0)
				{
					if (num6 != num)
					{
						short[] array = this.bl;
						int num7 = num6 * 2;
						array[num7] += 1;
					}
					short[] array2 = this.bl;
					int num8 = 32;
					array2[num8] += 1;
				}
				else if (num3 <= 10)
				{
					short[] array3 = this.bl;
					int num9 = 34;
					array3[num9] += 1;
				}
				else
				{
					short[] array4 = this.bl;
					int num10 = 36;
					array4[num10] += 1;
				}
				num3 = 0;
				num = num6;
				if (num2 == 0)
				{
					num4 = 138;
					num5 = 3;
				}
				else if (num6 == num2)
				{
					num4 = 6;
					num5 = 3;
				}
				else
				{
					num4 = 7;
					num5 = 4;
				}
			}
		}
	}

	// Token: 0x06000194 RID: 404 RVA: 0x0000CAA8 File Offset: 0x0000BAA8
	internal int i()
	{
		this.a(this.bj, this.bm.x);
		this.a(this.bk, this.bn.x);
		this.bo.b(this);
		int num = 18;
		while (num >= 3 && this.bl[(int)(global::ag.r[num] * 2 + 1)] == 0)
		{
			num--;
		}
		this.by += 3 * (num + 1) + 5 + 5 + 4;
		return num;
	}

	// Token: 0x06000195 RID: 405 RVA: 0x0000CB2C File Offset: 0x0000BB2C
	internal void a(int A_0, int A_1, int A_2)
	{
		this.b(A_0 - 257, 5);
		this.b(A_1 - 1, 5);
		this.b(A_2 - 4, 4);
		for (int i = 0; i < A_2; i++)
		{
			this.b((int)this.bl[(int)(global::ag.r[i] * 2 + 1)], 3);
		}
		this.b(this.bj, A_0 - 1);
		this.b(this.bk, A_1 - 1);
	}

	// Token: 0x06000196 RID: 406 RVA: 0x0000CBA0 File Offset: 0x0000BBA0
	internal void b(short[] A_0, int A_1)
	{
		int num = -1;
		int num2 = (int)A_0[1];
		int num3 = 0;
		int num4 = 7;
		int num5 = 4;
		if (num2 == 0)
		{
			num4 = 138;
			num5 = 3;
		}
		for (int i = 0; i <= A_1; i++)
		{
			int num6 = num2;
			num2 = (int)A_0[(i + 1) * 2 + 1];
			if (++num3 >= num4 || num6 != num2)
			{
				if (num3 < num5)
				{
					do
					{
						this.a(num6, this.bl);
					}
					while (--num3 != 0);
				}
				else if (num6 != 0)
				{
					if (num6 != num)
					{
						this.a(num6, this.bl);
						num3--;
					}
					this.a(16, this.bl);
					this.b(num3 - 3, 2);
				}
				else if (num3 <= 10)
				{
					this.a(17, this.bl);
					this.b(num3 - 3, 3);
				}
				else
				{
					this.a(18, this.bl);
					this.b(num3 - 11, 7);
				}
				num3 = 0;
				num = num6;
				if (num2 == 0)
				{
					num4 = 138;
					num5 = 3;
				}
				else if (num6 == num2)
				{
					num4 = 6;
					num5 = 3;
				}
				else
				{
					num4 = 7;
					num5 = 4;
				}
			}
		}
	}

	// Token: 0x06000197 RID: 407 RVA: 0x0000CCAD File Offset: 0x0000BCAD
	private void a(byte[] A_0, int A_1, int A_2)
	{
		Array.Copy(A_0, A_1, this.an, this.ap, A_2);
		this.ap += A_2;
	}

	// Token: 0x06000198 RID: 408 RVA: 0x0000CCD4 File Offset: 0x0000BCD4
	private void a(byte A_0)
	{
		this.an[this.ap++] = A_0;
	}

	// Token: 0x06000199 RID: 409 RVA: 0x0000CCFA File Offset: 0x0000BCFA
	internal void b(int A_0)
	{
		this.a((byte)A_0);
		this.a((byte)c9.a(A_0, 8));
	}

	// Token: 0x0600019A RID: 410 RVA: 0x0000CD12 File Offset: 0x0000BD12
	internal void a(int A_0)
	{
		this.a((byte)(A_0 >> 8));
		this.a((byte)A_0);
	}

	// Token: 0x0600019B RID: 411 RVA: 0x0000CD28 File Offset: 0x0000BD28
	internal void a(int A_0, short[] A_1)
	{
		int num = A_0 * 2;
		this.b((int)A_1[num] & 65535, (int)A_1[num + 1] & 65535);
	}

	// Token: 0x0600019C RID: 412 RVA: 0x0000CD54 File Offset: 0x0000BD54
	internal void b(int A_0, int A_1)
	{
		if (this.b3 > 16 - A_1)
		{
			this.b2 |= (short)(A_0 << this.b3 & 65535);
			this.b((int)this.b2);
			this.b2 = (short)c9.a(A_0, 16 - this.b3);
			this.b3 += A_1 - 16;
			return;
		}
		this.b2 |= (short)(A_0 << this.b3 & 65535);
		this.b3 += A_1;
	}

	// Token: 0x0600019D RID: 413 RVA: 0x0000CDF4 File Offset: 0x0000BDF4
	internal void f()
	{
		this.b(2, 3);
		this.a(256, global::i.h);
		this.h();
		if (1 + this.b1 + 10 - this.b3 < 9)
		{
			this.b(2, 3);
			this.a(256, global::i.h);
			this.h();
		}
		this.b1 = 7;
	}

	// Token: 0x0600019E RID: 414 RVA: 0x0000CE5C File Offset: 0x0000BE5C
	internal bool a(int A_0, int A_1)
	{
		this.an[this.bx + this.bw * 2] = (byte)c9.a(A_0, 8);
		this.an[this.bx + this.bw * 2 + 1] = (byte)A_0;
		this.an[this.bu + this.bw] = (byte)A_1;
		this.bw++;
		if (A_0 == 0)
		{
			short[] array = this.bj;
			int num = A_1 * 2;
			array[num] += 1;
		}
		else
		{
			this.b0++;
			A_0--;
			short[] array2 = this.bj;
			int num2 = ((int)global::ag.t[A_1] + 256 + 1) * 2;
			array2[num2] += 1;
			short[] array3 = this.bk;
			int num3 = global::ag.a(A_0) * 2;
			array3[num3] += 1;
		}
		if ((this.bw & 8191) == 0 && this.bf > global::am.e)
		{
			int num4 = this.bw * 8;
			int num5 = this.a9 - this.a5;
			for (int i = 0; i < 30; i++)
			{
				num4 = (int)((long)num4 + (long)this.bk[i * 2] * (5L + (long)global::ag.p[i]));
			}
			num4 = c9.a(num4, 3);
			if (this.b0 < this.bw / 2 && num4 < num5 / 2)
			{
				return true;
			}
		}
		return this.bw == this.bv - 1;
	}

	// Token: 0x0600019F RID: 415 RVA: 0x0000CFCC File Offset: 0x0000BFCC
	internal void a(short[] A_0, short[] A_1)
	{
		int num = 0;
		if (this.bw != 0)
		{
			do
			{
				int num2 = ((int)this.an[this.bx + num * 2] << 8 & 65280) | (int)(this.an[this.bx + num * 2 + 1] & byte.MaxValue);
				int num3 = (int)(this.an[this.bu + num] & byte.MaxValue);
				num++;
				if (num2 == 0)
				{
					this.a(num3, A_0);
				}
				else
				{
					int num4 = (int)global::ag.t[num3];
					this.a(num4 + 256 + 1, A_0);
					int num5 = global::ag.o[num4];
					if (num5 != 0)
					{
						num3 -= global::ag.u[num4];
						this.b(num3, num5);
					}
					num2--;
					num4 = global::ag.a(num2);
					this.a(num4, A_1);
					num5 = global::ag.p[num4];
					if (num5 != 0)
					{
						num2 -= global::ag.v[num4];
						this.b(num2, num5);
					}
				}
			}
			while (num < this.bw);
		}
		this.a(256, A_0);
		this.b1 = (int)A_0[513];
	}

	// Token: 0x060001A0 RID: 416 RVA: 0x0000D0D4 File Offset: 0x0000C0D4
	internal void d()
	{
		int i = 0;
		int num = 0;
		int num2 = 0;
		while (i < 7)
		{
			num2 += (int)this.bj[i * 2];
			i++;
		}
		while (i < 128)
		{
			num += (int)this.bj[i * 2];
			i++;
		}
		while (i < 256)
		{
			num2 += (int)this.bj[i * 2];
			i++;
		}
		this.aq = ((num2 > c9.a(num, 2)) ? 0 : 1);
	}

	// Token: 0x060001A1 RID: 417 RVA: 0x0000D14C File Offset: 0x0000C14C
	internal void h()
	{
		if (this.b3 == 16)
		{
			this.b((int)this.b2);
			this.b2 = 0;
			this.b3 = 0;
			return;
		}
		if (this.b3 >= 8)
		{
			this.a((byte)this.b2);
			this.b2 = (short)c9.a((int)this.b2, 8);
			this.b3 -= 8;
		}
	}

	// Token: 0x060001A2 RID: 418 RVA: 0x0000D1B5 File Offset: 0x0000C1B5
	internal void g()
	{
		if (this.b3 > 8)
		{
			this.b((int)this.b2);
		}
		else if (this.b3 > 0)
		{
			this.a((byte)this.b2);
		}
		this.b2 = 0;
		this.b3 = 0;
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x0000D1F2 File Offset: 0x0000C1F2
	internal void a(int A_0, int A_1, bool A_2)
	{
		this.g();
		this.b1 = 8;
		if (A_2)
		{
			this.b((int)((short)A_1));
			this.b((int)((short)(~(short)A_1)));
		}
		this.a(this.aw, A_0, A_1);
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x0000D223 File Offset: 0x0000C223
	internal void b(bool A_0)
	{
		this.b((this.a5 >= 0) ? this.a5 : -1, this.a9 - this.a5, A_0);
		this.a5 = this.a9;
		this.al.c();
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x0000D264 File Offset: 0x0000C264
	internal int c(int A_0)
	{
		int num = 65535;
		if (num > this.an.Length - 5)
		{
			num = this.an.Length - 5;
		}
		for (;;)
		{
			if (this.bb <= 1)
			{
				this.a();
				if (this.bb == 0 && A_0 == 0)
				{
					break;
				}
				if (this.bb == 0)
				{
					goto IL_DB;
				}
			}
			this.a9 += this.bb;
			this.bb = 0;
			int num2 = this.a5 + num;
			if (this.a9 == 0 || this.a9 >= num2)
			{
				this.bb = this.a9 - num2;
				this.a9 = num2;
				this.b(false);
				if (this.al.g == 0)
				{
					return 0;
				}
			}
			if (this.a9 - this.a5 >= this.at - db.ai)
			{
				this.b(false);
				if (this.al.g == 0)
				{
					return 0;
				}
			}
		}
		return 0;
		IL_DB:
		this.b(A_0 == 4);
		if (this.al.g == 0)
		{
			if (A_0 != 4)
			{
				return 0;
			}
			return 2;
		}
		else
		{
			if (A_0 != 4)
			{
				return 1;
			}
			return 3;
		}
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x0000D372 File Offset: 0x0000C372
	internal void c(int A_0, int A_1, bool A_2)
	{
		this.b(A_2 ? 1 : 0, 3);
		this.a(A_0, A_1, true);
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x0000D38C File Offset: 0x0000C38C
	internal void b(int A_0, int A_1, bool A_2)
	{
		int num = 0;
		int num2;
		int num3;
		if (this.bf > global::am.a)
		{
			if (this.aq == 2)
			{
				this.d();
			}
			this.bm.b(this);
			this.bn.b(this);
			num = this.i();
			num2 = c9.a(this.by + 3 + 7, 3);
			num3 = c9.a(this.bz + 3 + 7, 3);
			if (num3 <= num2)
			{
				num2 = num3;
			}
		}
		else
		{
			num3 = (num2 = A_1 + 5);
		}
		if (A_1 + 4 <= num2 && A_0 != -1)
		{
			this.c(A_0, A_1, A_2);
		}
		else if (num3 == num2)
		{
			this.b(2 + (A_2 ? 1 : 0), 3);
			this.a(global::i.h, global::i.i);
		}
		else
		{
			this.b(4 + (A_2 ? 1 : 0), 3);
			this.a(this.bm.x + 1, this.bn.x + 1, num + 1);
			this.a(this.bj, this.bk);
		}
		this.j();
		if (A_2)
		{
			this.g();
		}
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x0000D494 File Offset: 0x0000C494
	private void a()
	{
		for (;;)
		{
			int num = this.ax - this.bb - this.a9;
			int num2;
			if (num == 0 && this.a9 == 0 && this.bb == 0)
			{
				num = this.at;
			}
			else if (num == -1)
			{
				num--;
			}
			else if (this.a9 >= this.at + this.at - db.ai)
			{
				Array.Copy(this.aw, this.at, this.aw, 0, this.at);
				this.ba -= this.at;
				this.a9 -= this.at;
				this.a5 -= this.at;
				num2 = this.a1;
				int num3 = num2;
				do
				{
					int num4 = (int)this.az[--num3] & 65535;
					this.az[num3] = (short)((num4 >= this.at) ? (num4 - this.at) : 0);
				}
				while (--num2 != 0);
				num2 = this.at;
				num3 = num2;
				do
				{
					int num4 = (int)this.ay[--num3] & 65535;
					this.ay[num3] = (short)((num4 >= this.at) ? (num4 - this.at) : 0);
				}
				while (--num2 != 0);
				num += this.at;
			}
			if (this.al.c == 0)
			{
				break;
			}
			num2 = this.al.a(this.aw, this.a9 + this.bb, num);
			this.bb += num2;
			if (this.bb >= 3)
			{
				this.a0 = (int)(this.aw[this.a9] & byte.MaxValue);
				this.a0 = ((this.a0 << this.a4 ^ (int)(this.aw[this.a9 + 1] & byte.MaxValue)) & this.a3);
			}
			if (this.bb >= db.ai || this.al.c == 0)
			{
				return;
			}
		}
	}

	// Token: 0x060001A9 RID: 425 RVA: 0x0000D690 File Offset: 0x0000C690
	internal int e(int A_0)
	{
		int num = 0;
		for (;;)
		{
			if (this.bb < db.ai)
			{
				this.a();
				if (this.bb < db.ai && A_0 == 0)
				{
					break;
				}
				if (this.bb == 0)
				{
					goto IL_2C6;
				}
			}
			if (this.bb >= 3)
			{
				this.a0 = ((this.a0 << this.a4 ^ (int)(this.aw[this.a9 + 2] & byte.MaxValue)) & this.a3);
				num = ((int)this.az[this.a0] & 65535);
				this.ay[this.a9 & this.av] = this.az[this.a0];
				this.az[this.a0] = (short)this.a9;
			}
			if ((long)num != 0L && (this.a9 - num & 65535) <= this.at - db.ai && this.bg != global::v.c)
			{
				this.a6 = this.f(num);
			}
			bool flag;
			if (this.a6 >= 3)
			{
				flag = this.a(this.a9 - this.ba, this.a6 - 3);
				this.bb -= this.a6;
				if (this.a6 <= this.be && this.bb >= 3)
				{
					this.a6--;
					do
					{
						this.a9++;
						this.a0 = ((this.a0 << this.a4 ^ (int)(this.aw[this.a9 + 2] & byte.MaxValue)) & this.a3);
						num = ((int)this.az[this.a0] & 65535);
						this.ay[this.a9 & this.av] = this.az[this.a0];
						this.az[this.a0] = (short)this.a9;
					}
					while (--this.a6 != 0);
					this.a9++;
				}
				else
				{
					this.a9 += this.a6;
					this.a6 = 0;
					this.a0 = (int)(this.aw[this.a9] & byte.MaxValue);
					this.a0 = ((this.a0 << this.a4 ^ (int)(this.aw[this.a9 + 1] & byte.MaxValue)) & this.a3);
				}
			}
			else
			{
				flag = this.a(0, (int)(this.aw[this.a9] & byte.MaxValue));
				this.bb--;
				this.a9++;
			}
			if (flag)
			{
				this.b(false);
				if (this.al.g == 0)
				{
					return 0;
				}
			}
		}
		return 0;
		IL_2C6:
		this.b(A_0 == 4);
		if (this.al.g == 0)
		{
			if (A_0 == 4)
			{
				return 2;
			}
			return 0;
		}
		else
		{
			if (A_0 != 4)
			{
				return 1;
			}
			return 3;
		}
	}

	// Token: 0x060001AA RID: 426 RVA: 0x0000D98C File Offset: 0x0000C98C
	internal int d(int A_0)
	{
		int num = 0;
		for (;;)
		{
			if (this.bb < db.ai)
			{
				this.a();
				if (this.bb < db.ai && A_0 == 0)
				{
					break;
				}
				if (this.bb == 0)
				{
					goto IL_325;
				}
			}
			if (this.bb >= 3)
			{
				this.a0 = ((this.a0 << this.a4 ^ (int)(this.aw[this.a9 + 2] & byte.MaxValue)) & this.a3);
				num = ((int)this.az[this.a0] & 65535);
				this.ay[this.a9 & this.av] = this.az[this.a0];
				this.az[this.a0] = (short)this.a9;
			}
			this.bc = this.a6;
			this.a7 = this.ba;
			this.a6 = 2;
			if (num != 0 && this.bc < this.be && (this.a9 - num & 65535) <= this.at - db.ai)
			{
				if (this.bg != global::v.c)
				{
					this.a6 = this.f(num);
				}
				if (this.a6 <= 5 && (this.bg == global::v.b || (this.a6 == 3 && this.a9 - this.ba > 4096)))
				{
					this.a6 = 2;
				}
			}
			if (this.bc >= 3 && this.a6 <= this.bc)
			{
				int num2 = this.a9 + this.bb - 3;
				bool flag = this.a(this.a9 - 1 - this.a7, this.bc - 3);
				this.bb -= this.bc - 1;
				this.bc -= 2;
				do
				{
					if (++this.a9 <= num2)
					{
						this.a0 = ((this.a0 << this.a4 ^ (int)(this.aw[this.a9 + 2] & byte.MaxValue)) & this.a3);
						num = ((int)this.az[this.a0] & 65535);
						this.ay[this.a9 & this.av] = this.az[this.a0];
						this.az[this.a0] = (short)this.a9;
					}
				}
				while (--this.bc != 0);
				this.a8 = 0;
				this.a6 = 2;
				this.a9++;
				if (flag)
				{
					this.b(false);
					if (this.al.g == 0)
					{
						return 0;
					}
				}
			}
			else if (this.a8 != 0)
			{
				bool flag = this.a(0, (int)(this.aw[this.a9 - 1] & byte.MaxValue));
				if (flag)
				{
					this.b(false);
				}
				this.a9++;
				this.bb--;
				if (this.al.g == 0)
				{
					return 0;
				}
			}
			else
			{
				this.a8 = 1;
				this.a9++;
				this.bb--;
			}
		}
		return 0;
		IL_325:
		if (this.a8 != 0)
		{
			bool flag = this.a(0, (int)(this.aw[this.a9 - 1] & byte.MaxValue));
			this.a8 = 0;
		}
		this.b(A_0 == 4);
		if (this.al.g == 0)
		{
			if (A_0 == 4)
			{
				return 2;
			}
			return 0;
		}
		else
		{
			if (A_0 != 4)
			{
				return 1;
			}
			return 3;
		}
	}

	// Token: 0x060001AB RID: 427 RVA: 0x0000DD10 File Offset: 0x0000CD10
	internal int f(int A_0)
	{
		int num = this.bd;
		int num2 = this.a9;
		int num3 = this.bc;
		int num4 = (this.a9 > this.at - db.ai) ? (this.a9 - (this.at - db.ai)) : 0;
		int num5 = this.bi;
		int num6 = this.av;
		int num7 = this.a9 + 258;
		byte b = this.aw[num2 + num3 - 1];
		byte b2 = this.aw[num2 + num3];
		if (this.bc >= this.bh)
		{
			num >>= 2;
		}
		if (num5 > this.bb)
		{
			num5 = this.bb;
		}
		do
		{
			int num8 = A_0;
			if (this.aw[num8 + num3] == b2 && this.aw[num8 + num3 - 1] == b && this.aw[num8] == this.aw[num2] && this.aw[++num8] == this.aw[num2 + 1])
			{
				num2 += 2;
				num8++;
				while (this.aw[++num2] == this.aw[++num8] && this.aw[++num2] == this.aw[++num8] && this.aw[++num2] == this.aw[++num8] && this.aw[++num2] == this.aw[++num8] && this.aw[++num2] == this.aw[++num8] && this.aw[++num2] == this.aw[++num8] && this.aw[++num2] == this.aw[++num8] && this.aw[++num2] == this.aw[++num8] && num2 < num7)
				{
				}
				int num9 = 258 - (num7 - num2);
				num2 = num7 - 258;
				if (num9 > num3)
				{
					this.ba = A_0;
					num3 = num9;
					if (num9 >= num5)
					{
						break;
					}
					b = this.aw[num2 + num3 - 1];
					b2 = this.aw[num2 + num3];
				}
			}
		}
		while ((A_0 = ((int)this.ay[A_0 & num6] & 65535)) > num4 && --num != 0);
		if (num3 <= this.bb)
		{
			return num3;
		}
		return this.bb;
	}

	// Token: 0x060001AC RID: 428 RVA: 0x0000DF77 File Offset: 0x0000CF77
	internal bool k()
	{
		return this.b5;
	}

	// Token: 0x060001AD RID: 429 RVA: 0x0000DF7F File Offset: 0x0000CF7F
	internal void a(bool A_0)
	{
		this.b5 = A_0;
	}

	// Token: 0x060001AE RID: 430 RVA: 0x0000DF88 File Offset: 0x0000CF88
	internal int a(ec A_0, am A_1, int A_2)
	{
		return this.a(A_0, A_1, 8, A_2, 8, global::v.a);
	}

	// Token: 0x060001AF RID: 431 RVA: 0x0000DF98 File Offset: 0x0000CF98
	internal int a(ec A_0, am A_1, int A_2, int A_3, int A_4, v A_5)
	{
		A_0.i = null;
		if (A_3 < 9 || A_3 > 15)
		{
			throw new bb("windowBits must be in the range 9..15.");
		}
		if (A_4 < 1 || A_4 > 9)
		{
			throw new bb(string.Format("memLevel must be in the range 1.. {0}", 9));
		}
		if (A_2 != 8)
		{
			throw new bb("Unexpected value for method: it must be Z_DEFLATED.");
		}
		A_0.j = this;
		this.au = A_3;
		this.at = 1 << this.au;
		this.av = this.at - 1;
		this.a2 = A_4 + 7;
		this.a1 = 1 << this.a2;
		this.a3 = this.a1 - 1;
		this.a4 = (this.a2 + 3 - 1) / 3;
		this.aw = new byte[this.at * 2];
		this.ay = new short[this.at];
		this.az = new short[this.a1];
		this.bv = 1 << A_4 + 6;
		this.an = new byte[this.bv * 4];
		this.bx = this.bv / 2;
		this.bu = 3 * this.bv;
		this.bf = A_1;
		this.bg = A_5;
		this.ar = (sbyte)A_2;
		return this.a(A_0);
	}

	// Token: 0x060001B0 RID: 432 RVA: 0x0000E0F0 File Offset: 0x0000D0F0
	internal int a(ec A_0)
	{
		A_0.d = (A_0.h = 0L);
		A_0.i = null;
		this.ap = 0;
		this.ao = 0;
		this.b4 = false;
		this.am = (this.k() ? 42 : 113);
		A_0.l = global::m.a(0L, null, 0, 0);
		this.@as = 0;
		this.b();
		this.c();
		return 0;
	}

	// Token: 0x060001B1 RID: 433 RVA: 0x0000E164 File Offset: 0x0000D164
	internal int e()
	{
		if (this.am != 42 && this.am != 113 && this.am != 666)
		{
			return -2;
		}
		this.an = null;
		this.az = null;
		this.ay = null;
		this.aw = null;
		if (this.am != 113)
		{
			return 0;
		}
		return -3;
	}

	// Token: 0x060001B2 RID: 434 RVA: 0x0000E1C0 File Offset: 0x0000D1C0
	internal int a(ec A_0, int A_1)
	{
		if (A_1 > 4 || A_1 < 0)
		{
			throw new bb(string.Format("Flush value is invalid. Should be 0 < x < {0}", 4));
		}
		if (A_0.e == null || (A_0.a == null && A_0.c != 0) || (this.am == 666 && A_1 != 4))
		{
			A_0.i = db.ah[4];
			throw new bb(string.Format("Something is fishy. [{0}]", A_0.i));
		}
		if (A_0.g == 0)
		{
			A_0.i = db.ah[7];
			throw new bb("OutputBuffer is full (AvailableBytesOut == 0)");
		}
		this.al = A_0;
		int num = this.@as;
		this.@as = A_1;
		if (this.am == 42)
		{
			int num2 = 8 + (this.au - 8 << 4) << 8;
			int num3 = (this.bf - global::am.c & 255) >> 1;
			if (num3 > 3)
			{
				num3 = 3;
			}
			num2 |= num3 << 6;
			if (this.a9 != 0)
			{
				num2 |= 32;
			}
			num2 += 31 - num2 % 31;
			this.am = 113;
			this.a(num2);
			if (this.a9 != 0)
			{
				this.a((int)c9.a(A_0.l, 16));
				this.a((int)(A_0.l & 65535L));
			}
			A_0.l = global::m.a(0L, null, 0, 0);
		}
		if (this.ap != 0)
		{
			A_0.c();
			if (A_0.g == 0)
			{
				this.@as = -1;
				return 0;
			}
		}
		else if (A_0.c == 0 && A_1 <= num && A_1 != 4)
		{
			A_0.i = db.ah[7];
			throw new bb("AvailableBytesOut == 0 && flush<=old_flush && flush != ZlibConstants.Z_FINISH");
		}
		if (this.am == 666 && A_0.c != 0)
		{
			A_0.i = db.ah[7];
			throw new bb("status == FINISH_STATE && strm.AvailableBytesIn != 0");
		}
		if (A_0.c != 0 || this.bb != 0 || (A_1 != 0 && this.am != 666))
		{
			int num4 = -1;
			switch (db.ag[(int)this.bf].e)
			{
			case 0:
				num4 = this.c(A_1);
				break;
			case 1:
				num4 = this.e(A_1);
				break;
			case 2:
				num4 = this.d(A_1);
				break;
			}
			if (num4 == 2 || num4 == 3)
			{
				this.am = 666;
			}
			if (num4 == 0 || num4 == 2)
			{
				if (A_0.g == 0)
				{
					this.@as = -1;
				}
				return 0;
			}
			if (num4 == 1)
			{
				if (A_1 == 1)
				{
					this.f();
				}
				else
				{
					this.c(0, 0, false);
					if (A_1 == 3)
					{
						for (int i = 0; i < this.a1; i++)
						{
							this.az[i] = 0;
						}
					}
				}
				A_0.c();
				if (A_0.g == 0)
				{
					this.@as = -1;
					return 0;
				}
			}
		}
		if (A_1 != 4)
		{
			return 0;
		}
		if (!this.k() || this.b4)
		{
			return 1;
		}
		this.a((int)c9.a(A_0.l, 16));
		this.a((int)(A_0.l & 65535L));
		A_0.c();
		this.b4 = true;
		if (this.ap == 0)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x060001B3 RID: 435 RVA: 0x0000E4C4 File Offset: 0x0000D4C4
	static db()
	{
		db.ag = new db.a[10];
		db.ag[0] = new db.a(0, 0, 0, 0, 0);
		db.ag[1] = new db.a(4, 4, 8, 4, 1);
		db.ag[2] = new db.a(4, 5, 16, 8, 1);
		db.ag[3] = new db.a(4, 6, 32, 32, 1);
		db.ag[4] = new db.a(4, 4, 16, 16, 2);
		db.ag[5] = new db.a(8, 16, 32, 32, 2);
		db.ag[6] = new db.a(8, 16, 128, 128, 2);
		db.ag[7] = new db.a(8, 32, 128, 256, 2);
		db.ag[8] = new db.a(32, 128, 258, 1024, 2);
		db.ag[9] = new db.a(32, 258, 258, 4096, 2);
	}

	// Token: 0x04000104 RID: 260
	private const int a = 9;

	// Token: 0x04000105 RID: 261
	private const int b = 8;

	// Token: 0x04000106 RID: 262
	private const int c = 0;

	// Token: 0x04000107 RID: 263
	private const int d = 1;

	// Token: 0x04000108 RID: 264
	private const int e = 2;

	// Token: 0x04000109 RID: 265
	private const int f = 0;

	// Token: 0x0400010A RID: 266
	private const int g = 1;

	// Token: 0x0400010B RID: 267
	private const int h = 2;

	// Token: 0x0400010C RID: 268
	private const int i = 3;

	// Token: 0x0400010D RID: 269
	private const int j = 32;

	// Token: 0x0400010E RID: 270
	private const int k = 42;

	// Token: 0x0400010F RID: 271
	private const int l = 113;

	// Token: 0x04000110 RID: 272
	private const int m = 666;

	// Token: 0x04000111 RID: 273
	private const int n = 8;

	// Token: 0x04000112 RID: 274
	private const int o = 0;

	// Token: 0x04000113 RID: 275
	private const int p = 1;

	// Token: 0x04000114 RID: 276
	private const int q = 2;

	// Token: 0x04000115 RID: 277
	private const int r = 0;

	// Token: 0x04000116 RID: 278
	private const int s = 1;

	// Token: 0x04000117 RID: 279
	private const int t = 2;

	// Token: 0x04000118 RID: 280
	private const int u = 16;

	// Token: 0x04000119 RID: 281
	private const int v = 16;

	// Token: 0x0400011A RID: 282
	private const int w = 17;

	// Token: 0x0400011B RID: 283
	private const int x = 18;

	// Token: 0x0400011C RID: 284
	private const int y = 3;

	// Token: 0x0400011D RID: 285
	private const int z = 258;

	// Token: 0x0400011E RID: 286
	private const int aa = 15;

	// Token: 0x0400011F RID: 287
	private const int ab = 30;

	// Token: 0x04000120 RID: 288
	private const int ac = 19;

	// Token: 0x04000121 RID: 289
	private const int ad = 29;

	// Token: 0x04000122 RID: 290
	private const int ae = 256;

	// Token: 0x04000123 RID: 291
	private const int af = 256;

	// Token: 0x04000124 RID: 292
	private static db.a[] ag;

	// Token: 0x04000125 RID: 293
	private static readonly string[] ah = new string[]
	{
		"need dictionary",
		"stream end",
		"",
		"file error",
		"stream error",
		"data error",
		"insufficient memory",
		"buffer error",
		"incompatible version",
		""
	};

	// Token: 0x04000126 RID: 294
	private static readonly int ai = 262;

	// Token: 0x04000127 RID: 295
	private static readonly int aj = 286;

	// Token: 0x04000128 RID: 296
	private static readonly int ak = 2 * db.aj + 1;

	// Token: 0x04000129 RID: 297
	internal ec al;

	// Token: 0x0400012A RID: 298
	internal int am;

	// Token: 0x0400012B RID: 299
	internal byte[] an;

	// Token: 0x0400012C RID: 300
	internal int ao;

	// Token: 0x0400012D RID: 301
	internal int ap;

	// Token: 0x0400012E RID: 302
	internal sbyte aq;

	// Token: 0x0400012F RID: 303
	internal sbyte ar;

	// Token: 0x04000130 RID: 304
	internal int @as;

	// Token: 0x04000131 RID: 305
	internal int at;

	// Token: 0x04000132 RID: 306
	internal int au;

	// Token: 0x04000133 RID: 307
	internal int av;

	// Token: 0x04000134 RID: 308
	internal byte[] aw;

	// Token: 0x04000135 RID: 309
	internal int ax;

	// Token: 0x04000136 RID: 310
	internal short[] ay;

	// Token: 0x04000137 RID: 311
	internal short[] az;

	// Token: 0x04000138 RID: 312
	internal int a0;

	// Token: 0x04000139 RID: 313
	internal int a1;

	// Token: 0x0400013A RID: 314
	internal int a2;

	// Token: 0x0400013B RID: 315
	internal int a3;

	// Token: 0x0400013C RID: 316
	internal int a4;

	// Token: 0x0400013D RID: 317
	internal int a5;

	// Token: 0x0400013E RID: 318
	internal int a6;

	// Token: 0x0400013F RID: 319
	internal int a7;

	// Token: 0x04000140 RID: 320
	internal int a8;

	// Token: 0x04000141 RID: 321
	internal int a9;

	// Token: 0x04000142 RID: 322
	internal int ba;

	// Token: 0x04000143 RID: 323
	internal int bb;

	// Token: 0x04000144 RID: 324
	internal int bc;

	// Token: 0x04000145 RID: 325
	internal int bd;

	// Token: 0x04000146 RID: 326
	internal int be;

	// Token: 0x04000147 RID: 327
	internal am bf;

	// Token: 0x04000148 RID: 328
	internal v bg;

	// Token: 0x04000149 RID: 329
	internal int bh;

	// Token: 0x0400014A RID: 330
	internal int bi;

	// Token: 0x0400014B RID: 331
	internal short[] bj;

	// Token: 0x0400014C RID: 332
	internal short[] bk;

	// Token: 0x0400014D RID: 333
	internal short[] bl;

	// Token: 0x0400014E RID: 334
	internal ag bm = new ag();

	// Token: 0x0400014F RID: 335
	internal ag bn = new ag();

	// Token: 0x04000150 RID: 336
	internal ag bo = new ag();

	// Token: 0x04000151 RID: 337
	internal short[] bp = new short[16];

	// Token: 0x04000152 RID: 338
	internal int[] bq = new int[2 * db.aj + 1];

	// Token: 0x04000153 RID: 339
	internal int br;

	// Token: 0x04000154 RID: 340
	internal int bs;

	// Token: 0x04000155 RID: 341
	internal sbyte[] bt = new sbyte[2 * db.aj + 1];

	// Token: 0x04000156 RID: 342
	internal int bu;

	// Token: 0x04000157 RID: 343
	internal int bv;

	// Token: 0x04000158 RID: 344
	internal int bw;

	// Token: 0x04000159 RID: 345
	internal int bx;

	// Token: 0x0400015A RID: 346
	internal int by;

	// Token: 0x0400015B RID: 347
	internal int bz;

	// Token: 0x0400015C RID: 348
	internal int b0;

	// Token: 0x0400015D RID: 349
	internal int b1;

	// Token: 0x0400015E RID: 350
	internal short b2;

	// Token: 0x0400015F RID: 351
	internal int b3;

	// Token: 0x04000160 RID: 352
	private bool b4;

	// Token: 0x04000161 RID: 353
	private bool b5 = true;

	// Token: 0x02000027 RID: 39
	internal class a
	{
		// Token: 0x060001B4 RID: 436 RVA: 0x0000E63D File Offset: 0x0000D63D
		internal a(int A_0, int A_1, int A_2, int A_3, int A_4)
		{
			this.a = A_0;
			this.b = A_1;
			this.c = A_2;
			this.d = A_3;
			this.e = A_4;
		}

		// Token: 0x04000162 RID: 354
		internal int a;

		// Token: 0x04000163 RID: 355
		internal int b;

		// Token: 0x04000164 RID: 356
		internal int c;

		// Token: 0x04000165 RID: 357
		internal int d;

		// Token: 0x04000166 RID: 358
		internal int e;
	}
}
