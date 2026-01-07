using System;
using System.Collections;

// Token: 0x020000EE RID: 238
internal class b : c8
{
	// Token: 0x0600081E RID: 2078 RVA: 0x0003ABE8 File Offset: 0x00039BE8
	static b()
	{
		global::b.a[bo.f] = "+";
		global::b.a[bo.g] = "-";
		global::b.a[bo.h] = "*";
		global::b.a[bo.i] = "/";
		global::b.a[bo.j] = "^";
		global::b.a[bo.k] = "&";
		global::b.a[bo.l] = "<";
		global::b.a[bo.m] = "<=";
		global::b.a[bo.n] = "=";
		global::b.a[bo.o] = ">=";
		global::b.a[bo.p] = ">";
		global::b.a[bo.q] = "<>";
		global::b.a[bo.r] = " ";
		global::b.a[bo.s] = ",";
		global::b.a[bo.t] = ":";
		global::b.b["+"] = bo.f;
		global::b.b["-"] = bo.g;
		global::b.b["*"] = bo.h;
		global::b.b["/"] = bo.i;
		global::b.b["^"] = bo.j;
		global::b.b["&"] = bo.k;
		global::b.b["<"] = bo.l;
		global::b.b["<="] = bo.m;
		global::b.b["="] = bo.n;
		global::b.b[">="] = bo.o;
		global::b.b[">"] = bo.p;
		global::b.b["<>"] = bo.q;
		global::b.b[" "] = bo.r;
		global::b.b[","] = bo.s;
		global::b.b[":"] = bo.t;
		global::b.c.AddRange(new string[]
		{
			"+",
			"-",
			"*",
			"/",
			"^",
			"&",
			"<",
			"<=",
			"=",
			">",
			">=",
			"<>",
			" ",
			",",
			":"
		});
	}

	// Token: 0x0600081F RID: 2079 RVA: 0x0003AF2C File Offset: 0x00039F2C
	public b(bo A_0) : base(A_0, 1, e8.b)
	{
	}

	// Token: 0x06000820 RID: 2080 RVA: 0x0003AF37 File Offset: 0x00039F37
	public override string a()
	{
		return global::b.a[(bo)base.o()] as string;
	}

	// Token: 0x0400056E RID: 1390
	public new static readonly Hashtable a = new Hashtable();

	// Token: 0x0400056F RID: 1391
	public new static readonly Hashtable b = new Hashtable();

	// Token: 0x04000570 RID: 1392
	public static readonly ArrayList c = new ArrayList();
}
