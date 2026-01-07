using System;

namespace ComponentAce.Compression.Libs.zlib
{
	// Token: 0x0200008D RID: 141
	public sealed class Deflate
	{
		// Token: 0x0600051F RID: 1311 RVA: 0x0001E774 File Offset: 0x0001D774
		internal Deflate()
		{
			this.b4 = new short[Deflate.a3 * 2];
			this.b5 = new short[122];
			this.b6 = new short[78];
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0001E80C File Offset: 0x0001D80C
		internal void b()
		{
			this.bi = 2 * this.be;
			this.bk[this.bm - 1] = 0;
			for (int i = 0; i < this.bm - 1; i++)
			{
				this.bk[i] = 0;
			}
			this.bz = Deflate.az[this.b0].b;
			this.b2 = Deflate.az[this.b0].a;
			this.b3 = Deflate.az[this.b0].c;
			this.by = Deflate.az[this.b0].d;
			this.bu = 0;
			this.bq = 0;
			this.bw = 0;
			this.br = (this.bx = 2);
			this.bt = 0;
			this.bl = 0;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0001E8E4 File Offset: 0x0001D8E4
		internal void i()
		{
			this.b7.w = this.b4;
			this.b7.y = global::cn.j;
			this.b8.w = this.b5;
			this.b8.y = global::cn.k;
			this.b9.w = this.b6;
			this.b9.y = global::cn.l;
			this.cn = 0;
			this.co = 0;
			this.cm = 8;
			this.g();
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0001E970 File Offset: 0x0001D970
		internal void g()
		{
			for (int i = 0; i < Deflate.a2; i++)
			{
				this.b4[i * 2] = 0;
			}
			for (int j = 0; j < 30; j++)
			{
				this.b5[j * 2] = 0;
			}
			for (int k = 0; k < 19; k++)
			{
				this.b6[k * 2] = 0;
			}
			this.b4[512] = 1;
			this.cj = (this.ck = 0);
			this.ch = (this.cl = 0);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0001E9F8 File Offset: 0x0001D9F8
		internal void b(short[] A_0, int A_1)
		{
			int num = this.cb[A_1];
			for (int i = A_1 << 1; i <= this.cc; i <<= 1)
			{
				if (i < this.cc && Deflate.a(A_0, this.cb[i + 1], this.cb[i], this.ce))
				{
					i++;
				}
				if (Deflate.a(A_0, num, this.cb[i], this.ce))
				{
					break;
				}
				this.cb[A_1] = this.cb[i];
				A_1 = i;
			}
			this.cb[A_1] = num;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001EA81 File Offset: 0x0001DA81
		internal static bool a(short[] A_0, int A_1, int A_2, byte[] A_3)
		{
			return A_0[A_1 * 2] < A_0[A_2 * 2] || (A_0[A_1 * 2] == A_0[A_2 * 2] && A_3[A_1] <= A_3[A_2]);
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0001EAAC File Offset: 0x0001DAAC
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
			A_0[(A_1 + 1) * 2 + 1] = (short)SupportClass.Identity(65535L);
			for (int i = 0; i <= A_1; i++)
			{
				int num6 = num2;
				num2 = (int)A_0[(i + 1) * 2 + 1];
				if (++num3 >= num4 || num6 != num2)
				{
					if (num3 < num5)
					{
						this.b6[num6 * 2] = (short)((int)this.b6[num6 * 2] + num3);
					}
					else if (num6 != 0)
					{
						if (num6 != num)
						{
							short[] array = this.b6;
							int num7 = num6 * 2;
							array[num7] += 1;
						}
						short[] array2 = this.b6;
						int num8 = 32;
						array2[num8] += 1;
					}
					else if (num3 <= 10)
					{
						short[] array3 = this.b6;
						int num9 = 34;
						array3[num9] += 1;
					}
					else
					{
						short[] array4 = this.b6;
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

		// Token: 0x06000526 RID: 1318 RVA: 0x0001EBE0 File Offset: 0x0001DBE0
		internal int d()
		{
			this.a(this.b4, this.b7.x);
			this.a(this.b5, this.b8.x);
			this.b9.a(this);
			int num = 18;
			while (num >= 3 && this.b6[(int)(global::ck.r[num] * 2 + 1)] == 0)
			{
				num--;
			}
			this.cj += 3 * (num + 1) + 5 + 5 + 4;
			return num;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0001EC64 File Offset: 0x0001DC64
		internal void a(int A_0, int A_1, int A_2)
		{
			this.b(A_0 - 257, 5);
			this.b(A_1 - 1, 5);
			this.b(A_2 - 4, 4);
			for (int i = 0; i < A_2; i++)
			{
				this.b((int)this.b6[(int)(global::ck.r[i] * 2 + 1)], 3);
			}
			this.c(this.b4, A_0 - 1);
			this.c(this.b5, A_1 - 1);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0001ECD8 File Offset: 0x0001DCD8
		internal void c(short[] A_0, int A_1)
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
							this.a(num6, this.b6);
						}
						while (--num3 != 0);
					}
					else if (num6 != 0)
					{
						if (num6 != num)
						{
							this.a(num6, this.b6);
							num3--;
						}
						this.a(16, this.b6);
						this.b(num3 - 3, 2);
					}
					else if (num3 <= 10)
					{
						this.a(17, this.b6);
						this.b(num3 - 3, 3);
					}
					else
					{
						this.a(18, this.b6);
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

		// Token: 0x06000529 RID: 1321 RVA: 0x0001EDE5 File Offset: 0x0001DDE5
		internal void a(byte[] A_0, int A_1, int A_2)
		{
			Array.Copy(A_0, A_1, this.a6, this.a9, A_2);
			this.a9 += A_2;
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0001EE0C File Offset: 0x0001DE0C
		internal void a(byte A_0)
		{
			this.a6[this.a9++] = A_0;
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0001EE32 File Offset: 0x0001DE32
		internal void a(int A_0)
		{
			this.a((byte)A_0);
			this.a((byte)SupportClass.URShift(A_0, 8));
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0001EE4A File Offset: 0x0001DE4A
		internal void c(int A_0)
		{
			this.a((byte)(A_0 >> 8));
			this.a((byte)A_0);
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0001EE5E File Offset: 0x0001DE5E
		internal void a(int A_0, short[] A_1)
		{
			this.b((int)A_1[A_0 * 2] & 65535, (int)A_1[A_0 * 2 + 1] & 65535);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001EE80 File Offset: 0x0001DE80
		internal void b(int A_0, int A_1)
		{
			if (this.co > 16 - A_1)
			{
				this.cn = (short)((ushort)this.cn | (ushort)(A_0 << this.co & 65535));
				this.a((int)this.cn);
				this.cn = (short)SupportClass.URShift(A_0, 16 - this.co);
				this.co += A_1 - 16;
				return;
			}
			this.cn = (short)((ushort)this.cn | (ushort)(A_0 << this.co & 65535));
			this.co += A_1;
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001EF24 File Offset: 0x0001DF24
		internal void f()
		{
			this.b(2, 3);
			this.a(256, global::cn.h);
			this.h();
			if (1 + this.cm + 10 - this.co < 9)
			{
				this.b(2, 3);
				this.a(256, global::cn.h);
				this.h();
			}
			this.cm = 7;
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0001EF8C File Offset: 0x0001DF8C
		internal bool a(int A_0, int A_1)
		{
			this.a6[this.ci + this.ch * 2] = (byte)SupportClass.URShift(A_0, 8);
			this.a6[this.ci + this.ch * 2 + 1] = (byte)A_0;
			this.a6[this.cf + this.ch] = (byte)A_1;
			this.ch++;
			if (A_0 == 0)
			{
				short[] array = this.b4;
				int num = A_1 * 2;
				array[num] += 1;
			}
			else
			{
				this.cl++;
				A_0--;
				short[] array2 = this.b4;
				int num2 = ((int)global::ck.t[A_1] + 256 + 1) * 2;
				array2[num2] += 1;
				short[] array3 = this.b5;
				int num3 = global::ck.a(A_0) * 2;
				array3[num3] += 1;
			}
			if ((this.ch & 8191) == 0 && this.b0 > 2)
			{
				int num4 = this.ch * 8;
				int num5 = this.bu - this.bq;
				for (int i = 0; i < 30; i++)
				{
					num4 = (int)((long)num4 + (long)this.b5[i * 2] * (5L + (long)global::ck.p[i]));
				}
				num4 = SupportClass.URShift(num4, 3);
				if (this.cl < this.ch / 2 && num4 < num5 / 2)
				{
					return true;
				}
			}
			return this.ch == this.cg - 1;
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001F0FC File Offset: 0x0001E0FC
		internal void a(short[] A_0, short[] A_1)
		{
			int num = 0;
			if (this.ch != 0)
			{
				do
				{
					int num2 = ((int)this.a6[this.ci + num * 2] << 8 & 65280) | (int)(this.a6[this.ci + num * 2 + 1] & byte.MaxValue);
					int num3 = (int)(this.a6[this.cf + num] & byte.MaxValue);
					num++;
					if (num2 == 0)
					{
						this.a(num3, A_0);
					}
					else
					{
						int num4 = (int)global::ck.t[num3];
						this.a(num4 + 256 + 1, A_0);
						int num5 = global::ck.o[num4];
						if (num5 != 0)
						{
							num3 -= global::ck.u[num4];
							this.b(num3, num5);
						}
						num2--;
						num4 = global::ck.a(num2);
						this.a(num4, A_1);
						num5 = global::ck.p[num4];
						if (num5 != 0)
						{
							num2 -= global::ck.v[num4];
							this.b(num2, num5);
						}
					}
				}
				while (num < this.ch);
			}
			this.a(256, A_0);
			this.cm = (int)A_0[513];
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0001F204 File Offset: 0x0001E204
		internal void j()
		{
			int i = 0;
			int num = 0;
			int num2 = 0;
			while (i < 7)
			{
				num2 += (int)this.b4[i * 2];
				i++;
			}
			while (i < 128)
			{
				num += (int)this.b4[i * 2];
				i++;
			}
			while (i < 256)
			{
				num2 += (int)this.b4[i * 2];
				i++;
			}
			this.bb = ((num2 > SupportClass.URShift(num, 2)) ? 0 : 1);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0001F27C File Offset: 0x0001E27C
		internal void h()
		{
			if (this.co == 16)
			{
				this.a((int)this.cn);
				this.cn = 0;
				this.co = 0;
				return;
			}
			if (this.co >= 8)
			{
				this.a((byte)this.cn);
				this.cn = (short)SupportClass.URShift((int)this.cn, 8);
				this.co -= 8;
			}
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0001F2E5 File Offset: 0x0001E2E5
		internal void e()
		{
			if (this.co > 8)
			{
				this.a((int)this.cn);
			}
			else if (this.co > 0)
			{
				this.a((byte)this.cn);
			}
			this.cn = 0;
			this.co = 0;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001F322 File Offset: 0x0001E322
		internal void a(int A_0, int A_1, bool A_2)
		{
			this.e();
			this.cm = 8;
			if (A_2)
			{
				this.a((int)((short)A_1));
				this.a((int)((short)(~(short)A_1)));
			}
			this.a(this.bh, A_0, A_1);
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001F353 File Offset: 0x0001E353
		internal void a(bool A_0)
		{
			this.b((this.bq >= 0) ? this.bq : -1, this.bu - this.bq, A_0);
			this.bq = this.bu;
			this.a4.a();
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001F394 File Offset: 0x0001E394
		internal int b(int A_0)
		{
			int num = 65535;
			if (num > this.a7 - 5)
			{
				num = this.a7 - 5;
			}
			for (;;)
			{
				if (this.bw <= 1)
				{
					this.a();
					if (this.bw == 0 && A_0 == 0)
					{
						break;
					}
					if (this.bw == 0)
					{
						goto IL_D7;
					}
				}
				this.bu += this.bw;
				this.bw = 0;
				int num2 = this.bq + num;
				if (this.bu == 0 || this.bu >= num2)
				{
					this.bw = this.bu - num2;
					this.bu = num2;
					this.a(false);
					if (this.a4.avail_out == 0)
					{
						return 0;
					}
				}
				if (this.bu - this.bq >= this.be - Deflate.a1)
				{
					this.a(false);
					if (this.a4.avail_out == 0)
					{
						return 0;
					}
				}
			}
			return 0;
			IL_D7:
			this.a(A_0 == 4);
			if (this.a4.avail_out == 0)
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

		// Token: 0x06000538 RID: 1336 RVA: 0x0001F49E File Offset: 0x0001E49E
		internal void c(int A_0, int A_1, bool A_2)
		{
			this.b(A_2 ? 1 : 0, 3);
			this.a(A_0, A_1, true);
		}

		// Token: 0x06000539 RID: 1337 RVA: 0x0001F4B8 File Offset: 0x0001E4B8
		internal void b(int A_0, int A_1, bool A_2)
		{
			int num = 0;
			int num2;
			int num3;
			if (this.b0 > 0)
			{
				if (this.bb == 2)
				{
					this.j();
				}
				this.b7.a(this);
				this.b8.a(this);
				num = this.d();
				num2 = SupportClass.URShift(this.cj + 3 + 7, 3);
				num3 = SupportClass.URShift(this.ck + 3 + 7, 3);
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
				this.a(global::cn.h, global::cn.i);
			}
			else
			{
				this.b(4 + (A_2 ? 1 : 0), 3);
				this.a(this.b7.x + 1, this.b8.x + 1, num + 1);
				this.a(this.b4, this.b5);
			}
			this.g();
			if (A_2)
			{
				this.e();
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001F5C0 File Offset: 0x0001E5C0
		internal void a()
		{
			for (;;)
			{
				int num = this.bi - this.bw - this.bu;
				int num2;
				if (num == 0 && this.bu == 0 && this.bw == 0)
				{
					num = this.be;
				}
				else if (num == -1)
				{
					num--;
				}
				else if (this.bu >= this.be + this.be - Deflate.a1)
				{
					Array.Copy(this.bh, this.be, this.bh, 0, this.be);
					this.bv -= this.be;
					this.bu -= this.be;
					this.bq -= this.be;
					num2 = this.bm;
					int num3 = num2;
					do
					{
						int num4 = (int)this.bk[--num3] & 65535;
						this.bk[num3] = (short)((num4 >= this.be) ? (num4 - this.be) : 0);
					}
					while (--num2 != 0);
					num2 = this.be;
					num3 = num2;
					do
					{
						int num4 = (int)this.bj[--num3] & 65535;
						this.bj[num3] = (short)((num4 >= this.be) ? (num4 - this.be) : 0);
					}
					while (--num2 != 0);
					num += this.be;
				}
				if (this.a4.avail_in == 0)
				{
					break;
				}
				num2 = this.a4.a(this.bh, this.bu + this.bw, num);
				this.bw += num2;
				if (this.bw >= 3)
				{
					this.bl = (int)(this.bh[this.bu] & byte.MaxValue);
					this.bl = ((this.bl << this.bp ^ (int)(this.bh[this.bu + 1] & byte.MaxValue)) & this.bo);
				}
				if (this.bw >= Deflate.a1 || this.a4.avail_in == 0)
				{
					return;
				}
			}
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0001F7BC File Offset: 0x0001E7BC
		internal int f(int A_0)
		{
			int num = 0;
			for (;;)
			{
				if (this.bw < Deflate.a1)
				{
					this.a();
					if (this.bw < Deflate.a1 && A_0 == 0)
					{
						break;
					}
					if (this.bw == 0)
					{
						goto IL_2C6;
					}
				}
				if (this.bw >= 3)
				{
					this.bl = ((this.bl << this.bp ^ (int)(this.bh[this.bu + 2] & byte.MaxValue)) & this.bo);
					num = ((int)this.bk[this.bl] & 65535);
					this.bj[this.bu & this.bg] = this.bk[this.bl];
					this.bk[this.bl] = (short)this.bu;
				}
				if ((long)num != 0L && (this.bu - num & 65535) <= this.be - Deflate.a1 && this.b1 != 2)
				{
					this.br = this.e(num);
				}
				bool flag;
				if (this.br >= 3)
				{
					flag = this.a(this.bu - this.bv, this.br - 3);
					this.bw -= this.br;
					if (this.br <= this.bz && this.bw >= 3)
					{
						this.br--;
						do
						{
							this.bu++;
							this.bl = ((this.bl << this.bp ^ (int)(this.bh[this.bu + 2] & byte.MaxValue)) & this.bo);
							num = ((int)this.bk[this.bl] & 65535);
							this.bj[this.bu & this.bg] = this.bk[this.bl];
							this.bk[this.bl] = (short)this.bu;
						}
						while (--this.br != 0);
						this.bu++;
					}
					else
					{
						this.bu += this.br;
						this.br = 0;
						this.bl = (int)(this.bh[this.bu] & byte.MaxValue);
						this.bl = ((this.bl << this.bp ^ (int)(this.bh[this.bu + 1] & byte.MaxValue)) & this.bo);
					}
				}
				else
				{
					flag = this.a(0, (int)(this.bh[this.bu] & byte.MaxValue));
					this.bw--;
					this.bu++;
				}
				if (flag)
				{
					this.a(false);
					if (this.a4.avail_out == 0)
					{
						return 0;
					}
				}
			}
			return 0;
			IL_2C6:
			this.a(A_0 == 4);
			if (this.a4.avail_out == 0)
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

		// Token: 0x0600053C RID: 1340 RVA: 0x0001FAB8 File Offset: 0x0001EAB8
		internal int d(int A_0)
		{
			int num = 0;
			for (;;)
			{
				if (this.bw < Deflate.a1)
				{
					this.a();
					if (this.bw < Deflate.a1 && A_0 == 0)
					{
						break;
					}
					if (this.bw == 0)
					{
						goto IL_325;
					}
				}
				if (this.bw >= 3)
				{
					this.bl = ((this.bl << this.bp ^ (int)(this.bh[this.bu + 2] & byte.MaxValue)) & this.bo);
					num = ((int)this.bk[this.bl] & 65535);
					this.bj[this.bu & this.bg] = this.bk[this.bl];
					this.bk[this.bl] = (short)this.bu;
				}
				this.bx = this.br;
				this.bs = this.bv;
				this.br = 2;
				if (num != 0 && this.bx < this.bz && (this.bu - num & 65535) <= this.be - Deflate.a1)
				{
					if (this.b1 != 2)
					{
						this.br = this.e(num);
					}
					if (this.br <= 5 && (this.b1 == 1 || (this.br == 3 && this.bu - this.bv > 4096)))
					{
						this.br = 2;
					}
				}
				if (this.bx >= 3 && this.br <= this.bx)
				{
					int num2 = this.bu + this.bw - 3;
					bool flag = this.a(this.bu - 1 - this.bs, this.bx - 3);
					this.bw -= this.bx - 1;
					this.bx -= 2;
					do
					{
						if (++this.bu <= num2)
						{
							this.bl = ((this.bl << this.bp ^ (int)(this.bh[this.bu + 2] & byte.MaxValue)) & this.bo);
							num = ((int)this.bk[this.bl] & 65535);
							this.bj[this.bu & this.bg] = this.bk[this.bl];
							this.bk[this.bl] = (short)this.bu;
						}
					}
					while (--this.bx != 0);
					this.bt = 0;
					this.br = 2;
					this.bu++;
					if (flag)
					{
						this.a(false);
						if (this.a4.avail_out == 0)
						{
							return 0;
						}
					}
				}
				else if (this.bt != 0)
				{
					bool flag = this.a(0, (int)(this.bh[this.bu - 1] & byte.MaxValue));
					if (flag)
					{
						this.a(false);
					}
					this.bu++;
					this.bw--;
					if (this.a4.avail_out == 0)
					{
						return 0;
					}
				}
				else
				{
					this.bt = 1;
					this.bu++;
					this.bw--;
				}
			}
			return 0;
			IL_325:
			if (this.bt != 0)
			{
				bool flag = this.a(0, (int)(this.bh[this.bu - 1] & byte.MaxValue));
				this.bt = 0;
			}
			this.a(A_0 == 4);
			if (this.a4.avail_out == 0)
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

		// Token: 0x0600053D RID: 1341 RVA: 0x0001FE3C File Offset: 0x0001EE3C
		internal int e(int A_0)
		{
			int num = this.by;
			int num2 = this.bu;
			int num3 = this.bx;
			int num4 = (this.bu > this.be - Deflate.a1) ? (this.bu - (this.be - Deflate.a1)) : 0;
			int num5 = this.b3;
			int num6 = this.bg;
			int num7 = this.bu + 258;
			byte b = this.bh[num2 + num3 - 1];
			byte b2 = this.bh[num2 + num3];
			if (this.bx >= this.b2)
			{
				num >>= 2;
			}
			if (num5 > this.bw)
			{
				num5 = this.bw;
			}
			do
			{
				int num8 = A_0;
				if (this.bh[num8 + num3] == b2 && this.bh[num8 + num3 - 1] == b && this.bh[num8] == this.bh[num2] && this.bh[++num8] == this.bh[num2 + 1])
				{
					num2 += 2;
					num8++;
					while (this.bh[++num2] == this.bh[++num8] && this.bh[++num2] == this.bh[++num8] && this.bh[++num2] == this.bh[++num8] && this.bh[++num2] == this.bh[++num8] && this.bh[++num2] == this.bh[++num8] && this.bh[++num2] == this.bh[++num8] && this.bh[++num2] == this.bh[++num8] && this.bh[++num2] == this.bh[++num8] && num2 < num7)
					{
					}
					int num9 = 258 - (num7 - num2);
					num2 = num7 - 258;
					if (num9 > num3)
					{
						this.bv = A_0;
						num3 = num9;
						if (num9 >= num5)
						{
							break;
						}
						b = this.bh[num2 + num3 - 1];
						b2 = this.bh[num2 + num3];
					}
				}
			}
			while ((A_0 = ((int)this.bj[A_0 & num6] & 65535)) > num4 && --num != 0);
			if (num3 <= this.bw)
			{
				return num3;
			}
			return this.bw;
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x000200A3 File Offset: 0x0001F0A3
		internal int a(ZStream A_0, int A_1, int A_2)
		{
			return this.a(A_0, A_1, 8, A_2, 8, 0);
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x000200B1 File Offset: 0x0001F0B1
		internal int a(ZStream A_0, int A_1)
		{
			return this.a(A_0, A_1, 15);
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x000200C0 File Offset: 0x0001F0C0
		internal int a(ZStream A_0, int A_1, int A_2, int A_3, int A_4, int A_5)
		{
			int num = 0;
			A_0.msg = null;
			if (A_1 == -1)
			{
				A_1 = 6;
			}
			if (A_3 < 0)
			{
				num = 1;
				A_3 = -A_3;
			}
			if (A_4 < 1 || A_4 > 9 || A_2 != 8 || A_3 < 9 || A_3 > 15 || A_1 < 0 || A_1 > 9 || A_5 < 0 || A_5 > 2)
			{
				return -2;
			}
			A_0.r = this;
			this.ba = num;
			this.bf = A_3;
			this.be = 1 << this.bf;
			this.bg = this.be - 1;
			this.bn = A_4 + 7;
			this.bm = 1 << this.bn;
			this.bo = this.bm - 1;
			this.bp = (this.bn + 3 - 1) / 3;
			this.bh = new byte[this.be * 2];
			this.bj = new short[this.be];
			this.bk = new short[this.bm];
			this.cg = 1 << A_4 + 6;
			this.a6 = new byte[this.cg * 4];
			this.a7 = this.cg * 4;
			this.ci = this.cg;
			this.cf = 3 * this.cg;
			this.b0 = A_1;
			this.b1 = A_5;
			this.bc = (byte)A_2;
			return this.a(A_0);
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x00020228 File Offset: 0x0001F228
		internal int a(ZStream A_0)
		{
			A_0.total_in = (A_0.total_out = 0L);
			A_0.msg = null;
			A_0.t = 2;
			this.a9 = 0;
			this.a8 = 0;
			if (this.ba < 0)
			{
				this.ba = 0;
			}
			this.a5 = ((this.ba != 0) ? 113 : 42);
			A_0.adler = A_0.u.a(0L, null, 0, 0);
			this.bd = 0;
			this.i();
			this.b();
			return 0;
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x000202B0 File Offset: 0x0001F2B0
		internal int c()
		{
			if (this.a5 != 42 && this.a5 != 113 && this.a5 != 666)
			{
				return -2;
			}
			this.a6 = null;
			this.bk = null;
			this.bj = null;
			this.bh = null;
			if (this.a5 != 113)
			{
				return 0;
			}
			return -3;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0002030C File Offset: 0x0001F30C
		internal int b(ZStream A_0, int A_1, int A_2)
		{
			int result = 0;
			if (A_1 == -1)
			{
				A_1 = 6;
			}
			if (A_1 < 0 || A_1 > 9 || A_2 < 0 || A_2 > 2)
			{
				return -2;
			}
			if (Deflate.az[this.b0].e != Deflate.az[A_1].e && A_0.total_in != 0L)
			{
				result = A_0.deflate(1);
			}
			if (this.b0 != A_1)
			{
				this.b0 = A_1;
				this.bz = Deflate.az[this.b0].b;
				this.b2 = Deflate.az[this.b0].a;
				this.b3 = Deflate.az[this.b0].c;
				this.by = Deflate.az[this.b0].d;
			}
			this.b1 = A_2;
			return result;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x000203DC File Offset: 0x0001F3DC
		internal int a(ZStream A_0, byte[] A_1, int A_2)
		{
			int num = A_2;
			int sourceIndex = 0;
			if (A_1 == null || this.a5 != 42)
			{
				return -2;
			}
			A_0.adler = A_0.u.a(A_0.adler, A_1, 0, A_2);
			if (num < 3)
			{
				return 0;
			}
			if (num > this.be - Deflate.a1)
			{
				num = this.be - Deflate.a1;
				sourceIndex = A_2 - num;
			}
			Array.Copy(A_1, sourceIndex, this.bh, 0, num);
			this.bu = num;
			this.bq = num;
			this.bl = (int)(this.bh[0] & byte.MaxValue);
			this.bl = ((this.bl << this.bp ^ (int)(this.bh[1] & byte.MaxValue)) & this.bo);
			for (int i = 0; i <= num - 3; i++)
			{
				this.bl = ((this.bl << this.bp ^ (int)(this.bh[i + 2] & byte.MaxValue)) & this.bo);
				this.bj[i & this.bg] = this.bk[this.bl];
				this.bk[this.bl] = (short)i;
			}
			return 0;
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00020504 File Offset: 0x0001F504
		internal int b(ZStream A_0, int A_1)
		{
			if (A_1 > 4 || A_1 < 0)
			{
				return -2;
			}
			if (A_0.next_out == null || (A_0.next_in == null && A_0.avail_in != 0) || (this.a5 == 666 && A_1 != 4))
			{
				A_0.msg = Deflate.a0[4];
				return -2;
			}
			if (A_0.avail_out == 0)
			{
				A_0.msg = Deflate.a0[7];
				return -5;
			}
			this.a4 = A_0;
			int num = this.bd;
			this.bd = A_1;
			if (this.a5 == 42)
			{
				int num2 = 8 + (this.bf - 8 << 4) << 8;
				int num3 = (this.b0 - 1 & 255) >> 1;
				if (num3 > 3)
				{
					num3 = 3;
				}
				num2 |= num3 << 6;
				if (this.bu != 0)
				{
					num2 |= 32;
				}
				num2 += 31 - num2 % 31;
				this.a5 = 113;
				this.c(num2);
				if (this.bu != 0)
				{
					this.c((int)SupportClass.URShift(A_0.adler, 16));
					this.c((int)(A_0.adler & 65535L));
				}
				A_0.adler = A_0.u.a(0L, null, 0, 0);
			}
			if (this.a9 != 0)
			{
				A_0.a();
				if (A_0.avail_out == 0)
				{
					this.bd = -1;
					return 0;
				}
			}
			else if (A_0.avail_in == 0 && A_1 <= num && A_1 != 4)
			{
				A_0.msg = Deflate.a0[7];
				return -5;
			}
			if (this.a5 == 666 && A_0.avail_in != 0)
			{
				A_0.msg = Deflate.a0[7];
				return -5;
			}
			if (A_0.avail_in != 0 || this.bw != 0 || (A_1 != 0 && this.a5 != 666))
			{
				int num4 = -1;
				switch (Deflate.az[this.b0].e)
				{
				case 0:
					num4 = this.b(A_1);
					break;
				case 1:
					num4 = this.f(A_1);
					break;
				case 2:
					num4 = this.d(A_1);
					break;
				}
				if (num4 == 2 || num4 == 3)
				{
					this.a5 = 666;
				}
				if (num4 == 0 || num4 == 2)
				{
					if (A_0.avail_out == 0)
					{
						this.bd = -1;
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
							for (int i = 0; i < this.bm; i++)
							{
								this.bk[i] = 0;
							}
						}
					}
					A_0.a();
					if (A_0.avail_out == 0)
					{
						this.bd = -1;
						return 0;
					}
				}
			}
			if (A_1 != 4)
			{
				return 0;
			}
			if (this.ba != 0)
			{
				return 1;
			}
			this.c((int)SupportClass.URShift(A_0.adler, 16));
			this.c((int)(A_0.adler & 65535L));
			A_0.a();
			this.ba = -1;
			if (this.a9 == 0)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x000207C8 File Offset: 0x0001F7C8
		static Deflate()
		{
			Deflate.az = new Deflate.a[10];
			Deflate.az[0] = new Deflate.a(0, 0, 0, 0, 0);
			Deflate.az[1] = new Deflate.a(4, 4, 8, 4, 1);
			Deflate.az[2] = new Deflate.a(4, 5, 16, 8, 1);
			Deflate.az[3] = new Deflate.a(4, 6, 32, 32, 1);
			Deflate.az[4] = new Deflate.a(4, 4, 16, 16, 2);
			Deflate.az[5] = new Deflate.a(8, 16, 32, 32, 2);
			Deflate.az[6] = new Deflate.a(8, 16, 128, 128, 2);
			Deflate.az[7] = new Deflate.a(8, 32, 128, 256, 2);
			Deflate.az[8] = new Deflate.a(32, 128, 258, 1024, 2);
			Deflate.az[9] = new Deflate.a(32, 258, 258, 4096, 2);
		}

		// Token: 0x0400041A RID: 1050
		private const int a = 9;

		// Token: 0x0400041B RID: 1051
		private const int b = -1;

		// Token: 0x0400041C RID: 1052
		private const int c = 15;

		// Token: 0x0400041D RID: 1053
		private const int d = 8;

		// Token: 0x0400041E RID: 1054
		private const int e = 0;

		// Token: 0x0400041F RID: 1055
		private const int f = 1;

		// Token: 0x04000420 RID: 1056
		private const int g = 2;

		// Token: 0x04000421 RID: 1057
		private const int h = 0;

		// Token: 0x04000422 RID: 1058
		private const int i = 1;

		// Token: 0x04000423 RID: 1059
		private const int j = 2;

		// Token: 0x04000424 RID: 1060
		private const int k = 3;

		// Token: 0x04000425 RID: 1061
		private const int l = 32;

		// Token: 0x04000426 RID: 1062
		private const int m = 1;

		// Token: 0x04000427 RID: 1063
		private const int n = 2;

		// Token: 0x04000428 RID: 1064
		private const int o = 0;

		// Token: 0x04000429 RID: 1065
		private const int p = 0;

		// Token: 0x0400042A RID: 1066
		private const int q = 1;

		// Token: 0x0400042B RID: 1067
		private const int r = 2;

		// Token: 0x0400042C RID: 1068
		private const int s = 3;

		// Token: 0x0400042D RID: 1069
		private const int t = 4;

		// Token: 0x0400042E RID: 1070
		private const int u = 0;

		// Token: 0x0400042F RID: 1071
		private const int v = 1;

		// Token: 0x04000430 RID: 1072
		private const int w = 2;

		// Token: 0x04000431 RID: 1073
		private const int x = -1;

		// Token: 0x04000432 RID: 1074
		private const int y = -2;

		// Token: 0x04000433 RID: 1075
		private const int z = -3;

		// Token: 0x04000434 RID: 1076
		private const int aa = -4;

		// Token: 0x04000435 RID: 1077
		private const int ab = -5;

		// Token: 0x04000436 RID: 1078
		private const int ac = -6;

		// Token: 0x04000437 RID: 1079
		private const int ad = 42;

		// Token: 0x04000438 RID: 1080
		private const int ae = 113;

		// Token: 0x04000439 RID: 1081
		private const int af = 666;

		// Token: 0x0400043A RID: 1082
		private const int ag = 8;

		// Token: 0x0400043B RID: 1083
		private const int ah = 0;

		// Token: 0x0400043C RID: 1084
		private const int ai = 1;

		// Token: 0x0400043D RID: 1085
		private const int aj = 2;

		// Token: 0x0400043E RID: 1086
		private const int ak = 0;

		// Token: 0x0400043F RID: 1087
		private const int al = 1;

		// Token: 0x04000440 RID: 1088
		private const int am = 2;

		// Token: 0x04000441 RID: 1089
		private const int an = 16;

		// Token: 0x04000442 RID: 1090
		private const int ao = 16;

		// Token: 0x04000443 RID: 1091
		private const int ap = 17;

		// Token: 0x04000444 RID: 1092
		private const int aq = 18;

		// Token: 0x04000445 RID: 1093
		private const int ar = 3;

		// Token: 0x04000446 RID: 1094
		private const int @as = 258;

		// Token: 0x04000447 RID: 1095
		private const int at = 15;

		// Token: 0x04000448 RID: 1096
		private const int au = 30;

		// Token: 0x04000449 RID: 1097
		private const int av = 19;

		// Token: 0x0400044A RID: 1098
		private const int aw = 29;

		// Token: 0x0400044B RID: 1099
		private const int ax = 256;

		// Token: 0x0400044C RID: 1100
		private const int ay = 256;

		// Token: 0x0400044D RID: 1101
		private static Deflate.a[] az;

		// Token: 0x0400044E RID: 1102
		private static readonly string[] a0 = new string[]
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

		// Token: 0x0400044F RID: 1103
		private static readonly int a1 = 262;

		// Token: 0x04000450 RID: 1104
		private static readonly int a2 = 286;

		// Token: 0x04000451 RID: 1105
		private static readonly int a3 = 2 * Deflate.a2 + 1;

		// Token: 0x04000452 RID: 1106
		internal ZStream a4;

		// Token: 0x04000453 RID: 1107
		internal int a5;

		// Token: 0x04000454 RID: 1108
		internal byte[] a6;

		// Token: 0x04000455 RID: 1109
		internal int a7;

		// Token: 0x04000456 RID: 1110
		internal int a8;

		// Token: 0x04000457 RID: 1111
		internal int a9;

		// Token: 0x04000458 RID: 1112
		internal int ba;

		// Token: 0x04000459 RID: 1113
		internal byte bb;

		// Token: 0x0400045A RID: 1114
		internal byte bc;

		// Token: 0x0400045B RID: 1115
		internal int bd;

		// Token: 0x0400045C RID: 1116
		internal int be;

		// Token: 0x0400045D RID: 1117
		internal int bf;

		// Token: 0x0400045E RID: 1118
		internal int bg;

		// Token: 0x0400045F RID: 1119
		internal byte[] bh;

		// Token: 0x04000460 RID: 1120
		internal int bi;

		// Token: 0x04000461 RID: 1121
		internal short[] bj;

		// Token: 0x04000462 RID: 1122
		internal short[] bk;

		// Token: 0x04000463 RID: 1123
		internal int bl;

		// Token: 0x04000464 RID: 1124
		internal int bm;

		// Token: 0x04000465 RID: 1125
		internal int bn;

		// Token: 0x04000466 RID: 1126
		internal int bo;

		// Token: 0x04000467 RID: 1127
		internal int bp;

		// Token: 0x04000468 RID: 1128
		internal int bq;

		// Token: 0x04000469 RID: 1129
		internal int br;

		// Token: 0x0400046A RID: 1130
		internal int bs;

		// Token: 0x0400046B RID: 1131
		internal int bt;

		// Token: 0x0400046C RID: 1132
		internal int bu;

		// Token: 0x0400046D RID: 1133
		internal int bv;

		// Token: 0x0400046E RID: 1134
		internal int bw;

		// Token: 0x0400046F RID: 1135
		internal int bx;

		// Token: 0x04000470 RID: 1136
		internal int by;

		// Token: 0x04000471 RID: 1137
		internal int bz;

		// Token: 0x04000472 RID: 1138
		internal int b0;

		// Token: 0x04000473 RID: 1139
		internal int b1;

		// Token: 0x04000474 RID: 1140
		internal int b2;

		// Token: 0x04000475 RID: 1141
		internal int b3;

		// Token: 0x04000476 RID: 1142
		internal short[] b4;

		// Token: 0x04000477 RID: 1143
		internal short[] b5;

		// Token: 0x04000478 RID: 1144
		internal short[] b6;

		// Token: 0x04000479 RID: 1145
		internal ck b7 = new ck();

		// Token: 0x0400047A RID: 1146
		internal ck b8 = new ck();

		// Token: 0x0400047B RID: 1147
		internal ck b9 = new ck();

		// Token: 0x0400047C RID: 1148
		internal short[] ca = new short[16];

		// Token: 0x0400047D RID: 1149
		internal int[] cb = new int[2 * Deflate.a2 + 1];

		// Token: 0x0400047E RID: 1150
		internal int cc;

		// Token: 0x0400047F RID: 1151
		internal int cd;

		// Token: 0x04000480 RID: 1152
		internal byte[] ce = new byte[2 * Deflate.a2 + 1];

		// Token: 0x04000481 RID: 1153
		internal int cf;

		// Token: 0x04000482 RID: 1154
		internal int cg;

		// Token: 0x04000483 RID: 1155
		internal int ch;

		// Token: 0x04000484 RID: 1156
		internal int ci;

		// Token: 0x04000485 RID: 1157
		internal int cj;

		// Token: 0x04000486 RID: 1158
		internal int ck;

		// Token: 0x04000487 RID: 1159
		internal int cl;

		// Token: 0x04000488 RID: 1160
		internal int cm;

		// Token: 0x04000489 RID: 1161
		internal short cn;

		// Token: 0x0400048A RID: 1162
		internal int co;

		// Token: 0x0200008E RID: 142
		internal class a
		{
			// Token: 0x06000547 RID: 1351 RVA: 0x00020941 File Offset: 0x0001F941
			internal a(int A_0, int A_1, int A_2, int A_3, int A_4)
			{
				this.a = A_0;
				this.b = A_1;
				this.c = A_2;
				this.d = A_3;
				this.e = A_4;
			}

			// Token: 0x0400048B RID: 1163
			internal int a;

			// Token: 0x0400048C RID: 1164
			internal int b;

			// Token: 0x0400048D RID: 1165
			internal int c;

			// Token: 0x0400048E RID: 1166
			internal int d;

			// Token: 0x0400048F RID: 1167
			internal int e;
		}
	}
}
