using System;
using System.Drawing;

// Token: 0x02000020 RID: 32
internal class f : y
{
	// Token: 0x060000A1 RID: 161 RVA: 0x0000906C File Offset: 0x0000806C
	public f()
	{
		this.a = 0f;
		this.b = 0f;
		this.c = 0f;
		this.d = 0f;
		this.e = 0f;
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x000090B8 File Offset: 0x000080B8
	public override void a(Graphics A_0, int A_1, int A_2, int A_3, int A_4)
	{
		if (A_0 == null)
		{
			return;
		}
		if (this.b == null)
		{
			return;
		}
		new SolidBrush(this.b.ForeColor);
		SolidBrush brush = new SolidBrush(this.b.k);
		Rectangle rect = new Rectangle(0, 0, 0, 0);
		Rectangle rect2 = new Rectangle(0, 0, A_3, A_4);
		A_0.FillRectangle(new SolidBrush(this.b.BackColor), rect2);
		if (this.a == null)
		{
			return;
		}
		if (A_4 != this.b.Height)
		{
			new Font(this.b.Font.FontFamily, this.b.Font.Size * (float)A_4 / (float)this.b.Height, this.b.Font.Style);
		}
		else
		{
			Font font = this.b.Font;
		}
		this.a.b();
		string text = this.b.e;
		if (text == null)
		{
			text = "";
		}
		if (this.a.v != 0 && text.Length > this.a.v)
		{
			text = text.Substring(0, this.a.v);
		}
		text = this.a.b(text);
		text = this.a.a(text, this.b.l);
		string text2 = this.a.a(text);
		int num = (int)((double)(this.d * A_0.DpiX * this.b.g) + 0.5);
		int num2 = (int)((double)(this.e * A_0.DpiX * this.b.g) + 0.5);
		int num3 = (int)((double)(this.a * A_0.DpiY * this.b.g) + 0.5);
		int num4 = (int)((double)(this.b * A_0.DpiY * this.b.g) + 0.5);
		int num5 = (int)((double)(this.c * A_0.DpiY * this.b.g) + 0.5);
		int num6 = A_1;
		foreach (char c in text2)
		{
			rect.X = num6;
			rect.Width = num;
			char c2 = c;
			switch (c2)
			{
			case 'A':
				rect.Y = A_2;
				rect.Height = num3 + num5;
				break;
			case 'B':
				rect.Y = A_2;
				rect.Height = num3 + num4;
				break;
			case 'C':
				break;
			case 'D':
				rect.Y = A_2 + num3 - num5;
				rect.Height = num4 + num5;
				break;
			default:
				if (c2 == 'T')
				{
					rect.Y = A_2 + num3 - num5;
					rect.Height = num5 * 2;
				}
				break;
			}
			A_0.FillRectangle(brush, rect);
			num6 += num + num2;
		}
	}

	// Token: 0x0400008E RID: 142
	public new float a;

	// Token: 0x0400008F RID: 143
	public new float b;

	// Token: 0x04000090 RID: 144
	public float c;

	// Token: 0x04000091 RID: 145
	public float d;

	// Token: 0x04000092 RID: 146
	public float e;
}
