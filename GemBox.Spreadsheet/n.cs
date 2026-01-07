using System;

// Token: 0x02000091 RID: 145
internal class n : WeakReference
{
	// Token: 0x0600052C RID: 1324 RVA: 0x000272C8 File Offset: 0x000262C8
	public n(el A_0, c4 A_1) : base(A_1)
	{
		this.b = A_0;
		this.a = A_1.GetHashCode();
	}

	// Token: 0x0600052D RID: 1325 RVA: 0x000272E4 File Offset: 0x000262E4
	public override int GetHashCode()
	{
		return this.a;
	}

	// Token: 0x0600052E RID: 1326 RVA: 0x000272EC File Offset: 0x000262EC
	public override bool Equals(object obj)
	{
		n n = (n)obj;
		if (object.ReferenceEquals(this, n))
		{
			return true;
		}
		object obj2;
		try
		{
			obj2 = this.Target;
		}
		catch (InvalidOperationException)
		{
			obj2 = null;
		}
		if (obj2 == null)
		{
			if (!this.c)
			{
				this.b.a(this);
			}
			return false;
		}
		object obj3;
		try
		{
			obj3 = n.Target;
		}
		catch (InvalidOperationException)
		{
			obj3 = null;
		}
		if (obj3 == null)
		{
			if (!n.c)
			{
				this.b.a(n);
			}
			return false;
		}
		return obj2.Equals(obj3);
	}

	// Token: 0x040003A5 RID: 933
	private int a;

	// Token: 0x040003A6 RID: 934
	private el b;

	// Token: 0x040003A7 RID: 935
	internal bool c;
}
