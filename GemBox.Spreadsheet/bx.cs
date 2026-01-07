using System;
using System.Collections;
using System.IO;
using System.Reflection;

// Token: 0x02000070 RID: 112
[DefaultMember("Item")]
internal class bx : IEnumerable
{
	// Token: 0x06000419 RID: 1049 RVA: 0x000249CC File Offset: 0x000239CC
	public int a(en A_0)
	{
		return this.a.Add(A_0);
	}

	// Token: 0x0600041A RID: 1050 RVA: 0x000249DC File Offset: 0x000239DC
	public void a(BinaryWriter A_0)
	{
		using (IEnumerator enumerator = this.b())
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				en en = (en)obj;
				en.b(A_0);
			}
		}
	}

	// Token: 0x0600041B RID: 1051 RVA: 0x00024A30 File Offset: 0x00023A30
	public void a(BinaryReader A_0, bf A_1)
	{
		en en = null;
		while (A_0.PeekChar() != -1)
		{
			en = en.a(A_0, en, A_1);
			if (en == null)
			{
				return;
			}
			this.a(en);
		}
	}

	// Token: 0x0600041C RID: 1052 RVA: 0x00024A60 File Offset: 0x00023A60
	public void a()
	{
		int num = 0;
		using (IEnumerator enumerator = this.b())
		{
			while (enumerator.MoveNext())
			{
				object obj = enumerator.Current;
				en en = (en)obj;
				en.d = num;
				en.g();
				num += en.e();
			}
		}
	}

	// Token: 0x0600041D RID: 1053 RVA: 0x00024ACC File Offset: 0x00023ACC
	public en a(int A_0)
	{
		return (en)this.a[A_0];
	}

	// Token: 0x0600041E RID: 1054 RVA: 0x00024ADF File Offset: 0x00023ADF
	public IEnumerator b()
	{
		return this.a.GetEnumerator();
	}

	// Token: 0x04000359 RID: 857
	private ArrayList a = new ArrayList();
}
