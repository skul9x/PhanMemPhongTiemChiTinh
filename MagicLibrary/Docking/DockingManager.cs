using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Common;
using Crownwood.Magic.Controls;
using Crownwood.Magic.Menus;
using Microsoft.Win32;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000053 RID: 83
	public class DockingManager
	{
		// Token: 0x1400002F RID: 47
		// (add) Token: 0x060004C2 RID: 1218 RVA: 0x00015FE2 File Offset: 0x00014FE2
		// (remove) Token: 0x060004C3 RID: 1219 RVA: 0x00015FFB File Offset: 0x00014FFB
		public event DockingManager.ContentHandler ContentShown;

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x060004C4 RID: 1220 RVA: 0x00016014 File Offset: 0x00015014
		// (remove) Token: 0x060004C5 RID: 1221 RVA: 0x0001602D File Offset: 0x0001502D
		public event DockingManager.ContentHandler ContentHidden;

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x060004C6 RID: 1222 RVA: 0x00016046 File Offset: 0x00015046
		// (remove) Token: 0x060004C7 RID: 1223 RVA: 0x0001605F File Offset: 0x0001505F
		public event DockingManager.ContentHidingHandler ContentHiding;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x060004C8 RID: 1224 RVA: 0x00016078 File Offset: 0x00015078
		// (remove) Token: 0x060004C9 RID: 1225 RVA: 0x00016091 File Offset: 0x00015091
		public event DockingManager.ContextMenuHandler ContextMenu;

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x060004CA RID: 1226 RVA: 0x000160AA File Offset: 0x000150AA
		// (remove) Token: 0x060004CB RID: 1227 RVA: 0x000160C3 File Offset: 0x000150C3
		public event DockingManager.TabControlCreatedHandler TabControlCreated;

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x060004CC RID: 1228 RVA: 0x000160DC File Offset: 0x000150DC
		// (remove) Token: 0x060004CD RID: 1229 RVA: 0x000160F5 File Offset: 0x000150F5
		public event DockingManager.SaveCustomConfigHandler SaveCustomConfig;

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x060004CE RID: 1230 RVA: 0x0001610E File Offset: 0x0001510E
		// (remove) Token: 0x060004CF RID: 1231 RVA: 0x00016127 File Offset: 0x00015127
		public event DockingManager.LoadCustomConfigHandler LoadCustomConfig;

		// Token: 0x060004D0 RID: 1232 RVA: 0x00016140 File Offset: 0x00015140
		public DockingManager(ContainerControl container, VisualStyle vs)
		{
			if (container == null)
			{
				throw new ArgumentNullException("Container");
			}
			this._container = container;
			this._visualStyle = vs;
			this._innerControl = null;
			this._zoneMinMax = true;
			this._insideFill = false;
			this._autoResize = true;
			this._firstHalfWidth = true;
			this._firstHalfHeight = true;
			this._plainTabBorder = false;
			this._surpressVisibleEvents = 0;
			this._innerMinimum = new Size(20, 20);
			this._resizeBarVector = -1;
			this._captionFont = SystemInformation.MenuFont;
			this._tabControlFont = SystemInformation.MenuFont;
			this._defaultCaptionFont = true;
			this._defaultTabControlFont = true;
			this.AddAutoHidePanels();
			this.ResetColors();
			this._contents = new ManagerContentCollection(this);
			this._contents.Clearing += this.OnContentsClearing;
			this._contents.Removed += this.OnContentRemoved;
			this._container.Resize += this.OnContainerResized;
			if (this._container is Form)
			{
				Form form = this._container as Form;
				form.Load += this.OnFormLoaded;
			}
			SystemEvents.UserPreferenceChanged += this.OnPreferenceChanged;
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x0001627C File Offset: 0x0001527C
		public ContainerControl Container
		{
			get
			{
				return this._container;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x00016294 File Offset: 0x00015294
		// (set) Token: 0x060004D3 RID: 1235 RVA: 0x000162AB File Offset: 0x000152AB
		public Control InnerControl
		{
			get
			{
				return this._innerControl;
			}
			set
			{
				this._innerControl = value;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x000162B4 File Offset: 0x000152B4
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x000162CB File Offset: 0x000152CB
		public Control OuterControl
		{
			get
			{
				return this._outerControl;
			}
			set
			{
				if (this._outerControl != value)
				{
					this._outerControl = value;
					this.ReorderAutoHidePanels();
				}
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x000162E4 File Offset: 0x000152E4
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x000162FB File Offset: 0x000152FB
		public ManagerContentCollection Contents
		{
			get
			{
				return this._contents;
			}
			set
			{
				this._contents.Clear();
				this._contents = value;
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x00016310 File Offset: 0x00015310
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x00016327 File Offset: 0x00015327
		public bool ZoneMinMax
		{
			get
			{
				return this._zoneMinMax;
			}
			set
			{
				if (value != this._zoneMinMax)
				{
					this._zoneMinMax = value;
					this.PropogateNameValue(PropogateName.ZoneMinMax, this._zoneMinMax);
				}
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x0001634C File Offset: 0x0001534C
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x00016363 File Offset: 0x00015363
		public bool InsideFill
		{
			get
			{
				return this._insideFill;
			}
			set
			{
				if (this._insideFill != value)
				{
					this._insideFill = value;
					if (this._insideFill)
					{
						this.AddInnerFillStyle();
					}
					else
					{
						this.RemoveAnyFillStyle();
						this.OnContainerResized(null, EventArgs.Empty);
					}
				}
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060004DC RID: 1244 RVA: 0x00016398 File Offset: 0x00015398
		// (set) Token: 0x060004DD RID: 1245 RVA: 0x000163AF File Offset: 0x000153AF
		public bool AutoResize
		{
			get
			{
				return this._autoResize;
			}
			set
			{
				this._autoResize = value;
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060004DE RID: 1246 RVA: 0x000163B8 File Offset: 0x000153B8
		// (set) Token: 0x060004DF RID: 1247 RVA: 0x000163CF File Offset: 0x000153CF
		public Size InnerMinimum
		{
			get
			{
				return this._innerMinimum;
			}
			set
			{
				this._innerMinimum = value;
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060004E0 RID: 1248 RVA: 0x000163D8 File Offset: 0x000153D8
		public VisualStyle Style
		{
			get
			{
				return this._visualStyle;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x000163F0 File Offset: 0x000153F0
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x00016407 File Offset: 0x00015407
		public int ResizeBarVector
		{
			get
			{
				return this._resizeBarVector;
			}
			set
			{
				if (value != this._resizeBarVector)
				{
					this._resizeBarVector = value;
					this.PropogateNameValue(PropogateName.ResizeBarVector, this._resizeBarVector);
				}
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x0001642C File Offset: 0x0001542C
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x00016443 File Offset: 0x00015443
		public Color BackColor
		{
			get
			{
				return this._backColor;
			}
			set
			{
				if (value != this._backColor)
				{
					this._backColor = value;
					this._defaultBackColor = (this._backColor == SystemColors.Control);
					this.PropogateNameValue(PropogateName.BackColor, this._backColor);
				}
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x00016484 File Offset: 0x00015484
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x0001649B File Offset: 0x0001549B
		public Color ActiveColor
		{
			get
			{
				return this._activeColor;
			}
			set
			{
				if (value != this._activeColor)
				{
					this._activeColor = value;
					this._defaultActiveColor = (this._activeColor == SystemColors.ActiveCaption);
					this.PropogateNameValue(PropogateName.ActiveColor, this._activeColor);
				}
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x000164DC File Offset: 0x000154DC
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x000164F3 File Offset: 0x000154F3
		public Color ActiveTextColor
		{
			get
			{
				return this._activeTextColor;
			}
			set
			{
				if (value != this._activeTextColor)
				{
					this._activeTextColor = value;
					this._defaultActiveTextColor = (this._activeTextColor == SystemColors.ActiveCaptionText);
					this.PropogateNameValue(PropogateName.ActiveTextColor, this._activeTextColor);
				}
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x00016534 File Offset: 0x00015534
		// (set) Token: 0x060004EA RID: 1258 RVA: 0x0001654B File Offset: 0x0001554B
		public Color InactiveTextColor
		{
			get
			{
				return this._inactiveTextColor;
			}
			set
			{
				if (value != this._inactiveTextColor)
				{
					this._inactiveTextColor = value;
					this._defaultInactiveTextColor = (this._inactiveTextColor == SystemColors.ControlText);
					this.PropogateNameValue(PropogateName.InactiveTextColor, this._inactiveTextColor);
				}
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x0001658C File Offset: 0x0001558C
		// (set) Token: 0x060004EC RID: 1260 RVA: 0x000165A3 File Offset: 0x000155A3
		public Color ResizeBarColor
		{
			get
			{
				return this._resizeBarColor;
			}
			set
			{
				if (value != this._resizeBarColor)
				{
					this._resizeBarColor = value;
					this._defaultResizeBarColor = (this._resizeBarColor == SystemColors.Control);
					this.PropogateNameValue(PropogateName.ResizeBarColor, this._resizeBarColor);
				}
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x000165E4 File Offset: 0x000155E4
		// (set) Token: 0x060004EE RID: 1262 RVA: 0x000165FB File Offset: 0x000155FB
		public Font CaptionFont
		{
			get
			{
				return this._captionFont;
			}
			set
			{
				if (value != this._captionFont)
				{
					this._captionFont = value;
					this._defaultCaptionFont = (this._captionFont == SystemInformation.MenuFont);
					this.PropogateNameValue(PropogateName.CaptionFont, this._captionFont);
				}
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x00016630 File Offset: 0x00015630
		// (set) Token: 0x060004F0 RID: 1264 RVA: 0x00016647 File Offset: 0x00015647
		public Font TabControlFont
		{
			get
			{
				return this._tabControlFont;
			}
			set
			{
				if (value != this._tabControlFont)
				{
					this._tabControlFont = value;
					this._defaultTabControlFont = (this._captionFont == SystemInformation.MenuFont);
					this.PropogateNameValue(PropogateName.TabControlFont, this._tabControlFont);
				}
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x0001667C File Offset: 0x0001567C
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x00016693 File Offset: 0x00015693
		public bool PlainTabBorder
		{
			get
			{
				return this._plainTabBorder;
			}
			set
			{
				if (value != this._plainTabBorder)
				{
					this._plainTabBorder = value;
					this.PropogateNameValue(PropogateName.PlainTabBorder, this._plainTabBorder);
				}
			}
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x000166B8 File Offset: 0x000156B8
		public void ResetColors()
		{
			this._backColor = SystemColors.Control;
			this._inactiveTextColor = SystemColors.ControlText;
			this._activeColor = SystemColors.ActiveCaption;
			this._activeTextColor = SystemColors.ActiveCaptionText;
			this._resizeBarColor = SystemColors.Control;
			this._defaultBackColor = true;
			this._defaultActiveColor = true;
			this._defaultActiveTextColor = true;
			this._defaultInactiveTextColor = true;
			this._defaultResizeBarColor = true;
			this.PropogateNameValue(PropogateName.BackColor, this._backColor);
			this.PropogateNameValue(PropogateName.ActiveColor, this._activeColor);
			this.PropogateNameValue(PropogateName.ActiveTextColor, this._activeTextColor);
			this.PropogateNameValue(PropogateName.InactiveTextColor, this._inactiveTextColor);
			this.PropogateNameValue(PropogateName.ResizeBarColor, this._resizeBarColor);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x00016779 File Offset: 0x00015779
		public void UpdateInsideFill()
		{
			if (this._insideFill)
			{
				this._container.SuspendLayout();
				this.RemoveAnyFillStyle();
				this.AddInnerFillStyle();
				this._container.ResumeLayout();
			}
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x000167A8 File Offset: 0x000157A8
		public virtual bool ToggleContentAutoHide(Content c)
		{
			bool result;
			if (!c.Visible)
			{
				result = false;
			}
			else if (c.ParentWindowContent.State == State.Floating)
			{
				result = false;
			}
			else
			{
				if (c.ParentWindowContent.ParentZone == null)
				{
					AutoHidePanel autoHidePanel = this.AutoHidePanelForState(c.ParentWindowContent.State);
					autoHidePanel.InvertAutoHideWindowContent(c.ParentWindowContent as WindowContentTabbed);
				}
				else
				{
					this.InvertAutoHideWindowContent(c.ParentWindowContent);
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00016818 File Offset: 0x00015818
		public virtual bool ShowContent(Content c)
		{
			bool result;
			if (c == null || !this._contents.Contains(c))
			{
				result = false;
			}
			else if (!c.Visible)
			{
				this._surpressVisibleEvents++;
				this.RemoveShowingAutoHideWindows();
				if (c.Docked)
				{
					if (c.AutoHidden)
					{
						c.AutoHideRestore.PerformRestore(this);
					}
					else
					{
						c.DockingRestore.PerformRestore(this);
					}
				}
				else
				{
					c.FloatingRestore.PerformRestore(this);
				}
				this._surpressVisibleEvents--;
				this.OnContentShown(c);
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x000168AC File Offset: 0x000158AC
		public virtual void ShowAllContents()
		{
			this._container.SuspendLayout();
			foreach (object obj in this._contents)
			{
				Content c = (Content)obj;
				this.ShowContent(c);
			}
			this.UpdateInsideFill();
			this._container.ResumeLayout();
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00016930 File Offset: 0x00015930
		public virtual void HideContent(Content c)
		{
			this.HideContent(c, true, true);
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0001693C File Offset: 0x0001593C
		public virtual void HideContent(Content c, bool record, bool reorder)
		{
			if (c.Visible)
			{
				this._surpressVisibleEvents++;
				this.RemoveShowingAutoHideWindows();
				if (record)
				{
					c.RecordRestore();
				}
				if (c.AutoHidden)
				{
					c.AutoHidePanel.RemoveContent(c);
				}
				else
				{
					c.ParentWindowContent.Contents.Remove(c);
				}
				if (reorder)
				{
					this._contents.SetIndex(0, c);
				}
				this.UpdateInsideFill();
				this._surpressVisibleEvents--;
				this.OnContentHidden(c);
			}
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x000169C4 File Offset: 0x000159C4
		public virtual void HideAllContents()
		{
			this._container.SuspendLayout();
			int count = this._contents.Count;
			for (int i = count - 1; i >= 0; i--)
			{
				if (this._contents[i].Visible && !this.OnContentHiding(this._contents[i]))
				{
					this.HideContent(this._contents[i], true, false);
				}
			}
			this.UpdateInsideFill();
			this._container.ResumeLayout();
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00016A44 File Offset: 0x00015A44
		public virtual Window CreateWindowForContent(Content c)
		{
			return this.CreateWindowForContent(c, new EventHandler(this.OnContentClose), new EventHandler(this.OnRestore), new EventHandler(this.OnInvertAutoHide), new ContextHandler(this.OnShowContextMenu));
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00016A90 File Offset: 0x00015A90
		public virtual Window CreateWindowForContent(Content c, EventHandler contentClose, EventHandler restore, EventHandler invertAutoHide, ContextHandler showContextMenu)
		{
			WindowContent windowContent = new WindowContentTabbed(this, this._visualStyle);
			WindowDetailCaption value;
			if (this._visualStyle == VisualStyle.IDE)
			{
				value = new WindowDetailCaptionIDE(this, contentClose, restore, invertAutoHide, showContextMenu);
			}
			else
			{
				value = new WindowDetailCaptionPlain(this, contentClose, restore, invertAutoHide, showContextMenu);
			}
			windowContent.WindowDetails.Add(value);
			if (c != null)
			{
				windowContent.Contents.Add(c);
			}
			return windowContent;
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00016AF0 File Offset: 0x00015AF0
		public virtual Zone CreateZoneForContent(State zoneState)
		{
			return this.CreateZoneForContent(zoneState, this._container);
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00016B10 File Offset: 0x00015B10
		protected virtual Zone CreateZoneForContent(State zoneState, ContainerControl destination)
		{
			DockStyle dock;
			Direction direction;
			this.ValuesFromState(zoneState, out dock, out direction);
			ZoneSequence zoneSequence = new ZoneSequence(this, zoneState, this._visualStyle, direction, this._zoneMinMax);
			zoneSequence.Dock = dock;
			if (destination != null)
			{
				destination.Controls.Add(zoneSequence);
			}
			return zoneSequence;
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00016B58 File Offset: 0x00015B58
		public WindowContent AddContentWithState(Content c, State newState)
		{
			WindowContent result;
			if (c == null || !this._contents.Contains(c))
			{
				result = null;
			}
			else
			{
				this._surpressVisibleEvents++;
				this.RemoveShowingAutoHideWindows();
				if (c.ParentWindowContent != null)
				{
					if (c.ParentWindowContent.ParentZone.State == State.Floating)
					{
						c.ContentLeavesFloating();
					}
					c.ParentWindowContent.Contents.Remove(c);
				}
				Window window = this.CreateWindowForContent(c);
				ContainerControl containerControl = null;
				if (newState != State.Floating)
				{
					containerControl = this._container;
					containerControl.SuspendLayout();
				}
				Zone zone = this.CreateZoneForContent(newState, containerControl);
				if (newState == State.Floating)
				{
					c.Docked = false;
					containerControl = new FloatingForm(this, zone, new ContextHandler(this.OnShowContextMenu));
					containerControl.Location = c.DisplayLocation;
					containerControl.Size = new Size(c.FloatingSize.Width, c.FloatingSize.Height + SystemInformation.ToolWindowCaptionHeight);
				}
				zone.Windows.Add(window);
				if (newState != State.Floating)
				{
					this.ReorderZoneToInnerMost(zone);
					this.UpdateInsideFill();
					containerControl.ResumeLayout();
				}
				else
				{
					containerControl.Show();
				}
				this._surpressVisibleEvents--;
				this.OnContentShown(c);
				result = (window as WindowContent);
			}
			return result;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00016C8C File Offset: 0x00015C8C
		public WindowContent AddContentToWindowContent(Content c, WindowContent wc)
		{
			WindowContent result;
			if (c == null || !this._contents.Contains(c))
			{
				result = null;
			}
			else if (wc == null)
			{
				result = null;
			}
			else if (c.ParentWindowContent == wc)
			{
				result = wc;
			}
			else
			{
				bool flag = true;
				this._surpressVisibleEvents++;
				this.RemoveShowingAutoHideWindows();
				if (c.ParentWindowContent != null)
				{
					if (c.ParentWindowContent.ParentZone.State != wc.ParentZone.State)
					{
						if (c.ParentWindowContent.ParentZone.State == State.Floating)
						{
							c.ContentLeavesFloating();
						}
						else
						{
							c.ContentBecomesFloating();
						}
					}
					c.ParentWindowContent.Contents.Remove(c);
				}
				else if (wc.ParentZone != null)
				{
					if (wc.ParentZone.State == State.Floating)
					{
						c.Docked = false;
					}
				}
				else
				{
					flag = false;
				}
				if (flag)
				{
					wc.Contents.Add(c);
				}
				this._surpressVisibleEvents--;
				if (flag)
				{
					this.OnContentShown(c);
				}
				result = wc;
			}
			return result;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00016D88 File Offset: 0x00015D88
		public Window AddContentToZone(Content c, Zone z, int index)
		{
			Window result;
			if (c == null || !this._contents.Contains(c))
			{
				result = null;
			}
			else if (z == null)
			{
				result = null;
			}
			else
			{
				this._surpressVisibleEvents++;
				this.RemoveShowingAutoHideWindows();
				if (c.ParentWindowContent != null)
				{
					if (c.ParentWindowContent.ParentZone.State != z.State)
					{
						if (c.ParentWindowContent.ParentZone.State == State.Floating)
						{
							c.ContentLeavesFloating();
						}
						else
						{
							c.ContentBecomesFloating();
						}
					}
					c.ParentWindowContent.Contents.Remove(c);
				}
				else if (z.State == State.Floating)
				{
					c.Docked = false;
				}
				Window window = this.CreateWindowForContent(c);
				z.Windows.Insert(index, window);
				this._surpressVisibleEvents--;
				this.OnContentShown(c);
				result = window;
			}
			return result;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00016E5C File Offset: 0x00015E5C
		public Rectangle InnerResizeRectangle(Control source)
		{
			Rectangle clientRectangle = this._container.ClientRectangle;
			int count = this._container.Controls.Count;
			int num = this._container.Controls.IndexOf(this._innerControl);
			int num2 = this._container.Controls.IndexOf(source);
			for (int i = count - 1; i > num; i--)
			{
				Control control = this._container.Controls[i];
				bool flag = i < num2;
				switch (control.Dock)
				{
				case DockStyle.Top:
					clientRectangle.Height -= control.Height;
					clientRectangle.Y += control.Height;
					if (flag)
					{
						clientRectangle.Height -= control.Height;
					}
					break;
				case DockStyle.Bottom:
					clientRectangle.Height -= control.Height;
					if (flag)
					{
						clientRectangle.Height -= control.Height;
						clientRectangle.Y += control.Height;
					}
					break;
				case DockStyle.Left:
					clientRectangle.Width -= control.Width;
					clientRectangle.X += control.Width;
					if (flag)
					{
						clientRectangle.Width -= control.Width;
					}
					break;
				case DockStyle.Right:
					clientRectangle.Width -= control.Width;
					if (flag)
					{
						clientRectangle.Width -= control.Width;
						clientRectangle.X += control.Width;
					}
					break;
				}
			}
			return clientRectangle;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00017034 File Offset: 0x00016034
		public void ReorderZoneToInnerMost(Zone zone)
		{
			int num = 0;
			if (this._innerControl != null)
			{
				num = this._container.Controls.IndexOf(this._innerControl) + 1;
			}
			int num2 = this._container.Controls.IndexOf(zone);
			if (num2 < num)
			{
				num--;
			}
			this._container.Controls.SetChildIndex(zone, num);
			this.RemoveShowingAutoHideWindows();
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00017098 File Offset: 0x00016098
		public void ReorderZoneToOuterMost(Zone zone)
		{
			int num = this.OuterControlIndex();
			int num2 = this._container.Controls.IndexOf(zone);
			if (num2 < num)
			{
				num--;
			}
			this._container.Controls.SetChildIndex(zone, num);
			this.RemoveShowingAutoHideWindows();
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x000170E0 File Offset: 0x000160E0
		public int OuterControlIndex()
		{
			int i = this._container.Controls.Count;
			if (this._outerControl != null)
			{
				i = this._container.Controls.IndexOf(this._outerControl);
			}
			while (i > 0)
			{
				if (!(this._container.Controls[i - 1] is AutoHidePanel))
				{
					break;
				}
				i--;
			}
			return i;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x00017148 File Offset: 0x00016148
		public void RemoveShowingAutoHideWindows()
		{
			this._ahpLeft.RemoveShowingWindow();
			this._ahpRight.RemoveShowingWindow();
			this._ahpTop.RemoveShowingWindow();
			this._ahpBottom.RemoveShowingWindow();
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00017178 File Offset: 0x00016178
		internal void RemoveShowingAutoHideWindowsExcept(AutoHidePanel except)
		{
			if (except != this._ahpLeft)
			{
				this._ahpLeft.RemoveShowingWindow();
			}
			if (except != this._ahpRight)
			{
				this._ahpRight.RemoveShowingWindow();
			}
			if (except != this._ahpTop)
			{
				this._ahpTop.RemoveShowingWindow();
			}
			if (except != this._ahpBottom)
			{
				this._ahpBottom.RemoveShowingWindow();
			}
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x000171D8 File Offset: 0x000161D8
		public void BringAutoHideIntoView(Content c)
		{
			if (this._ahpLeft.ContainsContent(c))
			{
				this._ahpLeft.BringContentIntoView(c);
			}
			if (this._ahpRight.ContainsContent(c))
			{
				this._ahpRight.BringContentIntoView(c);
			}
			if (this._ahpTop.ContainsContent(c))
			{
				this._ahpTop.BringContentIntoView(c);
			}
			if (this._ahpBottom.ContainsContent(c))
			{
				this._ahpBottom.BringContentIntoView(c);
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x00017250 File Offset: 0x00016250
		public void ValuesFromState(State newState, out DockStyle dockState, out Direction direction)
		{
			switch (newState)
			{
			case State.Floating:
				dockState = DockStyle.Fill;
				direction = Direction.Vertical;
				return;
			case State.DockTop:
				dockState = DockStyle.Top;
				direction = Direction.Horizontal;
				return;
			case State.DockBottom:
				dockState = DockStyle.Bottom;
				direction = Direction.Horizontal;
				return;
			case State.DockRight:
				dockState = DockStyle.Right;
				direction = Direction.Vertical;
				return;
			}
			dockState = DockStyle.Left;
			direction = Direction.Vertical;
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x000172A4 File Offset: 0x000162A4
		public byte[] SaveConfigToArray()
		{
			return this.SaveConfigToArray(Encoding.Unicode);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x000172C0 File Offset: 0x000162C0
		public byte[] SaveConfigToArray(Encoding encoding)
		{
			MemoryStream memoryStream = new MemoryStream();
			this.SaveConfigToStream(memoryStream, encoding);
			memoryStream.Close();
			return memoryStream.GetBuffer();
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x000172EB File Offset: 0x000162EB
		public void SaveConfigToFile(string filename)
		{
			this.SaveConfigToFile(filename, Encoding.Unicode);
		}

		// Token: 0x0600050D RID: 1293 RVA: 0x000172FC File Offset: 0x000162FC
		public void SaveConfigToFile(string filename, Encoding encoding)
		{
			FileStream fileStream = new FileStream(filename, FileMode.Create);
			this.SaveConfigToStream(fileStream, encoding);
			fileStream.Close();
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x00017320 File Offset: 0x00016320
		public void SaveConfigToStream(Stream stream, Encoding encoding)
		{
			XmlTextWriter xmlTextWriter = new XmlTextWriter(stream, encoding);
			xmlTextWriter.Formatting = Formatting.Indented;
			xmlTextWriter.WriteStartDocument();
			xmlTextWriter.WriteComment(" Magic, The User Interface library for .NET (www.dotnetmagic.com) ");
			xmlTextWriter.WriteComment(" Modifying this generated file will probably render it invalid ");
			xmlTextWriter.WriteStartElement("DockingConfig");
			xmlTextWriter.WriteAttributeString("FormatVersion", "5");
			xmlTextWriter.WriteAttributeString("InsideFill", this._insideFill.ToString());
			xmlTextWriter.WriteAttributeString("InnerMinimum", ConversionHelper.SizeToString(this._innerMinimum));
			this._container.SuspendLayout();
			ContentCollection contentCollection = new ContentCollection();
			ContentCollection contentCollection2 = this._contents.Copy();
			this._surpressVisibleEvents++;
			int count = contentCollection2.Count;
			for (int i = count - 1; i >= 0; i--)
			{
				Content content = contentCollection2[i];
				content.RecordRestore();
				content.SaveToXml(xmlTextWriter);
				if (content.Visible)
				{
					contentCollection.Insert(0, content);
					this.HideContent(content);
				}
			}
			this.OnSaveCustomConfig(xmlTextWriter);
			foreach (object obj in contentCollection)
			{
				Content c = (Content)obj;
				this.ShowContent(c);
			}
			this._surpressVisibleEvents--;
			this.AddInnerFillStyle();
			this._container.ResumeLayout();
			xmlTextWriter.WriteEndElement();
			xmlTextWriter.WriteEndDocument();
			xmlTextWriter.Close();
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x000174AC File Offset: 0x000164AC
		public void LoadConfigFromArray(byte[] buffer)
		{
			MemoryStream memoryStream = new MemoryStream(buffer);
			this.LoadConfigFromStream(memoryStream);
			memoryStream.Close();
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x000174D0 File Offset: 0x000164D0
		public void LoadConfigFromFile(string filename)
		{
			FileStream fileStream = new FileStream(filename, FileMode.Open);
			this.LoadConfigFromStream(fileStream);
			fileStream.Close();
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x000174F4 File Offset: 0x000164F4
		public void LoadConfigFromStream(Stream stream)
		{
			XmlTextReader xmlTextReader = new XmlTextReader(stream);
			xmlTextReader.WhitespaceHandling = WhitespaceHandling.None;
			xmlTextReader.MoveToContent();
			if (xmlTextReader.Name != "DockingConfig")
			{
				throw new ArgumentException("Root element must be 'DockingConfig'");
			}
			string attribute = xmlTextReader.GetAttribute(0);
			string attribute2 = xmlTextReader.GetAttribute(1);
			string attribute3 = xmlTextReader.GetAttribute(2);
			int num = (int)Convert.ToDouble(attribute);
			if (num < 3)
			{
				throw new ArgumentException("Can only load Version 3 and upwards Docking Configuration files");
			}
			this._insideFill = Convert.ToBoolean(attribute2);
			this._innerMinimum = ConversionHelper.StringToSize(attribute3);
			ContentCollection contentCollection = new ContentCollection();
			while (xmlTextReader.Read())
			{
				if (xmlTextReader.NodeType != XmlNodeType.EndElement || !(xmlTextReader.Name == "DockingConfig"))
				{
					if (xmlTextReader.Name == "Content")
					{
						contentCollection.Insert(0, new Content(xmlTextReader, num));
						if (!xmlTextReader.EOF)
						{
							continue;
						}
					}
					else
					{
						this.OnLoadCustomConfig(xmlTextReader);
						xmlTextReader.Close();
					}
				}
				xmlTextReader.Close();
				this._container.SuspendLayout();
				this.HideAllContents();
				foreach (object obj in contentCollection)
				{
					Content content = (Content)obj;
					Content content2 = this._contents[content.Title];
					if (content2 != null)
					{
						content2.Docked = content.Docked;
						content2.AutoHidden = content.AutoHidden;
						content2.CaptionBar = content.CaptionBar;
						content2.CloseButton = content.CloseButton;
						content2.DisplaySize = content.DisplaySize;
						content2.DisplayLocation = content.DisplayLocation;
						content2.AutoHideSize = content.AutoHideSize;
						content2.FloatingSize = content.FloatingSize;
						content2.DefaultRestore = content.DefaultRestore;
						content2.AutoHideRestore = content.AutoHideRestore;
						content2.DockingRestore = content.DockingRestore;
						content2.FloatingRestore = content.FloatingRestore;
						content2.ReconnectRestore();
						if (content.Visible)
						{
							this.ShowContent(content2);
						}
					}
				}
				this.AddInnerFillStyle();
				this._container.ResumeLayout();
				this._ahpLeft.Invalidate();
				this._ahpRight.Invalidate();
				this._ahpTop.Invalidate();
				this._ahpBottom.Invalidate();
				return;
			}
			throw new ArgumentException("An element was expected but could not be read in");
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0001777C File Offset: 0x0001677C
		public void PropogateNameValue(PropogateName name, object value)
		{
			foreach (object obj in this._container.Controls)
			{
				Control control = (Control)obj;
				Zone zone = control as Zone;
				if (zone != null)
				{
					zone.PropogateNameValue(name, value);
				}
			}
			if (this._container.FindForm() != null)
			{
				foreach (Form form in this._container.FindForm().OwnedForms)
				{
					FloatingForm floatingForm = form as FloatingForm;
					if (floatingForm != null)
					{
						floatingForm.PropogateNameValue(name, value);
					}
				}
			}
			this._ahpTop.PropogateNameValue(name, value);
			this._ahpLeft.PropogateNameValue(name, value);
			this._ahpRight.PropogateNameValue(name, value);
			this._ahpBottom.PropogateNameValue(name, value);
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x00017878 File Offset: 0x00016878
		public virtual bool OnContentHiding(Content c)
		{
			CancelEventArgs cancelEventArgs = new CancelEventArgs();
			if (this._surpressVisibleEvents == 0 && this.ContentHiding != null)
			{
				this.ContentHiding(c, cancelEventArgs);
			}
			return cancelEventArgs.Cancel;
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x000178B2 File Offset: 0x000168B2
		public virtual void OnContentHidden(Content c)
		{
			if (this._surpressVisibleEvents == 0 && this.ContentHidden != null)
			{
				this.ContentHidden(c, EventArgs.Empty);
			}
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x000178D5 File Offset: 0x000168D5
		public virtual void OnContentShown(Content c)
		{
			if (this._surpressVisibleEvents == 0 && this.ContentShown != null)
			{
				this.ContentShown(c, EventArgs.Empty);
			}
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x000178F8 File Offset: 0x000168F8
		public virtual void OnTabControlCreated(Crownwood.Magic.Controls.TabControl tabControl)
		{
			if (this.TabControlCreated != null)
			{
				this.TabControlCreated(tabControl);
			}
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0001790E File Offset: 0x0001690E
		public virtual void OnSaveCustomConfig(XmlTextWriter xmlOut)
		{
			if (this.SaveCustomConfig != null)
			{
				this.SaveCustomConfig(xmlOut);
			}
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x00017924 File Offset: 0x00016924
		public virtual void OnLoadCustomConfig(XmlTextReader xmlIn)
		{
			if (this.LoadCustomConfig != null)
			{
				this.LoadCustomConfig(xmlIn);
			}
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0001793C File Offset: 0x0001693C
		protected virtual void OnContentsClearing()
		{
			this._container.SuspendLayout();
			foreach (object obj in this._contents)
			{
				Content content = (Content)obj;
				if (content.ParentWindowContent != null)
				{
					content.ParentWindowContent.Contents.Remove(content);
				}
			}
			this._container.ResumeLayout();
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x000179CC File Offset: 0x000169CC
		protected virtual void OnContentRemoved(int index, object value)
		{
			this._container.SuspendLayout();
			Content content = value as Content;
			if (content != null && content.ParentWindowContent != null)
			{
				content.ParentWindowContent.Contents.Remove(content);
			}
			this._container.ResumeLayout();
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00017A14 File Offset: 0x00016A14
		protected virtual void OnContentClose(object sender, EventArgs e)
		{
			WindowDetailCaption windowDetailCaption = sender as WindowDetailCaption;
			if (windowDetailCaption != null)
			{
				WindowContentTabbed windowContentTabbed = windowDetailCaption.ParentWindow as WindowContentTabbed;
				if (windowContentTabbed != null)
				{
					Content currentContent = windowContentTabbed.CurrentContent;
					if (currentContent != null && !this.OnContentHiding(currentContent))
					{
						windowContentTabbed.HideCurrentContent();
					}
				}
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00017A54 File Offset: 0x00016A54
		protected virtual void OnInvertAutoHide(object sender, EventArgs e)
		{
			WindowDetail windowDetail = sender as WindowDetail;
			WindowContent wc = windowDetail.ParentWindow as WindowContent;
			this.InvertAutoHideWindowContent(wc);
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x00017A7C File Offset: 0x00016A7C
		protected virtual void InvertAutoHideWindowContent(WindowContent wc)
		{
			this._surpressVisibleEvents++;
			ContentCollection contentCollection = new ContentCollection();
			foreach (object obj in wc.Contents)
			{
				Content value = (Content)obj;
				contentCollection.Add(value);
			}
			this.AutoHideContents(contentCollection, wc.State);
			this._surpressVisibleEvents--;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x00017B14 File Offset: 0x00016B14
		internal AutoHidePanel AutoHidePanelForState(State state)
		{
			AutoHidePanel result = null;
			switch (state)
			{
			case State.DockTop:
				result = this._ahpTop;
				break;
			case State.DockBottom:
				result = this._ahpBottom;
				break;
			case State.DockLeft:
				result = this._ahpLeft;
				break;
			case State.DockRight:
				result = this._ahpRight;
				break;
			}
			return result;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00017B68 File Offset: 0x00016B68
		internal void AutoHideContents(ContentCollection cc, State state)
		{
			foreach (object obj in cc)
			{
				Content c = (Content)obj;
				this.HideContent(c);
			}
			AutoHidePanel autoHidePanel = this.AutoHidePanelForState(state);
			autoHidePanel.AddContentsAsGroup(cc);
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x00017BD8 File Offset: 0x00016BD8
		internal AutoHidePanel AutoHidePanelForContent(Content c)
		{
			AutoHidePanel result;
			if (this._ahpLeft.ContainsContent(c))
			{
				result = this._ahpLeft;
			}
			else if (this._ahpRight.ContainsContent(c))
			{
				result = this._ahpRight;
			}
			else if (this._ahpTop.ContainsContent(c))
			{
				result = this._ahpTop;
			}
			else if (this._ahpBottom.ContainsContent(c))
			{
				result = this._ahpBottom;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x00017C48 File Offset: 0x00016C48
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x00017C5F File Offset: 0x00016C5F
		internal int SurpressVisibleEvents
		{
			get
			{
				return this._surpressVisibleEvents;
			}
			set
			{
				this._surpressVisibleEvents = value;
			}
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00017C68 File Offset: 0x00016C68
		protected void AddAutoHidePanels()
		{
			this._ahpTop = new AutoHidePanel(this, DockStyle.Top);
			this._ahpLeft = new AutoHidePanel(this, DockStyle.Left);
			this._ahpBottom = new AutoHidePanel(this, DockStyle.Bottom);
			this._ahpRight = new AutoHidePanel(this, DockStyle.Right);
			this._ahpTop.Name = "Top";
			this._ahpLeft.Name = "Left";
			this._ahpBottom.Name = "Bottom";
			this._ahpRight.Name = "Right";
			this._container.Controls.AddRange(new Control[]
			{
				this._ahpBottom,
				this._ahpTop,
				this._ahpRight,
				this._ahpLeft
			});
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00017D28 File Offset: 0x00016D28
		protected void RepositionControlBefore(Control target, Control source)
		{
			int num = this._container.Controls.IndexOf(target);
			int num2 = this._container.Controls.IndexOf(source);
			if (num >= num2)
			{
				num--;
			}
			this._container.Controls.SetChildIndex(source, num);
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x00017D74 File Offset: 0x00016D74
		protected virtual void OnRestore(object sender, EventArgs e)
		{
			WindowDetailCaption windowDetailCaption = sender as WindowDetailCaption;
			if (windowDetailCaption != null)
			{
				this.RemoveAnyFillStyle();
				WindowContent windowContent = windowDetailCaption.ParentWindow as WindowContent;
				if (windowContent != null)
				{
					ContentCollection contentCollection = new ContentCollection();
					foreach (object obj in windowContent.Contents)
					{
						Content content = (Content)obj;
						content.RecordRestore();
						content.Docked = !content.Docked;
						contentCollection.Add(content);
					}
					int count = contentCollection.Count;
					if (count >= 1)
					{
						this.HideContent(contentCollection[0], false, true);
						this.ShowContent(contentCollection[0]);
						if (count >= 2)
						{
							WindowContent parentWindowContent = contentCollection[0].ParentWindowContent;
							if (parentWindowContent != null)
							{
								for (int i = 1; i < count; i++)
								{
									this.HideContent(contentCollection[i], false, true);
									parentWindowContent.Contents.Add(contentCollection[i]);
								}
							}
						}
					}
				}
				this.AddInnerFillStyle();
			}
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00017EA0 File Offset: 0x00016EA0
		protected void AddInnerFillStyle()
		{
			if (this._insideFill)
			{
				foreach (object obj in this._container.Controls)
				{
					Control control = (Control)obj;
					Zone zone = control as Zone;
					if (zone != null)
					{
						zone.Dock = DockStyle.Fill;
						break;
					}
				}
			}
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00017F20 File Offset: 0x00016F20
		protected void RemoveAnyFillStyle()
		{
			foreach (object obj in this._container.Controls)
			{
				Control control = (Control)obj;
				Zone zone = control as Zone;
				if (zone != null && zone.Dock == DockStyle.Fill)
				{
					DockStyle dock;
					Direction direction;
					this.ValuesFromState(zone.State, out dock, out direction);
					zone.Dock = dock;
				}
			}
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00017FB4 File Offset: 0x00016FB4
		protected void OnFormLoaded(object sender, EventArgs e)
		{
			this.ReorderAutoHidePanels();
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x00017FBC File Offset: 0x00016FBC
		protected void ReorderAutoHidePanels()
		{
			if (this._outerControl == null)
			{
				int count = this._container.Controls.Count;
				this._container.Controls.SetChildIndex(this._ahpLeft, count - 1);
				this._container.Controls.SetChildIndex(this._ahpRight, count - 1);
				this._container.Controls.SetChildIndex(this._ahpTop, count - 1);
				this._container.Controls.SetChildIndex(this._ahpBottom, count - 1);
			}
			else
			{
				this.RepositionControlBefore(this._outerControl, this._ahpBottom);
				this.RepositionControlBefore(this._outerControl, this._ahpTop);
				this.RepositionControlBefore(this._outerControl, this._ahpRight);
				this.RepositionControlBefore(this._outerControl, this._ahpLeft);
			}
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x00018090 File Offset: 0x00017090
		protected void OnContainerResized(object sender, EventArgs e)
		{
			if (this._autoResize)
			{
				Rectangle rectangle = this.InnerResizeRectangle(null);
				rectangle.Width -= this._innerMinimum.Width;
				rectangle.Height -= this._innerMinimum.Height;
				Form form = this._container as Form;
				if ((form == null || (form != null && form.WindowState != FormWindowState.Minimized)) && (rectangle.Width < 0 || rectangle.Height < 0))
				{
					this._container.SuspendLayout();
					ZoneCollection zoneCollection = new ZoneCollection();
					ZoneCollection zoneCollection2 = new ZoneCollection();
					ZoneCollection zoneCollection3 = new ZoneCollection();
					ZoneCollection zoneCollection4 = new ZoneCollection();
					foreach (object obj in this._container.Controls)
					{
						Control control = (Control)obj;
						Zone zone = control as Zone;
						if (zone != null)
						{
							switch (zone.State)
							{
							case State.DockTop:
								zoneCollection3.Add(zone);
								break;
							case State.DockBottom:
								zoneCollection4.Add(zone);
								break;
							case State.DockLeft:
								zoneCollection.Add(zone);
								break;
							case State.DockRight:
								zoneCollection2.Add(zone);
								break;
							}
						}
					}
					if (rectangle.Width < 0)
					{
						this.ResizeDirection(-rectangle.Width, zoneCollection, zoneCollection2, Direction.Horizontal);
					}
					if (rectangle.Height < 0)
					{
						this.ResizeDirection(-rectangle.Height, zoneCollection3, zoneCollection4, Direction.Vertical);
					}
					this._container.ResumeLayout();
				}
			}
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x00018240 File Offset: 0x00017240
		protected void ResizeDirection(int remainder, ZoneCollection zcAlpha, ZoneCollection zcBeta, Direction dir)
		{
			while (remainder > 0 && (zcAlpha.Count > 0 || zcBeta.Count > 0))
			{
				bool flag;
				if (dir == Direction.Horizontal)
				{
					this._firstHalfWidth = !this._firstHalfWidth;
					flag = this._firstHalfWidth;
				}
				else
				{
					this._firstHalfHeight = !this._firstHalfHeight;
					flag = this._firstHalfHeight;
				}
				int num;
				int num2;
				if (flag)
				{
					num = remainder / 2 + 1;
					num2 = remainder - num;
				}
				else
				{
					num2 = remainder / 2 + 1;
					num = remainder - num2;
				}
				if (zcAlpha.Count > 0)
				{
					Zone zone = zcAlpha[0];
					int num3;
					if (dir == Direction.Horizontal)
					{
						num3 = zone.Width - zone.MinimumWidth;
					}
					else
					{
						num3 = zone.Height - zone.MinimumHeight;
					}
					if (num3 > 0)
					{
						if (num3 > num)
						{
							num3 = num;
						}
						else
						{
							zcAlpha.Remove(zone);
						}
						if (dir == Direction.Horizontal)
						{
							zone.Width -= num3;
						}
						else
						{
							zone.Height -= num3;
						}
						remainder -= num3;
					}
					else
					{
						zcAlpha.Remove(zone);
					}
				}
				if (zcBeta.Count > 0)
				{
					Zone zone2 = zcBeta[0];
					int num3;
					if (dir == Direction.Horizontal)
					{
						num3 = zone2.Width - zone2.MinimumWidth;
					}
					else
					{
						num3 = zone2.Height - zone2.MinimumHeight;
					}
					if (num3 > 0)
					{
						if (num3 > num2)
						{
							num3 = num2;
						}
						else
						{
							zcBeta.Remove(zone2);
						}
						if (dir == Direction.Horizontal)
						{
							zone2.Width -= num3;
						}
						else
						{
							zone2.Height -= num3;
						}
						remainder -= num3;
					}
					else
					{
						zcBeta.Remove(zone2);
					}
				}
			}
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x000183C8 File Offset: 0x000173C8
		protected void OnPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
		{
			if (this._defaultBackColor)
			{
				this._backColor = SystemColors.Control;
				this.PropogateNameValue(PropogateName.BackColor, SystemColors.Control);
			}
			if (this._defaultActiveColor)
			{
				this._activeColor = SystemColors.ActiveCaption;
				this.PropogateNameValue(PropogateName.ActiveColor, SystemColors.ActiveCaption);
			}
			if (this._defaultActiveTextColor)
			{
				this._activeTextColor = SystemColors.ActiveCaptionText;
				this.PropogateNameValue(PropogateName.ActiveTextColor, SystemColors.ActiveCaptionText);
			}
			if (this._defaultInactiveTextColor)
			{
				this._inactiveTextColor = SystemColors.ControlText;
				this.PropogateNameValue(PropogateName.InactiveTextColor, SystemColors.ControlText);
			}
			if (this._defaultResizeBarColor)
			{
				this._resizeBarColor = SystemColors.Control;
				this.PropogateNameValue(PropogateName.ResizeBarColor, SystemColors.Control);
			}
			if (this._defaultCaptionFont)
			{
				this._captionFont = SystemInformation.MenuFont;
				this.PropogateNameValue(PropogateName.CaptionFont, SystemInformation.MenuFont);
			}
			if (this._defaultTabControlFont)
			{
				this._tabControlFont = SystemInformation.MenuFont;
				this.PropogateNameValue(PropogateName.TabControlFont, SystemInformation.MenuFont);
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x000184C8 File Offset: 0x000174C8
		public virtual void OnShowContextMenu(Point screenPos)
		{
			PopupMenu popupMenu = new PopupMenu();
			ContentCollection contentCollection = new ContentCollection();
			foreach (object obj in this._contents)
			{
				Content content = (Content)obj;
				int count = contentCollection.Count;
				int i;
				for (i = 0; i < count; i++)
				{
					if (content.Order < contentCollection[i].Order)
					{
						break;
					}
				}
				contentCollection.Insert(i, content);
			}
			foreach (object obj2 in contentCollection)
			{
				Content content2 = (Content)obj2;
				MenuCommand menuCommand = new MenuCommand(content2.Title, new EventHandler(this.OnToggleContentVisibility));
				menuCommand.Checked = content2.Visible;
				menuCommand.Tag = content2;
				popupMenu.MenuCommands.Add(menuCommand);
			}
			popupMenu.MenuCommands.Add(new MenuCommand("-"));
			popupMenu.MenuCommands.Add(new MenuCommand("Show All", new EventHandler(this.OnShowAll)));
			popupMenu.MenuCommands.Add(new MenuCommand("Hide All", new EventHandler(this.OnHideAll)));
			popupMenu.Style = this._visualStyle;
			if (this.OnContextMenu(popupMenu))
			{
				popupMenu.TrackPopup(screenPos);
			}
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x00018678 File Offset: 0x00017678
		protected bool OnContextMenu(PopupMenu context)
		{
			CancelEventArgs cancelEventArgs = new CancelEventArgs();
			if (this.ContextMenu != null)
			{
				this.ContextMenu(context, cancelEventArgs);
			}
			return !cancelEventArgs.Cancel;
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x000186B0 File Offset: 0x000176B0
		protected void OnToggleContentVisibility(object sender, EventArgs e)
		{
			MenuCommand menuCommand = sender as MenuCommand;
			if (menuCommand != null)
			{
				Content content = menuCommand.Tag as Content;
				if (content != null)
				{
					if (content.Visible)
					{
						this.HideContent(content);
					}
					else
					{
						this.ShowContent(content);
					}
				}
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x000186EF File Offset: 0x000176EF
		protected void OnShowAll(object sender, EventArgs e)
		{
			this.ShowAllContents();
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x000186F7 File Offset: 0x000176F7
		protected void OnHideAll(object sender, EventArgs e)
		{
			this.HideAllContents();
		}

		// Token: 0x040001D7 RID: 471
		protected bool _zoneMinMax;

		// Token: 0x040001D8 RID: 472
		protected bool _insideFill;

		// Token: 0x040001D9 RID: 473
		protected bool _autoResize;

		// Token: 0x040001DA RID: 474
		protected bool _firstHalfWidth;

		// Token: 0x040001DB RID: 475
		protected bool _firstHalfHeight;

		// Token: 0x040001DC RID: 476
		protected int _surpressVisibleEvents;

		// Token: 0x040001DD RID: 477
		protected int _resizeBarVector;

		// Token: 0x040001DE RID: 478
		protected Size _innerMinimum;

		// Token: 0x040001DF RID: 479
		protected Color _backColor;

		// Token: 0x040001E0 RID: 480
		protected Color _activeColor;

		// Token: 0x040001E1 RID: 481
		protected Color _activeTextColor;

		// Token: 0x040001E2 RID: 482
		protected Color _inactiveTextColor;

		// Token: 0x040001E3 RID: 483
		protected Color _resizeBarColor;

		// Token: 0x040001E4 RID: 484
		protected Font _captionFont;

		// Token: 0x040001E5 RID: 485
		protected Font _tabControlFont;

		// Token: 0x040001E6 RID: 486
		protected bool _defaultBackColor;

		// Token: 0x040001E7 RID: 487
		protected bool _defaultActiveColor;

		// Token: 0x040001E8 RID: 488
		protected bool _defaultActiveTextColor;

		// Token: 0x040001E9 RID: 489
		protected bool _defaultInactiveTextColor;

		// Token: 0x040001EA RID: 490
		protected bool _defaultResizeBarColor;

		// Token: 0x040001EB RID: 491
		protected bool _defaultCaptionFont;

		// Token: 0x040001EC RID: 492
		protected bool _defaultTabControlFont;

		// Token: 0x040001ED RID: 493
		protected bool _plainTabBorder;

		// Token: 0x040001EE RID: 494
		protected Control _innerControl;

		// Token: 0x040001EF RID: 495
		protected Control _outerControl;

		// Token: 0x040001F0 RID: 496
		protected AutoHidePanel _ahpTop;

		// Token: 0x040001F1 RID: 497
		protected AutoHidePanel _ahpLeft;

		// Token: 0x040001F2 RID: 498
		protected AutoHidePanel _ahpBottom;

		// Token: 0x040001F3 RID: 499
		protected AutoHidePanel _ahpRight;

		// Token: 0x040001F4 RID: 500
		protected VisualStyle _visualStyle;

		// Token: 0x040001F5 RID: 501
		protected ContainerControl _container;

		// Token: 0x040001F6 RID: 502
		protected ManagerContentCollection _contents;

		// Token: 0x02000054 RID: 84
		// (Invoke) Token: 0x06000533 RID: 1331
		public delegate void ContentHandler(Content c, EventArgs cea);

		// Token: 0x02000055 RID: 85
		// (Invoke) Token: 0x06000537 RID: 1335
		public delegate void ContentHidingHandler(Content c, CancelEventArgs cea);

		// Token: 0x02000056 RID: 86
		// (Invoke) Token: 0x0600053B RID: 1339
		public delegate void ContextMenuHandler(PopupMenu pm, CancelEventArgs cea);

		// Token: 0x02000057 RID: 87
		// (Invoke) Token: 0x0600053F RID: 1343
		public delegate void TabControlCreatedHandler(Crownwood.Magic.Controls.TabControl tabControl);

		// Token: 0x02000058 RID: 88
		// (Invoke) Token: 0x06000543 RID: 1347
		public delegate void SaveCustomConfigHandler(XmlTextWriter xmlOut);

		// Token: 0x02000059 RID: 89
		// (Invoke) Token: 0x06000547 RID: 1351
		public delegate void LoadCustomConfigHandler(XmlTextReader xmlIn);
	}
}
