using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Janus.Windows.UI.Design;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.UI.StatusBar
{
	// Token: 0x02000108 RID: 264
	[TypeConverter(typeof(UIStatusBarPanelConverter))]
	public class UIStatusBarPanel : IFormatStyleOwner
	{
		// Token: 0x06001A76 RID: 6774 RVA: 0x000AB97B File Offset: 0x000A9B7B
		void IFormatStyleOwner.PropertyChange()
		{
			this.a();
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001A77 RID: 6775 RVA: 0x000AB983 File Offset: 0x000A9B83
		Control IFormatStyleOwner.Owner
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001A78 RID: 6776 RVA: 0x000AB988 File Offset: 0x000A9B88
		public UIStatusBarPanel()
		{
		}

		// Token: 0x06001A79 RID: 6777 RVA: 0x000ABA64 File Offset: 0x000A9C64
		public UIStatusBarPanel(string text)
		{
			this.b = text;
		}

		// Token: 0x06001A7A RID: 6778 RVA: 0x000ABB48 File Offset: 0x000A9D48
		public UIStatusBarPanel(string text, int imageIndex)
		{
			this.b = text;
			this.a = imageIndex;
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001A7B RID: 6779 RVA: 0x000ABC30 File Offset: 0x000A9E30
		// (set) Token: 0x06001A7C RID: 6780 RVA: 0x000ABC38 File Offset: 0x000A9E38
		[Description("Represents the color of the border around a the panel. This property works only when the control is not painted using Windows XP Visual Stlyes.")]
		public Color BorderColor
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
					this.a();
				}
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06001A7D RID: 6781 RVA: 0x000ABC55 File Offset: 0x000A9E55
		// (set) Token: 0x06001A7E RID: 6782 RVA: 0x000ABC5D File Offset: 0x000A9E5D
		[Description("Represents the key used to identify the panel in a collection")]
		public string Key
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

		// Token: 0x06001A7F RID: 6783 RVA: 0x000ABC68 File Offset: 0x000A9E68
		internal string a()
		{
			if (this.a == StatusBarPanelType.Item)
			{
				return this.b;
			}
			if (this.a == StatusBarPanelType.ToggleKeyState)
			{
				if (!this.a)
				{
					return this.d;
				}
				if (this.c.Length > 0)
				{
					return this.c;
				}
				switch (this.ToggleKeyValue)
				{
				case ToggleKeyValue.NumLock:
					return global::a.a("ᒷᒾᒶ");
				case ToggleKeyValue.CapsLock:
					return global::a.a("ᒬᒪᒹᒼ");
				case ToggleKeyValue.Insert:
					return global::a.a("ᒸᒿᒻ");
				case ToggleKeyValue.ScrollLock:
					return global::a.a("ᒼᒬᒻᒵ");
				}
			}
			return global::a.a("");
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001A80 RID: 6784 RVA: 0x000ABD06 File Offset: 0x000A9F06
		// (set) Token: 0x06001A81 RID: 6785 RVA: 0x000ABD0E File Offset: 0x000A9F0E
		[Localizable(true)]
		[Description("Represents the text displayed for this panel.")]
		[DefaultValue("")]
		public string Text
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.b != value)
				{
					this.b = value;
					this.a();
				}
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06001A82 RID: 6786 RVA: 0x000ABD3A File Offset: 0x000A9F3A
		// (set) Token: 0x06001A83 RID: 6787 RVA: 0x000ABD42 File Offset: 0x000A9F42
		[Description("Specifyng which toggle key the StatusBarPanel will monitor its state.")]
		[DefaultValue(ToggleKeyValue.CapsLock)]
		public ToggleKeyValue ToggleKeyValue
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
					if (this.a != null && this.a.a != null)
					{
						this.a.a.d();
					}
				}
			}
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x000ABD79 File Offset: 0x000A9F79
		internal bool a()
		{
			return this.a;
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x000ABD81 File Offset: 0x000A9F81
		internal void a(bool A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				if (this.a != null)
				{
					this.a();
				}
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001A86 RID: 6790 RVA: 0x000ABDA1 File Offset: 0x000A9FA1
		// (set) Token: 0x06001A87 RID: 6791 RVA: 0x000ABDA9 File Offset: 0x000A9FA9
		[DefaultValue("")]
		[Description("Specifies the Text of the panel when the assigned toggle key is on.")]
		public string ToggleKeyOnText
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
					if (this.PanelType == StatusBarPanelType.ToggleKeyState)
					{
						this.a();
					}
				}
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001A88 RID: 6792 RVA: 0x000ABDCF File Offset: 0x000A9FCF
		// (set) Token: 0x06001A89 RID: 6793 RVA: 0x000ABDD7 File Offset: 0x000A9FD7
		[Description("Specifies the Text of the panel when the assigned toggle key is off.")]
		[DefaultValue("")]
		public string ToggleKeyOffText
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
					if (this.a == StatusBarPanelType.ToggleKeyState)
					{
						this.a();
					}
				}
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001A8A RID: 6794 RVA: 0x000ABDFD File Offset: 0x000A9FFD
		// (set) Token: 0x06001A8B RID: 6795 RVA: 0x000ABE08 File Offset: 0x000AA008
		[DefaultValue(StatusBarPanelType.Item)]
		[Description("Indicates the type of the panel.")]
		public StatusBarPanelType PanelType
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(StatusBarPanelType), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					if (this.a != null && this.a != null)
					{
						this.a.a.b(this);
					}
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001A8C RID: 6796 RVA: 0x000ABE69 File Offset: 0x000AA069
		// (set) Token: 0x06001A8D RID: 6797 RVA: 0x000ABE71 File Offset: 0x000AA071
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageIndexConverter))]
		[Description("Represents the index of the image in the ImageList associated with this panel.")]
		[Localizable(true)]
		[DefaultValue(-1)]
		[Editor(typeof(ImageIndexEditor), typeof(UITypeEditor))]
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
					this.e = global::a.a("");
					this.a();
				}
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06001A8E RID: 6798 RVA: 0x000ABE99 File Offset: 0x000AA099
		// (set) Token: 0x06001A8F RID: 6799 RVA: 0x000ABEA1 File Offset: 0x000AA0A1
		[Localizable(true)]
		[Editor(typeof(ImageKeyEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[Description("Represents the key accessor for the image in the ImageList associated with this panel.")]
		[TypeConverter(typeof(Janus.Windows.UI.Design.ImageKeyConverter))]
		public string ImageKey
		{
			get
			{
				return this.e;
			}
			set
			{
				if (value == null)
				{
					value = global::a.a("");
				}
				if (this.e != value)
				{
					this.e = value;
					this.a = -1;
					this.a();
				}
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06001A90 RID: 6800 RVA: 0x000ABED4 File Offset: 0x000AA0D4
		// (set) Token: 0x06001A91 RID: 6801 RVA: 0x000ABEDC File Offset: 0x000AA0DC
		[Editor(typeof(ImageEditor), typeof(UITypeEditor))]
		[Description("The image that is displayed on the panel.")]
		[Localizable(true)]
		[DefaultValue(null)]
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
					this.a();
				}
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06001A92 RID: 6802 RVA: 0x000ABEF4 File Offset: 0x000AA0F4
		// (set) Token: 0x06001A93 RID: 6803 RVA: 0x000ABEFC File Offset: 0x000AA0FC
		[Localizable(true)]
		[DefaultValue("")]
		[Description("The text that is shown when the mouse hovers over this panel.")]
		public string ToolTipText
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001A94 RID: 6804 RVA: 0x000ABF05 File Offset: 0x000AA105
		// (set) Token: 0x06001A95 RID: 6805 RVA: 0x000ABF0D File Offset: 0x000AA10D
		[Description("The icon that is displayed on the panel.")]
		[DefaultValue(null)]
		[Localizable(true)]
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
					this.a();
				}
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001A96 RID: 6806 RVA: 0x000ABF25 File Offset: 0x000AA125
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The format style properties used to draw the panel.")]
		public UIFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new UIFormatStyle(this);
				}
				return this.a;
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001A97 RID: 6807 RVA: 0x000ABF41 File Offset: 0x000AA141
		[Description("Represent the format style used to draw the panels when the mouse is over them.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public UIFormatStyle HotFormatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new UIFormatStyle(this);
				}
				return this.b;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001A98 RID: 6808 RVA: 0x000ABF5D File Offset: 0x000AA15D
		// (set) Token: 0x06001A99 RID: 6809 RVA: 0x000ABF65 File Offset: 0x000AA165
		[Description("Represents the System.Windows.Forms.Control associated with this panel.")]
		[Editor(typeof(StatusControlEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		public Control Control
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null && this.a != null)
					{
						this.a.a.b(this);
					}
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001A9A RID: 6810 RVA: 0x000ABF9E File Offset: 0x000AA19E
		// (set) Token: 0x06001A9B RID: 6811 RVA: 0x000ABFA8 File Offset: 0x000AA1A8
		[Description("Specifies the current position of the progress bar")]
		[DefaultValue(null)]
		[Localizable(true)]
		public int ProgressBarValue
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					if (value > this.d || value < this.c)
					{
						throw new Exception(global::a.a("ᒐ") + value.ToString() + global::a.a("ᒐᒉᓒᓜᒉᓒᓜᒉᓗᓘᓝᒉᓊᒉᓟᓊᓕᓒᓍᒉᓟᓊᓕᓞᓎᒉᓏᓘᓛᒉᒐᒹᓛᓘᓐᓛᓎᓜᓜᒫᓊᓛᒿᓊᓕᓞᓎᒐᒗᒉᒐᒹᓛᓘᓐᓛᓎᓜᓜᒫᓊᓛᒿᓊᓕᓞᓎᒐᒉᓜᓑᓘᓞᓕᓍᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒐᒹᓛᓘᓐᓛᓎᓜᓜᒫᓊᓛᒶᓒᓗᒿᓊᓕᓞᓎᒐᒉᓊᓗᓍᒉᒐᒹᓛᓘᓐᓛᓎᓜᓜᒶᓊᓡᒿᓊᓕᓞᓎᒐᒗ"));
					}
					this.b = value;
					if (this.a != null)
					{
						this.a.a.Invalidate(this.c);
						this.a.a.Update();
					}
				}
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001A9C RID: 6812 RVA: 0x000AC02B File Offset: 0x000AA22B
		// (set) Token: 0x06001A9D RID: 6813 RVA: 0x000AC034 File Offset: 0x000AA234
		[Description("Specifies the minimum value of the progress bar")]
		[DefaultValue(0)]
		[Localizable(true)]
		public int ProgressBarMinValue
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					if (value > this.d)
					{
						this.d = value;
					}
					this.c = value;
					if (this.a != null)
					{
						this.a.a.Invalidate(this.c);
						this.a.a.Update();
					}
				}
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06001A9E RID: 6814 RVA: 0x000AC08F File Offset: 0x000AA28F
		// (set) Token: 0x06001A9F RID: 6815 RVA: 0x000AC098 File Offset: 0x000AA298
		[Localizable(true)]
		[Description("Specifies the maximum value of the progress bar")]
		[DefaultValue(100)]
		public int ProgressBarMaxValue
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					if (value < this.c)
					{
						this.c = value;
					}
					this.d = value;
					if (this.ProgressBarValue > this.d)
					{
						this.ProgressBarValue = this.d;
					}
					this.b();
				}
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06001AA0 RID: 6816 RVA: 0x000AC0E5 File Offset: 0x000AA2E5
		// (set) Token: 0x06001AA1 RID: 6817 RVA: 0x000AC0ED File Offset: 0x000AA2ED
		[DefaultValue(true)]
		[Localizable(true)]
		[Description("Indicates whether a border is drawn around the group.")]
		public bool DrawBorder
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
					this.b();
				}
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06001AA2 RID: 6818 RVA: 0x000AC105 File Offset: 0x000AA305
		// (set) Token: 0x06001AA3 RID: 6819 RVA: 0x000AC10D File Offset: 0x000AA30D
		[DefaultValue(10)]
		[Description("Represents the minimum width of the status bar panel whithin the UIStatusBar control.")]
		[Localizable(true)]
		public int MinWidth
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
					this.a();
				}
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06001AA4 RID: 6820 RVA: 0x000AC125 File Offset: 0x000AA325
		// (set) Token: 0x06001AA5 RID: 6821 RVA: 0x000AC12D File Offset: 0x000AA32D
		[DefaultValue(100)]
		[Localizable(true)]
		[Description("Represents the width of the status bar panel whithin the UIStatusBar control.")]
		public int Width
		{
			get
			{
				return this.f;
			}
			set
			{
				if (this.f != value)
				{
					this.f = value;
					this.a();
				}
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06001AA6 RID: 6822 RVA: 0x000AC145 File Offset: 0x000AA345
		// (set) Token: 0x06001AA7 RID: 6823 RVA: 0x000AC14D File Offset: 0x000AA34D
		[Localizable(true)]
		[Description("Indicates the alignment of the text and icons whithin the status bar panel.")]
		[DefaultValue(HorizontalAlignment.Left)]
		public HorizontalAlignment Alignment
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
					this.a();
				}
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06001AA8 RID: 6824 RVA: 0x000AC165 File Offset: 0x000AA365
		// (set) Token: 0x06001AA9 RID: 6825 RVA: 0x000AC16D File Offset: 0x000AA36D
		[Description("Indicates whether the status bar panel is autosized.")]
		[Localizable(false)]
		[DefaultValue(StatusBarPanelAutoSize.None)]
		public StatusBarPanelAutoSize AutoSize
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
					this.a();
				}
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06001AAA RID: 6826 RVA: 0x000AC185 File Offset: 0x000AA385
		// (set) Token: 0x06001AAB RID: 6827 RVA: 0x000AC18D File Offset: 0x000AA38D
		[Description("Indicates whether the panel is visible or hidded.")]
		[DefaultValue(true)]
		[Localizable(true)]
		public bool Visible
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
					this.a();
				}
			}
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x000AC1A5 File Offset: 0x000AA3A5
		internal bool b()
		{
			return this.d;
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x000AC1AD File Offset: 0x000AA3AD
		internal void b(bool A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.b();
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06001AAE RID: 6830 RVA: 0x000AC1C5 File Offset: 0x000AA3C5
		[Browsable(false)]
		public Rectangle Bounds
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x000AC1CD File Offset: 0x000AA3CD
		private void a()
		{
			if (this.a != null)
			{
				this.a.a();
			}
		}

		// Token: 0x06001AB0 RID: 6832 RVA: 0x000AC1E2 File Offset: 0x000AA3E2
		private void b()
		{
			if (this.a != null)
			{
				this.a.a.Invalidate(this.c);
			}
		}

		// Token: 0x04000B17 RID: 2839
		private Color a = Color.Empty;

		// Token: 0x04000B18 RID: 2840
		private string a = global::a.a("");

		// Token: 0x04000B19 RID: 2841
		private string b = global::a.a("");

		// Token: 0x04000B1A RID: 2842
		private ToggleKeyValue a = ToggleKeyValue.CapsLock;

		// Token: 0x04000B1B RID: 2843
		private bool a;

		// Token: 0x04000B1C RID: 2844
		private string c = global::a.a("");

		// Token: 0x04000B1D RID: 2845
		private string d = global::a.a("");

		// Token: 0x04000B1E RID: 2846
		private StatusBarPanelType a;

		// Token: 0x04000B1F RID: 2847
		private int a = -1;

		// Token: 0x04000B20 RID: 2848
		private string e = global::a.a("");

		// Token: 0x04000B21 RID: 2849
		private Image a;

		// Token: 0x04000B22 RID: 2850
		private string f = global::a.a("");

		// Token: 0x04000B23 RID: 2851
		private Icon a;

		// Token: 0x04000B24 RID: 2852
		private UIFormatStyle a;

		// Token: 0x04000B25 RID: 2853
		private UIFormatStyle b;

		// Token: 0x04000B26 RID: 2854
		private Control a;

		// Token: 0x04000B27 RID: 2855
		private int b;

		// Token: 0x04000B28 RID: 2856
		private int c;

		// Token: 0x04000B29 RID: 2857
		private int d = 100;

		// Token: 0x04000B2A RID: 2858
		private bool b = true;

		// Token: 0x04000B2B RID: 2859
		private int e = 10;

		// Token: 0x04000B2C RID: 2860
		internal int f = 100;

		// Token: 0x04000B2D RID: 2861
		private HorizontalAlignment a;

		// Token: 0x04000B2E RID: 2862
		private StatusBarPanelAutoSize a = StatusBarPanelAutoSize.None;

		// Token: 0x04000B2F RID: 2863
		private bool c = true;

		// Token: 0x04000B30 RID: 2864
		private bool d;

		// Token: 0x04000B31 RID: 2865
		internal Rectangle a = Rectangle.Empty;

		// Token: 0x04000B32 RID: 2866
		internal Rectangle b = Rectangle.Empty;

		// Token: 0x04000B33 RID: 2867
		internal Rectangle c = Rectangle.Empty;

		// Token: 0x04000B34 RID: 2868
		internal UIStatusBarPanelCollection a;
	}
}
