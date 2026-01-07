using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000E8 RID: 232
	internal class JNSCL : JNSD, JNSJ
	{
		// Token: 0x06000F88 RID: 3976 RVA: 0x0006943C File Offset: 0x0006763C
		public JNSCL(RibbonGroup group, JNSAG owner, JNSCV qaBarOwner) : base(group, owner, null)
		{
			this.a = qaBarOwner;
			this.a = group;
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x00069455 File Offset: 0x00067655
		public new Size a()
		{
			return new Size(16, 16);
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x00069460 File Offset: 0x00067660
		public override void Invalidate()
		{
			if (this.a != null)
			{
				this.a.Invalidate();
			}
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x00069475 File Offset: 0x00067675
		public new bool a()
		{
			return this.a;
		}

		// Token: 0x06000F8C RID: 3980 RVA: 0x0006947D File Offset: 0x0006767D
		public new void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.Invalidate();
			}
		}

		// Token: 0x06000F8D RID: 3981 RVA: 0x00069498 File Offset: 0x00067698
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			if (base.a() != null)
			{
				this.a = JNSDL.a(this.a.Icon, this.a.Image, base.a().GetImageList(base.a()), this.a.ImageIndex, this.a.ImageKey);
				this.a = this.a().Width + 6;
				this.b = this.a;
			}
		}

		// Token: 0x06000F8E RID: 3982 RVA: 0x00069518 File Offset: 0x00067718
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			if (base.a() != null)
			{
				if (this.a)
				{
					int width2 = this.a().Width;
					int height = this.a().Height;
					this.c = new Rectangle(left + 2, top + (itemHeight - height) / 2, width2, height);
				}
				this.a = new Rectangle(left, top, width, itemHeight);
			}
		}

		// Token: 0x06000F8F RID: 3983 RVA: 0x00069580 File Offset: 0x00067780
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			bool flag = this.Hot || this.Active;
			bool flag2 = this.Pushed;
			bool flag3 = false;
			if (this.a())
			{
				flag2 = false;
				flag3 = true;
				flag = false;
			}
			if (base.a().IsEnabled && (flag || flag3 || flag2))
			{
				this.DrawButtonBackground(g, colorScheme, CommandSizeStyle.Small, flag, flag3, flag2);
			}
			SmoothingMode smoothingMode = g.SmoothingMode;
			g.SmoothingMode = SmoothingMode.AntiAlias;
			this.a(g, colorScheme);
			g.SmoothingMode = smoothingMode;
			if (this.a)
			{
				JNSDL.a(g, this.a.Icon, this.a.Image, this.a.ImageIndex, this.a.ImageKey, base.a().GetImageList(base.a()), this.c, this.a.IsEnabled, base.a().Ribbon.j());
			}
		}

		// Token: 0x06000F90 RID: 3984 RVA: 0x00069664 File Offset: 0x00067864
		private new void a(Graphics A_1, JNSDG A_2)
		{
			Brush brush = new LinearGradientBrush(this.a, A_2.ac, A_2.ad, LinearGradientMode.Vertical);
			Color ad = A_2.ad;
			Pen pen = new Pen(brush);
			Rectangle rectangle = this.a;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(rectangle.X, rectangle.Y, 4, 4, -180f, 90f);
			graphicsPath.AddLine(rectangle.X + 2, rectangle.Y, rectangle.Right - 3, rectangle.Y);
			graphicsPath.AddArc(rectangle.Right - 5, rectangle.Y, 4, 4, -90f, 90f);
			graphicsPath.AddLine(rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 3);
			graphicsPath.AddArc(rectangle.Right - 5, rectangle.Bottom - 5, 4, 4, 0f, 90f);
			graphicsPath.AddLine(rectangle.Right - 3, rectangle.Bottom - 1, rectangle.X + 2, rectangle.Bottom - 1);
			graphicsPath.AddArc(rectangle.X, rectangle.Bottom - 5, 4, 4, 90f, 90f);
			graphicsPath.AddLine(rectangle.X, rectangle.Bottom - 3, rectangle.X, rectangle.Y + 2);
			int alpha = 130;
			if (this.a.Ribbon != null && this.a.Ribbon.o())
			{
				alpha = 40;
			}
			using (Brush brush2 = new SolidBrush(Color.FromArgb(alpha, Color.White)))
			{
				A_1.FillPath(brush2, graphicsPath);
			}
			A_1.DrawPath(pen, graphicsPath);
			pen.Dispose();
		}

		// Token: 0x06000F91 RID: 3985 RVA: 0x00069840 File Offset: 0x00067A40
		public override void OnMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.a();
			}
		}

		// Token: 0x06000F92 RID: 3986 RVA: 0x00069858 File Offset: 0x00067A58
		public new void a()
		{
			if (!this.a())
			{
				JNSCU jnscu = new JNSCU(base.a(), this.a.Commands, this, this.a);
				this.a(true);
				jnscu.a(this.a.PointToScreen(this, new Point(this.a.X, this.a.Top)));
				this.a(false);
			}
		}

		// Token: 0x06000F93 RID: 3987 RVA: 0x000698C8 File Offset: 0x00067AC8
		public override Point GetKeyTipLocation(Graphics g, JNSF textRenderer, Font font, string keyTip)
		{
			int num = (int)textRenderer.a(g, keyTip, font, 0, 0).Width;
			int x = this.a.X + (this.a.Width - num) / 2;
			int y = this.a.Bottom - 10;
			return this.a.PointToScreen(this, new Point(x, y));
		}

		// Token: 0x06000F94 RID: 3988 RVA: 0x00069929 File Offset: 0x00067B29
		void JNSJ.DropDown(bool selectFirstItem)
		{
			this.a();
		}

		// Token: 0x04000824 RID: 2084
		private new JNSCV a;

		// Token: 0x04000825 RID: 2085
		private new RibbonGroup a;

		// Token: 0x04000826 RID: 2086
		private new bool a;
	}
}
