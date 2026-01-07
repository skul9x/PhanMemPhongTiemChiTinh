using System;
using System.IO;
using ComponentAce.Compression.Libs.bzip2;

// Token: 0x02000071 RID: 113
internal class bc : Stream
{
	// Token: 0x060004BB RID: 1211 RVA: 0x0001C86C File Offset: 0x0001B86C
	private void z()
	{
		for (int i = 0; i < BZip2Constants_Fields.N_GROUPS; i++)
		{
			this.x[i] = new int[BZip2Constants_Fields.MAX_ALPHA_SIZE];
		}
		for (int j = 0; j < BZip2Constants_Fields.N_GROUPS; j++)
		{
			this.y[j] = new int[BZip2Constants_Fields.MAX_ALPHA_SIZE];
		}
		for (int k = 0; k < BZip2Constants_Fields.N_GROUPS; k++)
		{
			this.z[k] = new int[BZip2Constants_Fields.MAX_ALPHA_SIZE];
		}
	}

	// Token: 0x060004BC RID: 1212 RVA: 0x0001C8E0 File Offset: 0x0001B8E0
	private void c(int A_0)
	{
		if (0 <= A_0 && A_0 <= 9 && 0 <= this.j)
		{
			int num = this.j;
		}
		this.j = A_0;
		if (A_0 == 0)
		{
			return;
		}
		int num2 = BZip2Constants_Fields.baseBlockSize * A_0;
		this.v = new char[num2];
		this.u = new int[num2];
	}

	// Token: 0x060004BD RID: 1213 RVA: 0x0001C934 File Offset: 0x0001B934
	private static void y()
	{
		Console.Out.WriteLine("CRC Error");
	}

	// Token: 0x060004BE RID: 1214 RVA: 0x0001C945 File Offset: 0x0001B945
	private static void x()
	{
		bc.y();
	}

	// Token: 0x060004BF RID: 1215 RVA: 0x0001C94C File Offset: 0x0001B94C
	private static void w()
	{
		bc.y();
	}

	// Token: 0x060004C0 RID: 1216 RVA: 0x0001C953 File Offset: 0x0001B953
	private static void v()
	{
		bc.y();
	}

	// Token: 0x060004C1 RID: 1217 RVA: 0x0001C95C File Offset: 0x0001B95C
	private void u()
	{
		this.p = 0;
		for (int i = 0; i < 256; i++)
		{
			if (this.o[i])
			{
				this.q[this.p] = (char)i;
				this.r[i] = (char)this.p;
				this.p++;
			}
		}
	}

	// Token: 0x060004C2 RID: 1218 RVA: 0x0001C9B8 File Offset: 0x0001B9B8
	public bc(Stream A_0)
	{
		this.z();
		this.v = null;
		this.u = null;
		this.a(A_0);
		this.t();
		this.s();
		this.g();
	}

	// Token: 0x060004C3 RID: 1219 RVA: 0x0001CAB4 File Offset: 0x0001BAB4
	public virtual int ac()
	{
		if (this.ac)
		{
			return -1;
		}
		int result = this.ad;
		switch (this.ae)
		{
		case 3:
			this.d();
			break;
		case 4:
			this.c();
			break;
		case 6:
			this.b();
			break;
		case 7:
			this.a();
			break;
		}
		return result;
	}

	// Token: 0x060004C4 RID: 1220 RVA: 0x0001CB20 File Offset: 0x0001BB20
	private void t()
	{
		char c = this.l();
		char c2 = this.l();
		if (c != 'h' || c2 < '1' || c2 > '9')
		{
			this.m();
			this.ac = true;
			return;
		}
		this.c((int)(c2 - '0'));
		this.ai = 0;
	}

	// Token: 0x060004C5 RID: 1221 RVA: 0x0001CB6C File Offset: 0x0001BB6C
	private void s()
	{
		char c = this.l();
		char c2 = this.l();
		char c3 = this.l();
		char c4 = this.l();
		char c5 = this.l();
		char c6 = this.l();
		if (c == '\u0017' && c2 == 'r' && c3 == 'E' && c4 == '8' && c5 == 'P' && c6 == '\u0090')
		{
			this.q();
			return;
		}
		if (c != '1' || c2 != 'A' || c3 != 'Y' || c4 != '&' || c5 != 'S' || c6 != 'Y')
		{
			bc.o();
			this.ac = true;
			return;
		}
		this.af = this.j();
		if (this.b(1) == 1)
		{
			this.k = true;
		}
		else
		{
			this.k = false;
		}
		this.h();
		this.n.b();
		this.ae = 1;
	}

	// Token: 0x060004C6 RID: 1222 RVA: 0x0001CC3C File Offset: 0x0001BC3C
	private void r()
	{
		this.ah = this.n.c();
		if (this.af != this.ah)
		{
			bc.n();
		}
		this.ai = (this.ai << 1 | global::t.a(this.ai, 31));
		this.ai ^= this.ah;
	}

	// Token: 0x060004C7 RID: 1223 RVA: 0x0001CC9C File Offset: 0x0001BC9C
	private void q()
	{
		this.ag = this.j();
		if (this.ag != this.ai)
		{
			bc.n();
		}
		this.m();
		this.ac = true;
	}

	// Token: 0x060004C8 RID: 1224 RVA: 0x0001CCCA File Offset: 0x0001BCCA
	private static void p()
	{
		bc.y();
	}

	// Token: 0x060004C9 RID: 1225 RVA: 0x0001CCD1 File Offset: 0x0001BCD1
	private static void o()
	{
		bc.y();
	}

	// Token: 0x060004CA RID: 1226 RVA: 0x0001CCD8 File Offset: 0x0001BCD8
	private static void n()
	{
		bc.y();
	}

	// Token: 0x060004CB RID: 1227 RVA: 0x0001CCE0 File Offset: 0x0001BCE0
	private void m()
	{
		try
		{
			if (this.ab != null)
			{
				this.ab.Close();
				this.ab = null;
			}
		}
		catch (IOException)
		{
		}
	}

	// Token: 0x060004CC RID: 1228 RVA: 0x0001CD1C File Offset: 0x0001BD1C
	private void a(Stream A_0)
	{
		this.ab = A_0;
		this.m = 0;
		this.l = 0;
	}

	// Token: 0x060004CD RID: 1229 RVA: 0x0001CD34 File Offset: 0x0001BD34
	private int b(int A_0)
	{
		while (this.m < A_0)
		{
			char c = '\0';
			try
			{
				c = (char)this.ab.ReadByte();
			}
			catch (IOException)
			{
				bc.v();
			}
			if ((short)c == -1)
			{
				bc.v();
			}
			int num = (int)c;
			this.l = (this.l << 8 | (num & 255));
			this.m += 8;
		}
		int result = this.l >> this.m - A_0 & (1 << A_0) - 1;
		this.m -= A_0;
		return result;
	}

	// Token: 0x060004CE RID: 1230 RVA: 0x0001CDD0 File Offset: 0x0001BDD0
	private char l()
	{
		return (char)this.b(8);
	}

	// Token: 0x060004CF RID: 1231 RVA: 0x0001CDDC File Offset: 0x0001BDDC
	private int k()
	{
		int num = 0;
		num = (num << 8 | this.b(8));
		num = (num << 8 | this.b(8));
		num = (num << 8 | this.b(8));
		return num << 8 | this.b(8);
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x0001CE1C File Offset: 0x0001BE1C
	private int a(int A_0)
	{
		return this.b(A_0);
	}

	// Token: 0x060004D1 RID: 1233 RVA: 0x0001CE25 File Offset: 0x0001BE25
	private int j()
	{
		return this.k();
	}

	// Token: 0x060004D2 RID: 1234 RVA: 0x0001CE30 File Offset: 0x0001BE30
	private void a(int[] A_0, int[] A_1, int[] A_2, char[] A_3, int A_4, int A_5, int A_6)
	{
		int num = 0;
		for (int i = A_4; i <= A_5; i++)
		{
			for (int j = 0; j < A_6; j++)
			{
				if ((int)A_3[j] == i)
				{
					A_2[num] = j;
					num++;
				}
			}
		}
		for (int i = 0; i < BZip2Constants_Fields.MAX_CODE_LEN; i++)
		{
			A_1[i] = 0;
		}
		for (int i = 0; i < A_6; i++)
		{
			A_1[(int)(A_3[i] + '\u0001')]++;
		}
		for (int i = 1; i < BZip2Constants_Fields.MAX_CODE_LEN; i++)
		{
			A_1[i] += A_1[i - 1];
		}
		for (int i = 0; i < BZip2Constants_Fields.MAX_CODE_LEN; i++)
		{
			A_0[i] = 0;
		}
		int num2 = 0;
		for (int i = A_4; i <= A_5; i++)
		{
			num2 += A_1[i + 1] - A_1[i];
			A_0[i] = num2 - 1;
			num2 <<= 1;
		}
		for (int i = A_4 + 1; i <= A_5; i++)
		{
			A_1[i] = (A_0[i - 1] + 1 << 1) - A_1[i];
		}
	}

	// Token: 0x060004D3 RID: 1235 RVA: 0x0001CF28 File Offset: 0x0001BF28
	private void i()
	{
		char[][] array = new char[BZip2Constants_Fields.N_GROUPS][];
		for (int i = 0; i < BZip2Constants_Fields.N_GROUPS; i++)
		{
			array[i] = new char[BZip2Constants_Fields.MAX_ALPHA_SIZE];
		}
		bool[] array2 = new bool[16];
		for (int j = 0; j < 16; j++)
		{
			if (this.b(1) == 1)
			{
				array2[j] = true;
			}
			else
			{
				array2[j] = false;
			}
		}
		for (int j = 0; j < 256; j++)
		{
			this.o[j] = false;
		}
		for (int j = 0; j < 16; j++)
		{
			if (array2[j])
			{
				for (int k = 0; k < 16; k++)
				{
					if (this.b(1) == 1)
					{
						this.o[j * 16 + k] = true;
					}
				}
			}
		}
		this.u();
		int num = this.p + 2;
		int num2 = this.b(3);
		int num3 = this.b(15);
		for (int j = 0; j < num3; j++)
		{
			int k = 0;
			while (this.b(1) == 1)
			{
				k++;
			}
			this.t[j] = (char)k;
		}
		char[] array3 = new char[BZip2Constants_Fields.N_GROUPS];
		char c = '\0';
		while ((int)c < num2)
		{
			array3[(int)c] = c;
			c += '\u0001';
		}
		for (int j = 0; j < num3; j++)
		{
			c = this.t[j];
			char c2 = array3[(int)c];
			while (c > '\0')
			{
				array3[(int)c] = array3[(int)(c - '\u0001')];
				c -= '\u0001';
			}
			array3[0] = c2;
			this.s[j] = c2;
		}
		for (int l = 0; l < num2; l++)
		{
			int num4 = this.b(5);
			for (int j = 0; j < num; j++)
			{
				while (this.b(1) == 1)
				{
					if (this.b(1) == 0)
					{
						num4++;
					}
					else
					{
						num4--;
					}
				}
				array[l][j] = (char)num4;
			}
		}
		for (int l = 0; l < num2; l++)
		{
			int num5 = 32;
			int num6 = 0;
			for (int j = 0; j < num; j++)
			{
				if ((int)array[l][j] > num6)
				{
					num6 = (int)array[l][j];
				}
				if ((int)array[l][j] < num5)
				{
					num5 = (int)array[l][j];
				}
			}
			this.a(this.x[l], this.y[l], this.z[l], array[l], num5, num6, num);
			this.aa[l] = num5;
		}
	}

	// Token: 0x060004D4 RID: 1236 RVA: 0x0001D164 File Offset: 0x0001C164
	private void h()
	{
		char[] array = new char[256];
		int num = BZip2Constants_Fields.baseBlockSize * this.j;
		this.i = this.a(24);
		this.i();
		int num2 = this.p + 1;
		int num3 = -1;
		int num4 = 0;
		for (int i = 0; i <= 255; i++)
		{
			this.w[i] = 0;
		}
		for (int i = 0; i <= 255; i++)
		{
			array[i] = (char)i;
		}
		this.h = -1;
		if (num4 == 0)
		{
			num3++;
			num4 = BZip2Constants_Fields.G_SIZE;
		}
		num4--;
		int num5 = (int)this.s[num3];
		int num6 = this.aa[num5];
		int j;
		int num8;
		for (j = this.b(num6); j > this.x[num5][num6]; j = (j << 1 | num8))
		{
			num6++;
			while (this.m < 1)
			{
				char c = '\0';
				try
				{
					c = (char)this.ab.ReadByte();
				}
				catch (IOException)
				{
					bc.v();
				}
				if ((short)c == -1)
				{
					bc.v();
				}
				int num7 = (int)c;
				this.l = (this.l << 8 | (num7 & 255));
				this.m += 8;
			}
			num8 = (this.l >> this.m - 1 & 1);
			this.m--;
		}
		int num9 = this.z[num5][j - this.y[num5][num6]];
		while (num9 != num2)
		{
			if (num9 == BZip2Constants_Fields.RUNA || num9 == BZip2Constants_Fields.RUNB)
			{
				int k = -1;
				int num10 = 1;
				do
				{
					if (num9 == BZip2Constants_Fields.RUNA)
					{
						k += num10;
					}
					else if (num9 == BZip2Constants_Fields.RUNB)
					{
						k += 2 * num10;
					}
					num10 *= 2;
					if (num4 == 0)
					{
						num3++;
						num4 = BZip2Constants_Fields.G_SIZE;
					}
					num4--;
					int num11 = (int)this.s[num3];
					int num12 = this.aa[num11];
					int l;
					int num14;
					for (l = this.b(num12); l > this.x[num11][num12]; l = (l << 1 | num14))
					{
						num12++;
						while (this.m < 1)
						{
							char c2 = '\0';
							try
							{
								c2 = (char)this.ab.ReadByte();
							}
							catch (IOException)
							{
								bc.v();
							}
							if ((short)c2 == -1)
							{
								bc.v();
							}
							int num13 = (int)c2;
							this.l = (this.l << 8 | (num13 & 255));
							this.m += 8;
						}
						num14 = (this.l >> this.m - 1 & 1);
						this.m--;
					}
					num9 = this.z[num11][l - this.y[num11][num12]];
				}
				while (num9 == BZip2Constants_Fields.RUNA || num9 == BZip2Constants_Fields.RUNB);
				k++;
				char c3 = this.q[(int)array[0]];
				this.w[(int)c3] += k;
				while (k > 0)
				{
					this.h++;
					this.v[this.h] = c3;
					k--;
				}
				if (this.h >= num)
				{
					bc.p();
				}
			}
			else
			{
				this.h++;
				if (this.h >= num)
				{
					bc.p();
				}
				char c4 = array[num9 - 1];
				this.w[(int)this.q[(int)c4]]++;
				this.v[this.h] = this.q[(int)c4];
				int m;
				for (m = num9 - 1; m > 3; m -= 4)
				{
					array[m] = array[m - 1];
					array[m - 1] = array[m - 2];
					array[m - 2] = array[m - 3];
					array[m - 3] = array[m - 4];
				}
				while (m > 0)
				{
					array[m] = array[m - 1];
					m--;
				}
				array[0] = c4;
				if (num4 == 0)
				{
					num3++;
					num4 = BZip2Constants_Fields.G_SIZE;
				}
				num4--;
				int num15 = (int)this.s[num3];
				int num16 = this.aa[num15];
				int n;
				int num18;
				for (n = this.b(num16); n > this.x[num15][num16]; n = (n << 1 | num18))
				{
					num16++;
					while (this.m < 1)
					{
						char c5 = '\0';
						try
						{
							c5 = (char)this.ab.ReadByte();
						}
						catch (IOException)
						{
							bc.v();
						}
						int num17 = (int)c5;
						this.l = (this.l << 8 | (num17 & 255));
						this.m += 8;
					}
					num18 = (this.l >> this.m - 1 & 1);
					this.m--;
				}
				num9 = this.z[num15][n - this.y[num15][num16]];
			}
		}
	}

	// Token: 0x060004D5 RID: 1237 RVA: 0x0001D658 File Offset: 0x0001C658
	private void g()
	{
		int[] array = new int[257];
		array[0] = 0;
		this.an = 1;
		while (this.an <= 256)
		{
			array[this.an] = this.w[this.an - 1];
			this.an++;
		}
		this.an = 1;
		while (this.an <= 256)
		{
			array[this.an] += array[this.an - 1];
			this.an++;
		}
		this.an = 0;
		while (this.an <= this.h)
		{
			char c = this.v[this.an];
			this.u[array[(int)c]] = this.an;
			array[(int)c]++;
			this.an++;
		}
		this.ao = this.u[this.i];
		this.ak = 0;
		this.aj = 0;
		this.am = 256;
		if (this.k)
		{
			this.ap = 0;
			this.aq = 0;
			this.f();
			return;
		}
		this.e();
	}

	// Token: 0x060004D6 RID: 1238 RVA: 0x0001D7A0 File Offset: 0x0001C7A0
	private void f()
	{
		if (this.aj <= this.h)
		{
			this.al = this.am;
			this.am = (int)this.v[this.ao];
			this.ao = this.u[this.ao];
			if (this.ap == 0)
			{
				this.ap = BZip2Constants_Fields.rNums[this.aq];
				this.aq++;
				if (this.aq == 512)
				{
					this.aq = 0;
				}
			}
			this.ap--;
			this.am ^= ((this.ap == 1) ? 1 : 0);
			this.aj++;
			this.ad = this.am;
			this.ae = 3;
			this.n.b(this.am);
			return;
		}
		this.r();
		this.s();
		this.g();
	}

	// Token: 0x060004D7 RID: 1239 RVA: 0x0001D89C File Offset: 0x0001C89C
	private void e()
	{
		if (this.aj <= this.h)
		{
			this.al = this.am;
			this.am = (int)this.v[this.ao];
			this.ao = this.u[this.ao];
			this.aj++;
			this.ad = this.am;
			this.ae = 6;
			this.n.b(this.am);
			return;
		}
		this.r();
		this.s();
		this.g();
	}

	// Token: 0x060004D8 RID: 1240 RVA: 0x0001D930 File Offset: 0x0001C930
	private void d()
	{
		if (this.am != this.al)
		{
			this.ae = 2;
			this.ak = 1;
			this.f();
			return;
		}
		this.ak++;
		if (this.ak >= 4)
		{
			this.@as = this.v[this.ao];
			this.ao = this.u[this.ao];
			if (this.ap == 0)
			{
				this.ap = BZip2Constants_Fields.rNums[this.aq];
				this.aq++;
				if (this.aq == 512)
				{
					this.aq = 0;
				}
			}
			this.ap--;
			this.@as ^= ((this.ap == 1) ? '\u0001' : '\0');
			this.ar = 0;
			this.ae = 4;
			this.c();
			return;
		}
		this.ae = 2;
		this.f();
	}

	// Token: 0x060004D9 RID: 1241 RVA: 0x0001DA28 File Offset: 0x0001CA28
	private void c()
	{
		if (this.ar < (int)this.@as)
		{
			this.ad = this.am;
			this.n.b(this.am);
			this.ar++;
			return;
		}
		this.ae = 2;
		this.aj++;
		this.ak = 0;
		this.f();
	}

	// Token: 0x060004DA RID: 1242 RVA: 0x0001DA94 File Offset: 0x0001CA94
	private void b()
	{
		if (this.am != this.al)
		{
			this.ae = 5;
			this.ak = 1;
			this.e();
			return;
		}
		this.ak++;
		if (this.ak >= 4)
		{
			this.@as = this.v[this.ao];
			this.ao = this.u[this.ao];
			this.ae = 7;
			this.ar = 0;
			this.a();
			return;
		}
		this.ae = 5;
		this.e();
	}

	// Token: 0x060004DB RID: 1243 RVA: 0x0001DB24 File Offset: 0x0001CB24
	private void a()
	{
		if (this.ar < (int)this.@as)
		{
			this.ad = this.am;
			this.n.b(this.am);
			this.ar++;
			return;
		}
		this.ae = 5;
		this.aj++;
		this.ak = 0;
		this.e();
	}

	// Token: 0x060004DC RID: 1244 RVA: 0x0001DB8D File Offset: 0x0001CB8D
	public virtual void aa()
	{
	}

	// Token: 0x060004DD RID: 1245 RVA: 0x0001DB8F File Offset: 0x0001CB8F
	public virtual long a(long A_0, SeekOrigin A_1)
	{
		return 0L;
	}

	// Token: 0x060004DE RID: 1246 RVA: 0x0001DB93 File Offset: 0x0001CB93
	public virtual void a(long A_0)
	{
	}

	// Token: 0x060004DF RID: 1247 RVA: 0x0001DB98 File Offset: 0x0001CB98
	public virtual int b(byte[] A_0, int A_1, int A_2)
	{
		int i;
		for (i = A_1; i < A_2; i++)
		{
			int num = this.ReadByte();
			if (num == -1)
			{
				return i;
			}
			A_0[i] = (byte)num;
		}
		return i;
	}

	// Token: 0x060004E0 RID: 1248 RVA: 0x0001DBC4 File Offset: 0x0001CBC4
	public virtual void a(byte[] A_0, int A_1, int A_2)
	{
	}

	// Token: 0x060004E1 RID: 1249 RVA: 0x0001DBC6 File Offset: 0x0001CBC6
	public virtual bool ad()
	{
		return false;
	}

	// Token: 0x060004E2 RID: 1250 RVA: 0x0001DBC9 File Offset: 0x0001CBC9
	public virtual bool ab()
	{
		return false;
	}

	// Token: 0x060004E3 RID: 1251 RVA: 0x0001DBCC File Offset: 0x0001CBCC
	public virtual bool ae()
	{
		return false;
	}

	// Token: 0x060004E4 RID: 1252 RVA: 0x0001DBCF File Offset: 0x0001CBCF
	public virtual long af()
	{
		return (long)this.u.Length;
	}

	// Token: 0x060004E5 RID: 1253 RVA: 0x0001DBDA File Offset: 0x0001CBDA
	public virtual long ag()
	{
		return 0L;
	}

	// Token: 0x060004E6 RID: 1254 RVA: 0x0001DBDE File Offset: 0x0001CBDE
	public virtual void b(long A_0)
	{
	}

	// Token: 0x040003AD RID: 941
	private const int a = 1;

	// Token: 0x040003AE RID: 942
	private const int b = 2;

	// Token: 0x040003AF RID: 943
	private const int c = 3;

	// Token: 0x040003B0 RID: 944
	private const int d = 4;

	// Token: 0x040003B1 RID: 945
	private const int e = 5;

	// Token: 0x040003B2 RID: 946
	private const int f = 6;

	// Token: 0x040003B3 RID: 947
	private const int g = 7;

	// Token: 0x040003B4 RID: 948
	private int h;

	// Token: 0x040003B5 RID: 949
	private int i;

	// Token: 0x040003B6 RID: 950
	private int j;

	// Token: 0x040003B7 RID: 951
	private bool k;

	// Token: 0x040003B8 RID: 952
	private int l;

	// Token: 0x040003B9 RID: 953
	private int m;

	// Token: 0x040003BA RID: 954
	private a0 n = new a0();

	// Token: 0x040003BB RID: 955
	private bool[] o = new bool[256];

	// Token: 0x040003BC RID: 956
	private int p;

	// Token: 0x040003BD RID: 957
	private char[] q = new char[256];

	// Token: 0x040003BE RID: 958
	private char[] r = new char[256];

	// Token: 0x040003BF RID: 959
	private char[] s = new char[BZip2Constants_Fields.MAX_SELECTORS];

	// Token: 0x040003C0 RID: 960
	private char[] t = new char[BZip2Constants_Fields.MAX_SELECTORS];

	// Token: 0x040003C1 RID: 961
	private int[] u;

	// Token: 0x040003C2 RID: 962
	private char[] v;

	// Token: 0x040003C3 RID: 963
	private int[] w = new int[256];

	// Token: 0x040003C4 RID: 964
	private int[][] x = new int[BZip2Constants_Fields.N_GROUPS][];

	// Token: 0x040003C5 RID: 965
	private int[][] y = new int[BZip2Constants_Fields.N_GROUPS][];

	// Token: 0x040003C6 RID: 966
	private int[][] z = new int[BZip2Constants_Fields.N_GROUPS][];

	// Token: 0x040003C7 RID: 967
	private int[] aa = new int[BZip2Constants_Fields.N_GROUPS];

	// Token: 0x040003C8 RID: 968
	private Stream ab;

	// Token: 0x040003C9 RID: 969
	private bool ac;

	// Token: 0x040003CA RID: 970
	private int ad = -1;

	// Token: 0x040003CB RID: 971
	private int ae = 1;

	// Token: 0x040003CC RID: 972
	private int af;

	// Token: 0x040003CD RID: 973
	private int ag;

	// Token: 0x040003CE RID: 974
	private int ah;

	// Token: 0x040003CF RID: 975
	private int ai;

	// Token: 0x040003D0 RID: 976
	internal int aj;

	// Token: 0x040003D1 RID: 977
	internal int ak;

	// Token: 0x040003D2 RID: 978
	internal int al;

	// Token: 0x040003D3 RID: 979
	internal int am;

	// Token: 0x040003D4 RID: 980
	internal int an;

	// Token: 0x040003D5 RID: 981
	internal int ao;

	// Token: 0x040003D6 RID: 982
	internal int ap;

	// Token: 0x040003D7 RID: 983
	internal int aq;

	// Token: 0x040003D8 RID: 984
	internal int ar;

	// Token: 0x040003D9 RID: 985
	internal char @as;
}
