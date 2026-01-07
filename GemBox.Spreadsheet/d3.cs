using System;
using System.IO;
using System.Text;

// Token: 0x0200000B RID: 11
internal class d3 : en
{
	// Token: 0x06000049 RID: 73 RVA: 0x000052AB File Offset: 0x000042AB
	public d3(int A_0, int A_1, BinaryReader A_2)
	{
		this.a = A_0;
		this.b(A_1, A_2);
		this.c = eq.a(A_0);
	}

	// Token: 0x0600004A RID: 74 RVA: 0x000052CE File Offset: 0x000042CE
	protected d3(a6 A_0, int A_1, BinaryReader A_2)
	{
		this.a = A_0.f;
		this.b(A_1, A_2);
		this.c = A_0;
	}

	// Token: 0x0600004B RID: 75 RVA: 0x000052F1 File Offset: 0x000042F1
	public d3(string A_0)
	{
		this.a(A_0);
		this.b(new byte[0]);
	}

	// Token: 0x0600004C RID: 76 RVA: 0x0000530C File Offset: 0x0000430C
	public d3(string A_0, string A_1)
	{
		this.a(A_0);
		this.b(cj.g(A_1));
	}

	// Token: 0x0600004D RID: 77 RVA: 0x00005327 File Offset: 0x00004327
	public d3(string A_0, object[] A_1)
	{
		this.a(A_0);
		if (A_1 == null)
		{
			this.b(null);
			return;
		}
		this.d(A_1);
	}

	// Token: 0x0600004E RID: 78 RVA: 0x00005348 File Offset: 0x00004348
	protected d3(a6 A_0)
	{
		this.a(A_0);
	}

	// Token: 0x0600004F RID: 79 RVA: 0x00005357 File Offset: 0x00004357
	private new void a(string A_0)
	{
		this.a(eq.a(A_0));
	}

	// Token: 0x06000050 RID: 80 RVA: 0x00005365 File Offset: 0x00004365
	private new void a(a6 A_0)
	{
		this.c = A_0;
		this.a = this.c.f;
	}

	// Token: 0x06000051 RID: 81 RVA: 0x0000537F File Offset: 0x0000437F
	protected new void b(byte[] A_0)
	{
		this.b = A_0;
	}

	// Token: 0x06000052 RID: 82 RVA: 0x00005388 File Offset: 0x00004388
	protected new void d(object[] A_0)
	{
		this.b(eq.a(this.c.i, A_0));
	}

	// Token: 0x06000053 RID: 83 RVA: 0x000053A1 File Offset: 0x000043A1
	public void e(object[] A_0)
	{
		this.d(A_0);
	}

	// Token: 0x06000054 RID: 84 RVA: 0x000053AA File Offset: 0x000043AA
	protected new virtual void c()
	{
		throw new Exception("Internal error: can't write delayed record. Call or override InitializeDelayed().");
	}

	// Token: 0x06000055 RID: 85 RVA: 0x000053B6 File Offset: 0x000043B6
	protected new virtual int a(object[] A_0, object[] A_1, int A_2)
	{
		throw new Exception("Internal error: Must override GetVariableArraySize() in derived class.");
	}

	// Token: 0x06000056 RID: 86 RVA: 0x000053C2 File Offset: 0x000043C2
	protected new virtual byte a(object[] A_0)
	{
		return 0;
	}

	// Token: 0x06000057 RID: 87 RVA: 0x000053C5 File Offset: 0x000043C5
	internal override int g()
	{
		return this.a;
	}

	// Token: 0x06000058 RID: 88 RVA: 0x000053CD File Offset: 0x000043CD
	protected override int a()
	{
		if (this.b == null)
		{
			return this.c.g;
		}
		return this.b.Length;
	}

	// Token: 0x06000059 RID: 89 RVA: 0x000053EB File Offset: 0x000043EB
	protected internal override byte[] m()
	{
		return this.b;
	}

	// Token: 0x0600005A RID: 90 RVA: 0x000053F3 File Offset: 0x000043F3
	public object[] y()
	{
		return eq.a(this.c.i, this.b, new eq.a(this.a), new eq.b(this.a));
	}

	// Token: 0x0600005B RID: 91 RVA: 0x00005425 File Offset: 0x00004425
	protected new void b(int A_0, BinaryReader A_1)
	{
		this.b = A_1.ReadBytes(A_0);
	}

	// Token: 0x0600005C RID: 92 RVA: 0x00005434 File Offset: 0x00004434
	protected override void a(BinaryWriter A_0)
	{
		if (this.b == null)
		{
			this.c();
		}
		A_0.Write(this.b);
	}

	// Token: 0x0600005D RID: 93 RVA: 0x00005450 File Offset: 0x00004450
	public override string h()
	{
		if (this.c != null)
		{
			return this.c.e;
		}
		return "Unknown";
	}

	// Token: 0x0600005E RID: 94 RVA: 0x0000546C File Offset: 0x0000446C
	public override string d()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (this.c != null)
		{
			if (this.b == null)
			{
				this.c();
			}
			this.a(stringBuilder, this.y());
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600005F RID: 95 RVA: 0x000054A8 File Offset: 0x000044A8
	private new void a(StringBuilder A_0, object[] A_1)
	{
		int num = 0;
		foreach (object obj in A_1)
		{
			if (num > 0)
			{
				A_0.Append(' ');
			}
			if (obj is object[])
			{
				A_0.Append('{');
				this.a(A_0, (object[])obj);
				A_0.Append('}');
			}
			else
			{
				A_0.AppendFormat("arg{0}:{1}", num, obj.ToString());
			}
			num++;
		}
	}

	// Token: 0x0400001F RID: 31
	private new int a;

	// Token: 0x04000020 RID: 32
	protected new byte[] b;

	// Token: 0x04000021 RID: 33
	private new a6 c;
}
