using System;

// Token: 0x02000063 RID: 99
internal abstract class a8
{
	// Token: 0x060003AA RID: 938 RVA: 0x000239B7 File Offset: 0x000229B7
	public int o()
	{
		return this.a;
	}

	// Token: 0x060003AB RID: 939 RVA: 0x000239BF File Offset: 0x000229BF
	public void e(int A_0)
	{
		this.a = A_0;
	}

	// Token: 0x060003AC RID: 940 RVA: 0x000239C8 File Offset: 0x000229C8
	internal int j()
	{
		return this.b;
	}

	// Token: 0x060003AD RID: 941 RVA: 0x000239D0 File Offset: 0x000229D0
	internal void i(int A_0)
	{
		this.b = A_0;
	}

	// Token: 0x060003AE RID: 942 RVA: 0x000239D9 File Offset: 0x000229D9
	internal int k()
	{
		return this.f;
	}

	// Token: 0x060003AF RID: 943 RVA: 0x000239E1 File Offset: 0x000229E1
	internal void j(int A_0)
	{
		this.f = A_0;
	}

	// Token: 0x060003B0 RID: 944 RVA: 0x000239EA File Offset: 0x000229EA
	public int r()
	{
		return this.c;
	}

	// Token: 0x060003B1 RID: 945 RVA: 0x000239F2 File Offset: 0x000229F2
	public void l(int A_0)
	{
		this.c = A_0;
	}

	// Token: 0x060003B2 RID: 946 RVA: 0x000239FB File Offset: 0x000229FB
	internal int p()
	{
		return this.g;
	}

	// Token: 0x060003B3 RID: 947 RVA: 0x00023A03 File Offset: 0x00022A03
	internal void g(int A_0)
	{
		this.g = A_0;
	}

	// Token: 0x060003B4 RID: 948 RVA: 0x00023A0C File Offset: 0x00022A0C
	internal int n()
	{
		return this.d;
	}

	// Token: 0x060003B5 RID: 949 RVA: 0x00023A14 File Offset: 0x00022A14
	internal void m(int A_0)
	{
		this.d = A_0;
	}

	// Token: 0x060003B6 RID: 950 RVA: 0x00023A1D File Offset: 0x00022A1D
	internal int q()
	{
		return this.h;
	}

	// Token: 0x060003B7 RID: 951 RVA: 0x00023A25 File Offset: 0x00022A25
	internal void k(int A_0)
	{
		this.h = A_0;
	}

	// Token: 0x060003B8 RID: 952 RVA: 0x00023A2E File Offset: 0x00022A2E
	internal int s()
	{
		return this.e;
	}

	// Token: 0x060003B9 RID: 953 RVA: 0x00023A36 File Offset: 0x00022A36
	internal void f(int A_0)
	{
		this.e = A_0;
	}

	// Token: 0x060003BA RID: 954 RVA: 0x00023A3F File Offset: 0x00022A3F
	internal int l()
	{
		return this.i;
	}

	// Token: 0x060003BB RID: 955 RVA: 0x00023A47 File Offset: 0x00022A47
	internal void h(int A_0)
	{
		this.i = A_0;
	}

	// Token: 0x060003BC RID: 956 RVA: 0x00023A50 File Offset: 0x00022A50
	public a8(at A_0)
	{
		this.j = A_0;
	}

	// Token: 0x060003BD RID: 957 RVA: 0x00023A5F File Offset: 0x00022A5F
	public a8()
	{
	}

	// Token: 0x060003BE RID: 958
	public abstract int b();

	// Token: 0x060003BF RID: 959
	public abstract void b(int A_0);

	// Token: 0x060003C0 RID: 960
	public abstract int a();

	// Token: 0x060003C1 RID: 961
	public abstract void a(int A_0);

	// Token: 0x060003C2 RID: 962 RVA: 0x00023A68 File Offset: 0x00022A68
	protected ae m()
	{
		ae ae = new ae();
		this.d(ae);
		this.c(ae);
		this.a(ae);
		this.b(ae);
		return ae;
	}

	// Token: 0x060003C3 RID: 963
	public abstract void a(ev A_0, uint A_1);

	// Token: 0x060003C4 RID: 964 RVA: 0x00023A98 File Offset: 0x00022A98
	private void d(ae A_0)
	{
		int num = 64;
		int num2 = 0;
		int i = this.b;
		while (i > num)
		{
			i -= num;
			num2++;
		}
		A_0.a(num2);
		A_0.f(this.a(num, i, true));
	}

	// Token: 0x060003C5 RID: 965 RVA: 0x00023AD8 File Offset: 0x00022AD8
	private void c(ae A_0)
	{
		int num = 64;
		int num2 = 0;
		int i = this.d;
		while (i > num)
		{
			i -= num;
			num2++;
		}
		A_0.c(num2);
		A_0.g(this.a(num, i, true));
	}

	// Token: 0x060003C6 RID: 966 RVA: 0x00023B18 File Offset: 0x00022B18
	private void b(ae A_0)
	{
		int num = 17;
		int num2 = 0;
		int i = this.c;
		while (i > num)
		{
			i -= num;
			num2++;
		}
		A_0.h(num2);
		A_0.b(this.a(num, i, false));
	}

	// Token: 0x060003C7 RID: 967 RVA: 0x00023B58 File Offset: 0x00022B58
	private void a(ae A_0)
	{
		int num = 17;
		int num2 = 0;
		int i = this.e;
		while (i > num)
		{
			i -= num;
			num2++;
		}
		A_0.e(num2);
		A_0.d(this.a(num, i, false));
	}

	// Token: 0x060003C8 RID: 968 RVA: 0x00023B98 File Offset: 0x00022B98
	private int a(int A_0, int A_1, bool A_2)
	{
		int num = A_2 ? 1024 : 256;
		return A_1 * num / A_0;
	}

	// Token: 0x040002AD RID: 685
	private int a;

	// Token: 0x040002AE RID: 686
	private int b;

	// Token: 0x040002AF RID: 687
	private int c;

	// Token: 0x040002B0 RID: 688
	private int d;

	// Token: 0x040002B1 RID: 689
	private int e;

	// Token: 0x040002B2 RID: 690
	private int f;

	// Token: 0x040002B3 RID: 691
	private int g;

	// Token: 0x040002B4 RID: 692
	private int h;

	// Token: 0x040002B5 RID: 693
	private int i;

	// Token: 0x040002B6 RID: 694
	protected at j;
}
