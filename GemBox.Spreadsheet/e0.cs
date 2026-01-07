using System;
using System.Collections;
using System.Xml;

// Token: 0x020000F6 RID: 246
internal abstract class e0
{
	// Token: 0x06000860 RID: 2144 RVA: 0x0003C0BB File Offset: 0x0003B0BB
	protected e0(string A_0)
	{
		this.a = A_0;
	}

	// Token: 0x06000861 RID: 2145 RVA: 0x0003C0CA File Offset: 0x0003B0CA
	public string b()
	{
		return this.a;
	}

	// Token: 0x06000862 RID: 2146
	public abstract void a(b0 A_0);

	// Token: 0x06000863 RID: 2147
	public abstract Hashtable a();

	// Token: 0x06000864 RID: 2148
	public abstract void a(XmlTextWriter A_0);

	// Token: 0x06000865 RID: 2149
	public abstract void a(XmlTextWriter A_0, DictionaryEntry A_1);

	// Token: 0x06000866 RID: 2150
	public abstract void a(XmlTextWriter A_0, DictionaryEntry A_1, Hashtable A_2);

	// Token: 0x04000591 RID: 1425
	private string a;
}
