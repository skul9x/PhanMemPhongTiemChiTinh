using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200005C RID: 92
	internal class JNSDN : JNSD
	{
		// Token: 0x06000949 RID: 2377 RVA: 0x0003F994 File Offset: 0x0003DB94
		public JNSDN(CommandBase command, JNSAG owner, CommandSizeStyle sizeStyle) : base(command, owner, null)
		{
			this.a = sizeStyle;
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0003F9A6 File Offset: 0x0003DBA6
		public new string a()
		{
			if (this.a is ButtonCommand)
			{
				return ((ButtonCommand)this.a).Text;
			}
			return global::a.a("");
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x0003F9D0 File Offset: 0x0003DBD0
		public override CommandType CommandType
		{
			get
			{
				return CommandType.ContainerControl;
			}
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0003F9D3 File Offset: 0x0003DBD3
		public new void a()
		{
			if (this.a != null)
			{
				this.a.Dispose();
			}
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0003F9E8 File Offset: 0x0003DBE8
		public new TextBox a()
		{
			if (this.a == null)
			{
				this.a = new TextBox();
				this.a.BorderStyle = BorderStyle.FixedSingle;
				this.a.Width = 100;
				this.a.Text = this.a();
			}
			return this.a;
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0003FA38 File Offset: 0x0003DC38
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			if (base.a() != null)
			{
				this.a = false;
				this.b = false;
				int num = 100;
				int num2 = base.a().SmallImageSize.Width + 8;
				if (this.a == CommandSizeStyle.Large)
				{
					this.a = base.a().LargeImageSize.Width + 12;
					this.a = num2 + num + 20;
				}
				else
				{
					this.a = base.a().SmallItemHeight;
					this.a = num2 + num + 20;
				}
			}
			this.b = this.a;
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0003FAD0 File Offset: 0x0003DCD0
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			if (base.a() != null)
			{
				int num = base.a().SmallImageSize.Width + 8;
				this.c = new Rectangle(left, top, num, itemHeight);
				int x = left + num + 10;
				this.b = Rectangle.Empty;
				this.a = new Rectangle(x, top + (itemHeight - this.a().Height) / 2, 100, this.a().Height);
				this.a = new Rectangle(left, top, width, itemHeight);
				this.c();
			}
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0003FB64 File Offset: 0x0003DD64
		internal new void b()
		{
			if (base.a() != null && base.a().ParentControl != null && base.a().ParentControl.Controls.Contains(this.a()))
			{
				base.a().ParentControl.Controls.Remove(this.a());
			}
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0003FBC0 File Offset: 0x0003DDC0
		internal new void c()
		{
			if (base.a() != null && base.a().ParentControl != null && !base.a().ParentControl.Controls.Contains(this.a()))
			{
				this.a().Bounds = this.a;
				base.a().ParentControl.Controls.Add(this.a());
				this.a().Focus();
			}
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x0003FC38 File Offset: 0x0003DE38
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRect)
		{
			using (Brush brush = new SolidBrush(colorScheme.n))
			{
				g.FillRectangle(brush, this.c);
			}
			Pen pen = new Pen(colorScheme.o);
			g.DrawLine(pen, this.c.Right, this.c.Y, this.c.Right, this.c.Bottom);
			pen.Dispose();
		}

		// Token: 0x04000562 RID: 1378
		private new TextBox a;

		// Token: 0x04000563 RID: 1379
		private new Rectangle a;

		// Token: 0x04000564 RID: 1380
		private new CommandSizeStyle a;

		// Token: 0x04000565 RID: 1381
		internal new int a;
	}
}
