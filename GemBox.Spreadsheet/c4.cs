using System;

// Token: 0x02000017 RID: 23
internal class c4
{
	// Token: 0x060000C9 RID: 201 RVA: 0x000061EB File Offset: 0x000051EB
	public c4(el A_0, bool A_1)
	{
		this.a = A_0;
		this.b = A_1;
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00006201 File Offset: 0x00005201
	public el b()
	{
		return this.a;
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00006209 File Offset: 0x00005209
	public bool d()
	{
		return this.b;
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00006214 File Offset: 0x00005214
	public c4 c()
	{
		c4 c = this.a.b(this);
		if (c != null)
		{
			return c;
		}
		this.a.a(this);
		this.b = true;
		return this;
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00006247 File Offset: 0x00005247
	public virtual c4 a(el A_0)
	{
		throw new Exception("Internal: Must override Clone() in derived class");
	}

	// Token: 0x060000CE RID: 206 RVA: 0x00006253 File Offset: 0x00005253
	public virtual int a()
	{
		throw new Exception("Internal: Must override GetHashCode() in derived class");
	}

	// Token: 0x060000CF RID: 207 RVA: 0x0000625F File Offset: 0x0000525F
	public virtual bool a(object A_0)
	{
		throw new Exception("Internal: Must override Equals(object) in derived class");
	}

	// Token: 0x0400004F RID: 79
	private el a;

	// Token: 0x04000050 RID: 80
	private bool b;
}
