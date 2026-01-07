using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200005F RID: 95
	public class ContainerControlCommand : ButtonCommand
	{
		// Token: 0x060009C2 RID: 2498 RVA: 0x0004218B File Offset: 0x0004038B
		public ContainerControlCommand()
		{
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x00042193 File Offset: 0x00040393
		public ContainerControlCommand(string key) : base(key)
		{
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x0004219C File Offset: 0x0004039C
		public ContainerControlCommand(string key, string text) : this(key, text, -1)
		{
		}

		// Token: 0x060009C5 RID: 2501 RVA: 0x000421A7 File Offset: 0x000403A7
		public ContainerControlCommand(string key, string text, int imageIndex) : base(key)
		{
			base.Key = key;
			base.Text = text;
			base.ImageIndex = imageIndex;
		}

		// Token: 0x060009C6 RID: 2502 RVA: 0x000421C5 File Offset: 0x000403C5
		internal override void InitializeFields()
		{
			base.InitializeFields();
			this.a = 100;
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x000421D5 File Offset: 0x000403D5
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x000421DD File Offset: 0x000403DD
		[Editor(typeof(ControlEditor), typeof(UITypeEditor))]
		[Description("Represents the System.Windows.Forms.Control associated with this command.")]
		[DefaultValue(null)]
		public virtual Control Control
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					if (this.a != null)
					{
						this.a.Enabled = this.Enabled;
					}
					base.a(global::a.a("ᒬᓘᓗᓝᓛᓘᓕ"));
				}
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x00042218 File Offset: 0x00040418
		internal override CommandType CommandType
		{
			get
			{
				return CommandType.ContainerControl;
			}
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x0004221B File Offset: 0x0004041B
		// (set) Token: 0x060009CB RID: 2507 RVA: 0x0004221E File Offset: 0x0004041E
		[Description("Specifies how the command is displayed in the Ribbon control.")]
		[DefaultValue(CommandSizeStyle.Small)]
		public override CommandSizeStyle SizeStyle
		{
			get
			{
				return CommandSizeStyle.Small;
			}
			set
			{
				if (value == CommandSizeStyle.Large)
				{
					throw new InvalidOperationException(global::a.a("ᒵᓊᓛᓐᓎᒉᒼᓒᓣᓎᒼᓝᓢᓕᓎᒉᓒᓜᒉᓗᓘᓝᒉᓜᓞᓙᓙᓘᓛᓝᓎᓍᒉᓏᓘᓛᒉᒬᓘᓗᓝᓊᓒᓗᓎᓛᒬᓘᓗᓝᓛᓘᓕᒬᓘᓖᓖᓊᓗᓍᓜ"));
				}
			}
		}

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x00042234 File Offset: 0x00040434
		// (set) Token: 0x060009CD RID: 2509 RVA: 0x0004223C File Offset: 0x0004043C
		[Description("Represents the width of the control associated with this command.")]
		[DefaultValue(100)]
		public int ControlWidth
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					base.a(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᓀᓒᓍᓝᓑ"));
				}
			}
		}

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x0004225E File Offset: 0x0004045E
		// (set) Token: 0x060009CF RID: 2511 RVA: 0x00042266 File Offset: 0x00040466
		[DefaultValue(true)]
		[Description("Indicates whether the Command is enabled.")]
		public override bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				base.Enabled = value;
				if (this.a != null)
				{
					this.a.Enabled = this.Enabled;
				}
			}
		}

		// Token: 0x060009D0 RID: 2512 RVA: 0x00042288 File Offset: 0x00040488
		public override object Clone()
		{
			ButtonCommand buttonCommand = (ButtonCommand)base.Clone();
			ContainerControlCommand containerControlCommand = new ContainerControlCommand();
			containerControlCommand.Description = buttonCommand.Description;
			containerControlCommand.Enabled = buttonCommand.Enabled;
			containerControlCommand.Icon = buttonCommand.Icon;
			containerControlCommand.Image = buttonCommand.Image;
			containerControlCommand.ImageIndex = buttonCommand.ImageIndex;
			containerControlCommand.Key = buttonCommand.Key;
			containerControlCommand.KeyTip = buttonCommand.KeyTip;
			containerControlCommand.LargeIcon = buttonCommand.LargeIcon;
			containerControlCommand.LargeImage = buttonCommand.LargeImage;
			containerControlCommand.LargeImageIndex = buttonCommand.LargeImageIndex;
			containerControlCommand.Shortcut = buttonCommand.Shortcut;
			containerControlCommand.SizeStyle = buttonCommand.SizeStyle;
			containerControlCommand.Style = buttonCommand.Style;
			if (buttonCommand.a != null)
			{
				containerControlCommand.a = buttonCommand.SuperTipSettings.Clone();
				containerControlCommand.a.ImageListProvider = containerControlCommand;
			}
			containerControlCommand.Text = buttonCommand.Text;
			containerControlCommand.Visible = buttonCommand.Visible;
			containerControlCommand.ControlWidth = this.ControlWidth;
			return containerControlCommand;
		}

		// Token: 0x060009D1 RID: 2513 RVA: 0x0004238D File Offset: 0x0004058D
		internal override void Serialize(JanusLayoutWriter writer)
		{
			base.Serialize(writer);
			if (this.a != 100)
			{
				writer.AddValue(global::a.a("ᒬᓘᓗᓝᓛᓘᓕᓀᓒᓍᓝᓑ"), 100);
			}
		}

		// Token: 0x060009D2 RID: 2514 RVA: 0x000423B7 File Offset: 0x000405B7
		internal override void Deserialize(JanusLayoutReader reader)
		{
			base.Deserialize(reader);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓘᓗᓝᓛᓘᓕᓀᓒᓍᓝᓑ"), typeof(int), 100);
		}

		// Token: 0x060009D3 RID: 2515 RVA: 0x000423EC File Offset: 0x000405EC
		internal new void a()
		{
			this.OnBeforePaint();
		}

		// Token: 0x060009D4 RID: 2516 RVA: 0x000423F4 File Offset: 0x000405F4
		protected virtual void OnBeforePaint()
		{
			if (this.Control is IRibbonEditControl)
			{
				((IRibbonEditControl)this.Control).ActAsRibbonEditControl = true;
			}
			if (this.Control != null)
			{
				this.Control.Enabled = this.IsEnabled;
			}
		}

		// Token: 0x060009D5 RID: 2517 RVA: 0x0004242D File Offset: 0x0004062D
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing)
			{
				this.a = null;
			}
		}

		// Token: 0x0400058D RID: 1421
		private new int a;

		// Token: 0x0400058E RID: 1422
		private new Control a;
	}
}
