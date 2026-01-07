using System;
using System.IO;
using ComponentAce.Compression.Libs.bzip2;

// Token: 0x0200006F RID: 111
internal class ai : Stream
{
	// Token: 0x0600048D RID: 1165 RVA: 0x0001A464 File Offset: 0x00019464
	private static void o()
	{
		Console.Out.WriteLine("panic");
	}

	// Token: 0x0600048E RID: 1166 RVA: 0x0001A478 File Offset: 0x00019478
	private void n()
	{
		this.q = 0;
		for (int i = 0; i < 256; i++)
		{
			if (this.p[i])
			{
				this.r[this.q] = (char)i;
				this.s[i] = (char)this.q;
				this.q++;
			}
		}
	}

	// Token: 0x0600048F RID: 1167 RVA: 0x0001A4D4 File Offset: 0x000194D4
	protected internal static void a(char[] A_0, int[] A_1, int A_2, int A_3)
	{
		int[] array = new int[BZip2Constants_Fields.MAX_ALPHA_SIZE + 2];
		int[] array2 = new int[BZip2Constants_Fields.MAX_ALPHA_SIZE * 2];
		int[] array3 = new int[BZip2Constants_Fields.MAX_ALPHA_SIZE * 2];
		for (int i = 0; i < A_2; i++)
		{
			array2[i + 1] = ((A_1[i] == 0) ? 1 : A_1[i]) << 8;
		}
		for (;;)
		{
			int num = A_2;
			int j = 0;
			array[0] = 0;
			array2[0] = 0;
			array3[0] = -2;
			for (int i = 1; i <= A_2; i++)
			{
				array3[i] = -1;
				j++;
				array[j] = i;
				int num2 = j;
				int num3 = array[num2];
				while (array2[num3] < array2[array[num2 >> 1]])
				{
					array[num2] = array[num2 >> 1];
					num2 >>= 1;
				}
				array[num2] = num3;
			}
			if (j >= BZip2Constants_Fields.MAX_ALPHA_SIZE + 2)
			{
				global::ai.o();
			}
			while (j > 1)
			{
				int num4 = array[1];
				array[1] = array[j];
				j--;
				int num5 = 1;
				int num6 = array[num5];
				for (;;)
				{
					int num7 = num5 << 1;
					if (num7 > j)
					{
						break;
					}
					if (num7 < j && array2[array[num7 + 1]] < array2[array[num7]])
					{
						num7++;
					}
					if (array2[num6] < array2[array[num7]])
					{
						break;
					}
					array[num5] = array[num7];
					num5 = num7;
				}
				array[num5] = num6;
				int num8 = array[1];
				array[1] = array[j];
				j--;
				int num9 = 1;
				int num10 = array[num9];
				for (;;)
				{
					int num11 = num9 << 1;
					if (num11 > j)
					{
						break;
					}
					if (num11 < j && array2[array[num11 + 1]] < array2[array[num11]])
					{
						num11++;
					}
					if (array2[num10] < array2[array[num11]])
					{
						break;
					}
					array[num9] = array[num11];
					num9 = num11;
				}
				array[num9] = num10;
				num++;
				array3[num4] = (array3[num8] = num);
				array2[num] = ((array2[num4] & -256) + (array2[num8] & -256) | 1 + (((array2[num4] & 255) > (array2[num8] & 255)) ? (array2[num4] & 255) : (array2[num8] & 255)));
				array3[num] = -1;
				j++;
				array[j] = num;
				int num12 = j;
				int num13 = array[num12];
				while (array2[num13] < array2[array[num12 >> 1]])
				{
					array[num12] = array[num12 >> 1];
					num12 >>= 1;
				}
				array[num12] = num13;
			}
			if (num >= BZip2Constants_Fields.MAX_ALPHA_SIZE * 2)
			{
				global::ai.o();
			}
			bool flag = false;
			for (int i = 1; i <= A_2; i++)
			{
				int num14 = 0;
				int num15 = i;
				while (array3[num15] >= 0)
				{
					num15 = array3[num15];
					num14++;
				}
				A_0[i - 1] = (char)num14;
				if (num14 > A_3)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				break;
			}
			for (int i = 1; i < A_2; i++)
			{
				int num14 = array2[i] >> 8;
				num14 = 1 + num14 / 2;
				array2[i] = num14 << 8;
			}
		}
	}

	// Token: 0x06000490 RID: 1168 RVA: 0x0001A7C9 File Offset: 0x000197C9
	public ai(Stream A_0) : this(A_0, 9)
	{
	}

	// Token: 0x06000491 RID: 1169 RVA: 0x0001A7D4 File Offset: 0x000197D4
	public ai(Stream A_0, int A_1)
	{
		this.v = null;
		this.w = null;
		this.x = null;
		this.z = null;
		this.a(A_0);
		this.ac = 50;
		if (A_1 > 9)
		{
			A_1 = 9;
		}
		if (A_1 < 1)
		{
			A_1 = 1;
		}
		this.j = A_1;
		this.b();
		this.l();
		this.k();
	}

	// Token: 0x06000492 RID: 1170 RVA: 0x0001A8C8 File Offset: 0x000198C8
	public void c(int A_0)
	{
		int num = (256 + A_0) % 256;
		if (this.ah != -1)
		{
			if (this.ah != num)
			{
				this.m();
				this.ai = 1;
				this.ah = num;
				return;
			}
			this.ai++;
			if (this.ai > 254)
			{
				this.m();
				this.ah = -1;
				this.ai = 0;
				return;
			}
		}
		else
		{
			this.ah = num;
			this.ai++;
		}
	}

	// Token: 0x06000493 RID: 1171 RVA: 0x0001A94F File Offset: 0x0001994F
	public virtual void a(byte A_0)
	{
		this.c((int)A_0);
	}

	// Token: 0x06000494 RID: 1172 RVA: 0x0001A958 File Offset: 0x00019958
	private void m()
	{
		if (this.h >= this.am)
		{
			this.j();
			this.k();
			this.m();
			return;
		}
		this.p[this.ah] = true;
		for (int i = 0; i < this.ai; i++)
		{
			this.o.b((int)((ushort)this.ah));
		}
		switch (this.ai)
		{
		case 1:
			this.h++;
			this.v[this.h + 1] = (char)this.ah;
			return;
		case 2:
			this.h++;
			this.v[this.h + 1] = (char)this.ah;
			this.h++;
			this.v[this.h + 1] = (char)this.ah;
			return;
		case 3:
			this.h++;
			this.v[this.h + 1] = (char)this.ah;
			this.h++;
			this.v[this.h + 1] = (char)this.ah;
			this.h++;
			this.v[this.h + 1] = (char)this.ah;
			return;
		default:
			this.p[this.ai - 4] = true;
			this.h++;
			this.v[this.h + 1] = (char)this.ah;
			this.h++;
			this.v[this.h + 1] = (char)this.ah;
			this.h++;
			this.v[this.h + 1] = (char)this.ah;
			this.h++;
			this.v[this.h + 1] = (char)this.ah;
			this.h++;
			this.v[this.h + 1] = (char)(this.ai - 4);
			return;
		}
	}

	// Token: 0x06000495 RID: 1173 RVA: 0x0001AB7C File Offset: 0x00019B7C
	~ai()
	{
		this.Close();
	}

	// Token: 0x06000496 RID: 1174 RVA: 0x0001ABA8 File Offset: 0x00019BA8
	public virtual void u()
	{
		if (this.aj)
		{
			return;
		}
		if (this.ai > 0)
		{
			this.m();
		}
		this.ah = -1;
		this.j();
		this.i();
		this.aj = true;
		base.Close();
		this.an.Close();
	}

	// Token: 0x06000497 RID: 1175 RVA: 0x0001ABF8 File Offset: 0x00019BF8
	public virtual void p()
	{
		this.an.Flush();
	}

	// Token: 0x06000498 RID: 1176 RVA: 0x0001AC05 File Offset: 0x00019C05
	private void l()
	{
		this.l = 0;
		this.ag = 0;
		this.b(104);
		this.b(48 + this.j);
		this.al = 0;
	}

	// Token: 0x06000499 RID: 1177 RVA: 0x0001AC34 File Offset: 0x00019C34
	private void k()
	{
		this.o.b();
		this.h = -1;
		for (int i = 0; i < 256; i++)
		{
			this.p[i] = false;
		}
		this.am = BZip2Constants_Fields.baseBlockSize * this.j - 20;
	}

	// Token: 0x0600049A RID: 1178 RVA: 0x0001AC84 File Offset: 0x00019C84
	private void j()
	{
		this.ak = this.o.c();
		this.al = (this.al << 1 | global::t.a(this.al, 31));
		this.al ^= this.ak;
		this.c();
		this.b(49);
		this.b(65);
		this.b(89);
		this.b(38);
		this.b(83);
		this.b(89);
		this.a(this.ak);
		if (this.k)
		{
			this.c(1, 1);
			this.ag++;
		}
		else
		{
			this.c(1, 0);
		}
		this.f();
	}

	// Token: 0x0600049B RID: 1179 RVA: 0x0001AD44 File Offset: 0x00019D44
	private void i()
	{
		this.b(23);
		this.b(114);
		this.b(69);
		this.b(56);
		this.b(80);
		this.b(144);
		this.a(this.al);
		this.h();
	}

	// Token: 0x0600049C RID: 1180 RVA: 0x0001AD98 File Offset: 0x00019D98
	private void a(int[] A_0, char[] A_1, int A_2, int A_3, int A_4)
	{
		int num = 0;
		for (int i = A_2; i <= A_3; i++)
		{
			for (int j = 0; j < A_4; j++)
			{
				if ((int)A_1[j] == i)
				{
					A_0[j] = num;
					num++;
				}
			}
			num <<= 1;
		}
	}

	// Token: 0x0600049D RID: 1181 RVA: 0x0001ADD3 File Offset: 0x00019DD3
	private void a(Stream A_0)
	{
		this.an = A_0;
		this.n = 0;
		this.m = 0;
		this.l = 0;
	}

	// Token: 0x0600049E RID: 1182 RVA: 0x0001ADF4 File Offset: 0x00019DF4
	private void h()
	{
		while (this.n > 0)
		{
			int num = this.m >> 24;
			try
			{
				this.an.WriteByte((byte)num);
			}
			catch (IOException ex)
			{
				throw ex;
			}
			this.m <<= 8;
			this.n -= 8;
			this.l++;
		}
	}

	// Token: 0x0600049F RID: 1183 RVA: 0x0001AE64 File Offset: 0x00019E64
	private void c(int A_0, int A_1)
	{
		while (this.n >= 8)
		{
			int num = this.m >> 24;
			try
			{
				this.an.WriteByte((byte)num);
			}
			catch (IOException ex)
			{
				throw ex;
			}
			this.m <<= 8;
			this.n -= 8;
			this.l++;
		}
		this.m |= A_1 << 32 - this.n - A_0;
		this.n += A_0;
	}

	// Token: 0x060004A0 RID: 1184 RVA: 0x0001AF00 File Offset: 0x00019F00
	private void b(int A_0)
	{
		this.c(8, A_0);
	}

	// Token: 0x060004A1 RID: 1185 RVA: 0x0001AF0C File Offset: 0x00019F0C
	private void a(int A_0)
	{
		this.c(8, A_0 >> 24 & 255);
		this.c(8, A_0 >> 16 & 255);
		this.c(8, A_0 >> 8 & 255);
		this.c(8, A_0 & 255);
	}

	// Token: 0x060004A2 RID: 1186 RVA: 0x0001AF59 File Offset: 0x00019F59
	private void b(int A_0, int A_1)
	{
		this.c(A_0, A_1);
	}

	// Token: 0x060004A3 RID: 1187 RVA: 0x0001AF64 File Offset: 0x00019F64
	private void g()
	{
		char[][] array = new char[BZip2Constants_Fields.N_GROUPS][];
		for (int i = 0; i < BZip2Constants_Fields.N_GROUPS; i++)
		{
			array[i] = new char[BZip2Constants_Fields.MAX_ALPHA_SIZE];
		}
		int num = 0;
		int num2 = this.q + 2;
		for (int j = 0; j < BZip2Constants_Fields.N_GROUPS; j++)
		{
			for (int k = 0; k < num2; k++)
			{
				array[j][k] = (char)global::t.a(15L);
			}
		}
		if (this.aa <= 0)
		{
			global::ai.o();
		}
		int num3;
		if (this.aa < 200)
		{
			num3 = 2;
		}
		else if (this.aa < 600)
		{
			num3 = 3;
		}
		else if (this.aa < 1200)
		{
			num3 = 4;
		}
		else if (this.aa < 2400)
		{
			num3 = 5;
		}
		else
		{
			num3 = 6;
		}
		int l = num3;
		int num4 = this.aa;
		int m = 0;
		while (l > 0)
		{
			int num5 = num4 / l;
			int num6 = m - 1;
			int num7 = 0;
			while (num7 < num5 && num6 < num2 - 1)
			{
				num6++;
				num7 += this.ab[num6];
			}
			if (num6 > m && l != num3 && l != 1 && (num3 - l) % 2 == 1)
			{
				num7 -= this.ab[num6];
				num6--;
			}
			for (int k = 0; k < num2; k++)
			{
				if (k >= m && k <= num6)
				{
					array[l - 1][k] = (char)global::t.a(0L);
				}
				else
				{
					array[l - 1][k] = (char)global::t.a(15L);
				}
			}
			l--;
			m = num6 + 1;
			num4 -= num7;
		}
		int[][] array2 = new int[BZip2Constants_Fields.N_GROUPS][];
		for (int n = 0; n < BZip2Constants_Fields.N_GROUPS; n++)
		{
			array2[n] = new int[BZip2Constants_Fields.MAX_ALPHA_SIZE];
		}
		int[] array3 = new int[BZip2Constants_Fields.N_GROUPS];
		short[] array4 = new short[BZip2Constants_Fields.N_GROUPS];
		for (int num8 = 0; num8 < BZip2Constants_Fields.N_ITERS; num8++)
		{
			for (int j = 0; j < num3; j++)
			{
				array3[j] = 0;
			}
			for (int j = 0; j < num3; j++)
			{
				for (int k = 0; k < num2; k++)
				{
					array2[j][k] = 0;
				}
			}
			num = 0;
			int num9 = 0;
			int num6;
			for (m = 0; m < this.aa; m = num6 + 1)
			{
				num6 = m + BZip2Constants_Fields.G_SIZE - 1;
				if (num6 >= this.aa)
				{
					num6 = this.aa - 1;
				}
				for (int j = 0; j < num3; j++)
				{
					array4[j] = 0;
				}
				if (num3 == 6)
				{
					short num15;
					short num14;
					short num13;
					short num12;
					short num11;
					short num10 = num11 = (num12 = (num13 = (num14 = (num15 = 0))));
					for (int num16 = m; num16 <= num6; num16++)
					{
						short num17 = this.y[num16];
						num11 += (short)array[0][(int)num17];
						num10 += (short)array[1][(int)num17];
						num12 += (short)array[2][(int)num17];
						num13 += (short)array[3][(int)num17];
						num14 += (short)array[4][(int)num17];
						num15 += (short)array[5][(int)num17];
					}
					array4[0] = num11;
					array4[1] = num10;
					array4[2] = num12;
					array4[3] = num13;
					array4[4] = num14;
					array4[5] = num15;
				}
				else
				{
					for (int num16 = m; num16 <= num6; num16++)
					{
						short num18 = this.y[num16];
						for (int j = 0; j < num3; j++)
						{
							short[] array5 = array4;
							int num19 = j;
							array5[num19] += (short)array[j][(int)num18];
						}
					}
				}
				int num20 = 999999999;
				int num21 = -1;
				for (int j = 0; j < num3; j++)
				{
					if ((int)array4[j] < num20)
					{
						num20 = (int)array4[j];
						num21 = j;
					}
				}
				num9 += num20;
				array3[num21]++;
				this.t[num] = (char)num21;
				num++;
				for (int num16 = m; num16 <= num6; num16++)
				{
					array2[num21][(int)this.y[num16]]++;
				}
			}
			for (int j = 0; j < num3; j++)
			{
				global::ai.a(array[j], array2[j], num2, 20);
			}
		}
		if (num3 >= 8)
		{
			global::ai.o();
		}
		if (num >= 32768 || num > 2 + 900000 / BZip2Constants_Fields.G_SIZE)
		{
			global::ai.o();
		}
		char[] array6 = new char[BZip2Constants_Fields.N_GROUPS];
		for (int num16 = 0; num16 < num3; num16++)
		{
			array6[num16] = (char)num16;
		}
		for (int num16 = 0; num16 < num; num16++)
		{
			char c = this.t[num16];
			int num22 = 0;
			char c2 = array6[num22];
			while (c != c2)
			{
				num22++;
				char c3 = c2;
				c2 = array6[num22];
				array6[num22] = c3;
			}
			array6[0] = c2;
			this.u[num16] = (char)num22;
		}
		int[][] array7 = new int[BZip2Constants_Fields.N_GROUPS][];
		for (int num23 = 0; num23 < BZip2Constants_Fields.N_GROUPS; num23++)
		{
			array7[num23] = new int[BZip2Constants_Fields.MAX_ALPHA_SIZE];
		}
		for (int j = 0; j < num3; j++)
		{
			int num24 = 32;
			int num25 = 0;
			for (int num16 = 0; num16 < num2; num16++)
			{
				if ((int)array[j][num16] > num25)
				{
					num25 = (int)array[j][num16];
				}
				if ((int)array[j][num16] < num24)
				{
					num24 = (int)array[j][num16];
				}
			}
			if (num25 > 20)
			{
				global::ai.o();
			}
			if (num24 < 1)
			{
				global::ai.o();
			}
			this.a(array7[j], array[j], num24, num25, num2);
		}
		bool[] array8 = new bool[16];
		for (int num16 = 0; num16 < 16; num16++)
		{
			array8[num16] = false;
			for (int num22 = 0; num22 < 16; num22++)
			{
				if (this.p[num16 * 16 + num22])
				{
					array8[num16] = true;
				}
			}
		}
		for (int num16 = 0; num16 < 16; num16++)
		{
			if (array8[num16])
			{
				this.c(1, 1);
			}
			else
			{
				this.c(1, 0);
			}
		}
		for (int num16 = 0; num16 < 16; num16++)
		{
			if (array8[num16])
			{
				for (int num22 = 0; num22 < 16; num22++)
				{
					if (this.p[num16 * 16 + num22])
					{
						this.c(1, 1);
					}
					else
					{
						this.c(1, 0);
					}
				}
			}
		}
		this.c(3, num3);
		this.c(15, num);
		for (int num16 = 0; num16 < num; num16++)
		{
			for (int num22 = 0; num22 < (int)this.u[num16]; num22++)
			{
				this.c(1, 1);
			}
			this.c(1, 0);
		}
		for (int j = 0; j < num3; j++)
		{
			int num26 = (int)array[j][0];
			this.c(5, num26);
			for (int num16 = 0; num16 < num2; num16++)
			{
				while (num26 < (int)array[j][num16])
				{
					this.c(2, 2);
					num26++;
				}
				while (num26 > (int)array[j][num16])
				{
					this.c(2, 3);
					num26--;
				}
				this.c(1, 0);
			}
		}
		int num27 = 0;
		m = 0;
		while (m < this.aa)
		{
			int num6 = m + BZip2Constants_Fields.G_SIZE - 1;
			if (num6 >= this.aa)
			{
				num6 = this.aa - 1;
			}
			for (int num16 = m; num16 <= num6; num16++)
			{
				this.c((int)array[(int)this.t[num27]][(int)this.y[num16]], array7[(int)this.t[num27]][(int)this.y[num16]]);
			}
			m = num6 + 1;
			num27++;
		}
		if (num27 != num)
		{
			global::ai.o();
		}
	}

	// Token: 0x060004A4 RID: 1188 RVA: 0x0001B6C1 File Offset: 0x0001A6C1
	private void f()
	{
		this.b(24, this.i);
		this.a();
		this.g();
	}

	// Token: 0x060004A5 RID: 1189 RVA: 0x0001B6E0 File Offset: 0x0001A6E0
	private void c(int A_0, int A_1, int A_2)
	{
		int num = A_1 - A_0 + 1;
		if (num < 2)
		{
			return;
		}
		int i = 0;
		while (this.ao[i] < num)
		{
			i++;
		}
		for (i--; i >= 0; i--)
		{
			int num2 = this.ao[i];
			int j = A_0 + num2;
			while (j <= A_1)
			{
				int num3 = this.x[j];
				int num4 = j;
				while (this.a(this.x[num4 - num2] + A_2, num3 + A_2))
				{
					this.x[num4] = this.x[num4 - num2];
					num4 -= num2;
					if (num4 <= A_0 + num2 - 1)
					{
						break;
					}
				}
				this.x[num4] = num3;
				j++;
				if (j > A_1)
				{
					break;
				}
				num3 = this.x[j];
				num4 = j;
				while (this.a(this.x[num4 - num2] + A_2, num3 + A_2))
				{
					this.x[num4] = this.x[num4 - num2];
					num4 -= num2;
					if (num4 <= A_0 + num2 - 1)
					{
						break;
					}
				}
				this.x[num4] = num3;
				j++;
				if (j > A_1)
				{
					break;
				}
				num3 = this.x[j];
				num4 = j;
				while (this.a(this.x[num4 - num2] + A_2, num3 + A_2))
				{
					this.x[num4] = this.x[num4 - num2];
					num4 -= num2;
					if (num4 <= A_0 + num2 - 1)
					{
						break;
					}
				}
				this.x[num4] = num3;
				j++;
				if (this.ad > this.ae && this.af)
				{
					return;
				}
			}
		}
	}

	// Token: 0x060004A6 RID: 1190 RVA: 0x0001B85C File Offset: 0x0001A85C
	private void b(int A_0, int A_1, int A_2)
	{
		while (A_2 > 0)
		{
			int num = this.x[A_0];
			this.x[A_0] = this.x[A_1];
			this.x[A_1] = num;
			A_0++;
			A_1++;
			A_2--;
		}
	}

	// Token: 0x060004A7 RID: 1191 RVA: 0x0001B8A4 File Offset: 0x0001A8A4
	private char a(char A_0, char A_1, char A_2)
	{
		if (A_0 > A_1)
		{
			char c = A_0;
			A_0 = A_1;
			A_1 = c;
		}
		if (A_1 > A_2)
		{
			char c = A_1;
			A_1 = A_2;
			A_2 = c;
		}
		if (A_0 > A_1)
		{
			A_1 = A_0;
		}
		return A_1;
	}

	// Token: 0x060004A8 RID: 1192 RVA: 0x0001B8D4 File Offset: 0x0001A8D4
	private void a(int A_0, int A_1, int A_2)
	{
		ai.a[] array = new ai.a[1000];
		for (int i = 0; i < 1000; i++)
		{
			array[i] = new ai.a();
		}
		int j = 0;
		array[j].a = A_0;
		array[j].b = A_1;
		array[j].c = A_2;
		j++;
		while (j > 0)
		{
			if (j >= 1000)
			{
				global::ai.o();
			}
			j--;
			int num = array[j].a;
			int num2 = array[j].b;
			int num3 = array[j].c;
			if (num2 - num < 20 || num3 > 10)
			{
				this.c(num, num2, num3);
				if (this.ad > this.ae && this.af)
				{
					return;
				}
			}
			else
			{
				int num4 = (int)this.a(this.v[this.x[num] + num3 + 1], this.v[this.x[num2] + num3 + 1], this.v[this.x[num + num2 >> 1] + num3 + 1]);
				int k;
				int num5 = k = num;
				int num7;
				int num6 = num7 = num2;
				for (;;)
				{
					if (k <= num7)
					{
						int num8 = (int)this.v[this.x[k] + num3 + 1] - num4;
						if (num8 == 0)
						{
							int num9 = this.x[k];
							this.x[k] = this.x[num5];
							this.x[num5] = num9;
							num5++;
							k++;
							continue;
						}
						if (num8 <= 0)
						{
							k++;
							continue;
						}
					}
					while (k <= num7)
					{
						int num8 = (int)this.v[this.x[num7] + num3 + 1] - num4;
						if (num8 == 0)
						{
							int num10 = this.x[num7];
							this.x[num7] = this.x[num6];
							this.x[num6] = num10;
							num6--;
							num7--;
						}
						else
						{
							if (num8 < 0)
							{
								break;
							}
							num7--;
						}
					}
					if (k > num7)
					{
						break;
					}
					int num11 = this.x[k];
					this.x[k] = this.x[num7];
					this.x[num7] = num11;
					k++;
					num7--;
				}
				if (num6 < num5)
				{
					array[j].a = num;
					array[j].b = num2;
					array[j].c = num3 + 1;
					j++;
				}
				else
				{
					int num8 = (num5 - num < k - num5) ? (num5 - num) : (k - num5);
					this.b(num, k - num8, num8);
					int num12 = (num2 - num6 < num6 - num7) ? (num2 - num6) : (num6 - num7);
					this.b(k, num2 - num12 + 1, num12);
					num8 = num + k - num5 - 1;
					num12 = num2 - (num6 - num7) + 1;
					array[j].a = num;
					array[j].b = num8;
					array[j].c = num3;
					j++;
					array[j].a = num8 + 1;
					array[j].b = num12 - 1;
					array[j].c = num3 + 1;
					j++;
					array[j].a = num12;
					array[j].b = num2;
					array[j].c = num3;
					j++;
				}
			}
		}
	}

	// Token: 0x060004A9 RID: 1193 RVA: 0x0001BC10 File Offset: 0x0001AC10
	private void e()
	{
		int[] array = new int[256];
		int[] array2 = new int[256];
		bool[] array3 = new bool[256];
		for (int i = 0; i < BZip2Constants_Fields.NUM_OVERSHOOT_BYTES; i++)
		{
			this.v[this.h + i + 2] = this.v[i % (this.h + 1) + 1];
		}
		for (int i = 0; i <= this.h + BZip2Constants_Fields.NUM_OVERSHOOT_BYTES; i++)
		{
			this.w[i] = 0;
		}
		this.v[0] = this.v[this.h + 1];
		if (this.h < 4000)
		{
			for (int i = 0; i <= this.h; i++)
			{
				this.x[i] = i;
			}
			this.af = false;
			this.ad = (this.ae = 0);
			this.c(0, this.h, 0);
			return;
		}
		int num = 0;
		for (int i = 0; i <= 255; i++)
		{
			array3[i] = false;
		}
		for (int i = 0; i <= 65536; i++)
		{
			this.z[i] = 0;
		}
		int num2 = (int)this.v[0];
		for (int i = 0; i <= this.h; i++)
		{
			int num3 = (int)this.v[i + 1];
			this.z[(num2 << 8) + num3]++;
			num2 = num3;
		}
		for (int i = 1; i <= 65536; i++)
		{
			this.z[i] += this.z[i - 1];
		}
		num2 = (int)this.v[1];
		int j;
		for (int i = 0; i < this.h; i++)
		{
			int num3 = (int)this.v[i + 2];
			j = (num2 << 8) + num3;
			num2 = num3;
			this.z[j]--;
			this.x[this.z[j]] = i;
		}
		j = (int)(((int)this.v[this.h + 1] << 8) + this.v[1]);
		this.z[j]--;
		this.x[this.z[j]] = this.h;
		for (int i = 0; i <= 255; i++)
		{
			array[i] = i;
		}
		int num4 = 1;
		do
		{
			num4 = 3 * num4 + 1;
		}
		while (num4 <= 256);
		do
		{
			num4 /= 3;
			for (int i = num4; i <= 255; i++)
			{
				int num5 = array[i];
				j = i;
				while (this.z[array[j - num4] + 1 << 8] - this.z[array[j - num4] << 8] > this.z[num5 + 1 << 8] - this.z[num5 << 8])
				{
					array[j] = array[j - num4];
					j -= num4;
					if (j <= num4 - 1)
					{
						break;
					}
				}
				array[j] = num5;
			}
		}
		while (num4 != 1);
		for (int i = 0; i <= 255; i++)
		{
			int num6 = array[i];
			for (j = 0; j <= 255; j++)
			{
				int num7 = (num6 << 8) + j;
				if ((this.z[num7] & 2097152) != 2097152)
				{
					int num8 = this.z[num7] & global::ai.g;
					int num9 = (this.z[num7 + 1] & global::ai.g) - 1;
					if (num9 > num8)
					{
						this.a(num8, num9, 2);
						num += num9 - num8 + 1;
						if (this.ad > this.ae && this.af)
						{
							return;
						}
					}
					this.z[num7] |= 2097152;
				}
			}
			array3[num6] = true;
			if (i < 255)
			{
				int num10 = this.z[num6 << 8] & global::ai.g;
				int num11 = (this.z[num6 + 1 << 8] & global::ai.g) - num10;
				int num12 = 0;
				while (num11 >> num12 > 65534)
				{
					num12++;
				}
				for (j = 0; j < num11; j++)
				{
					int num13 = this.x[num10 + j];
					int num14 = j >> num12;
					this.w[num13] = num14;
					if (num13 < BZip2Constants_Fields.NUM_OVERSHOOT_BYTES)
					{
						this.w[num13 + this.h + 1] = num14;
					}
				}
				if (num11 - 1 >> num12 > 65535)
				{
					global::ai.o();
				}
			}
			for (j = 0; j <= 255; j++)
			{
				array2[j] = (this.z[(j << 8) + num6] & global::ai.g);
			}
			for (j = (this.z[num6 << 8] & global::ai.g); j < (this.z[num6 + 1 << 8] & global::ai.g); j++)
			{
				num2 = (int)this.v[this.x[j]];
				if (!array3[num2])
				{
					this.x[array2[num2]] = ((this.x[j] == 0) ? this.h : (this.x[j] - 1));
					array2[num2]++;
				}
			}
			for (j = 0; j <= 255; j++)
			{
				this.z[(j << 8) + num6] |= 2097152;
			}
		}
	}

	// Token: 0x060004AA RID: 1194 RVA: 0x0001C148 File Offset: 0x0001B148
	private void d()
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < 256; i++)
		{
			this.p[i] = false;
		}
		for (int i = 0; i <= this.h; i++)
		{
			if (num == 0)
			{
				num = (int)((ushort)BZip2Constants_Fields.rNums[num2]);
				num2++;
				if (num2 == 512)
				{
					num2 = 0;
				}
			}
			num--;
			char[] array = this.v;
			int num3 = i + 1;
			array[num3] ^= ((num == 1) ? '\u0001' : '\0');
			char[] array2 = this.v;
			int num4 = i + 1;
			array2[num4] &= 'ÿ';
			this.p[(int)this.v[i + 1]] = true;
		}
	}

	// Token: 0x060004AB RID: 1195 RVA: 0x0001C1FC File Offset: 0x0001B1FC
	private void c()
	{
		this.ae = this.ac * this.h;
		this.ad = 0;
		this.k = false;
		this.af = true;
		this.e();
		if (this.ad > this.ae && this.af)
		{
			this.d();
			this.ae = (this.ad = 0);
			this.k = true;
			this.af = false;
			this.e();
		}
		this.i = -1;
		for (int i = 0; i <= this.h; i++)
		{
			if (this.x[i] == 0)
			{
				this.i = i;
				break;
			}
		}
		if (this.i == -1)
		{
			global::ai.o();
		}
	}

	// Token: 0x060004AC RID: 1196 RVA: 0x0001C2B0 File Offset: 0x0001B2B0
	private bool a(int A_0, int A_1)
	{
		char c = this.v[A_0 + 1];
		char c2 = this.v[A_1 + 1];
		if (c != c2)
		{
			return c > c2;
		}
		A_0++;
		A_1++;
		c = this.v[A_0 + 1];
		c2 = this.v[A_1 + 1];
		if (c != c2)
		{
			return c > c2;
		}
		A_0++;
		A_1++;
		c = this.v[A_0 + 1];
		c2 = this.v[A_1 + 1];
		if (c != c2)
		{
			return c > c2;
		}
		A_0++;
		A_1++;
		c = this.v[A_0 + 1];
		c2 = this.v[A_1 + 1];
		if (c != c2)
		{
			return c > c2;
		}
		A_0++;
		A_1++;
		c = this.v[A_0 + 1];
		c2 = this.v[A_1 + 1];
		if (c != c2)
		{
			return c > c2;
		}
		A_0++;
		A_1++;
		c = this.v[A_0 + 1];
		c2 = this.v[A_1 + 1];
		if (c != c2)
		{
			return c > c2;
		}
		A_0++;
		A_1++;
		int num = this.h + 1;
		int num2;
		int num3;
		for (;;)
		{
			c = this.v[A_0 + 1];
			c2 = this.v[A_1 + 1];
			if (c != c2)
			{
				break;
			}
			num2 = this.w[A_0];
			num3 = this.w[A_1];
			if (num2 != num3)
			{
				goto Block_8;
			}
			A_0++;
			A_1++;
			c = this.v[A_0 + 1];
			c2 = this.v[A_1 + 1];
			if (c != c2)
			{
				goto Block_9;
			}
			num2 = this.w[A_0];
			num3 = this.w[A_1];
			if (num2 != num3)
			{
				goto Block_10;
			}
			A_0++;
			A_1++;
			c = this.v[A_0 + 1];
			c2 = this.v[A_1 + 1];
			if (c != c2)
			{
				goto Block_11;
			}
			num2 = this.w[A_0];
			num3 = this.w[A_1];
			if (num2 != num3)
			{
				goto Block_12;
			}
			A_0++;
			A_1++;
			c = this.v[A_0 + 1];
			c2 = this.v[A_1 + 1];
			if (c != c2)
			{
				goto Block_13;
			}
			num2 = this.w[A_0];
			num3 = this.w[A_1];
			if (num2 != num3)
			{
				goto Block_14;
			}
			A_0++;
			A_1++;
			if (A_0 > this.h)
			{
				A_0 -= this.h;
				A_0--;
			}
			if (A_1 > this.h)
			{
				A_1 -= this.h;
				A_1--;
			}
			num -= 4;
			this.ad++;
			if (num < 0)
			{
				return false;
			}
		}
		return c > c2;
		Block_8:
		return num2 > num3;
		Block_9:
		return c > c2;
		Block_10:
		return num2 > num3;
		Block_11:
		return c > c2;
		Block_12:
		return num2 > num3;
		Block_13:
		return c > c2;
		Block_14:
		return num2 > num3;
	}

	// Token: 0x060004AD RID: 1197 RVA: 0x0001C524 File Offset: 0x0001B524
	private void b()
	{
		int num = BZip2Constants_Fields.baseBlockSize * this.j;
		this.v = new char[num + 1 + BZip2Constants_Fields.NUM_OVERSHOOT_BYTES];
		this.w = new int[num + BZip2Constants_Fields.NUM_OVERSHOOT_BYTES];
		this.x = new int[num];
		this.z = new int[65537];
		if (this.v != null && this.w != null && this.x != null)
		{
			int[] array = this.z;
		}
		this.y = new short[2 * num];
	}

	// Token: 0x060004AE RID: 1198 RVA: 0x0001C5B0 File Offset: 0x0001B5B0
	private void a()
	{
		char[] array = new char[256];
		this.n();
		int num = this.q + 1;
		for (int i = 0; i <= num; i++)
		{
			this.ab[i] = 0;
		}
		int num2 = 0;
		int num3 = 0;
		for (int i = 0; i < this.q; i++)
		{
			array[i] = (char)i;
		}
		for (int i = 0; i <= this.h; i++)
		{
			char c = this.s[(int)this.v[this.x[i]]];
			int num4 = 0;
			char c2 = array[num4];
			while (c != c2)
			{
				num4++;
				char c3 = c2;
				c2 = array[num4];
				array[num4] = c3;
			}
			array[0] = c2;
			if (num4 == 0)
			{
				num3++;
			}
			else
			{
				if (num3 > 0)
				{
					num3--;
					for (;;)
					{
						switch (num3 % 2)
						{
						case 0:
							this.y[num2] = (short)BZip2Constants_Fields.RUNA;
							num2++;
							this.ab[BZip2Constants_Fields.RUNA]++;
							break;
						case 1:
							this.y[num2] = (short)BZip2Constants_Fields.RUNB;
							num2++;
							this.ab[BZip2Constants_Fields.RUNB]++;
							break;
						}
						if (num3 < 2)
						{
							break;
						}
						num3 = (num3 - 2) / 2;
					}
					num3 = 0;
				}
				this.y[num2] = (short)(num4 + 1);
				num2++;
				this.ab[num4 + 1]++;
			}
		}
		if (num3 > 0)
		{
			num3--;
			for (;;)
			{
				switch (num3 % 2)
				{
				case 0:
					this.y[num2] = (short)BZip2Constants_Fields.RUNA;
					num2++;
					this.ab[BZip2Constants_Fields.RUNA]++;
					break;
				case 1:
					this.y[num2] = (short)BZip2Constants_Fields.RUNB;
					num2++;
					this.ab[BZip2Constants_Fields.RUNB]++;
					break;
				}
				if (num3 < 2)
				{
					break;
				}
				num3 = (num3 - 2) / 2;
			}
		}
		this.y[num2] = (short)num;
		num2++;
		this.ab[num]++;
		this.aa = num2;
	}

	// Token: 0x060004AF RID: 1199 RVA: 0x0001C807 File Offset: 0x0001B807
	public virtual long a(long A_0, SeekOrigin A_1)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004B0 RID: 1200 RVA: 0x0001C80E File Offset: 0x0001B80E
	public virtual void a(long A_0)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004B1 RID: 1201 RVA: 0x0001C815 File Offset: 0x0001B815
	public virtual int b(byte[] A_0, int A_1, int A_2)
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004B2 RID: 1202 RVA: 0x0001C81C File Offset: 0x0001B81C
	public virtual void a(byte[] A_0, int A_1, int A_2)
	{
		for (int i = A_1; i < A_2; i++)
		{
			this.c((int)A_0[i]);
		}
	}

	// Token: 0x060004B3 RID: 1203 RVA: 0x0001C83E File Offset: 0x0001B83E
	public virtual bool r()
	{
		return false;
	}

	// Token: 0x060004B4 RID: 1204 RVA: 0x0001C841 File Offset: 0x0001B841
	public virtual bool q()
	{
		return false;
	}

	// Token: 0x060004B5 RID: 1205 RVA: 0x0001C844 File Offset: 0x0001B844
	public virtual bool s()
	{
		return false;
	}

	// Token: 0x060004B6 RID: 1206 RVA: 0x0001C847 File Offset: 0x0001B847
	public virtual long t()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004B7 RID: 1207 RVA: 0x0001C84E File Offset: 0x0001B84E
	public virtual long v()
	{
		throw new NotImplementedException();
	}

	// Token: 0x060004B8 RID: 1208 RVA: 0x0001C855 File Offset: 0x0001B855
	public virtual void b(long A_0)
	{
	}

	// Token: 0x04000381 RID: 897
	protected internal const int a = 2097152;

	// Token: 0x04000382 RID: 898
	protected internal const int b = 15;

	// Token: 0x04000383 RID: 899
	protected internal const int c = 0;

	// Token: 0x04000384 RID: 900
	protected internal const int d = 20;

	// Token: 0x04000385 RID: 901
	protected internal const int e = 10;

	// Token: 0x04000386 RID: 902
	protected internal const int f = 1000;

	// Token: 0x04000387 RID: 903
	protected internal static readonly int g = -2097153;

	// Token: 0x04000388 RID: 904
	internal int h;

	// Token: 0x04000389 RID: 905
	internal int i;

	// Token: 0x0400038A RID: 906
	internal int j;

	// Token: 0x0400038B RID: 907
	internal bool k;

	// Token: 0x0400038C RID: 908
	internal int l;

	// Token: 0x0400038D RID: 909
	internal int m;

	// Token: 0x0400038E RID: 910
	internal int n;

	// Token: 0x0400038F RID: 911
	internal a0 o = new a0();

	// Token: 0x04000390 RID: 912
	private bool[] p = new bool[256];

	// Token: 0x04000391 RID: 913
	private int q;

	// Token: 0x04000392 RID: 914
	private char[] r = new char[256];

	// Token: 0x04000393 RID: 915
	private char[] s = new char[256];

	// Token: 0x04000394 RID: 916
	private char[] t = new char[BZip2Constants_Fields.MAX_SELECTORS];

	// Token: 0x04000395 RID: 917
	private char[] u = new char[BZip2Constants_Fields.MAX_SELECTORS];

	// Token: 0x04000396 RID: 918
	private char[] v;

	// Token: 0x04000397 RID: 919
	private int[] w;

	// Token: 0x04000398 RID: 920
	private int[] x;

	// Token: 0x04000399 RID: 921
	private short[] y;

	// Token: 0x0400039A RID: 922
	private int[] z;

	// Token: 0x0400039B RID: 923
	private int aa;

	// Token: 0x0400039C RID: 924
	private int[] ab = new int[BZip2Constants_Fields.MAX_ALPHA_SIZE];

	// Token: 0x0400039D RID: 925
	private int ac;

	// Token: 0x0400039E RID: 926
	private int ad;

	// Token: 0x0400039F RID: 927
	private int ae;

	// Token: 0x040003A0 RID: 928
	private bool af;

	// Token: 0x040003A1 RID: 929
	private int ag;

	// Token: 0x040003A2 RID: 930
	private int ah = -1;

	// Token: 0x040003A3 RID: 931
	private int ai;

	// Token: 0x040003A4 RID: 932
	internal bool aj;

	// Token: 0x040003A5 RID: 933
	private int ak;

	// Token: 0x040003A6 RID: 934
	private int al;

	// Token: 0x040003A7 RID: 935
	private int am;

	// Token: 0x040003A8 RID: 936
	private Stream an;

	// Token: 0x040003A9 RID: 937
	private int[] ao = new int[]
	{
		1,
		4,
		13,
		40,
		121,
		364,
		1093,
		3280,
		9841,
		29524,
		88573,
		265720,
		797161,
		2391484
	};

	// Token: 0x02000070 RID: 112
	private class a
	{
		// Token: 0x040003AA RID: 938
		internal int a;

		// Token: 0x040003AB RID: 939
		internal int b;

		// Token: 0x040003AC RID: 940
		internal int c;
	}
}
