using System;
using System.Collections;

// Token: 0x0200006F RID: 111
internal class du
{
	// Token: 0x06000411 RID: 1041 RVA: 0x00024809 File Offset: 0x00023809
	internal du()
	{
	}

	// Token: 0x06000412 RID: 1042 RVA: 0x0002481C File Offset: 0x0002381C
	internal du(du A_0)
	{
		this.a = (Hashtable)A_0.a.Clone();
	}

	// Token: 0x06000413 RID: 1043 RVA: 0x00024845 File Offset: 0x00023845
	public void a(d3 A_0)
	{
		this.a(A_0, A_0.g());
	}

	// Token: 0x06000414 RID: 1044 RVA: 0x00024854 File Offset: 0x00023854
	public void a(d3 A_0, int A_1)
	{
		ArrayList arrayList = (ArrayList)this.a[A_1];
		if (arrayList != null)
		{
			arrayList.Add(A_0);
			return;
		}
		arrayList = new ArrayList();
		arrayList.Add(A_0);
		this.a[A_1] = arrayList;
	}

	// Token: 0x06000415 RID: 1045 RVA: 0x000248A4 File Offset: 0x000238A4
	public void a(bx A_0, string A_1)
	{
		int f = eq.a(A_1).f;
		this.a(A_0, f);
	}

	// Token: 0x06000416 RID: 1046 RVA: 0x000248C8 File Offset: 0x000238C8
	public void a(bx A_0, int A_1)
	{
		ArrayList arrayList = (ArrayList)this.a[A_1];
		if (arrayList != null)
		{
			foreach (object obj in arrayList)
			{
				d3 a_ = (d3)obj;
				A_0.a(a_);
			}
		}
	}

	// Token: 0x06000417 RID: 1047 RVA: 0x00024938 File Offset: 0x00023938
	public void a(du A_0, string A_1)
	{
		int f = eq.a(A_1).f;
		this.a(A_0, f);
	}

	// Token: 0x06000418 RID: 1048 RVA: 0x0002495C File Offset: 0x0002395C
	public void a(du A_0, int A_1)
	{
		ArrayList arrayList = (ArrayList)A_0.a[A_1];
		if (arrayList != null)
		{
			foreach (object obj in arrayList)
			{
				d3 a_ = (d3)obj;
				this.a(a_, A_1);
			}
		}
	}

	// Token: 0x04000358 RID: 856
	private Hashtable a = new Hashtable();
}
