using System;
using System.Drawing;
using GemBox.Spreadsheet;

// Token: 0x02000105 RID: 261
internal class ff
{
	// Token: 0x060008E9 RID: 2281 RVA: 0x0003D9D4 File Offset: 0x0003C9D4
	public ff()
	{
		this.a = new Color[]
		{
			Color.Black,
			Color.Black,
			Color.Black,
			Color.Black,
			Color.Black
		};
		LineStyle[] array = new LineStyle[5];
		this.b = array;
		this.c = MultipleBorders.None;
	}

	// Token: 0x060008EA RID: 2282 RVA: 0x0003DA76 File Offset: 0x0003CA76
	public ff(Color[] A_0, LineStyle[] A_1, MultipleBorders A_2)
	{
		this.a = A_0;
		this.b = A_1;
		this.c = A_2;
	}

	// Token: 0x060008EB RID: 2283 RVA: 0x0003DAAA File Offset: 0x0003CAAA
	public virtual int a()
	{
		return d0.a(this.a, this.b, this.c);
	}

	// Token: 0x060008EC RID: 2284 RVA: 0x0003DAC4 File Offset: 0x0003CAC4
	public virtual bool a(object A_0)
	{
		ff ff = (ff)A_0;
		return d0.a(ff.a, ff.b, ff.c, this.a, this.b, this.c);
	}

	// Token: 0x040005E1 RID: 1505
	public Color[] a;

	// Token: 0x040005E2 RID: 1506
	public LineStyle[] b;

	// Token: 0x040005E3 RID: 1507
	public MultipleBorders c;

	// Token: 0x040005E4 RID: 1508
	public int[] d = new int[]
	{
		-1,
		-1,
		-1,
		-1,
		-1
	};
}
