using System;
using System.Collections;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x020000F1 RID: 241
internal class cv : MsoBaseRecord
{
	// Token: 0x06000841 RID: 2113 RVA: 0x0003BCB7 File Offset: 0x0003ACB7
	public c1 f()
	{
		return this.c;
	}

	// Token: 0x06000842 RID: 2114 RVA: 0x0003BCBF File Offset: 0x0003ACBF
	public new void a(c1 A_0)
	{
		this.c = A_0;
	}

	// Token: 0x06000843 RID: 2115 RVA: 0x0003BCC8 File Offset: 0x0003ACC8
	public d3 i()
	{
		return this.d;
	}

	// Token: 0x06000844 RID: 2116 RVA: 0x0003BCD0 File Offset: 0x0003ACD0
	public new void b(d3 A_0)
	{
		this.d = A_0;
	}

	// Token: 0x06000845 RID: 2117 RVA: 0x0003BCD9 File Offset: 0x0003ACD9
	public d3 j()
	{
		return this.e;
	}

	// Token: 0x06000846 RID: 2118 RVA: 0x0003BCE1 File Offset: 0x0003ACE1
	public new void a(d3 A_0)
	{
		this.e = A_0;
	}

	// Token: 0x06000848 RID: 2120 RVA: 0x0003BCFB File Offset: 0x0003ACFB
	public cv() : base(cv.a, a4.s)
	{
		base.b(null);
	}

	// Token: 0x06000849 RID: 2121 RVA: 0x0003BD14 File Offset: 0x0003AD14
	protected override int a()
	{
		if (this.m() == null)
		{
			this.b();
			return this.b.Length;
		}
		return this.m().Length;
	}

	// Token: 0x0600084A RID: 2122 RVA: 0x0003BD35 File Offset: 0x0003AD35
	protected override void a(BinaryWriter A_0)
	{
		this.b();
		A_0.Write(this.b);
	}

	// Token: 0x0600084B RID: 2123 RVA: 0x0003BD4C File Offset: 0x0003AD4C
	public override int a(BinaryReader A_0)
	{
		return base.a(A_0);
	}

	// Token: 0x0600084C RID: 2124 RVA: 0x0003BD64 File Offset: 0x0003AD64
	public override byte[] b(b4 A_0)
	{
		byte[] result = base.b(A_0);
		ArrayList arrayList = new ArrayList();
		arrayList.AddRange(new d3[]
		{
			this.f(),
			this.i(),
			this.j()
		});
		A_0.c().Add(arrayList);
		A_0.a().Add(A_0.b());
		return result;
	}

	// Token: 0x0600084D RID: 2125 RVA: 0x0003BDCD File Offset: 0x0003ADCD
	protected override byte[] a(b4 A_0)
	{
		return new byte[0];
	}

	// Token: 0x0600084E RID: 2126 RVA: 0x0003BDD8 File Offset: 0x0003ADD8
	private new void b()
	{
		if (this.b != null)
		{
			return;
		}
		dl dl = new dl();
		MemoryStream memoryStream = new MemoryStream();
		BinaryWriter a_ = new BinaryWriter(memoryStream);
		this.c.b(a_);
		byte[] array = memoryStream.ToArray();
		dl.a(memoryStream.ToArray(), 0);
		memoryStream.Close();
		byte[] array2 = cj.a(this.d);
		dl.a(array2, array.Length);
		dl.a(cj.a(this.e), array2.Length + array.Length);
		this.b = dl.b();
	}

	// Token: 0x04000579 RID: 1401
	private new static a6 a = eq.a("MSOFBTCLIENTTEXTBOX");

	// Token: 0x0400057A RID: 1402
	private new byte[] b;

	// Token: 0x0400057B RID: 1403
	private new c1 c;

	// Token: 0x0400057C RID: 1404
	private new d3 d;

	// Token: 0x0400057D RID: 1405
	private new d3 e;
}
