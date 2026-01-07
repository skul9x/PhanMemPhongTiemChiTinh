using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000045 RID: 69
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class TabbedMdiSettings : IFormatStyleOwner, IJanusXmlLayoutsSupport
	{
		// Token: 0x06000DB1 RID: 3505 RVA: 0x0004F00E File Offset: 0x0004D20E
		internal TabbedMdiSettings(UIPanelManager panelManager)
		{
			this.a = panelManager;
			this.a();
		}

		// Token: 0x06000DB2 RID: 3506 RVA: 0x0004F024 File Offset: 0x0004D224
		private void a()
		{
			this.a = Color.Empty;
			this.a = PanelVisualStyle.UseDefault;
			this.a = false;
			this.a = new UIFormatStyle(this);
			this.a = new UIStateStyles(this);
			this.c = true;
			this.a = TabScrollButtons.Default;
			this.a = new PanelPadding(this.a, 0, 0, 0, 0);
			this.a = StringTrimming.Character;
			this.a = DockingStyleMode.VS2005;
			this.a = 0;
			this.a = MdiGroupOrientation.Horizontal;
			this.b = true;
			this.a = new Size(0, 0);
		}

		// Token: 0x06000DB3 RID: 3507 RVA: 0x0004F0B5 File Offset: 0x0004D2B5
		private void b()
		{
			this.a.A();
		}

		// Token: 0x06000DB4 RID: 3508 RVA: 0x0004F0C2 File Offset: 0x0004D2C2
		internal bool a()
		{
			return this.a() == PanelVisualStyle.Office2003 || this.a() == PanelVisualStyle.VS2005 || this.a() == PanelVisualStyle.Office2007;
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x0004F0E2 File Offset: 0x0004D2E2
		// (set) Token: 0x06000DB6 RID: 3510 RVA: 0x0004F0EA File Offset: 0x0004D2EA
		[Description("Specifies the the appearance for Mdi Tab Groups.")]
		[DefaultValue(PanelVisualStyle.UseDefault)]
		[Localizable(false)]
		public PanelVisualStyle VisualStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(PanelVisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.a.h();
					this.b();
				}
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000DB7 RID: 3511 RVA: 0x0004F12A File Offset: 0x0004D32A
		// (set) Token: 0x06000DB8 RID: 3512 RVA: 0x0004F157 File Offset: 0x0004D357
		[Description("Indicates the border color the mdi client area and Mdi Tab Groups.")]
		public Color BorderColor
		{
			get
			{
				if (this.a.IsEmpty)
				{
					return this.a.k().a().a(PanelColors.Border);
				}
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

		// Token: 0x06000DB9 RID: 3513 RVA: 0x0004F174 File Offset: 0x0004D374
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBorderColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000DBA RID: 3514 RVA: 0x0004F184 File Offset: 0x0004D384
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBorderColor()
		{
			this.BorderColor = Color.Empty;
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x0004F191 File Offset: 0x0004D391
		// (set) Token: 0x06000DBC RID: 3516 RVA: 0x0004F199 File Offset: 0x0004D399
		[Description("Indicates the style used to drag/drop the mdi tabs")]
		[DefaultValue(DockingStyleMode.VS2005)]
		public DockingStyleMode DockingStyleMode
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

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000DBD RID: 3517 RVA: 0x0004F1A2 File Offset: 0x0004D3A2
		// (set) Token: 0x06000DBE RID: 3518 RVA: 0x0004F1AA File Offset: 0x0004D3AA
		[Localizable(false)]
		[DefaultValue(InheritableBoolean.Default)]
		[Description("Determines whether mdi tab groups should be drawn using Theme colors and appearance.")]
		public InheritableBoolean UseThemes
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(InheritableBoolean), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.a.h();
				}
			}
		}

		// Token: 0x06000DBF RID: 3519 RVA: 0x0004F1E4 File Offset: 0x0004D3E4
		internal TabScrollButtons a()
		{
			if (this.a != TabScrollButtons.Default)
			{
				return this.a;
			}
			if (this.a() == PanelVisualStyle.VS2005)
			{
				return TabScrollButtons.UseContextMenu;
			}
			return TabScrollButtons.Automatic;
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x0004F204 File Offset: 0x0004D404
		internal bool b()
		{
			if (this.VisualStyle == PanelVisualStyle.Office2007)
			{
				return true;
			}
			bool flag;
			switch (this.UseThemes)
			{
			case InheritableBoolean.True:
				flag = true;
				break;
			case InheritableBoolean.False:
				flag = false;
				break;
			default:
				flag = this.a.UseThemes;
				break;
			}
			return flag && JNSG.a(this.a());
		}

		// Token: 0x06000DC1 RID: 3521 RVA: 0x0004F25B File Offset: 0x0004D45B
		internal PanelVisualStyle a()
		{
			if (this.a == PanelVisualStyle.UseDefault)
			{
				return this.a.VisualStyle;
			}
			return this.a;
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x0004F278 File Offset: 0x0004D478
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerialize()
		{
			return this.a != PanelVisualStyle.UseDefault || !this.c || this.a || this.a != TabScrollButtons.Default || !this.a.a() || this.a.ShouldSerialize() || this.a != StringTrimming.Character || this.a != 0 || this.a != MdiGroupOrientation.Horizontal || !this.b || this.a != new Size(0, 0) || this.a.ShouldSerialize();
		}

		// Token: 0x06000DC3 RID: 3523 RVA: 0x0004F318 File Offset: 0x0004D518
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Reset()
		{
			this.a = PanelVisualStyle.UseDefault;
			this.a.Reset();
			this.a.Reset();
			this.c = true;
			this.a = TabScrollButtons.Default;
			this.a.Reset();
			this.a = StringTrimming.Character;
			this.a = 0;
			this.a = MdiGroupOrientation.Horizontal;
			this.b = true;
			this.a = false;
			this.a = new Size(0, 0);
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x0004F38B File Offset: 0x0004D58B
		// (set) Token: 0x06000DC5 RID: 3525 RVA: 0x0004F393 File Offset: 0x0004D593
		[DefaultValue(false)]
		[Description("Determines whether tabs should draw the icon of the form in an MdiChildTab.")]
		[Localizable(true)]
		public bool UseFormIcons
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

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x0004F3AB File Offset: 0x0004D5AB
		// (set) Token: 0x06000DC7 RID: 3527 RVA: 0x0004F3B3 File Offset: 0x0004D5B3
		[Localizable(true)]
		[Description("The size used to draw images and icons on an Mdi tabs")]
		public Size ImageSize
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

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0004F3D0 File Offset: 0x0004D5D0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeImageSize()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x0004F3E0 File Offset: 0x0004D5E0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetImageSize()
		{
			this.ImageSize = new Size(0, 0);
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x0004F3EF File Offset: 0x0004D5EF
		// (set) Token: 0x06000DCB RID: 3531 RVA: 0x0004F3F7 File Offset: 0x0004D5F7
		[DefaultValue(true)]
		[Localizable(true)]
		[Description("Determines whether users can drag Mdi tabs to create new groups.")]
		public bool AllowDrag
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

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x0004F400 File Offset: 0x0004D600
		// (set) Token: 0x06000DCD RID: 3533 RVA: 0x0004F408 File Offset: 0x0004D608
		[DefaultValue(MdiGroupOrientation.Horizontal)]
		[Localizable(false)]
		[Description("Determines whether the tab groups are tiled horizontally or vertically within the client region of the Mdi parent form.")]
		public MdiGroupOrientation GroupOrientation
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(MdiGroupOrientation), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x0004F43D File Offset: 0x0004D63D
		// (set) Token: 0x06000DCF RID: 3535 RVA: 0x0004F445 File Offset: 0x0004D645
		[Description("Determines how text is trimmed in mdi tabs.")]
		[DefaultValue(StringTrimming.Character)]
		[Localizable(true)]
		public StringTrimming TabCaptionTrimming
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(StringTrimming), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x0004F47A File Offset: 0x0004D67A
		// (set) Token: 0x06000DD1 RID: 3537 RVA: 0x0004F482 File Offset: 0x0004D682
		[DefaultValue(0)]
		[Localizable(true)]
		[Description("Determines the maximum width for an mdi tab.")]
		public int MaxTabSize
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value < 0)
				{
					value = 0;
				}
				if (this.a != value)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000DD2 RID: 3538 RVA: 0x0004F4A1 File Offset: 0x0004D6A1
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Padding settings for all edges of an mdi child form.")]
		[Localizable(false)]
		public PanelPadding WindowPadding
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x0004F4A9 File Offset: 0x0004D6A9
		[Description("Settings used to draw the tab strip background of mdi tab groups.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle TabStripFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x0004F4B1 File Offset: 0x0004D6B1
		[Description("The UIStateStyles that holds the format styles used to draw the tabs of mdi tab groups in their different states.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIStateStyles TabStateStyles
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x0004F4B9 File Offset: 0x0004D6B9
		// (set) Token: 0x06000DD6 RID: 3542 RVA: 0x0004F4C1 File Offset: 0x0004D6C1
		[Description("Determines whether the close button is visible in Mdi tab groups.")]
		[DefaultValue(true)]
		[Localizable(true)]
		public bool ShowCloseButton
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
					this.b();
				}
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x0004F4D9 File Offset: 0x0004D6D9
		// (set) Token: 0x06000DD8 RID: 3544 RVA: 0x0004F4E1 File Offset: 0x0004D6E1
		[DefaultValue(TabScrollButtons.Default)]
		[Localizable(false)]
		[Description("Determines when scroll buttons are visible in an Mdi tab group.")]
		public TabScrollButtons ScrollButtons
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(TabScrollButtons), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000DD9 RID: 3545 RVA: 0x0004F516 File Offset: 0x0004D716
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000DDA RID: 3546 RVA: 0x0004F519 File Offset: 0x0004D719
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000DDB RID: 3547 RVA: 0x0004F51C File Offset: 0x0004D71C
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000DDC RID: 3548 RVA: 0x0004F520 File Offset: 0x0004D720
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.a = (PanelVisualStyle)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), typeof(PanelVisualStyle), PanelVisualStyle.UseDefault);
			this.a = (Size)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), typeof(Size), Size.Empty);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒾᓜᓎᒯᓘᓛᓖᒲᓌᓘᓗᓜ"), typeof(bool), false);
			this.b = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓕᓕᓘᓠᒭᓛᓊᓐ"), typeof(bool), true);
			this.a = (MdiGroupOrientation)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒰᓛᓘᓞᓙᒸᓛᓒᓎᓗᓝᓊᓝᓒᓘᓗ"), typeof(MdiGroupOrientation), MdiGroupOrientation.Horizontal);
			this.a = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒶᓊᓡᒽᓊᓋᒼᓒᓣᓎ"), typeof(int), 0);
			this.a = (TabScrollButtons)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓞᓝᓝᓘᓗᓜ"), typeof(TabScrollButtons), TabScrollButtons.Default);
			this.c = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒼᓑᓘᓠᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗ"), typeof(bool), true);
			this.a = (StringTrimming)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓊᓋᒬᓊᓙᓝᓒᓘᓗᒽᓛᓒᓖᓖᓒᓗᓐ"), typeof(StringTrimming), StringTrimming.Character);
			this.a = (DockingStyleMode)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒭᓘᓌᓔᓒᓗᓐᒼᓝᓢᓕᓎᒶᓘᓍᓎ"), typeof(DockingStyleMode), DockingStyleMode.VS2005);
			PropertyValue propertyValue = reader[global::a.a("ᒽᓊᓋᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.Reset();
			}
			propertyValue = reader[global::a.a("ᒽᓊᓋᒼᓝᓛᓒᓙᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			else
			{
				this.a.Reset();
			}
			propertyValue = reader[global::a.a("ᓀᓒᓗᓍᓘᓠᒹᓊᓍᓍᓒᓗᓐ")];
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
				return;
			}
			this.a.Reset();
		}

		// Token: 0x06000DDD RID: 3549 RVA: 0x0004F768 File Offset: 0x0004D968
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (!this.b)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒭᓛᓊᓐ"), this.b);
			}
			if (this.a != MdiGroupOrientation.Horizontal)
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒸᓛᓒᓎᓗᓝᓊᓝᓒᓘᓗ"), this.a);
			}
			if (this.a != DockingStyleMode.VS2005)
			{
				info.AddValue(global::a.a("ᒭᓘᓌᓔᓒᓗᓐᒼᓝᓢᓕᓎᒶᓘᓍᓎ"), this.a);
			}
			if (this.a != 0)
			{
				info.AddValue(global::a.a("ᒶᓊᓡᒽᓊᓋᒼᓒᓣᓎ"), this.a);
			}
			if (this.ShouldSerializeImageSize())
			{
				info.AddValue(global::a.a("ᒲᓖᓊᓐᓎᒼᓒᓣᓎ"), this.a);
			}
			if (this.a != TabScrollButtons.Default)
			{
				info.AddValue(global::a.a("ᒼᓌᓛᓘᓕᓕᒫᓞᓝᓝᓘᓗᓜ"), this.a);
			}
			if (!this.c)
			{
				info.AddValue(global::a.a("ᒼᓑᓘᓠᒬᓕᓘᓜᓎᒫᓞᓝᓝᓘᓗ"), this.c);
			}
			if (this.a != PanelVisualStyle.UseDefault)
			{
				info.AddValue(global::a.a("ᒿᓒᓜᓞᓊᓕᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a != StringTrimming.Character)
			{
				info.AddValue(global::a.a("ᒽᓊᓋᒬᓊᓙᓝᓒᓘᓗᒽᓛᓒᓖᓖᓒᓗᓐ"), this.a);
			}
			if (this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᒽᓊᓋᒼᓝᓊᓝᓎᒼᓝᓢᓕᓎᓜ"), this.a);
			}
			if (!this.a.a())
			{
				info.AddValue(global::a.a("ᒽᓊᓋᒼᓝᓛᓒᓙᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.a)
			{
				info.AddValue(global::a.a("ᒾᓜᓎᒯᓘᓛᓖᒲᓌᓘᓗᓜ"), this.a);
			}
			if (this.a.ShouldSerialize())
			{
				info.AddValue(global::a.a("ᓀᓒᓗᓍᓘᓠᒹᓊᓍᓍᓒᓗᓐ"), this.a);
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000DDE RID: 3550 RVA: 0x0004F93E File Offset: 0x0004DB3E
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000DDF RID: 3551 RVA: 0x0004F941 File Offset: 0x0004DB41
		void IFormatStyleOwner.PropertyChange()
		{
			this.b();
		}

		// Token: 0x040004DC RID: 1244
		private const StringTrimming _Deleted;

		// Token: 0x040004DD RID: 1245
		private Color a;

		// Token: 0x040004DE RID: 1246
		private PanelVisualStyle a;

		// Token: 0x040004DF RID: 1247
		private Size a;

		// Token: 0x040004E0 RID: 1248
		private bool a;

		// Token: 0x040004E1 RID: 1249
		private bool b;

		// Token: 0x040004E2 RID: 1250
		private MdiGroupOrientation a;

		// Token: 0x040004E3 RID: 1251
		private UIPanelManager a;

		// Token: 0x040004E4 RID: 1252
		private PanelPadding a;

		// Token: 0x040004E5 RID: 1253
		private UIFormatStyle a;

		// Token: 0x040004E6 RID: 1254
		private UIStateStyles a;

		// Token: 0x040004E7 RID: 1255
		private bool c;

		// Token: 0x040004E8 RID: 1256
		private TabScrollButtons a;

		// Token: 0x040004E9 RID: 1257
		private StringTrimming a;

		// Token: 0x040004EA RID: 1258
		private int a;

		// Token: 0x040004EB RID: 1259
		private DockingStyleMode a;

		// Token: 0x040004EC RID: 1260
		private InheritableBoolean a;
	}
}
