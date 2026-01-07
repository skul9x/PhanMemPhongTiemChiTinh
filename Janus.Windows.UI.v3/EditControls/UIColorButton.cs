using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Windows.Forms;
using Janus.Windows.UI;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.EditControls
{
	// Token: 0x02000168 RID: 360
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	public class UIColorButton : UIButton
	{
		// Token: 0x06001D8F RID: 7567 RVA: 0x000B9194 File Offset: 0x000B7394
		public UIColorButton()
		{
			if (Assembly.GetCallingAssembly() != base.GetType().Assembly)
			{
				base.b();
			}
			this.ButtonStyle = ButtonStyle.DropDown;
			this.a = new UIColorPicker();
			this.a.BorderStyle = Janus.Windows.UI.BorderStyle.None;
			this.a.SelectedColorChanged += this.a;
			this.a.MoreColorsButtonClick += this.b;
			this.a.AutomaticButtonClick += this.c;
			UIContextMenu uicontextMenu = new UIContextMenu();
			UICommand uicommand = new UICommand(global::a.a("ᒬᓘᓕᓘᓛᒹᓒᓌᓔᓎᓛ"));
			uicommand.CommandType = CommandType.ControlPopup;
			uicommand.Control = this.a;
			uicontextMenu.Commands.Add(uicommand);
			base.DropDownContextMenu = uicontextMenu;
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001D90 RID: 7568 RVA: 0x000B9293 File Offset: 0x000B7493
		// (set) Token: 0x06001D91 RID: 7569 RVA: 0x000B929B File Offset: 0x000B749B
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new ButtonStyle ButtonStyle
		{
			get
			{
				return base.ButtonStyle;
			}
			set
			{
				base.ButtonStyle = value;
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001D92 RID: 7570 RVA: 0x000B92A4 File Offset: 0x000B74A4
		// (set) Token: 0x06001D93 RID: 7571 RVA: 0x000B92AC File Offset: 0x000B74AC
		public new UIContextMenu DropDownContextMenu
		{
			get
			{
				return base.DropDownContextMenu;
			}
			set
			{
				base.DropDownContextMenu = value;
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001D94 RID: 7572 RVA: 0x000B92B5 File Offset: 0x000B74B5
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Reprsents the UIColorPicker associated with the button")]
		public UIColorPicker ColorPicker
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06001D95 RID: 7573 RVA: 0x000B92BD File Offset: 0x000B74BD
		// (set) Token: 0x06001D96 RID: 7574 RVA: 0x000B92C5 File Offset: 0x000B74C5
		[Description("Indicates whether the control should display an image.")]
		[DefaultValue(true)]
		public bool HasImage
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
					base.l();
				}
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06001D97 RID: 7575 RVA: 0x000B92DD File Offset: 0x000B74DD
		// (set) Token: 0x06001D98 RID: 7576 RVA: 0x000B92E5 File Offset: 0x000B74E5
		[DefaultValue("(none)")]
		[Description("Represents the Text of the button when the selected color is empty")]
		public string EmptyColorText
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
					base.l();
				}
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06001D99 RID: 7577 RVA: 0x000B9302 File Offset: 0x000B7502
		// (set) Token: 0x06001D9A RID: 7578 RVA: 0x000B930A File Offset: 0x000B750A
		[Description("Represents the selected color")]
		public Color SelectedColor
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
					this.OnSelectedColorChanged(EventArgs.Empty);
					this.a.SelectedColor = value;
					base.l();
				}
			}
		}

		// Token: 0x06001D9B RID: 7579 RVA: 0x000B933E File Offset: 0x000B753E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSelectedColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06001D9C RID: 7580 RVA: 0x000B934E File Offset: 0x000B754E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSelectedColor()
		{
			this.SelectedColor = Color.Empty;
		}

		// Token: 0x06001D9D RID: 7581 RVA: 0x000B935B File Offset: 0x000B755B
		private new void a(object A_1, EventArgs A_2)
		{
			this.SelectedColor = this.a.SelectedColor;
		}

		// Token: 0x06001D9E RID: 7582 RVA: 0x000B936E File Offset: 0x000B756E
		private void b(object A_1, EventArgs A_2)
		{
			this.DropDownContextMenu.Close();
			this.OnMoreColorsButtonClick(A_2);
		}

		// Token: 0x06001D9F RID: 7583 RVA: 0x000B9382 File Offset: 0x000B7582
		private void c(object A_1, EventArgs A_2)
		{
			this.OnAutomaticButtonClick(A_2);
		}

		// Token: 0x06001DA0 RID: 7584 RVA: 0x000B938C File Offset: 0x000B758C
		internal override void ResetColorScheme()
		{
			base.a(base.f());
			if (this.a != null)
			{
				this.a.VisualStyle = base.VisualStyle;
				this.a.Office2007ColorScheme = base.Office2007ColorScheme;
				this.a.Office2007CustomColor = base.Office2007CustomColor;
				this.a.UseThemes = base.UseThemes;
				this.a.VisualStyleManager = base.VisualStyleManager;
			}
			if (this.DropDownContextMenu != null)
			{
				this.DropDownContextMenu.VisualStyle = base.VisualStyle;
				this.DropDownContextMenu.Office2007CustomColor = base.Office2007CustomColor;
				this.DropDownContextMenu.Office2007ColorScheme = base.Office2007ColorScheme;
				if (base.UseThemes)
				{
					this.DropDownContextMenu.UseThemes = InheritableBoolean.True;
				}
				else
				{
					this.DropDownContextMenu.UseThemes = InheritableBoolean.False;
				}
				this.DropDownContextMenu.a(base.VisualStyleManager);
			}
			this.a.a(base.VisualStyle, base.e());
			base.l();
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06001DA1 RID: 7585 RVA: 0x000B948D File Offset: 0x000B768D
		// (set) Token: 0x06001DA2 RID: 7586 RVA: 0x000B9495 File Offset: 0x000B7695
		[Description("Indicates whether the text of the Button will be taken from the name of the Color")]
		[DefaultValue(true)]
		public bool UseColorName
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
					base.l();
				}
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001DA3 RID: 7587 RVA: 0x000B94AD File Offset: 0x000B76AD
		// (set) Token: 0x06001DA4 RID: 7588 RVA: 0x000B94B5 File Offset: 0x000B76B5
		[Localizable(true)]
		[Description("Represents the Color in the image that will be replaced for the selected color")]
		public Color ImageReplaceableColor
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
					base.l();
				}
			}
		}

		// Token: 0x06001DA5 RID: 7589 RVA: 0x000B94D2 File Offset: 0x000B76D2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeImageReplaceableColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x06001DA6 RID: 7590 RVA: 0x000B94E2 File Offset: 0x000B76E2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetImageReplaceableColor()
		{
			this.ImageReplaceableColor = Color.Empty;
		}

		// Token: 0x06001DA7 RID: 7591 RVA: 0x000B94F0 File Offset: 0x000B76F0
		protected override Size GetImageSize()
		{
			if (!this.a)
			{
				return Size.Empty;
			}
			if (!base.ImageSize.IsEmpty)
			{
				return base.ImageSize;
			}
			Size result = Size.Empty;
			if (base.Icon != null)
			{
				result = base.Icon.Size;
			}
			else if (base.Image != null)
			{
				result = base.Image.Size;
			}
			else if (base.ImageList != null)
			{
				int num = base.b(false, false);
				if (num >= 0)
				{
					result = base.ImageList.ImageSize;
				}
			}
			if (result.IsEmpty)
			{
				return new Size(16, 16);
			}
			return result;
		}

		// Token: 0x06001DA8 RID: 7592 RVA: 0x000B958C File Offset: 0x000B778C
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (this.DropDownContextMenu != null)
			{
				this.DropDownContextMenu.VisualStyle = this.ColorPicker.VisualStyle;
				if (!this.ColorPicker.UseThemes)
				{
					this.DropDownContextMenu.UseThemes = InheritableBoolean.False;
				}
				else
				{
					this.DropDownContextMenu.UseThemes = InheritableBoolean.True;
				}
			}
			base.OnMouseDown(e);
		}

		// Token: 0x06001DA9 RID: 7593 RVA: 0x000B95E8 File Offset: 0x000B77E8
		protected override void DrawImage(Graphics g, UIFormatStyle style)
		{
			if (this.d != Rectangle.Empty)
			{
				Image image = base.a(base.h(), base.i());
				int a_ = base.b(base.h(), base.i());
				if (image != null || base.Icon != null)
				{
					ImageAttributes imageAttributes = null;
					if (!this.ImageReplaceableColor.IsEmpty)
					{
						imageAttributes = new ImageAttributes();
						imageAttributes.SetRemapTable(new ColorMap[]
						{
							new ColorMap
							{
								NewColor = this.SelectedColor,
								OldColor = this.ImageReplaceableColor
							}
						}, ColorAdjustType.Bitmap);
					}
					JNSBD.a(g, base.Icon, image, a_, base.ImageList, this.d, base.Enabled, false, false, style.BackColor, base.VisualStyle, base.UseThemes, imageAttributes);
					if (imageAttributes != null)
					{
						imageAttributes.Dispose();
						return;
					}
				}
				else
				{
					Brush brush = new SolidBrush(this.a);
					g.FillRectangle(brush, this.d);
					JNSBD.a(g, Pens.Black, this.d);
				}
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001DAA RID: 7594 RVA: 0x000B96FC File Offset: 0x000B78FC
		protected override string ButtonText
		{
			get
			{
				if (this.b)
				{
					if (this.a.IsEmpty)
					{
						return this.a;
					}
					UIColorEntry uicolorEntry = this.a.ColorEntries[this.a];
					if (uicolorEntry != null)
					{
						return uicolorEntry.ColorName;
					}
				}
				return this.Text;
			}
		}

		// Token: 0x14000081 RID: 129
		// (add) Token: 0x06001DAB RID: 7595 RVA: 0x000B974C File Offset: 0x000B794C
		// (remove) Token: 0x06001DAC RID: 7596 RVA: 0x000B975F File Offset: 0x000B795F
		[Description("Event fired when the Automatic button is clicked")]
		public event EventHandler AutomaticButtonClick
		{
			add
			{
				base.Events.AddHandler(UIColorButton.a, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIColorButton.a, value);
			}
		}

		// Token: 0x06001DAD RID: 7597 RVA: 0x000B9774 File Offset: 0x000B7974
		protected virtual void OnAutomaticButtonClick(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIColorButton.a] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000082 RID: 130
		// (add) Token: 0x06001DAE RID: 7598 RVA: 0x000B97A2 File Offset: 0x000B79A2
		// (remove) Token: 0x06001DAF RID: 7599 RVA: 0x000B97B5 File Offset: 0x000B79B5
		[Description("Event fired when the MoreColors button is clicked.")]
		public event EventHandler MoreColorsButtonClick
		{
			add
			{
				base.Events.AddHandler(UIColorButton.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIColorButton.b, value);
			}
		}

		// Token: 0x06001DB0 RID: 7600 RVA: 0x000B97C8 File Offset: 0x000B79C8
		protected virtual void OnMoreColorsButtonClick(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIColorButton.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000083 RID: 131
		// (add) Token: 0x06001DB1 RID: 7601 RVA: 0x000B97F6 File Offset: 0x000B79F6
		// (remove) Token: 0x06001DB2 RID: 7602 RVA: 0x000B9809 File Offset: 0x000B7A09
		[Description("Event fired when the SelectedColor property has changed.")]
		public event EventHandler SelectedColorChanged
		{
			add
			{
				base.Events.AddHandler(UIColorButton.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(UIColorButton.c, value);
			}
		}

		// Token: 0x06001DB3 RID: 7603 RVA: 0x000B981C File Offset: 0x000B7A1C
		protected virtual void OnSelectedColorChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UIColorButton.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x04000CB0 RID: 3248
		private new UIColorPicker a;

		// Token: 0x04000CB1 RID: 3249
		private new bool a = true;

		// Token: 0x04000CB2 RID: 3250
		private new string a = global::a.a("ᒑᓗᓘᓗᓎᒒ");

		// Token: 0x04000CB3 RID: 3251
		private new Color a = Color.Empty;

		// Token: 0x04000CB4 RID: 3252
		private new bool b = true;

		// Token: 0x04000CB5 RID: 3253
		private new Color b = Color.Empty;

		// Token: 0x04000CB6 RID: 3254
		private new static readonly object a = new object();

		// Token: 0x04000CB7 RID: 3255
		private new static readonly object b = new object();

		// Token: 0x04000CB8 RID: 3256
		private static readonly object c = new object();
	}
}
