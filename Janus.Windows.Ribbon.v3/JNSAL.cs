using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000096 RID: 150
	internal class JNSAL : JNSD
	{
		// Token: 0x06000D3B RID: 3387 RVA: 0x0005633E File Offset: 0x0005453E
		internal JNSAL(Ribbon ribbon, JNST owner)
		{
			this.a = ribbon;
			this.a = owner;
		}

		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000D3C RID: 3388 RVA: 0x0005635C File Offset: 0x0005455C
		public override CommandType CommandType
		{
			get
			{
				return CommandType.LargeButton;
			}
		}

		// Token: 0x06000D3D RID: 3389 RVA: 0x0005635F File Offset: 0x0005455F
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

		// Token: 0x06000D3E RID: 3390 RVA: 0x00056398 File Offset: 0x00054598
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			this.a = (int)textRenderer.a(g, global::a.a("ᒉᒉ"), null, font, 0, 0).Width - 1;
			if (this.a < 12)
			{
				this.a = 12;
			}
			int num = JNSDL.a(g, textRenderer, global::a.a("ᒪᓍᓍᒉᒷᓎᓠᒉᒬᓘᓖᓖᓊᓗᓍᒉ"), null, font, 0, this.a);
			if (this.a > 0 && JNSDL.a(g, global::a.a("ᒪᓍᓍᒉᒷᓎᓠᒉᒬᓘᓖᓖᓊᓗᓍ"), new Rectangle(0, 0, num, font.Height * 2), font).Right > (float)(num - 4))
			{
				num += this.a;
			}
			this.b = true;
			int num2 = this.a.LargeImageSize.Width + 10;
			if (num > num2)
			{
				num2 = num;
			}
			this.a = num2;
			this.b = this.a;
		}

		// Token: 0x06000D3F RID: 3391 RVA: 0x00056474 File Offset: 0x00054674
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			int y = top + this.a.LargeImageSize.Height + 4;
			this.b = new Rectangle(left, y, width, this.a.Font.Height * 2 + 2);
			this.a = JNSDL.a(g, textRenderer, global::a.a("ᒪᓍᓍᒉᒷᓎᓠᒉᒬᓘᓖᓖᓊᓗᓍ"), this.b, this.a.Font, this.a, false);
			this.a = new Rectangle(left, top, width, itemHeight);
		}

		// Token: 0x06000D40 RID: 3392 RVA: 0x00056500 File Offset: 0x00054700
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
			Rectangle b = this.b;
			textRenderer.a(true);
			textRenderer.b(StringAlignment.Near);
			textRenderer.a(StringAlignment.Center);
			b.Y += 2;
			using (Brush brush = new SolidBrush(foreColor))
			{
				textRenderer.a(g, global::a.a("ᒪᓍᓍᒉᒷᓎᓠᒉᒬᓘᓖᓖᓊᓗᓍᒉ"), b, font, brush);
			}
			textRenderer.a(false);
			b = this.a;
			b.Offset(0, 1);
			using (Pen pen = new Pen(Color.FromArgb(130, Color.White)))
			{
				JNSDL.a(g, b.Width, b, 1, pen);
			}
			using (Pen pen2 = new Pen(colorScheme.bU))
			{
				JNSDL.a(g, this.a.Width, this.a, 1, pen2);
			}
		}

		// Token: 0x06000D41 RID: 3393 RVA: 0x00056628 File Offset: 0x00054828
		public override void OnMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				Point pos = this.a.PointToScreen(new Point(this.a.Left, this.a.Bottom));
				this.Pushed = true;
				this.a.s = true;
				this.a().Show(pos);
				this.a.s = false;
				this.Pushed = false;
			}
		}

		// Token: 0x06000D42 RID: 3394 RVA: 0x0005669C File Offset: 0x0005489C
		public new RibbonContextMenu a()
		{
			if (this.a == null)
			{
				this.a = new RibbonContextMenu();
				this.a.ImageList = this.a.DesingerImageList;
				if (this.a.CanAddCommand(CommandType.SmallButton))
				{
					ButtonCommand buttonCommand = new ButtonCommand(global::a.a("ᒫᓞᓝᓝᓘᓗᒬᓘᓖᓖᓊᓗᓍᒵᓊᓛᓐᓎ"), global::a.a("ᒫᓞᓝᓝᓘᓗᒉᒬᓘᓖᓖᓊᓗᓍᒉᒑᒵᓊᓛᓐᓎᒒ"));
					buttonCommand.ImageIndex = 4;
					this.a.Commands.Add(buttonCommand);
				}
				if (this.a.CanAddCommand(CommandType.SmallButton))
				{
					ButtonCommand buttonCommand2 = new ButtonCommand(global::a.a("ᒫᓞᓝᓝᓘᓗᒬᓘᓖᓖᓊᓗᓍᒼᓖᓊᓕᓕ"), global::a.a("ᒫᓞᓝᓝᓘᓗᒉᒬᓘᓖᓖᓊᓗᓍᒉᒑᒼᓖᓊᓕᓕᒒ"));
					buttonCommand2.ImageIndex = 4;
					this.a.Commands.Add(buttonCommand2);
				}
				if (this.a.CanAddCommand(CommandType.DropDownButton))
				{
					ButtonCommand buttonCommand3 = new ButtonCommand(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒬᓘᓖᓖᓊᓗᓍᒵᓊᓛᓐᓎ"), global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒉᒬᓘᓖᓖᓊᓗᓍᒉᒑᒵᓊᓛᓐᓎᒒ"));
					buttonCommand3.ImageIndex = 6;
					this.a.Commands.Add(buttonCommand3);
				}
				if (this.a.CanAddCommand(CommandType.DropDownButton))
				{
					ButtonCommand buttonCommand4 = new ButtonCommand(global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒬᓘᓖᓖᓊᓗᓍᒼᓖᓊᓕᓕ"), global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒉᒬᓘᓖᓖᓊᓗᓍᒉᒑᒼᓖᓊᓕᓕᒒ"));
					buttonCommand4.ImageIndex = 6;
					this.a.Commands.Add(buttonCommand4);
				}
				if (this.a.CanAddCommand(CommandType.ButtonGroup))
				{
					ButtonCommand buttonCommand5 = new ButtonCommand(global::a.a("ᒫᓞᓝᓝᓘᓗᒰᓛᓘᓞᓙ"), global::a.a("ᒫᓞᓝᓝᓘᓗᒰᓛᓘᓞᓙ"));
					buttonCommand5.ImageIndex = 6;
					this.a.Commands.Add(buttonCommand5);
				}
				if (this.a.CanAddCommand(CommandType.Box))
				{
					ButtonCommand buttonCommand6 = new ButtonCommand(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒫᓘᓡ"), global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒉᒫᓘᓡ"));
					buttonCommand6.ImageIndex = 5;
					this.a.Commands.Add(buttonCommand6);
				}
				if (this.a.CanAddCommand(CommandType.Separator))
				{
					ButtonCommand buttonCommand7 = new ButtonCommand(global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛ"), global::a.a("ᒼᓎᓙᓊᓛᓊᓝᓘᓛ"));
					buttonCommand7.ImageIndex = 0;
					this.a.Commands.Add(buttonCommand7);
				}
				if (this.a.CanAddCommand(CommandType.Label))
				{
					ButtonCommand buttonCommand8 = new ButtonCommand(global::a.a("ᒵᓊᓋᓎᓕ"), global::a.a("ᒵᓊᓋᓎᓕ"));
					buttonCommand8.ImageIndex = 11;
					this.a.Commands.Add(buttonCommand8);
				}
				if (this.a.CanAddCommand(CommandType.ContainerControl))
				{
					ButtonCommand buttonCommand9 = new ButtonCommand(global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡ"), global::a.a("ᒬᓘᓖᓋᓘᒫᓘᓡ"));
					buttonCommand9.ImageIndex = 3;
					this.a.Commands.Add(buttonCommand9);
				}
				if (this.a.CanAddCommand(CommandType.ContainerControl))
				{
					ButtonCommand buttonCommand10 = new ButtonCommand(global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡ"), global::a.a("ᒬᓑᓎᓌᓔᒫᓘᓡ"));
					buttonCommand10.ImageIndex = 2;
					this.a.Commands.Add(buttonCommand10);
				}
				if (this.a.CanAddCommand(CommandType.ContainerControl))
				{
					ButtonCommand buttonCommand11 = new ButtonCommand(global::a.a("ᒽᓎᓡᓝᒫᓘᓡ"), global::a.a("ᒽᓎᓡᓝᒫᓘᓡ"));
					buttonCommand11.ImageIndex = 9;
					this.a.Commands.Add(buttonCommand11);
				}
				if (this.a.CanAddCommand(CommandType.ContainerControl))
				{
					ButtonCommand buttonCommand12 = new ButtonCommand(global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕ"), global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕ"));
					buttonCommand12.ImageIndex = 7;
					this.a.Commands.Add(buttonCommand12);
				}
				if (this.a.CanAddCommand(CommandType.Gallery))
				{
					ButtonCommand buttonCommand13 = new ButtonCommand(global::a.a("ᒰᓊᓕᓕᓎᓛᓢ"), global::a.a("ᒰᓊᓕᓕᓎᓛᓢ"));
					buttonCommand13.ImageIndex = 10;
					this.a.Commands.Add(buttonCommand13);
				}
				this.a.CommandClick += this.a;
			}
			return this.a;
		}

		// Token: 0x06000D43 RID: 3395 RVA: 0x00056A54 File Offset: 0x00054C54
		private new void a(object A_1, CommandEventArgs A_2)
		{
			CommandBase commandBase = null;
			string key;
			switch (key = A_2.Command.Key)
			{

				commandBase = new ButtonCommand();
				break;

				commandBase = new ButtonCommand();
				((ButtonCommand)commandBase).SizeStyle = CommandSizeStyle.Small;
				break;

				commandBase = new DropDownCommand();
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

				commandBase = new Gallery();
				break;

				commandBase = new LabelCommand();
				break;

				commandBase = new ButtonGroup();
				break;

				commandBase = new CommandBox();
				break;
			}
			this.a.AddNewCommand(commandBase, false);
			string key2;
			if ((key2 = A_2.Command.Key) != null)
			{
				if (!(key2 == global::a.a("ᒫᓞᓝᓝᓘᓗᒬᓘᓖᓖᓊᓗᓍᒵᓊᓛᓐᓎ")) && !(key2 == global::a.a("ᒫᓞᓝᓝᓘᓗᒬᓘᓖᓖᓊᓗᓍᒼᓖᓊᓕᓕ")) && !(key2 == global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒬᓘᓖᓖᓊᓗᓍᒵᓊᓛᓐᓎ")) && !(key2 == global::a.a("ᒭᓛᓘᓙᒭᓘᓠᓗᒬᓘᓖᓖᓊᓗᓍᒼᓖᓊᓕᓕ")))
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
			if (commandBase is DropDownCommand && !(commandBase is Gallery))
			{
				((DropDownCommand)commandBase).DropDown();
			}
		}

		// Token: 0x040006BD RID: 1725
		private new RibbonContextMenu a;

		// Token: 0x040006BE RID: 1726
		private new Ribbon a;

		// Token: 0x040006BF RID: 1727
		private new JNST a;

		// Token: 0x040006C0 RID: 1728
		private new int a = 12;

		// Token: 0x040006C1 RID: 1729
		private new Rectangle a;
	}
}
