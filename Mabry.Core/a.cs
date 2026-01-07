using System;
using System.ComponentModel;
using Mabry.Core;

// Token: 0x02000006 RID: 6
internal class a : License
{
	// Token: 0x06000024 RID: 36 RVA: 0x00003D58 File Offset: 0x00002D58
	public a(MabryLicenseProvider A_0, string A_1)
	{
		this.b = A_0;
		this.a = A_1;
	}

	// Token: 0x06000025 RID: 37 RVA: 0x00003D7C File Offset: 0x00002D7C
	public virtual string b()
	{
		return this.a;
	}

	// Token: 0x06000026 RID: 38 RVA: 0x00003D8F File Offset: 0x00002D8F
	public virtual void a()
	{
	}

	// Token: 0x04000024 RID: 36
	private string a;

	// Token: 0x04000025 RID: 37
	private MabryLicenseProvider b;
}
