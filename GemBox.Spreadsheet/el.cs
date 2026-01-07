using System;
using System.Collections;

// Token: 0x0200001A RID: 26
internal class el
{
	// Token: 0x060000D6 RID: 214 RVA: 0x00006760 File Offset: 0x00005760
	public el(int A_0)
	{
		this.e = A_0;
	}

	// Token: 0x060000D7 RID: 215 RVA: 0x00006790 File Offset: 0x00005790
	public c4 b()
	{
		return this.a;
	}

	// Token: 0x060000D8 RID: 216 RVA: 0x00006798 File Offset: 0x00005798
	public Queue c()
	{
		return this.d;
	}

	// Token: 0x060000D9 RID: 217 RVA: 0x000067A0 File Offset: 0x000057A0
	public void a(c4 A_0)
	{
		n n = new n(this, A_0);
		this.b.Add(n, n);
		this.a();
	}

	// Token: 0x060000DA RID: 218 RVA: 0x000067C8 File Offset: 0x000057C8
	public c4 b(c4 A_0)
	{
		n n = new n(this, A_0);
		n = (n)this.b[n];
		this.a();
		if (n == null)
		{
			return null;
		}
		c4 result;
		try
		{
			result = (c4)n.Target;
		}
		catch (InvalidOperationException)
		{
			result = null;
		}
		return result;
	}

	// Token: 0x060000DB RID: 219 RVA: 0x00006820 File Offset: 0x00005820
	internal void a(n A_0)
	{
		this.c.Enqueue(A_0);
	}

	// Token: 0x060000DC RID: 220 RVA: 0x00006830 File Offset: 0x00005830
	private void a()
	{
		while (this.c.Count > 0)
		{
			n n = (n)this.c.Dequeue();
			n.c = true;
			this.b.Remove(n);
		}
	}

	// Token: 0x0400007C RID: 124
	protected c4 a;

	// Token: 0x0400007D RID: 125
	private Hashtable b = new Hashtable();

	// Token: 0x0400007E RID: 126
	private Queue c = new Queue();

	// Token: 0x0400007F RID: 127
	private Queue d = new Queue();

	// Token: 0x04000080 RID: 128
	public int e;
}
