using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200002C RID: 44
	internal class JNSK : JNSE, JNSJ
	{
		// Token: 0x06000607 RID: 1543 RVA: 0x00024A6E File Offset: 0x00022C6E
		public JNSK(DropDownCommand command, JNSAG owner, JNSD layoutItemOwner) : base(command, owner, layoutItemOwner)
		{
			this.c = true;
		}

		// Token: 0x06000608 RID: 1544 RVA: 0x00024A80 File Offset: 0x00022C80
		public new DropDownCommand a()
		{
			return this.a as DropDownCommand;
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x00024A8D File Offset: 0x00022C8D
		public override string Text
		{
			get
			{
				if (this.b || this.SizeStyle != CommandSizeStyle.Large)
				{
					return base.Text;
				}
				return base.a().Text + global::a.a("ᒉᒉ");
			}
		}

		// Token: 0x0600060A RID: 1546 RVA: 0x00024AC1 File Offset: 0x00022CC1
		public new bool a()
		{
			return this.a;
		}

		// Token: 0x0600060B RID: 1547 RVA: 0x00024AC9 File Offset: 0x00022CC9
		public new void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.Invalidate();
			}
		}

		// Token: 0x0600060C RID: 1548 RVA: 0x00024AE1 File Offset: 0x00022CE1
		public new bool b()
		{
			return this.b;
		}

		// Token: 0x0600060D RID: 1549 RVA: 0x00024AE9 File Offset: 0x00022CE9
		public new void b(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.Invalidate();
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x00024B01 File Offset: 0x00022D01
		public override bool HasChildren
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x00024B04 File Offset: 0x00022D04
		public override int ArrowWidth
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000610 RID: 1552 RVA: 0x00024B0C File Offset: 0x00022D0C
		public override void MoveY(int y)
		{
			int num = this.a.Y - y;
			this.a.Y = y;
			if (!this.b.IsEmpty)
			{
				this.b.Y = this.b.Y - num;
			}
			if (!this.c.IsEmpty)
			{
				this.c.Y = this.c.Y - num;
			}
			if (!this.a.IsEmpty)
			{
				this.a.Y = this.a.Y - num;
			}
			if (!this.b.IsEmpty)
			{
				this.b.Y = this.b.Y - num;
			}
		}

		// Token: 0x06000611 RID: 1553 RVA: 0x00024BB4 File Offset: 0x00022DB4
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			this.a = (int)textRenderer.a(g, global::a.a("ᒉᒉ"), base.a().ForegroundStyle, font, 0, 0).Width - 1;
			if (this.a < 12)
			{
				this.a = 12;
			}
			base.CalculateFullItemWidth(g, textRenderer, font);
		}

		// Token: 0x06000612 RID: 1554 RVA: 0x00024C0C File Offset: 0x00022E0C
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			base.ComputeLayout(g, textRenderer, left, top, width, itemHeight);
			if (this.CommandType == CommandType.SmallButton)
			{
				this.a = new Rectangle(this.a.Right - this.a, this.a.Top, this.a, this.a.Height);
				this.b = new Rectangle(this.a.Right - this.ArrowWidth - 1, this.b.Y, this.ArrowWidth + 1, this.b.Height);
				return;
			}
			Font a_ = base.a().ForegroundStyle.a(base.a().Font);
			this.a = JNSDL.a(g, textRenderer, base.a().Text, this.b, a_, this.a, this.b);
			base.a().ForegroundStyle.b();
			this.b = new Rectangle(this.b.X, this.b.Y, this.b.Width, this.a.Bottom - this.b.Y);
		}

		// Token: 0x06000613 RID: 1555 RVA: 0x00024D44 File Offset: 0x00022F44
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRect)
		{
			base.Paint(g, textRenderer, colorScheme, font, foreColor, clipRect);
			Rectangle a_ = this.a;
			a_.Offset(0, 1);
			using (Pen pen = new Pen(Color.FromArgb(130, Color.White)))
			{
				JNSDL.a(g, a_.Width, a_, 1, pen);
			}
			Color color = colorScheme.bU;
			if (!base.a().IsEnabled)
			{
				color = colorScheme.bV;
			}
			using (Pen pen2 = new Pen(color))
			{
				JNSDL.a(g, this.a.Width, this.a, 1, pen2);
			}
		}

		// Token: 0x06000614 RID: 1556 RVA: 0x00024E04 File Offset: 0x00023004
		public override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.b.Contains(e.X, e.Y))
			{
				this.a(true);
				return;
			}
			this.a(false);
		}

		// Token: 0x06000615 RID: 1557 RVA: 0x00024E38 File Offset: 0x00023038
		public override void OnMouseDown(MouseEventArgs e)
		{
			((JNSP)base.a()).InvokeMouseDown(e);
			if (e.Button == MouseButtons.Left && this.a().Enabled)
			{
				if (this.a().DropDownStyle == DropDownButtonStyle.DropDown)
				{
					if (!base.a())
					{
						this.DropDown(false);
						return;
					}
				}
				else if (this.b.Contains(e.X, e.Y) && !base.a())
				{
					this.b(true);
					this.DropDown(false);
					this.b(false);
				}
			}
		}

		// Token: 0x06000616 RID: 1558 RVA: 0x00024EC4 File Offset: 0x000230C4
		public override void OnMouseUp(MouseEventArgs e)
		{
			if (base.a().Enabled)
			{
				if (e.Button == MouseButtons.Left && this.a().DropDownStyle == DropDownButtonStyle.SplitButton)
				{
					if (!this.b && !this.b.Contains(e.X, e.Y))
					{
						((ButtonCommand)base.a()).InvokeOnClick();
					}
				}
				else if (e.Button == MouseButtons.Right)
				{
					base.a().ShowQuickCustomizeMenu(base.a());
				}
				((JNSP)base.a()).InvokeMouseUp(e);
			}
		}

		// Token: 0x06000617 RID: 1559 RVA: 0x00024F5C File Offset: 0x0002315C
		public virtual void DropDown(bool selectFirstItem)
		{
			if (!this.c)
			{
				return;
			}
			DropDownCommand dropDownCommand = base.a() as DropDownCommand;
			if (dropDownCommand.c())
			{
				JNSAG jnsag = base.a().ParentControl as JNSAG;
				if (jnsag == null && base.a() is Ribbon)
				{
					jnsag = (Ribbon)base.a();
				}
				JNSAM jnsam = new JNSAM(jnsag, dropDownCommand.Commands, this, dropDownCommand);
				jnsam.c = selectFirstItem;
				base.a(true);
				this.c = false;
				if (jnsag != null)
				{
					jnsam.a(jnsag.PointToScreen(new Point(this.a.X, this.a.Y)));
				}
				else
				{
					jnsam.a(base.a().PointToScreen(new Point(this.a.X, this.a.Y)));
				}
				this.c = true;
				base.a(false);
			}
		}

		// Token: 0x06000618 RID: 1560 RVA: 0x00025040 File Offset: 0x00023240
		internal override void DrawButtonBackground(Graphics g, JNSDG colorScheme, CommandSizeStyle sizeStyle, bool hot, bool selected, bool pushed)
		{
			if (this.a().DropDownStyle != DropDownButtonStyle.SplitButton)
			{
				base.DrawButtonBackground(g, colorScheme, this.SizeStyle, hot, selected, pushed);
				return;
			}
			if (this.SizeStyle == CommandSizeStyle.Large)
			{
				this.a(g, colorScheme, hot, selected, pushed);
				return;
			}
			this.b(g, colorScheme, hot, selected, pushed);
		}

		// Token: 0x06000619 RID: 1561 RVA: 0x00025098 File Offset: 0x00023298
		private new void a(Graphics A_1, JNSDG A_2, bool A_3, bool A_4, bool A_5)
		{
			Rectangle rect = this.b;
			rect.Inflate(-2, 0);
			rect.Height -= 2;
			Rectangle rect2 = this.a;
			rect2.Inflate(-2, 0);
			rect2.Y++;
			rect2.Height -= this.b.Height;
			if (base.a() || this.b())
			{
				Region region = new Region(new Rectangle(this.a.X, this.a.Y, this.a.Width, rect.Y - this.a.Y));
				Region clip = A_1.Clip;
				A_1.Clip = region;
				base.DrawButtonBackground(A_1, A_2, this.SizeStyle, true, A_4 && !base.a(), false);
				A_1.Clip = clip;
				region.Dispose();
				region = new Region(new Rectangle(this.a.X, rect.Y, this.a.Width, rect.Height + 2));
				A_1.Clip = region;
				base.DrawButtonBackground(A_1, A_2, this.SizeStyle, A_3, A_4, A_5);
				A_1.Clip = clip;
				region.Dispose();
			}
			else if (A_3)
			{
				Region region2 = new Region(new Rectangle(this.a.X, this.a.Y, this.a.Width, rect.Y - this.a.Y));
				Region clip2 = A_1.Clip;
				A_1.Clip = region2;
				base.DrawButtonBackground(A_1, A_2, this.SizeStyle, A_3, A_4, A_5 && !this.a());
				A_1.Clip = clip2;
				region2.Dispose();
				region2 = new Region(new Rectangle(this.a.X, rect.Y, this.a.Width, rect.Height + 2));
				A_1.Clip = region2;
				base.DrawButtonBackground(A_1, A_2, this.SizeStyle, true, false, false);
				A_1.Clip = clip2;
				region2.Dispose();
			}
			else
			{
				if (!A_3 && !A_4 && A_5)
				{
					return;
				}
				base.DrawButtonBackground(A_1, A_2, this.SizeStyle, A_3, A_4, A_5);
			}
			using (Brush brush = new SolidBrush(Color.FromArgb(160, Color.White)))
			{
				if (this.a())
				{
					if (!base.a().Checked || base.a())
					{
						A_1.FillRectangle(brush, rect2);
					}
				}
				else if (A_3 || A_5)
				{
					A_1.FillRectangle(brush, rect);
				}
			}
			Color color = Color.Empty;
			if (base.a() || this.a() || this.b())
			{
				if (base.a())
				{
					color = A_2.aQ;
				}
				else if (this.a())
				{
					if (this.b())
					{
						color = A_2.aP;
					}
					else
					{
						color = A_2.aO;
					}
				}
			}
			else if (A_3)
			{
				if (A_5)
				{
					color = A_2.aP;
				}
				else if (A_4)
				{
					color = A_2.aR;
				}
				else
				{
					color = A_2.aO;
				}
			}
			else
			{
				color = A_2.aQ;
			}
			using (Pen pen = new Pen(color))
			{
				A_1.DrawLine(pen, rect.X - 1, rect.Y, rect.Right, rect.Y);
			}
			if (this.a())
			{
				LinearGradientBrush brush2 = new LinearGradientBrush(rect, Color.FromArgb(200, Color.White), Color.FromArgb(50, Color.White), LinearGradientMode.Vertical);
				using (Pen pen2 = new Pen(brush2))
				{
					A_1.DrawLine(pen2, rect.X - 1, rect.Y + 1, rect.Right, rect.Y + 1);
					A_1.DrawLine(pen2, rect.X - 1, rect.Y + 1, rect.X - 1, rect.Bottom);
					A_1.DrawLine(pen2, rect.X - 1, rect.Bottom, rect.Right, rect.Bottom);
					A_1.DrawLine(pen2, rect.Right, rect.Y + 1, rect.Right, rect.Bottom);
				}
			}
		}

		// Token: 0x0600061A RID: 1562 RVA: 0x00025518 File Offset: 0x00023718
		private new void b(Graphics A_1, JNSDG A_2, bool A_3, bool A_4, bool A_5)
		{
			Rectangle rectangle = this.b;
			Rectangle rect = this.a;
			rect.Inflate(0, -2);
			rect.Width -= this.b.Width;
			if (base.a() || this.b())
			{
				Region region = new Region(new Rectangle(this.a.X, this.a.Y, this.a.Width - this.b.Width, this.a.Height));
				Region clip = A_1.Clip;
				A_1.Clip = region;
				base.DrawButtonBackground(A_1, A_2, this.SizeStyle, true, A_4 && !base.a(), false);
				region.Dispose();
				region = new Region(new Rectangle(rectangle.X, this.a.Y, rectangle.Width, this.a.Height));
				A_1.Clip = region;
				base.DrawButtonBackground(A_1, A_2, this.SizeStyle, A_3, A_4, A_5);
				A_1.Clip = clip;
				region.Dispose();
			}
			else if (A_3)
			{
				Region region2 = new Region(new Rectangle(this.a.X, this.a.Y, this.a.Width - this.b.Width, this.a.Height));
				Region clip2 = A_1.Clip;
				A_1.Clip = region2;
				base.DrawButtonBackground(A_1, A_2, this.SizeStyle, A_3, A_4, A_5 && !this.a());
				region2.Dispose();
				region2 = new Region(new Rectangle(rectangle.X, this.a.Y, rectangle.Width, this.a.Height));
				A_1.Clip = region2;
				base.DrawButtonBackground(A_1, A_2, this.SizeStyle, true, false, false);
				A_1.Clip = clip2;
				region2.Dispose();
			}
			else
			{
				if (!A_3 && !A_4 && A_5)
				{
					return;
				}
				base.DrawButtonBackground(A_1, A_2, this.SizeStyle, A_3, A_4, A_5);
			}
			using (Brush brush = new SolidBrush(Color.FromArgb(150, Color.White)))
			{
				if (this.a())
				{
					if (!base.a().Checked || base.a())
					{
						A_1.FillRectangle(brush, rect);
					}
				}
				else if (A_3 || A_5)
				{
					Rectangle rect2 = rectangle;
					rect2.Inflate(0, -1);
					rect2.Width--;
					A_1.FillRectangle(brush, rect2);
				}
			}
			Color color = Color.Empty;
			if (base.a() || this.a() || this.b())
			{
				if (base.a())
				{
					color = A_2.aQ;
				}
				else if (this.a())
				{
					if (this.b())
					{
						color = A_2.aP;
					}
					else
					{
						color = A_2.aO;
					}
				}
			}
			else if (A_3)
			{
				if (A_5)
				{
					color = A_2.aP;
				}
				else if (A_4)
				{
					color = A_2.aR;
				}
				else
				{
					color = A_2.aO;
				}
			}
			else
			{
				color = A_2.aQ;
			}
			using (Pen pen = new Pen(color))
			{
				A_1.DrawLine(pen, rectangle.X, rectangle.Y + 1, rectangle.X, rectangle.Bottom - 2);
			}
		}

		// Token: 0x0600061B RID: 1563 RVA: 0x00025890 File Offset: 0x00023A90
		void JNSJ.DropDown(bool selectFirstItem)
		{
			this.DropDown(selectFirstItem);
		}

		// Token: 0x04000416 RID: 1046
		private new Rectangle a;

		// Token: 0x04000417 RID: 1047
		private new Rectangle b;

		// Token: 0x04000418 RID: 1048
		private new int a;

		// Token: 0x04000419 RID: 1049
		private new bool a;

		// Token: 0x0400041A RID: 1050
		private new bool b;

		// Token: 0x0400041B RID: 1051
		protected new bool c;
	}
}
