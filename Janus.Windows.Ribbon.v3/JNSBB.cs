using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000CA RID: 202
	internal class JNSBB : JNSD
	{
		// Token: 0x06000EBF RID: 3775 RVA: 0x00063214 File Offset: 0x00061414
		internal JNSBB(RibbonStatusBar statusBar, JNST owner)
		{
			this.a = statusBar;
			this.a = owner;
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000EC0 RID: 3776 RVA: 0x00063232 File Offset: 0x00061432
		public override CommandType CommandType
		{
			get
			{
				return CommandType.SmallButton;
			}
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x00063235 File Offset: 0x00061435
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

		// Token: 0x06000EC2 RID: 3778 RVA: 0x00063270 File Offset: 0x00061470
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			textRenderer.a(false);
			this.a = 12;
			int num = (int)textRenderer.a(g, global::a.a("ᒪᓍᓍᒉᒷᓎᓠᒉᒬᓘᓖᓖᓊᓗᓍᒉ"), null, font, 0, 0).Width + 2;
			this.b = true;
			this.a = num + this.a;
		}

		// Token: 0x06000EC3 RID: 3779 RVA: 0x000632C4 File Offset: 0x000614C4
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			this.b = new Rectangle(left + 2, top, width - 4, itemHeight);
			this.a = new Rectangle(left, top, width, itemHeight);
			this.a = new Rectangle(this.a.Right - this.a, this.a.Top, this.a, this.a.Height);
			this.b = new Rectangle(this.a.Right - this.a - 1, this.b.Y, this.a + 1, this.b.Height);
		}

		// Token: 0x06000EC4 RID: 3780 RVA: 0x00063370 File Offset: 0x00061570
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			if (this.Pushed)
			{
				JNSBL.c(g, this.a, colorScheme, true);
			}
			else
			{
				JNSBL.e(g, this.a, colorScheme, true);
			}
			Rectangle rectangle = this.b;
			textRenderer.a(true);
			textRenderer.b(StringAlignment.Near);
			textRenderer.a(StringAlignment.Center);
			rectangle.Y += 2;
			using (Brush brush = new SolidBrush(foreColor))
			{
				textRenderer.a(g, global::a.a("ᒪᓍᓍᒉᒷᓎᓠᒉᒬᓘᓖᓖᓊᓗᓍᒉ"), rectangle, font, brush);
			}
			textRenderer.a(false);
			rectangle = this.a;
			rectangle.Offset(0, 1);
			using (Pen pen = new Pen(Color.FromArgb(130, Color.White)))
			{
				JNSDL.a(g, rectangle.Width, rectangle, 1, pen);
			}
			using (Pen pen2 = new Pen(colorScheme.bU))
			{
				JNSDL.a(g, this.a.Width, this.a, 1, pen2);
			}
		}

		// Token: 0x06000EC5 RID: 3781 RVA: 0x00063498 File Offset: 0x00061698
		public override void OnMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				Point pos = this.a.PointToScreen(new Point(this.a.Left, this.a.Bottom));
				this.Pushed = true;
				this.a.e = true;
				this.a().a = this.a.Height;
				this.a().Show(pos);
				this.a.e = false;
				this.Pushed = false;
			}
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x00063524 File Offset: 0x00061724
		public new RibbonContextMenu a()
		{
			if (this.a == null)
			{
				this.a = new RibbonContextMenu();
				this.a.ImageList = this.a.DesingerImageList;
				if (this.a.CanAddCommand(CommandType.StatusBarPanel))
				{
					ButtonCommand buttonCommand = new ButtonCommand(global::a.a("ᒼᓝᓊᓝᓞᓜᒫᓊᓛᒹᓊᓗᓎᓕ"), global::a.a("ᒼᓝᓊᓝᓞᓜᒫᓊᓛᒉᒹᓊᓗᓎᓕ"));
					buttonCommand.ImageIndex = 4;
					this.a.Commands.Add(buttonCommand);
				}
				if (this.a.CanAddCommand(CommandType.SmallButton))
				{
					ButtonCommand buttonCommand2 = new ButtonCommand(global::a.a("ᒫᓞᓝᓝᓘᓗᒬᓘᓖᓖᓊᓗᓍ"), global::a.a("ᒫᓞᓝᓝᓘᓗᒉᒬᓘᓖᓖᓊᓗᓍ"));
					buttonCommand2.ImageIndex = 4;
					this.a.Commands.Add(buttonCommand2);
				}
				if (this.a.CanAddCommand(CommandType.DropDownButton))
				{
					ButtonCommand buttonCommand3 = new ButtonCommand(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒬᓘᓖᓖᓊᓗᓍ"), global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒉᒬᓘᓖᓖᓊᓗᓍ"));
					buttonCommand3.ImageIndex = 6;
					this.a.Commands.Add(buttonCommand3);
				}
				if (this.a.CanAddCommand(CommandType.ButtonGroup))
				{
					ButtonCommand buttonCommand4 = new ButtonCommand(global::a.a("ᒫᓞᓝᓝᓘᓗᒰᓛᓘᓞᓙ"), global::a.a("ᒫᓞᓝᓝᓘᓗᒉᒰᓛᓘᓞᓙ"));
					buttonCommand4.ImageIndex = 1;
					this.a.Commands.Add(buttonCommand4);
				}
				if (this.a.CanAddCommand(CommandType.Separator))
				{
					ButtonCommand buttonCommand5 = new ButtonCommand(global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛ"), global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛ"));
					buttonCommand5.ImageIndex = 0;
					this.a.Commands.Add(buttonCommand5);
				}
				if (this.a.CanAddCommand(CommandType.Label))
				{
					ButtonCommand buttonCommand6 = new ButtonCommand(global::a.a("ᒵᓊᓋᓎᓕ"), global::a.a("ᒵᓊᓋᓎᓕ"));
					buttonCommand6.ImageIndex = 11;
					this.a.Commands.Add(buttonCommand6);
				}
				if (this.a.CanAddCommand(CommandType.ContainerControl))
				{
					ButtonCommand buttonCommand7 = new ButtonCommand(global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡ"), global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡ"));
					buttonCommand7.ImageIndex = 3;
					this.a.Commands.Add(buttonCommand7);
				}
				if (this.a.CanAddCommand(CommandType.ContainerControl))
				{
					ButtonCommand buttonCommand8 = new ButtonCommand(global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡ"), global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡ"));
					buttonCommand8.ImageIndex = 2;
					this.a.Commands.Add(buttonCommand8);
				}
				if (this.a.CanAddCommand(CommandType.ContainerControl))
				{
					ButtonCommand buttonCommand9 = new ButtonCommand(global::a.a("ᒽᓎᓡᓝᒫᓘᓡ"), global::a.a("ᒽᓎᓡᓝᒫᓘᓡ"));
					buttonCommand9.ImageIndex = 9;
					this.a.Commands.Add(buttonCommand9);
				}
				if (this.a.CanAddCommand(CommandType.ContainerControl))
				{
					ButtonCommand buttonCommand10 = new ButtonCommand(global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕ"), global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛᒉᒬᓘᓗᓝᓛᓘᓕ"));
					buttonCommand10.ImageIndex = 7;
					this.a.Commands.Add(buttonCommand10);
				}
				this.a.CommandClick += this.a;
			}
			return this.a;
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x00063814 File Offset: 0x00061A14
		private new void a(object A_1, CommandEventArgs A_2)
		{
			CommandBase commandBase = null;
			string key;
			switch (key = A_2.Command.Key)
			{

				commandBase = new StatusBarPanel();
				((ButtonCommand)commandBase).SizeStyle = CommandSizeStyle.Small;
				break;

				commandBase = new ButtonCommand();
				((ButtonCommand)commandBase).SizeStyle = CommandSizeStyle.Small;
				break;

				commandBase = new DropDownCommand();
				((ButtonCommand)commandBase).SizeStyle = CommandSizeStyle.Small;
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

				commandBase = new LabelCommand();
				break;

				commandBase = new ButtonGroup();
				break;
			}
			this.a.AddNewCommand(commandBase, false);
			string key2;
			if ((key2 = A_2.Command.Key) != null)
			{
				if (!(key2 == global::a.a("ᒼᓝᓊᓝᓞᓜᒫᓊᓛᒹᓊᓗᓎᓕ")) && !(key2 == global::a.a("ᒫᓞᓝᓝᓘᓗᒬᓘᓖᓖᓊᓗᓍ")) && !(key2 == global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒬᓘᓖᓖᓊᓗᓍ")))
				{
					if (key2 == global::a.a("ᒵᓊᓋᓎᓕ"))
					{
						((LabelCommand)commandBase).Text = commandBase.Key;
					}
				}
				else
				{
					((ButtonCommand)commandBase).Text = commandBase.Key;
				}
			}
			this.a.c(commandBase);
			if (commandBase is DropDownCommand)
			{
				((DropDownCommand)commandBase).DropDown();
			}
		}

		// Token: 0x040007CE RID: 1998
		private new RibbonContextMenu a;

		// Token: 0x040007CF RID: 1999
		private new RibbonStatusBar a;

		// Token: 0x040007D0 RID: 2000
		private new JNST a;

		// Token: 0x040007D1 RID: 2001
		private new int a = 12;

		// Token: 0x040007D2 RID: 2002
		private new Rectangle a;

		// Token: 0x040007D3 RID: 2003
		private new Rectangle b;
	}
}
