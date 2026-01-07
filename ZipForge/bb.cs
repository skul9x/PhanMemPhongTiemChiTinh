using System;
using System.IO;

// Token: 0x02000034 RID: 52
internal abstract class bb
{
	// Token: 0x060001C7 RID: 455
	public abstract void a(string A_0);

	// Token: 0x060001C8 RID: 456
	public abstract bool a(string A_0, z A_1);

	// Token: 0x060001C9 RID: 457
	public abstract byte[] c();

	// Token: 0x060001CA RID: 458
	public abstract string h();

	// Token: 0x060001CB RID: 459 RVA: 0x0000BA80 File Offset: 0x0000AA80
	public byte[] j()
	{
		return this.c();
	}

	// Token: 0x060001CC RID: 460 RVA: 0x0000BA88 File Offset: 0x0000AA88
	public string k()
	{
		return this.h();
	}

	// Token: 0x060001CD RID: 461 RVA: 0x0000BA90 File Offset: 0x0000AA90
	public virtual void a(au A_0, z A_1)
	{
		this.a = A_0;
	}

	// Token: 0x060001CE RID: 462
	public abstract void a();

	// Token: 0x060001CF RID: 463
	public abstract int a(byte[] A_0, int A_1, int A_2, byte[] A_3, int A_4);

	// Token: 0x060001D0 RID: 464
	public abstract int b(byte[] A_0, int A_1, int A_2, byte[] A_3, int A_4);

	// Token: 0x060001D1 RID: 465
	public abstract byte[] d();

	// Token: 0x060001D2 RID: 466
	public abstract void b(Stream A_0, long A_1);

	// Token: 0x060001D3 RID: 467
	public abstract int b();

	// Token: 0x060001D4 RID: 468
	public abstract byte[] e();

	// Token: 0x060001D5 RID: 469
	public abstract void a(Stream A_0, long A_1);

	// Token: 0x060001D6 RID: 470
	public abstract int f();

	// Token: 0x060001D7 RID: 471
	public abstract bool a(z A_0, uint A_1);

	// Token: 0x060001D8 RID: 472
	public abstract bp g();

	// Token: 0x060001D9 RID: 473 RVA: 0x0000BA99 File Offset: 0x0000AA99
	public au l()
	{
		return this.a;
	}

	// Token: 0x04000179 RID: 377
	private au a;
}
