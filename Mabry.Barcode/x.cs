using System;
using System.Drawing;

// Token: 0x02000024 RID: 36
internal class x : y
{
	// Token: 0x060000AA RID: 170 RVA: 0x00009874 File Offset: 0x00008874
	private new float a(float A_0)
	{
		float num = A_0 - 1f;
		if (this.b != null)
		{
			num *= this.b.g - 1f;
		}
		return num + 1f;
	}

	// Token: 0x060000AB RID: 171 RVA: 0x000098B8 File Offset: 0x000088B8
	public override void a(Graphics A_0, int A_1, int A_2, int A_3, int A_4)
	{
		if (A_0 != null)
		{
			if (this.b != null)
			{
				Rectangle rectangle = new Rectangle(0, 0, A_3, A_4);
				Rectangle rectangle2 = new Rectangle(0, 0, 0, 0);
				if (this.a == null)
				{
					A_0.FillRectangle(new SolidBrush(Color.White), rectangle);
					return;
				}
				A_0.FillRectangle(new SolidBrush(this.b.BackColor), rectangle);
				SolidBrush a_ = new SolidBrush(this.b.ForeColor);
				SolidBrush solidBrush = new SolidBrush(this.b.k);
				Font font;
				if (A_4 != this.b.Height && this.b.Font.FontFamily != null)
				{
					font = new Font(this.b.Font.FontFamily, this.b.Font.Size * (float)A_4 / (float)this.b.Height, this.b.Font.Style);
				}
				else
				{
					font = this.b.Font;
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
				if (this.a.t)
				{
					text = text + "|" + this.b.f;
				}
				string text2 = this.a.a(text);
				bool flag = true;
				int i = 0;
				float num = 0f;
				while (i < text2.Length)
				{
					if (flag || i < text2.Length - 1)
					{
						goto IL_F7;
					}
					if (!this.a.a())
					{
						goto IL_F7;
					}
					IL_23:
					i++;
					flag = !flag;
					continue;
					IL_F7:
					num += this.a((float)(text2[i] - '0'));
					goto IL_23;
				}
				bool flag2 = false;
				Rectangle a_2 = new Rectangle(0, 0, 0, 0);
				float num2 = 0f;
				flag = true;
				i = 0;
				while (i < text2.Length)
				{
					float num3 = this.a((float)(text2[i] - '0'));
					rectangle2.X = (int)((num2 * (float)rectangle.Width + num / 2f) / num);
					rectangle2.Width = (int)((num3 * (float)rectangle.Width + num / 2f) / num);
					rectangle2.Y = rectangle.Y;
					rectangle2.Height = rectangle.Height;
					rectangle2 = this.a.a(i, rectangle2, font.Height);
					if (!flag2)
					{
						flag2 = true;
						a_2 = rectangle2;
					}
					else
					{
						if (rectangle2.X < a_2.X)
						{
							a_2.Width -= a_2.X - rectangle2.X;
							a_2.X = rectangle2.X;
						}
						if (rectangle2.Y < a_2.Y)
						{
							a_2.Height -= a_2.Y - rectangle2.Y;
							a_2.Y = rectangle2.Y;
						}
						if (rectangle2.X + rectangle2.Width > a_2.X + a_2.Width)
						{
							a_2.Width = rectangle2.X + rectangle2.Width - a_2.X;
						}
						if (rectangle2.Y + rectangle2.Height > a_2.Y + a_2.Height)
						{
							a_2.Height = rectangle2.Y + rectangle2.Height - a_2.Y;
						}
					}
					if (flag)
					{
						A_0.FillRectangle(solidBrush, rectangle2);
					}
					num2 += num3;
					i++;
					flag = !flag;
				}
				this.a.a(A_0, rectangle, font, a_);
				this.a.a(A_0, rectangle, a_2, solidBrush, num / num2);
				return;
			}
		}
	}
}
