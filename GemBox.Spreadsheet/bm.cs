using System;
using System.Collections;
using System.IO;

// Token: 0x02000074 RID: 116
internal class bm : d3
{
	// Token: 0x0600042D RID: 1069 RVA: 0x00024C7D File Offset: 0x00023C7D
	public bm(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(bm.a, A_0, A_1)
	{
	}

	// Token: 0x0600042E RID: 1070 RVA: 0x00024C97 File Offset: 0x00023C97
	public bm() : base(bm.a)
	{
		base.b(null);
	}

	// Token: 0x0600042F RID: 1071 RVA: 0x00024CB6 File Offset: 0x00023CB6
	protected override int a(object[] A_0, object[] A_1, int A_2)
	{
		return (this.a() - 4) / 2;
	}

	// Token: 0x06000430 RID: 1072 RVA: 0x00024CC2 File Offset: 0x00023CC2
	protected override int a()
	{
		if (this.m() == null)
		{
			return 4 + this.c.Count * 2;
		}
		return base.m().Length;
	}

	// Token: 0x06000431 RID: 1073 RVA: 0x00024CE4 File Offset: 0x00023CE4
	protected override void c()
	{
		if (this.b == null)
		{
			base.e(new object[]
			{
				0U,
				new object[0]
			});
			return;
		}
		uint num = (uint)(this.d - this.b.d);
		en value = this;
		for (int i = this.c.Count - 1; i >= 0; i--)
		{
			if (this.c[i] == null)
			{
				this.c[i] = value;
			}
			else
			{
				value = (en)this.c[i];
			}
		}
		object[] array = new object[this.c.Count];
		int num2 = this.b.d + 20;
		for (int i = 0; i < this.c.Count; i++)
		{
			int d = ((en)this.c[i]).d;
			array[i] = (ushort)(d - num2);
			num2 = d;
		}
		base.e(new object[]
		{
			num,
			array
		});
	}

	// Token: 0x04000360 RID: 864
	private new static a6 a = eq.a("DBCell");

	// Token: 0x04000361 RID: 865
	public new en b;

	// Token: 0x04000362 RID: 866
	public new ArrayList c = new ArrayList();
}
