using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200005A RID: 90
	internal class JNSBN : JNSD
	{
		// Token: 0x06000933 RID: 2355 RVA: 0x0003EEA0 File Offset: 0x0003D0A0
		public JNSBN(JNSAG itemOwner, JNST owner, bool drawImageArea) : base(null, itemOwner, null)
		{
			this.a = owner;
			this.c = drawImageArea;
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000934 RID: 2356 RVA: 0x0003EEB9 File Offset: 0x0003D0B9
		public override CommandType CommandType
		{
			get
			{
				return CommandType.ContainerControl;
			}
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0003EEBC File Offset: 0x0003D0BC
		public override void Dispose()
		{
			if (this.a != null)
			{
				this.a.CommandClick -= this.a;
				this.a.Dispose();
				this.a = null;
			}
			base.Dispose();
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0003EEF5 File Offset: 0x0003D0F5
		public new bool a()
		{
			return this.a;
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x0003EEFD File Offset: 0x0003D0FD
		public new void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.Invalidate();
			}
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0003EF18 File Offset: 0x0003D118
		public new RibbonContextMenu a()
		{
			if (this.a == null)
			{
				this.a = new RibbonContextMenu();
				this.a.ImageList = this.a.DesingerImageList;
				if (this.a.CanAddCommand(CommandType.SmallButton))
				{
					ButtonCommand buttonCommand = new ButtonCommand(global::a.a("ᒫᓞᓝᓝᓘᓗᒬᓘᓖᓖᓊᓗᓍ"), global::a.a("ᒶᓎᓗᓞᒉᒲᓝᓎᓖᒉᒑᒬᓘᓖᓖᓊᓗᓍᒫᓞᓝᓝᓘᓗᒒ"));
					buttonCommand.ImageIndex = 4;
					this.a.Commands.Add(buttonCommand);
				}
				if (this.a.CanAddCommand(CommandType.DropDownButton))
				{
					ButtonCommand buttonCommand2 = new ButtonCommand(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒬᓘᓖᓖᓊᓗᓍ"), global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒉᒬᓘᓖᓖᓊᓗᓍ"));
					buttonCommand2.ImageIndex = 6;
					this.a.Commands.Add(buttonCommand2);
				}
				if (this.a.CanAddCommand(CommandType.Separator))
				{
					ButtonCommand buttonCommand3 = new ButtonCommand(global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛ"), global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛ"));
					buttonCommand3.ImageIndex = 0;
					this.a.Commands.Add(buttonCommand3);
				}
				if (this.a.CanAddCommand(CommandType.Label))
				{
					ButtonCommand buttonCommand4 = new ButtonCommand(global::a.a("ᒵᓊᓋᓎᓕ"), global::a.a("ᒵᓊᓋᓎᓕ"));
					buttonCommand4.ImageIndex = 11;
					this.a.Commands.Add(buttonCommand4);
				}
				if (this.a.CanAddCommand(CommandType.ContainerControl))
				{
					ButtonCommand buttonCommand5 = new ButtonCommand(global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡ"), global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡ"));
					buttonCommand5.ImageIndex = 3;
					this.a.Commands.Add(buttonCommand5);
				}
				if (this.a.CanAddCommand(CommandType.ContainerControl))
				{
					ButtonCommand buttonCommand6 = new ButtonCommand(global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡ"), global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡ"));
					buttonCommand6.ImageIndex = 2;
					this.a.Commands.Add(buttonCommand6);
				}
				if (this.a.CanAddCommand(CommandType.ContainerControl))
				{
					ButtonCommand buttonCommand7 = new ButtonCommand(global::a.a("ᒽᓎᓡᓝᒫᓘᓡ"), global::a.a("ᒽᓎᓡᓝᒫᓘᓡ"));
					buttonCommand7.ImageIndex = 9;
					this.a.Commands.Add(buttonCommand7);
				}
				if (this.a.CanAddCommand(CommandType.ContainerControl))
				{
					ButtonCommand buttonCommand8 = new ButtonCommand(global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕ"), global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛᒉᒬᓘᓗᓝᓛᓘᓕ"));
					buttonCommand8.ImageIndex = 7;
					this.a.Commands.Add(buttonCommand8);
				}
				if (this.a.CanAddCommand(CommandType.Gallery))
				{
					ButtonCommand buttonCommand9 = new ButtonCommand(global::a.a("ᒰᓊᓕᓕᓎᓛᓢ"), global::a.a("ᒰᓊᓕᓕᓎᓛᓢ"));
					buttonCommand9.ImageIndex = 10;
					this.a.Commands.Add(buttonCommand9);
				}
				this.a.CommandClick += this.a;
			}
			return this.a;
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x0003F1C4 File Offset: 0x0003D3C4
		private new void a(object A_1, CommandEventArgs A_2)
		{
			CommandBase commandBase = null;
			string key;
			switch (key = A_2.Command.Key)
			{

				commandBase = new DropDownCommand();
				break;

				commandBase = new ButtonCommand();
				break;

				commandBase = new ComboBoxCommand();
				break;

				commandBase = new CheckBoxCommand();
				break;

				commandBase = new ContainerControlCommand();
				break;

				commandBase = new SeparatorCommand();
				break;

				commandBase = new TextBoxCommand();
				break;

				commandBase = new Gallery();
				break;

				commandBase = new LabelCommand();
				break;
			}
			if (commandBase != null)
			{
				this.a(commandBase, false);
			}
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x0003F328 File Offset: 0x0003D528
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			if (base.a() != null)
			{
				int num = base.a().SmallImageSize.Width + 8;
				this.a = false;
				this.b = false;
				int num2 = 100;
				this.a = num + num2 + 20;
			}
			this.b = this.a;
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0003F37C File Offset: 0x0003D57C
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			if (base.a() != null)
			{
				int num = base.a().SmallImageSize.Width + 8;
				this.c = new Rectangle(left, top, num, itemHeight);
				int x = left + num + 10;
				this.b = Rectangle.Empty;
				this.a = new Rectangle(x, top + 2, 100, itemHeight - 4);
				this.b = new Rectangle(this.a.Right - 13, this.a.Y + 2, 11, this.a.Height - 4);
				this.a = new Rectangle(left, top, width, itemHeight);
			}
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0003F42C File Offset: 0x0003D62C
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRect)
		{
			if (this.c)
			{
				using (Brush brush = new SolidBrush(colorScheme.n))
				{
					g.FillRectangle(brush, this.c);
				}
			}
			Pen pen;
			if (this.Hot)
			{
				pen = new Pen(Color.Black);
				pen.DashStyle = DashStyle.Dot;
			}
			else
			{
				pen = new Pen(Color.FromArgb(171, 171, 171));
			}
			Brush brush2 = new SolidBrush(Color.FromArgb(171, 171, 171));
			JNSDL.a(g, pen, this.a);
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			g.DrawString(global::a.a("ᒽᓢᓙᓎᒉᒱᓎᓛᓎ"), Control.DefaultFont, brush2, this.a, stringFormat);
			stringFormat.Dispose();
			brush2.Dispose();
			pen.Dispose();
			if (this.c)
			{
				Pen pen2 = new Pen(colorScheme.o);
				g.DrawLine(pen2, this.c.Right, this.c.Y, this.c.Right, this.c.Bottom);
				pen2.Dispose();
			}
			if (this.Hot)
			{
				this.a(g, colorScheme);
			}
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0003F580 File Offset: 0x0003D780
		private new void a(Graphics A_1, JNSDG A_2)
		{
			if (this.a)
			{
				JNSBL.e(A_1, this.b, A_2, true);
			}
			Pen pen = new Pen(Color.FromArgb(130, Color.White));
			Pen pen2 = new Pen(A_2.bU);
			Rectangle rectangle = this.b;
			rectangle.Inflate(-1, -1);
			Rectangle a_ = rectangle;
			JNSDL.a(A_1, a_.Width + 3, a_, 1, pen);
			JNSDL.a(A_1, rectangle.Width + 3, rectangle, 1, pen2);
			pen.Dispose();
			pen2.Dispose();
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x0003F606 File Offset: 0x0003D806
		public new void a(CommandBase A_1, bool A_2)
		{
			if (this.a != null)
			{
				this.a.AddNewCommand(A_1, A_2);
			}
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0003F61D File Offset: 0x0003D81D
		public override void OnMouseUp(MouseEventArgs e)
		{
			if (this.b && this.a.Contains(e.X, e.Y))
			{
				this.a(new DropDownCommand(), true);
			}
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0003F64C File Offset: 0x0003D84C
		public override void OnMouseMove(MouseEventArgs e)
		{
			this.a(this.b.Contains(e.X, e.Y));
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0003F66C File Offset: 0x0003D86C
		public override void OnMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				if (this.b.Contains(e.X, e.Y))
				{
					this.b = false;
					Point pos = this.a.PointToScreen(new Point(this.a.Left, this.a.Bottom));
					this.a().Show(pos);
					return;
				}
				this.b = true;
			}
		}

		// Token: 0x04000558 RID: 1368
		private new Rectangle a;

		// Token: 0x04000559 RID: 1369
		private new Rectangle b;

		// Token: 0x0400055A RID: 1370
		private new JNST a;

		// Token: 0x0400055B RID: 1371
		private new bool a;

		// Token: 0x0400055C RID: 1372
		private new RibbonContextMenu a;

		// Token: 0x0400055D RID: 1373
		private new bool b;

		// Token: 0x0400055E RID: 1374
		private new bool c;
	}
}
