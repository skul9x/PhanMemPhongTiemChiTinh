using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000EA RID: 234
	internal class JNSCW : JNSE
	{
		// Token: 0x06000FAE RID: 4014 RVA: 0x0006A5DA File Offset: 0x000687DA
		public JNSCW(ButtonCommand command, JNSAG owner, JNSD layoutItemOwner) : base(command, owner, layoutItemOwner)
		{
			this.a = (command.a() != CommandStyle.Image);
			this.b = (command.Text.IndexOf(global::a.a("ᒉ")) <= 0);
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000FAF RID: 4015 RVA: 0x0006A618 File Offset: 0x00068818
		public override bool Focusable
		{
			get
			{
				if (this.a() != null)
				{
					return this.a().PanelBehavior != PanelBehavior.Label;
				}
				return base.Focusable;
			}
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x0006A63A File Offset: 0x0006883A
		public new StatusBarPanel a()
		{
			return base.a() as StatusBarPanel;
		}

		// Token: 0x06000FB1 RID: 4017 RVA: 0x0006A648 File Offset: 0x00068848
		public override void OnMouseUp(MouseEventArgs e)
		{
			if (base.a() is JNSP && base.a().Enabled)
			{
				if (e.Button == MouseButtons.Left)
				{
					if (this.Pushed && this.a().PanelBehavior == PanelBehavior.Button)
					{
						base.a().InvokeOnClick();
					}
				}
				else if (base.a().MouseDownItem == this)
				{
					base.a().ShowQuickCustomizeMenu(base.a());
				}
				((JNSP)base.a()).InvokeMouseUp(e);
			}
		}

		// Token: 0x06000FB2 RID: 4018 RVA: 0x0006A6CE File Offset: 0x000688CE
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			base.CalculateFullItemWidth(g, textRenderer, font);
			if (this.a().AutoSize == StatusBarPanelAutoSize.None)
			{
				this.a = this.a().Width;
			}
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x0006A6F8 File Offset: 0x000688F8
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			this.a = new Rectangle(left, top, width, itemHeight);
			if (base.a() != null)
			{
				if (this.a)
				{
					textRenderer.a();
					switch (this.a().TextAlignment)
					{
					case HorizontalAlignment.Left:
						textRenderer.a(StringAlignment.Near);
						break;
					case HorizontalAlignment.Right:
						textRenderer.a(StringAlignment.Far);
						break;
					case HorizontalAlignment.Center:
						textRenderer.a(StringAlignment.Center);
						break;
					}
					int width2 = this.SmallItemSize.Width;
					int height = this.SmallItemSize.Height;
					Size smallItemSize = this.SmallItemSize;
					Rectangle b = this.a;
					int x = JNSDL.a(g, smallItemSize, ref b, width, this.a().ImageAlignment, this.a().Text, textRenderer, base.a().Font, this.a().ForegroundStyle);
					this.c = new Rectangle(x, top + (itemHeight - height) / 2, smallItemSize.Width, smallItemSize.Height);
					this.b = b;
					return;
				}
				this.b = new Rectangle(left + 2, top, width - 4, itemHeight);
			}
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x0006A818 File Offset: 0x00068A18
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRect)
		{
			StringAlignment a_ = textRenderer.a();
			switch (this.a().TextAlignment)
			{
			case HorizontalAlignment.Left:
				textRenderer.a(StringAlignment.Near);
				break;
			case HorizontalAlignment.Right:
				textRenderer.a(StringAlignment.Far);
				break;
			case HorizontalAlignment.Center:
				textRenderer.a(StringAlignment.Center);
				break;
			}
			bool flag = this.Hot || this.Active;
			bool flag2 = this.Pushed;
			bool flag3 = base.a().Checked;
			if (this.a().PanelBehavior == PanelBehavior.Label)
			{
				flag = false;
				flag2 = false;
			}
			if (base.a())
			{
				flag2 = false;
				flag3 = true;
				flag = false;
			}
			if ((base.a().IsEnabled || this.Active) && (flag || flag3 || flag2))
			{
				this.DrawButtonBackground(g, colorScheme, this.SizeStyle, flag, flag3, flag2);
			}
			if (this.b)
			{
				Rectangle b = this.b;
				textRenderer.b(StringAlignment.Center);
				textRenderer.a(false);
				textRenderer.a(g, this.Text, b, base.a().ForegroundStyle, font, foreColor, colorScheme.ei, base.a().IsEnabled);
			}
			if (this.a)
			{
				JNSDL.a(g, base.a(), base.a().GetLargeImageList(base.a()), base.a().GetImageList(base.a()), this.c, this.SizeStyle, this.UseBitmap);
			}
			textRenderer.a(a_);
		}

		// Token: 0x04000830 RID: 2096
		private new bool a;
	}
}
