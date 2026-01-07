using System;
using System.Drawing;

// Token: 0x020000ED RID: 237
internal class es : a8
{
	// Token: 0x06000815 RID: 2069 RVA: 0x0003AAE8 File Offset: 0x00039AE8
	public Image c()
	{
		return this.a;
	}

	// Token: 0x06000816 RID: 2070 RVA: 0x0003AAF0 File Offset: 0x00039AF0
	public fc d()
	{
		return this.d;
	}

	// Token: 0x06000817 RID: 2071 RVA: 0x0003AAF8 File Offset: 0x00039AF8
	public void a(fc A_0)
	{
		this.d = A_0;
	}

	// Token: 0x06000818 RID: 2072 RVA: 0x0003AB01 File Offset: 0x00039B01
	public es(at A_0, Image A_1) : base(A_0)
	{
		this.a = A_1;
	}

	// Token: 0x06000819 RID: 2073 RVA: 0x0003AB14 File Offset: 0x00039B14
	public override void a(ev A_0, uint A_1)
	{
		ev ev = fj.a(a4.o);
		j j = new j();
		j.Parent = A_0;
		j.Instance = 1750;
		ap ap = new ap();
		j.a(A_1);
		b5 b = new b5();
		b.a(bu.e);
		b.a((uint)base.o());
		b.a(true);
		ap.b(b);
		b = new b5();
		b.a(bu.f);
		ap.Version = 3;
		ap.Instance = 2;
		ev.a(j);
		ev.a(ap);
		ev.a(base.m());
		A_0.a(ev);
	}

	// Token: 0x0600081A RID: 2074 RVA: 0x0003ABBC File Offset: 0x00039BBC
	public override int b()
	{
		return this.a.Width;
	}

	// Token: 0x0600081B RID: 2075 RVA: 0x0003ABC9 File Offset: 0x00039BC9
	public override void b(int A_0)
	{
		this.b = A_0;
	}

	// Token: 0x0600081C RID: 2076 RVA: 0x0003ABD2 File Offset: 0x00039BD2
	public override int a()
	{
		return this.a.Height;
	}

	// Token: 0x0600081D RID: 2077 RVA: 0x0003ABDF File Offset: 0x00039BDF
	public override void a(int A_0)
	{
		this.c = A_0;
	}

	// Token: 0x0400056A RID: 1386
	private new Image a;

	// Token: 0x0400056B RID: 1387
	private int b;

	// Token: 0x0400056C RID: 1388
	private int c;

	// Token: 0x0400056D RID: 1389
	private fc d;
}
