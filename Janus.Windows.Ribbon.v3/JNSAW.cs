using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000060 RID: 96
	internal class JNSAW : JNSAV
	{
		// Token: 0x060009D6 RID: 2518 RVA: 0x00042440 File Offset: 0x00040640
		public JNSAW(ContainerControlCommand command, JNSAG owner) : base(command, owner, null)
		{
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x0004244B File Offset: 0x0004064B
		public override CommandType CommandType
		{
			get
			{
				return CommandType.ContainerControl;
			}
		}

		// Token: 0x060009D8 RID: 2520 RVA: 0x0004244E File Offset: 0x0004064E
		public override Point GetKeyTipLocation(Graphics g, JNSF textRenderer, Font font, string keyTip)
		{
			return new Point(this.a.X + 12, this.a.Bottom - 12);
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x00042474 File Offset: 0x00040674
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			if (base.a() != null)
			{
				int num = base.a().SmallImageSize.Width + 8;
				this.a = JNSDL.a(this.a as ButtonCommand, CommandSizeStyle.Small, base.a().GetImageList(base.a()), base.a().GetLargeImageList(base.a()));
				textRenderer.a(false);
				this.a = 0;
				if (base.a() && base.a().Text.Length > 0)
				{
					this.a = (int)textRenderer.a(g, base.a().Text, base.a().ForegroundStyle, font, 0, 0).Width + 2;
					this.b = true;
				}
				else
				{
					this.b = false;
				}
				int num2 = 0;
				if (base.a() != null)
				{
					num2 = base.a().ControlWidth;
					if (this.b)
					{
						num2 += 6;
					}
				}
				this.a = num + this.a + num2;
			}
			this.b = this.a;
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x00042584 File Offset: 0x00040784
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			if (base.a() != null)
			{
				int num = base.a().SmallImageSize.Width + 8;
				this.c = new Rectangle(left, top, num, itemHeight);
				if (this.b)
				{
					this.b = new Rectangle(left + num + 7, top, this.a, itemHeight);
				}
				if (base.a() != null)
				{
					Rectangle bounds = new Rectangle(left + width - base.a().ControlWidth - 2, top + (itemHeight - base.a().Height) / 2, base.a().ControlWidth, base.a().Height);
					base.a().Bounds = bounds;
					this.a(base.a());
				}
				this.a = new Rectangle(left, top, width, itemHeight);
			}
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x0004265C File Offset: 0x0004085C
		internal new void a()
		{
			if (base.a() != null && base.a().ParentControl != null && base.a().ParentControl.Controls.Contains(base.a()))
			{
				base.a().ParentControl.Controls.Remove(base.a());
			}
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x000426B8 File Offset: 0x000408B8
		internal new void a(Control A_1)
		{
			if (base.a() != null && base.a().ParentControl != null && !base.a().ParentControl.Controls.Contains(A_1))
			{
				base.a().ParentControl.Controls.Add(A_1);
			}
		}

		// Token: 0x060009DD RID: 2525 RVA: 0x00042708 File Offset: 0x00040908
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRect)
		{
			using (Brush brush = new SolidBrush(colorScheme.n))
			{
				g.FillRectangle(brush, this.c);
			}
			Pen pen = new Pen(colorScheme.o);
			g.DrawLine(pen, this.c.Right, this.c.Y, this.c.Right, this.c.Bottom);
			if (base.a().IsEnabled && this.Hot)
			{
				this.DrawButtonBackground(g, colorScheme, CommandSizeStyle.Small, this.Hot, this.Selected, this.Pushed);
			}
			textRenderer.b(StringAlignment.Center);
			textRenderer.a(StringAlignment.Near);
			textRenderer.a(g, base.a().Text, this.b, base.a().ForegroundStyle, font, foreColor, colorScheme.ei, this.a.IsEnabled);
			pen.Dispose();
		}

		// Token: 0x0400058F RID: 1423
		private new int a;
	}
}
