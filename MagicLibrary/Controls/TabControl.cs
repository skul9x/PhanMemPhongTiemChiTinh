using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Windows.Forms;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Common;
using Crownwood.Magic.Menus;
using Microsoft.Win32;

namespace Crownwood.Magic.Controls
{
	// Token: 0x02000037 RID: 55
	[DefaultEvent("SelectionChanged")]
	[Designer(typeof(TabControlDesigner))]
	[DefaultProperty("Appearance")]
	[ToolboxBitmap(typeof(TabControl))]
	public class TabControl : UserControl
	{
		// Token: 0x14000012 RID: 18
		// (add) Token: 0x06000269 RID: 617 RVA: 0x0000AF26 File Offset: 0x00009F26
		// (remove) Token: 0x0600026A RID: 618 RVA: 0x0000AF3F File Offset: 0x00009F3F
		public event EventHandler ClosePressed;

		// Token: 0x14000013 RID: 19
		// (add) Token: 0x0600026B RID: 619 RVA: 0x0000AF58 File Offset: 0x00009F58
		// (remove) Token: 0x0600026C RID: 620 RVA: 0x0000AF71 File Offset: 0x00009F71
		public event EventHandler SelectionChanging;

		// Token: 0x14000014 RID: 20
		// (add) Token: 0x0600026D RID: 621 RVA: 0x0000AF8A File Offset: 0x00009F8A
		// (remove) Token: 0x0600026E RID: 622 RVA: 0x0000AFA3 File Offset: 0x00009FA3
		public event EventHandler SelectionChanged;

		// Token: 0x14000015 RID: 21
		// (add) Token: 0x0600026F RID: 623 RVA: 0x0000AFBC File Offset: 0x00009FBC
		// (remove) Token: 0x06000270 RID: 624 RVA: 0x0000AFD5 File Offset: 0x00009FD5
		public event EventHandler PageGotFocus;

		// Token: 0x14000016 RID: 22
		// (add) Token: 0x06000271 RID: 625 RVA: 0x0000AFEE File Offset: 0x00009FEE
		// (remove) Token: 0x06000272 RID: 626 RVA: 0x0000B007 File Offset: 0x0000A007
		public event EventHandler PageLostFocus;

		// Token: 0x14000017 RID: 23
		// (add) Token: 0x06000273 RID: 627 RVA: 0x0000B020 File Offset: 0x0000A020
		// (remove) Token: 0x06000274 RID: 628 RVA: 0x0000B039 File Offset: 0x0000A039
		public event CancelEventHandler PopupMenuDisplay;

		// Token: 0x14000018 RID: 24
		// (add) Token: 0x06000275 RID: 629 RVA: 0x0000B052 File Offset: 0x0000A052
		// (remove) Token: 0x06000276 RID: 630 RVA: 0x0000B06B File Offset: 0x0000A06B
		public event MouseEventHandler PageDragStart;

		// Token: 0x14000019 RID: 25
		// (add) Token: 0x06000277 RID: 631 RVA: 0x0000B084 File Offset: 0x0000A084
		// (remove) Token: 0x06000278 RID: 632 RVA: 0x0000B09D File Offset: 0x0000A09D
		public event MouseEventHandler PageDragMove;

		// Token: 0x1400001A RID: 26
		// (add) Token: 0x06000279 RID: 633 RVA: 0x0000B0B6 File Offset: 0x0000A0B6
		// (remove) Token: 0x0600027A RID: 634 RVA: 0x0000B0CF File Offset: 0x0000A0CF
		public event MouseEventHandler PageDragEnd;

		// Token: 0x1400001B RID: 27
		// (add) Token: 0x0600027B RID: 635 RVA: 0x0000B0E8 File Offset: 0x0000A0E8
		// (remove) Token: 0x0600027C RID: 636 RVA: 0x0000B101 File Offset: 0x0000A101
		public event MouseEventHandler PageDragQuit;

		// Token: 0x1400001C RID: 28
		// (add) Token: 0x0600027D RID: 637 RVA: 0x0000B11A File Offset: 0x0000A11A
		// (remove) Token: 0x0600027E RID: 638 RVA: 0x0000B133 File Offset: 0x0000A133
		public event TabControl.DoubleClickTabHandler DoubleClickTab;

		// Token: 0x06000280 RID: 640 RVA: 0x0000B250 File Offset: 0x0000A250
		public TabControl()
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, true);
			this._tabRects = new ArrayList();
			this._tabPages = new TabPageCollection();
			this._tabPages.Clearing += this.OnClearingPages;
			this._tabPages.Cleared += this.OnClearedPages;
			this._tabPages.Inserting += this.OnInsertingPage;
			this._tabPages.Inserted += this.OnInsertedPage;
			this._tabPages.Removing += this.OnRemovingPage;
			this._tabPages.Removed += this.OnRemovedPage;
			this._startPage = -1;
			this._pageSelected = -1;
			this._hotTrackPage = -1;
			this._imageList = null;
			this._insetPlain = true;
			this._multiline = false;
			this._multilineFullWidth = false;
			this._dragFromControl = true;
			this._mouseOver = false;
			this._leftScroll = false;
			this._defaultFont = true;
			this._defaultColor = true;
			this._rightScroll = false;
			this._hoverSelect = false;
			this._leftMouseDown = false;
			this._ignoreDownDrag = true;
			this._selectedTextOnly = false;
			this._leftMouseDownDrag = false;
			this._insetBorderPagesOnly = false;
			this._hideTabsMode = TabControl.HideTabsModes.ShowAlways;
			this._recordFocus = true;
			this._styleIndex = 1;
			this._leaveTimeout = 200;
			this._ctrlTopOffset = 0;
			this._ctrlLeftOffset = 0;
			this._ctrlRightOffset = 0;
			this._ctrlBottomOffset = 0;
			this._style = VisualStyle.IDE;
			this._buttonActiveColor = Color.FromArgb(128, this.ForeColor);
			this._buttonInactiveColor = this._buttonActiveColor;
			this._textColor = Control.DefaultForeColor;
			this._textInactiveColor = Color.FromArgb(128, this._textColor);
			this._hotTextColor = SystemColors.ActiveCaption;
			this._hostPanel = new TabControl.HostPanel();
			this._hostPanel.Location = new Point(-1, -1);
			this._hostPanel.Size = new Size(0, 0);
			this._hostPanel.MouseEnter += this.OnPageMouseEnter;
			this._hostPanel.MouseLeave += this.OnPageMouseLeave;
			this._closeButton = new InertButton(TabControl._internalImages, 4);
			this._leftArrow = new InertButton(TabControl._internalImages, 0, 1);
			this._rightArrow = new InertButton(TabControl._internalImages, 2, 3);
			this._closeButton.BorderWidth = (this._leftArrow.BorderWidth = (this._rightArrow.BorderWidth = 1));
			this._closeButton.Click += this.OnCloseButton;
			this._leftArrow.Click += this.OnLeftArrow;
			this._rightArrow.Click += this.OnRightArrow;
			this._leftArrow.Size = (this._rightArrow.Size = (this._closeButton.Size = new Size(TabControl._buttonWidth, TabControl._buttonHeight)));
			base.Controls.AddRange(new Control[]
			{
				this._closeButton,
				this._leftArrow,
				this._rightArrow,
				this._hostPanel
			});
			this._imageWidth = 16;
			this._imageHeight = 16;
			this.SetAppearance(TabControl.VisualAppearance.MultiForm);
			this._overTimer = new Timer();
			this._overTimer.Interval = this._leaveTimeout;
			this._overTimer.Tick += this.OnMouseTick;
			SystemEvents.UserPreferenceChanged += this.OnPreferenceChanged;
			this.DefineFont(SystemInformation.MenuFont);
			this.DefineBackColor(SystemColors.Control);
			this.DefineButtonImages();
			this.Recalculate();
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000B638 File Offset: 0x0000A638
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				SystemEvents.UserPreferenceChanged -= this.OnPreferenceChanged;
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000B658 File Offset: 0x0000A658
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Appearance")]
		public virtual TabPageCollection TabPages
		{
			get
			{
				return this._tabPages;
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000283 RID: 643 RVA: 0x0000B670 File Offset: 0x0000A670
		// (set) Token: 0x06000284 RID: 644 RVA: 0x0000B687 File Offset: 0x0000A687
		[Category("Appearance")]
		public override Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				if (value != null && value != base.Font)
				{
					this._defaultFont = (value == SystemInformation.MenuFont);
					this.DefineFont(value);
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000B6B8 File Offset: 0x0000A6B8
		private bool ShouldSerializeFont()
		{
			return !this._defaultFont;
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000B6D4 File Offset: 0x0000A6D4
		// (set) Token: 0x06000287 RID: 647 RVA: 0x0000B6EB File Offset: 0x0000A6EB
		[Category("Appearance")]
		public override Color ForeColor
		{
			get
			{
				return this._textColor;
			}
			set
			{
				if (this._textColor != value)
				{
					this._textColor = value;
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000B710 File Offset: 0x0000A710
		private bool ShouldSerializeForeColor()
		{
			return this._textColor != Control.DefaultForeColor;
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000B734 File Offset: 0x0000A734
		// (set) Token: 0x0600028A RID: 650 RVA: 0x0000B74B File Offset: 0x0000A74B
		[Category("Appearance")]
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				if (this.BackColor != value)
				{
					this._defaultColor = (value == SystemColors.Control);
					this.DefineBackColor(value);
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000B780 File Offset: 0x0000A780
		private bool ShouldSerializeBackColor()
		{
			return this.BackColor != SystemColors.Control;
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0000B7A4 File Offset: 0x0000A7A4
		// (set) Token: 0x0600028D RID: 653 RVA: 0x0000B7BB File Offset: 0x0000A7BB
		[Category("Appearance")]
		public virtual Color ButtonActiveColor
		{
			get
			{
				return this._buttonActiveColor;
			}
			set
			{
				if (this._buttonActiveColor != value)
				{
					this._buttonActiveColor = value;
					this.DefineButtonImages();
				}
			}
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000B7D8 File Offset: 0x0000A7D8
		private bool ShouldSerializeButtonActiveColor()
		{
			return this._buttonActiveColor != Color.FromArgb(128, this.ForeColor);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000B804 File Offset: 0x0000A804
		public void ResetButtonActiveColor()
		{
			this.ButtonActiveColor = Color.FromArgb(128, this.ForeColor);
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000290 RID: 656 RVA: 0x0000B81C File Offset: 0x0000A81C
		// (set) Token: 0x06000291 RID: 657 RVA: 0x0000B833 File Offset: 0x0000A833
		[Category("Appearance")]
		public virtual Color ButtonInactiveColor
		{
			get
			{
				return this._buttonInactiveColor;
			}
			set
			{
				if (this._buttonInactiveColor != value)
				{
					this._buttonInactiveColor = value;
					this.DefineButtonImages();
				}
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000B850 File Offset: 0x0000A850
		private bool ShouldSerializeButtonInactiveColor()
		{
			return this._buttonInactiveColor != Color.FromArgb(128, this.ForeColor);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000B87C File Offset: 0x0000A87C
		public void ResetButtonInactiveColor()
		{
			this.ButtonInactiveColor = Color.FromArgb(128, this.ForeColor);
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000B894 File Offset: 0x0000A894
		// (set) Token: 0x06000295 RID: 661 RVA: 0x0000B8AB File Offset: 0x0000A8AB
		[DefaultValue(typeof(TabControl.VisualAppearance), "MultiForm")]
		[Category("Appearance")]
		public virtual TabControl.VisualAppearance Appearance
		{
			get
			{
				return this._appearance;
			}
			set
			{
				if (this._appearance != value)
				{
					this.SetAppearance(value);
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000B8C9 File Offset: 0x0000A8C9
		public void ResetAppearance()
		{
			this.Appearance = TabControl.VisualAppearance.MultiForm;
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000297 RID: 663 RVA: 0x0000B8D4 File Offset: 0x0000A8D4
		// (set) Token: 0x06000298 RID: 664 RVA: 0x0000B8EB File Offset: 0x0000A8EB
		[DefaultValue(typeof(VisualStyle), "IDE")]
		[Category("Appearance")]
		public virtual VisualStyle Style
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
					this.SetStyleIndex();
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000B90F File Offset: 0x0000A90F
		public void ResetStyle()
		{
			this.Style = VisualStyle.IDE;
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600029A RID: 666 RVA: 0x0000B918 File Offset: 0x0000A918
		// (set) Token: 0x0600029B RID: 667 RVA: 0x0000B92F File Offset: 0x0000A92F
		[Category("Behavour")]
		public virtual PopupMenu ContextPopupMenu
		{
			get
			{
				return this._contextMenu;
			}
			set
			{
				this._contextMenu = value;
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000B938 File Offset: 0x0000A938
		protected bool ShouldSerializeContextPopupMenu()
		{
			return this._contextMenu != null;
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000B955 File Offset: 0x0000A955
		public void ResetContextPopupMenu()
		{
			this.ContextPopupMenu = null;
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0000B960 File Offset: 0x0000A960
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0000B977 File Offset: 0x0000A977
		[Category("Appearance")]
		[DefaultValue(false)]
		public virtual bool HotTrack
		{
			get
			{
				return this._hotTrack;
			}
			set
			{
				if (this._hotTrack != value)
				{
					this._hotTrack = value;
					if (!this._hotTrack)
					{
						this._hotTrackPage = -1;
					}
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000B9A5 File Offset: 0x0000A9A5
		public void ResetHotTrack()
		{
			this.HotTrack = false;
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000B9B0 File Offset: 0x0000A9B0
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000B9C7 File Offset: 0x0000A9C7
		[Category("Appearance")]
		public virtual Color HotTextColor
		{
			get
			{
				return this._hotTextColor;
			}
			set
			{
				if (this._hotTextColor != value)
				{
					this._hotTextColor = value;
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000B9EC File Offset: 0x0000A9EC
		private bool ShouldSerializeHotTextColor()
		{
			return this._hotTextColor != SystemColors.ActiveCaption;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000BA0D File Offset: 0x0000AA0D
		public void ResetHotTextColor()
		{
			this.HotTextColor = SystemColors.ActiveCaption;
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x0000BA1C File Offset: 0x0000AA1C
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x0000BA33 File Offset: 0x0000AA33
		[Category("Appearance")]
		public virtual Color TextColor
		{
			get
			{
				return this._textColor;
			}
			set
			{
				if (this._textColor != value)
				{
					this._textColor = value;
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000BA58 File Offset: 0x0000AA58
		private bool ShouldSerializeTextColor()
		{
			return this._textColor != Control.DefaultForeColor;
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000BA79 File Offset: 0x0000AA79
		public void ResetTextColor()
		{
			this.TextColor = Control.DefaultForeColor;
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0000BA88 File Offset: 0x0000AA88
		// (set) Token: 0x060002AA RID: 682 RVA: 0x0000BA9F File Offset: 0x0000AA9F
		[Category("Appearance")]
		public virtual Color TextInactiveColor
		{
			get
			{
				return this._textInactiveColor;
			}
			set
			{
				if (this._textInactiveColor != value)
				{
					this._textInactiveColor = value;
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000BAC4 File Offset: 0x0000AAC4
		private bool ShouldSerializeTextInactiveColor()
		{
			return this._textInactiveColor != Color.FromArgb(128, Control.DefaultForeColor);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000BAEF File Offset: 0x0000AAEF
		public void TextTextInactiveColor()
		{
			this.TextInactiveColor = Color.FromArgb(128, Control.DefaultForeColor);
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0000BB08 File Offset: 0x0000AB08
		[Browsable(false)]
		public virtual Rectangle TabsAreaRect
		{
			get
			{
				return this._tabsAreaRect;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000BB20 File Offset: 0x0000AB20
		// (set) Token: 0x060002AF RID: 687 RVA: 0x0000BB37 File Offset: 0x0000AB37
		[Category("Appearance")]
		public virtual ImageList ImageList
		{
			get
			{
				return this._imageList;
			}
			set
			{
				if (this._imageList != value)
				{
					this._imageList = value;
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000BB58 File Offset: 0x0000AB58
		private bool ShouldSerializeImageList()
		{
			return this._imageList != null;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000BB75 File Offset: 0x0000AB75
		public void ResetImageList()
		{
			this.ImageList = null;
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000BB80 File Offset: 0x0000AB80
		// (set) Token: 0x060002B3 RID: 691 RVA: 0x0000BB97 File Offset: 0x0000AB97
		[Category("Appearance")]
		public virtual bool PositionTop
		{
			get
			{
				return this._positionAtTop;
			}
			set
			{
				if (this._positionAtTop != value)
				{
					this._positionAtTop = value;
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000BBB8 File Offset: 0x0000ABB8
		protected bool ShouldSerializePositionTop()
		{
			switch (this._appearance)
			{
			case TabControl.VisualAppearance.MultiForm:
			case TabControl.VisualAppearance.MultiBox:
				return this._positionAtTop;
			}
			return !this._positionAtTop;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000BC00 File Offset: 0x0000AC00
		public void ResetPositionTop()
		{
			switch (this._appearance)
			{
			case TabControl.VisualAppearance.MultiForm:
			case TabControl.VisualAppearance.MultiBox:
				this.PositionTop = false;
				return;
			}
			this.PositionTop = true;
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000BC3C File Offset: 0x0000AC3C
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000BC53 File Offset: 0x0000AC53
		[Category("Appearance")]
		public virtual bool ShowClose
		{
			get
			{
				return this._showClose;
			}
			set
			{
				if (this._showClose != value)
				{
					this._showClose = value;
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000BC74 File Offset: 0x0000AC74
		protected bool ShouldSerializeShowClose()
		{
			switch (this._appearance)
			{
			case TabControl.VisualAppearance.MultiForm:
			case TabControl.VisualAppearance.MultiBox:
				return this._showClose;
			}
			return !this._showClose;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000BCBC File Offset: 0x0000ACBC
		public void ResetShowClose()
		{
			switch (this._appearance)
			{
			case TabControl.VisualAppearance.MultiForm:
			case TabControl.VisualAppearance.MultiBox:
				this.ShowClose = false;
				return;
			}
			this.ShowClose = true;
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000BCF8 File Offset: 0x0000ACF8
		// (set) Token: 0x060002BB RID: 699 RVA: 0x0000BD0F File Offset: 0x0000AD0F
		[Category("Appearance")]
		public virtual bool ShowArrows
		{
			get
			{
				return this._showArrows;
			}
			set
			{
				if (this._showArrows != value)
				{
					this._showArrows = value;
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000BD30 File Offset: 0x0000AD30
		protected bool ShouldSerializeShowArrows()
		{
			switch (this._appearance)
			{
			case TabControl.VisualAppearance.MultiForm:
			case TabControl.VisualAppearance.MultiBox:
				return this._showArrows;
			}
			return !this._showArrows;
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000BD78 File Offset: 0x0000AD78
		public void ResetShowArrows()
		{
			switch (this._appearance)
			{
			case TabControl.VisualAppearance.MultiForm:
			case TabControl.VisualAppearance.MultiBox:
				this.ShowArrows = false;
				return;
			}
			this.ShowArrows = true;
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000BDB4 File Offset: 0x0000ADB4
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0000BDCB File Offset: 0x0000ADCB
		[Category("Appearance")]
		public virtual bool ShrinkPagesToFit
		{
			get
			{
				return this._shrinkPagesToFit;
			}
			set
			{
				if (this._shrinkPagesToFit != value)
				{
					this._shrinkPagesToFit = value;
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000BDEC File Offset: 0x0000ADEC
		protected bool ShouldSerializeShrinkPagesToFit()
		{
			switch (this._appearance)
			{
			case TabControl.VisualAppearance.MultiForm:
			case TabControl.VisualAppearance.MultiBox:
				return !this._shrinkPagesToFit;
			}
			return this._shrinkPagesToFit;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000BE34 File Offset: 0x0000AE34
		public void ResetShrinkPagesToFit()
		{
			switch (this._appearance)
			{
			case TabControl.VisualAppearance.MultiForm:
			case TabControl.VisualAppearance.MultiBox:
				this.ShrinkPagesToFit = true;
				return;
			}
			this.ShrinkPagesToFit = false;
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000BE70 File Offset: 0x0000AE70
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000BE87 File Offset: 0x0000AE87
		[Category("Appearance")]
		public virtual bool BoldSelectedPage
		{
			get
			{
				return this._boldSelected;
			}
			set
			{
				if (this._boldSelected != value)
				{
					this._boldSelected = value;
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000BEA8 File Offset: 0x0000AEA8
		protected bool ShouldSerializeBoldSelectedPage()
		{
			switch (this._appearance)
			{
			case TabControl.VisualAppearance.MultiForm:
			case TabControl.VisualAppearance.MultiBox:
				return this._boldSelected;
			}
			return !this._boldSelected;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000BEF0 File Offset: 0x0000AEF0
		public void ResetBoldSelectedPage()
		{
			switch (this._appearance)
			{
			case TabControl.VisualAppearance.MultiForm:
			case TabControl.VisualAppearance.MultiBox:
				this.BoldSelectedPage = false;
				return;
			}
			this.BoldSelectedPage = true;
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000BF2C File Offset: 0x0000AF2C
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x0000BF43 File Offset: 0x0000AF43
		[DefaultValue(false)]
		[Category("Appearance")]
		public virtual bool MultilineFullWidth
		{
			get
			{
				return this._multilineFullWidth;
			}
			set
			{
				if (this._multilineFullWidth != value)
				{
					this._multilineFullWidth = value;
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000BF62 File Offset: 0x0000AF62
		public void ResetMultilineFullWidth()
		{
			this.MultilineFullWidth = false;
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000BF6C File Offset: 0x0000AF6C
		// (set) Token: 0x060002CA RID: 714 RVA: 0x0000BF83 File Offset: 0x0000AF83
		[DefaultValue(false)]
		[Category("Appearance")]
		public virtual bool Multiline
		{
			get
			{
				return this._multiline;
			}
			set
			{
				if (this._multiline != value)
				{
					this._multiline = value;
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000BFA2 File Offset: 0x0000AFA2
		public void ResetMultiline()
		{
			this.Multiline = false;
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0000BFAC File Offset: 0x0000AFAC
		// (set) Token: 0x060002CD RID: 717 RVA: 0x0000BFC3 File Offset: 0x0000AFC3
		[DefaultValue(0)]
		[Category("Appearance")]
		public virtual int ControlLeftOffset
		{
			get
			{
				return this._ctrlLeftOffset;
			}
			set
			{
				if (this._ctrlLeftOffset != value)
				{
					this._ctrlLeftOffset = value;
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000BFE1 File Offset: 0x0000AFE1
		public void ResetControlLeftOffset()
		{
			this.ControlLeftOffset = 0;
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060002CF RID: 719 RVA: 0x0000BFEC File Offset: 0x0000AFEC
		// (set) Token: 0x060002D0 RID: 720 RVA: 0x0000C003 File Offset: 0x0000B003
		[DefaultValue(0)]
		[Category("Appearance")]
		public virtual int ControlTopOffset
		{
			get
			{
				return this._ctrlTopOffset;
			}
			set
			{
				if (this._ctrlTopOffset != value)
				{
					this._ctrlTopOffset = value;
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000C021 File Offset: 0x0000B021
		public void ResetControlTopOffset()
		{
			this.ControlTopOffset = 0;
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x0000C02C File Offset: 0x0000B02C
		// (set) Token: 0x060002D3 RID: 723 RVA: 0x0000C043 File Offset: 0x0000B043
		[Category("Appearance")]
		[DefaultValue(0)]
		public virtual int ControlRightOffset
		{
			get
			{
				return this._ctrlRightOffset;
			}
			set
			{
				if (this._ctrlRightOffset != value)
				{
					this._ctrlRightOffset = value;
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000C061 File Offset: 0x0000B061
		public void ResetControlRightOffset()
		{
			this.ControlRightOffset = 0;
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000C06C File Offset: 0x0000B06C
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x0000C083 File Offset: 0x0000B083
		[Category("Appearance")]
		[DefaultValue(0)]
		public virtual int ControlBottomOffset
		{
			get
			{
				return this._ctrlBottomOffset;
			}
			set
			{
				if (this._ctrlBottomOffset != value)
				{
					this._ctrlBottomOffset = value;
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000C0A1 File Offset: 0x0000B0A1
		public void ResetControlBottomOffset()
		{
			this.ControlBottomOffset = 0;
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x0000C0AC File Offset: 0x0000B0AC
		// (set) Token: 0x060002D9 RID: 729 RVA: 0x0000C0C3 File Offset: 0x0000B0C3
		[Category("Appearance")]
		[DefaultValue(true)]
		public virtual bool InsetPlain
		{
			get
			{
				return this._insetPlain;
			}
			set
			{
				if (this._insetPlain != value)
				{
					this._insetPlain = value;
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000C0E1 File Offset: 0x0000B0E1
		public void ResetInsetPlain()
		{
			this.InsetPlain = true;
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000C0EC File Offset: 0x0000B0EC
		// (set) Token: 0x060002DC RID: 732 RVA: 0x0000C103 File Offset: 0x0000B103
		[Category("Appearance")]
		[DefaultValue(false)]
		public virtual bool InsetBorderPagesOnly
		{
			get
			{
				return this._insetBorderPagesOnly;
			}
			set
			{
				if (this._insetBorderPagesOnly != value)
				{
					this._insetBorderPagesOnly = value;
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000C121 File Offset: 0x0000B121
		public void ResetInsetBorderPagesOnly()
		{
			this.InsetBorderPagesOnly = true;
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0000C12C File Offset: 0x0000B12C
		// (set) Token: 0x060002DF RID: 735 RVA: 0x0000C143 File Offset: 0x0000B143
		[Category("Appearance")]
		public virtual bool IDEPixelBorder
		{
			get
			{
				return this._idePixelBorder;
			}
			set
			{
				if (this._idePixelBorder != value)
				{
					this._idePixelBorder = value;
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000C164 File Offset: 0x0000B164
		protected bool ShouldSerializeIDEPixelBorder()
		{
			switch (this._appearance)
			{
			case TabControl.VisualAppearance.MultiForm:
			case TabControl.VisualAppearance.MultiBox:
				return this._idePixelBorder;
			}
			return !this._idePixelBorder;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000C1AC File Offset: 0x0000B1AC
		public void ResetIDEPixelBorder()
		{
			switch (this._appearance)
			{
			case TabControl.VisualAppearance.MultiForm:
			case TabControl.VisualAppearance.MultiBox:
				this.IDEPixelBorder = false;
				return;
			}
			this.IDEPixelBorder = true;
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x0000C1E8 File Offset: 0x0000B1E8
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x0000C1FF File Offset: 0x0000B1FF
		[DefaultValue(true)]
		[Category("Appearance")]
		public virtual bool IDEPixelArea
		{
			get
			{
				return this._idePixelArea;
			}
			set
			{
				if (this._idePixelArea != value)
				{
					this._idePixelArea = value;
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000C21D File Offset: 0x0000B21D
		public void ResetIDEPixelArea()
		{
			this.IDEPixelArea = true;
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x0000C228 File Offset: 0x0000B228
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x0000C23F File Offset: 0x0000B23F
		[DefaultValue(false)]
		[Category("Appearance")]
		public virtual bool SelectedTextOnly
		{
			get
			{
				return this._selectedTextOnly;
			}
			set
			{
				if (this._selectedTextOnly != value)
				{
					this._selectedTextOnly = value;
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x0000C25E File Offset: 0x0000B25E
		public void ResetSelectedTextOnly()
		{
			this.SelectedTextOnly = false;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x0000C268 File Offset: 0x0000B268
		// (set) Token: 0x060002E9 RID: 745 RVA: 0x0000C27F File Offset: 0x0000B27F
		[Category("Behavour")]
		[DefaultValue(200)]
		public int MouseLeaveTimeout
		{
			get
			{
				return this._leaveTimeout;
			}
			set
			{
				if (this._leaveTimeout != value)
				{
					this._leaveTimeout = value;
					this._overTimer.Interval = value;
				}
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000C29D File Offset: 0x0000B29D
		public void ResetMouseLeaveTimeout()
		{
			this._leaveTimeout = 200;
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002EB RID: 747 RVA: 0x0000C2AC File Offset: 0x0000B2AC
		// (set) Token: 0x060002EC RID: 748 RVA: 0x0000C2C3 File Offset: 0x0000B2C3
		[Category("Behavour")]
		[DefaultValue(true)]
		public bool DragFromControl
		{
			get
			{
				return this._dragFromControl;
			}
			set
			{
				this._dragFromControl = value;
			}
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000C2CC File Offset: 0x0000B2CC
		public void ResetDragFromControl()
		{
			this.DragFromControl = true;
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060002EE RID: 750 RVA: 0x0000C2D8 File Offset: 0x0000B2D8
		// (set) Token: 0x060002EF RID: 751 RVA: 0x0000C2EF File Offset: 0x0000B2EF
		[DefaultValue(typeof(TabControl.HideTabsModes), "ShowAlways")]
		[Category("Appearance")]
		public virtual TabControl.HideTabsModes HideTabsMode
		{
			get
			{
				return this._hideTabsMode;
			}
			set
			{
				if (this._hideTabsMode != value)
				{
					this._hideTabsMode = value;
					this.Recalculate();
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002F0 RID: 752 RVA: 0x0000C310 File Offset: 0x0000B310
		protected bool ShouldSerializeHideTabsMode()
		{
			return this.HideTabsMode != TabControl.HideTabsModes.ShowAlways;
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000C32D File Offset: 0x0000B32D
		public void ResetHideTabsMode()
		{
			this.HideTabsMode = TabControl.HideTabsModes.ShowAlways;
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x0000C338 File Offset: 0x0000B338
		// (set) Token: 0x060002F3 RID: 755 RVA: 0x0000C34F File Offset: 0x0000B34F
		[DefaultValue(false)]
		[Category("Appearance")]
		public virtual bool HoverSelect
		{
			get
			{
				return this._hoverSelect;
			}
			set
			{
				if (this._hoverSelect != value)
				{
					this._hoverSelect = value;
					this._recalculate = true;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000C36E File Offset: 0x0000B36E
		public void ResetHoverSelect()
		{
			this.HoverSelect = false;
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000C378 File Offset: 0x0000B378
		// (set) Token: 0x060002F6 RID: 758 RVA: 0x0000C38F File Offset: 0x0000B38F
		[DefaultValue(true)]
		[Category("Behavour")]
		public virtual bool RecordFocus
		{
			get
			{
				return this._recordFocus;
			}
			set
			{
				if (this._recordFocus != value)
				{
					this._recordFocus = value;
				}
			}
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0000C3A1 File Offset: 0x0000B3A1
		public void ResetRecordFocus()
		{
			this.RecordFocus = true;
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000C3AC File Offset: 0x0000B3AC
		// (set) Token: 0x060002F9 RID: 761 RVA: 0x0000C3C4 File Offset: 0x0000B3C4
		[DefaultValue(-1)]
		[Browsable(false)]
		public virtual int SelectedIndex
		{
			get
			{
				return this._pageSelected;
			}
			set
			{
				if (value >= 0 && value < this._tabPages.Count && this._pageSelected != value)
				{
					this.OnSelectionChanging(EventArgs.Empty);
					if (this._pageSelected != -1)
					{
						this.DeselectPage(this._tabPages[this._pageSelected]);
					}
					this._pageSelected = value;
					if (this._pageSelected != -1)
					{
						this.SelectPage(this._tabPages[this._pageSelected]);
						if (this._pageSelected < this._startPage)
						{
							this._startPage = this._pageSelected;
						}
					}
					if (this._boldSelected)
					{
						this.Recalculate();
						base.Invalidate();
					}
					this.OnSelectionChanged(EventArgs.Empty);
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002FA RID: 762 RVA: 0x0000C488 File Offset: 0x0000B488
		// (set) Token: 0x060002FB RID: 763 RVA: 0x0000C4B8 File Offset: 0x0000B4B8
		[Browsable(false)]
		[DefaultValue(null)]
		public virtual TabPage SelectedTab
		{
			get
			{
				TabPage result;
				if (this._pageSelected == -1)
				{
					result = null;
				}
				else
				{
					result = this._tabPages[this._pageSelected];
				}
				return result;
			}
			set
			{
				if (value != null)
				{
					int num = this._tabPages.IndexOf(value);
					if (num != -1)
					{
						this.SelectedIndex = num;
					}
				}
			}
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000C4E0 File Offset: 0x0000B4E0
		public virtual void MakePageVisible(TabPage page)
		{
			this.MakePageVisible(this._tabPages.IndexOf(page));
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000C4F4 File Offset: 0x0000B4F4
		public virtual void MakePageVisible(int index)
		{
			if (!this._shrinkPagesToFit && !this._multiline && index >= 0 && index < this._tabPages.Count)
			{
				if (index < this._startPage)
				{
					this._startPage = index;
					this._recalculate = true;
					base.Invalidate();
				}
				else
				{
					int maximumDrawPos = this.GetMaximumDrawPos();
					Rectangle rectangle = (Rectangle)this._tabRects[index];
					if (rectangle.Right >= maximumDrawPos)
					{
						int num = index;
						int num2 = maximumDrawPos - rectangle.Width - this._tabsAreaRect.Left - TabControl._tabsAreaStartInset;
						while (num != 0)
						{
							Rectangle rectangle2 = (Rectangle)this._tabRects[num - 1];
							if (rectangle2.Width > num2)
							{
								IL_D1:
								this._startPage = num;
								this._recalculate = true;
								base.Invalidate();
								return;
							}
							num--;
							num2 -= rectangle2.Width;
						}
						goto IL_D1;
					}
				}
			}
		}

		// Token: 0x060002FE RID: 766 RVA: 0x0000C5E8 File Offset: 0x0000B5E8
		protected override bool ProcessMnemonic(char key)
		{
			int count = this._tabPages.Count;
			int num = this.SelectedIndex + 1;
			int i = 0;
			while (i < count)
			{
				if (num >= count)
				{
					num = 0;
				}
				TabPage tabPage = this._tabPages[num];
				int num2 = tabPage.Title.IndexOf('&');
				if (Control.IsMnemonic(key, tabPage.Title))
				{
					this.SelectedTab = tabPage;
					return true;
				}
				i++;
				num++;
			}
			return false;
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000C65D File Offset: 0x0000B65D
		protected override void OnResize(EventArgs e)
		{
			this.Recalculate();
			base.Invalidate();
			base.OnResize(e);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000C672 File Offset: 0x0000B672
		protected override void OnSizeChanged(EventArgs e)
		{
			this.Recalculate();
			base.Invalidate();
			base.OnSizeChanged(e);
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000C687 File Offset: 0x0000B687
		public virtual void OnPopupMenuDisplay(CancelEventArgs e)
		{
			if (this.PopupMenuDisplay != null)
			{
				this.PopupMenuDisplay(this, e);
			}
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000C69E File Offset: 0x0000B69E
		public virtual void OnSelectionChanging(EventArgs e)
		{
			if (this.SelectionChanging != null)
			{
				this.SelectionChanging(this, e);
			}
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000C6B5 File Offset: 0x0000B6B5
		public virtual void OnSelectionChanged(EventArgs e)
		{
			if (this.SelectionChanged != null)
			{
				this.SelectionChanged(this, e);
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000C6CC File Offset: 0x0000B6CC
		public virtual void OnClosePressed(EventArgs e)
		{
			if (this.ClosePressed != null)
			{
				this.ClosePressed(this, e);
			}
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000C6E3 File Offset: 0x0000B6E3
		public virtual void OnPageGotFocus(EventArgs e)
		{
			if (this.PageGotFocus != null)
			{
				this.PageGotFocus(this, e);
			}
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000C6FA File Offset: 0x0000B6FA
		public virtual void OnPageLostFocus(EventArgs e)
		{
			if (this.PageLostFocus != null)
			{
				this.PageLostFocus(this, e);
			}
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000C711 File Offset: 0x0000B711
		public virtual void OnPageDragStart(MouseEventArgs e)
		{
			if (this.PageDragStart != null)
			{
				this.PageDragStart(this, e);
			}
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000C728 File Offset: 0x0000B728
		public virtual void OnPageDragMove(MouseEventArgs e)
		{
			if (this.PageDragMove != null)
			{
				this.PageDragMove(this, e);
			}
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000C73F File Offset: 0x0000B73F
		public virtual void OnPageDragEnd(MouseEventArgs e)
		{
			if (this.PageDragEnd != null)
			{
				this.PageDragEnd(this, e);
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000C756 File Offset: 0x0000B756
		public virtual void OnPageDragQuit(MouseEventArgs e)
		{
			if (this.PageDragQuit != null)
			{
				this.PageDragQuit(this, e);
			}
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000C76D File Offset: 0x0000B76D
		public virtual void OnDoubleClickTab(TabPage page)
		{
			if (this.DoubleClickTab != null)
			{
				this.DoubleClickTab(this, page);
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000C784 File Offset: 0x0000B784
		protected virtual void OnCloseButton(object sender, EventArgs e)
		{
			this.OnClosePressed(EventArgs.Empty);
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000C791 File Offset: 0x0000B791
		protected virtual void OnLeftArrow(object sender, EventArgs e)
		{
			this._startPage--;
			this._recalculate = true;
			base.Invalidate();
		}

		// Token: 0x0600030E RID: 782 RVA: 0x0000C7AE File Offset: 0x0000B7AE
		protected virtual void OnRightArrow(object sender, EventArgs e)
		{
			this._startPage++;
			this._recalculate = true;
			base.Invalidate();
		}

		// Token: 0x0600030F RID: 783 RVA: 0x0000C7CC File Offset: 0x0000B7CC
		protected virtual void DefineFont(Font newFont)
		{
			base.Font = newFont;
			this._textHeight = newFont.Height;
			if (this._imageHeight >= this._textHeight)
			{
				this._imageGapTopExtra = 0;
				this._imageGapBottomExtra = 0;
			}
			else
			{
				int num = this._textHeight - this._imageHeight;
				this._imageGapTopExtra = num / 2;
				this._imageGapBottomExtra = num - this._imageGapTopExtra;
			}
		}

		// Token: 0x06000310 RID: 784 RVA: 0x0000C830 File Offset: 0x0000B830
		protected virtual void DefineBackColor(Color newColor)
		{
			base.BackColor = newColor;
			this._backLight = ControlPaint.Light(newColor);
			this._backLightLight = ControlPaint.LightLight(newColor);
			this._backDark = ControlPaint.Dark(newColor);
			this._backDarkDark = ControlPaint.DarkDark(newColor);
			this._backIDE = ColorHelper.TabBackgroundFromBaseColor(newColor);
		}

		// Token: 0x06000311 RID: 785 RVA: 0x0000C880 File Offset: 0x0000B880
		protected virtual void DefineButtonImages()
		{
			ImageAttributes imageAttributes = new ImageAttributes();
			ColorMap colorMap = new ColorMap();
			ColorMap colorMap2 = new ColorMap();
			colorMap.OldColor = Color.Black;
			colorMap.NewColor = this._buttonActiveColor;
			colorMap2.OldColor = Color.White;
			colorMap2.NewColor = this._buttonInactiveColor;
			imageAttributes.SetRemapTable(new ColorMap[]
			{
				colorMap,
				colorMap2
			}, ColorAdjustType.Bitmap);
			this._leftArrow.ImageAttributes = imageAttributes;
			this._rightArrow.ImageAttributes = imageAttributes;
			this._closeButton.ImageAttributes = imageAttributes;
		}

		// Token: 0x06000312 RID: 786 RVA: 0x0000C908 File Offset: 0x0000B908
		protected virtual void SetAppearance(TabControl.VisualAppearance appearance)
		{
			switch (appearance)
			{
			case TabControl.VisualAppearance.MultiDocument:
				this._shrinkPagesToFit = false;
				this._positionAtTop = true;
				this._showClose = true;
				this._showArrows = true;
				this._boldSelected = true;
				this._idePixelArea = true;
				this.IDEPixelBorder = false;
				break;
			case TabControl.VisualAppearance.MultiForm:
			case TabControl.VisualAppearance.MultiBox:
				this._shrinkPagesToFit = true;
				this._positionAtTop = false;
				this._showClose = false;
				this._showArrows = false;
				this._boldSelected = false;
				this._idePixelArea = true;
				this.IDEPixelBorder = false;
				break;
			}
			this._hotTrack = false;
			this._dimUnselected = true;
			if (this._tabPages.Count > 0)
			{
				this._startPage = 0;
			}
			else
			{
				this._startPage = -1;
			}
			this._appearance = appearance;
			this.SetStyleIndex();
		}

		// Token: 0x06000313 RID: 787 RVA: 0x0000C9CC File Offset: 0x0000B9CC
		protected virtual void SetStyleIndex()
		{
			switch (this._appearance)
			{
			case TabControl.VisualAppearance.MultiDocument:
			case TabControl.VisualAppearance.MultiForm:
				this._styleIndex = (int)this._style;
				break;
			case TabControl.VisualAppearance.MultiBox:
				this._styleIndex = 1;
				break;
			}
		}

		// Token: 0x06000314 RID: 788 RVA: 0x0000CA0C File Offset: 0x0000BA0C
		protected virtual bool HideTabsCalculation()
		{
			bool result = false;
			switch (this._hideTabsMode)
			{
			case TabControl.HideTabsModes.ShowAlways:
				result = false;
				break;
			case TabControl.HideTabsModes.HideAlways:
				result = true;
				break;
			case TabControl.HideTabsModes.HideUsingLogic:
				result = (this._tabPages.Count <= 1);
				break;
			case TabControl.HideTabsModes.HideWithoutMouse:
				result = !this._mouseOver;
				break;
			}
			return result;
		}

		// Token: 0x06000315 RID: 789 RVA: 0x0000CA68 File Offset: 0x0000BA68
		protected virtual void Recalculate()
		{
			this._recalculate = false;
			int num = TabControl._position[this._styleIndex, 4] + this._imageGapTopExtra + this._imageHeight + this._imageGapBottomExtra + TabControl._position[this._styleIndex, 6] + TabControl._position[this._styleIndex, 2];
			int num2 = TabControl._position[this._styleIndex, 0] + num + TabControl._position[this._styleIndex, 10];
			bool flag = this.HideTabsCalculation();
			if (flag)
			{
				this._pageAreaRect = new Rectangle(0, 0, base.Width, base.Height);
				this._tabsAreaRect = new Rectangle(0, 0, 0, 0);
			}
			else if (this._positionAtTop)
			{
				this._pageAreaRect = new Rectangle(0, num2, base.Width, base.Height - num2);
				this._tabsAreaRect = new Rectangle(0, 0, base.Width, num2);
			}
			else
			{
				this._tabsAreaRect = new Rectangle(0, base.Height - num2, base.Width, num2);
				this._pageAreaRect = new Rectangle(0, 0, base.Width, base.Height - num2);
			}
			int num3 = 0;
			if (!flag && this._tabPages.Count > 0)
			{
				Rectangle tabPosition;
				if (this._positionAtTop)
				{
					tabPosition = new Rectangle(0, this._tabsAreaRect.Bottom - num - TabControl._position[this._styleIndex, 0], TabControl._position[this._styleIndex, 1] + TabControl._position[this._styleIndex, 3], num);
				}
				else
				{
					tabPosition = new Rectangle(0, this._tabsAreaRect.Top + TabControl._position[this._styleIndex, 0], TabControl._position[this._styleIndex, 1] + TabControl._position[this._styleIndex, 3], num);
				}
				int num4 = this._tabsAreaRect.Left + TabControl._tabsAreaStartInset;
				num3 = this.GetMaximumDrawPos();
				int xWidth = num3 - num4;
				if (this._multiline)
				{
					this.RecalculateMultilineTabs(num4, num3, tabPosition, num);
				}
				else
				{
					this.RecalculateSinglelineTabs(xWidth, num4, tabPosition);
				}
			}
			this._pageRect = this._pageAreaRect;
			if (this._style == VisualStyle.Plain && this._appearance != TabControl.VisualAppearance.MultiBox)
			{
				this._pageRect = this._pageAreaRect;
				this._pageRect.X = this._pageRect.X + TabControl._plainBorderDouble;
				this._pageRect.Width = this._pageRect.Width - (TabControl._plainBorderDouble * 2 - 1);
				if (!this._positionAtTop)
				{
					this._pageRect.Y = this._pageRect.Y + TabControl._plainBorderDouble;
				}
				this._pageRect.Height = this._pageRect.Height - (TabControl._plainBorderDouble - 1);
				if (flag)
				{
					this._pageRect.Height = this._pageRect.Height - TabControl._plainBorderDouble;
					if (this._positionAtTop)
					{
						this._pageRect.Y = this._pageRect.Y + TabControl._plainBorderDouble;
					}
				}
			}
			int num5 = this._ctrlLeftOffset;
			int num6 = this._ctrlRightOffset;
			int num7 = this._ctrlTopOffset;
			int num8 = this._ctrlBottomOffset;
			if (this._idePixelBorder && this._style == VisualStyle.IDE)
			{
				num5 += 2;
				num6 += 2;
				if (this._positionAtTop || flag)
				{
					num8 += 2;
				}
				if (!this._positionAtTop || flag)
				{
					num7 += 2;
				}
			}
			Point location = new Point(this._pageRect.Left + num5, this._pageRect.Top + num7);
			Size size = new Size(this._pageRect.Width - num5 - num6, this._pageRect.Height - num7 - num8);
			if (this._style == VisualStyle.Plain && this._insetBorderPagesOnly)
			{
				location.X -= TabControl._plainBorderDouble;
				size.Width += TabControl._plainBorderDouble * 2;
				if (flag || this._positionAtTop)
				{
					size.Height += TabControl._plainBorderDouble;
				}
				if (flag || !this._positionAtTop)
				{
					location.Y -= TabControl._plainBorderDouble;
					size.Height += TabControl._plainBorderDouble;
				}
			}
			this._hostPanel.Size = size;
			this._hostPanel.Location = location;
			if (this._tabPages.Count > 0)
			{
				Rectangle rectangle = (Rectangle)this._tabRects[this._tabPages.Count - 1];
				this._rightScroll = (rectangle.Right > num3);
			}
			else
			{
				this._rightScroll = false;
			}
			this._leftScroll = (this._startPage > 0);
			this.RecalculateButtons();
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000CF0C File Offset: 0x0000BF0C
		protected virtual void RecalculateMultilineTabs(int xStartPos, int xEndPos, Rectangle tabPosition, int tabButtonHeight)
		{
			using (Graphics graphics = base.CreateGraphics())
			{
				if (this._appearance == TabControl.VisualAppearance.MultiBox)
				{
					xEndPos -= 2;
				}
				int num = 0;
				this._topYPos = tabPosition.Y;
				int num2 = xStartPos;
				int num3 = tabPosition.Y;
				int num4 = 0;
				int num5 = tabButtonHeight + 1;
				int num6 = 0;
				int num7 = 0;
				ArrayList arrayList = new ArrayList();
				arrayList.Add(new ArrayList());
				for (int i = 0; i < this._tabPages.Count; i++)
				{
					TabPage page = this._tabPages[i];
					int num8 = this.GetTabPageSpace(graphics, page);
					if (num > 0 && num2 + num8 > xEndPos)
					{
						num2 = xStartPos;
						num3 += num5;
						this._bottomYPos = tabPosition.Y;
						this._tabsAreaRect.Height = this._tabsAreaRect.Height + num5;
						this._pageAreaRect.Height = this._pageAreaRect.Height - num5;
						if (this._positionAtTop)
						{
							this._pageAreaRect.Y = this._pageAreaRect.Y + num5;
						}
						else
						{
							num7 -= num5;
							this._tabsAreaRect.Y = this._tabsAreaRect.Y - num5;
						}
						arrayList.Add(new ArrayList());
						num4++;
					}
					if (num8 > xEndPos - xStartPos)
					{
						num8 = xEndPos - xStartPos;
					}
					Rectangle rect = new Rectangle(num2, num3, num8, tabButtonHeight);
					ArrayList arrayList2 = arrayList[arrayList.Count - 1] as ArrayList;
					TabControl.MultiRect value = new TabControl.MultiRect(rect, i);
					arrayList2.Add(value);
					if (i == this._pageSelected)
					{
						num6 = num4;
					}
					num2 += num8 + 1;
					num++;
				}
				int num9 = 0;
				if (this._multilineFullWidth)
				{
					num4++;
				}
				foreach (object obj in arrayList)
				{
					ArrayList arrayList3 = (ArrayList)obj;
					if (num9 < num4)
					{
						int count = arrayList3.Count;
						TabControl.MultiRect multiRect = (TabControl.MultiRect)arrayList3[count - 1];
						if (multiRect.Rect.Right < xEndPos - 1)
						{
							int num10 = (xEndPos - multiRect.Rect.Right - 1) / count;
							int num11 = 0;
							for (int j = 0; j < count; j++)
							{
								TabControl.MultiRect multiRect2 = (TabControl.MultiRect)arrayList3[j];
								multiRect2.X += num11;
								multiRect2.Width += num10;
								num11 += num10;
							}
							multiRect.Width += xEndPos - multiRect.Rect.Right - 1;
						}
					}
					num9++;
				}
				if (this._positionAtTop)
				{
					if (num6 != arrayList.Count - 1)
					{
						ArrayList arrayList4 = (ArrayList)arrayList[arrayList.Count - 1];
						int y = ((TabControl.MultiRect)arrayList4[0]).Rect.Y;
						for (int k = num6 + 1; k < arrayList.Count; k++)
						{
							ArrayList arrayList5 = (ArrayList)arrayList[k];
							for (int l = 0; l < arrayList5.Count; l++)
							{
								TabControl.MultiRect multiRect3 = (TabControl.MultiRect)arrayList5[l];
								multiRect3.Y -= num5;
							}
						}
						ArrayList arrayList6 = (ArrayList)arrayList[num6];
						for (int m = 0; m < arrayList6.Count; m++)
						{
							TabControl.MultiRect multiRect4 = (TabControl.MultiRect)arrayList6[m];
							multiRect4.Y = y;
						}
					}
				}
				else if (num6 != 0)
				{
					ArrayList arrayList7 = (ArrayList)arrayList[0];
					int y2 = ((TabControl.MultiRect)arrayList7[0]).Rect.Y;
					for (int n = 0; n < num6; n++)
					{
						ArrayList arrayList8 = (ArrayList)arrayList[n];
						for (int num12 = 0; num12 < arrayList8.Count; num12++)
						{
							TabControl.MultiRect multiRect5 = (TabControl.MultiRect)arrayList8[num12];
							multiRect5.Y += num5;
						}
					}
					ArrayList arrayList9 = (ArrayList)arrayList[num6];
					for (int num13 = 0; num13 < arrayList9.Count; num13++)
					{
						TabControl.MultiRect multiRect6 = (TabControl.MultiRect)arrayList9[num13];
						multiRect6.Y = y2;
					}
				}
				foreach (object obj2 in arrayList)
				{
					ArrayList arrayList10 = (ArrayList)obj2;
					foreach (object obj3 in arrayList10)
					{
						TabControl.MultiRect multiRect7 = (TabControl.MultiRect)obj3;
						Rectangle rect2 = multiRect7.Rect;
						rect2.Y += num7;
						this._tabRects[multiRect7.Index] = rect2;
					}
				}
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000D488 File Offset: 0x0000C488
		protected virtual void RecalculateSinglelineTabs(int xWidth, int xStartPos, Rectangle tabPosition)
		{
			using (Graphics graphics = base.CreateGraphics())
			{
				this._topYPos = tabPosition.Y;
				this._bottomYPos = this._topYPos;
				for (int i = 0; i < this._tabPages.Count; i++)
				{
					if (i < this._startPage)
					{
						this._tabRects[i] = this._nullPosition;
					}
					else
					{
						this._tabRects[i] = tabPosition;
					}
				}
				xWidth -= this._tabPages.Count * (tabPosition.Width + 1);
				if (xWidth > 0)
				{
					ArrayList arrayList = new ArrayList();
					ArrayList arrayList2 = new ArrayList();
					for (int j = this._startPage; j < this._tabPages.Count; j++)
					{
						arrayList.Add(this._tabPages[j]);
					}
					int num;
					do
					{
						arrayList2 = arrayList;
						arrayList = new ArrayList();
						if (this._shrinkPagesToFit)
						{
							num = xWidth / this._tabPages.Count;
						}
						else
						{
							num = 999;
						}
						foreach (object obj in arrayList2)
						{
							TabPage tabPage = (TabPage)obj;
							int index = this._tabPages.IndexOf(tabPage);
							Rectangle rectangle = (Rectangle)this._tabRects[index];
							int num2 = this.GetTabPageSpace(graphics, tabPage) - rectangle.Width;
							if (num2 > num)
							{
								num2 = num;
								arrayList.Add(tabPage);
							}
							rectangle.Width += num2;
							this._tabRects[index] = rectangle;
							xWidth -= num2;
						}
					}
					while (arrayList.Count > 0 && num > 0 && xWidth > 0);
				}
				for (int k = this._startPage; k < this._tabPages.Count; k++)
				{
					Rectangle rectangle2 = (Rectangle)this._tabRects[k];
					rectangle2.X = xStartPos;
					this._tabRects[k] = rectangle2;
					xStartPos += rectangle2.Width + 1;
				}
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000D6F4 File Offset: 0x0000C6F4
		protected virtual void RecalculateButtons()
		{
			int num3;
			if (this._multiline)
			{
				int num = TabControl._position[this._styleIndex, 4] + this._imageGapTopExtra + this._imageHeight + this._imageGapBottomExtra + TabControl._position[this._styleIndex, 6] + TabControl._position[this._styleIndex, 2];
				int num2 = TabControl._position[this._styleIndex, 0] + num + TabControl._position[this._styleIndex, 10];
				num3 = TabControl._position[this._styleIndex, 11] + (num2 - TabControl._buttonHeight) / 2;
				if (!this._positionAtTop)
				{
					num3 = this._tabsAreaRect.Height - num3 - TabControl._buttonHeight;
				}
			}
			else
			{
				num3 = TabControl._position[this._styleIndex, 11] + (this._tabsAreaRect.Height - TabControl._buttonHeight) / 2;
			}
			int num4 = this._tabsAreaRect.Right - TabControl._buttonWidth - TabControl._buttonGap;
			if (this._showClose)
			{
				this._closeButton.Location = new Point(num4, this._tabsAreaRect.Top + num3);
				if (num4 < 1)
				{
					this._closeButton.Hide();
				}
				else
				{
					this._closeButton.Show();
				}
				num4 -= TabControl._buttonWidth;
			}
			else
			{
				this._closeButton.Hide();
			}
			if (this._showArrows)
			{
				this._rightArrow.Location = new Point(num4, this._tabsAreaRect.Top + num3);
				if (num4 < 1)
				{
					this._rightArrow.Hide();
				}
				else
				{
					this._rightArrow.Show();
				}
				num4 -= TabControl._buttonWidth;
				this._leftArrow.Location = new Point(num4, this._tabsAreaRect.Top + num3);
				if (num4 < 1)
				{
					this._leftArrow.Hide();
				}
				else
				{
					this._leftArrow.Show();
				}
				num4 -= TabControl._buttonWidth;
				this._leftArrow.Enabled = this._leftScroll;
				this._rightArrow.Enabled = this._rightScroll;
			}
			else
			{
				this._leftArrow.Hide();
				this._rightArrow.Hide();
			}
			if (this._appearance == TabControl.VisualAppearance.MultiBox || this._style == VisualStyle.Plain)
			{
				this._closeButton.BackColor = (this._leftArrow.BackColor = (this._rightArrow.BackColor = this.BackColor));
			}
			else
			{
				this._closeButton.BackColor = (this._leftArrow.BackColor = (this._rightArrow.BackColor = this._backIDE));
			}
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000D990 File Offset: 0x0000C990
		protected virtual int GetMaximumDrawPos()
		{
			int num = this._tabsAreaRect.Right - TabControl._tabsAreaEndInset;
			if (this._showClose)
			{
				num -= TabControl._buttonWidth + TabControl._buttonGap;
			}
			if (this._showArrows)
			{
				num -= TabControl._buttonWidth * 2;
			}
			return num;
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000D9DC File Offset: 0x0000C9DC
		protected virtual int GetTabPageSpace(Graphics g, TabPage page)
		{
			int num = TabControl._position[this._styleIndex, 1] + TabControl._position[this._styleIndex, 3];
			if (page.Icon != null || ((this._imageList != null || page.ImageList != null) && page.ImageIndex != -1))
			{
				num += TabControl._position[this._styleIndex, 5] + this._imageWidth + TabControl._position[this._styleIndex, 7];
			}
			if (page.Title.Length > 0 && (!this._selectedTextOnly || (this._selectedTextOnly && this._pageSelected == this._tabPages.IndexOf(page))))
			{
				Font font = base.Font;
				if (this._boldSelected && page.Selected)
				{
					font = new Font(font, FontStyle.Bold);
				}
				SizeF sizeF = g.MeasureString(page.Title, font);
				num += TabControl._position[this._styleIndex, 9] + (int)sizeF.Width + 1;
			}
			return num;
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000DADF File Offset: 0x0000CADF
		protected override void OnPaintBackground(PaintEventArgs e)
		{
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000DAE4 File Offset: 0x0000CAE4
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this._recalculate)
			{
				this.Recalculate();
			}
			using (SolidBrush solidBrush = new SolidBrush(this.BackColor))
			{
				e.Graphics.FillRectangle(solidBrush, this._pageAreaRect);
				if (this._style == VisualStyle.Plain || this._appearance == TabControl.VisualAppearance.MultiBox)
				{
					e.Graphics.FillRectangle(solidBrush, this._tabsAreaRect);
				}
				else
				{
					using (SolidBrush solidBrush2 = new SolidBrush(this._backIDE))
					{
						e.Graphics.FillRectangle(solidBrush2, this._tabsAreaRect);
					}
				}
			}
			if (this._appearance != TabControl.VisualAppearance.MultiBox)
			{
				bool flag = this.HideTabsCalculation();
				switch (this._style)
				{
				case VisualStyle.IDE:
					using (Pen pen = new Pen(this._backDarkDark))
					{
						using (Pen pen2 = new Pen(this._backDark))
						{
							using (Pen pen3 = new Pen(this._backLightLight))
							{
								using (Pen pen4 = new Pen(base.BackColor))
								{
									int num = TabControl._position[this._styleIndex, 0];
									if (this._positionAtTop)
									{
										using (SolidBrush solidBrush3 = new SolidBrush(base.BackColor))
										{
											e.Graphics.FillRectangle(solidBrush3, 0, this._tabsAreaRect.Bottom - num, this._tabsAreaRect.Width, num);
										}
										int num2 = 0;
										if (this._idePixelBorder)
										{
											using (new Pen(ControlPaint.LightLight(this.ForeColor)))
											{
												e.Graphics.DrawRectangle(pen2, 0, 0, base.Width - 1, base.Height - 1);
											}
											num2++;
										}
										else if (this._idePixelArea)
										{
											e.Graphics.DrawLine(pen2, 0, this._tabsAreaRect.Top, this._tabsAreaRect.Width, this._tabsAreaRect.Top);
										}
										if (!flag)
										{
											e.Graphics.DrawLine(pen3, num2, this._tabsAreaRect.Bottom - num, this._tabsAreaRect.Width - num2 * 2, this._tabsAreaRect.Bottom - num);
										}
									}
									else
									{
										using (SolidBrush solidBrush4 = new SolidBrush(base.BackColor))
										{
											e.Graphics.FillRectangle(solidBrush4, 0, this._tabsAreaRect.Top, this._tabsAreaRect.Width, num);
										}
										int num3 = 0;
										if (this._idePixelBorder)
										{
											using (new Pen(ControlPaint.LightLight(this.ForeColor)))
											{
												e.Graphics.DrawRectangle(pen2, 0, 0, base.Width - 1, base.Height - 1);
											}
											num3++;
										}
										else if (this._idePixelArea)
										{
											e.Graphics.DrawLine(pen4, 0, this._tabsAreaRect.Bottom - 1, this._tabsAreaRect.Width, this._tabsAreaRect.Bottom - 1);
										}
										if (!flag)
										{
											e.Graphics.DrawLine(pen, num3, this._tabsAreaRect.Top + 2, this._tabsAreaRect.Width - num3 * 2, this._tabsAreaRect.Top + 2);
										}
									}
								}
							}
						}
					}
					break;
				case VisualStyle.Plain:
				{
					int num4 = this._pageAreaRect.Height + TabControl._plainBorderDouble;
					int num5 = this._pageAreaRect.Top;
					if (flag)
					{
						num4 -= TabControl._plainBorderDouble;
					}
					else if (this._positionAtTop)
					{
						num5 -= TabControl._plainBorderDouble;
					}
					if (this._insetBorderPagesOnly)
					{
						if (!flag)
						{
							DrawHelper.DrawPlainRaisedBorderTopOrBottom(e.Graphics, new Rectangle(0, num5, base.Width, num4), this._backLightLight, base.BackColor, this._backDark, this._backDarkDark, this._positionAtTop);
						}
					}
					else
					{
						DrawHelper.DrawPlainRaisedBorder(e.Graphics, new Rectangle(this._pageAreaRect.Left, num5, this._pageAreaRect.Width, num4), this._backLightLight, base.BackColor, this._backDark, this._backDarkDark);
					}
					if (this._tabPages.Count > 0 && this._insetPlain)
					{
						Rectangle rectangle = new Rectangle(this._pageAreaRect.Left + TabControl._plainBorder, num5 + TabControl._plainBorder, this._pageAreaRect.Width - TabControl._plainBorderDouble, num4 - TabControl._plainBorderDouble);
						if (this._insetBorderPagesOnly)
						{
							if (!flag)
							{
								DrawHelper.DrawPlainSunkenBorderTopOrBottom(e.Graphics, new Rectangle(0, rectangle.Top, base.Width, rectangle.Height), this._backLightLight, base.BackColor, this._backDark, this._backDarkDark, this._positionAtTop);
							}
						}
						else
						{
							DrawHelper.DrawPlainSunkenBorder(e.Graphics, new Rectangle(rectangle.Left, rectangle.Top, rectangle.Width, rectangle.Height), this._backLightLight, base.BackColor, this._backDark, this._backDarkDark);
						}
					}
					break;
				}
				}
			}
			this.ClipDrawingTabs(e.Graphics);
			foreach (object obj in this._tabPages)
			{
				TabPage page = (TabPage)obj;
				this.DrawTab(page, e.Graphics, false);
			}
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000E164 File Offset: 0x0000D164
		protected virtual Rectangle ClippingRectangle()
		{
			int num = this._tabsAreaRect.Width - this.GetMaximumDrawPos();
			return new Rectangle(this._tabsAreaRect.Left, this._tabsAreaRect.Top, this._tabsAreaRect.Width - num, this._tabsAreaRect.Height);
		}

		// Token: 0x0600031E RID: 798 RVA: 0x0000E1BC File Offset: 0x0000D1BC
		protected virtual void ClipDrawingTabs(Graphics g)
		{
			Rectangle rect = this.ClippingRectangle();
			g.Clip = new Region(rect);
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0000E1DC File Offset: 0x0000D1DC
		protected virtual void DrawTab(TabPage page, Graphics g, bool highlightText)
		{
			Rectangle rectTab = (Rectangle)this._tabRects[this._tabPages.IndexOf(page)];
			this.DrawTabBorder(ref rectTab, page, g);
			int xDraw = rectTab.Left + TabControl._position[this._styleIndex, 1];
			int xMax = rectTab.Right - TabControl._position[this._styleIndex, 3];
			this.DrawTabImage(rectTab, page, g, xMax, ref xDraw);
			this.DrawTabText(rectTab, page, g, highlightText, xMax, xDraw);
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0000E264 File Offset: 0x0000D264
		protected virtual void DrawTabImage(Rectangle rectTab, TabPage page, Graphics g, int xMax, ref int xDraw)
		{
			Icon icon = page.Icon;
			Image image = null;
			if (icon == null && page.ImageIndex != -1)
			{
				try
				{
					ImageList imageList = page.ImageList;
					if (imageList == null)
					{
						imageList = this._imageList;
					}
					if (imageList != null)
					{
						image = imageList.Images[page.ImageIndex];
					}
				}
				catch (Exception)
				{
					image = TabControl._internalImages.Images[5];
				}
			}
			if ((image != null || icon != null) && xDraw + TabControl._position[this._styleIndex, 5] <= xMax)
			{
				xDraw += TabControl._position[this._styleIndex, 5];
				int num = rectTab.Top + TabControl._position[this._styleIndex, 4] + this._imageGapTopExtra;
				if (xDraw + this._imageWidth <= xMax)
				{
					if (image != null)
					{
						g.DrawImage(image, new Rectangle(xDraw, num, this._imageWidth, this._imageHeight));
					}
					else
					{
						g.DrawIcon(icon, new Rectangle(xDraw, num, this._imageWidth, this._imageHeight));
					}
					xDraw += this._imageWidth + TabControl._position[this._styleIndex, 7];
				}
				else
				{
					int num2 = xMax - xDraw;
					if (num2 > 0)
					{
						if (image != null)
						{
							g.DrawImage(image, new Point[]
							{
								new Point(xDraw, num),
								new Point(xDraw + num2, num),
								new Point(xDraw, num + this._imageHeight)
							}, new Rectangle(0, 0, num2, this._imageHeight), GraphicsUnit.Pixel);
						}
						xDraw = xMax;
					}
				}
			}
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0000E42C File Offset: 0x0000D42C
		protected virtual void DrawTabText(Rectangle rectTab, TabPage page, Graphics g, bool highlightText, int xMax, int xDraw)
		{
			if ((!this._selectedTextOnly || (this._selectedTextOnly && page.Selected)) && xDraw < xMax)
			{
				Font font = base.Font;
				Color color;
				if (highlightText)
				{
					color = this._hotTextColor;
				}
				else if (this._dimUnselected && !page.Selected)
				{
					color = this._textInactiveColor;
				}
				else
				{
					color = this._textColor;
				}
				if (this._boldSelected && page.Selected)
				{
					font = new Font(font, FontStyle.Bold);
				}
				Console.WriteLine("DrawText {0}", color.ToString());
				SolidBrush solidBrush = new SolidBrush(color);
				StringFormat stringFormat = new StringFormat();
				stringFormat.FormatFlags = (StringFormatFlags.NoWrap | StringFormatFlags.NoClip);
				stringFormat.Trimming = StringTrimming.EllipsisCharacter;
				stringFormat.Alignment = StringAlignment.Center;
				stringFormat.HotkeyPrefix = HotkeyPrefix.Show;
				int num = rectTab.Top + TabControl._position[this._styleIndex, 4];
				int num2 = rectTab.Bottom - TabControl._position[this._styleIndex, 6] - TabControl._position[this._styleIndex, 2];
				num += TabControl._position[this._styleIndex, 8];
				xDraw += TabControl._position[this._styleIndex, 9];
				if (xDraw < xMax)
				{
					Rectangle r = new Rectangle(xDraw, num, xMax - xDraw, num2 - num);
					g.DrawString(page.Title, font, solidBrush, r, stringFormat);
				}
				solidBrush.Dispose();
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000E598 File Offset: 0x0000D598
		protected virtual void DrawTabBorder(ref Rectangle rectTab, TabPage page, Graphics g)
		{
			if (this._appearance == TabControl.VisualAppearance.MultiBox)
			{
				rectTab.Y -= TabControl._multiBoxAdjust;
				this.DrawMultiBoxBorder(page, g, rectTab);
			}
			else
			{
				switch (this._style)
				{
				case VisualStyle.IDE:
					this.DrawIDETabBorder(page, g, rectTab);
					break;
				case VisualStyle.Plain:
					this.DrawPlainTabBorder(page, g, rectTab);
					break;
				}
			}
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000E608 File Offset: 0x0000D608
		protected virtual void DrawMultiBoxBorder(TabPage page, Graphics g, Rectangle rectPage)
		{
			if (page.Selected)
			{
				using (SolidBrush solidBrush = new SolidBrush(this._backLightLight))
				{
					g.FillRectangle(solidBrush, rectPage);
				}
				using (Pen pen = new Pen(this._backDarkDark))
				{
					g.DrawRectangle(pen, rectPage);
				}
			}
			else
			{
				using (SolidBrush solidBrush2 = new SolidBrush(this.BackColor))
				{
					g.FillRectangle(solidBrush2, rectPage.X + 1, rectPage.Y, rectPage.Width - 1, rectPage.Height);
				}
				int num = this._tabPages.IndexOf(page);
				bool flag = num == this._tabPages.Count - 1 || (num < this._tabPages.Count - 1 && !this._tabPages[num + 1].Selected);
				if (this._multiline && !flag)
				{
					flag = true;
					if (num < this._tabPages.Count - 1 && this._tabPages[num + 1].Selected)
					{
						Rectangle rectangle = (Rectangle)this._tabRects[num];
						Rectangle rectangle2 = (Rectangle)this._tabRects[num + 1];
						if (rectangle.Y == rectangle2.Y)
						{
							flag = false;
						}
					}
				}
				if (flag)
				{
					using (Pen pen2 = new Pen(this._backLightLight))
					{
						using (Pen pen3 = new Pen(this._backDark))
						{
							g.DrawLine(pen3, rectPage.Right, rectPage.Top + 2, rectPage.Right, rectPage.Bottom - TabControl._position[this._styleIndex, 10] - 1);
							g.DrawLine(pen2, rectPage.Right + 1, rectPage.Top + 2, rectPage.Right + 1, rectPage.Bottom - TabControl._position[this._styleIndex, 10] - 1);
						}
					}
				}
			}
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000E89C File Offset: 0x0000D89C
		protected virtual void DrawPlainTabBorder(TabPage page, Graphics g, Rectangle rectPage)
		{
			using (Pen pen = new Pen(this._backLightLight))
			{
				using (Pen pen2 = new Pen(this._backDark))
				{
					using (Pen pen3 = new Pen(this._backDarkDark))
					{
						int num = 0;
						int num2 = 0;
						using (SolidBrush solidBrush = new SolidBrush(base.BackColor))
						{
							if (page.Selected)
							{
								int y;
								if (this._positionAtTop)
								{
									y = rectPage.Top + TabControl._position[this._styleIndex, 0] / 2;
								}
								else
								{
									y = rectPage.Top - TabControl._position[this._styleIndex, 0] / 2;
								}
								Rectangle rect = new Rectangle(rectPage.Left, y, rectPage.Width - 1, rectPage.Height);
								g.FillRectangle(solidBrush, rect);
								num = -2;
								num2 = -1;
							}
						}
						if (this._positionAtTop)
						{
							g.DrawLine(pen, rectPage.Left, rectPage.Bottom, rectPage.Left, rectPage.Top + 2);
							g.DrawLine(pen, rectPage.Left + 1, rectPage.Top + 1, rectPage.Left + 1, rectPage.Top + 2);
							g.DrawLine(pen, rectPage.Left + 2, rectPage.Top + 1, rectPage.Right - 2, rectPage.Top + 1);
							g.DrawLine(pen3, rectPage.Right, rectPage.Bottom - num2, rectPage.Right, rectPage.Top + 2);
							g.DrawLine(pen2, rectPage.Right - 1, rectPage.Bottom - num2, rectPage.Right - 1, rectPage.Top + 2);
							g.DrawLine(pen2, rectPage.Right - 2, rectPage.Top + 1, rectPage.Right - 2, rectPage.Top + 2);
							g.DrawLine(pen3, rectPage.Right - 2, rectPage.Top, rectPage.Right, rectPage.Top + 2);
						}
						else
						{
							g.DrawLine(pen, rectPage.Left, rectPage.Top + num, rectPage.Left, rectPage.Bottom - 2);
							g.DrawLine(pen2, rectPage.Left + 1, rectPage.Bottom - 1, rectPage.Left + 1, rectPage.Bottom - 2);
							g.DrawLine(pen2, rectPage.Left + 2, rectPage.Bottom - 1, rectPage.Right - 2, rectPage.Bottom - 1);
							g.DrawLine(pen3, rectPage.Left + 2, rectPage.Bottom, rectPage.Right - 2, rectPage.Bottom);
							g.DrawLine(pen3, rectPage.Right, rectPage.Top, rectPage.Right, rectPage.Bottom - 2);
							g.DrawLine(pen2, rectPage.Right - 1, rectPage.Top + num2, rectPage.Right - 1, rectPage.Bottom - 2);
							g.DrawLine(pen2, rectPage.Right - 2, rectPage.Bottom - 1, rectPage.Right - 2, rectPage.Bottom - 2);
							g.DrawLine(pen3, rectPage.Right - 2, rectPage.Bottom, rectPage.Right, rectPage.Bottom - 2);
						}
					}
				}
			}
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000EC6C File Offset: 0x0000DC6C
		protected virtual void DrawIDETabBorder(TabPage page, Graphics g, Rectangle rectPage)
		{
			using (Pen pen = new Pen(this._backLightLight))
			{
				using (Pen pen2 = new Pen(base.BackColor))
				{
					using (new Pen(this._backDark))
					{
						using (Pen pen4 = new Pen(this._backDarkDark))
						{
							if (page.Selected)
							{
								using (SolidBrush solidBrush = new SolidBrush(this.BackColor))
								{
									g.FillRectangle(solidBrush, rectPage);
								}
								if (this._positionAtTop)
								{
									g.DrawLine(pen2, rectPage.Left, rectPage.Bottom, rectPage.Right - 1, rectPage.Bottom);
									g.DrawLine(pen4, rectPage.Right, rectPage.Top, rectPage.Right, rectPage.Bottom);
								}
								else
								{
									g.DrawLine(pen, rectPage.Left, rectPage.Top - 1, rectPage.Left, rectPage.Bottom);
									g.DrawLine(pen4, rectPage.Left + 1, rectPage.Bottom, rectPage.Right, rectPage.Bottom);
									g.DrawLine(pen4, rectPage.Right, rectPage.Top - 1, rectPage.Right, rectPage.Bottom);
									g.DrawLine(pen2, rectPage.Left + 1, rectPage.Top - 1, rectPage.Right - 1, rectPage.Top - 1);
								}
							}
							else
							{
								using (SolidBrush solidBrush2 = new SolidBrush(this._backIDE))
								{
									g.FillRectangle(solidBrush2, rectPage);
								}
								int num = this._tabPages.IndexOf(page);
								bool flag = num == this._tabPages.Count - 1 || (num < this._tabPages.Count - 1 && !this._tabPages[num + 1].Selected);
								if (this._multiline && !flag)
								{
									flag = true;
									if (num < this._tabPages.Count - 1 && this._tabPages[num + 1].Selected)
									{
										Rectangle rectangle = (Rectangle)this._tabRects[num];
										Rectangle rectangle2 = (Rectangle)this._tabRects[num + 1];
										if (rectangle.Y == rectangle2.Y)
										{
											flag = false;
										}
									}
								}
								if (flag)
								{
									using (Pen pen5 = new Pen(this._textInactiveColor))
									{
										g.DrawLine(pen5, rectPage.Right, rectPage.Top + 2, rectPage.Right, rectPage.Bottom - TabControl._position[this._styleIndex, 10] - 1);
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000326 RID: 806 RVA: 0x0000EFF8 File Offset: 0x0000DFF8
		protected virtual void OnClearingPages()
		{
			if (this._pageSelected != -1)
			{
				this.DeselectPage(this._tabPages[this._pageSelected]);
				this._pageSelected = -1;
				this._startPage = -1;
			}
			foreach (object obj in this._tabPages)
			{
				TabPage page = (TabPage)obj;
				this.RemoveTabPage(page);
			}
			this._tabRects.Clear();
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0000F098 File Offset: 0x0000E098
		protected virtual void OnClearedPages()
		{
			this.Recalculate();
			this.OnSelectionChanging(EventArgs.Empty);
			this.OnSelectionChanged(EventArgs.Empty);
			base.Invalidate();
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0000F0BC File Offset: 0x0000E0BC
		protected virtual void OnInsertingPage(int index, object value)
		{
			if (this._pageSelected != -1 && this._pageSelected >= index)
			{
				this._pageSelected++;
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000F0E0 File Offset: 0x0000E0E0
		protected virtual void OnInsertedPage(int index, object value)
		{
			bool flag = false;
			TabPage tabPage = value as TabPage;
			tabPage.PropertyChanged += this.OnPagePropertyChanged;
			this.AddTabPage(tabPage);
			if (this._pageSelected == -1 || tabPage.Selected)
			{
				this.OnSelectionChanging(EventArgs.Empty);
				if (this._pageSelected != -1)
				{
					this.DeselectPage(this._tabPages[this._pageSelected]);
				}
				this._pageSelected = this._tabPages.IndexOf(tabPage);
				if (this._startPage == -1)
				{
					this._startPage = 0;
				}
				flag = true;
			}
			this._tabRects.Add(default(Rectangle));
			if (flag)
			{
				this.Recalculate();
				this.SelectPage(tabPage);
				this.OnSelectionChanged(EventArgs.Empty);
			}
			this.Recalculate();
			base.Invalidate();
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0000F1B4 File Offset: 0x0000E1B4
		protected virtual void OnRemovingPage(int index, object value)
		{
			TabPage tabPage = value as TabPage;
			tabPage.PropertyChanged -= this.OnPagePropertyChanged;
			this.RemoveTabPage(tabPage);
			this._changed = false;
			if (this._pageSelected == index)
			{
				this.OnSelectionChanging(EventArgs.Empty);
				this._changed = true;
				this.DeselectPage(tabPage);
			}
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000F20C File Offset: 0x0000E20C
		protected virtual void OnRemovedPage(int index, object value)
		{
			if (this._startPage >= index)
			{
				this._startPage--;
				if (this._startPage == -1 && this._tabPages.Count > 0)
				{
					this._startPage = 0;
				}
			}
			if (this._pageSelected >= index)
			{
				this._pageSelected--;
				if (this._pageSelected == -1 && this._tabPages.Count > 0)
				{
					this._pageSelected = 0;
				}
				if (this._pageSelected != -1)
				{
					this.SelectPage(this._tabPages[this._pageSelected]);
				}
			}
			if (this._changed)
			{
				this._changed = false;
				this.OnSelectionChanged(EventArgs.Empty);
			}
			this._tabRects.RemoveAt(0);
			this.Recalculate();
			base.Invalidate();
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000F2D8 File Offset: 0x0000E2D8
		protected virtual void AddTabPage(TabPage page)
		{
			page.Shown = false;
			if (page.Control != null)
			{
				Form form = page.Control as Form;
				page.Control.Hide();
				if (form == null)
				{
					page.Control.GotFocus += this.OnPageEnter;
					page.Control.LostFocus += this.OnPageLeave;
					page.Control.MouseEnter += this.OnPageMouseEnter;
					page.Control.MouseLeave += this.OnPageMouseLeave;
					page.Control.Dock = DockStyle.None;
					page.Control.Location = new Point(0, 0);
					page.Control.Size = this._hostPanel.Size;
					this._hostPanel.Controls.Add(page.Control);
				}
				else
				{
					form.Activated += this.OnPageEnter;
					form.Deactivate += this.OnPageLeave;
					form.MouseEnter += this.OnPageMouseEnter;
					form.MouseLeave += this.OnPageMouseLeave;
					form.TopLevel = false;
					form.Parent = this._hostPanel;
					form.FormBorderStyle = FormBorderStyle.None;
					form.Dock = DockStyle.None;
					form.Location = new Point(0, 0);
					form.Size = this._hostPanel.Size;
				}
				if (page.Control is Form || page.Control is Panel)
				{
					page.Control.MouseDown += this.OnPageMouseDown;
				}
				this.RecursiveMonitor(page.Control, true);
			}
			else
			{
				page.Hide();
				page.GotFocus += this.OnPageEnter;
				page.LostFocus += this.OnPageLeave;
				page.MouseEnter += this.OnPageMouseEnter;
				page.MouseLeave += this.OnPageMouseLeave;
				page.Dock = DockStyle.None;
				page.MouseDown += this.OnPageMouseDown;
				this.RecursiveMonitor(page, true);
				page.Location = new Point(0, 0);
				page.Size = this._hostPanel.Size;
				this._hostPanel.Controls.Add(page);
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000F535 File Offset: 0x0000E535
		protected virtual void RemoveTabPage(TabPage page)
		{
			if (page.Control != null)
			{
				this.RemoveTabPageControl(page.Control);
			}
			else
			{
				this.RemoveTabPagePanel(page);
			}
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000F554 File Offset: 0x0000E554
		protected virtual void RemoveTabPageControl(Control c)
		{
			this.RecursiveMonitor(c, false);
			Form form = c as Form;
			if (c is Form || c is Panel)
			{
				c.MouseDown -= this.OnPageMouseDown;
			}
			if (form == null)
			{
				c.GotFocus -= this.OnPageEnter;
				c.LostFocus -= this.OnPageLeave;
				c.MouseEnter -= this.OnPageMouseEnter;
				c.MouseLeave -= this.OnPageMouseLeave;
				ControlHelper.Remove(this._hostPanel.Controls, c);
			}
			else
			{
				form.Activated -= this.OnPageEnter;
				form.Deactivate -= this.OnPageLeave;
				form.MouseEnter -= this.OnPageMouseEnter;
				form.MouseLeave -= this.OnPageMouseLeave;
				ControlHelper.RemoveForm(this._hostPanel, form);
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000F650 File Offset: 0x0000E650
		protected virtual void RemoveTabPagePanel(TabPage page)
		{
			this.RecursiveMonitor(page, false);
			page.MouseDown -= this.OnPageMouseDown;
			page.GotFocus -= this.OnPageEnter;
			page.LostFocus -= this.OnPageLeave;
			page.MouseEnter -= this.OnPageMouseEnter;
			page.MouseLeave -= this.OnPageMouseLeave;
			ControlHelper.Remove(this._hostPanel.Controls, page);
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000F6D8 File Offset: 0x0000E6D8
		protected virtual void OnPageMouseDown(object sender, MouseEventArgs e)
		{
			Control control = sender as Control;
			if (!control.ContainsFocus)
			{
				control.Focus();
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0000F6FC File Offset: 0x0000E6FC
		protected virtual void RecursiveMonitor(Control top, bool monitor)
		{
			foreach (object obj in top.Controls)
			{
				Control control = (Control)obj;
				if (monitor)
				{
					control.GotFocus += this.OnPageEnter;
					control.LostFocus += this.OnPageLeave;
					control.MouseEnter += this.OnPageMouseEnter;
					control.MouseLeave += this.OnPageMouseLeave;
				}
				else
				{
					control.GotFocus -= this.OnPageEnter;
					control.LostFocus -= this.OnPageLeave;
					control.MouseEnter -= this.OnPageMouseEnter;
					control.MouseLeave -= this.OnPageMouseLeave;
				}
				this.RecursiveMonitor(control, monitor);
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000F808 File Offset: 0x0000E808
		protected virtual void OnPageEnter(object sender, EventArgs e)
		{
			this.OnPageGotFocus(e);
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000F811 File Offset: 0x0000E811
		protected virtual void OnPageLeave(object sender, EventArgs e)
		{
			this.OnPageLostFocus(e);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000F81A File Offset: 0x0000E81A
		protected virtual void OnPageMouseEnter(object sender, EventArgs e)
		{
			this._mouseOver = true;
			this._overTimer.Stop();
			if (this._hideTabsMode == TabControl.HideTabsModes.HideWithoutMouse)
			{
				this.Recalculate();
				base.Invalidate();
			}
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000F843 File Offset: 0x0000E843
		protected virtual void OnPageMouseLeave(object sender, EventArgs e)
		{
			this._overTimer.Start();
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000F850 File Offset: 0x0000E850
		protected virtual void OnMouseTick(object sender, EventArgs e)
		{
			this._mouseOver = false;
			this._overTimer.Stop();
			if (this._hideTabsMode == TabControl.HideTabsModes.HideWithoutMouse)
			{
				this.Recalculate();
				base.Invalidate();
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000F87C File Offset: 0x0000E87C
		protected virtual void OnPagePropertyChanged(TabPage page, TabPage.Property prop, object oldValue)
		{
			switch (prop)
			{
			case TabPage.Property.Title:
			case TabPage.Property.ImageIndex:
			case TabPage.Property.ImageList:
			case TabPage.Property.Icon:
				this._recalculate = true;
				base.Invalidate();
				break;
			case TabPage.Property.Control:
			{
				Control control = oldValue as Control;
				if (control != null)
				{
					this.RemoveTabPageControl(control);
				}
				else
				{
					this.RemoveTabPagePanel(page);
				}
				this.AddTabPage(page);
				if (this._pageSelected != -1 && page == this._tabPages[this._pageSelected])
				{
					this.SelectPage(page);
				}
				this.Recalculate();
				base.Invalidate();
				break;
			}
			case TabPage.Property.Selected:
				if (page.Selected)
				{
					this.MovePageSelection(page);
					this.MakePageVisible(page);
				}
				break;
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000F928 File Offset: 0x0000E928
		protected virtual Control FindFocus(Control root)
		{
			Control result;
			if (root.Focused)
			{
				result = root;
			}
			else
			{
				foreach (object obj in root.Controls)
				{
					Control root2 = (Control)obj;
					Control control = this.FindFocus(root2);
					if (control != null)
					{
						return control;
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000F9AC File Offset: 0x0000E9AC
		protected virtual void DeselectPage(TabPage page)
		{
			page.Selected = false;
			if (page.Control != null)
			{
				if (this._recordFocus)
				{
					if (page.Control.ContainsFocus)
					{
						page.StartFocus = this.FindFocus(page.Control);
					}
					else
					{
						page.StartFocus = null;
					}
				}
				page.Control.Hide();
			}
			else
			{
				if (this._recordFocus)
				{
					if (page.ContainsFocus)
					{
						page.StartFocus = this.FindFocus(page);
					}
					else
					{
						page.StartFocus = null;
					}
				}
				page.Hide();
			}
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000FA31 File Offset: 0x0000EA31
		protected virtual void SelectPage(TabPage page)
		{
			page.Selected = true;
			if (page.Control != null)
			{
				this.HandleShowingTabPage(page, page.Control);
			}
			else
			{
				this.HandleShowingTabPage(page, page);
			}
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000FA5C File Offset: 0x0000EA5C
		protected virtual void HandleShowingTabPage(TabPage page, Control c)
		{
			if (!page.Shown)
			{
				Form form = c as Form;
				if (form != null && form.AutoScale)
				{
					c.Show();
					c.Hide();
				}
				page.Shown = true;
			}
			c.Show();
			if (page.StartFocus != null)
			{
				page.StartFocus.Focus();
			}
			else
			{
				c.Focus();
			}
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000FABC File Offset: 0x0000EABC
		protected virtual void MovePageSelection(TabPage page)
		{
			int num = this._tabPages.IndexOf(page);
			if (num != this._pageSelected)
			{
				this.OnSelectionChanging(EventArgs.Empty);
				if (this._pageSelected != -1)
				{
					this.DeselectPage(this._tabPages[this._pageSelected]);
				}
				this._pageSelected = num;
				if (this._pageSelected != -1)
				{
					this.SelectPage(this._tabPages[this._pageSelected]);
				}
				if (this._boldSelected || this._selectedTextOnly || !this._shrinkPagesToFit || this._multiline)
				{
					this.Recalculate();
					base.Invalidate();
				}
				this.OnSelectionChanged(EventArgs.Empty);
				base.Invalidate();
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000FB74 File Offset: 0x0000EB74
		internal bool WantDoubleClick(IntPtr hWnd, Point mousePos)
		{
			return this.ControlWantDoubleClick(hWnd, mousePos, this._leftArrow) || this.ControlWantDoubleClick(hWnd, mousePos, this._rightArrow) || this.ControlWantDoubleClick(hWnd, mousePos, this._closeButton);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000FBB6 File Offset: 0x0000EBB6
		internal void ExternalMouseTest(IntPtr hWnd, Point mousePos)
		{
			if (!this.ControlMouseTest(hWnd, mousePos, this._leftArrow) && !this.ControlMouseTest(hWnd, mousePos, this._rightArrow) && !this.ControlMouseTest(hWnd, mousePos, this._closeButton))
			{
				this.InternalMouseDown(mousePos);
			}
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000FBF0 File Offset: 0x0000EBF0
		protected virtual bool ControlWantDoubleClick(IntPtr hWnd, Point mousePos, Control check)
		{
			if (check.Visible)
			{
				if (check.Enabled && hWnd == check.Handle)
				{
					if (check == this._leftArrow)
					{
						this.OnLeftArrow(null, EventArgs.Empty);
					}
					if (check == this._rightArrow)
					{
						this.OnRightArrow(null, EventArgs.Empty);
					}
					return true;
				}
				Rectangle rectangle = new Rectangle(check.Location.X, check.Location.Y, check.Width, check.Height);
				if (rectangle.Contains(mousePos))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0000FC90 File Offset: 0x0000EC90
		protected virtual bool ControlMouseTest(IntPtr hWnd, Point mousePos, Control check)
		{
			bool result;
			if (hWnd == check.Handle && check.Visible && check.Enabled && check.ClientRectangle.Contains(mousePos))
			{
				if (check == this._leftArrow)
				{
					this.OnLeftArrow(null, EventArgs.Empty);
				}
				if (check == this._rightArrow)
				{
					this.OnRightArrow(null, EventArgs.Empty);
				}
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0000FD00 File Offset: 0x0000ED00
		protected override void OnDoubleClick(EventArgs e)
		{
			Point mousePosition = Control.MousePosition;
			int count = this._tabRects.Count;
			for (int i = 0; i < count; i++)
			{
				Rectangle rectangle = (Rectangle)this._tabRects[i];
				if (rectangle != this._nullPosition && base.RectangleToScreen(rectangle).Contains(mousePosition))
				{
					this.OnDoubleClickTab(this._tabPages[i]);
					break;
				}
			}
			base.OnDoubleClick(e);
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0000FD80 File Offset: 0x0000ED80
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (this._leftMouseDownDrag)
			{
				if (e.Button == MouseButtons.Left)
				{
					this.OnPageDragEnd(e);
				}
				else
				{
					this.OnPageDragQuit(e);
				}
				this._leftMouseDownDrag = false;
				this._ignoreDownDrag = true;
			}
			if (e.Button == MouseButtons.Left)
			{
				this._leftMouseDown = false;
			}
			else if (e.Button == MouseButtons.Right)
			{
				Point pt = new Point(e.X, e.Y);
				if (this._tabsAreaRect.Contains(pt))
				{
					CancelEventArgs cancelEventArgs = new CancelEventArgs();
					this.OnPopupMenuDisplay(cancelEventArgs);
					if (!cancelEventArgs.Cancel && this._contextMenu != null)
					{
						this._contextMenu.TrackPopup(base.PointToScreen(new Point(e.X, e.Y)));
					}
				}
			}
			base.OnMouseUp(e);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000FE4B File Offset: 0x0000EE4B
		protected override void OnMouseDown(MouseEventArgs e)
		{
			this.InternalMouseDown(new Point(e.X, e.Y));
			base.OnMouseDown(e);
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000FE6C File Offset: 0x0000EE6C
		protected virtual void InternalMouseDown(Point mousePos)
		{
			for (int i = 0; i < this._tabPages.Count; i++)
			{
				Rectangle rectangle = (Rectangle)this._tabRects[i];
				if (rectangle.Contains(mousePos))
				{
					if (this._leftArrow.Visible)
					{
						if (mousePos.X >= this._leftArrow.Left)
						{
							break;
						}
					}
					else if (this._closeButton.Visible && mousePos.X >= this._closeButton.Left)
					{
						break;
					}
					if (Control.MouseButtons == MouseButtons.Left)
					{
						this._leftMouseDown = true;
						this._ignoreDownDrag = false;
						this._leftMouseDownDrag = false;
						this._leftMouseDownPos = mousePos;
					}
					this.MovePageSelection(this._tabPages[i]);
					this.MakePageVisible(this._tabPages[i]);
					break;
				}
			}
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000FF54 File Offset: 0x0000EF54
		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (this._leftMouseDown)
			{
				if (!this._leftMouseDownDrag)
				{
					Point pt = new Point(e.X, e.Y);
					bool flag;
					if (this._dragFromControl)
					{
						flag = !base.ClientRectangle.Contains(pt);
					}
					else
					{
						Rectangle rectangle = new Rectangle(this._leftMouseDownPos, new Size(0, 0));
						rectangle.Inflate(SystemInformation.DoubleClickSize);
						flag = !rectangle.Contains(pt);
					}
					if (flag && !this._ignoreDownDrag)
					{
						this.OnPageDragStart(e);
						this._leftMouseDownDrag = true;
					}
				}
				else
				{
					this.OnPageDragMove(e);
				}
			}
			else if (this._hotTrack || this._hoverSelect)
			{
				int num = -1;
				bool flag2 = false;
				Point pt2 = new Point(e.X, e.Y);
				for (int i = 0; i < this._tabPages.Count; i++)
				{
					Rectangle rectangle2 = (Rectangle)this._tabRects[i];
					if (rectangle2.Contains(pt2))
					{
						num = i;
						break;
					}
				}
				if (this._hoverSelect && !this._multiline && num != -1 && num != this._pageSelected)
				{
					this.MovePageSelection(this._tabPages[num]);
					flag2 = true;
				}
				if (this._hotTrack && !flag2 && num != this._hotTrackPage)
				{
					Graphics graphics = base.CreateGraphics();
					this.ClipDrawingTabs(graphics);
					if (this._hotTrackPage != -1)
					{
						this.DrawTab(this._tabPages[this._hotTrackPage], graphics, false);
					}
					this._hotTrackPage = num;
					if (this._hotTrackPage != -1)
					{
						this.DrawTab(this._tabPages[this._hotTrackPage], graphics, true);
					}
					graphics.Dispose();
				}
			}
			base.OnMouseMove(e);
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0001011A File Offset: 0x0000F11A
		protected override void OnMouseEnter(EventArgs e)
		{
			this._mouseOver = true;
			this._overTimer.Stop();
			base.OnMouseEnter(e);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00010138 File Offset: 0x0000F138
		protected override void OnMouseLeave(EventArgs e)
		{
			if (this._hotTrack)
			{
				int num = -1;
				if (num != this._hotTrackPage)
				{
					Graphics graphics = base.CreateGraphics();
					this.ClipDrawingTabs(graphics);
					if (this._hotTrackPage != -1)
					{
						this.DrawTab(this._tabPages[this._hotTrackPage], graphics, false);
					}
					this._hotTrackPage = num;
					graphics.Dispose();
				}
			}
			this._overTimer.Start();
			base.OnMouseLeave(e);
		}

		// Token: 0x06000348 RID: 840 RVA: 0x000101A7 File Offset: 0x0000F1A7
		protected virtual void OnPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
		{
			if (this._defaultFont)
			{
				this.DefineFont(SystemInformation.MenuFont);
				this.Recalculate();
				base.Invalidate();
			}
		}

		// Token: 0x06000349 RID: 841 RVA: 0x000101C8 File Offset: 0x0000F1C8
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			if (this._defaultColor)
			{
				this.DefineBackColor(Control.DefaultBackColor);
				this.Recalculate();
				base.Invalidate();
			}
			base.OnSystemColorsChanged(e);
		}

		// Token: 0x040000B6 RID: 182
		protected static int[,] _position = new int[,]
		{
			{
				3,
				1,
				1,
				1,
				1,
				2,
				1,
				1,
				2,
				1,
				3,
				2
			},
			{
				6,
				2,
				2,
				3,
				3,
				1,
				1,
				0,
				1,
				1,
				2,
				0
			}
		};

		// Token: 0x040000B7 RID: 183
		protected static int _plainBorder = 3;

		// Token: 0x040000B8 RID: 184
		protected static int _plainBorderDouble = 6;

		// Token: 0x040000B9 RID: 185
		protected static int _tabsAreaStartInset = 5;

		// Token: 0x040000BA RID: 186
		protected static int _tabsAreaEndInset = 5;

		// Token: 0x040000BB RID: 187
		protected static float _alphaIDE = 1.5f;

		// Token: 0x040000BC RID: 188
		protected static int _buttonGap = 3;

		// Token: 0x040000BD RID: 189
		protected static int _buttonWidth = 14;

		// Token: 0x040000BE RID: 190
		protected static int _buttonHeight = 14;

		// Token: 0x040000BF RID: 191
		protected static int _imageButtonWidth = 12;

		// Token: 0x040000C0 RID: 192
		protected static int _imageButtonHeight = 12;

		// Token: 0x040000C1 RID: 193
		protected static int _multiBoxAdjust = 2;

		// Token: 0x040000C2 RID: 194
		protected readonly Rectangle _nullPosition = new Rectangle(-999, -999, 0, 0);

		// Token: 0x040000C3 RID: 195
		protected static ImageList _internalImages = ResourceHelper.LoadBitmapStrip(Type.GetType("Crownwood.Magic.Controls.TabControl"), "Crownwood.Magic.Resources.ImagesTabControl.bmp", new Size(TabControl._imageButtonWidth, TabControl._imageButtonHeight), new Point(0, 0));

		// Token: 0x040000C4 RID: 196
		protected int _textHeight;

		// Token: 0x040000C5 RID: 197
		protected int _imageWidth;

		// Token: 0x040000C6 RID: 198
		protected int _imageHeight;

		// Token: 0x040000C7 RID: 199
		protected int _imageGapTopExtra;

		// Token: 0x040000C8 RID: 200
		protected int _imageGapBottomExtra;

		// Token: 0x040000C9 RID: 201
		protected Rectangle _pageRect;

		// Token: 0x040000CA RID: 202
		protected Rectangle _pageAreaRect;

		// Token: 0x040000CB RID: 203
		protected Rectangle _tabsAreaRect;

		// Token: 0x040000CC RID: 204
		protected int _ctrlTopOffset;

		// Token: 0x040000CD RID: 205
		protected int _ctrlLeftOffset;

		// Token: 0x040000CE RID: 206
		protected int _ctrlRightOffset;

		// Token: 0x040000CF RID: 207
		protected int _ctrlBottomOffset;

		// Token: 0x040000D0 RID: 208
		protected int _styleIndex;

		// Token: 0x040000D1 RID: 209
		protected int _pageSelected;

		// Token: 0x040000D2 RID: 210
		protected int _startPage;

		// Token: 0x040000D3 RID: 211
		protected int _hotTrackPage;

		// Token: 0x040000D4 RID: 212
		protected int _topYPos;

		// Token: 0x040000D5 RID: 213
		protected int _bottomYPos;

		// Token: 0x040000D6 RID: 214
		protected int _leaveTimeout;

		// Token: 0x040000D7 RID: 215
		protected bool _dragFromControl;

		// Token: 0x040000D8 RID: 216
		protected bool _mouseOver;

		// Token: 0x040000D9 RID: 217
		protected bool _multiline;

		// Token: 0x040000DA RID: 218
		protected bool _multilineFullWidth;

		// Token: 0x040000DB RID: 219
		protected bool _shrinkPagesToFit;

		// Token: 0x040000DC RID: 220
		protected bool _changed;

		// Token: 0x040000DD RID: 221
		protected bool _positionAtTop;

		// Token: 0x040000DE RID: 222
		protected bool _showClose;

		// Token: 0x040000DF RID: 223
		protected bool _showArrows;

		// Token: 0x040000E0 RID: 224
		protected bool _insetPlain;

		// Token: 0x040000E1 RID: 225
		protected bool _insetBorderPagesOnly;

		// Token: 0x040000E2 RID: 226
		protected bool _selectedTextOnly;

		// Token: 0x040000E3 RID: 227
		protected bool _rightScroll;

		// Token: 0x040000E4 RID: 228
		protected bool _leftScroll;

		// Token: 0x040000E5 RID: 229
		protected bool _dimUnselected;

		// Token: 0x040000E6 RID: 230
		protected bool _boldSelected;

		// Token: 0x040000E7 RID: 231
		protected bool _hotTrack;

		// Token: 0x040000E8 RID: 232
		protected bool _hoverSelect;

		// Token: 0x040000E9 RID: 233
		protected bool _recalculate;

		// Token: 0x040000EA RID: 234
		protected bool _leftMouseDown;

		// Token: 0x040000EB RID: 235
		protected bool _leftMouseDownDrag;

		// Token: 0x040000EC RID: 236
		protected bool _ignoreDownDrag;

		// Token: 0x040000ED RID: 237
		protected bool _defaultColor;

		// Token: 0x040000EE RID: 238
		protected bool _defaultFont;

		// Token: 0x040000EF RID: 239
		protected bool _recordFocus;

		// Token: 0x040000F0 RID: 240
		protected bool _idePixelArea;

		// Token: 0x040000F1 RID: 241
		protected bool _idePixelBorder;

		// Token: 0x040000F2 RID: 242
		protected PopupMenu _contextMenu;

		// Token: 0x040000F3 RID: 243
		protected Point _leftMouseDownPos;

		// Token: 0x040000F4 RID: 244
		protected Color _hotTextColor;

		// Token: 0x040000F5 RID: 245
		protected Color _textColor;

		// Token: 0x040000F6 RID: 246
		protected Color _textInactiveColor;

		// Token: 0x040000F7 RID: 247
		protected Color _backIDE;

		// Token: 0x040000F8 RID: 248
		protected Color _buttonActiveColor;

		// Token: 0x040000F9 RID: 249
		protected Color _buttonInactiveColor;

		// Token: 0x040000FA RID: 250
		protected Color _backLight;

		// Token: 0x040000FB RID: 251
		protected Color _backLightLight;

		// Token: 0x040000FC RID: 252
		protected Color _backDark;

		// Token: 0x040000FD RID: 253
		protected Color _backDarkDark;

		// Token: 0x040000FE RID: 254
		protected VisualStyle _style;

		// Token: 0x040000FF RID: 255
		protected TabControl.HideTabsModes _hideTabsMode;

		// Token: 0x04000100 RID: 256
		protected Timer _overTimer;

		// Token: 0x04000101 RID: 257
		protected TabControl.HostPanel _hostPanel;

		// Token: 0x04000102 RID: 258
		protected TabControl.VisualAppearance _appearance;

		// Token: 0x04000103 RID: 259
		protected ImageList _imageList;

		// Token: 0x04000104 RID: 260
		protected ArrayList _tabRects;

		// Token: 0x04000105 RID: 261
		protected TabPageCollection _tabPages;

		// Token: 0x04000106 RID: 262
		protected InertButton _closeButton;

		// Token: 0x04000107 RID: 263
		protected InertButton _leftArrow;

		// Token: 0x04000108 RID: 264
		protected InertButton _rightArrow;

		// Token: 0x02000038 RID: 56
		public enum VisualAppearance
		{
			// Token: 0x04000115 RID: 277
			MultiDocument,
			// Token: 0x04000116 RID: 278
			MultiForm,
			// Token: 0x04000117 RID: 279
			MultiBox
		}

		// Token: 0x02000039 RID: 57
		public enum HideTabsModes
		{
			// Token: 0x04000119 RID: 281
			ShowAlways,
			// Token: 0x0400011A RID: 282
			HideAlways,
			// Token: 0x0400011B RID: 283
			HideUsingLogic,
			// Token: 0x0400011C RID: 284
			HideWithoutMouse
		}

		// Token: 0x0200003A RID: 58
		protected enum ImageStrip
		{
			// Token: 0x0400011E RID: 286
			LeftEnabled,
			// Token: 0x0400011F RID: 287
			LeftDisabled,
			// Token: 0x04000120 RID: 288
			RightEnabled,
			// Token: 0x04000121 RID: 289
			RightDisabled,
			// Token: 0x04000122 RID: 290
			Close,
			// Token: 0x04000123 RID: 291
			Error
		}

		// Token: 0x0200003B RID: 59
		protected enum PositionIndex
		{
			// Token: 0x04000125 RID: 293
			BorderTop,
			// Token: 0x04000126 RID: 294
			BorderLeft,
			// Token: 0x04000127 RID: 295
			BorderBottom,
			// Token: 0x04000128 RID: 296
			BorderRight,
			// Token: 0x04000129 RID: 297
			ImageGapTop,
			// Token: 0x0400012A RID: 298
			ImageGapLeft,
			// Token: 0x0400012B RID: 299
			ImageGapBottom,
			// Token: 0x0400012C RID: 300
			ImageGapRight,
			// Token: 0x0400012D RID: 301
			TextOffset,
			// Token: 0x0400012E RID: 302
			TextGapLeft,
			// Token: 0x0400012F RID: 303
			TabsBottomGap,
			// Token: 0x04000130 RID: 304
			ButtonOffset
		}

		// Token: 0x0200003C RID: 60
		protected class MultiRect
		{
			// Token: 0x0600034A RID: 842 RVA: 0x000101F0 File Offset: 0x0000F1F0
			public MultiRect(Rectangle rect, int index)
			{
				this._rect = rect;
				this._index = index;
			}

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x0600034B RID: 843 RVA: 0x00010208 File Offset: 0x0000F208
			public int Index
			{
				get
				{
					return this._index;
				}
			}

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x0600034C RID: 844 RVA: 0x00010220 File Offset: 0x0000F220
			// (set) Token: 0x0600034D RID: 845 RVA: 0x00010237 File Offset: 0x0000F237
			public Rectangle Rect
			{
				get
				{
					return this._rect;
				}
				set
				{
					this._rect = value;
				}
			}

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x0600034E RID: 846 RVA: 0x00010240 File Offset: 0x0000F240
			// (set) Token: 0x0600034F RID: 847 RVA: 0x0001025C File Offset: 0x0000F25C
			public int X
			{
				get
				{
					return this._rect.X;
				}
				set
				{
					this._rect.X = value;
				}
			}

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x06000350 RID: 848 RVA: 0x0001026C File Offset: 0x0000F26C
			// (set) Token: 0x06000351 RID: 849 RVA: 0x00010288 File Offset: 0x0000F288
			public int Y
			{
				get
				{
					return this._rect.Y;
				}
				set
				{
					this._rect.Y = value;
				}
			}

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x06000352 RID: 850 RVA: 0x00010298 File Offset: 0x0000F298
			// (set) Token: 0x06000353 RID: 851 RVA: 0x000102B4 File Offset: 0x0000F2B4
			public int Width
			{
				get
				{
					return this._rect.Width;
				}
				set
				{
					this._rect.Width = value;
				}
			}

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x06000354 RID: 852 RVA: 0x000102C4 File Offset: 0x0000F2C4
			// (set) Token: 0x06000355 RID: 853 RVA: 0x000102E0 File Offset: 0x0000F2E0
			public int Height
			{
				get
				{
					return this._rect.Height;
				}
				set
				{
					this._rect.Height = value;
				}
			}

			// Token: 0x04000131 RID: 305
			protected Rectangle _rect;

			// Token: 0x04000132 RID: 306
			protected int _index;
		}

		// Token: 0x0200003D RID: 61
		protected class HostPanel : Panel
		{
			// Token: 0x06000356 RID: 854 RVA: 0x000102EE File Offset: 0x0000F2EE
			public HostPanel()
			{
				base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, true);
			}

			// Token: 0x06000357 RID: 855 RVA: 0x00010304 File Offset: 0x0000F304
			protected override void OnResize(EventArgs e)
			{
				foreach (object obj in base.Controls)
				{
					Control control = (Control)obj;
					control.Size = base.Size;
				}
				base.OnResize(e);
			}
		}

		// Token: 0x0200003E RID: 62
		// (Invoke) Token: 0x06000359 RID: 857
		public delegate void DoubleClickTabHandler(TabControl sender, TabPage page);
	}
}
