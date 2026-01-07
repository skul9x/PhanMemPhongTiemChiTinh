using System;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x02000036 RID: 54
	internal class JNSF : JNSE
	{
		// Token: 0x06000C51 RID: 3153 RVA: 0x00043CB0 File Offset: 0x00041EB0
		internal JNSF(UICommandBar commandBar)
		{
			this.a = commandBar;
			this.c = new JNSD(this.a);
			this.a = new JNSD(this.a);
			this.b = new JNSD(this.a);
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x00043D04 File Offset: 0x00041F04
		internal new bool a()
		{
			if (this.a.aF() == null)
			{
				return true;
			}
			if (!this.a.aF().ControlBox)
			{
				return false;
			}
			if (!this.a.aF().MinimizeBox && !this.a.aF().MaximizeBox)
			{
				return false;
			}
			FormBorderStyle formBorderStyle = this.a.aF().FormBorderStyle;
			if (formBorderStyle != FormBorderStyle.None)
			{
				switch (formBorderStyle)
				{
				case FormBorderStyle.FixedToolWindow:
				case FormBorderStyle.SizableToolWindow:
					break;
				default:
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x00043D84 File Offset: 0x00041F84
		public new UICommandBar a()
		{
			return this.a;
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x00043D8C File Offset: 0x00041F8C
		public new void a(UICommandBar A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x00043D95 File Offset: 0x00041F95
		public new JNSD a()
		{
			return this.a;
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x00043D9D File Offset: 0x00041F9D
		public new void a(JNSD A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x00043DA6 File Offset: 0x00041FA6
		public new JNSD b()
		{
			return this.b;
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x00043DAE File Offset: 0x00041FAE
		public new void b(JNSD A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x00043DB7 File Offset: 0x00041FB7
		public new JNSD c()
		{
			return this.c;
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x00043DBF File Offset: 0x00041FBF
		public new void c(JNSD A_1)
		{
			this.c = A_1;
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x00043DC8 File Offset: 0x00041FC8
		public new JNSD d()
		{
			return this.d;
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x00043DD0 File Offset: 0x00041FD0
		public new void d(JNSD A_1)
		{
			if (this.d != A_1)
			{
				if (this.d != null)
				{
					this.d.c(false);
					this.d.d(false);
				}
				this.d = A_1;
				if (this.d != null)
				{
					this.d.c(true);
					if (this.d.d)
					{
						this.d.d(true);
					}
				}
			}
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00043E3C File Offset: 0x0004203C
		public new void a(MouseEventArgs A_1)
		{
			if (this.c.d)
			{
				this.c.d = false;
				if (this.c.c.Contains(A_1.X, A_1.Y))
				{
					this.a.aI();
				}
			}
			if (this.a.d)
			{
				this.a.d = false;
				if (this.a.c.Contains(A_1.X, A_1.Y))
				{
					this.a.aJ();
				}
			}
			if (this.b.d)
			{
				this.b.d = false;
				if (this.b.c.Contains(A_1.X, A_1.Y))
				{
					this.a.aH();
				}
			}
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00043F10 File Offset: 0x00042110
		public new void b(MouseEventArgs A_1)
		{
			JNSD jnsd = this.a(A_1.X, A_1.Y);
			if (jnsd != null && jnsd.b())
			{
				jnsd.d(true);
				jnsd.d = true;
			}
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x00043F4C File Offset: 0x0004214C
		public new string a()
		{
			if (this.d() == null || this.a() == null)
			{
				return global::a.a("");
			}
			if (this.d() == this.a())
			{
				return this.a().CommandManager.BuiltInTexts[CommandsBuiltInText.Minimize];
			}
			if (this.d() == this.b())
			{
				return this.a().CommandManager.BuiltInTexts[CommandsBuiltInText.Close];
			}
			if (this.d() == this.c())
			{
				return this.a().CommandManager.BuiltInTexts[CommandsBuiltInText.Restore];
			}
			return global::a.a("");
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x00043FF0 File Offset: 0x000421F0
		public new bool a(MouseEventArgs A_1)
		{
			bool result = false;
			JNSD jnsd = this.a(A_1.X, A_1.Y);
			if (jnsd != null && !jnsd.b())
			{
				jnsd = null;
			}
			if (jnsd != this.d())
			{
				result = true;
			}
			this.d(jnsd);
			return result;
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x00044034 File Offset: 0x00042234
		public new JNSD a(int A_1, int A_2)
		{
			Rectangle rectangle = this.c.c;
			rectangle.Inflate(1, 1);
			if (rectangle.Contains(A_1, A_2) && this.c.a())
			{
				return this.c;
			}
			rectangle = this.b.c;
			rectangle.Inflate(1, 1);
			if (rectangle.Contains(A_1, A_2) && this.b.a())
			{
				return this.b;
			}
			rectangle = this.a.c;
			rectangle.Inflate(1, 1);
			if (rectangle.Contains(A_1, A_2) && this.a.a())
			{
				return this.a;
			}
			return null;
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x000440E0 File Offset: 0x000422E0
		public new void a(Rectangle A_1, bool A_2, int A_3)
		{
			if (A_2)
			{
				this.c.X = A_1.Right - this.c.Width;
				int y = this.c.Y + (this.c.Height - 16) / 2;
				int num = this.c.X;
				if (num < A_3)
				{
					num = A_3;
				}
				this.a.c = new Rectangle(num, y, 16, 16);
				num += 17;
				this.c.c = new Rectangle(num, y, 16, 16);
				num += 17;
				this.b.c = new Rectangle(num, y, 16, 16);
			}
			else
			{
				this.c.Y = A_1.Bottom - this.c.Height;
				int num2 = this.c.Y;
				int x = this.c.X + (this.c.Width - 16) / 2;
				if (num2 < A_3)
				{
					num2 = A_3;
				}
				this.a.c = new Rectangle(x, num2, 16, 16);
				num2 += 17;
				this.c.c = new Rectangle(x, num2, 16, 16);
				num2 += 17;
				this.b.c = new Rectangle(x, num2, 16, 16);
			}
			if (this.a.aF() != null)
			{
				Form form = this.a().aF();
				if (!form.ControlBox)
				{
					this.b.b(false);
					this.c.b(false);
					this.a.b(false);
					return;
				}
				this.b.b(true);
				if (!form.MinimizeBox)
				{
					this.a.b(false);
				}
				else
				{
					this.a.b(true);
				}
				this.c.b(true);
				if (!this.a())
				{
					this.a.a(false);
					this.c.a(false);
				}
			}
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x000442D0 File Offset: 0x000424D0
		internal new void a(Graphics A_1, JNSAX A_2, UIStateStyles A_3, VisualStyle A_4, Color A_5)
		{
			if (this.a.a())
			{
				this.a(A_1, this.a, A_2, A_3, A_4);
				Image image = JNSBD.a(JNSAC.y());
				if (image != null)
				{
					JNSBD.a(A_1, image, this.a.c, A_5);
				}
			}
			if (this.c.a())
			{
				this.a(A_1, this.c, A_2, A_3, A_4);
				Image image = JNSBD.a(JNSAC.C());
				if (image != null)
				{
					JNSBD.a(A_1, image, this.c.c, A_5);
				}
			}
			if (this.b.a())
			{
				this.a(A_1, this.b, A_2, A_3, A_4);
				Image image = JNSBD.a(JNSAC.i());
				if (image != null)
				{
					JNSBD.a(A_1, image, this.b.c, A_5);
				}
			}
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x000443A0 File Offset: 0x000425A0
		internal new UIFormatStyle a(UIStateStyles A_1, bool A_2, bool A_3, bool A_4)
		{
			if (!this.a.Enabled)
			{
				A_4 = false;
			}
			UIFormatStyle uiformatStyle = new UIFormatStyle(A_1.FormatStyle);
			if (!A_4)
			{
				uiformatStyle = uiformatStyle.a(A_1.DisabledFormatStyle);
			}
			else if (A_3 && A_2)
			{
				uiformatStyle = uiformatStyle.a(A_1.PressedFormatStyle);
			}
			else if (A_3)
			{
				uiformatStyle = uiformatStyle.a(A_1.SelectedFormatStyle);
			}
			else if (A_2)
			{
				uiformatStyle = uiformatStyle.a(A_1.HotFormatStyle);
			}
			return uiformatStyle;
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x00044414 File Offset: 0x00042614
		private new void a(Graphics A_1, JNSD A_2, JNSAX A_3, UIStateStyles A_4, VisualStyle A_5)
		{
			if (A_3 != null && !JNSBD.a(A_5))
			{
				A_3.c(A_1, A_2.c, A_2.b(), A_2.c(), A_2.d(), false);
				return;
			}
			if (A_3 != null)
			{
				if (A_2.c() || A_2.d())
				{
					A_3.a(A_1, A_2.c, A_2.c(), A_2.d(), A_2.b(), true, this.a);
					return;
				}
			}
			else
			{
				UIFormatStyle uiformatStyle = this.a(A_4, A_2.c(), A_2.d(), A_2.b());
				JNSBD.a(A_1, uiformatStyle, this.c, A_2.c);
				if (A_5 == VisualStyle.Standard)
				{
					Color backColor = uiformatStyle.BackColor;
					if (backColor.IsEmpty)
					{
						backColor = this.a.b;
					}
					if (!A_2.d())
					{
						JNSBD.a(A_1, backColor, A_2.c, BorderStyle.Raised);
					}
					else
					{
						JNSBD.a(A_1, backColor, A_2.c, BorderStyle.Sunken);
					}
				}
				else if (A_2.c() || A_2.d())
				{
					Pen pen = new Pen(uiformatStyle.a(A_2.c(), A_2.d(), this.a.z()));
					JNSBD.a(A_1, pen, A_2.c);
					pen.Dispose();
				}
				uiformatStyle.b();
			}
		}

		// Token: 0x04000369 RID: 873
		internal new bool a = true;

		// Token: 0x0400036A RID: 874
		private new UICommandBar a;

		// Token: 0x0400036B RID: 875
		private new JNSD a;

		// Token: 0x0400036C RID: 876
		private new JNSD b;

		// Token: 0x0400036D RID: 877
		private new JNSD c;

		// Token: 0x0400036E RID: 878
		private new JNSD d;
	}
}
