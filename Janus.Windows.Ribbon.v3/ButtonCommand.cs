using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Common.Design;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Ribbon.Design;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000020 RID: 32
	public class ButtonCommand : CommandBase, JNSA, JNSP, JNSB
	{
		// Token: 0x06000548 RID: 1352 RVA: 0x00022060 File Offset: 0x00020260
		public ButtonCommand()
		{
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00022070 File Offset: 0x00020270
		public ButtonCommand(string key) : base(key)
		{
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00022081 File Offset: 0x00020281
		public ButtonCommand(string key, string text) : this(key, text, -1)
		{
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x0002208C File Offset: 0x0002028C
		public ButtonCommand(string key, string text, int imageIndex) : base(key)
		{
			base.Key = key;
			this.Text = text;
			this.a = imageIndex;
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x000220B4 File Offset: 0x000202B4
		internal override void InitializeFields()
		{
			base.InitializeFields();
			this.a = global::a.a("");
			this.b = global::a.a("");
			this.c = global::a.a("");
			this.a = CommandStyle.Default;
			this.a = CommandSizeStyle.Default;
			this.a = Shortcut.None;
			this.a = -1;
			this.b = -1;
			this.a = new RibbonForegroundStyle(this);
			this.b = new RibbonForegroundStyle(this);
			this.a = new SuperTipSettings();
			this.a.ImageListProvider = this;
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x00022149 File Offset: 0x00020349
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x00022154 File Offset: 0x00020354
		[Description("Represents the text displayed on the command.")]
		[Localizable(true)]
		public string Text
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException(global::a.a("ᒿᓊᓕᓞᓎᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕ"));
				}
				if (this.a != value)
				{
					this.a = value;
					int num = this.a.IndexOf('&');
					if (num != -1)
					{
						if (num < this.a.Length - 1)
						{
							this.HasMnemonic = true;
							this.a = this.a[num + 1];
						}
					}
					else
					{
						this.HasMnemonic = false;
					}
					base.a(global::a.a("ᒽᓎᓡᓝ"));
				}
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x000221DF File Offset: 0x000203DF
		[Browsable(false)]
		public char Mnemonic
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x000221E7 File Offset: 0x000203E7
		[Description("Represents the object that holds the the color and FontStyle used to draw the command´s text.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public RibbonForegroundStyle ForegroundStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x000221EF File Offset: 0x000203EF
		[Description("Represents the object that holds the the color and FontStyle used to draw the command´s description.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public RibbonForegroundStyle DescriptionForegroundStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x000221F7 File Offset: 0x000203F7
		// (set) Token: 0x06000553 RID: 1363 RVA: 0x000221FF File Offset: 0x000203FF
		[DefaultValue("")]
		[Localizable(true)]
		[Description("Represents the letter to press after the Alt key to activate the command.")]
		public string KeyTip
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException(global::a.a("ᒿᓊᓕᓞᓎᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕ"));
				}
				if (this.b != value)
				{
					this.b = value;
				}
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x00022229 File Offset: 0x00020429
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x00022231 File Offset: 0x00020431
		[Description("Represents the shortcut key associated with the command.")]
		[Localizable(true)]
		[DefaultValue(Shortcut.None)]
		public Shortcut Shortcut
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x0002223A File Offset: 0x0002043A
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x00022242 File Offset: 0x00020442
		[Localizable(true)]
		[DefaultValue(null)]
		[Description("Reppresents the image displayed on the command.")]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		public Image Image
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
					base.a(global::a.a("ᒲᓖᓊᓐᓎ"));
				}
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x00022264 File Offset: 0x00020464
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x0002226C File Offset: 0x0002046C
		[Localizable(true)]
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[Description("Reppresents the image displayed on the command when its SizeStyle is set to Large.")]
		public Image LargeImage
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					base.a(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎ"));
				}
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x0002228E File Offset: 0x0002048E
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x00022296 File Offset: 0x00020496
		[Localizable(true)]
		[DefaultValue(-1)]
		[TypeConverter(typeof(Janus.Windows.Ribbon.Design.ImageIndexConverter))]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
		[Description("Represents the image list index value of the image displayed on the command.")]
		public int ImageIndex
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
					base.a(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"));
				}
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x000222B8 File Offset: 0x000204B8
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x000222C0 File Offset: 0x000204C0
		[DefaultValue(-1)]
		[TypeConverter(typeof(Janus.Windows.Ribbon.Design.ImageIndexConverter))]
		[Editor(typeof(LargeImageIndexEditor), typeof(UITypeEditor))]
		[Description("Represents the image list index value of the image displayed on the command when its SizeStyle is set to Large.")]
		[Localizable(true)]
		public int LargeImageIndex
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					base.a(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"));
				}
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x000222E2 File Offset: 0x000204E2
		// (set) Token: 0x0600055F RID: 1375 RVA: 0x000222EA File Offset: 0x000204EA
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[Localizable(true)]
		[TypeConverter(typeof(Janus.Windows.Ribbon.Design.ImageKeyConverter))]
		[DefaultValue(null)]
		[Description("Represents the key accessor for the image in the ImageList displayed on the command.")]
		public string ImageKey
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					this.d = value;
					base.a(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"));
				}
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x00022311 File Offset: 0x00020511
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x00022319 File Offset: 0x00020519
		[Localizable(true)]
		[DefaultValue(null)]
		[TypeConverter(typeof(Janus.Windows.Ribbon.Design.ImageKeyConverter))]
		[Editor(typeof(LargeImageKeyEditor), typeof(UITypeEditor))]
		[Description("Represents the key accessor for the image in the ImageList displayed on the command when its SizeStyle is set to Large.")]
		public string LargeImageKey
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					base.a(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒴᓎᓢ"));
				}
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x00022340 File Offset: 0x00020540
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x00022348 File Offset: 0x00020548
		[Localizable(true)]
		[DefaultValue(null)]
		[Description("Represents the Icon displayed on the command.")]
		public Icon Icon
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
					base.a(global::a.a("ᒲᓌᓘᓗ"));
				}
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0002236A File Offset: 0x0002056A
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x00022372 File Offset: 0x00020572
		[DefaultValue(null)]
		[Description("Represents the Icon displayed on the command when its SizeStyle is set to Large.")]
		[Localizable(true)]
		public Icon LargeIcon
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					base.a(global::a.a("ᒵᓊᓛᓐᓎᒲᓌᓘᓗ"));
				}
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x00022394 File Offset: 0x00020594
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x0002239C File Offset: 0x0002059C
		[DefaultValue(CommandSizeStyle.Default)]
		[Description("Specifies how the command is displayed in the Ribbon control.")]
		public virtual CommandSizeStyle SizeStyle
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
					base.a(global::a.a("ᒼᓒᓣᓎᒼᓝᓢᓕᓎ"));
				}
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x000223BE File Offset: 0x000205BE
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x000223C6 File Offset: 0x000205C6
		[Description("Indicates whether the ButtonCommand is pressed or not pressed. ")]
		[DefaultValue(false)]
		public bool Checked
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
					this.b();
				}
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x000223DE File Offset: 0x000205DE
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x000223E6 File Offset: 0x000205E6
		[Description("Indicates whether the command should toggle its selected state when clicked")]
		[DefaultValue(false)]
		public bool CheckOnClick
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x000223EF File Offset: 0x000205EF
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x000223F7 File Offset: 0x000205F7
		[Description("Specifies whehter the other buttons in the same container will be unchecked when the user selects the button.")]
		[DefaultValue(false)]
		public bool ActAsOptionButton
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					base.l();
				}
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x0002240F File Offset: 0x0002060F
		// (set) Token: 0x0600056F RID: 1391 RVA: 0x00022417 File Offset: 0x00020617
		[Localizable(true)]
		[Description("Specifies the description text that is displayed in menus when the SizeStyle property is set to Large.")]
		[DefaultValue("")]
		public string Description
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException(global::a.a("ᒿᓊᓕᓞᓎᒉᓌᓊᓗᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕ"));
				}
				if (this.c != value)
				{
					this.c = value;
					base.a(global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"));
				}
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x00022451 File Offset: 0x00020651
		[TypeConverter(typeof(SuperTipSettingsConverter))]
		[Description("Represents the settings used to customize the supertip of the command.")]
		[Editor(typeof(SuperTipSettingsEditor), typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public SuperTipSettings SuperTipSettings
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x00022459 File Offset: 0x00020659
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x00022461 File Offset: 0x00020661
		[Description("Specifies how the command will be drawn when it is on a Ribbon.")]
		[DefaultValue(CommandStyle.Default)]
		public CommandStyle Style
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
					base.a(global::a.a("ᒼᓝᓢᓕᓎ"));
				}
			}
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00022483 File Offset: 0x00020683
		internal new CommandStyle a()
		{
			if (this.a == CommandStyle.Default)
			{
				return CommandStyle.ImageAndText;
			}
			return this.a;
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x00022495 File Offset: 0x00020695
		internal override CommandType CommandType
		{
			get
			{
				if (this.GetSizeStyle() == CommandSizeStyle.Large)
				{
					return CommandType.LargeButton;
				}
				return CommandType.SmallButton;
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x000224A3 File Offset: 0x000206A3
		internal virtual CommandSizeStyle GetSizeStyle()
		{
			if (this.SizeStyle != CommandSizeStyle.Default)
			{
				return this.SizeStyle;
			}
			if (base.j() != null)
			{
				return base.j().DefaultSizeStyle;
			}
			return CommandSizeStyle.Small;
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x000224C9 File Offset: 0x000206C9
		public override void InvokeOnClick()
		{
			if ((this.b || this.c) && (!this.Checked || !this.c))
			{
				this.Checked = !this.Checked;
			}
			base.InvokeOnClick();
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00022500 File Offset: 0x00020700
		internal new void b()
		{
			CommandEventArgs commandEventArgs = new CommandEventArgs(this);
			if (base.j() != null)
			{
				base.j().CommandCheckedChanged(commandEventArgs);
			}
			base.l();
			this.OnCheckedChanged(commandEventArgs);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00022535 File Offset: 0x00020735
		internal override bool SearchShortcut(Shortcut shortcut)
		{
			if (!base.Visible || !this.Enabled)
			{
				return false;
			}
			if (this.Shortcut == shortcut)
			{
				this.InvokeOnClick();
				return true;
			}
			return false;
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0002255C File Offset: 0x0002075C
		public override object Clone()
		{
			ButtonCommand buttonCommand = new ButtonCommand();
			buttonCommand.c = this.c;
			buttonCommand.Enabled = this.Enabled;
			buttonCommand.a = this.a;
			buttonCommand.a = this.a;
			buttonCommand.a = this.a;
			buttonCommand.Key = base.Key;
			buttonCommand.b = this.b;
			buttonCommand.b = this.b;
			buttonCommand.b = this.b;
			buttonCommand.b = this.b;
			buttonCommand.a = this.a;
			buttonCommand.a = this.a;
			buttonCommand.a = this.a;
			buttonCommand.b = this.b;
			buttonCommand.a = this.a;
			buttonCommand.AllowAddToQuickAccessBar = base.AllowAddToQuickAccessBar;
			if (this.a != null)
			{
				buttonCommand.a = this.SuperTipSettings.Clone();
				buttonCommand.a.ImageListProvider = buttonCommand;
			}
			buttonCommand.a = this.a;
			buttonCommand.Visible = base.Visible;
			buttonCommand.a = this.a.a(buttonCommand);
			buttonCommand.b = this.b.a(buttonCommand);
			return buttonCommand;
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00022694 File Offset: 0x00020894
		internal override void Serialize(JanusLayoutWriter writer)
		{
			base.Serialize(writer);
			if (this.c)
			{
				writer.AddValue(global::a.a("ᒪᓌᓝᒪᓜᒸᓙᓝᓒᓘᓗᒫᓞᓝᓝᓘᓗ"), this.c);
			}
			if (this.b)
			{
				writer.AddValue(global::a.a("ᒬᓑᓎᓌᓔᒸᓗᒬᓕᓒᓌᓔ"), this.b);
			}
			if (this.c.Length > 0)
			{
				writer.AddValue(global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), this.c);
			}
			if (this.b.a())
			{
				writer.AddValue(global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.b);
			}
			if (this.a.a())
			{
				writer.AddValue(global::a.a("ᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != null)
			{
				writer.AddValue(global::a.a("ᒲᓌᓘᓗ"), this.a);
			}
			if (this.a != null)
			{
				writer.AddValue(global::a.a("ᒲᓖᓊᓐᓎ"), this.a);
			}
			if (this.a != -1)
			{
				writer.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.a);
			}
			if (this.d != null)
			{
				writer.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), this.d);
			}
			if (this.a)
			{
				writer.AddValue(global::a.a("ᒬᓑᓎᓌᓔᓎᓍ"), this.a);
			}
			if (this.b.Length > 0)
			{
				writer.AddValue(global::a.a("ᒴᓎᓢᒽᓒᓙ"), this.b);
			}
			if (this.b != null)
			{
				writer.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓌᓘᓗ"), this.b);
			}
			if (this.b != null)
			{
				writer.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎ"), this.b);
			}
			if (this.b != -1)
			{
				writer.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), this.b);
			}
			if (this.e != null)
			{
				writer.AddValue(global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒴᓎᓢ"), this.e);
			}
			if (this.a != Shortcut.None)
			{
				writer.AddValue(global::a.a("ᒼᓑᓘᓛᓝᓌᓞᓝ"), this.a);
			}
			if (this.a != CommandSizeStyle.Default)
			{
				writer.AddValue(global::a.a("ᒼᓒᓣᓎᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != CommandStyle.Default)
			{
				writer.AddValue(global::a.a("ᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != null && !this.a.IsEmpty)
			{
				writer.AddValue(global::a.a("ᒼᓞᓙᓎᓛᒽᓒᓙᒼᓎᓝᓝᓒᓗᓐᓜ"), this.a);
			}
			if (this.a.Length > 0)
			{
				writer.AddValue(global::a.a("ᒽᓎᓡᓝ"), this.a);
			}
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00022954 File Offset: 0x00020B54
		internal override void Deserialize(JanusLayoutReader reader)
		{
			base.Deserialize(reader);
			this.c = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓌᓝᒪᓜᒸᓙᓝᓒᓘᓗᒫᓞᓝᓝᓘᓗ"), typeof(bool), false);
			this.b = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓑᓎᓌᓔᒸᓗᒬᓕᓒᓌᓔ"), typeof(bool), false);
			this.c = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗ"), typeof(string), global::a.a(""));
			PropertyValue propertyValue = reader[global::a.a("ᒭᓎᓜᓌᓛᓒᓙᓝᓒᓘᓗᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.b);
			}
			else
			{
				this.b.c();
			}
			propertyValue = reader[global::a.a("ᒯᓘᓛᓎᓐᓛᓘᓞᓗᓍᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.c();
			}
			propertyValue = reader[global::a.a("ᒼᓞᓙᓎᓛᒽᓒᓙᒼᓎᓝᓝᓒᓗᓐᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.SuperTipSettings);
			}
			else
			{
				this.a = new SuperTipSettings();
				this.a.ImageListProvider = this;
			}
			this.a = (Icon)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓌᓘᓗ"), typeof(Icon), null);
			this.a = (Image)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.d = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), null);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓑᓎᓌᓔᓎᓍ"), typeof(bool), false);
			this.b = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒴᓎᓢᒽᓒᓙ"), typeof(string), global::a.a(""));
			this.b = (Icon)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒲᓌᓘᓗ"), typeof(Icon), null);
			this.b = (Image)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎ"), typeof(Image), null);
			this.b = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
			this.e = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒵᓊᓛᓐᓎᒲᓖᓊᓐᓎᒴᓎᓢ"), typeof(string), null);
			this.a = (Shortcut)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓑᓘᓛᓝᓌᓞᓝ"), typeof(Shortcut), Shortcut.None);
			this.a = (CommandSizeStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓒᓣᓎᒼᓝᓢᓕᓎ"), typeof(CommandSizeStyle), CommandSizeStyle.Default);
			this.a = (CommandStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓝᓢᓕᓎ"), typeof(CommandStyle), CommandStyle.Default);
			this.a = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓎᓡᓝ"), typeof(string), global::a.a(""));
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00022CC4 File Offset: 0x00020EC4
		void JNSP.InvokeMouseEnter()
		{
			if (this.IsEnabled)
			{
				this.OnMouseEnter(EventArgs.Empty);
			}
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00022CD9 File Offset: 0x00020ED9
		void JNSP.InvokeMouseLeave()
		{
			if (this.IsEnabled)
			{
				this.OnMouseLeave(EventArgs.Empty);
			}
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x00022CEE File Offset: 0x00020EEE
		void JNSP.InvokeMouseMove(MouseEventArgs e)
		{
			if (this.IsEnabled)
			{
				this.OnMouseMove(e);
			}
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00022CFF File Offset: 0x00020EFF
		void JNSP.InvokeMouseDown(MouseEventArgs e)
		{
			if (this.IsEnabled)
			{
				this.OnMouseDown(e);
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00022D10 File Offset: 0x00020F10
		void JNSP.InvokeMouseUp(MouseEventArgs e)
		{
			if (this.IsEnabled)
			{
				this.OnMouseUp(e);
			}
		}

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06000581 RID: 1409 RVA: 0x00022D21 File Offset: 0x00020F21
		// (remove) Token: 0x06000582 RID: 1410 RVA: 0x00022D34 File Offset: 0x00020F34
		[Description("Occurs when the mouse pointer enters the command.")]
		public event EventHandler MouseEnter
		{
			add
			{
				base.Events.AddHandler(ButtonCommand.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(ButtonCommand.a, value);
			}
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00022D48 File Offset: 0x00020F48
		protected virtual void OnMouseEnter(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ButtonCommand.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06000584 RID: 1412 RVA: 0x00022D76 File Offset: 0x00020F76
		// (remove) Token: 0x06000585 RID: 1413 RVA: 0x00022D89 File Offset: 0x00020F89
		[Description("Occurs when the mouse pointer leaves the command.")]
		public event EventHandler MouseLeave
		{
			add
			{
				base.Events.AddHandler(ButtonCommand.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(ButtonCommand.b, value);
			}
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00022D9C File Offset: 0x00020F9C
		protected virtual void OnMouseLeave(EventArgs e)
		{
			EventHandler eventHandler = base.Events[ButtonCommand.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x06000587 RID: 1415 RVA: 0x00022DCA File Offset: 0x00020FCA
		// (remove) Token: 0x06000588 RID: 1416 RVA: 0x00022DDD File Offset: 0x00020FDD
		[Description("Occurs when the mouse pointer is moved over the command.")]
		public event MouseEventHandler MouseMove
		{
			add
			{
				base.Events.AddHandler(ButtonCommand.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(ButtonCommand.c, value);
			}
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00022DF0 File Offset: 0x00020FF0
		protected virtual void OnMouseMove(MouseEventArgs e)
		{
			MouseEventHandler mouseEventHandler = base.Events[ButtonCommand.c] as MouseEventHandler;
			if (mouseEventHandler != null)
			{
				mouseEventHandler(this, e);
			}
		}

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x0600058A RID: 1418 RVA: 0x00022E1E File Offset: 0x0002101E
		// (remove) Token: 0x0600058B RID: 1419 RVA: 0x00022E31 File Offset: 0x00021031
		[DefaultValue("Occurs when the mouse pointer is over the command and the left button is pressed.")]
		public event MouseEventHandler MouseDown
		{
			add
			{
				base.Events.AddHandler(ButtonCommand.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(ButtonCommand.d, value);
			}
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00022E44 File Offset: 0x00021044
		protected virtual void OnMouseDown(MouseEventArgs e)
		{
			MouseEventHandler mouseEventHandler = base.Events[ButtonCommand.d] as MouseEventHandler;
			if (mouseEventHandler != null)
			{
				mouseEventHandler(this, e);
			}
		}

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x0600058D RID: 1421 RVA: 0x00022E72 File Offset: 0x00021072
		// (remove) Token: 0x0600058E RID: 1422 RVA: 0x00022E85 File Offset: 0x00021085
		[Description("Occurs when the mouse pointer is over the command and the left mouse button is released.")]
		public event MouseEventHandler MouseUp
		{
			add
			{
				base.Events.AddHandler(ButtonCommand.e, value);
			}
			remove
			{
				base.Events.RemoveHandler(ButtonCommand.e, value);
			}
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00022E98 File Offset: 0x00021098
		protected virtual void OnMouseUp(MouseEventArgs e)
		{
			MouseEventHandler mouseEventHandler = base.Events[ButtonCommand.e] as MouseEventHandler;
			if (mouseEventHandler != null)
			{
				mouseEventHandler(this, e);
			}
		}

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06000590 RID: 1424 RVA: 0x00022EC6 File Offset: 0x000210C6
		// (remove) Token: 0x06000591 RID: 1425 RVA: 0x00022ED9 File Offset: 0x000210D9
		[Description("Occurs when the Checked property has changed.")]
		public event CommandEventHandler CheckedChanged
		{
			add
			{
				base.Events.AddHandler(ButtonCommand.f, value);
			}
			remove
			{
				base.Events.RemoveHandler(ButtonCommand.f, value);
			}
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00022EEC File Offset: 0x000210EC
		protected virtual void OnCheckedChanged(CommandEventArgs e)
		{
			CommandEventHandler commandEventHandler = base.Events[ButtonCommand.f] as CommandEventHandler;
			if (commandEventHandler != null)
			{
				commandEventHandler(this, e);
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00022F1A File Offset: 0x0002111A
		bool JNSA.HasKeyTip
		{
			get
			{
				return this.KeyTip.Length > 0;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x00022F2D File Offset: 0x0002112D
		string JNSA.KeyTip
		{
			get
			{
				return this.KeyTip;
			}
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00022F35 File Offset: 0x00021135
		void JNSB.Invalidate()
		{
			base.l();
		}

		// Token: 0x040002B0 RID: 688
		private new string a;

		// Token: 0x040002B1 RID: 689
		private new string b;

		// Token: 0x040002B2 RID: 690
		private new Image a;

		// Token: 0x040002B3 RID: 691
		private new Image b;

		// Token: 0x040002B4 RID: 692
		private new int a;

		// Token: 0x040002B5 RID: 693
		private new int b;

		// Token: 0x040002B6 RID: 694
		private new Icon a;

		// Token: 0x040002B7 RID: 695
		private new Icon b;

		// Token: 0x040002B8 RID: 696
		private string c;

		// Token: 0x040002B9 RID: 697
		private new CommandStyle a;

		// Token: 0x040002BA RID: 698
		internal new SuperTipSettings a;

		// Token: 0x040002BB RID: 699
		private new CommandSizeStyle a;

		// Token: 0x040002BC RID: 700
		private new Shortcut a;

		// Token: 0x040002BD RID: 701
		private string d;

		// Token: 0x040002BE RID: 702
		private string e;

		// Token: 0x040002BF RID: 703
		private new bool a;

		// Token: 0x040002C0 RID: 704
		private new bool b;

		// Token: 0x040002C1 RID: 705
		private new RibbonForegroundStyle a;

		// Token: 0x040002C2 RID: 706
		private new RibbonForegroundStyle b;

		// Token: 0x040002C3 RID: 707
		private bool c;

		// Token: 0x040002C4 RID: 708
		private new char a = '0';

		// Token: 0x040002C5 RID: 709
		private new static readonly object a = new object();

		// Token: 0x040002C6 RID: 710
		private new static readonly object b = new object();

		// Token: 0x040002C7 RID: 711
		private static readonly object c = new object();

		// Token: 0x040002C8 RID: 712
		private static readonly object d = new object();

		// Token: 0x040002C9 RID: 713
		private static readonly object e = new object();

		// Token: 0x040002CA RID: 714
		private new static readonly object f = new object();
	}
}
