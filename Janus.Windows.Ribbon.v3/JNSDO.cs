using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000062 RID: 98
	internal class JNSDO : JNSD
	{
		// Token: 0x060009E4 RID: 2532 RVA: 0x00042C11 File Offset: 0x00040E11
		public JNSDO(ButtonCommand command, JNSAG owner, Size smallImageSize) : base(command, owner, null)
		{
			this.a = command;
			this.a = smallImageSize;
		}

		// Token: 0x060009E5 RID: 2533 RVA: 0x00042C2C File Offset: 0x00040E2C
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			this.a = JNSDL.a(this.a, CommandSizeStyle.Small, base.a().GetImageList(base.a()), base.a().GetLargeImageList(base.a()));
			textRenderer.a(false);
			int num = 0;
			if (this.a.Text.Length > 0)
			{
				num = (int)textRenderer.a(g, this.a.Text, this.a.ForegroundStyle, font, 0, 0).Width + 1;
				this.b = true;
				if (!this.a)
				{
					num += 4;
				}
			}
			else
			{
				this.b = false;
			}
			int num2 = 0;
			if (this.a)
			{
				num2 = this.a.Width + 6;
			}
			this.a = num2 + num;
			if (this.a < this.a.Width + 6)
			{
				this.a = this.a.Width + 6;
			}
			this.b = this.a;
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x00042D28 File Offset: 0x00040F28
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			if (this.a)
			{
				int width2 = this.a.Width;
				int height = this.a.Height;
				this.c = new Rectangle(left + 2, top + (itemHeight - height) / 2, width2, height);
				this.b = new Rectangle(left + width2 + 4, top, width - width2 - 4, itemHeight);
			}
			else
			{
				this.b = new Rectangle(left + 2, top, width - 4, itemHeight);
			}
			this.a = new Rectangle(left, top, width, itemHeight);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x00042DB4 File Offset: 0x00040FB4
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			bool flag = this.Hot || this.Active;
			bool pushed = this.Pushed;
			bool @checked = this.a.Checked;
			if ((base.a().IsEnabled || this.Active) && (flag || @checked || pushed))
			{
				this.DrawButtonBackground(g, colorScheme, CommandSizeStyle.Small, flag, @checked, pushed);
			}
			else
			{
				this.a(g, colorScheme);
			}
			if (this.b)
			{
				Rectangle b = this.b;
				textRenderer.b(StringAlignment.Center);
				textRenderer.a(StringAlignment.Near);
				textRenderer.a(g, this.a.Text, b, this.a.ForegroundStyle, font, foreColor, colorScheme.ei, base.a().IsEnabled);
				textRenderer.a(false);
			}
			if (this.a)
			{
				JNSDL.a(g, this.a, base.a().GetLargeImageList(base.a()), base.a().GetImageList(base.a()), this.c, CommandSizeStyle.Small, false);
			}
		}

		// Token: 0x060009E8 RID: 2536 RVA: 0x00042EB0 File Offset: 0x000410B0
		private new void a(Graphics A_1, JNSDG A_2)
		{
			Rectangle rectangle = this.a;
			rectangle.Inflate(-1, -1);
			Rectangle rect = rectangle;
			rect.Height = rectangle.Height / 2 - 1;
			using (Brush brush = new LinearGradientBrush(rect, A_2.de, A_2.df, LinearGradientMode.Vertical))
			{
				A_1.FillRectangle(brush, rect);
			}
			Rectangle rect2 = new Rectangle(rect.X, rect.Bottom, rect.Width, rectangle.Bottom - rect.Bottom);
			rect2.Y--;
			using (Brush brush2 = new LinearGradientBrush(rect2, A_2.dg, A_2.dh, LinearGradientMode.Vertical))
			{
				rect2.Y++;
				A_1.FillRectangle(brush2, rect2);
			}
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			Rectangle rectangle2 = this.a;
			Pen pen = new Pen(A_2.co);
			A_1.DrawLine(pen, rectangle2.X + 2, rectangle2.Y, rectangle2.Right - 3, rectangle2.Y);
			A_1.DrawLine(pen, rectangle2.Right - 1, rectangle2.Y + 2, rectangle2.Right - 1, rectangle2.Bottom - 3);
			A_1.DrawLine(pen, rectangle2.Right - 3, rectangle2.Bottom - 1, rectangle2.X + 2, rectangle2.Bottom - 1);
			A_1.DrawLine(pen, rectangle2.X, rectangle2.Bottom - 3, rectangle2.X, rectangle2.Y + 2);
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			A_1.DrawArc(pen, rectangle2.X, rectangle2.Y, 4, 4, -180, 90);
			A_1.DrawArc(pen, rectangle2.Right - 5, rectangle2.Y, 4, 4, -90, 90);
			A_1.DrawArc(pen, rectangle2.X, rectangle2.Bottom - 5, 4, 4, 180, -90);
			A_1.DrawArc(pen, rectangle2.Right - 5, rectangle2.Bottom - 5, 4, 4, 90, -90);
			A_1.SmoothingMode = smoothingMode;
			pen.Dispose();
			A_1.SmoothingMode = smoothingMode;
		}

		// Token: 0x04000592 RID: 1426
		private new ButtonCommand a;

		// Token: 0x04000593 RID: 1427
		private new Size a;
	}
}
