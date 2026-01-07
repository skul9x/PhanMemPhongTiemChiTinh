using System;
using System.Drawing;
using GemBox.Spreadsheet;

// Token: 0x0200001C RID: 28
internal class c7
{
	// Token: 0x060000DF RID: 223 RVA: 0x000068C3 File Offset: 0x000058C3
	public c7(string A_0, int A_1)
	{
		this.b = A_0;
		this.c = A_1;
	}

	// Token: 0x060000E0 RID: 224 RVA: 0x00006900 File Offset: 0x00005900
	public c7(c7 A_0)
	{
		this.b = A_0.b;
		this.d = A_0.d;
		this.e = A_0.e;
		this.c = A_0.c;
		this.f = A_0.f;
		this.g = A_0.g;
		this.h = A_0.h;
		this.i = A_0.i;
	}

	// Token: 0x060000E1 RID: 225 RVA: 0x00006998 File Offset: 0x00005998
	public virtual int a()
	{
		int num = 0;
		num ^= this.b.GetHashCode();
		num ^= this.d.GetHashCode();
		num ^= this.e;
		num ^= this.c;
		num ^= this.f.GetHashCode();
		num = cj.a(num, 6);
		num ^= this.g.GetHashCode();
		num ^= this.h.GetHashCode();
		return num ^ this.i.GetHashCode();
	}

	// Token: 0x060000E2 RID: 226 RVA: 0x00006A28 File Offset: 0x00005A28
	public virtual bool a(object A_0)
	{
		c7 c = (c7)A_0;
		return !(c.b != this.b) && c.d.ToArgb() == this.d.ToArgb() && c.e == this.e && c.c == this.c && c.f == this.f && c.g == this.g && c.h == this.h && c.i == this.i;
	}

	// Token: 0x04000081 RID: 129
	public int a = -1;

	// Token: 0x04000082 RID: 130
	public string b;

	// Token: 0x04000083 RID: 131
	public int c = -1;

	// Token: 0x04000084 RID: 132
	public Color d = Color.Black;

	// Token: 0x04000085 RID: 133
	public int e = 400;

	// Token: 0x04000086 RID: 134
	public bool f;

	// Token: 0x04000087 RID: 135
	public bool g;

	// Token: 0x04000088 RID: 136
	public ScriptPosition h;

	// Token: 0x04000089 RID: 137
	public UnderlineStyle i;
}
