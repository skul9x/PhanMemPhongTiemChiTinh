using System;

// Token: 0x0200000A RID: 10
[AttributeUsage(AttributeTargets.Assembly)]
public sealed class DotfuscatorAttribute : Attribute
{
	// Token: 0x0600002B RID: 43 RVA: 0x00003DF8 File Offset: 0x00002DF8
	public DotfuscatorAttribute(string a)
	{
		this.a = a;
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x0600002C RID: 44 RVA: 0x00003E14 File Offset: 0x00002E14
	public string A
	{
		get
		{
			return this.a;
		}
	}

	// Token: 0x04000029 RID: 41
	private string a;
}
