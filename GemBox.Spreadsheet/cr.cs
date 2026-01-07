using System;
using System.Collections;

// Token: 0x02000039 RID: 57
internal class cr : ArrayList
{
	// Token: 0x06000238 RID: 568 RVA: 0x000125AC File Offset: 0x000115AC
	public override int Add(object item)
	{
		object obj = this.a[item];
		if (obj != null)
		{
			return (int)obj;
		}
		return this.b(item);
	}

	// Token: 0x06000239 RID: 569 RVA: 0x000125D8 File Offset: 0x000115D8
	public int b(object A_0)
	{
		int num = this.c(A_0);
		this.a[A_0] = num;
		return num;
	}

	// Token: 0x0600023A RID: 570 RVA: 0x00012600 File Offset: 0x00011600
	protected int c(object A_0)
	{
		return base.Add(A_0);
	}

	// Token: 0x040001A4 RID: 420
	private Hashtable a = new Hashtable();
}
