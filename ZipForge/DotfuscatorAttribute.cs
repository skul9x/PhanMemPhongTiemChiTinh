using System;

// Token: 0x02000002 RID: 2
[AttributeUsage(AttributeTargets.Assembly)]
public sealed class DotfuscatorAttribute : Attribute
{
	// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
	public DotfuscatorAttribute(string a)
	{
		this.a = a;
	}

	// Token: 0x17000001 RID: 1
	// (get) Token: 0x06000002 RID: 2 RVA: 0x000020EC File Offset: 0x000010EC
	public string A
	{
		get
		{
			return this.a;
		}
	}

	// Token: 0x04000001 RID: 1
	private string a;
}
