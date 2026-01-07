using System;
using System.Drawing;
using GemBox.Spreadsheet;

// Token: 0x02000104 RID: 260
internal class d2
{
	// Token: 0x060008E5 RID: 2277 RVA: 0x0003D8AC File Offset: 0x0003C8AC
	public d2()
	{
		this.a = FillPatternStyle.None;
		this.b = Color.Black;
		this.c = Color.White;
	}

	// Token: 0x060008E6 RID: 2278 RVA: 0x0003D8DF File Offset: 0x0003C8DF
	public d2(FillPatternStyle A_0, Color A_1, Color A_2)
	{
		this.a = A_0;
		this.b = A_1;
		this.c = A_2;
	}

	// Token: 0x060008E7 RID: 2279 RVA: 0x0003D90C File Offset: 0x0003C90C
	public virtual int a()
	{
		int num = 0;
		num ^= this.a.GetHashCode();
		if (this.a != FillPatternStyle.None)
		{
			num ^= this.b.GetHashCode();
			if (this.a != FillPatternStyle.Solid)
			{
				num ^= this.c.GetHashCode();
			}
		}
		return num;
	}

	// Token: 0x060008E8 RID: 2280 RVA: 0x0003D968 File Offset: 0x0003C968
	public virtual bool a(object A_0)
	{
		d2 d = (d2)A_0;
		return d.a == this.a && (this.a == FillPatternStyle.None || (d.b.ToArgb() == this.b.ToArgb() && (this.a == FillPatternStyle.Solid || d.c.ToArgb() == this.c.ToArgb())));
	}

	// Token: 0x040005DC RID: 1500
	public FillPatternStyle a;

	// Token: 0x040005DD RID: 1501
	public Color b;

	// Token: 0x040005DE RID: 1502
	public Color c;

	// Token: 0x040005DF RID: 1503
	public int d = -1;

	// Token: 0x040005E0 RID: 1504
	public int e = -1;
}
