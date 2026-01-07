using System;
using System.Drawing;
using GemBox.Spreadsheet;

// Token: 0x02000018 RID: 24
internal class d0 : c4
{
	// Token: 0x060000D0 RID: 208 RVA: 0x0000626C File Offset: 0x0000526C
	public d0(be A_0, bool A_1, string A_2, int A_3)
	{
		LineStyle[] array = new LineStyle[5];
		this.p = array;
		base..ctor(A_0, A_1);
		this.n = new c7(A_2, A_3);
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x00006330 File Offset: 0x00005330
	public override c4 a(el A_0)
	{
		return new d0((be)A_0, false, null, -1)
		{
			b = this.b,
			c = this.c,
			d = this.d,
			e = this.e,
			f = this.f,
			g = this.g,
			h = this.h,
			i = this.i,
			j = this.j,
			k = this.k,
			l = this.l,
			m = this.m,
			n = new c7(this.n),
			o = (Color[])this.o.Clone(),
			p = (LineStyle[])this.p.Clone(),
			q = this.q
		};
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00006428 File Offset: 0x00005428
	public override int a()
	{
		int num = 0;
		num ^= this.b.GetHashCode();
		num ^= this.c.GetHashCode();
		num ^= this.d.GetHashCode();
		num ^= this.e.GetHashCode();
		num ^= this.f.GetHashCode();
		num = cj.a(num, 8);
		num ^= this.g;
		num ^= this.h;
		num ^= this.i.GetHashCode();
		num ^= this.j.GetHashCode();
		num ^= this.k.GetHashCode();
		num ^= this.l.GetHashCode();
		num = cj.a(num, 8);
		num ^= this.m.GetHashCode();
		num ^= this.n.GetHashCode();
		num ^= this.q.GetHashCode();
		return num ^ d0.a(this.o, this.p, this.q);
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x0000653C File Offset: 0x0000553C
	public static int a(Color[] A_0, LineStyle[] A_1, MultipleBorders A_2)
	{
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			if ((A_2 & CellBorder.b((IndividualBorder)i)) != MultipleBorders.None)
			{
				num ^= A_1[i].GetHashCode();
				num ^= A_0[i].GetHashCode();
				num = cj.a(num, 5);
			}
		}
		if ((A_2 & MultipleBorders.Diagonal) != MultipleBorders.None)
		{
			num ^= A_1[4].GetHashCode();
			num ^= A_0[4].GetHashCode();
		}
		return num;
	}

	// Token: 0x060000D4 RID: 212 RVA: 0x000065BC File Offset: 0x000055BC
	public override bool a(object A_0)
	{
		d0 d = (d0)A_0;
		return d.b == this.b && d.c == this.c && d.d == this.d && d.e.ToArgb() == this.e.ToArgb() && d.f.ToArgb() == this.f.ToArgb() && d.g == this.g && d.h == this.h && d.i == this.i && d.j == this.j && d.k == this.k && d.l == this.l && !(d.m != this.m) && d.n.Equals(this.n) && d0.a(d.o, d.p, d.q, this.o, this.p, this.q);
	}

	// Token: 0x060000D5 RID: 213 RVA: 0x000066DC File Offset: 0x000056DC
	public static bool a(Color[] A_0, LineStyle[] A_1, MultipleBorders A_2, Color[] A_3, LineStyle[] A_4, MultipleBorders A_5)
	{
		if (A_2 != A_5)
		{
			return false;
		}
		if (A_2 == MultipleBorders.None)
		{
			return true;
		}
		for (int i = 0; i < 4; i++)
		{
			if ((A_2 & CellBorder.b((IndividualBorder)i)) != MultipleBorders.None)
			{
				if (A_0[i].ToArgb() != A_3[i].ToArgb())
				{
					return false;
				}
				if (A_1[i] != A_4[i])
				{
					return false;
				}
			}
		}
		if ((A_2 & MultipleBorders.Diagonal) != MultipleBorders.None)
		{
			if (A_0[4].ToArgb() != A_3[4].ToArgb())
			{
				return false;
			}
			if (A_1[4] != A_4[4])
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x04000051 RID: 81
	public new fi a;

	// Token: 0x04000052 RID: 82
	public HorizontalAlignmentStyle b;

	// Token: 0x04000053 RID: 83
	public new VerticalAlignmentStyle c = VerticalAlignmentStyle.Bottom;

	// Token: 0x04000054 RID: 84
	public FillPatternStyle d;

	// Token: 0x04000055 RID: 85
	public Color e = Color.White;

	// Token: 0x04000056 RID: 86
	public Color f = Color.Black;

	// Token: 0x04000057 RID: 87
	public int g;

	// Token: 0x04000058 RID: 88
	public int h;

	// Token: 0x04000059 RID: 89
	public bool i = true;

	// Token: 0x0400005A RID: 90
	public bool j;

	// Token: 0x0400005B RID: 91
	public bool k;

	// Token: 0x0400005C RID: 92
	public bool l;

	// Token: 0x0400005D RID: 93
	public string m = string.Empty;

	// Token: 0x0400005E RID: 94
	public c7 n;

	// Token: 0x0400005F RID: 95
	public Color[] o = new Color[]
	{
		Color.Black,
		Color.Black,
		Color.Black,
		Color.Black,
		Color.Black
	};

	// Token: 0x04000060 RID: 96
	public LineStyle[] p;

	// Token: 0x04000061 RID: 97
	public MultipleBorders q;

	// Token: 0x02000019 RID: 25
	[Flags]
	public new enum a
	{
		// Token: 0x04000063 RID: 99
		a = 0,
		// Token: 0x04000064 RID: 100
		b = 1,
		// Token: 0x04000065 RID: 101
		c = 2,
		// Token: 0x04000066 RID: 102
		d = 4,
		// Token: 0x04000067 RID: 103
		e = 8,
		// Token: 0x04000068 RID: 104
		f = 16,
		// Token: 0x04000069 RID: 105
		g = 32,
		// Token: 0x0400006A RID: 106
		h = 64,
		// Token: 0x0400006B RID: 107
		i = 128,
		// Token: 0x0400006C RID: 108
		j = 256,
		// Token: 0x0400006D RID: 109
		k = 512,
		// Token: 0x0400006E RID: 110
		l = 1024,
		// Token: 0x0400006F RID: 111
		m = 2048,
		// Token: 0x04000070 RID: 112
		n = 4096,
		// Token: 0x04000071 RID: 113
		o = 8192,
		// Token: 0x04000072 RID: 114
		p = 16384,
		// Token: 0x04000073 RID: 115
		q = 32768,
		// Token: 0x04000074 RID: 116
		r = 65536,
		// Token: 0x04000075 RID: 117
		s = 131072,
		// Token: 0x04000076 RID: 118
		t = 262144,
		// Token: 0x04000077 RID: 119
		u = 524288,
		// Token: 0x04000078 RID: 120
		v = 28,
		// Token: 0x04000079 RID: 121
		w = 1044480,
		// Token: 0x0400007A RID: 122
		x = 1635,
		// Token: 0x0400007B RID: 123
		y = 1048575
	}
}
