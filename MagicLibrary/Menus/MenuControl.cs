using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Common;
using Crownwood.Magic.Controls;
using Crownwood.Magic.Win32;
using Microsoft.Win32;

namespace Crownwood.Magic.Menus
{
	// Token: 0x02000088 RID: 136
	[DefaultEvent("PopupSelected")]
	[Designer(typeof(MenuControlDesigner))]
	[ToolboxBitmap(typeof(MenuControl))]
	[DefaultProperty("MenuCommands")]
	public class MenuControl : ContainerControl, IMessageFilter
	{
		// Token: 0x14000045 RID: 69
		// (add) Token: 0x06000762 RID: 1890 RVA: 0x000244D1 File Offset: 0x000234D1
		// (remove) Token: 0x06000763 RID: 1891 RVA: 0x000244EA File Offset: 0x000234EA
		public event CommandHandler Selected;

		// Token: 0x14000046 RID: 70
		// (add) Token: 0x06000764 RID: 1892 RVA: 0x00024503 File Offset: 0x00023503
		// (remove) Token: 0x06000765 RID: 1893 RVA: 0x0002451C File Offset: 0x0002351C
		public event CommandHandler Deselected;

		// Token: 0x06000766 RID: 1894 RVA: 0x00024538 File Offset: 0x00023538
		static MenuControl()
		{
			MenuControl._menuImages = ResourceHelper.LoadBitmapStrip(Type.GetType("Crownwood.Magic.Menus.MenuControl"), "Crownwood.Magic.Resources.ImagesMenuControl.bmp", new Size(16, 16), new Point(0, 0));
			MenuControl._supportsLayered = (OSFeature.Feature.GetVersionPresent(OSFeature.LayeredWindows) != null);
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x00024594 File Offset: 0x00023594
		public MenuControl()
		{
			this._trackItem = -1;
			this._oldFocus = IntPtr.Zero;
			this._minButton = null;
			this._popupMenu = null;
			this._activeChild = null;
			this._closeButton = null;
			this._controlLPen = null;
			this._mdiContainer = null;
			this._restoreButton = null;
			this._controlLBrush = null;
			this._chevronStartCommand = null;
			this._animateFirst = true;
			this._exitLoop = false;
			this._selected = false;
			this._multiLine = false;
			this._mouseOver = false;
			this._defaultFont = true;
			this._manualFocus = false;
			this._drawUpwards = false;
			this._plainAsBlock = false;
			this._clientSubclass = null;
			this._ignoreMouseMove = false;
			this._deselectReset = true;
			this._expandAllTogether = true;
			this._rememberExpansion = true;
			this._highlightInfrequent = true;
			this._dismissTransfer = false;
			this._style = VisualStyle.IDE;
			this._direction = Direction.Horizontal;
			this._menuCommands = new MenuCommandCollection();
			this.Dock = DockStyle.Top;
			this.Cursor = System.Windows.Forms.Cursors.Arrow;
			this._animateTime = 100;
			this._animate = Animate.System;
			this._animateStyle = Animation.System;
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, true);
			base.SetStyle(ControlStyles.Selectable, false);
			this._menuCommands.Cleared += this.OnCollectionCleared;
			this._menuCommands.Inserted += this.OnCollectionInserted;
			this._menuCommands.Removed += this.OnCollectionRemoved;
			SystemEvents.UserPreferenceChanged += this.OnPreferenceChanged;
			this.DefineColors();
			this.DefineFont(SystemInformation.MenuFont);
			base.TabStop = false;
			base.Height = this._rowHeight;
			Application.AddMessageFilter(this);
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00024750 File Offset: 0x00023750
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				SystemEvents.UserPreferenceChanged -= this.OnPreferenceChanged;
			}
			base.Dispose(disposing);
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x00024770 File Offset: 0x00023770
		[Category("Behaviour")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public MenuCommandCollection MenuCommands
		{
			get
			{
				return this._menuCommands;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x00024788 File Offset: 0x00023788
		// (set) Token: 0x0600076B RID: 1899 RVA: 0x0002479F File Offset: 0x0002379F
		[Category("Appearance")]
		public VisualStyle Style
		{
			get
			{
				return this._style;
			}
			set
			{
				if (this._style != value)
				{
					this._style = value;
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x000247C0 File Offset: 0x000237C0
		// (set) Token: 0x0600076D RID: 1901 RVA: 0x000247D7 File Offset: 0x000237D7
		public override Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				if (value != base.Font)
				{
					this._defaultFont = (value == SystemInformation.MenuFont);
					this.DefineFont(value);
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x00024804 File Offset: 0x00023804
		// (set) Token: 0x0600076F RID: 1903 RVA: 0x0002481C File Offset: 0x0002381C
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				if (value != base.BackColor)
				{
					this._defaultBackColor = (value == SystemColors.Control);
					base.BackColor = value;
					this._backBrush = new SolidBrush(base.BackColor);
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x0002486C File Offset: 0x0002386C
		private bool ShouldSerializeBackColor()
		{
			return this.BackColor != SystemColors.Control;
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000771 RID: 1905 RVA: 0x00024890 File Offset: 0x00023890
		// (set) Token: 0x06000772 RID: 1906 RVA: 0x000248A7 File Offset: 0x000238A7
		[Category("Appearance")]
		public Color TextColor
		{
			get
			{
				return this._textColor;
			}
			set
			{
				if (value != this._textColor)
				{
					this._textColor = value;
					this._defaultTextColor = (value == SystemColors.MenuText);
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x000248DC File Offset: 0x000238DC
		private bool ShouldSerializeTextColor()
		{
			return this._textColor != SystemColors.MenuText;
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000774 RID: 1908 RVA: 0x00024900 File Offset: 0x00023900
		// (set) Token: 0x06000775 RID: 1909 RVA: 0x00024917 File Offset: 0x00023917
		[Category("Appearance")]
		public Color HighlightBackColor
		{
			get
			{
				return this._highlightBackColor;
			}
			set
			{
				if (value != this._highlightBackColor)
				{
					this._defaultHighlightBackColor = (value == SystemColors.Highlight);
					this.DefineHighlightBackColors(value);
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000776 RID: 1910 RVA: 0x0002494C File Offset: 0x0002394C
		private bool ShouldSerializeHighlightBackColor()
		{
			return this._highlightBackColor != SystemColors.Highlight;
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x00024970 File Offset: 0x00023970
		// (set) Token: 0x06000778 RID: 1912 RVA: 0x00024987 File Offset: 0x00023987
		[Category("Appearance")]
		public Color HighlightTextColor
		{
			get
			{
				return this._highlightTextColor;
			}
			set
			{
				if (value != this._highlightTextColor)
				{
					this._highlightTextColor = value;
					this._defaultHighlightTextColor = (value == SystemColors.MenuText);
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000779 RID: 1913 RVA: 0x000249BC File Offset: 0x000239BC
		private bool ShouldSerializeHighlightTextColor()
		{
			return this._highlightTextColor != SystemColors.HighlightText;
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x000249E0 File Offset: 0x000239E0
		// (set) Token: 0x0600077B RID: 1915 RVA: 0x000249F7 File Offset: 0x000239F7
		[Category("Appearance")]
		public Color SelectedBackColor
		{
			get
			{
				return this._selectedBackColor;
			}
			set
			{
				if (value != this._selectedBackColor)
				{
					this.DefineSelectedBackColors(value);
					this._defaultSelectedBackColor = (value == SystemColors.Control);
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600077C RID: 1916 RVA: 0x00024A2C File Offset: 0x00023A2C
		private bool ShouldSerializeSelectedBackColor()
		{
			return this._selectedBackColor != SystemColors.Control;
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x00024A50 File Offset: 0x00023A50
		// (set) Token: 0x0600077E RID: 1918 RVA: 0x00024A67 File Offset: 0x00023A67
		[Category("Appearance")]
		public Color SelectedTextColor
		{
			get
			{
				return this._selectedTextColor;
			}
			set
			{
				if (value != this._selectedTextColor)
				{
					this._selectedTextColor = value;
					this._defaultSelectedTextColor = (value == SystemColors.MenuText);
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600077F RID: 1919 RVA: 0x00024A9C File Offset: 0x00023A9C
		private bool ShouldSerializeSelectedTextColor()
		{
			return this._selectedTextColor != SystemColors.MenuText;
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x00024AC0 File Offset: 0x00023AC0
		// (set) Token: 0x06000781 RID: 1921 RVA: 0x00024AD7 File Offset: 0x00023AD7
		[Category("Appearance")]
		public Color PlainSelectedTextColor
		{
			get
			{
				return this._plainSelectedTextColor;
			}
			set
			{
				if (value != this._plainSelectedTextColor)
				{
					this._plainSelectedTextColor = value;
					this._defaultPlainSelectedTextColor = (value == SystemColors.ActiveCaptionText);
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x00024B0C File Offset: 0x00023B0C
		private bool ShouldSerializePlainSelectedTextColor()
		{
			return this._plainSelectedTextColor != SystemColors.ActiveCaptionText;
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x00024B30 File Offset: 0x00023B30
		// (set) Token: 0x06000784 RID: 1924 RVA: 0x00024B47 File Offset: 0x00023B47
		[DefaultValue(false)]
		[Category("Appearance")]
		public bool PlainAsBlock
		{
			get
			{
				return this._plainAsBlock;
			}
			set
			{
				if (this._plainAsBlock != value)
				{
					this._plainAsBlock = value;
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x00024B68 File Offset: 0x00023B68
		// (set) Token: 0x06000786 RID: 1926 RVA: 0x00024B7F File Offset: 0x00023B7F
		[Category("Appearance")]
		[DefaultValue(false)]
		public bool MultiLine
		{
			get
			{
				return this._multiLine;
			}
			set
			{
				if (this._multiLine != value)
				{
					this._multiLine = value;
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x00024BA0 File Offset: 0x00023BA0
		// (set) Token: 0x06000788 RID: 1928 RVA: 0x00024BB7 File Offset: 0x00023BB7
		[Category("Appearance")]
		public Direction Direction
		{
			get
			{
				return this._direction;
			}
			set
			{
				if (this._direction != value)
				{
					this._direction = value;
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x00024BD8 File Offset: 0x00023BD8
		// (set) Token: 0x0600078A RID: 1930 RVA: 0x00024BEF File Offset: 0x00023BEF
		[DefaultValue(true)]
		[Category("Behaviour")]
		public bool RememberExpansion
		{
			get
			{
				return this._rememberExpansion;
			}
			set
			{
				this._rememberExpansion = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x00024BF8 File Offset: 0x00023BF8
		// (set) Token: 0x0600078C RID: 1932 RVA: 0x00024C0F File Offset: 0x00023C0F
		[DefaultValue(true)]
		[Category("Behaviour")]
		public bool ExpandAllTogether
		{
			get
			{
				return this._expandAllTogether;
			}
			set
			{
				this._expandAllTogether = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x00024C18 File Offset: 0x00023C18
		// (set) Token: 0x0600078E RID: 1934 RVA: 0x00024C2F File Offset: 0x00023C2F
		[DefaultValue(true)]
		[Category("Behaviour")]
		public bool DeselectReset
		{
			get
			{
				return this._deselectReset;
			}
			set
			{
				this._deselectReset = value;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x00024C38 File Offset: 0x00023C38
		// (set) Token: 0x06000790 RID: 1936 RVA: 0x00024C4F File Offset: 0x00023C4F
		[DefaultValue(true)]
		[Category("Behaviour")]
		public bool HighlightInfrequent
		{
			get
			{
				return this._highlightInfrequent;
			}
			set
			{
				this._highlightInfrequent = value;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x00024C58 File Offset: 0x00023C58
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x00024C70 File Offset: 0x00023C70
		public override DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				base.Dock = value;
				switch (value)
				{
				case DockStyle.None:
					this._direction = Direction.Horizontal;
					break;
				case DockStyle.Top:
				case DockStyle.Bottom:
					base.Height = 0;
					this._direction = Direction.Horizontal;
					break;
				case DockStyle.Left:
				case DockStyle.Right:
					base.Width = 0;
					this._direction = Direction.Vertical;
					break;
				}
				this.Recalculate();
				base.Invalidate();
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x00024CD8 File Offset: 0x00023CD8
		// (set) Token: 0x06000794 RID: 1940 RVA: 0x00024CEF File Offset: 0x00023CEF
		[DefaultValue(typeof(Animate), "System")]
		[Category("Animate")]
		public Animate Animate
		{
			get
			{
				return this._animate;
			}
			set
			{
				this._animate = value;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x00024CF8 File Offset: 0x00023CF8
		// (set) Token: 0x06000796 RID: 1942 RVA: 0x00024D0F File Offset: 0x00023D0F
		[Category("AnimateTime")]
		public int AnimateTime
		{
			get
			{
				return this._animateTime;
			}
			set
			{
				this._animateTime = value;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x00024D18 File Offset: 0x00023D18
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x00024D2F File Offset: 0x00023D2F
		[Category("AnimateStyle")]
		public Animation AnimateStyle
		{
			get
			{
				return this._animateStyle;
			}
			set
			{
				this._animateStyle = value;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000799 RID: 1945 RVA: 0x00024D38 File Offset: 0x00023D38
		// (set) Token: 0x0600079A RID: 1946 RVA: 0x00024D50 File Offset: 0x00023D50
		[Category("Behaviour")]
		[DefaultValue(null)]
		public Form MdiContainer
		{
			get
			{
				return this._mdiContainer;
			}
			set
			{
				if (this._mdiContainer != value)
				{
					if (this._mdiContainer != null)
					{
						this._clientSubclass.ReleaseHandle();
						this._clientSubclass = null;
						this._mdiContainer.MdiChildActivate -= this.OnMdiChildActivate;
						this.RemovePendantButtons();
					}
					this._mdiContainer = value;
					if (this._mdiContainer != null)
					{
						this.CreatePendantButtons();
						foreach (object obj in this._mdiContainer.Controls)
						{
							Control control = (Control)obj;
							MdiClient mdiClient = control as MdiClient;
							if (mdiClient != null)
							{
								this._clientSubclass = new MenuControl.MdiClientSubclass();
								this._clientSubclass.AssignHandle(mdiClient.Handle);
							}
						}
						this._mdiContainer.MdiChildActivate += this.OnMdiChildActivate;
					}
				}
			}
		}

		// Token: 0x0600079B RID: 1947 RVA: 0x00024E48 File Offset: 0x00023E48
		protected void DefineColors()
		{
			this._defaultTextColor = true;
			this._defaultHighlightTextColor = true;
			this._defaultSelectedTextColor = true;
			this._defaultPlainSelectedTextColor = true;
			this._textColor = SystemColors.MenuText;
			this._highlightTextColor = SystemColors.MenuText;
			this._selectedTextColor = SystemColors.MenuText;
			this._plainSelectedTextColor = SystemColors.ActiveCaptionText;
			this._defaultBackColor = true;
			this._defaultHighlightBackColor = true;
			this._defaultSelectedBackColor = true;
			base.BackColor = SystemColors.Control;
			this._backBrush = new SolidBrush(base.BackColor);
			this._highlightBackColor = SystemColors.Highlight;
			this.DefineHighlightBackColors(SystemColors.Highlight);
			this.DefineSelectedBackColors(SystemColors.Control);
		}

		// Token: 0x0600079C RID: 1948 RVA: 0x00024EF0 File Offset: 0x00023EF0
		public void ResetColors()
		{
			this.BackColor = SystemColors.Control;
			this.TextColor = SystemColors.MenuText;
			this.HighlightBackColor = SystemColors.Highlight;
			this.HighlightTextColor = SystemColors.MenuText;
			this.SelectedBackColor = SystemColors.Control;
			this.SelectedTextColor = SystemColors.MenuText;
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00024F40 File Offset: 0x00023F40
		protected void DefineFont(Font newFont)
		{
			base.Font = newFont;
			this._breadthGap = this.Font.Height / 3 + 1;
			this._rowWidth = (this._rowHeight = this.Font.Height + this._breadthGap * 2 + 1);
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00024F8E File Offset: 0x00023F8E
		protected void DefineSelectedBackColors(Color baseColor)
		{
			this._selectedBackColor = baseColor;
			this._controlLPen = new Pen(Color.FromArgb(200, baseColor));
			this._controlLBrush = new SolidBrush(Color.FromArgb(200, baseColor));
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00024FC4 File Offset: 0x00023FC4
		protected void DefineHighlightBackColors(Color baseColor)
		{
			this._highlightBackColor = baseColor;
			if (this._defaultHighlightBackColor)
			{
				this._highlightBackDark = SystemColors.Highlight;
				this._highlightBackLight = Color.FromArgb(70, this._highlightBackDark);
			}
			else
			{
				this._highlightBackDark = ControlPaint.Dark(baseColor);
				this._highlightBackLight = baseColor;
			}
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x00025013 File Offset: 0x00024013
		public virtual void OnSelected(MenuCommand mc)
		{
			if (this.Selected != null)
			{
				this.Selected(mc);
			}
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00025029 File Offset: 0x00024029
		public virtual void OnDeselected(MenuCommand mc)
		{
			if (this.Deselected != null)
			{
				this.Deselected(mc);
			}
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0002503F File Offset: 0x0002403F
		protected void OnCollectionCleared()
		{
			this.Deselect();
			this.RemoveItemTracking();
			this.Recalculate();
			base.Invalidate();
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x0002505C File Offset: 0x0002405C
		protected void OnCollectionInserted(int index, object value)
		{
			MenuCommand menuCommand = value as MenuCommand;
			menuCommand.PropertyChanged += this.OnCommandChanged;
			this.Deselect();
			this.RemoveItemTracking();
			this.Recalculate();
			base.Invalidate();
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0002509A File Offset: 0x0002409A
		protected void OnCollectionRemoved(int index, object value)
		{
			this.Deselect();
			this.RemoveItemTracking();
			this.Recalculate();
			base.Invalidate();
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x000250B4 File Offset: 0x000240B4
		protected void OnCommandChanged(MenuCommand item, MenuCommand.Property prop)
		{
			this.Recalculate();
			base.Invalidate();
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x000250C4 File Offset: 0x000240C4
		protected void OnMdiChildActivate(object sender, EventArgs e)
		{
			if (this._activeChild != null)
			{
				this._activeChild.SizeChanged -= this.OnMdiChildSizeChanged;
			}
			this._activeChild = this._mdiContainer.ActiveMdiChild;
			if (this._activeChild != null)
			{
				this._activeChild.SizeChanged += this.OnMdiChildSizeChanged;
			}
			this.Recalculate();
			base.Invalidate();
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x0002512C File Offset: 0x0002412C
		protected void OnMdiChildSizeChanged(object sender, EventArgs e)
		{
			if (this._activeChild.WindowState == FormWindowState.Maximized)
			{
				this.Recalculate();
				base.Invalidate();
			}
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00025148 File Offset: 0x00024148
		protected void OnMdiMin(object sender, EventArgs e)
		{
			if (this._activeChild != null)
			{
				this._activeChild.WindowState = FormWindowState.Minimized;
				this.Recalculate();
				base.Invalidate();
			}
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x0002516A File Offset: 0x0002416A
		protected void OnMdiRestore(object sender, EventArgs e)
		{
			if (this._activeChild != null)
			{
				this._activeChild.WindowState = FormWindowState.Normal;
				this.Recalculate();
				base.Invalidate();
			}
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x0002518C File Offset: 0x0002418C
		protected void OnMdiClose(object sender, EventArgs e)
		{
			if (this._activeChild != null)
			{
				this._activeChild.Close();
				this.Recalculate();
				base.Invalidate();
			}
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x000251B0 File Offset: 0x000241B0
		protected void CreatePendantButtons()
		{
			this._minButton = new InertButton(MenuControl._menuImages, 0);
			this._restoreButton = new InertButton(MenuControl._menuImages, 1);
			this._closeButton = new InertButton(MenuControl._menuImages, 2);
			this._minButton.Size = new Size(16, 16);
			this._restoreButton.Size = new Size(16, 16);
			this._closeButton.Size = new Size(16, 16);
			this._minButton.Location = new Point(-16, -16);
			this._restoreButton.Location = new Point(-16, -16);
			this._closeButton.Location = new Point(-16, -16);
			this._minButton.Click += this.OnMdiMin;
			this._restoreButton.Click += this.OnMdiRestore;
			this._closeButton.Click += this.OnMdiClose;
			base.Controls.AddRange(new Control[]
			{
				this._minButton,
				this._restoreButton,
				this._closeButton
			});
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x000252DC File Offset: 0x000242DC
		protected void RemovePendantButtons()
		{
			this._minButton.Click -= this.OnMdiMin;
			this._restoreButton.Click -= this.OnMdiRestore;
			this._closeButton.Click -= this.OnMdiClose;
			ControlHelper.Remove(base.Controls, this._minButton);
			ControlHelper.Remove(base.Controls, this._restoreButton);
			ControlHelper.Remove(base.Controls, this._closeButton);
			this._minButton.Dispose();
			this._restoreButton.Dispose();
			this._closeButton.Dispose();
			this._minButton = null;
			this._restoreButton = null;
			this._closeButton = null;
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00025398 File Offset: 0x00024398
		protected override void OnEnabledChanged(EventArgs e)
		{
			base.OnEnabledChanged(e);
			if (!base.Enabled && this._selected)
			{
				if (this._popupMenu != null)
				{
					this._popupMenu.Dismiss();
					this._popupMenu = null;
				}
				this.Deselect();
				this._drawUpwards = false;
				this.SimulateReturnFocus();
			}
			this.RemoveItemTracking();
			base.Invalidate();
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x000253F5 File Offset: 0x000243F5
		internal void OnWM_MOUSEDOWN(POINT screenPos)
		{
			User32.ScreenToClient(base.Handle, ref screenPos);
			this.OnProcessMouseDown(screenPos.x, screenPos.y);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x00025419 File Offset: 0x00024419
		protected override void OnMouseDown(MouseEventArgs e)
		{
			this.OnProcessMouseDown(e.X, e.Y);
			base.OnMouseDown(e);
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x00025434 File Offset: 0x00024434
		protected void OnProcessMouseDown(int xPos, int yPos)
		{
			Point pt = new Point(xPos, yPos);
			for (int i = 0; i < this._drawCommands.Count; i++)
			{
				DrawCommand drawCommand = this._drawCommands[i] as DrawCommand;
				if (drawCommand.SelectRect.Contains(pt) && drawCommand.Enabled)
				{
					if (this._selected)
					{
						if (this._trackItem == i && this._popupMenu != null)
						{
							this._popupMenu.Dismiss();
							this._popupMenu = null;
						}
					}
					else
					{
						this._selected = true;
						this._drawUpwards = false;
						if (this._trackItem != i)
						{
							this._trackItem = this.SwitchTrackingItem(this._trackItem, i);
						}
						else
						{
							this.DrawCommand(this._trackItem, true);
						}
						if (drawCommand.Chevron || drawCommand.MenuCommand.MenuCommands.Count > 0)
						{
							User32.PostMessage(base.Handle, this.WM_OPERATEMENU, 1U, 0U);
						}
					}
					break;
				}
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x00025530 File Offset: 0x00024530
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (this._trackItem != -1 && this._selected && this._popupMenu == null)
			{
				this.Deselect();
				this._drawUpwards = false;
				this.DrawCommand(this._trackItem, true);
				this.SimulateReturnFocus();
			}
			base.OnMouseUp(e);
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x0002557D File Offset: 0x0002457D
		internal void OnWM_MOUSEMOVE(POINT screenPos)
		{
			User32.ScreenToClient(base.Handle, ref screenPos);
			this.OnProcessMouseMove(screenPos.x, screenPos.y);
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x000255A1 File Offset: 0x000245A1
		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (this._ignoreMouseMove)
			{
				this._ignoreMouseMove = false;
			}
			else
			{
				this.OnProcessMouseMove(e.X, e.Y);
			}
			base.OnMouseMove(e);
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x000255D0 File Offset: 0x000245D0
		protected void OnProcessMouseMove(int xPos, int yPos)
		{
			if (this._ignoreMouseMove)
			{
				this._ignoreMouseMove = false;
			}
			else
			{
				if (!this._mouseOver)
				{
					TRACKMOUSEEVENTS trackmouseevents = default(TRACKMOUSEEVENTS);
					trackmouseevents.cbSize = 16U;
					trackmouseevents.dwFlags = 2U;
					trackmouseevents.hWnd = base.Handle;
					trackmouseevents.dwHoverTime = 0U;
					User32.TrackMouseEvent(ref trackmouseevents);
					this._mouseOver = true;
				}
				Form form = base.FindForm();
				if (form != null && form.ContainsFocus)
				{
					Point pt = new Point(xPos, yPos);
					int i;
					for (i = 0; i < this._drawCommands.Count; i++)
					{
						DrawCommand drawCommand = this._drawCommands[i] as DrawCommand;
						if (drawCommand.SelectRect.Contains(pt) && drawCommand.Enabled)
						{
							if (this._trackItem != i)
							{
								if (this._selected)
								{
									if (this._popupMenu != null)
									{
										this._dismissTransfer = true;
										this._popupMenu.Dismiss();
										this._drawUpwards = false;
									}
									this._trackItem = this.SwitchTrackingItem(this._trackItem, i);
									if (drawCommand.Chevron || drawCommand.MenuCommand.MenuCommands.Count > 0)
									{
										User32.PostMessage(base.Handle, this.WM_OPERATEMENU, 1U, 0U);
									}
								}
								else
								{
									this._trackItem = this.SwitchTrackingItem(this._trackItem, i);
								}
							}
							break;
						}
					}
					if (!this._selected && i == this._drawCommands.Count && !this._manualFocus)
					{
						this._trackItem = this.SwitchTrackingItem(this._trackItem, -1);
					}
				}
			}
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x0002576B File Offset: 0x0002476B
		protected override void OnMouseLeave(EventArgs e)
		{
			this._mouseOver = false;
			if (!this._manualFocus && this._trackItem != -1 && !this._selected)
			{
				this._trackItem = this.SwitchTrackingItem(this._trackItem, -1);
			}
			base.OnMouseLeave(e);
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x000257A7 File Offset: 0x000247A7
		protected override void OnResize(EventArgs e)
		{
			this.Recalculate();
			base.Invalidate();
			base.OnResize(e);
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x000257BC File Offset: 0x000247BC
		internal void DrawSelectionUpwards()
		{
			if (this._trackItem != -1 && this._selected)
			{
				this._drawUpwards = true;
				this.DrawCommand(this._trackItem, true);
			}
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x000257E3 File Offset: 0x000247E3
		protected void Deselect()
		{
			this._animateFirst = true;
			this._selected = false;
			if (this._deselectReset)
			{
				this.SetAllCommandsExpansion(this._menuCommands, false);
			}
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00025808 File Offset: 0x00024808
		protected void Recalculate()
		{
			int num;
			if (this._direction == Direction.Horizontal)
			{
				num = base.Width;
			}
			else
			{
				num = base.Height;
			}
			if (num > 0)
			{
				int num2 = 0;
				int num3 = 0;
				this._drawCommands = new ArrayList();
				int num4 = 6;
				int height = base.Height;
				int num5 = 0;
				num -= num4 + 12;
				bool flag = num2 == 0 && this._activeChild != null;
				if (flag && !this._multiLine && this._activeChild.WindowState != FormWindowState.Maximized)
				{
					flag = false;
				}
				int num6 = 0;
				int num7 = 0;
				int num8 = 0;
				int num9 = 0;
				if (flag)
				{
					num -= 55;
					bool popupStyle = this._style == VisualStyle.IDE;
					int borderWidth = (this._style == VisualStyle.IDE) ? 1 : 2;
					this._minButton.PopupStyle = popupStyle;
					this._restoreButton.PopupStyle = popupStyle;
					this._closeButton.PopupStyle = popupStyle;
					this._minButton.BorderWidth = borderWidth;
					this._restoreButton.BorderWidth = borderWidth;
					this._closeButton.BorderWidth = borderWidth;
					if (this._direction == Direction.Horizontal)
					{
						num6 = base.Width - 3 - 16;
						num7 = 3;
						num8 = -16;
					}
					else
					{
						num6 = 3;
						num7 = base.Height - 3 - 16;
						num9 = -16;
					}
				}
				this._chevronStartCommand = null;
				using (Graphics graphics = base.CreateGraphics())
				{
					int num10 = 0;
					foreach (object obj in this._menuCommands)
					{
						MenuCommand menuCommand = (MenuCommand)obj;
						menuCommand.OnUpdate(EventArgs.Empty);
						if (menuCommand.Visible)
						{
							int num11;
							if (menuCommand.Text == "-")
							{
								num11 = 15;
							}
							else
							{
								num11 = num4 + (int)graphics.MeasureString(menuCommand.Text, this.Font).Width + 1;
							}
							Rectangle rectangle;
							if (this._direction == Direction.Horizontal)
							{
								rectangle = new Rectangle(num5, this._rowHeight * num2, num11, this._rowHeight);
							}
							else
							{
								rectangle = new Rectangle(this._rowWidth * num2, num5, this._rowWidth, num11);
							}
							num5 += num11;
							num3++;
							if (num5 > num && num3 > 1)
							{
								if (!this._multiLine)
								{
									if (num10 <= this._trackItem)
									{
										this.RemoveItemTracking();
									}
									this._chevronStartCommand = menuCommand;
									if (this._direction == Direction.Horizontal)
									{
										rectangle.Y = 0;
										rectangle.Width = num4 + 12;
										rectangle.X = base.Width - rectangle.Width;
										rectangle.Height = this._rowHeight;
										num6 -= rectangle.Width;
									}
									else
									{
										rectangle.X = 0;
										rectangle.Height = num4 + 12;
										rectangle.Y = base.Height - (num4 + 12);
										rectangle.Width = this._rowWidth;
										num7 -= rectangle.Height;
									}
									this._drawCommands.Add(new DrawCommand(rectangle));
									break;
								}
								num2++;
								num3 = 1;
								num5 = num11;
								if (this._direction == Direction.Horizontal)
								{
									rectangle.X = 0;
									rectangle.Y += this._rowHeight;
								}
								else
								{
									rectangle.X += this._rowWidth;
									rectangle.Y = 0;
								}
								if (flag && num2 == 1)
								{
									num += 51;
								}
							}
							Rectangle selectRect = rectangle;
							if (this._style == VisualStyle.IDE)
							{
								if (this._direction == Direction.Horizontal)
								{
									selectRect.Height -= 5;
								}
								else
								{
									selectRect.Width -= this._breadthGap;
								}
							}
							this._drawCommands.Add(new DrawCommand(menuCommand, rectangle, selectRect));
							num10++;
						}
					}
				}
				if (flag)
				{
					if (this._activeChild.WindowState == FormWindowState.Maximized)
					{
						if (!this._minButton.Visible)
						{
							this._minButton.Show();
							this._restoreButton.Show();
							this._closeButton.Show();
						}
						this._minButton.Enabled = this._activeChild.MinimizeBox;
						this._closeButton.Location = new Point(num6, num7);
						num6 += num8;
						num7 += num9;
						this._restoreButton.Location = new Point(num6, num7);
						num6 += num8;
						num7 += num9;
						this._minButton.Location = new Point(num6, num7);
					}
					else if (this._minButton.Visible)
					{
						this._minButton.Hide();
						this._restoreButton.Hide();
						this._closeButton.Hide();
					}
				}
				else if (this._minButton != null && this._minButton.Visible)
				{
					this._minButton.Hide();
					this._restoreButton.Hide();
					this._closeButton.Hide();
				}
				if (this._direction == Direction.Horizontal)
				{
					int num12 = (num2 + 1) * this._rowHeight;
					if (base.Height != num12)
					{
						base.Height = num12;
					}
				}
				else
				{
					int num13 = (num2 + 1) * this._rowWidth;
					if (base.Width != num13)
					{
						base.Width = num13;
					}
				}
			}
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00025D5C File Offset: 0x00024D5C
		protected void DrawCommand(int drawItem, bool tracked)
		{
			using (Graphics graphics = base.CreateGraphics())
			{
				this.DrawSingleCommand(graphics, this._drawCommands[drawItem] as DrawCommand, tracked);
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00025DB4 File Offset: 0x00024DB4
		internal void DrawSingleCommand(Graphics g, DrawCommand dc, bool tracked)
		{
			Rectangle drawRect = dc.DrawRect;
			MenuCommand menuCommand = dc.MenuCommand;
			Rectangle rect = drawRect;
			rect.Width += 4;
			rect.Height += 4;
			g.FillRectangle(this._backBrush, rect);
			if (!dc.Separator)
			{
				Rectangle rectangle;
				if (dc.Chevron)
				{
					rectangle = new Rectangle(drawRect.Left + 3, drawRect.Top + 1, drawRect.Width - 6, drawRect.Height - 2);
				}
				else
				{
					rectangle = new Rectangle(drawRect.Left + 3, drawRect.Top + 3, drawRect.Width - 6, drawRect.Height - 6);
				}
				if (dc.Enabled && tracked)
				{
					Rectangle rect2;
					if (this._direction == Direction.Horizontal)
					{
						rect2 = new Rectangle(rectangle.Left - 2, rectangle.Top - 1, rectangle.Width + 4, rectangle.Height + 1);
					}
					else if (!dc.Chevron)
					{
						rect2 = new Rectangle(rectangle.Left, rectangle.Top - 2, rectangle.Width - 2, rectangle.Height + 4);
					}
					else
					{
						rect2 = rectangle;
					}
					switch (this._style)
					{
					case VisualStyle.IDE:
						if (this._selected)
						{
							g.FillRectangle(Brushes.White, rect2);
							g.FillRectangle(this._controlLBrush, rect2);
							Color color = Color.FromArgb(64, 0, 0, 0);
							Color color2 = Color.FromArgb(48, 0, 0, 0);
							Color color3 = Color.FromArgb(0, 0, 0, 0);
							int num = rect2.Right + 1;
							int bottom = rect2.Bottom;
							if (this._drawUpwards && this._direction == Direction.Horizontal)
							{
								using (Pen pen = new Pen(ControlPaint.Dark(this._selectedBackColor)))
								{
									g.DrawRectangle(pen, rect2);
								}
								if (dc.SubMenu)
								{
									int top = rect2.Top;
									int num2 = rect2.Left + 4;
									int num3 = rect2.Bottom + 1;
									int num4 = rect2.Left + 4;
									int num5 = rect2.Width + 1;
									int num6 = 4;
									Brush brush;
									Brush brush2;
									Brush brush3;
									Brush brush4;
									if (MenuControl._supportsLayered)
									{
										brush = new LinearGradientBrush(new Point(num, 9999), new Point(num + 4, 9999), color2, color3);
										brush2 = new LinearGradientBrush(new Point(num4 + 4, num3 - 4), new Point(num4, num3 + num6), color, color3);
										brush3 = new LinearGradientBrush(new Point(num4 + num5 - 4 - 2, num3 - 4 - 2), new Point(num4 + num5, num3 + num6), color, color3);
										brush4 = new LinearGradientBrush(new Point(9999, num3), new Point(9999, num3 + num6), color2, color3);
									}
									else
									{
										brush = new SolidBrush(SystemColors.ControlDark);
										brush2 = brush;
										brush4 = brush;
										brush3 = brush;
									}
									g.FillRectangle(brush, new Rectangle(num, top, 4, bottom - top + 1));
									g.FillRectangle(brush2, num4, num3, 4, num6);
									g.FillRectangle(brush3, num4 + num5 - 4, num3, 4, num6);
									g.FillRectangle(brush4, num4 + 4, num3, num5 - 8, num6);
									if (MenuControl._supportsLayered)
									{
										brush.Dispose();
										brush2.Dispose();
										brush4.Dispose();
										brush3.Dispose();
									}
									else
									{
										brush.Dispose();
									}
								}
							}
							else
							{
								using (Pen pen2 = new Pen(ControlPaint.Dark(this._selectedBackColor)))
								{
									g.DrawRectangle(pen2, rect2);
								}
								if (dc.SubMenu)
								{
									if (this._direction == Direction.Horizontal)
									{
										g.DrawLine(Pens.White, rect2.Left, rect2.Bottom, rect2.Right, rect2.Bottom);
										g.DrawLine(this._controlLPen, rect2.Left, rect2.Bottom, rect2.Right, rect2.Bottom);
										int num7 = rect2.Top + 4;
										Brush brush5;
										if (MenuControl._supportsLayered && this._style == VisualStyle.IDE)
										{
											using (LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new Point(num - 4, num7 + 4), new Point(num + 4, num7), color, color3))
											{
												g.FillRectangle(linearGradientBrush, new Rectangle(num, num7, 4, 4));
												num7 += 4;
											}
											brush5 = new LinearGradientBrush(new Point(num, 9999), new Point(num + 4, 9999), color2, color3);
										}
										else
										{
											brush5 = new SolidBrush(SystemColors.ControlDark);
										}
										g.FillRectangle(brush5, new Rectangle(num, num7, 4, bottom - num7));
										brush5.Dispose();
									}
									else
									{
										g.DrawLine(Pens.White, rect2.Right, rect2.Top, rect2.Right, rect2.Bottom);
										g.DrawLine(this._controlLPen, rect2.Right, rect2.Top, rect2.Right, rect2.Bottom);
										int num8 = rect2.Left + 4;
										Brush brush6;
										if (MenuControl._supportsLayered && this._style == VisualStyle.IDE)
										{
											using (LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(new Point(num8 + 4, bottom + 1 - 4), new Point(num8, bottom + 1 + 4), color, color3))
											{
												g.FillRectangle(linearGradientBrush2, new Rectangle(num8, bottom + 1, 4, 4));
												num8 += 4;
											}
											brush6 = new LinearGradientBrush(new Point(9999, bottom + 1), new Point(9999, bottom + 1 + 4), color2, color3);
										}
										else
										{
											brush6 = new SolidBrush(SystemColors.ControlDark);
										}
										g.FillRectangle(brush6, new Rectangle(num8, bottom + 1, bottom - num8 - 4, 4));
										brush6.Dispose();
									}
								}
							}
						}
						else
						{
							using (Pen pen3 = new Pen(this._highlightBackDark))
							{
								g.FillRectangle(Brushes.White, rect2);
								using (SolidBrush solidBrush = new SolidBrush(this._highlightBackLight))
								{
									g.FillRectangle(solidBrush, rect2);
									g.DrawRectangle(pen3, rect2);
								}
							}
						}
						break;
					case VisualStyle.Plain:
						if (this._plainAsBlock)
						{
							using (SolidBrush solidBrush2 = new SolidBrush(this._highlightBackDark))
							{
								g.FillRectangle(solidBrush2, drawRect);
							}
						}
						else if (this._selected)
						{
							using (Pen pen4 = new Pen(ControlPaint.LightLight(this.BackColor)))
							{
								using (Pen pen5 = new Pen(ControlPaint.DarkDark(this.BackColor)))
								{
									g.DrawLine(pen5, rect2.Left, rect2.Bottom, rect2.Left, rect2.Top);
									g.DrawLine(pen5, rect2.Left, rect2.Top, rect2.Right, rect2.Top);
									g.DrawLine(pen4, rect2.Right, rect2.Top, rect2.Right, rect2.Bottom);
									g.DrawLine(pen4, rect2.Right, rect2.Bottom, rect2.Left, rect2.Bottom);
								}
							}
						}
						else
						{
							using (Pen pen6 = new Pen(ControlPaint.LightLight(this.BackColor)))
							{
								using (Pen pen7 = new Pen(ControlPaint.DarkDark(this.BackColor)))
								{
									g.DrawLine(pen6, rect2.Left, rect2.Bottom, rect2.Left, rect2.Top);
									g.DrawLine(pen6, rect2.Left, rect2.Top, rect2.Right, rect2.Top);
									g.DrawLine(pen7, rect2.Right, rect2.Top, rect2.Right, rect2.Bottom);
									g.DrawLine(pen7, rect2.Right, rect2.Bottom, rect2.Left, rect2.Bottom);
								}
							}
						}
						break;
					}
				}
				if (dc.Chevron)
				{
					int num9 = drawRect.Top;
					int num10 = drawRect.X + (drawRect.Width - 12) / 2;
					if (this._selected)
					{
						num10++;
						num9++;
					}
					g.DrawImage(MenuControl._menuImages.Images[3], num10, num9);
				}
				else
				{
					StringFormat stringFormat = new StringFormat();
					stringFormat.FormatFlags = (StringFormatFlags.NoWrap | StringFormatFlags.NoClip);
					stringFormat.Alignment = StringAlignment.Center;
					stringFormat.LineAlignment = StringAlignment.Center;
					stringFormat.HotkeyPrefix = HotkeyPrefix.Show;
					if (this._direction == Direction.Vertical)
					{
						stringFormat.FormatFlags |= StringFormatFlags.DirectionVertical;
					}
					if (dc.Enabled && base.Enabled)
					{
						if (tracked && this._style == VisualStyle.Plain && this._plainAsBlock)
						{
							if (this._selected)
							{
								rectangle.X += 2;
								rectangle.Y += 2;
							}
							using (SolidBrush solidBrush3 = new SolidBrush(this._plainSelectedTextColor))
							{
								g.DrawString(menuCommand.Text, this.Font, solidBrush3, rectangle, stringFormat);
							}
						}
						else if (this._selected && tracked)
						{
							using (SolidBrush solidBrush4 = new SolidBrush(this._selectedTextColor))
							{
								g.DrawString(menuCommand.Text, this.Font, solidBrush4, rectangle, stringFormat);
							}
						}
						else if (tracked)
						{
							using (SolidBrush solidBrush5 = new SolidBrush(this._highlightTextColor))
							{
								g.DrawString(menuCommand.Text, this.Font, solidBrush5, rectangle, stringFormat);
							}
						}
						else
						{
							using (SolidBrush solidBrush6 = new SolidBrush(this._textColor))
							{
								g.DrawString(menuCommand.Text, this.Font, solidBrush6, rectangle, stringFormat);
							}
						}
					}
					else
					{
						Rectangle r = rectangle;
						r.Offset(1, 1);
						g.DrawString(menuCommand.Text, this.Font, Brushes.White, r, stringFormat);
						using (SolidBrush solidBrush7 = new SolidBrush(SystemColors.GrayText))
						{
							g.DrawString(menuCommand.Text, this.Font, solidBrush7, rectangle, stringFormat);
						}
					}
				}
			}
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0002698C File Offset: 0x0002598C
		protected void DrawAllCommands(Graphics g)
		{
			for (int i = 0; i < this._drawCommands.Count; i++)
			{
				DrawCommand dc = this._drawCommands[i] as DrawCommand;
				this.DrawSingleCommand(g, dc, i == this._trackItem);
			}
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x000269D4 File Offset: 0x000259D4
		protected int SwitchTrackingItem(int oldItem, int newItem)
		{
			using (Graphics graphics = base.CreateGraphics())
			{
				if (oldItem != -1)
				{
					DrawCommand drawCommand = this._drawCommands[oldItem] as DrawCommand;
					this.DrawSingleCommand(graphics, this._drawCommands[oldItem] as DrawCommand, false);
					if (drawCommand.MenuCommand != null)
					{
						this.OnDeselected(drawCommand.MenuCommand);
					}
				}
				this._trackItem = newItem;
				if (this._trackItem != -1)
				{
					DrawCommand drawCommand2 = this._drawCommands[this._trackItem] as DrawCommand;
					this.DrawSingleCommand(graphics, this._drawCommands[this._trackItem] as DrawCommand, true);
					if (drawCommand2.MenuCommand != null)
					{
						this.OnSelected(drawCommand2.MenuCommand);
					}
				}
				this.DrawAllCommands(graphics);
			}
			return this._trackItem;
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x00026AC0 File Offset: 0x00025AC0
		protected void RemoveItemTracking()
		{
			if (this._trackItem != -1)
			{
				DrawCommand drawCommand = this._drawCommands[this._trackItem] as DrawCommand;
				if (drawCommand.MenuCommand != null)
				{
					this.OnDeselected(drawCommand.MenuCommand);
				}
				this._trackItem = -1;
			}
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00026B08 File Offset: 0x00025B08
		internal void OperateSubMenu(DrawCommand dc, bool selectFirst, bool trackRemove)
		{
			if (!base.IsDisposed)
			{
				Rectangle drawRect = dc.DrawRect;
				Point screenPos;
				if (this._style == VisualStyle.IDE)
				{
					if (this._direction == Direction.Horizontal)
					{
						screenPos = base.PointToScreen(new Point(dc.DrawRect.Left + 1, drawRect.Bottom - 3 - 2));
					}
					else
					{
						screenPos = base.PointToScreen(new Point(dc.DrawRect.Right - this._breadthGap, drawRect.Top + 2 - 1));
					}
				}
				else if (this._direction == Direction.Horizontal)
				{
					screenPos = base.PointToScreen(new Point(dc.DrawRect.Left + 1, drawRect.Bottom));
				}
				else
				{
					screenPos = base.PointToScreen(new Point(dc.DrawRect.Right, drawRect.Top));
				}
				Point aboveScreenPos;
				if (this._style == VisualStyle.IDE)
				{
					if (this._direction == Direction.Horizontal)
					{
						aboveScreenPos = base.PointToScreen(new Point(dc.DrawRect.Left + 1, drawRect.Top + this._breadthGap + 3 - 1));
					}
					else
					{
						aboveScreenPos = base.PointToScreen(new Point(dc.DrawRect.Right - this._breadthGap, drawRect.Bottom + 3 + 1));
					}
				}
				else if (this._direction == Direction.Horizontal)
				{
					aboveScreenPos = base.PointToScreen(new Point(dc.DrawRect.Left + 1, drawRect.Top));
				}
				else
				{
					aboveScreenPos = base.PointToScreen(new Point(dc.DrawRect.Right, drawRect.Bottom));
				}
				int borderGap;
				if (this._direction == Direction.Horizontal)
				{
					borderGap = dc.DrawRect.Width - 2;
				}
				else
				{
					borderGap = dc.DrawRect.Height - 2;
				}
				this._popupMenu = new PopupMenu();
				this._popupMenu.Style = this.Style;
				int num = 0;
				this._popupMenu.RememberExpansion = this._rememberExpansion;
				this._popupMenu.HighlightInfrequent = this._highlightInfrequent;
				if (!this._defaultSelectedBackColor)
				{
					this._popupMenu.BackColor = this._selectedBackColor;
				}
				if (!this._defaultSelectedTextColor)
				{
					this._popupMenu.TextColor = this._selectedTextColor;
				}
				if (!this._defaultHighlightTextColor)
				{
					this._popupMenu.HighlightTextColor = this._highlightTextColor;
				}
				if (!this._defaultHighlightBackColor)
				{
					this._popupMenu.HighlightColor = this._highlightBackColor;
				}
				if (!this._defaultFont)
				{
					this._popupMenu.Font = base.Font;
				}
				this._popupMenu.Animate = this._animate;
				this._popupMenu.AnimateStyle = this._animateStyle;
				this._popupMenu.AnimateTime = this._animateTime;
				MenuCommand menuCommand2;
				if (dc.Chevron)
				{
					MenuCommandCollection menuCommandCollection = new MenuCommandCollection();
					bool flag = false;
					foreach (object obj in this._menuCommands)
					{
						MenuCommand menuCommand = (MenuCommand)obj;
						if (!flag && menuCommand == this._chevronStartCommand)
						{
							flag = true;
						}
						if (flag)
						{
							menuCommandCollection.Add(menuCommand);
						}
					}
					menuCommand2 = this._popupMenu.TrackPopup(screenPos, aboveScreenPos, this._direction, menuCommandCollection, borderGap, selectFirst, this, this._animateFirst, ref num);
				}
				else
				{
					dc.MenuCommand.OnPopupStart();
					this._popupMenu.ShowInfrequent = dc.MenuCommand.MenuCommands.ShowInfrequent;
					menuCommand2 = this._popupMenu.TrackPopup(screenPos, aboveScreenPos, this._direction, dc.MenuCommand.MenuCommands, borderGap, selectFirst, this, this._animateFirst, ref num);
				}
				this._animateFirst = false;
				if (this._expandAllTogether && this.AnythingExpanded(this._menuCommands))
				{
					this.SetAllCommandsExpansion(this._menuCommands, true);
				}
				if (num == 0)
				{
					this._mouseOver = false;
					if (!this._dismissTransfer)
					{
						this.Deselect();
						this._drawUpwards = false;
						if (!base.IsDisposed)
						{
							if (trackRemove)
							{
								this._trackItem = this.SwitchTrackingItem(this._trackItem, -1);
							}
							else if (this._trackItem != -1)
							{
								this.DrawCommand(this._trackItem, true);
							}
						}
					}
					else
					{
						this._dismissTransfer = false;
					}
				}
				if (!dc.Chevron)
				{
					dc.MenuCommand.OnPopupEnd();
				}
				Application.DoEvents();
				this._popupMenu = null;
				if (num != 0)
				{
					if (num < 0)
					{
						this.ProcessMoveLeft(true);
					}
					else
					{
						this.ProcessMoveRight(true);
					}
					this._ignoreMouseMove = true;
				}
				else if (menuCommand2 != null)
				{
					if (this._manualFocus)
					{
						this.SimulateReturnFocus();
					}
					menuCommand2.OnClick(EventArgs.Empty);
				}
			}
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x00026FB4 File Offset: 0x00025FB4
		protected bool AnythingExpanded(MenuCommandCollection mcc)
		{
			foreach (object obj in mcc)
			{
				MenuCommand menuCommand = (MenuCommand)obj;
				if (menuCommand.MenuCommands.ShowInfrequent)
				{
					return true;
				}
				if (this.AnythingExpanded(menuCommand.MenuCommands))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x00027038 File Offset: 0x00026038
		protected void SetAllCommandsExpansion(MenuCommandCollection mcc, bool show)
		{
			foreach (object obj in mcc)
			{
				MenuCommand menuCommand = (MenuCommand)obj;
				menuCommand.MenuCommands.ShowInfrequent = show;
				this.SetAllCommandsExpansion(menuCommand.MenuCommands, show);
			}
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x000270AC File Offset: 0x000260AC
		protected void SimulateGrabFocus()
		{
			if (!this._manualFocus)
			{
				this._manualFocus = true;
				this._animateFirst = true;
				Form form = base.FindForm();
				form.Deactivate += this.OnParentDeactivate;
				bool flag = User32.HideCaret(IntPtr.Zero);
				MSG msg = default(MSG);
				this._exitLoop = false;
				while (!this._exitLoop)
				{
					if (User32.WaitMessage())
					{
						while (!this._exitLoop && User32.PeekMessage(ref msg, 0, 0U, 0U, 0U))
						{
							if (User32.GetMessage(ref msg, 0, 0U, 0U) && !this.ProcessInterceptedMessage(ref msg))
							{
								User32.TranslateMessage(ref msg);
								User32.DispatchMessage(ref msg);
							}
						}
					}
				}
				form.Deactivate -= this.OnParentDeactivate;
				if (flag)
				{
					User32.ShowCaret(IntPtr.Zero);
				}
				this._manualFocus = false;
			}
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0002717A File Offset: 0x0002617A
		protected void SimulateReturnFocus()
		{
			if (this._manualFocus)
			{
				this._exitLoop = true;
			}
			if (this._trackItem != -1)
			{
				this._trackItem = this.SwitchTrackingItem(this._trackItem, -1);
			}
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x000271A7 File Offset: 0x000261A7
		protected void OnParentDeactivate(object sender, EventArgs e)
		{
			this.SimulateReturnFocus();
		}

		// Token: 0x060007C5 RID: 1989 RVA: 0x000271AF File Offset: 0x000261AF
		protected override void OnPaint(PaintEventArgs e)
		{
			this.DrawAllCommands(e.Graphics);
			base.OnPaint(e);
		}

		// Token: 0x060007C6 RID: 1990 RVA: 0x000271C4 File Offset: 0x000261C4
		protected void ProcessMoveLeft(bool select)
		{
			if (this._popupMenu == null)
			{
				int num = this._trackItem;
				int num2 = num;
				for (int i = 0; i < this._drawCommands.Count; i++)
				{
					num--;
					if (num == num2)
					{
						break;
					}
					if (num < 0)
					{
						num = this._drawCommands.Count - 1;
					}
					DrawCommand drawCommand = this._drawCommands[num] as DrawCommand;
					if (!drawCommand.Separator && (drawCommand.Chevron || drawCommand.MenuCommand.Enabled) && num != this._trackItem)
					{
						this._trackItem = this.SwitchTrackingItem(this._trackItem, num);
						if (this._selected && (drawCommand.Chevron || drawCommand.MenuCommand.MenuCommands.Count > 0))
						{
							User32.PostMessage(base.Handle, this.WM_OPERATEMENU, 0U, 1U);
						}
						break;
					}
				}
			}
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x000272A4 File Offset: 0x000262A4
		protected void ProcessMoveRight(bool select)
		{
			if (this._popupMenu == null)
			{
				int num = this._trackItem;
				for (int i = 0; i < this._drawCommands.Count; i++)
				{
					num++;
					if (num >= this._drawCommands.Count)
					{
						num = 0;
					}
					DrawCommand drawCommand = this._drawCommands[num] as DrawCommand;
					if (!drawCommand.Separator && (drawCommand.Chevron || drawCommand.MenuCommand.Enabled) && num != this._trackItem)
					{
						this._trackItem = this.SwitchTrackingItem(this._trackItem, num);
						if (this._selected && (drawCommand.Chevron || drawCommand.MenuCommand.MenuCommands.Count > 0))
						{
							User32.PostMessage(base.Handle, this.WM_OPERATEMENU, 0U, 1U);
						}
						break;
					}
				}
			}
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x0002737C File Offset: 0x0002637C
		protected void ProcessEnter()
		{
			if (this._popupMenu == null && this._trackItem != -1)
			{
				if (!this._selected)
				{
					DrawCommand drawCommand = this._drawCommands[this._trackItem] as DrawCommand;
					if (drawCommand.Chevron || drawCommand.MenuCommand.MenuCommands.Count >= 0)
					{
						this._selected = true;
						this._drawUpwards = false;
						this.DrawCommand(this._trackItem, true);
						if (drawCommand.Chevron || drawCommand.MenuCommand.MenuCommands.Count > 0)
						{
							User32.PostMessage(base.Handle, this.WM_OPERATEMENU, 0U, 1U);
						}
					}
					else
					{
						drawCommand.MenuCommand.OnClick(EventArgs.Empty);
						int trackItem = this._trackItem;
						this.RemoveItemTracking();
						this.DrawCommand(trackItem, false);
						this.SimulateReturnFocus();
					}
				}
				else
				{
					DrawCommand drawCommand2 = this._drawCommands[this._trackItem] as DrawCommand;
					drawCommand2.MenuCommand.OnClick(EventArgs.Empty);
					int trackItem2 = this._trackItem;
					this.RemoveItemTracking();
					this.Deselect();
					this.DrawCommand(trackItem2, false);
					this.SimulateReturnFocus();
				}
			}
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x000274A0 File Offset: 0x000264A0
		protected void ProcessMoveDown()
		{
			if (this._popupMenu == null && this._trackItem != -1 && !this._selected)
			{
				DrawCommand drawCommand = this._drawCommands[this._trackItem] as DrawCommand;
				if (drawCommand.Chevron || drawCommand.MenuCommand.MenuCommands.Count >= 0)
				{
					this._selected = true;
					this._drawUpwards = false;
					this.DrawCommand(this._trackItem, true);
					if (drawCommand.Chevron || drawCommand.MenuCommand.MenuCommands.Count > 0)
					{
						User32.PostMessage(base.Handle, this.WM_OPERATEMENU, 0U, 1U);
					}
				}
			}
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x00027548 File Offset: 0x00026548
		protected bool ProcessMnemonicKey(char key)
		{
			if (!this._selected)
			{
				int i = 0;
				while (i < this._drawCommands.Count)
				{
					DrawCommand drawCommand = this._drawCommands[i] as DrawCommand;
					if (drawCommand.MenuCommand != null && drawCommand.MenuCommand.Enabled && drawCommand.MenuCommand.Visible && key == drawCommand.Mnemonic)
					{
						this._selected = true;
						this._drawUpwards = false;
						if (this._trackItem != i)
						{
							this._trackItem = this.SwitchTrackingItem(this._trackItem, i);
						}
						else
						{
							this.DrawCommand(this._trackItem, true);
						}
						if (drawCommand.Chevron || drawCommand.MenuCommand.MenuCommands.Count >= 0)
						{
							if (drawCommand.Chevron || drawCommand.MenuCommand.MenuCommands.Count > 0)
							{
								User32.PostMessage(base.Handle, this.WM_OPERATEMENU, 0U, 1U);
							}
							return true;
						}
						drawCommand.MenuCommand.OnClick(EventArgs.Empty);
						int trackItem = this._trackItem;
						this.RemoveItemTracking();
						this.Deselect();
						this.DrawCommand(trackItem, false);
						this.SimulateReturnFocus();
						return false;
					}
					else
					{
						i++;
					}
				}
			}
			return false;
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00027686 File Offset: 0x00026686
		protected void OnPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
		{
			if (this._defaultFont)
			{
				this.DefineFont(SystemInformation.MenuFont);
				this.Recalculate();
				base.Invalidate();
			}
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x000276A8 File Offset: 0x000266A8
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			if (this._defaultBackColor)
			{
				this.BackColor = SystemColors.Control;
			}
			if (this._defaultHighlightBackColor)
			{
				this.HighlightBackColor = SystemColors.Highlight;
			}
			if (this._defaultSelectedBackColor)
			{
				this.SelectedBackColor = SystemColors.Control;
			}
			if (this._defaultTextColor)
			{
				this._textColor = SystemColors.MenuText;
			}
			if (this._defaultHighlightTextColor)
			{
				this._highlightTextColor = SystemColors.MenuText;
			}
			if (this._defaultSelectedTextColor)
			{
				this._selectedTextColor = SystemColors.MenuText;
			}
			this.Recalculate();
			base.Invalidate();
			base.OnSystemColorsChanged(e);
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x0002773C File Offset: 0x0002673C
		public bool PreFilterMessage(ref Message msg)
		{
			Form form = base.FindForm();
			if (form != null && form == Form.ActiveForm && form.ContainsFocus)
			{
				int msg2 = msg.Msg;
				if (msg2 != 256)
				{
					switch (msg2)
					{
					case 260:
						if (base.Enabled && (int)msg.WParam != 18)
						{
							Shortcut sc = (Shortcut)262144 + (int)msg.WParam;
							if (this.GenerateShortcut(sc, this._menuCommands))
							{
								return true;
							}
							if (this.ProcessMnemonicKey((char)((int)msg.WParam)))
							{
								if (!this._manualFocus)
								{
									this.SimulateGrabFocus();
								}
								return true;
							}
						}
						break;
					case 261:
						if (base.Enabled && (int)msg.WParam == 18)
						{
							if (this._drawCommands.Count > 0)
							{
								if (this._trackItem == -1)
								{
									for (int i = 0; i < this._drawCommands.Count; i++)
									{
										DrawCommand drawCommand = this._drawCommands[i] as DrawCommand;
										if (!drawCommand.Separator && (drawCommand.Chevron || drawCommand.MenuCommand.Enabled))
										{
											this._trackItem = this.SwitchTrackingItem(-1, i);
											break;
										}
									}
								}
								this.SimulateGrabFocus();
							}
							return true;
						}
						break;
					}
				}
				else if (base.Enabled)
				{
					ushort keyState = User32.GetKeyState(16);
					ushort keyState2 = User32.GetKeyState(17);
					int num = (int)msg.WParam;
					if (((int)keyState & 32768) != 0)
					{
						num += 65536;
					}
					if (((int)keyState2 & 32768) != 0)
					{
						num += 131072;
					}
					Shortcut sc2 = (Shortcut)num;
					return this.GenerateShortcut(sc2, this._menuCommands);
				}
			}
			return false;
		}

		// Token: 0x060007CE RID: 1998 RVA: 0x00027910 File Offset: 0x00026910
		protected bool ProcessInterceptedMessage(ref MSG msg)
		{
			bool result = false;
			int message = msg.message;
			if (message <= 261)
			{
				if (message <= 164)
				{
					if (message != 161 && message != 164)
					{
						return result;
					}
				}
				else if (message != 167)
				{
					switch (message)
					{
					case 256:
					{
						ushort keyState = User32.GetKeyState(16);
						ushort keyState2 = User32.GetKeyState(17);
						int num = (int)msg.wParam;
						int num2 = num;
						if (((int)keyState & 32768) != 0)
						{
							num2 += 65536;
						}
						if (((int)keyState2 & 32768) != 0)
						{
							num2 += 131072;
						}
						if (num2 == 27)
						{
							if (this._trackItem != -1 && this._popupMenu == null)
							{
								this._trackItem = this.SwitchTrackingItem(this._trackItem, -1);
							}
							this.SimulateReturnFocus();
							result = true;
						}
						else if (num2 == 37)
						{
							if (this._direction == Direction.Horizontal)
							{
								this.ProcessMoveLeft(false);
							}
							if (this._selected)
							{
								this._ignoreMouseMove = true;
							}
							result = true;
						}
						else if (num2 == 39)
						{
							if (this._direction == Direction.Horizontal)
							{
								this.ProcessMoveRight(false);
							}
							else
							{
								this.ProcessMoveDown();
							}
							if (this._selected)
							{
								this._ignoreMouseMove = true;
							}
							result = true;
						}
						else if (num2 == 13)
						{
							this.ProcessEnter();
							result = true;
						}
						else if (num2 == 40)
						{
							if (this._direction == Direction.Horizontal)
							{
								this.ProcessMoveDown();
							}
							else
							{
								this.ProcessMoveRight(false);
							}
							result = true;
						}
						else if (num2 == 38)
						{
							this.ProcessMoveLeft(false);
							result = true;
						}
						else
						{
							Shortcut sc = (Shortcut)num2;
							if (!this.GenerateShortcut(sc, this._menuCommands))
							{
								this.ProcessMnemonicKey((char)((int)msg.wParam));
								if (this._selected)
								{
									this._ignoreMouseMove = true;
								}
							}
							else
							{
								this.SimulateReturnFocus();
							}
							result = true;
						}
						return result;
					}
					case 257:
						return true;
					case 258:
					case 259:
						return result;
					case 260:
						if ((int)msg.wParam != 18)
						{
							Shortcut sc2 = (Shortcut)262144 + (int)msg.wParam;
							if (!this.GenerateShortcut(sc2, this._menuCommands))
							{
								this.ProcessMnemonicKey((char)((int)msg.wParam));
								if (this._selected)
								{
									this._ignoreMouseMove = true;
								}
							}
							else
							{
								this.SimulateReturnFocus();
							}
							result = true;
						}
						return result;
					case 261:
						if ((int)msg.wParam == 18)
						{
							if (this._trackItem != -1 && this._popupMenu == null)
							{
								this._trackItem = this.SwitchTrackingItem(this._trackItem, -1);
							}
							this.SimulateReturnFocus();
							result = true;
						}
						return result;
					default:
						return result;
					}
				}
			}
			else if (message <= 516)
			{
				if (message != 513 && message != 516)
				{
					return result;
				}
			}
			else if (message != 519 && message != 523)
			{
				return result;
			}
			Point pt = new Point((int)msg.lParam & 65535, (int)((uint)((int)msg.lParam & -65536) >> 16));
			if (!base.ClientRectangle.Contains(pt))
			{
				this.SimulateReturnFocus();
			}
			return result;
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x00027C18 File Offset: 0x00026C18
		protected bool GenerateShortcut(Shortcut sc, MenuCommandCollection mcc)
		{
			foreach (object obj in mcc)
			{
				MenuCommand menuCommand = (MenuCommand)obj;
				if (menuCommand.Enabled && menuCommand.Shortcut == sc)
				{
					menuCommand.OnClick(EventArgs.Empty);
					return true;
				}
				if (menuCommand.MenuCommands.Count > 0 && this.GenerateShortcut(sc, menuCommand.MenuCommands))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x00027CB8 File Offset: 0x00026CB8
		protected void OnWM_OPERATEMENU(ref Message m)
		{
			if (this._trackItem != -1)
			{
				DrawCommand dc = this._drawCommands[this._trackItem] as DrawCommand;
				this.OperateSubMenu(dc, m.LParam != IntPtr.Zero, m.WParam != IntPtr.Zero);
			}
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x00027D0C File Offset: 0x00026D0C
		protected void OnWM_GETDLGCODE(ref Message m)
		{
			m.Result = (IntPtr)4L;
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00027D1C File Offset: 0x00026D1C
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == this.WM_OPERATEMENU)
			{
				this.OnWM_OPERATEMENU(ref m);
			}
			else
			{
				int msg = m.Msg;
				if (msg == 135)
				{
					this.OnWM_GETDLGCODE(ref m);
					return;
				}
			}
			base.WndProc(ref m);
		}

		// Token: 0x040002FD RID: 765
		protected const int _lengthGap = 3;

		// Token: 0x040002FE RID: 766
		protected const int _boxExpandUpper = 1;

		// Token: 0x040002FF RID: 767
		protected const int _boxExpandSides = 2;

		// Token: 0x04000300 RID: 768
		protected const int _shadowGap = 4;

		// Token: 0x04000301 RID: 769
		protected const int _shadowYOffset = 4;

		// Token: 0x04000302 RID: 770
		protected const int _separatorWidth = 15;

		// Token: 0x04000303 RID: 771
		protected const int _subMenuBorderAdjust = 2;

		// Token: 0x04000304 RID: 772
		protected const int _minIndex = 0;

		// Token: 0x04000305 RID: 773
		protected const int _restoreIndex = 1;

		// Token: 0x04000306 RID: 774
		protected const int _closeIndex = 2;

		// Token: 0x04000307 RID: 775
		protected const int _chevronIndex = 3;

		// Token: 0x04000308 RID: 776
		protected const int _buttonLength = 16;

		// Token: 0x04000309 RID: 777
		protected const int _chevronLength = 12;

		// Token: 0x0400030A RID: 778
		protected const int _pendantLength = 48;

		// Token: 0x0400030B RID: 779
		protected const int _pendantOffset = 3;

		// Token: 0x0400030C RID: 780
		protected readonly int WM_OPERATEMENU = 1025;

		// Token: 0x0400030D RID: 781
		protected static ImageList _menuImages = null;

		// Token: 0x0400030E RID: 782
		protected static bool _supportsLayered = false;

		// Token: 0x0400030F RID: 783
		protected int _rowWidth;

		// Token: 0x04000310 RID: 784
		protected int _rowHeight;

		// Token: 0x04000311 RID: 785
		protected int _trackItem;

		// Token: 0x04000312 RID: 786
		protected int _breadthGap;

		// Token: 0x04000313 RID: 787
		protected int _animateTime;

		// Token: 0x04000314 RID: 788
		protected IntPtr _oldFocus;

		// Token: 0x04000315 RID: 789
		protected Pen _controlLPen;

		// Token: 0x04000316 RID: 790
		protected bool _animateFirst;

		// Token: 0x04000317 RID: 791
		protected bool _selected;

		// Token: 0x04000318 RID: 792
		protected bool _multiLine;

		// Token: 0x04000319 RID: 793
		protected bool _mouseOver;

		// Token: 0x0400031A RID: 794
		protected bool _manualFocus;

		// Token: 0x0400031B RID: 795
		protected bool _drawUpwards;

		// Token: 0x0400031C RID: 796
		protected bool _defaultFont;

		// Token: 0x0400031D RID: 797
		protected bool _defaultBackColor;

		// Token: 0x0400031E RID: 798
		protected bool _defaultTextColor;

		// Token: 0x0400031F RID: 799
		protected bool _defaultHighlightBackColor;

		// Token: 0x04000320 RID: 800
		protected bool _defaultHighlightTextColor;

		// Token: 0x04000321 RID: 801
		protected bool _defaultSelectedBackColor;

		// Token: 0x04000322 RID: 802
		protected bool _defaultSelectedTextColor;

		// Token: 0x04000323 RID: 803
		protected bool _defaultPlainSelectedTextColor;

		// Token: 0x04000324 RID: 804
		protected bool _plainAsBlock;

		// Token: 0x04000325 RID: 805
		protected bool _dismissTransfer;

		// Token: 0x04000326 RID: 806
		protected bool _ignoreMouseMove;

		// Token: 0x04000327 RID: 807
		protected bool _expandAllTogether;

		// Token: 0x04000328 RID: 808
		protected bool _rememberExpansion;

		// Token: 0x04000329 RID: 809
		protected bool _deselectReset;

		// Token: 0x0400032A RID: 810
		protected bool _highlightInfrequent;

		// Token: 0x0400032B RID: 811
		protected bool _exitLoop;

		// Token: 0x0400032C RID: 812
		protected Color _textColor;

		// Token: 0x0400032D RID: 813
		protected Color _highlightBackColor;

		// Token: 0x0400032E RID: 814
		protected Color _useHighlightBackColor;

		// Token: 0x0400032F RID: 815
		protected Color _highlightTextColor;

		// Token: 0x04000330 RID: 816
		protected Color _highlightBackDark;

		// Token: 0x04000331 RID: 817
		protected Color _highlightBackLight;

		// Token: 0x04000332 RID: 818
		protected Color _selectedBackColor;

		// Token: 0x04000333 RID: 819
		protected Color _selectedTextColor;

		// Token: 0x04000334 RID: 820
		protected Color _plainSelectedTextColor;

		// Token: 0x04000335 RID: 821
		protected Form _activeChild;

		// Token: 0x04000336 RID: 822
		protected Form _mdiContainer;

		// Token: 0x04000337 RID: 823
		protected VisualStyle _style;

		// Token: 0x04000338 RID: 824
		protected Direction _direction;

		// Token: 0x04000339 RID: 825
		protected PopupMenu _popupMenu;

		// Token: 0x0400033A RID: 826
		protected ArrayList _drawCommands;

		// Token: 0x0400033B RID: 827
		protected SolidBrush _controlLBrush;

		// Token: 0x0400033C RID: 828
		protected SolidBrush _backBrush;

		// Token: 0x0400033D RID: 829
		protected Animate _animate;

		// Token: 0x0400033E RID: 830
		protected Animation _animateStyle;

		// Token: 0x0400033F RID: 831
		internal MenuControl.MdiClientSubclass _clientSubclass;

		// Token: 0x04000340 RID: 832
		protected MenuCommand _chevronStartCommand;

		// Token: 0x04000341 RID: 833
		protected MenuCommandCollection _menuCommands;

		// Token: 0x04000342 RID: 834
		protected InertButton _minButton;

		// Token: 0x04000343 RID: 835
		protected InertButton _restoreButton;

		// Token: 0x04000344 RID: 836
		protected InertButton _closeButton;

		// Token: 0x02000089 RID: 137
		internal class MdiClientSubclass : NativeWindow
		{
			// Token: 0x060007D3 RID: 2003 RVA: 0x00027D64 File Offset: 0x00026D64
			protected override void WndProc(ref Message m)
			{
				int msg = m.Msg;
				if (msg != 560 && msg != 564)
				{
					base.WndProc(ref m);
				}
			}
		}
	}
}
