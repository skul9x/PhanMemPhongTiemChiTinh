using System;
using System.IO;
using System.Text.RegularExpressions;
using GemBox.Spreadsheet;

// Token: 0x0200000C RID: 12
internal class br : d3
{
	// Token: 0x06000060 RID: 96 RVA: 0x0000551D File Offset: 0x0000451D
	public string f()
	{
		return this.b;
	}

	// Token: 0x06000061 RID: 97 RVA: 0x00005525 File Offset: 0x00004525
	public new void b(string A_0)
	{
		this.b = A_0;
		this.c = (byte)A_0.Length;
	}

	// Token: 0x06000062 RID: 98 RVA: 0x0000553B File Offset: 0x0000453B
	public ushort i()
	{
		return this.d;
	}

	// Token: 0x06000063 RID: 99 RVA: 0x00005543 File Offset: 0x00004543
	public new void a(ushort A_0)
	{
		this.d = A_0;
	}

	// Token: 0x06000064 RID: 100 RVA: 0x0000554C File Offset: 0x0000454C
	public ExcelWorksheetCollection j()
	{
		return this.e;
	}

	// Token: 0x06000065 RID: 101 RVA: 0x00005554 File Offset: 0x00004554
	public new void a(ExcelWorksheetCollection A_0)
	{
		this.e = A_0;
	}

	// Token: 0x06000066 RID: 102 RVA: 0x0000555D File Offset: 0x0000455D
	public CellRange k()
	{
		return this.f;
	}

	// Token: 0x06000067 RID: 103 RVA: 0x00005565 File Offset: 0x00004565
	public new void a(CellRange A_0)
	{
		this.f = A_0;
	}

	// Token: 0x06000068 RID: 104 RVA: 0x0000556E File Offset: 0x0000456E
	public new object[] b()
	{
		return this.g;
	}

	// Token: 0x06000069 RID: 105 RVA: 0x00005576 File Offset: 0x00004576
	public new void c(object[] A_0)
	{
		this.g = A_0;
	}

	// Token: 0x0600006A RID: 106 RVA: 0x0000557F File Offset: 0x0000457F
	public object[] l()
	{
		return this.i;
	}

	// Token: 0x0600006B RID: 107 RVA: 0x00005587 File Offset: 0x00004587
	public new void b(object[] A_0)
	{
		this.i = A_0;
	}

	// Token: 0x0600006C RID: 108 RVA: 0x00005590 File Offset: 0x00004590
	public br(int A_0, BinaryReader A_1, en A_2, bf A_3) : base(br.a, A_0, A_1)
	{
	}

	// Token: 0x0600006D RID: 109 RVA: 0x0000559F File Offset: 0x0000459F
	public br(ExcelWorksheet A_0) : base(br.a)
	{
		this.h = A_0;
		base.b(null);
	}

	// Token: 0x0600006E RID: 110 RVA: 0x000055BC File Offset: 0x000045BC
	public new static byte[] a(ExcelWorksheet A_0, CellRange A_1, string A_2, ExcelWorksheetCollection A_3)
	{
		string text = string.Empty;
		c8 c;
		if (A_1.Width == 1 && A_1.Height == 1)
		{
			Match match = dp.e.Match(A_1.ToString());
			string text2 = match.Groups["Row"].Value;
			text2 = br.a(text2);
			string text3 = match.Groups["Column"].Value;
			text3 = br.a(text3);
			text = A_2 + "!" + text3 + text2;
			c = new f(A_0, bo.ay);
		}
		else
		{
			Match match2 = t.b.Match(A_1.ToString());
			string text4 = match2.Groups["Row1"].Value;
			text4 = br.a(text4);
			string text5 = match2.Groups["Column1"].Value;
			text5 = br.a(text5);
			string text6 = match2.Groups["Row2"].Value;
			text6 = br.a(text6);
			string text7 = match2.Groups["Column2"].Value;
			text7 = br.a(text7);
			text = string.Concat(new string[]
			{
				A_2,
				"!",
				text5,
				text4,
				":",
				text7,
				text6
			});
			c = new aa(bo.a1, A_3);
		}
		c.a(new object[]
		{
			text,
			A_3
		});
		return c.b();
	}

	// Token: 0x0600006F RID: 111 RVA: 0x0000574C File Offset: 0x0000474C
	private new static string a(string A_0)
	{
		if (A_0[0] != dp.f)
		{
			A_0 = A_0.Insert(0, dp.f.ToString());
		}
		return A_0;
	}

	// Token: 0x06000070 RID: 112 RVA: 0x0000577E File Offset: 0x0000477E
	protected override int a()
	{
		if (this.m() != null)
		{
			return this.m().Length;
		}
		return 15 + this.b.Length * 2 + this.g.Length;
	}

	// Token: 0x06000071 RID: 113 RVA: 0x000057AA File Offset: 0x000047AA
	protected override int a(object[] A_0, object[] A_1, int A_2)
	{
		if (A_0[1] != null)
		{
			return (int)((ushort)A_0[2]);
		}
		return 3;
	}

	// Token: 0x06000072 RID: 114 RVA: 0x000057BB File Offset: 0x000047BB
	protected override byte a(object[] A_0)
	{
		return (byte)A_0[1];
	}

	// Token: 0x06000073 RID: 115 RVA: 0x000057C8 File Offset: 0x000047C8
	protected override void c()
	{
		if (this.i == null || this.i.Length == 0)
		{
			this.i = new object[]
			{
				0,
				0,
				0
			};
		}
		base.e(new object[]
		{
			this.i,
			this.c,
			(ushort)this.g.Length,
			this.i(),
			new ExcelStringWithoutLength(this.b),
			this.g
		});
	}

	// Token: 0x04000022 RID: 34
	private new static a6 a = eq.a("NAME");

	// Token: 0x04000023 RID: 35
	private new string b;

	// Token: 0x04000024 RID: 36
	private new byte c;

	// Token: 0x04000025 RID: 37
	private new ushort d;

	// Token: 0x04000026 RID: 38
	private new ExcelWorksheetCollection e;

	// Token: 0x04000027 RID: 39
	private CellRange f;

	// Token: 0x04000028 RID: 40
	private object[] g;

	// Token: 0x04000029 RID: 41
	private ExcelWorksheet h;

	// Token: 0x0400002A RID: 42
	private object[] i;
}
