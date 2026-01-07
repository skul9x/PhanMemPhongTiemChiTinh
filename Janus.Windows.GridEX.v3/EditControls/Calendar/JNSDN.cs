using System;
using System.Drawing;
using System.Globalization;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX.EditControls.Calendar
{
	// Token: 0x0200017F RID: 383
	internal class JNSDN : Control
	{
		// Token: 0x06001AEF RID: 6895 RVA: 0x0009F26C File Offset: 0x0009D46C
		internal JNSDN()
		{
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint, true);
			this.b();
			this.a();
			base.SetStyle(ControlStyles.Opaque, true);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
		}

		// Token: 0x06001AF0 RID: 6896 RVA: 0x0009F374 File Offset: 0x0009D574
		private void a()
		{
			this.a = new JNSEL();
			this.a.a = this;
			this.a = new Timer();
			this.a.Visible = false;
			this.a.Location = new Point(7, 34);
			this.a.TabIndex = 0;
			this.a.Size = new Size(0, 0);
			this.a.Interval = 150;
			this.a.Tick += this.a;
			this.BackColor = SystemColors.Window;
			this.Text = global::a.a("ᒬᓊᓕᓎᓗᓍᓊᓛ");
		}

		// Token: 0x06001AF1 RID: 6897 RVA: 0x0009F422 File Offset: 0x0009D622
		protected void a(object A_1, EventArgs A_2)
		{
			this.a(this.a.AddMonths(this.g));
		}

		// Token: 0x06001AF2 RID: 6898 RVA: 0x0009F43C File Offset: 0x0009D63C
		private void b()
		{
			this.a = new JNSEM();
			this.g();
			this.a = DateTime.Now;
			this.a = (Font)base.Font.Clone();
			this.a = SystemColors.GrayText;
			if (this.b == null)
			{
				this.b = new Font(base.Font, FontStyle.Bold);
			}
		}

		// Token: 0x06001AF3 RID: 6899 RVA: 0x0009F4A0 File Offset: 0x0009D6A0
		protected override void OnMouseUp(MouseEventArgs e)
		{
			try
			{
				base.OnMouseUp(e);
				if (this.c)
				{
					this.a(false);
					if (this.a.a.Contains(e.X, e.Y))
					{
						this.c();
					}
					else
					{
						JNSDI.a(this, true);
					}
					this.c = false;
					this.p();
				}
				else if (this.d)
				{
					this.b(false);
					if (this.b.a.Contains(e.X, e.Y))
					{
						this.d();
					}
					this.d = false;
					this.p();
				}
				else
				{
					this.a.Enabled = false;
					this.a = false;
					this.a = null;
					if (base.ClientRectangle.Contains(e.X, e.Y))
					{
						JNSEN jnsen = this.a(e.X, e.Y);
						if (jnsen != null)
						{
							this.f(false);
						}
						else
						{
							this.p();
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001AF4 RID: 6900 RVA: 0x0009F5B4 File Offset: 0x0009D7B4
		private void c()
		{
			this.c(DateTime.Now.Date);
			this.f(false);
		}

		// Token: 0x06001AF5 RID: 6901 RVA: 0x0009F5E0 File Offset: 0x0009D7E0
		private void d()
		{
			this.e = true;
			this.f(false);
		}

		// Token: 0x06001AF6 RID: 6902 RVA: 0x0009F5F0 File Offset: 0x0009D7F0
		protected override void OnMouseMove(MouseEventArgs e)
		{
			try
			{
				base.OnMouseMove(e);
				if (this.c)
				{
					this.a(this.a.a.Contains(e.X, e.Y));
				}
				else if (this.d)
				{
					this.b(this.b.a.Contains(e.X, e.Y));
				}
				else if (this.a)
				{
					JNSEN jnsen = this.a(e.X, e.Y);
					if (jnsen != null)
					{
						this.a(new JNSDO(this.a, jnsen.a()));
					}
				}
				else if (e.Button == MouseButtons.None)
				{
					this.c(this.a.a.Contains(e.X, e.Y));
					this.d(this.b.a.Contains(e.X, e.Y));
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001AF7 RID: 6903 RVA: 0x0009F700 File Offset: 0x0009D900
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.c(false);
			this.a(false);
			this.c = false;
			this.b(false);
			this.b(false);
			this.d = false;
		}

		// Token: 0x06001AF8 RID: 6904 RVA: 0x0009F734 File Offset: 0x0009D934
		protected override void OnMouseDown(MouseEventArgs e)
		{
			try
			{
				base.OnMouseDown(e);
				if (this.b && !base.ClientRectangle.Contains(e.X, e.Y))
				{
					JNSDI.a(this, false);
					this.f(true);
				}
				else
				{
					for (int i = 0; i < 2; i++)
					{
						if (this.a[i].Contains(e.X, e.Y))
						{
							int num = this.h;
							if (i == 0)
							{
								this.g = -this.h;
							}
							else
							{
								this.g = this.h;
							}
							this.a(this.a.AddMonths(this.g));
							this.a.Enabled = true;
							return;
						}
					}
					JNSEM jnsem = this.b(e.X, e.Y);
					if (jnsem != null)
					{
						this.i = jnsem.a();
						Rectangle rectangle = jnsem.a().a;
						rectangle.Inflate(-12, -1);
						Point point = rectangle.Location;
						point = base.PointToScreen(point);
						this.a.BackColor = this.a.WindowColor;
						this.a.ForeColor = this.a.WindowTextColor;
						this.a.Font = this.Font;
						this.a.a(new DateTime(jnsem.c(), jnsem.b(), 1));
						this.a.a = SystemColors.Highlight;
						this.a.b = SystemColors.HighlightText;
						Color color = this.a.i();
						this.a.a = color;
						if (color.IsEmpty || color.A == 0)
						{
							this.a.a = SystemColors.Highlight;
						}
						color = this.a.ForeColor;
						this.a.b = color;
						if (color.IsEmpty)
						{
							if (this.a.a == SystemColors.Highlight)
							{
								this.a.b = SystemColors.HighlightText;
							}
							else
							{
								this.a.b = SystemColors.WindowText;
							}
						}
						this.a.a(point, rectangle.Size, (DateTime)this.a.b(), this.a.b());
					}
					else
					{
						JNSEN jnsen = this.a(e.X, e.Y);
						if (jnsen != null)
						{
							switch (this.a)
							{
							case SelectionStyleEnum.Single:
								this.c(jnsen.a());
								break;
							case SelectionStyleEnum.Range:
								this.a = jnsen.a();
								this.a(new JNSDO(jnsen.a(), jnsen.a()));
								this.a = true;
								break;
							}
						}
						else
						{
							this.c(false);
							this.d(false);
							if (this.a.a.Contains(e.X, e.Y))
							{
								this.a(true);
								this.c = true;
							}
							else if (this.b.a.Contains(e.X, e.Y))
							{
								this.b(true);
								this.d = true;
							}
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001AF9 RID: 6905 RVA: 0x0009FAA4 File Offset: 0x0009DCA4
		private JNSEN a(int A_1, int A_2)
		{
			JNSEN result;
			try
			{
				int num = A_2 / this.a.a().Height;
				int num2 = A_1 / this.a.a().Width;
				if (num > this.f - 1 || num2 > this.e - 1)
				{
					result = null;
				}
				else
				{
					JNSEM jnsem = this.a[num, num2];
					result = jnsem.b(A_1, A_2);
				}
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001AFA RID: 6906 RVA: 0x0009FB28 File Offset: 0x0009DD28
		protected override void OnPaint(PaintEventArgs pe)
		{
			this.b(pe.Graphics);
			this.a(pe.Graphics);
		}

		// Token: 0x06001AFB RID: 6907 RVA: 0x0009FB44 File Offset: 0x0009DD44
		private void a(Graphics A_1)
		{
			JNSDD jnsdd = this.a;
			Rectangle a_ = base.ClientRectangle;
			if (jnsdd != null && jnsdd.a())
			{
				Pen pen = new Pen(jnsdd.a().a(GridColors.ControlBorder));
				a_ = JNSDI.a(A_1, pen, a_);
				pen.Dispose();
				return;
			}
			if (jnsdd != null && jnsdd.b)
			{
				Pen pen2 = new Pen(jnsdd.a().a(GridColors.ControlBorder));
				JNSDI.a(A_1, pen2, a_);
				pen2.Dispose();
				return;
			}
			JNSDI.a(A_1, this.a, a_, BorderStyle.Flat);
		}

		// Token: 0x06001AFC RID: 6908 RVA: 0x0009FBCC File Offset: 0x0009DDCC
		private void b(Graphics A_1)
		{
			this.e(false);
			Rectangle clientRectangle = base.ClientRectangle;
			A_1.FillRectangle(this.a.f(), clientRectangle);
			if (this.e > 0 && this.f > 0)
			{
				JNSEM jnsem = this.a[0, 0];
				this.a(A_1, jnsem);
				this.b(A_1, jnsem);
				int num = jnsem.a(5, 0).a().Bottom + 2;
				int x = jnsem.a(5, 0).a().X;
				int right = jnsem.a(5, 6).a().Right;
				if (this.a.b)
				{
					Pen pen = new Pen(this.a.a().a(GridColors.Gridline));
					A_1.DrawLine(pen, x, num, right, num);
					pen.Dispose();
				}
				else
				{
					A_1.DrawLine(this.a.g(), x, num, right, num);
				}
			}
			JNSE jnse = new JNSE(this.a, this.a);
			if (this.a.c)
			{
				jnse.a(A_1, this.a.a, this.Font, this.a, this.a.a, this.a.b, this.RightToLeft == RightToLeft.Yes);
			}
			if (this.b.c)
			{
				jnse.a(A_1, this.b.a, this.Font, this.b, this.b.a, this.b.b, this.RightToLeft == RightToLeft.Yes);
			}
		}

		// Token: 0x06001AFD RID: 6909 RVA: 0x0009FD74 File Offset: 0x0009DF74
		private void a(Graphics A_1, JNSEM A_2)
		{
			Rectangle rectangle = A_2.a().a;
			JNSCC jnscc = new JNSCC(this.a.b());
			jnscc.a(StringAlignment.Center);
			if (this.a.a())
			{
				Brush brush = new SolidBrush(this.a.a().a(GridColors.HeaderGradient));
				A_1.FillRectangle(brush, rectangle);
				brush.Dispose();
				jnscc.a(A_1, A_2.a(), rectangle, this.Font, this.a.a().a(GridColors.HeaderText));
			}
			else if (this.a.b)
			{
				this.a(A_1, A_2, A_2.a());
			}
			else
			{
				this.a.a(A_1, rectangle, A_2.a().b, A_2.a().a);
				jnscc.a(A_1, A_2.a(), rectangle, this.Font, this.a.b());
			}
			Rectangle a_ = new Rectangle(rectangle.Left, rectangle.Top, rectangle.Height, rectangle.Height);
			this.a.b(A_1, a_, -1, A_2.a().a, A_2.a().d);
			a_ = new Rectangle(rectangle.Right - rectangle.Height, rectangle.Top, rectangle.Height, rectangle.Height);
			this.a.b(A_1, a_, 1, A_2.a().a, A_2.a().d);
			jnscc.c();
		}

		// Token: 0x06001AFE RID: 6910 RVA: 0x0009FEFC File Offset: 0x0009E0FC
		private JNSEM b(int A_1, int A_2)
		{
			for (int i = 0; i < this.f; i++)
			{
				for (int j = 0; j < this.e; j++)
				{
					JNSEM jnsem = this.a[i, j];
					Rectangle rectangle = jnsem.a().a;
					rectangle.Inflate(-12, -1);
					if (rectangle.Contains(A_1, A_2))
					{
						return jnsem;
					}
				}
			}
			return null;
		}

		// Token: 0x06001AFF RID: 6911 RVA: 0x0009FF60 File Offset: 0x0009E160
		private void b(Graphics A_1, JNSEM A_2)
		{
			JNSCC jnscc = new JNSCC(this.a.b());
			jnscc.a(StringAlignment.Far);
			Pen pen;
			if (this.a.a() == VisualStyle.Standard && !this.a.b)
			{
				pen = this.a.e();
			}
			else
			{
				pen = new Pen(this.a.a().a(GridColors.Gridline));
			}
			for (int i = 0; i < 7; i++)
			{
				JNSEN jnsen = A_2.a(i);
				Rectangle rectangle = jnsen.a();
				rectangle.Height--;
				A_1.DrawLine(pen, rectangle.Left, rectangle.Bottom, rectangle.Right, rectangle.Bottom);
				jnscc.a(A_1, this.a[i], rectangle, base.Font, this.a.g());
			}
			if (pen != this.a.e())
			{
				pen.Dispose();
			}
			Brush brush;
			Brush brush2;
			if (this.a.a())
			{
				brush = new SolidBrush(this.a.a().a(GridColors.PressedElementGradient));
				brush2 = new SolidBrush(this.a.a().a(GridColors.ButtonText));
			}
			else
			{
				brush = new SolidBrush(this.o().i());
				if (this.o().ForeColor.IsEmpty)
				{
					brush2 = new SolidBrush(this.a.WindowTextColor);
				}
				else
				{
					brush2 = new SolidBrush(this.o().ForeColor);
				}
			}
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < 7; j++)
				{
					JNSEN jnsen = A_2.a(i, j);
					Rectangle rectangle = jnsen.a();
					bool flag;
					if (this.a == SelectionStyleEnum.Single)
					{
						flag = (jnsen.a() == this.b);
					}
					else
					{
						flag = jnsen.d();
					}
					Brush brush3;
					if (flag && jnsen.b())
					{
						A_1.FillRectangle(brush, rectangle);
						brush3 = brush2;
					}
					else if (jnsen.a())
					{
						brush3 = this.a.e();
					}
					else
					{
						brush3 = this.a.g();
					}
					if (brush3 == null)
					{
						brush3 = this.a.g();
					}
					if (jnsen.b())
					{
						Font font;
						if (jnsen.c())
						{
							font = this.b;
						}
						else
						{
							font = base.Font;
						}
						jnscc.a(A_1, jnsen.a(), rectangle, font, brush3);
						if (this.f && jnsen.a() == DateTime.Today)
						{
							Pen pen2 = new Pen(this.b);
							A_1.DrawRectangle(pen2, rectangle);
							pen2.Dispose();
						}
					}
				}
			}
			brush.Dispose();
			brush2.Dispose();
			jnscc.c();
		}

		// Token: 0x06001B00 RID: 6912 RVA: 0x000A0218 File Offset: 0x0009E418
		private void a(Graphics A_1, JNSEM A_2, Rectangle A_3)
		{
			JNSN jnsn = new JNSN(LayoutItemType.ColumnHeader, null, new GridEXColumn
			{
				Caption = A_2.a()
			}, A_3);
			jnsn.c = A_2.a().b;
			jnsn.d = A_2.a().a;
			GridEXFormatStyle gridEXFormatStyle = new GridEXFormatStyle();
			gridEXFormatStyle.TextAlignment = TextAlignment.Center;
			gridEXFormatStyle.ForeColor = this.a.a().a(GridColors.HeaderText);
			JNSAC jnsac = this.a.a().a(jnsn);
			jnsac.PaintBackground(A_1, jnsn, gridEXFormatStyle, A_3, false, false);
			jnsac.PaintAddornments(A_1, jnsn, gridEXFormatStyle, A_3);
			jnsac.PaintForeground(A_1, jnsn, gridEXFormatStyle, A_3, false, false);
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06001B01 RID: 6913 RVA: 0x000A02BB File Offset: 0x0009E4BB
		// (set) Token: 0x06001B02 RID: 6914 RVA: 0x000A02C3 File Offset: 0x0009E4C3
		public override Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				base.Font = value;
				this.b = new Font(base.Font, FontStyle.Bold);
				this.a = (Font)value.Clone();
				this.e();
				this.h();
			}
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x000A02FC File Offset: 0x0009E4FC
		protected internal void e()
		{
			if (base.IsDisposed || base.Disposing)
			{
				return;
			}
			this.g();
			try
			{
				if (this.a != null)
				{
					this.a = this.a.a().d();
				}
				this.a = new JNSEM();
				Graphics graphics = base.CreateGraphics();
				graphics.PageUnit = GraphicsUnit.Pixel;
				this.a = (int)graphics.MeasureString(global::a.a("ᒡᒡ"), this.a).Height;
				if (this.a != null && this.a.a())
				{
					this.a += 8;
				}
				else
				{
					this.a += 6;
				}
				SizeF sizeF = graphics.MeasureString(global::a.a("ᒡᒡ"), this.b);
				this.b = (int)sizeF.Width + 2;
				this.c = (int)sizeF.Height + 3;
				for (int i = 0; i < 7; i++)
				{
					sizeF = graphics.MeasureString(this.a[i], base.Font);
					if ((int)sizeF.Width + 4 > this.b)
					{
						this.b = (int)sizeF.Width + 2;
					}
				}
				this.d = this.b;
				Rectangle a_ = new Rectangle(1, 1, this.d * 2 + this.b * 7, this.a);
				if (this.a != null && this.a.a())
				{
					a_.Y += 4;
					a_.Height -= 4;
					a_.Inflate(-4, 0);
				}
				this.a.a(a_);
				this.a.a(this.b, this.c, this.d, new Point(0, 0));
				graphics.Dispose();
			}
			catch
			{
			}
		}

		// Token: 0x06001B04 RID: 6916 RVA: 0x000A04EC File Offset: 0x0009E6EC
		private bool f()
		{
			string name = Application.CurrentCulture.Name;
			return string.Compare(name, global::a.a("ᓣᓑᒖᒬᒱᒼ"), true) == 0 || string.Compare(name, global::a.a("ᓣᓑᒖᒶᒸ"), true) == 0 || (string.Compare(name, global::a.a("ᓣᓑᒖᒬᒷ"), true) == 0 || string.Compare(name, global::a.a("ᓣᓑᒖᒼᒰ"), true) == 0) || string.Compare(name, global::a.a("ᓣᓑᒖᒽᓀ"), true) == 0 || string.Compare(name, global::a.a("ᓑᓎᒖᒲᒵ"), true) == 0;
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x000A0580 File Offset: 0x0009E780
		private void g()
		{
			bool flag = this.f();
			DateTimeFormatInfo dateTimeFormat = JNSDI.a().DateTimeFormat;
			int num;
			if (this.a == DaysOfWeekEnum.Default)
			{
				num = (int)dateTimeFormat.FirstDayOfWeek;
			}
			else
			{
				num = (int)this.a;
			}
			for (int i = 0; i < 7; i++)
			{
				if (num == 7)
				{
					num = 0;
				}
				string text = dateTimeFormat.GetAbbreviatedDayName((DayOfWeek)num);
				if (this.a == DayOfWeekAbbreviationEnum.UseFirstLetter)
				{
					if (!flag)
					{
						text = text.Substring(0, 1);
					}
					else
					{
						text = DateTimeFormatInfo.CurrentInfo.GetShortestDayName((DayOfWeek)num);
					}
				}
				this.a[i] = text;
				num++;
			}
		}

		// Token: 0x06001B06 RID: 6918 RVA: 0x000A0604 File Offset: 0x0009E804
		protected internal void h()
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Size size = this.a.a();
			int num = this.f;
			int num2 = this.e;
			this.e = clientRectangle.Width / size.Width;
			if (this.e == 0)
			{
				this.e = 1;
			}
			this.f = clientRectangle.Height / size.Height;
			if (this.f == 0)
			{
				this.f = 1;
			}
			if (num2 != this.e || num != this.f)
			{
				base.Invalidate();
			}
			base.Size = new Size(size.Width * this.e, size.Height * this.f);
		}

		// Token: 0x06001B07 RID: 6919 RVA: 0x000A06B9 File Offset: 0x0009E8B9
		private void a(bool A_1)
		{
			if (A_1 != this.a.a)
			{
				this.a.a = A_1;
				base.Invalidate(this.a.a);
			}
		}

		// Token: 0x06001B08 RID: 6920 RVA: 0x000A06E6 File Offset: 0x0009E8E6
		private void b(bool A_1)
		{
			if (A_1 != this.b.a)
			{
				this.b.a = A_1;
				base.Invalidate(this.b.a);
			}
		}

		// Token: 0x06001B09 RID: 6921 RVA: 0x000A0713 File Offset: 0x0009E913
		private void c(bool A_1)
		{
			if (A_1 != this.a.b)
			{
				this.a.b = A_1;
				base.Invalidate(this.a.a);
			}
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x000A0740 File Offset: 0x0009E940
		private void d(bool A_1)
		{
			if (A_1 != this.b.b)
			{
				this.b.b = A_1;
				base.Invalidate(this.b.a);
			}
		}

		// Token: 0x06001B0B RID: 6923 RVA: 0x000A0770 File Offset: 0x0009E970
		protected internal void i()
		{
			if (base.IsDisposed || base.Disposing)
			{
				return;
			}
			this.f = 1;
			this.e = 1;
			Size size = this.a.a();
			int num = size.Height;
			this.b.c = (this.n().Length > 0);
			this.b.d = true;
			this.a.c = (this.m().Length > 0);
			this.a.d = true;
			if (this.a.Length > 0 || this.b.Length > 0)
			{
				Graphics graphics = base.CreateGraphics();
				int num2 = (int)this.a.GetHeight(graphics);
				num += num2 + 21;
				this.a = new Rectangle(0, size.Height, size.Width, num2 + 21);
				int num3 = size.Width / 3;
				int num4 = 0;
				int num5 = 0;
				if (this.a.Length > 0)
				{
					num4 = (int)graphics.MeasureString(this.a, this.a, -1).Width + 8;
					if (num4 < num3)
					{
						num4 = num3;
					}
				}
				if (this.b.Length > 0)
				{
					num5 = (int)graphics.MeasureString(this.b, this.a, -1).Width + 8;
					if (num5 < num3)
					{
						num5 = num3;
					}
				}
				if (num4 > num5)
				{
					num5 = num4;
				}
				else
				{
					num4 = num5;
				}
				num3 = size.Width - 3;
				if (num4 + num5 > num3)
				{
					if (this.b.Length > 0 && this.a.Length > 0)
					{
						num4 = num3 / 2;
						num5 = num4;
					}
					else if (this.b.Length > 0)
					{
						num5 = num3;
					}
					else
					{
						num4 = num3;
					}
				}
				if (this.b.Length > 0)
				{
					if (this.m().Length > 0)
					{
						int num6 = (size.Width - (num4 + num5)) / 3;
						this.a.a = new Rectangle(num6, size.Height + 7, num4, num2 + 8);
						this.b.a = this.a.a;
						this.b.a.Offset(num6 + num4, 0);
					}
					else
					{
						int x = (size.Width - num5) / 2;
						this.b.a = new Rectangle(x, size.Height + 7, num5, num2 + 8);
						this.a.a = Rectangle.Empty;
					}
				}
				else if (this.a.Length > 0)
				{
					int x2 = (size.Width - num4) / 2;
					this.a.a = new Rectangle(x2, size.Height + 7, num4, num2 + 8);
					this.b.a = Rectangle.Empty;
				}
				graphics.Dispose();
			}
			else
			{
				this.a = Rectangle.Empty;
				this.a.a = Rectangle.Empty;
				this.b.a = Rectangle.Empty;
			}
			base.Size = new Size(size.Width + 2, num + 2);
		}

		// Token: 0x06001B0C RID: 6924 RVA: 0x000A0A93 File Offset: 0x0009EC93
		public void a(DateTime A_1)
		{
			this.a = new DateTime(A_1.Year, A_1.Month, 1);
			this.e(false);
			this.j();
			base.Invalidate();
		}

		// Token: 0x06001B0D RID: 6925 RVA: 0x000A0AC4 File Offset: 0x0009ECC4
		private void e(bool A_1)
		{
			Point a_ = new Point(0, 0);
			int num = 0;
			if (this.a.a().Width == 0 || this.a.a().Height == 0)
			{
				this.e();
			}
			if (A_1 || this.a.GetUpperBound(0) + 1 != this.f || this.a.GetUpperBound(1) + 1 != this.e)
			{
				this.a = new JNSEM[this.f, this.e];
				for (int i = 0; i < this.f; i++)
				{
					for (int j = 0; j < this.e; j++)
					{
						JNSEM jnsem = new JNSEM();
						jnsem.a(num);
						jnsem.a(this.a.a().a);
						jnsem.a(this.b, this.c, this.d, a_);
						this.a[i, j] = jnsem;
						a_.X += this.a.a().Width;
						num++;
					}
					a_.X = 0;
					a_.Y += this.a.a().Height;
				}
				this.j();
				this.a[0] = new Rectangle(1, 1, this.a - 2, this.a - 2);
				this.a[1] = new Rectangle(base.ClientRectangle.Right - this.a - 1, 1, this.a - 2, this.a - 2);
				base.Invalidate();
			}
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x000A0C98 File Offset: 0x0009EE98
		private void j()
		{
			DateTime dateTime = this.a;
			for (int i = 0; i < this.f; i++)
			{
				for (int j = 0; j < this.e; j++)
				{
					JNSEM jnsem = this.a[i, j];
					jnsem.b(dateTime.Month);
					jnsem.c(dateTime.Year);
					bool a_ = i == 0 & j == 0;
					bool a_2 = i == this.f - 1 & j == this.e - 1;
					jnsem.a(a_, a_2, this.a);
					dateTime = dateTime.AddMonths(1);
				}
			}
			if (this.a.Length > 0)
			{
				this.a = new JNSDO(this.a[0, 0].a().a(), this.a[this.f - 1, this.e - 1].a().b());
			}
			this.k();
		}

		// Token: 0x06001B0F RID: 6927 RVA: 0x000A0DA4 File Offset: 0x0009EFA4
		internal void a(object A_1)
		{
			if (A_1 != null)
			{
				this.a(((DateTime)A_1).AddMonths(-this.i));
			}
			JNSDI.a(this, true);
		}

		// Token: 0x06001B10 RID: 6928 RVA: 0x000A0DD8 File Offset: 0x0009EFD8
		private void k()
		{
			try
			{
				if (this.a == SelectionStyleEnum.Range)
				{
					JNSDO a_ = this.b;
					this.b = new JNSDO(null, null);
					this.a(a_);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001B11 RID: 6929 RVA: 0x000A0E20 File Offset: 0x0009F020
		private JNSEM b(object A_1)
		{
			if (A_1 == null || !(A_1 is DateTime))
			{
				return null;
			}
			if (JNSDI.a(A_1, this.a.a()) < 0 || JNSDI.a(A_1, this.a.b()) > 0)
			{
				return null;
			}
			for (int i = 0; i < this.f; i++)
			{
				for (int j = 0; j < this.e; j++)
				{
					JNSEM jnsem = this.a[i, j];
					if (JNSDI.a(A_1, jnsem.a().a()) >= 0 && JNSDI.a(A_1, jnsem.a().b()) <= 0)
					{
						return jnsem;
					}
				}
			}
			return null;
		}

		// Token: 0x06001B12 RID: 6930 RVA: 0x000A0EC6 File Offset: 0x0009F0C6
		public object l()
		{
			if (!this.e)
			{
				return this.b;
			}
			return null;
		}

		// Token: 0x06001B13 RID: 6931 RVA: 0x000A0EE0 File Offset: 0x0009F0E0
		public void c(object A_1)
		{
			this.e = false;
			if (A_1 == null)
			{
				A_1 = DateTime.Now.Date;
				this.e = true;
			}
			this.b(this.b);
			this.b = (DateTime)A_1;
			if (this.b < this.a)
			{
				this.a(new DateTime(this.b.Year, this.b.Month, 1));
				return;
			}
			int num = this.a.Length;
			if (num == 0)
			{
				num = 1;
			}
			DateTime dateTime = this.a.AddMonths(num - 1);
			dateTime = new DateTime(dateTime.Year, dateTime.Month, DateTime.DaysInMonth(dateTime.Year, dateTime.Month));
			if (this.b > dateTime)
			{
				dateTime = new DateTime(this.b.Year, this.b.Month, 1);
				this.a(dateTime);
				return;
			}
			this.b(this.b);
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x000A0FE8 File Offset: 0x0009F1E8
		private JNSEN d(object A_1)
		{
			if (A_1 == null || !(A_1 is DateTime))
			{
				return null;
			}
			if (JNSDI.a(A_1, this.a.a()) < 0 || JNSDI.a(A_1, this.a.b()) > 0)
			{
				return null;
			}
			JNSEM jnsem = this.b(A_1);
			if (jnsem != null)
			{
				return jnsem.a(A_1);
			}
			return null;
		}

		// Token: 0x06001B15 RID: 6933 RVA: 0x000A1040 File Offset: 0x0009F240
		private void b(DateTime A_1)
		{
			JNSEN jnsen = this.d(A_1);
			if (jnsen != null)
			{
				this.a(jnsen.a());
			}
		}

		// Token: 0x06001B16 RID: 6934 RVA: 0x000A1069 File Offset: 0x0009F269
		private void a(Rectangle A_1)
		{
			base.Invalidate(A_1);
		}

		// Token: 0x06001B17 RID: 6935 RVA: 0x000A1074 File Offset: 0x0009F274
		public void a(JNSDO A_1)
		{
			Region region = new Region(new Rectangle(0, 0, 0, 0));
			JNSDO jnsdo = A_1;
			if (JNSDI.a(jnsdo.a(), jnsdo.b()) > 0)
			{
				DateTime dateTime = (DateTime)jnsdo.a();
				jnsdo.a(jnsdo.b());
				jnsdo.b(dateTime);
			}
			int num = JNSDN.a((DateTime)jnsdo.a(), (DateTime)jnsdo.b());
			if (num > this.j)
			{
				if (this.a == null)
				{
					jnsdo.b(((DateTime)jnsdo.a()).AddDays((double)this.j));
				}
				else if (JNSDI.a(this.a, jnsdo.a()) < 0)
				{
					jnsdo.a(((DateTime)this.a).AddDays((double)(-(double)this.j + 1)));
				}
				else
				{
					jnsdo.b(((DateTime)this.a).AddDays((double)(this.j - 1)));
				}
			}
			if (jnsdo.a() == this.b.a() && jnsdo.b() == this.b.b())
			{
				return;
			}
			if (this.b.a() != null && this.b.b() != null)
			{
				DateTime dateTime = (DateTime)this.b.a();
				while (JNSDI.a(dateTime, this.b.b()) <= 0)
				{
					JNSEN jnsen = this.d(dateTime);
					if (jnsen != null)
					{
						jnsen.d(false);
						region.Union(jnsen.a());
					}
					dateTime = dateTime.AddDays(1.0);
				}
			}
			if (jnsdo.a() == null)
			{
				jnsdo.a(jnsdo.b());
			}
			if (jnsdo.b() == null)
			{
				jnsdo.b(jnsdo.a());
			}
			this.b = jnsdo;
			if (this.b.a() != null && this.b.b() != null)
			{
				DateTime dateTime = (DateTime)this.b.a();
				while (JNSDI.a(dateTime, this.b.b()) <= 0)
				{
					JNSEN jnsen = this.d(dateTime);
					if (jnsen != null)
					{
						jnsen.d(true);
						region.Union(jnsen.a());
					}
					dateTime = dateTime.AddDays(1.0);
				}
			}
			base.Invalidate(region);
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x000A1300 File Offset: 0x0009F500
		private static int a(DateTime A_0, DateTime A_1)
		{
			DateTime date = A_0.Date;
			DateTime date2 = A_1.Date;
			int num = date.Subtract(date2).Days;
			if (num < 0)
			{
				num = -num;
			}
			return num + 1;
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x000A1338 File Offset: 0x0009F538
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		internal bool a(Keys A_1)
		{
			return this.b(A_1);
		}

		// Token: 0x06001B1A RID: 6938 RVA: 0x000A1344 File Offset: 0x0009F544
		private bool b(Keys A_1)
		{
			if (A_1 <= Keys.Escape)
			{
				if (A_1 == Keys.Tab)
				{
					return false;
				}
				if (A_1 == Keys.Return)
				{
					this.e = false;
					this.f(false);
					return true;
				}
				if (A_1 == Keys.Escape)
				{
					this.f(true);
					return true;
				}
			}
			else
			{
				switch (A_1)
				{
				case Keys.Prior:
					this.c(this.b.AddMonths(-1));
					return true;
				case Keys.Next:
					this.c(this.b.AddMonths(1));
					return true;
				case Keys.End:
				case Keys.Home:
					break;
				case Keys.Left:
					this.c(this.b.AddDays(-1.0));
					return true;
				case Keys.Up:
					this.c(this.b.AddDays(-7.0));
					return true;
				case Keys.Right:
					this.c(this.b.AddDays(1.0));
					return true;
				case Keys.Down:
					this.c(this.b.AddDays(7.0));
					return true;
				default:
					if (A_1 == Keys.F4 || A_1 == (Keys.RButton | Keys.MButton | Keys.Space | Keys.Alt))
					{
						this.f(false);
						return true;
					}
					break;
				}
			}
			return false;
		}

		// Token: 0x06001B1B RID: 6939 RVA: 0x000A149C File Offset: 0x0009F69C
		public string m()
		{
			return this.a;
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x000A14A4 File Offset: 0x0009F6A4
		public void a(string A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
			}
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x000A14BB File Offset: 0x0009F6BB
		public string n()
		{
			return this.b;
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x000A14C3 File Offset: 0x0009F6C3
		public void b(string A_1)
		{
			if (A_1 != this.b)
			{
				this.b = A_1;
			}
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x000A14DA File Offset: 0x0009F6DA
		internal GridEXFormatStyle o()
		{
			if (this.a == null)
			{
				this.a = new GridEXFormatStyle(null, PredefinedStyle.SelectedFormatStyle);
			}
			return this.a;
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x000A14F8 File Offset: 0x0009F6F8
		internal void a(GridEXFormatStyle A_1)
		{
			this.a = A_1;
			if (this.a != null)
			{
				this.a = new GridEXFormatStyle(this.a);
				if (this.a.ForeColor == Color.Empty)
				{
					this.a.ForeColor = SystemColors.HighlightText;
				}
				if (this.a.BackColor == Color.Empty)
				{
					this.a.ForeColor = SystemColors.Highlight;
				}
			}
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x000A1573 File Offset: 0x0009F773
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message msg)
		{
			if (msg.Msg == 31)
			{
				this.f(true);
				base.WndProc(ref msg);
				return;
			}
			base.WndProc(ref msg);
		}

		// Token: 0x06001B22 RID: 6946 RVA: 0x000A1595 File Offset: 0x0009F795
		private void p()
		{
			this.b = new Timer();
			this.b.Interval = 20;
			this.b.Tick += this.b;
			this.b.Enabled = true;
		}

		// Token: 0x06001B23 RID: 6947 RVA: 0x000A15D4 File Offset: 0x0009F7D4
		private void b(object A_1, EventArgs A_2)
		{
			if (base.Visible)
			{
				JNSDI.a(this, true);
			}
			if (this.b != null)
			{
				this.b.Stop();
				this.b.Tick -= this.b;
				this.b.Dispose();
				this.b = null;
			}
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x000A162C File Offset: 0x0009F82C
		internal void a(Rectangle A_1, JNSC A_2)
		{
			this.b = true;
			this.a = A_2;
			this.e();
			this.i();
			base.Visible = false;
			base.Parent = (A_2 as Control);
			int x = A_1.Right - base.Width - 3;
			int y = A_1.Bottom + 1;
			this.a = JNSDB.a(base.Handle, IntPtr.Zero);
			Rectangle workingArea = SystemInformation.WorkingArea;
			Point location = new Point(x, y);
			Screen screen = Screen.FromRectangle(A_1);
			if (screen == null)
			{
				screen = Screen.PrimaryScreen;
			}
			Rectangle bounds = screen.Bounds;
			if (location.X + base.Width > bounds.Right)
			{
				location.X = bounds.Right - base.Width;
			}
			if (location.X < bounds.Left)
			{
				location.X = bounds.Left;
			}
			if (location.Y + base.Height > bounds.Bottom)
			{
				if (A_1.Y > bounds.Bottom - A_1.Bottom)
				{
					location.Y = A_1.Y - base.Height;
					if (location.Y < bounds.Top)
					{
						location.Y = bounds.Top;
						base.Height = A_1.Y;
					}
				}
				else
				{
					base.Height = bounds.Bottom - A_1.Bottom;
				}
			}
			base.Location = location;
			JNSDB.a(base.Handle, new IntPtr(-1), 0, 0, 0, 0, 3);
			base.Visible = true;
			base.Update();
		}

		// Token: 0x06001B25 RID: 6949 RVA: 0x000A17B9 File Offset: 0x0009F9B9
		internal void f(bool A_1)
		{
			if (!this.b)
			{
				return;
			}
			this.q();
			if (this.a != null)
			{
				this.a.OnDropListHide(A_1);
				this.a = null;
			}
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x000A17E5 File Offset: 0x0009F9E5
		internal void q()
		{
			this.b = false;
			base.Hide();
			JNSDB.a(base.Handle, this.a);
			JNSDI.a(this, false);
			this.a = IntPtr.Zero;
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001B27 RID: 6951 RVA: 0x000A1818 File Offset: 0x0009FA18
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 128;
				return createParams;
			}
		}

		// Token: 0x04000B17 RID: 2839
		private JNSDO a;

		// Token: 0x04000B18 RID: 2840
		internal ControlStyle a;

		// Token: 0x04000B19 RID: 2841
		private Timer a;

		// Token: 0x04000B1A RID: 2842
		private JNSEL a;

		// Token: 0x04000B1B RID: 2843
		private JNSEM[,] a = new JNSEM[0, 0];

		// Token: 0x04000B1C RID: 2844
		internal Font a;

		// Token: 0x04000B1D RID: 2845
		internal Color a;

		// Token: 0x04000B1E RID: 2846
		private bool a;

		// Token: 0x04000B1F RID: 2847
		protected bool b;

		// Token: 0x04000B20 RID: 2848
		private JNSDD a;

		// Token: 0x04000B21 RID: 2849
		private int a;

		// Token: 0x04000B22 RID: 2850
		private int b;

		// Token: 0x04000B23 RID: 2851
		private int c;

		// Token: 0x04000B24 RID: 2852
		private int d;

		// Token: 0x04000B25 RID: 2853
		private Rectangle[] a = new Rectangle[2];

		// Token: 0x04000B26 RID: 2854
		private int e;

		// Token: 0x04000B27 RID: 2855
		private int f;

		// Token: 0x04000B28 RID: 2856
		private JNSEM a;

		// Token: 0x04000B29 RID: 2857
		private string[] a = new string[7];

		// Token: 0x04000B2A RID: 2858
		private DaysOfWeekEnum a = DaysOfWeekEnum.Default;

		// Token: 0x04000B2B RID: 2859
		private DayOfWeekAbbreviationEnum a;

		// Token: 0x04000B2C RID: 2860
		private Rectangle a;

		// Token: 0x04000B2D RID: 2861
		private JNSDJ a;

		// Token: 0x04000B2E RID: 2862
		private JNSDJ b;

		// Token: 0x04000B2F RID: 2863
		private bool c;

		// Token: 0x04000B30 RID: 2864
		private bool d;

		// Token: 0x04000B31 RID: 2865
		private DateTime a;

		// Token: 0x04000B32 RID: 2866
		private int g;

		// Token: 0x04000B33 RID: 2867
		private int h = 1;

		// Token: 0x04000B34 RID: 2868
		private int i;

		// Token: 0x04000B35 RID: 2869
		private Font b;

		// Token: 0x04000B36 RID: 2870
		private DateTime b = DateTime.Today;

		// Token: 0x04000B37 RID: 2871
		private bool e = true;

		// Token: 0x04000B38 RID: 2872
		private Color b = Color.DarkRed;

		// Token: 0x04000B39 RID: 2873
		private bool f = true;

		// Token: 0x04000B3A RID: 2874
		private Color c = SystemColors.Highlight;

		// Token: 0x04000B3B RID: 2875
		private Color d = SystemColors.HighlightText;

		// Token: 0x04000B3C RID: 2876
		private SelectionStyleEnum a;

		// Token: 0x04000B3D RID: 2877
		private JNSDO b = new JNSDO(DateTime.Today, DateTime.Today);

		// Token: 0x04000B3E RID: 2878
		private object a;

		// Token: 0x04000B3F RID: 2879
		private int j = 7;

		// Token: 0x04000B40 RID: 2880
		private JNSC a;

		// Token: 0x04000B41 RID: 2881
		private string a = global::a.a("ᒽᓘᓍᓊᓢ");

		// Token: 0x04000B42 RID: 2882
		private string b = global::a.a("ᒷᓘᓗᓎ");

		// Token: 0x04000B43 RID: 2883
		private GridEXFormatStyle a;

		// Token: 0x04000B44 RID: 2884
		private Timer b;

		// Token: 0x04000B45 RID: 2885
		private IntPtr a = IntPtr.Zero;
	}
}
