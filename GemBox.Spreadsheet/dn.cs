using System;
using System.Collections;

// Token: 0x0200009F RID: 159
internal class dn : c8
{
	// Token: 0x0600056B RID: 1387 RVA: 0x00027938 File Offset: 0x00026938
	static dn()
	{
		dn.a[0] = "#NULL!";
		dn.a[7] = "#DIV/0!";
		dn.a[15] = "#VALUE!";
		dn.a[23] = "#REF!";
		dn.a[29] = "#NAME?";
		dn.a[36] = "#NUM!";
		dn.a[42] = "#N/A!";
		dn.b["#NULL!"] = 0;
		dn.b["#DIV/0!"] = 7;
		dn.b["#VALUE!"] = 15;
		dn.b["#REF!"] = 23;
		dn.b["#NAME?"] = 29;
		dn.b["#NUM!"] = 36;
		dn.b["#N/A!"] = 42;
		dn.c.AddRange(new string[]
		{
			"#NULL!",
			"#DIV/0!",
			"#VALUE!",
			"#REF!",
			"#NAME?",
			"#NUM!",
			"#N/A!"
		});
	}

	// Token: 0x0600056C RID: 1388 RVA: 0x00027ADD File Offset: 0x00026ADD
	public dn() : base(bo.ac, 2, e8.d)
	{
	}

	// Token: 0x0600056D RID: 1389 RVA: 0x00027AE9 File Offset: 0x00026AE9
	public override void a(object[] A_0)
	{
		this.d = (byte)dn.b[(string)A_0[0]];
	}

	// Token: 0x0600056E RID: 1390 RVA: 0x00027B08 File Offset: 0x00026B08
	public override void a(byte[] A_0, int A_1)
	{
		this.d = A_0[A_1];
	}

	// Token: 0x0600056F RID: 1391 RVA: 0x00027B14 File Offset: 0x00026B14
	public override byte[] b()
	{
		byte[] array = base.b();
		array[1] = this.d;
		return array;
	}

	// Token: 0x06000570 RID: 1392 RVA: 0x00027B32 File Offset: 0x00026B32
	public override string a()
	{
		return dn.a[this.d] as string;
	}

	// Token: 0x040003CE RID: 974
	public new static readonly Hashtable a = new Hashtable();

	// Token: 0x040003CF RID: 975
	public new static readonly Hashtable b = new Hashtable();

	// Token: 0x040003D0 RID: 976
	public static readonly ArrayList c = new ArrayList();

	// Token: 0x040003D1 RID: 977
	private byte d;
}
