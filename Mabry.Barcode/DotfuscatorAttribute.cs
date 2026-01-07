using System;

// Token: 0x02000031 RID: 49
[AttributeUsage(AttributeTargets.Assembly)]
public sealed class DotfuscatorAttribute : Attribute
{
	// Token: 0x060000CC RID: 204 RVA: 0x0000C7C8 File Offset: 0x0000B7C8
	public DotfuscatorAttribute(string a)
	{
		this.a = a;
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x060000CD RID: 205 RVA: 0x0000C7E4 File Offset: 0x0000B7E4
	public string A
	{
		get
		{
			return this.a;
		}
	}

	// Token: 0x040000B1 RID: 177
	private string a;
}
