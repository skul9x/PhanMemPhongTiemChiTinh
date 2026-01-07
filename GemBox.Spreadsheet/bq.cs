using System;
using System.Collections;
using System.IO;
using System.Reflection;

// Token: 0x02000010 RID: 16
[DefaultMember("Item")]
internal class bq : ct, IEnumerable
{
	// Token: 0x06000096 RID: 150 RVA: 0x00005B69 File Offset: 0x00004B69
	internal bq(string A_0) : base(A_0)
	{
	}

	// Token: 0x06000097 RID: 151 RVA: 0x00005B80 File Offset: 0x00004B80
	public ct b(string A_0)
	{
		foreach (object obj in this.a)
		{
			ct ct = (ct)obj;
			if (ct.e() == A_0)
			{
				return ct;
			}
		}
		throw new u("No entry with the specified name.");
	}

	// Token: 0x06000098 RID: 152 RVA: 0x00005BF0 File Offset: 0x00004BF0
	public ct b(int A_0)
	{
		return (ct)this.a[A_0];
	}

	// Token: 0x06000099 RID: 153 RVA: 0x00005C04 File Offset: 0x00004C04
	public void a(string A_0)
	{
		for (int i = 0; i < this.a.Count; i++)
		{
			if (((ct)this.a[i]).e() == A_0)
			{
				this.a(i);
				return;
			}
		}
		throw new u("No entry with the specified name.");
	}

	// Token: 0x0600009A RID: 154 RVA: 0x00005C57 File Offset: 0x00004C57
	public void a(int A_0)
	{
		this.a.RemoveAt(A_0);
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00005C65 File Offset: 0x00004C65
	public int b()
	{
		return this.a.Count;
	}

	// Token: 0x0600009C RID: 156 RVA: 0x00005C72 File Offset: 0x00004C72
	public IEnumerator a()
	{
		return this.a.GetEnumerator();
	}

	// Token: 0x0600009D RID: 157 RVA: 0x00005C80 File Offset: 0x00004C80
	public bq d(string A_0)
	{
		bq bq = new bq(A_0);
		this.a.Add(bq);
		return bq;
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00005CA4 File Offset: 0x00004CA4
	public b3 a(string A_0, byte[] A_1)
	{
		b3 b = new b3(A_0, A_1);
		this.a.Add(b);
		return b;
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00005CC8 File Offset: 0x00004CC8
	public b3 a(string A_0, int A_1, aj A_2)
	{
		b3 b = new b3(A_0, A_1, A_2);
		this.a.Add(b);
		return b;
	}

	// Token: 0x060000A0 RID: 160 RVA: 0x00005CEC File Offset: 0x00004CEC
	public void a(ch A_0)
	{
		this.a(A_0, null);
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x00005CF8 File Offset: 0x00004CF8
	public void a(ch A_0, object A_1)
	{
		this.a(1, A_0, new ArrayList
		{
			A_1,
			null
		});
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x00005D25 File Offset: 0x00004D25
	public void a(bq A_0, bool A_1)
	{
		if (A_0 == null)
		{
			throw new u("Storage argument can't be null (Nothing).");
		}
		A_0.a(new ch(bq.a), this);
		if (!A_1)
		{
			this.c();
		}
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x00005D51 File Offset: 0x00004D51
	public void c()
	{
		this.a(new ch(bq.b));
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00005D65 File Offset: 0x00004D65
	internal void a(ct A_0)
	{
		this.a.Add(A_0);
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00005D74 File Offset: 0x00004D74
	internal bool a(int A_0, ch A_1, ArrayList A_2)
	{
		using (IEnumerator enumerator = this.a())
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				ct ct = (ct)obj;
				d d = new d(ct, this, A_0, true, true, true, ArrayList.FixedSize(A_2));
				A_1(d);
				if (!d.f())
				{
					return false;
				}
				if (d.a())
				{
					bq bq = ct as bq;
					if (bq != null)
					{
						A_2.Add(null);
						bool flag = bq.a(A_0 + 1, A_1, A_2);
						A_2.RemoveAt(A_2.Count - 1);
						if (!flag)
						{
							return false;
						}
					}
				}
				if (!d.e())
				{
					break;
				}
			}
		}
		return true;
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x00005E38 File Offset: 0x00004E38
	private static void b(d A_0)
	{
		b3 b = A_0.c() as b3;
		if (b != null)
		{
			b.c();
		}
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x00005E5C File Offset: 0x00004E5C
	private static void a(d A_0)
	{
		bq bq = (bq)A_0.d()[A_0.b() - 1];
		b3 b = A_0.c() as b3;
		if (b != null)
		{
			bq.a a_ = new bq.a(b);
			bq.a(b.e(), b.b(), new aj(a_.a));
			return;
		}
		bq bq2 = A_0.c() as bq;
		A_0.d()[A_0.b()] = bq.d(bq2.e());
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x00005EE4 File Offset: 0x00004EE4
	public void c(string A_0)
	{
		using (FileStream fileStream = new FileStream(A_0, FileMode.Create))
		{
			this.a(fileStream);
		}
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x00005F1C File Offset: 0x00004F1C
	public void a(Stream A_0)
	{
		using (fr fr = new fr())
		{
			fr.e().a(this, true);
			fr.a(A_0);
		}
	}

	// Token: 0x04000039 RID: 57
	private ArrayList a = new ArrayList();

	// Token: 0x02000011 RID: 17
	private class a
	{
		// Token: 0x060000AA RID: 170 RVA: 0x00005F60 File Offset: 0x00004F60
		public a(b3 A_0)
		{
			this.a = A_0;
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00005F6F File Offset: 0x00004F6F
		public byte[] a(b3 A_0)
		{
			return this.a.a();
		}

		// Token: 0x0400003A RID: 58
		private b3 a;
	}
}
