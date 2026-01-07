using System;
using System.IO;

// Token: 0x0200007A RID: 122
internal class b6 : d3
{
	// Token: 0x06000447 RID: 1095 RVA: 0x000250F5 File Offset: 0x000240F5
	public b6(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(b6.a, A_0, A_1)
	{
	}

	// Token: 0x06000448 RID: 1096 RVA: 0x00025104 File Offset: 0x00024104
	public b6(int A_0, int A_1, en A_2) : base(b6.a)
	{
		base.b(null);
		this.b = A_0;
		this.c = A_1;
		this.d = A_2;
	}

	// Token: 0x06000449 RID: 1097 RVA: 0x0002512D File Offset: 0x0002412D
	protected override int a(object[] A_0, object[] A_1, int A_2)
	{
		return (A_2 - 2) / 8;
	}

	// Token: 0x0600044A RID: 1098 RVA: 0x00025134 File Offset: 0x00024134
	protected override int a()
	{
		if (this.m() != null)
		{
			return this.m().Length;
		}
		return 10;
	}

	// Token: 0x0600044B RID: 1099 RVA: 0x0002514C File Offset: 0x0002414C
	protected override void c()
	{
		base.e(new object[]
		{
			(ushort)this.b,
			new object[]
			{
				(uint)(this.d.d + this.c),
				(ushort)this.c
			}
		});
	}

	// Token: 0x0400036D RID: 877
	private new static a6 a = eq.a("ExtSST");

	// Token: 0x0400036E RID: 878
	private new int b;

	// Token: 0x0400036F RID: 879
	private new int c;

	// Token: 0x04000370 RID: 880
	private new en d;
}
