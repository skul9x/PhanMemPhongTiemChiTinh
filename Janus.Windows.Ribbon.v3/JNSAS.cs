using System;
using System.Drawing;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000A7 RID: 167
	internal class JNSAS : JNSE
	{
		// Token: 0x06000E30 RID: 3632 RVA: 0x0005FEC4 File Offset: 0x0005E0C4
		public JNSAS(LabelCommand command, JNSAG owner, JNSD layoutItemOwner) : base(command, owner, layoutItemOwner)
		{
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x0005FECF File Offset: 0x0005E0CF
		public override bool Focusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x06000E32 RID: 3634 RVA: 0x0005FED2 File Offset: 0x0005E0D2
		public override CommandType CommandType
		{
			get
			{
				return CommandType.Label;
			}
		}

		// Token: 0x06000E33 RID: 3635 RVA: 0x0005FED8 File Offset: 0x0005E0D8
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRect)
		{
			if (this.b)
			{
				Rectangle b = this.b;
				if (this.SizeStyle == CommandSizeStyle.Large)
				{
					textRenderer.a(true);
					textRenderer.b(StringAlignment.Near);
					textRenderer.a(StringAlignment.Center);
					b.Y += 2;
				}
				else
				{
					textRenderer.b(StringAlignment.Center);
					textRenderer.a(StringAlignment.Near);
				}
				textRenderer.a(g, this.Text, b, base.a().ForegroundStyle, font, foreColor, colorScheme.ei, base.a().IsEnabled);
				textRenderer.a(false);
			}
			if (this.a)
			{
				JNSDL.a(g, base.a(), base.a().GetLargeImageList(base.a()), base.a().GetImageList(base.a()), this.c, this.SizeStyle, this.UseBitmap);
			}
		}
	}
}
