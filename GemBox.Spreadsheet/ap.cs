using System;
using System.Collections;
using System.IO;
using GemBox.Spreadsheet;

// Token: 0x020000F9 RID: 249
internal class ap : MsoBaseRecord
{
	// Token: 0x06000875 RID: 2165 RVA: 0x0003C51D File Offset: 0x0003B51D
	public ap() : base(ap.a, a4.e)
	{
		base.b(null);
	}

	// Token: 0x06000876 RID: 2166 RVA: 0x0003C54C File Offset: 0x0003B54C
	public ap(BinaryReader A_0) : base(ap.a, A_0, a4.e)
	{
	}

	// Token: 0x06000877 RID: 2167 RVA: 0x0003C578 File Offset: 0x0003B578
	public new void b(b5 A_0)
	{
		if (this.b.Contains(A_0.c()))
		{
			this.a(A_0);
			return;
		}
		this.b.Add(A_0.c());
		this.c.Add(A_0);
	}

	// Token: 0x06000878 RID: 2168 RVA: 0x0003C5CC File Offset: 0x0003B5CC
	public override int a(BinaryReader A_0)
	{
		int num = base.a(A_0);
		int num2 = 0;
		while (num % 6 != 0)
		{
			num--;
			num2++;
		}
		int num3 = num / 6;
		for (int i = 0; i < num3; i++)
		{
			this.b(new b5(A_0));
		}
		for (int j = 0; j < num2; j++)
		{
			A_0.ReadByte();
		}
		return num;
	}

	// Token: 0x06000879 RID: 2169 RVA: 0x0003C628 File Offset: 0x0003B628
	protected override byte[] a(b4 A_0)
	{
		byte[] array = new byte[this.c.Count * 6];
		this.c = 51;
		this.b();
		this.a(array);
		return array;
	}

	// Token: 0x0600087A RID: 2170 RVA: 0x0003C660 File Offset: 0x0003B660
	protected override void c()
	{
		object[] a_ = new object[0];
		base.e(a_);
	}

	// Token: 0x0600087B RID: 2171 RVA: 0x0003C67C File Offset: 0x0003B67C
	private new void b()
	{
		int count = this.c.Count;
		if (count > 0)
		{
			int num = 1;
			int num2 = (int)(this.c[0] as b5).c();
			for (int i = 1; i < this.c.Count; i++)
			{
				b5 b = this.c[i] as b5;
				if (b.c() <= (bu)num2)
				{
					break;
				}
				num++;
				num2 = (int)b.c();
			}
			base.Instance = num;
		}
	}

	// Token: 0x0600087C RID: 2172 RVA: 0x0003C6F8 File Offset: 0x0003B6F8
	private new void a(byte[] A_0)
	{
		int num = 0;
		for (int i = 0; i < this.c.Count; i++)
		{
			b5 b = this.c[i] as b5;
			b.a().CopyTo(A_0, num);
			num += 6;
		}
	}

	// Token: 0x0600087D RID: 2173 RVA: 0x0003C740 File Offset: 0x0003B740
	private new void a(b5 A_0)
	{
		for (int i = 0; i < this.c.Count; i++)
		{
			b5 b = this.c[i] as b5;
			if (b.c() == A_0.c())
			{
				this.c[i] = A_0;
			}
		}
	}

	// Token: 0x04000592 RID: 1426
	private new static a6 a = eq.a("MSOFBTDGG");

	// Token: 0x04000593 RID: 1427
	private new ArrayList b = new ArrayList();

	// Token: 0x04000594 RID: 1428
	private new ArrayList c = new ArrayList();
}
