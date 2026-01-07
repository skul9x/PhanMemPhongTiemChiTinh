using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200008B RID: 139
	internal class JNSAH : JNSD, JNSJ
	{
		// Token: 0x06000C5C RID: 3164 RVA: 0x0005153B File Offset: 0x0004F73B
		public JNSAH(ButtonCommand command, JNSAG owner) : base(command, owner, null)
		{
			this.e = true;
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x0005154D File Offset: 0x0004F74D
		public new DropDownCommand a()
		{
			return this.a as DropDownCommand;
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x0005155A File Offset: 0x0004F75A
		public new bool a()
		{
			return this.a;
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x00051562 File Offset: 0x0004F762
		public new void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.Invalidate();
			}
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x0005157A File Offset: 0x0004F77A
		public new bool b()
		{
			return this.b;
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x00051582 File Offset: 0x0004F782
		public new void b(bool A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.Invalidate();
			}
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x0005159A File Offset: 0x0004F79A
		public new bool c()
		{
			return this.c;
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x000515A2 File Offset: 0x0004F7A2
		public new void c(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				this.Invalidate();
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x000515BC File Offset: 0x0004F7BC
		public override bool HasChildren
		{
			get
			{
				if (this.a() != null)
				{
					if (this.a().Commands.Count > 0)
					{
						return true;
					}
					if (base.a() is Gallery)
					{
						return true;
					}
					if (base.a() is MdiListCommand && base.a().ParentForm != null && base.a().ParentForm.MdiChildren.Length > 0)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x00051627 File Offset: 0x0004F827
		public new ButtonCommand a()
		{
			return this.a as ButtonCommand;
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000C66 RID: 3174 RVA: 0x00051634 File Offset: 0x0004F834
		public override CommandType CommandType
		{
			get
			{
				return CommandType.SmallButton;
			}
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x00051637 File Offset: 0x0004F837
		public override Point GetKeyTipLocation(Graphics g, JNSF textRenderer, Font font, string keyTip)
		{
			return new Point(this.a.X + 12, this.a.Bottom - 12);
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x0005165C File Offset: 0x0004F85C
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			int num = 18;
			if (base.a() != null)
			{
				Size smallImageSize = base.a().SmallImageSize;
				int num2 = smallImageSize.Width + 8;
				this.c = new Rectangle(left + 4, top + 4, smallImageSize.Width, smallImageSize.Height);
				this.b = new Rectangle(left + num2 + 7, top, width - num2 - num - 6, itemHeight);
				this.a = new Rectangle(left, top, width, itemHeight);
				if (this.a() != null && this.a().DropDownStyle == DropDownButtonStyle.SplitButton)
				{
					this.a = new Rectangle(this.a.Right - num - 1, top, num + 1, itemHeight);
				}
			}
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x00051714 File Offset: 0x0004F914
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			if (base.a() != null)
			{
				int num = 18;
				this.a = JNSDL.a(this.a(), CommandSizeStyle.Small, base.a().GetImageList(base.a()), base.a().GetLargeImageList(base.a()));
				int num2 = base.a().SmallImageSize.Width + 8;
				int num3 = (int)textRenderer.a(g, this.a().Text, this.a().ForegroundStyle, base.a().Font, 0, 0).Width + 1 + 8;
				this.a = num2 + num3 + num;
			}
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x000517BD File Offset: 0x0004F9BD
		public override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.a.Contains(e.X, e.Y))
			{
				this.a(true);
				return;
			}
			this.a(false);
		}

		// Token: 0x06000C6B RID: 3179 RVA: 0x000517F0 File Offset: 0x0004F9F0
		public override void OnMouseDown(MouseEventArgs e)
		{
			this.d = false;
			if (e.Button == MouseButtons.Left && this.a() != null && this.a().DropDownStyle == DropDownButtonStyle.SplitButton && !this.a.Contains(e.X, e.Y))
			{
				this.d = true;
			}
			base.OnMouseDown(e);
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x00051850 File Offset: 0x0004FA50
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			if (this.Hot || this.Selected)
			{
				if (base.a().IsEnabled)
				{
					this.DrawButtonBackground(g, colorScheme, CommandSizeStyle.Small, true, false, false);
				}
				else
				{
					JNSBL.f(g, this.a, colorScheme, true);
				}
			}
			if (this.HasChildren)
			{
				Pen pen = new Pen(foreColor);
				Rectangle a_ = new Rectangle(this.a.Right - 19, this.a.Y, 18, this.a.Height);
				JNSDL.b(g, 17, a_, 1, pen);
				pen.Dispose();
			}
			textRenderer.b(StringAlignment.Center);
			textRenderer.a(StringAlignment.Near);
			textRenderer.a(g, this.a().Text, this.b, this.a().ForegroundStyle, font, foreColor, colorScheme.ei, base.a().IsEnabled);
			if (this.a() != null && this.a().Checked)
			{
				Rectangle a_2 = this.c;
				a_2.Inflate(2, 2);
				this.a(g, a_2, colorScheme, this.a, foreColor);
			}
			if (this.a)
			{
				JNSDL.a(g, this.a(), base.a().GetLargeImageList(base.a()), base.a().GetImageList(base.a()), this.c, CommandSizeStyle.Small, false);
			}
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x000519A0 File Offset: 0x0004FBA0
		internal new void a(Graphics A_1, Rectangle A_2, JNSDG A_3, bool A_4, Color A_5)
		{
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			Color by = A_3.by;
			Pen pen = new Pen(by);
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(A_2.X, A_2.Y, 4, 4, -180f, 90f);
			graphicsPath.AddLine(A_2.X + 2, A_2.Y, A_2.Right - 3, A_2.Y);
			graphicsPath.AddArc(A_2.Right - 5, A_2.Y, 4, 4, -90f, 90f);
			graphicsPath.AddLine(A_2.Right - 1, A_2.Y + 2, A_2.Right - 1, A_2.Bottom - 3);
			graphicsPath.AddArc(A_2.Right - 5, A_2.Bottom - 5, 4, 4, 0f, 90f);
			graphicsPath.AddLine(A_2.Right - 3, A_2.Bottom - 1, A_2.X + 2, A_2.Bottom - 1);
			graphicsPath.AddArc(A_2.X, A_2.Bottom - 5, 4, 4, 90f, 90f);
			graphicsPath.AddLine(A_2.X, A_2.Bottom - 3, A_2.X, A_2.Y + 2);
			using (Brush brush = new SolidBrush(A_3.bz))
			{
				A_1.FillPath(brush, graphicsPath);
			}
			A_1.DrawPath(pen, graphicsPath);
			pen.Dispose();
			A_1.SmoothingMode = smoothingMode;
			if (!A_4)
			{
				Image image = JNSDL.a(JNSDD.a());
				Rectangle a_ = this.c;
				if (image != null)
				{
					JNSDL.a(A_1, image, a_, A_5);
				}
			}
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x00051B68 File Offset: 0x0004FD68
		internal new void a(Graphics A_1, JNSDG A_2, bool A_3, bool A_4, bool A_5)
		{
			Rectangle rectangle = this.a;
			Rectangle rect = this.a;
			rect.Inflate(0, -2);
			rect.Width -= this.a.Width;
			if (this.c() || this.b())
			{
				Region region = new Region(new Rectangle(this.a.X, this.a.Y, this.a.Width - this.a.Width, this.a.Height));
				Region clip = A_1.Clip;
				A_1.Clip = region;
				base.DrawButtonBackground(A_1, A_2, CommandSizeStyle.Small, true, A_4 && !this.c(), false);
				region.Dispose();
				region = new Region(new Rectangle(rectangle.X, this.a.Y, rectangle.Width, this.a.Height));
				A_1.Clip = region;
				base.DrawButtonBackground(A_1, A_2, CommandSizeStyle.Small, A_3, A_4, A_5);
				A_1.Clip = clip;
				region.Dispose();
			}
			else if (A_3)
			{
				Region region2 = new Region(new Rectangle(this.a.X, this.a.Y, this.a.Width - this.a.Width, this.a.Height));
				Region clip2 = A_1.Clip;
				A_1.Clip = region2;
				base.DrawButtonBackground(A_1, A_2, CommandSizeStyle.Small, A_3, A_4, A_5 && !this.a());
				region2.Dispose();
				region2 = new Region(new Rectangle(rectangle.X, this.a.Y, rectangle.Width, this.a.Height));
				A_1.Clip = region2;
				base.DrawButtonBackground(A_1, A_2, CommandSizeStyle.Small, true, false, false);
				A_1.Clip = clip2;
				region2.Dispose();
			}
			else
			{
				if (!A_3 && !A_4 && A_5)
				{
					return;
				}
				base.DrawButtonBackground(A_1, A_2, CommandSizeStyle.Small, A_3, A_4, A_5);
			}
			using (Brush brush = new SolidBrush(Color.FromArgb(150, Color.White)))
			{
				if (this.a())
				{
					if (!this.a().Checked || this.c())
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
			if (this.c() || this.a() || this.b())
			{
				if (this.c())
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

		// Token: 0x06000C6F RID: 3183 RVA: 0x00051EC8 File Offset: 0x000500C8
		internal override void DrawButtonBackground(Graphics g, JNSDG colorScheme, CommandSizeStyle sizeStyle, bool hot, bool selected, bool pushed)
		{
			if (this.a() != null && this.a().DropDownStyle == DropDownButtonStyle.SplitButton)
			{
				this.a(g, colorScheme, hot, selected, pushed);
				return;
			}
			base.DrawButtonBackground(g, colorScheme, sizeStyle, hot, selected, pushed);
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x00051EFE File Offset: 0x000500FE
		public override bool Focusable
		{
			get
			{
				return base.a() == null || base.a().CommandType != CommandType.Label;
			}
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x00051F1A File Offset: 0x0005011A
		void JNSJ.DropDown(bool selectFirstItem)
		{
			if (this.a() != null)
			{
				this.DropDown(selectFirstItem);
			}
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x00051F2B File Offset: 0x0005012B
		public virtual void DropDown(bool selectFirstItem)
		{
			this.a().DropDown();
		}

		// Token: 0x04000654 RID: 1620
		internal new Rectangle a;

		// Token: 0x04000655 RID: 1621
		private new bool a;

		// Token: 0x04000656 RID: 1622
		private new bool b;

		// Token: 0x04000657 RID: 1623
		private new bool c;

		// Token: 0x04000658 RID: 1624
		internal new bool d;

		// Token: 0x04000659 RID: 1625
		protected new bool e;
	}
}
