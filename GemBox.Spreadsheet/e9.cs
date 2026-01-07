using System;
using System.Collections;

// Token: 0x020000F5 RID: 245
internal class e9 : c8
{
	// Token: 0x0600085D RID: 2141 RVA: 0x0003C000 File Offset: 0x0003B000
	static e9()
	{
		e9.a[bo.b] = "+";
		e9.a[bo.c] = "-";
		e9.a[bo.d] = "%";
		e9.a[bo.e] = "(";
		e9.b.AddRange(new char[]
		{
			'+',
			'-',
			'%',
			'(',
			')'
		});
	}

	// Token: 0x0600085E RID: 2142 RVA: 0x0003C094 File Offset: 0x0003B094
	public e9(bo A_0) : base(A_0, 1, e8.c)
	{
	}

	// Token: 0x0600085F RID: 2143 RVA: 0x0003C09F File Offset: 0x0003B09F
	public override string a()
	{
		return e9.a[(bo)base.o()] as string;
	}

	// Token: 0x0400058F RID: 1423
	public new static readonly Hashtable a = new Hashtable();

	// Token: 0x04000590 RID: 1424
	public new static readonly ArrayList b = new ArrayList();
}
