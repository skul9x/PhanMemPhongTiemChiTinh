using System;
using System.Collections;
using System.Reflection;

// Token: 0x02000061 RID: 97
[DefaultMember("Item")]
internal class bx : ICloneable
{
	// Token: 0x0600040A RID: 1034 RVA: 0x00015FF0 File Offset: 0x00014FF0
	public bx()
	{
		this.a = new ArrayList();
		this.b = new Hashtable();
	}

	// Token: 0x0600040B RID: 1035 RVA: 0x0001600E File Offset: 0x0001500E
	private void a(z A_0)
	{
		this.a.Add(A_0);
		this.b.Add(A_0.o(), this.a.Count - 1);
	}

	// Token: 0x0600040C RID: 1036 RVA: 0x00016040 File Offset: 0x00015040
	private void b(int A_0)
	{
		string key = this.c(A_0).o();
		this.b.Remove(key);
		this.a.RemoveAt(A_0);
		this.b();
	}

	// Token: 0x0600040D RID: 1037 RVA: 0x00016078 File Offset: 0x00015078
	private void c()
	{
		this.a.Clear();
		this.b.Clear();
	}

	// Token: 0x0600040E RID: 1038 RVA: 0x00016090 File Offset: 0x00015090
	public object i()
	{
		bx bx = new bx();
		foreach (object obj in this.a)
		{
			z z = (z)obj;
			bx.a.Add(z.ak());
		}
		bx.b = (Hashtable)this.b.Clone();
		return bx;
	}

	// Token: 0x0600040F RID: 1039 RVA: 0x00016118 File Offset: 0x00015118
	private void a(bx A_0)
	{
		this.a = (ArrayList)A_0.a.Clone();
		this.b();
		foreach (object obj in this.a)
		{
			(obj as z).b(new EventHandler(this.a));
		}
	}

	// Token: 0x06000410 RID: 1040 RVA: 0x00016198 File Offset: 0x00015198
	private void b()
	{
		this.b.Clear();
		int num = 0;
		foreach (object obj in this.a)
		{
			z z = (z)obj;
			this.b.Add(z.o(), num++);
		}
	}

	// Token: 0x06000411 RID: 1041 RVA: 0x00016218 File Offset: 0x00015218
	public int j()
	{
		return this.a.Count;
	}

	// Token: 0x06000412 RID: 1042 RVA: 0x00016225 File Offset: 0x00015225
	private int a()
	{
		return this.a.Capacity;
	}

	// Token: 0x06000413 RID: 1043 RVA: 0x00016232 File Offset: 0x00015232
	private void a(int A_0)
	{
		if (A_0 == 0)
		{
			this.a.Clear();
			this.b.Clear();
		}
		this.a.Capacity = A_0;
	}

	// Token: 0x06000414 RID: 1044 RVA: 0x0001625C File Offset: 0x0001525C
	public int a(string A_0)
	{
		object obj = this.b[A_0];
		if (obj == null)
		{
			return -1;
		}
		return (int)obj;
	}

	// Token: 0x06000415 RID: 1045 RVA: 0x00016284 File Offset: 0x00015284
	private void a(object A_0, EventArgs A_1)
	{
		z z = (z)A_0;
		int num = 0;
		object obj = this.b[z.ae()];
		if (obj != null)
		{
			num = (int)obj;
			this.b.Remove(z.ae());
		}
		this.b.Add(z.o(), num);
	}

	// Token: 0x06000416 RID: 1046 RVA: 0x000162E0 File Offset: 0x000152E0
	internal void b(int A_0, z A_1)
	{
		if (A_0 < 0 || A_0 >= this.f())
		{
			throw b2.a(1);
		}
		if (A_0 >= this.a.Count)
		{
			throw new ArgumentOutOfRangeException();
		}
		string key = A_1.o();
		if (key == "")
		{
			throw new ArgumentException("The directory item name is empty");
		}
		A_1.b(new EventHandler(this.a));
		string key2 = (this.a[A_0] as z).o();
		this.b.Remove(key2);
		this.a[A_0] = A_1;
		this.b.Add(key, A_0);
	}

	// Token: 0x06000417 RID: 1047 RVA: 0x0001638A File Offset: 0x0001538A
	internal z d(int A_0)
	{
		if (A_0 < 0 || A_0 >= this.f())
		{
			throw b2.a(1);
		}
		return (z)this.a[A_0];
	}

	// Token: 0x06000418 RID: 1048 RVA: 0x000163B1 File Offset: 0x000153B1
	public z c(int A_0)
	{
		return this.d(A_0);
	}

	// Token: 0x06000419 RID: 1049 RVA: 0x000163BA File Offset: 0x000153BA
	public void a(int A_0, z A_1)
	{
		this.b(A_0, A_1);
	}

	// Token: 0x0600041A RID: 1050 RVA: 0x000163C4 File Offset: 0x000153C4
	public void b(z A_0)
	{
		this.a(A_0);
		A_0.b(new EventHandler(this.a));
	}

	// Token: 0x0600041B RID: 1051 RVA: 0x000163DF File Offset: 0x000153DF
	public int f()
	{
		return this.h();
	}

	// Token: 0x0600041C RID: 1052 RVA: 0x000163E8 File Offset: 0x000153E8
	protected virtual void g()
	{
		try
		{
			this.a = null;
			this.b = null;
		}
		finally
		{
			base.Finalize();
		}
	}

	// Token: 0x0600041D RID: 1053 RVA: 0x0001641C File Offset: 0x0001541C
	internal int h()
	{
		return this.j();
	}

	// Token: 0x0600041E RID: 1054 RVA: 0x00016424 File Offset: 0x00015424
	public void e(int A_0)
	{
		if (A_0 < 0 || A_0 >= this.f())
		{
			throw b2.a(1);
		}
		this.b(A_0);
	}

	// Token: 0x0600041F RID: 1055 RVA: 0x00016441 File Offset: 0x00015441
	public void d()
	{
		this.c();
	}

	// Token: 0x06000420 RID: 1056 RVA: 0x0001644C File Offset: 0x0001544C
	public void e()
	{
		for (int i = 0; i < this.f(); i++)
		{
			this.c(i).d(false);
		}
	}

	// Token: 0x06000421 RID: 1057 RVA: 0x00016478 File Offset: 0x00015478
	public bool a(string A_0, ref int A_1)
	{
		int num;
		if ((num = this.a(A_0)) != -1)
		{
			A_1 = num;
			return true;
		}
		return false;
	}

	// Token: 0x04000305 RID: 773
	private ArrayList a;

	// Token: 0x04000306 RID: 774
	private Hashtable b;
}
