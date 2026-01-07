using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using Crownwood.Magic.Common;
using Crownwood.Magic.Win32;

namespace Crownwood.Magic.Controls
{
	// Token: 0x02000024 RID: 36
	[ToolboxBitmap(typeof(TabbedGroups))]
	public class TabbedGroups : UserControl, ISupportInitialize, IMessageFilter
	{
		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000117 RID: 279 RVA: 0x00005FEB File Offset: 0x00004FEB
		// (remove) Token: 0x06000118 RID: 280 RVA: 0x00006004 File Offset: 0x00005004
		public event TabbedGroups.TabControlCreatedHandler TabControlCreated;

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000119 RID: 281 RVA: 0x0000601D File Offset: 0x0000501D
		// (remove) Token: 0x0600011A RID: 282 RVA: 0x00006036 File Offset: 0x00005036
		public event TabbedGroups.PageCloseRequestHandler PageCloseRequest;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x0600011B RID: 283 RVA: 0x0000604F File Offset: 0x0000504F
		// (remove) Token: 0x0600011C RID: 284 RVA: 0x00006068 File Offset: 0x00005068
		public event TabbedGroups.PageContextMenuHandler PageContextMenu;

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x0600011D RID: 285 RVA: 0x00006081 File Offset: 0x00005081
		// (remove) Token: 0x0600011E RID: 286 RVA: 0x0000609A File Offset: 0x0000509A
		public event TabbedGroups.GlobalSavingHandler GlobalSaving;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x0600011F RID: 287 RVA: 0x000060B3 File Offset: 0x000050B3
		// (remove) Token: 0x06000120 RID: 288 RVA: 0x000060CC File Offset: 0x000050CC
		public event TabbedGroups.GlobalLoadingHandler GlobalLoading;

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000121 RID: 289 RVA: 0x000060E5 File Offset: 0x000050E5
		// (remove) Token: 0x06000122 RID: 290 RVA: 0x000060FE File Offset: 0x000050FE
		public event TabbedGroups.PageSavingHandler PageSaving;

		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000123 RID: 291 RVA: 0x00006117 File Offset: 0x00005117
		// (remove) Token: 0x06000124 RID: 292 RVA: 0x00006130 File Offset: 0x00005130
		public event TabbedGroups.PageLoadingHandler PageLoading;

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x06000125 RID: 293 RVA: 0x00006149 File Offset: 0x00005149
		// (remove) Token: 0x06000126 RID: 294 RVA: 0x00006162 File Offset: 0x00005162
		public event EventHandler ProminentLeafChanged;

		// Token: 0x1400000F RID: 15
		// (add) Token: 0x06000127 RID: 295 RVA: 0x0000617B File Offset: 0x0000517B
		// (remove) Token: 0x06000128 RID: 296 RVA: 0x00006194 File Offset: 0x00005194
		public event EventHandler ActiveLeafChanged;

		// Token: 0x14000010 RID: 16
		// (add) Token: 0x06000129 RID: 297 RVA: 0x000061AD File Offset: 0x000051AD
		// (remove) Token: 0x0600012A RID: 298 RVA: 0x000061C6 File Offset: 0x000051C6
		public event EventHandler DirtyChanged;

		// Token: 0x14000011 RID: 17
		// (add) Token: 0x0600012B RID: 299 RVA: 0x000061DF File Offset: 0x000051DF
		// (remove) Token: 0x0600012C RID: 300 RVA: 0x000061F8 File Offset: 0x000051F8
		public event TabbedGroups.ExternalDropHandler ExternalDrop;

		// Token: 0x0600012D RID: 301 RVA: 0x00006211 File Offset: 0x00005211
		public TabbedGroups()
		{
			this.InternalConstruct(VisualStyle.IDE);
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00006220 File Offset: 0x00005220
		public TabbedGroups(VisualStyle style)
		{
			this.InternalConstruct(style);
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00006230 File Offset: 0x00005230
		protected void InternalConstruct(VisualStyle style)
		{
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, true);
			this.AllowDrop = true;
			this._style = style;
			this._numLeafs = 0;
			this._compacting = false;
			this._initializing = false;
			this._suspendLeafCount = 0;
			this._root = new TabGroupSequence(this);
			this.ResetProminentLeaf();
			this.ResetResizeBarVector();
			this.ResetResizeBarColor();
			this.ResetResizeBarLock();
			this.ResetLayoutLock();
			this.ResetCompactOptions();
			this.ResetDefaultGroupMinimumWidth();
			this.ResetDefaultGroupMinimumHeight();
			this.ResetActiveLeaf();
			this.ResetAutoCompact();
			this.ResetAtLeastOneLeaf();
			this.ResetCloseMenuText();
			this.ResetProminentMenuText();
			this.ResetRebalanceMenuText();
			this.ResetMovePreviousMenuText();
			this.ResetMoveNextMenuText();
			this.ResetNewVerticalMenuText();
			this.ResetNewHorizontalMenuText();
			this.ResetCloseShortcut();
			this.ResetProminentShortcut();
			this.ResetRebalanceShortcut();
			this.ResetMovePreviousShortcut();
			this.ResetMoveNextShortcut();
			this.ResetSplitVerticalShortcut();
			this.ResetSplitHorizontalShortcut();
			this.ResetImageList();
			this.ResetDisplayTabMode();
			this.ResetSaveControls();
			this.ResetAutoCalculateDirty();
			this.ResetDirty();
			this.ResetPageCloseWhenEmpty();
			Application.AddMessageFilter(this);
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00006340 File Offset: 0x00005340
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00006357 File Offset: 0x00005357
		[Category("TabbedGroups")]
		[DefaultValue(typeof(VisualStyle), "IDE")]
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
					this.Notify(TabGroupBase.NotifyCode.StyleChanged);
				}
			}
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00006370 File Offset: 0x00005370
		public void ResetStyle()
		{
			this.Style = VisualStyle.IDE;
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000637C File Offset: 0x0000537C
		[Browsable(false)]
		public TabGroupSequence RootSequence
		{
			get
			{
				return this._root;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00006394 File Offset: 0x00005394
		// (set) Token: 0x06000135 RID: 309 RVA: 0x000063AB File Offset: 0x000053AB
		[Category("TabbedGroups")]
		[DefaultValue(-1)]
		public int ResizeBarVector
		{
			get
			{
				return this._resizeBarVector;
			}
			set
			{
				if (this._resizeBarVector != value)
				{
					this._resizeBarVector = value;
					this.Notify(TabGroupBase.NotifyCode.ResizeBarVectorChanged);
				}
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x000063C4 File Offset: 0x000053C4
		public void ResetResizeBarVector()
		{
			this.ResizeBarVector = -1;
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000063D0 File Offset: 0x000053D0
		// (set) Token: 0x06000138 RID: 312 RVA: 0x000063E7 File Offset: 0x000053E7
		[Category("TabbedGroups")]
		public Color ResizeBarColor
		{
			get
			{
				return this._resizeBarColor;
			}
			set
			{
				if (!this._resizeBarColor.Equals(value))
				{
					this._resizeBarColor = value;
					this.Notify(TabGroupBase.NotifyCode.ResizeBarColorChanged);
				}
			}
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000640C File Offset: 0x0000540C
		protected bool ShouldSerializeResizeBackColor()
		{
			return this._resizeBarColor != base.BackColor;
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000642E File Offset: 0x0000542E
		public void ResetResizeBarColor()
		{
			this.ResizeBarColor = base.BackColor;
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600013B RID: 315 RVA: 0x0000643C File Offset: 0x0000543C
		// (set) Token: 0x0600013C RID: 316 RVA: 0x00006453 File Offset: 0x00005453
		[Category("TabbedGroups")]
		[DefaultValue(false)]
		public bool ResizeBarLock
		{
			get
			{
				return this._resizeBarLock;
			}
			set
			{
				this._resizeBarLock = value;
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000645C File Offset: 0x0000545C
		public void ResetResizeBarLock()
		{
			this.ResizeBarLock = false;
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00006468 File Offset: 0x00005468
		// (set) Token: 0x0600013F RID: 319 RVA: 0x0000647F File Offset: 0x0000547F
		[DefaultValue(false)]
		[Category("TabbedGroups")]
		public bool LayoutLock
		{
			get
			{
				return this._layoutLock;
			}
			set
			{
				this._layoutLock = value;
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00006488 File Offset: 0x00005488
		public void ResetLayoutLock()
		{
			this.LayoutLock = false;
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000141 RID: 321 RVA: 0x00006494 File Offset: 0x00005494
		// (set) Token: 0x06000142 RID: 322 RVA: 0x000064AB File Offset: 0x000054AB
		[Category("TabbedGroups")]
		public TabGroupLeaf ProminentLeaf
		{
			get
			{
				return this._prominentLeaf;
			}
			set
			{
				if (this._prominentLeaf != value)
				{
					this._prominentLeaf = value;
					if (this._autoCalculateDirty)
					{
						this._dirty = true;
					}
					this.Notify(TabGroupBase.NotifyCode.ProminentChanged);
					this.OnProminentLeafChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000143 RID: 323 RVA: 0x000064DE File Offset: 0x000054DE
		public void ResetProminentLeaf()
		{
			this.ProminentLeaf = null;
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000144 RID: 324 RVA: 0x000064E8 File Offset: 0x000054E8
		// (set) Token: 0x06000145 RID: 325 RVA: 0x000064FF File Offset: 0x000054FF
		[DefaultValue(typeof(TabbedGroups.CompactFlags), "All")]
		[Category("TabbedGroups")]
		public TabbedGroups.CompactFlags CompactOptions
		{
			get
			{
				return this._compactOptions;
			}
			set
			{
				this._compactOptions = value;
			}
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00006508 File Offset: 0x00005508
		public void ResetCompactOptions()
		{
			this.CompactOptions = TabbedGroups.CompactFlags.All;
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000147 RID: 327 RVA: 0x00006514 File Offset: 0x00005514
		// (set) Token: 0x06000148 RID: 328 RVA: 0x0000652B File Offset: 0x0000552B
		[DefaultValue(4)]
		[Category("TabbedGroups")]
		public int DefaultGroupMinimumWidth
		{
			get
			{
				return this._defMinWidth;
			}
			set
			{
				if (this._defMinWidth != value)
				{
					this._defMinWidth = value;
					this.Notify(TabGroupBase.NotifyCode.MinimumSizeChanged);
				}
			}
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00006544 File Offset: 0x00005544
		public void ResetDefaultGroupMinimumWidth()
		{
			this.DefaultGroupMinimumWidth = 4;
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00006550 File Offset: 0x00005550
		// (set) Token: 0x0600014B RID: 331 RVA: 0x00006567 File Offset: 0x00005567
		[DefaultValue(4)]
		[Category("TabbedGroups")]
		public int DefaultGroupMinimumHeight
		{
			get
			{
				return this._defMinHeight;
			}
			set
			{
				if (this._defMinHeight != value)
				{
					this._defMinHeight = value;
					this.Notify(TabGroupBase.NotifyCode.MinimumSizeChanged);
				}
			}
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00006580 File Offset: 0x00005580
		public void ResetDefaultGroupMinimumHeight()
		{
			this.DefaultGroupMinimumHeight = 4;
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600014D RID: 333 RVA: 0x0000658C File Offset: 0x0000558C
		// (set) Token: 0x0600014E RID: 334 RVA: 0x000065A3 File Offset: 0x000055A3
		[DefaultValue("&Close")]
		[Localizable(true)]
		[Category("Text String")]
		public string CloseMenuText
		{
			get
			{
				return this._closeMenuText;
			}
			set
			{
				this._closeMenuText = value;
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000065AC File Offset: 0x000055AC
		public void ResetCloseMenuText()
		{
			this.CloseMenuText = "&Close";
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000150 RID: 336 RVA: 0x000065BC File Offset: 0x000055BC
		// (set) Token: 0x06000151 RID: 337 RVA: 0x000065D3 File Offset: 0x000055D3
		[DefaultValue("Pro&minent")]
		[Localizable(true)]
		[Category("Text String")]
		public string ProminentMenuText
		{
			get
			{
				return this._prominentMenuText;
			}
			set
			{
				this._prominentMenuText = value;
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x000065DC File Offset: 0x000055DC
		public void ResetProminentMenuText()
		{
			this.ProminentMenuText = "Pro&minent";
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000153 RID: 339 RVA: 0x000065EC File Offset: 0x000055EC
		// (set) Token: 0x06000154 RID: 340 RVA: 0x00006603 File Offset: 0x00005603
		[DefaultValue("&Rebalance")]
		[Localizable(true)]
		[Category("Text String")]
		public string RebalanceMenuText
		{
			get
			{
				return this._rebalanceMenuText;
			}
			set
			{
				this._rebalanceMenuText = value;
			}
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000660C File Offset: 0x0000560C
		public void ResetRebalanceMenuText()
		{
			this.RebalanceMenuText = "&Rebalance";
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000156 RID: 342 RVA: 0x0000661C File Offset: 0x0000561C
		// (set) Token: 0x06000157 RID: 343 RVA: 0x00006633 File Offset: 0x00005633
		[Localizable(true)]
		[DefaultValue("Move to &Previous Tab Group")]
		[Category("Text String")]
		public string MovePreviousMenuText
		{
			get
			{
				return this._movePreviousMenuText;
			}
			set
			{
				this._movePreviousMenuText = value;
			}
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000663C File Offset: 0x0000563C
		public void ResetMovePreviousMenuText()
		{
			this.MovePreviousMenuText = "Move to &Previous Tab Group";
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000159 RID: 345 RVA: 0x0000664C File Offset: 0x0000564C
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00006663 File Offset: 0x00005663
		[DefaultValue("Move to &Next Tab Group")]
		[Localizable(true)]
		[Category("Text String")]
		public string MoveNextMenuText
		{
			get
			{
				return this._moveNextMenuText;
			}
			set
			{
				this._moveNextMenuText = value;
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000666C File Offset: 0x0000566C
		public void ResetMoveNextMenuText()
		{
			this.MoveNextMenuText = "Move to &Next Tab Group";
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600015C RID: 348 RVA: 0x0000667C File Offset: 0x0000567C
		// (set) Token: 0x0600015D RID: 349 RVA: 0x00006693 File Offset: 0x00005693
		[DefaultValue("New &Vertical Tab Group")]
		[Category("Text String")]
		[Localizable(true)]
		public string NewVerticalMenuText
		{
			get
			{
				return this._newVerticalMenuText;
			}
			set
			{
				this._newVerticalMenuText = value;
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000669C File Offset: 0x0000569C
		public void ResetNewVerticalMenuText()
		{
			this.NewVerticalMenuText = "New &Vertical Tab Group";
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600015F RID: 351 RVA: 0x000066AC File Offset: 0x000056AC
		// (set) Token: 0x06000160 RID: 352 RVA: 0x000066C3 File Offset: 0x000056C3
		[DefaultValue("New &Horizontal Tab Group")]
		[Category("Text String")]
		[Localizable(true)]
		public string NewHorizontalMenuText
		{
			get
			{
				return this._newHorizontalMenuText;
			}
			set
			{
				this._newHorizontalMenuText = value;
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x000066CC File Offset: 0x000056CC
		public void ResetNewHorizontalMenuText()
		{
			this.NewHorizontalMenuText = "New &Horizontal Tab Group";
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000162 RID: 354 RVA: 0x000066DC File Offset: 0x000056DC
		// (set) Token: 0x06000163 RID: 355 RVA: 0x000066F3 File Offset: 0x000056F3
		[Category("Shortcuts")]
		public Shortcut CloseShortcut
		{
			get
			{
				return this._closeShortcut;
			}
			set
			{
				this._closeShortcut = value;
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x000066FC File Offset: 0x000056FC
		protected bool ShouldSerializeCloseShortcut()
		{
			return !this._closeShortcut.Equals(Shortcut.CtrlShiftC);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000672A File Offset: 0x0000572A
		public void ResetCloseShortcut()
		{
			this.CloseShortcut = Shortcut.CtrlShiftC;
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00006738 File Offset: 0x00005738
		// (set) Token: 0x06000167 RID: 359 RVA: 0x0000674F File Offset: 0x0000574F
		[Category("Shortcuts")]
		public Shortcut ProminentShortcut
		{
			get
			{
				return this._prominentShortcut;
			}
			set
			{
				this._prominentShortcut = value;
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00006758 File Offset: 0x00005758
		protected bool ShouldSerializeProminentShortcut()
		{
			return !this._prominentShortcut.Equals(Shortcut.CtrlShiftT);
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00006786 File Offset: 0x00005786
		public void ResetProminentShortcut()
		{
			this.ProminentShortcut = Shortcut.CtrlShiftT;
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00006794 File Offset: 0x00005794
		// (set) Token: 0x0600016B RID: 363 RVA: 0x000067AB File Offset: 0x000057AB
		[Category("Shortcuts")]
		public Shortcut RebalanceShortcut
		{
			get
			{
				return this._rebalanceShortcut;
			}
			set
			{
				this._rebalanceShortcut = value;
			}
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000067B4 File Offset: 0x000057B4
		protected bool ShouldSerializeRebalanceShortcut()
		{
			return !this._rebalanceShortcut.Equals(Shortcut.CtrlShiftR);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x000067E2 File Offset: 0x000057E2
		public void ResetRebalanceShortcut()
		{
			this.RebalanceShortcut = Shortcut.CtrlShiftR;
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600016E RID: 366 RVA: 0x000067F0 File Offset: 0x000057F0
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00006807 File Offset: 0x00005807
		[Category("Shortcuts")]
		public Shortcut MovePreviousShortcut
		{
			get
			{
				return this._movePreviousShortcut;
			}
			set
			{
				this._movePreviousShortcut = value;
			}
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00006810 File Offset: 0x00005810
		protected bool ShouldSerializeMovePreviousShortcut()
		{
			return !this._movePreviousShortcut.Equals(Shortcut.CtrlShiftP);
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000683E File Offset: 0x0000583E
		public void ResetMovePreviousShortcut()
		{
			this.MovePreviousShortcut = Shortcut.CtrlShiftP;
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000172 RID: 370 RVA: 0x0000684C File Offset: 0x0000584C
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00006863 File Offset: 0x00005863
		[Category("Shortcuts")]
		public Shortcut MoveNextShortcut
		{
			get
			{
				return this._moveNextShortcut;
			}
			set
			{
				this._moveNextShortcut = value;
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x0000686C File Offset: 0x0000586C
		protected bool ShouldSerializeMoveNextShortcut()
		{
			return !this._moveNextShortcut.Equals(Shortcut.CtrlShiftN);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x0000689A File Offset: 0x0000589A
		public void ResetMoveNextShortcut()
		{
			this.MoveNextShortcut = Shortcut.CtrlShiftN;
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000176 RID: 374 RVA: 0x000068A8 File Offset: 0x000058A8
		// (set) Token: 0x06000177 RID: 375 RVA: 0x000068BF File Offset: 0x000058BF
		[Category("Shortcuts")]
		public Shortcut SplitVerticalShortcut
		{
			get
			{
				return this._splitVerticalShortcut;
			}
			set
			{
				this._splitVerticalShortcut = value;
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x000068C8 File Offset: 0x000058C8
		protected bool ShouldSerializeSplitVerticalShortcut()
		{
			return !this._splitVerticalShortcut.Equals(Shortcut.CtrlShiftV);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x000068F6 File Offset: 0x000058F6
		public void ResetSplitVerticalShortcut()
		{
			this.SplitVerticalShortcut = Shortcut.CtrlShiftV;
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00006904 File Offset: 0x00005904
		// (set) Token: 0x0600017B RID: 379 RVA: 0x0000691B File Offset: 0x0000591B
		[Category("Shortcuts")]
		public Shortcut SplitHorizontalShortcut
		{
			get
			{
				return this._splitHorizontalShortcut;
			}
			set
			{
				this._splitHorizontalShortcut = value;
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00006924 File Offset: 0x00005924
		protected bool ShouldSerializeSplitHorizontalShortcut()
		{
			return !this._splitHorizontalShortcut.Equals(Shortcut.CtrlShiftH);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00006952 File Offset: 0x00005952
		public void ResetSplitHorizontalShortcut()
		{
			this.SplitHorizontalShortcut = Shortcut.CtrlShiftH;
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00006960 File Offset: 0x00005960
		// (set) Token: 0x0600017F RID: 383 RVA: 0x00006977 File Offset: 0x00005977
		[Category("TabbedGroups")]
		public ImageList ImageList
		{
			get
			{
				return this._imageList;
			}
			set
			{
				if (this._imageList != value)
				{
					this.Notify(TabGroupBase.NotifyCode.ImageListChanging);
					this._imageList = value;
					this.Notify(TabGroupBase.NotifyCode.ImageListChanged);
				}
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00006998 File Offset: 0x00005998
		protected bool ShouldSerializeImageList()
		{
			return this._imageList != null;
		}

		// Token: 0x06000181 RID: 385 RVA: 0x000069B5 File Offset: 0x000059B5
		public void ResetImageList()
		{
			this.ImageList = null;
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000182 RID: 386 RVA: 0x000069C0 File Offset: 0x000059C0
		// (set) Token: 0x06000183 RID: 387 RVA: 0x000069D7 File Offset: 0x000059D7
		[DefaultValue(typeof(TabbedGroups.DisplayTabModes), "ShowAll")]
		[Category("TabbedGroups")]
		public TabbedGroups.DisplayTabModes DisplayTabMode
		{
			get
			{
				return this._displayTabMode;
			}
			set
			{
				if (this._displayTabMode != value)
				{
					this._displayTabMode = value;
					this.Notify(TabGroupBase.NotifyCode.DisplayTabMode);
				}
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x000069F0 File Offset: 0x000059F0
		public void ResetDisplayTabMode()
		{
			this.DisplayTabMode = TabbedGroups.DisplayTabModes.ShowAll;
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000185 RID: 389 RVA: 0x000069FC File Offset: 0x000059FC
		// (set) Token: 0x06000186 RID: 390 RVA: 0x00006A13 File Offset: 0x00005A13
		[DefaultValue(true)]
		[Category("TabbedGroups")]
		public bool SaveControls
		{
			get
			{
				return this._saveControls;
			}
			set
			{
				this._saveControls = value;
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00006A1C File Offset: 0x00005A1C
		public void ResetSaveControls()
		{
			this.SaveControls = true;
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000188 RID: 392 RVA: 0x00006A28 File Offset: 0x00005A28
		// (set) Token: 0x06000189 RID: 393 RVA: 0x00006A3F File Offset: 0x00005A3F
		[Category("TabbedGroups")]
		public bool Dirty
		{
			get
			{
				return this._dirty;
			}
			set
			{
				if (this._dirty != value)
				{
					this._dirty = value;
					this.OnDirtyChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00006A5C File Offset: 0x00005A5C
		protected bool ShouldSerializeDirty()
		{
			return false;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x00006A6E File Offset: 0x00005A6E
		public void ResetDirty()
		{
			this.Dirty = false;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600018C RID: 396 RVA: 0x00006A78 File Offset: 0x00005A78
		// (set) Token: 0x0600018D RID: 397 RVA: 0x00006A8F File Offset: 0x00005A8F
		[Category("TabbedGroups")]
		[DefaultValue(false)]
		public bool PageCloseWhenEmpty
		{
			get
			{
				return this._pageCloseWhenEmpty;
			}
			set
			{
				this._pageCloseWhenEmpty = value;
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00006A98 File Offset: 0x00005A98
		public void ResetPageCloseWhenEmpty()
		{
			this.PageCloseWhenEmpty = false;
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00006AA4 File Offset: 0x00005AA4
		// (set) Token: 0x06000190 RID: 400 RVA: 0x00006ABB File Offset: 0x00005ABB
		[Category("TabbedGroups")]
		[DefaultValue(true)]
		public bool AutoCalculateDirty
		{
			get
			{
				return this._autoCalculateDirty;
			}
			set
			{
				this._autoCalculateDirty = value;
			}
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00006AC4 File Offset: 0x00005AC4
		public void ResetAutoCalculateDirty()
		{
			this.AutoCalculateDirty = true;
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000192 RID: 402 RVA: 0x00006AD0 File Offset: 0x00005AD0
		// (set) Token: 0x06000193 RID: 403 RVA: 0x00006AE8 File Offset: 0x00005AE8
		[Category("TabbedGroups")]
		public TabGroupLeaf ActiveLeaf
		{
			get
			{
				return this._activeLeaf;
			}
			set
			{
				if (this._activeLeaf != value)
				{
					if (this._autoCalculateDirty)
					{
						this._dirty = true;
					}
					if (this._activeLeaf != null)
					{
						TabControl tabControl = this._activeLeaf.GroupControl as TabControl;
						tabControl.BoldSelectedPage = false;
						this._activeLeaf = null;
					}
					if (value != null)
					{
						TabControl tabControl2 = value.GroupControl as TabControl;
						tabControl2.BoldSelectedPage = true;
						this._activeLeaf = value;
					}
					if (this._displayTabMode == TabbedGroups.DisplayTabModes.ShowActiveLeaf || this._displayTabMode == TabbedGroups.DisplayTabModes.ShowActiveAndMouseOver)
					{
						this.Notify(TabGroupBase.NotifyCode.DisplayTabMode);
					}
					this.OnActiveLeafChanged(EventArgs.Empty);
				}
			}
		}

		// Token: 0x06000194 RID: 404 RVA: 0x00006B75 File Offset: 0x00005B75
		public void ResetActiveLeaf()
		{
			this.ActiveLeaf = null;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00006B80 File Offset: 0x00005B80
		// (set) Token: 0x06000196 RID: 406 RVA: 0x00006B98 File Offset: 0x00005B98
		[Category("TabbedGroups")]
		public bool AtLeastOneLeaf
		{
			get
			{
				return this._atLeastOneLeaf;
			}
			set
			{
				if (this._atLeastOneLeaf != value)
				{
					this._atLeastOneLeaf = value;
					if (this._atLeastOneLeaf)
					{
						if (this._numLeafs == 0)
						{
							this._root.AddNewLeaf();
							if (this._autoCalculateDirty)
							{
								this._dirty = true;
							}
						}
					}
					else if (this._numLeafs > 0 && this._autoCompact)
					{
						this.Compact();
					}
				}
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00006BF9 File Offset: 0x00005BF9
		public void ResetAtLeastOneLeaf()
		{
			this.AtLeastOneLeaf = true;
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00006C04 File Offset: 0x00005C04
		// (set) Token: 0x06000199 RID: 409 RVA: 0x00006C1B File Offset: 0x00005C1B
		[Category("TabbedGroups")]
		[DefaultValue(true)]
		public bool AutoCompact
		{
			get
			{
				return this._autoCompact;
			}
			set
			{
				this._autoCompact = value;
			}
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00006C24 File Offset: 0x00005C24
		public void ResetAutoCompact()
		{
			this._autoCompact = true;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00006C2D File Offset: 0x00005C2D
		public void Rebalance()
		{
			this._root.Rebalance(true);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x00006C3B File Offset: 0x00005C3B
		public void Rebalance(bool recurse)
		{
			this._root.Rebalance(recurse);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00006C49 File Offset: 0x00005C49
		public void Compact()
		{
			this.Compact(this._compactOptions);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00006C57 File Offset: 0x00005C57
		public void Compact(TabbedGroups.CompactFlags flags)
		{
			if (!this._compacting && !this._initializing)
			{
				this._compacting = true;
				this._root.Compact(flags);
				this._compacting = false;
				this.EnforceAtLeastOneLeaf();
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x00006C8C File Offset: 0x00005C8C
		public TabGroupLeaf FirstLeaf()
		{
			return this.RecursiveFindLeafInSequence(this._root, true);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00006CAC File Offset: 0x00005CAC
		public TabGroupLeaf LastLeaf()
		{
			return this.RecursiveFindLeafInSequence(this._root, false);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00006CCC File Offset: 0x00005CCC
		public TabGroupLeaf NextLeaf(TabGroupLeaf current)
		{
			TabGroupSequence tabGroupSequence = current.Parent as TabGroupSequence;
			TabGroupLeaf result;
			if (tabGroupSequence != null)
			{
				result = this.RecursiveFindLeafInSequence(tabGroupSequence, current, true);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00006CFC File Offset: 0x00005CFC
		public TabGroupLeaf PreviousLeaf(TabGroupLeaf current)
		{
			TabGroupSequence tabGroupSequence = current.Parent as TabGroupSequence;
			TabGroupLeaf result;
			if (tabGroupSequence != null)
			{
				result = this.RecursiveFindLeafInSequence(tabGroupSequence, current, false);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00006D2C File Offset: 0x00005D2C
		internal void MoveActiveToNearestFromLeaf(TabGroupBase oldLeaf)
		{
			if (oldLeaf != null)
			{
				TabGroupSequence tabGroupSequence = oldLeaf.Parent as TabGroupSequence;
				if (tabGroupSequence != null)
				{
					this.MoveActiveInSequence(tabGroupSequence, oldLeaf);
				}
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00006D54 File Offset: 0x00005D54
		internal void MoveActiveToNearestFromSequence(TabGroupSequence tgs)
		{
			if (this._root == tgs)
			{
				this.ActiveLeaf = null;
			}
			else
			{
				TabGroupSequence tgs2 = tgs.Parent as TabGroupSequence;
				if (tgs != null)
				{
					this.MoveActiveInSequence(tgs2, tgs);
				}
			}
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00006D8C File Offset: 0x00005D8C
		public virtual void OnTabControlCreated(TabControl tc)
		{
			if (this._suspendLeafCount == 0)
			{
				this._numLeafs++;
			}
			tc.Appearance = TabControl.VisualAppearance.MultiDocument;
			tc.BoldSelectedPage = false;
			tc.IDEPixelBorder = true;
			tc.ImageList = this._imageList;
			tc.Style = this._style;
			switch (this._displayTabMode)
			{
			case TabbedGroups.DisplayTabModes.HideAll:
				tc.HideTabsMode = TabControl.HideTabsModes.HideAlways;
				break;
			case TabbedGroups.DisplayTabModes.ShowAll:
				tc.HideTabsMode = TabControl.HideTabsModes.ShowAlways;
				break;
			}
			if (this.TabControlCreated != null)
			{
				this.TabControlCreated(this, tc);
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00006E1A File Offset: 0x00005E1A
		public virtual void OnPageCloseRequested(TGCloseRequestEventArgs e)
		{
			if (this.PageCloseRequest != null)
			{
				this.PageCloseRequest(this, e);
			}
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00006E31 File Offset: 0x00005E31
		public virtual void OnPageContextMenu(TGContextMenuEventArgs e)
		{
			if (this.PageContextMenu != null)
			{
				this.PageContextMenu(this, e);
			}
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x00006E48 File Offset: 0x00005E48
		public virtual void OnGlobalSaving(XmlTextWriter xmlOut)
		{
			if (this.GlobalSaving != null)
			{
				this.GlobalSaving(this, xmlOut);
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x00006E5F File Offset: 0x00005E5F
		public virtual void OnGlobalLoading(XmlTextReader xmlIn)
		{
			if (this.GlobalLoading != null)
			{
				this.GlobalLoading(this, xmlIn);
			}
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00006E76 File Offset: 0x00005E76
		public virtual void OnPageSaving(TGPageSavingEventArgs e)
		{
			if (this.PageSaving != null)
			{
				this.PageSaving(this, e);
			}
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00006E8D File Offset: 0x00005E8D
		public virtual void OnPageLoading(TGPageLoadingEventArgs e)
		{
			if (this.PageLoading != null)
			{
				this.PageLoading(this, e);
			}
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00006EA4 File Offset: 0x00005EA4
		public virtual void OnProminentLeafChanged(EventArgs e)
		{
			if (this.ProminentLeafChanged != null)
			{
				this.ProminentLeafChanged(this, e);
			}
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00006EBB File Offset: 0x00005EBB
		public virtual void OnActiveLeafChanged(EventArgs e)
		{
			if (this.ActiveLeafChanged != null)
			{
				this.ActiveLeafChanged(this, e);
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00006ED2 File Offset: 0x00005ED2
		public virtual void OnDirtyChanged(EventArgs e)
		{
			if (this.DirtyChanged != null)
			{
				this.DirtyChanged(this, e);
			}
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00006EE9 File Offset: 0x00005EE9
		public virtual void OnExternalDrop(TabGroupLeaf tgl, TabControl tc, TabbedGroups.DragProvider dp)
		{
			if (this.ExternalDrop != null)
			{
				this.ExternalDrop(this, tgl, tc, dp);
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00006F02 File Offset: 0x00005F02
		public void BeginInit()
		{
			this._initializing = true;
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00006F0B File Offset: 0x00005F0B
		public void EndInit()
		{
			this._initializing = false;
			this._root.Reposition();
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00006F20 File Offset: 0x00005F20
		public bool Initializing
		{
			get
			{
				return this._initializing;
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00006F38 File Offset: 0x00005F38
		public byte[] SaveConfigToArray()
		{
			return this.SaveConfigToArray(Encoding.Unicode);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00006F54 File Offset: 0x00005F54
		public byte[] SaveConfigToArray(Encoding encoding)
		{
			MemoryStream memoryStream = new MemoryStream();
			this.SaveConfigToStream(memoryStream, encoding);
			memoryStream.Close();
			return memoryStream.GetBuffer();
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00006F7F File Offset: 0x00005F7F
		public void SaveConfigToFile(string filename)
		{
			this.SaveConfigToFile(filename, Encoding.Unicode);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00006F90 File Offset: 0x00005F90
		public void SaveConfigToFile(string filename, Encoding encoding)
		{
			FileStream fileStream = new FileStream(filename, FileMode.Create);
			this.SaveConfigToStream(fileStream, encoding);
			fileStream.Close();
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00006FB4 File Offset: 0x00005FB4
		public void SaveConfigToStream(Stream stream, Encoding encoding)
		{
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stream, encoding);
			xmlTextWriter.Formatting = Formatting.Indented;
			xmlTextWriter.WriteStartDocument();
			xmlTextWriter.WriteComment(" Magic, The User Interface library for .NET (www.dotnetmagic.com) ");
			xmlTextWriter.WriteComment(" Modifying this generated file will probably render it invalid ");
			xmlTextWriter.WriteStartElement("TabbedGroups");
			xmlTextWriter.WriteAttributeString("FormatVersion", "1");
			if (this._activeLeaf != null)
			{
				xmlTextWriter.WriteAttributeString("ActiveLeaf", this._activeLeaf.Unique.ToString());
			}
			else
			{
				xmlTextWriter.WriteAttributeString("ActiveLeaf", "-1");
			}
			xmlTextWriter.WriteStartElement("CustomGlobalData");
			this.OnGlobalSaving(xmlTextWriter);
			xmlTextWriter.WriteEndElement();
			this._root.SaveToXml(xmlTextWriter);
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteEndDocument();
			xmlTextWriter.Close();
			if (this._autoCalculateDirty)
			{
				this._dirty = false;
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x00007084 File Offset: 0x00006084
		public void LoadConfigFromArray(byte[] buffer)
		{
			MemoryStream memoryStream = new MemoryStream(buffer);
			this.LoadConfigFromStream(memoryStream);
			memoryStream.Close();
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x000070A8 File Offset: 0x000060A8
		public void LoadConfigFromFile(string filename)
		{
			FileStream fileStream = new FileStream(filename, FileMode.Open);
			this.LoadConfigFromStream(fileStream);
			fileStream.Close();
		}

		// Token: 0x060001BA RID: 442 RVA: 0x000070CC File Offset: 0x000060CC
		public void LoadConfigFromStream(Stream stream)
		{
			XmlTextReader xmlTextReader = new XmlTextReader(stream);
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.None;
			xmlTextReader.MoveToContent();
			if (xmlTextReader.Name != "TabbedGroups")
			{
				throw new ArgumentException("Root element must be 'TabbedGroups'");
			}
			string attribute = xmlTextReader.GetAttribute(0);
			string attribute2 = xmlTextReader.GetAttribute(1);
			int num = (int)Convert.ToDouble(attribute);
			int num2 = Convert.ToInt32(attribute2);
			if (num < 1)
			{
				throw new ArgumentException("Can only load Version 1 and upwards TabbedGroups Configuration files");
			}
			try
			{
				this.BeginInit();
				this._root.Clear();
				if (!xmlTextReader.Read())
				{
					throw new ArgumentException("An element was expected but could not be read in");
				}
				if (xmlTextReader.Name != "CustomGlobalData")
				{
					throw new ArgumentException("Expected 'CustomData' element was not found");
				}
				bool flag = xmlTextReader.IsEmptyElement;
				this.OnGlobalLoading(xmlTextReader);
				while (!flag)
				{
					if (xmlTextReader.NodeType == XmlNodeType.EndElement)
					{
						flag = (xmlTextReader.Name == "CustomGlobalData");
					}
					if (!flag && !xmlTextReader.Read())
					{
						throw new ArgumentException("An element was expected but could not be read in");
					}
				}
				if (!xmlTextReader.Read())
				{
					throw new ArgumentException("An element was expected but could not be read in");
				}
				if (xmlTextReader.Name != "Sequence")
				{
					throw new ArgumentException("Element 'Sequence' was expected but not found");
				}
				this._root.LoadFromXml(xmlTextReader);
				if (!xmlTextReader.Read())
				{
					throw new ArgumentException("Could not read in next expected node");
				}
				if (xmlTextReader.NodeType != XmlNodeType.EndElement)
				{
					throw new ArgumentException("EndElement expected but not found");
				}
			}
			finally
			{
				TabGroupLeaf tabGroupLeaf = null;
				for (TabGroupLeaf tabGroupLeaf2 = this.FirstLeaf(); tabGroupLeaf2 != null; tabGroupLeaf2 = this.NextLeaf(tabGroupLeaf2))
				{
					if (tabGroupLeaf == null)
					{
						tabGroupLeaf = tabGroupLeaf2;
					}
					if (tabGroupLeaf2.Unique == num2)
					{
						tabGroupLeaf = tabGroupLeaf2;
						break;
					}
				}
				if (tabGroupLeaf != null)
				{
					this.ActiveLeaf = tabGroupLeaf;
				}
				this.EndInit();
			}
			xmlTextReader.Close();
			if (this._autoCalculateDirty)
			{
				this._dirty = false;
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x000072A4 File Offset: 0x000062A4
		protected TabGroupLeaf RecursiveFindLeafInSequence(TabGroupSequence tgs, bool forwards)
		{
			int count = tgs.Count;
			int i = 0;
			while (i < count)
			{
				int index = forwards ? i : (tgs.Count - i - 1);
				TabGroupLeaf result;
				if (tgs[index].IsLeaf)
				{
					result = (tgs[index] as TabGroupLeaf);
				}
				else
				{
					TabGroupLeaf tabGroupLeaf = this.RecursiveFindLeafInSequence(tgs[index] as TabGroupSequence, forwards);
					if (tabGroupLeaf == null)
					{
						i++;
						continue;
					}
					result = tabGroupLeaf;
				}
				return result;
			}
			return null;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00007318 File Offset: 0x00006318
		protected TabGroupLeaf RecursiveFindLeafInSequence(TabGroupSequence tgs, TabGroupBase tgb, bool forwards)
		{
			int count = tgs.Count;
			int num = tgs.IndexOf(tgb);
			if (forwards)
			{
				for (int i = num + 1; i < count; i++)
				{
					if (tgs[i].IsLeaf)
					{
						return tgs[i] as TabGroupLeaf;
					}
					TabGroupLeaf tabGroupLeaf = this.RecursiveFindLeafInSequence(tgs[i] as TabGroupSequence, forwards);
					if (tabGroupLeaf != null)
					{
						return tabGroupLeaf;
					}
				}
			}
			else
			{
				for (int j = num - 1; j >= 0; j--)
				{
					if (tgs[j].IsLeaf)
					{
						return tgs[j] as TabGroupLeaf;
					}
					TabGroupLeaf tabGroupLeaf2 = this.RecursiveFindLeafInSequence(tgs[j] as TabGroupSequence, forwards);
					if (tabGroupLeaf2 != null)
					{
						return tabGroupLeaf2;
					}
				}
			}
			TabGroupLeaf result;
			if (tgs.Parent != null)
			{
				result = this.RecursiveFindLeafInSequence(tgs.Parent as TabGroupSequence, tgs, forwards);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00007400 File Offset: 0x00006400
		protected void MoveActiveInSequence(TabGroupSequence tgs, TabGroupBase child)
		{
			int count = tgs.Count;
			int num = tgs.IndexOf(child);
			int i = num + 1;
			while (i < count)
			{
				if (tgs[i].IsLeaf)
				{
					this.ActiveLeaf = (tgs[i] as TabGroupLeaf);
				}
				else if (!this.RecursiveActiveInSequence(tgs[i] as TabGroupSequence, true))
				{
					i++;
					continue;
				}
				return;
			}
			for (int j = num - 1; j >= 0; j--)
			{
				if (tgs[j].IsLeaf)
				{
					this.ActiveLeaf = (tgs[j] as TabGroupLeaf);
					return;
				}
				if (this.RecursiveActiveInSequence(tgs[j] as TabGroupSequence, false))
				{
					return;
				}
			}
			if (tgs.Parent != null)
			{
				this.MoveActiveInSequence(tgs.Parent as TabGroupSequence, tgs);
				return;
			}
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000074C8 File Offset: 0x000064C8
		protected bool RecursiveActiveInSequence(TabGroupSequence tgs, bool forwards)
		{
			int count = tgs.Count;
			int i = 0;
			while (i < count)
			{
				int index = forwards ? i : (tgs.Count - i - 1);
				bool result;
				if (tgs[index].IsLeaf)
				{
					this.ActiveLeaf = (tgs[index] as TabGroupLeaf);
					result = true;
				}
				else
				{
					if (!this.RecursiveActiveInSequence(tgs[index] as TabGroupSequence, forwards))
					{
						i++;
						continue;
					}
					result = true;
				}
				return result;
			}
			return false;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000753B File Offset: 0x0000653B
		protected void Notify(TabGroupBase.NotifyCode notifyCode)
		{
			if (this._root != null)
			{
				this._root.Notify(notifyCode);
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00007551 File Offset: 0x00006551
		internal void SuspendLeafCount()
		{
			this._suspendLeafCount++;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00007561 File Offset: 0x00006561
		internal void ResumeLeafCount(int adjust)
		{
			this._suspendLeafCount--;
			this._numLeafs += adjust;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00007580 File Offset: 0x00006580
		internal void EnforceAtLeastOneLeaf()
		{
			if (!this._compacting && this._atLeastOneLeaf && this._numLeafs == 0)
			{
				this._root.AddNewLeaf();
				this.ActiveLeaf = this.FirstLeaf();
				if (this._autoCalculateDirty)
				{
					this._dirty = true;
				}
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x000075CC File Offset: 0x000065CC
		internal void GroupRemoved(TabGroupBase tgb)
		{
			if (this._suspendLeafCount == 0)
			{
				if (tgb.IsLeaf)
				{
					this._numLeafs--;
				}
				else
				{
					TabGroupSequence tabGroupSequence = tgb as TabGroupSequence;
					for (int i = 0; i < tabGroupSequence.Count; i++)
					{
						this.GroupRemoved(tabGroupSequence[i]);
					}
				}
				if (this._autoCalculateDirty)
				{
					this._dirty = true;
				}
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000762D File Offset: 0x0000662D
		internal void SetRootSequence(TabGroupSequence tgs)
		{
			this._root = tgs;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00007638 File Offset: 0x00006638
		public bool PreFilterMessage(ref Message msg)
		{
			Form form = base.FindForm();
			if (form != null && form == Form.ActiveForm && form.ContainsFocus)
			{
				int msg2 = msg.Msg;
				if (msg2 != 256)
				{
					if (msg2 == 260)
					{
						if (base.Enabled && (int)msg.WParam != 18)
						{
							Shortcut sc = (Shortcut)262144 + (int)msg.WParam;
							return this.TestShortcut(sc);
						}
					}
				}
				else if (base.Enabled)
				{
					ushort keyState = User32.GetKeyState(16);
					ushort keyState2 = User32.GetKeyState(17);
					int num = (int)msg.WParam;
					bool flag = ((int)keyState & 32768) != 0;
					bool flag2 = ((int)keyState2 & 32768) != 0;
					if (num != 9 || !flag2)
					{
						if (flag)
						{
							num += 65536;
						}
						if (flag2)
						{
							num += 131072;
						}
						Shortcut sc2 = (Shortcut)num;
						return this.TestShortcut(sc2);
					}
					if (flag)
					{
						return this.SelectPreviousTab();
					}
					return this.SelectNextTab();
				}
			}
			return false;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000775C File Offset: 0x0000675C
		protected bool TestShortcut(Shortcut sc)
		{
			bool result = false;
			if (this._activeLeaf != null)
			{
				TabControl tabControl = this._activeLeaf.GroupControl as TabControl;
				if (tabControl.SelectedTab != null)
				{
					if (sc.Equals(this._closeShortcut))
					{
						this._activeLeaf.OnClose(this._activeLeaf, EventArgs.Empty);
						result = true;
					}
					if (sc.Equals(this._prominentShortcut))
					{
						this._activeLeaf.OnToggleProminent(this._activeLeaf, EventArgs.Empty);
						result = true;
					}
					if (sc.Equals(this._moveNextShortcut))
					{
						this._activeLeaf.OnMoveNext(this._activeLeaf, EventArgs.Empty);
						result = true;
					}
					if (sc.Equals(this._movePreviousShortcut))
					{
						this._activeLeaf.OnMovePrevious(this._activeLeaf, EventArgs.Empty);
						result = true;
					}
					if (tabControl.TabPages.Count > 1)
					{
						bool flag = false;
						bool flag2 = false;
						if (this._root.Count <= 1)
						{
							flag = true;
							flag2 = true;
						}
						else if (this._root.Direction == Direction.Vertical)
						{
							flag = true;
						}
						else
						{
							flag2 = true;
						}
						if (flag2 && sc.Equals(this._splitVerticalShortcut))
						{
							this._activeLeaf.NewHorizontalGroup(this._activeLeaf, false);
							result = true;
						}
						if (flag && sc.Equals(this._splitHorizontalShortcut))
						{
							this._activeLeaf.NewVerticalGroup(this._activeLeaf, false);
							result = true;
						}
					}
				}
				if (sc.Equals(this._rebalanceShortcut))
				{
					this._activeLeaf.OnRebalance(this._activeLeaf, EventArgs.Empty);
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x00007924 File Offset: 0x00006924
		protected bool SelectNextTab()
		{
			if (this._activeLeaf == null)
			{
				this.SelectFirstPage();
			}
			else
			{
				bool flag = false;
				TabGroupLeaf activeLeaf = this._activeLeaf;
				TabGroupLeaf tabGroupLeaf = activeLeaf;
				TabControl tabControl;
				for (;;)
				{
					tabControl = (tabGroupLeaf.GroupControl as TabControl);
					if (tabControl.TabPages.Count > 0)
					{
						if (flag)
						{
							break;
						}
						if (tabControl.SelectedIndex < tabControl.TabPages.Count - 1)
						{
							goto Block_5;
						}
					}
					flag = true;
					tabGroupLeaf = this.NextLeaf(tabGroupLeaf);
					if (tabGroupLeaf == null)
					{
						tabGroupLeaf = this.FirstLeaf();
					}
					if (tabGroupLeaf == activeLeaf && tabControl.SelectedIndex > 0)
					{
						tabControl.SelectedIndex = 0;
					}
					if (tabGroupLeaf == activeLeaf)
					{
						return true;
					}
				}
				tabControl.SelectedIndex = 0;
				if (tabGroupLeaf != this._activeLeaf)
				{
					this.ActiveLeaf = tabGroupLeaf;
				}
				return true;
				Block_5:
				tabControl.SelectedIndex++;
			}
			return true;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x000079E0 File Offset: 0x000069E0
		protected bool SelectPreviousTab()
		{
			if (this._activeLeaf == null)
			{
				this.SelectLastPage();
			}
			else
			{
				bool flag = false;
				TabGroupLeaf activeLeaf = this._activeLeaf;
				TabGroupLeaf tabGroupLeaf = activeLeaf;
				TabControl tabControl;
				for (;;)
				{
					tabControl = (tabGroupLeaf.GroupControl as TabControl);
					if (tabControl.TabPages.Count > 0)
					{
						if (flag)
						{
							break;
						}
						if (tabControl.SelectedIndex > 0)
						{
							goto Block_5;
						}
					}
					flag = true;
					tabGroupLeaf = this.PreviousLeaf(tabGroupLeaf);
					if (tabGroupLeaf == null)
					{
						tabGroupLeaf = this.LastLeaf();
					}
					if (tabGroupLeaf == activeLeaf && tabControl.SelectedIndex == 0)
					{
						tabControl.SelectedIndex = tabControl.TabPages.Count - 1;
					}
					if (tabGroupLeaf == activeLeaf)
					{
						return true;
					}
				}
				tabControl.SelectedIndex = tabControl.TabPages.Count - 1;
				if (tabGroupLeaf != this._activeLeaf)
				{
					this.ActiveLeaf = tabGroupLeaf;
				}
				return true;
				Block_5:
				tabControl.SelectedIndex--;
			}
			return true;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00007AA7 File Offset: 0x00006AA7
		protected void SelectFirstPage()
		{
			this.ActiveLeaf = this.FirstLeaf();
			if (this._activeLeaf != null && this._activeLeaf.TabPages.Count > 0)
			{
				this._activeLeaf.TabPages[0].Selected = true;
			}
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00007AE8 File Offset: 0x00006AE8
		protected void SelectLastPage()
		{
			this.ActiveLeaf = this.LastLeaf();
			if (this._activeLeaf != null && this._activeLeaf.TabPages.Count > 0)
			{
				this._activeLeaf.TabPages[this._activeLeaf.TabPages.Count - 1].Selected = true;
			}
		}

		// Token: 0x04000040 RID: 64
		protected int _numLeafs;

		// Token: 0x04000041 RID: 65
		protected int _defMinWidth;

		// Token: 0x04000042 RID: 66
		protected int _defMinHeight;

		// Token: 0x04000043 RID: 67
		protected int _resizeBarVector;

		// Token: 0x04000044 RID: 68
		protected int _suspendLeafCount;

		// Token: 0x04000045 RID: 69
		protected string _closeMenuText;

		// Token: 0x04000046 RID: 70
		protected string _prominentMenuText;

		// Token: 0x04000047 RID: 71
		protected string _rebalanceMenuText;

		// Token: 0x04000048 RID: 72
		protected string _movePreviousMenuText;

		// Token: 0x04000049 RID: 73
		protected string _moveNextMenuText;

		// Token: 0x0400004A RID: 74
		protected string _newVerticalMenuText;

		// Token: 0x0400004B RID: 75
		protected string _newHorizontalMenuText;

		// Token: 0x0400004C RID: 76
		protected ImageList _imageList;

		// Token: 0x0400004D RID: 77
		protected bool _dirty;

		// Token: 0x0400004E RID: 78
		protected bool _autoCalculateDirty;

		// Token: 0x0400004F RID: 79
		protected bool _saveControls;

		// Token: 0x04000050 RID: 80
		protected bool _initializing;

		// Token: 0x04000051 RID: 81
		protected bool _atLeastOneLeaf;

		// Token: 0x04000052 RID: 82
		protected bool _autoCompact;

		// Token: 0x04000053 RID: 83
		protected bool _compacting;

		// Token: 0x04000054 RID: 84
		protected bool _resizeBarLock;

		// Token: 0x04000055 RID: 85
		protected bool _layoutLock;

		// Token: 0x04000056 RID: 86
		protected bool _pageCloseWhenEmpty;

		// Token: 0x04000057 RID: 87
		protected Color _resizeBarColor;

		// Token: 0x04000058 RID: 88
		protected Shortcut _closeShortcut;

		// Token: 0x04000059 RID: 89
		protected Shortcut _prominentShortcut;

		// Token: 0x0400005A RID: 90
		protected Shortcut _rebalanceShortcut;

		// Token: 0x0400005B RID: 91
		protected Shortcut _movePreviousShortcut;

		// Token: 0x0400005C RID: 92
		protected Shortcut _moveNextShortcut;

		// Token: 0x0400005D RID: 93
		protected Shortcut _splitVerticalShortcut;

		// Token: 0x0400005E RID: 94
		protected Shortcut _splitHorizontalShortcut;

		// Token: 0x0400005F RID: 95
		protected Shortcut _nextTabShortcut;

		// Token: 0x04000060 RID: 96
		protected TabbedGroups.CompactFlags _compactOptions;

		// Token: 0x04000061 RID: 97
		protected TabbedGroups.DisplayTabModes _displayTabMode;

		// Token: 0x04000062 RID: 98
		protected TabGroupLeaf _prominentLeaf;

		// Token: 0x04000063 RID: 99
		protected TabGroupLeaf _activeLeaf;

		// Token: 0x04000064 RID: 100
		protected TabGroupSequence _root;

		// Token: 0x04000065 RID: 101
		protected VisualStyle _style;

		// Token: 0x02000025 RID: 37
		public class DragProvider
		{
			// Token: 0x060001CB RID: 459 RVA: 0x00007B44 File Offset: 0x00006B44
			public DragProvider()
			{
				this._tag = null;
			}

			// Token: 0x060001CC RID: 460 RVA: 0x00007B53 File Offset: 0x00006B53
			public DragProvider(object tag)
			{
				this._tag = tag;
			}

			// Token: 0x17000053 RID: 83
			// (get) Token: 0x060001CD RID: 461 RVA: 0x00007B64 File Offset: 0x00006B64
			// (set) Token: 0x060001CE RID: 462 RVA: 0x00007B7B File Offset: 0x00006B7B
			public object Tag
			{
				get
				{
					return this._tag;
				}
				set
				{
					this._tag = value;
				}
			}

			// Token: 0x04000071 RID: 113
			protected object _tag;
		}

		// Token: 0x02000026 RID: 38
		public enum DisplayTabModes
		{
			// Token: 0x04000073 RID: 115
			HideAll,
			// Token: 0x04000074 RID: 116
			ShowAll,
			// Token: 0x04000075 RID: 117
			ShowActiveLeaf,
			// Token: 0x04000076 RID: 118
			ShowMouseOver,
			// Token: 0x04000077 RID: 119
			ShowActiveAndMouseOver
		}

		// Token: 0x02000027 RID: 39
		public enum CompactFlags
		{
			// Token: 0x04000079 RID: 121
			RemoveEmptyTabLeaf = 1,
			// Token: 0x0400007A RID: 122
			RemoveEmptyTabSequence,
			// Token: 0x0400007B RID: 123
			ReduceSingleEntries = 4,
			// Token: 0x0400007C RID: 124
			ReduceSameDirection = 8,
			// Token: 0x0400007D RID: 125
			All = 15
		}

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x060001D0 RID: 464
		public delegate void TabControlCreatedHandler(TabbedGroups tg, TabControl tc);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x060001D4 RID: 468
		public delegate void PageCloseRequestHandler(TabbedGroups tg, TGCloseRequestEventArgs e);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x060001D8 RID: 472
		public delegate void PageContextMenuHandler(TabbedGroups tg, TGContextMenuEventArgs e);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x060001DC RID: 476
		public delegate void GlobalSavingHandler(TabbedGroups tg, XmlTextWriter xmlOut);

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x060001E0 RID: 480
		public delegate void GlobalLoadingHandler(TabbedGroups tg, XmlTextReader xmlIn);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x060001E4 RID: 484
		public delegate void PageSavingHandler(TabbedGroups tg, TGPageSavingEventArgs e);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x060001E8 RID: 488
		public delegate void PageLoadingHandler(TabbedGroups tg, TGPageLoadingEventArgs e);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x060001EC RID: 492
		public delegate void ExternalDropHandler(TabbedGroups tg, TabGroupLeaf tgl, TabControl tc, TabbedGroups.DragProvider dp);
	}
}
