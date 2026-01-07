using System;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using System.Xml;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Common;
using Crownwood.Magic.Menus;

namespace Crownwood.Magic.Controls
{
	// Token: 0x02000032 RID: 50
	public class TabGroupLeaf : TabGroupBase
	{
		// Token: 0x06000208 RID: 520 RVA: 0x00007DA0 File Offset: 0x00006DA0
		public TabGroupLeaf(TabbedGroups tabbedGroups, TabGroupBase parent) : base(tabbedGroups, parent)
		{
			this._tabControl = new TabControl();
			this._tabControl.DragFromControl = false;
			this._dragEntered = false;
			this._tabControl.AllowDrop = true;
			this._tabControl.DragDrop += this.OnControlDragDrop;
			this._tabControl.DragEnter += this.OnControlDragEnter;
			this._tabControl.DragLeave += this.OnControlDragLeave;
			this._tabControl.PageDragStart += this.OnPageDragStart;
			this._tabControl.PageDragMove += this.OnPageDragMove;
			this._tabControl.PageDragEnd += this.OnPageDragEnd;
			this._tabControl.PageDragQuit += this.OnPageDragQuit;
			this._tabControl.TabPages.Cleared += this.OnTabPagesCleared;
			this._tabControl.TabPages.Inserted += this.OnTabPagesInserted;
			this._tabControl.TabPages.Removed += this.OnTabPagesRemoved;
			this._tabControl.GotFocus += this.OnGainedFocus;
			this._tabControl.PageGotFocus += this.OnGainedFocus;
			this._tabControl.ClosePressed += this.OnClose;
			this._targetManager = null;
			this.DefinePopupMenuForControl(this._tabControl);
			this.Notify(TabGroupBase.NotifyCode.DisplayTabMode);
			this._tabbedGroups.OnTabControlCreated(this._tabControl);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00007F44 File Offset: 0x00006F44
		protected void DefinePopupMenuForControl(TabControl tabControl)
		{
			PopupMenu contextPopupMenu = new PopupMenu();
			this._mcClose = new MenuCommand("", new EventHandler(this.OnClose));
			this._mcSep1 = new MenuCommand("-");
			this._mcProm = new MenuCommand("", new EventHandler(this.OnToggleProminent));
			this._mcReba = new MenuCommand("", new EventHandler(this.OnRebalance));
			this._mcSep2 = new MenuCommand("-");
			this._mcHorz = new MenuCommand("", TabGroupLeaf._internalImages, 0, new EventHandler(this.OnNewVertical));
			this._mcVert = new MenuCommand("", TabGroupLeaf._internalImages, 1, new EventHandler(this.OnNewHorizontal));
			this._mcNext = new MenuCommand("", new EventHandler(this.OnMoveNext));
			this._mcPrev = new MenuCommand("", new EventHandler(this.OnMovePrevious));
			this._mcProm.RadioCheck = true;
			tabControl.ContextPopupMenu = contextPopupMenu;
			tabControl.PopupMenuDisplay += this.OnPopupMenuDisplay;
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000806C File Offset: 0x0000706C
		public TabPageCollection TabPages
		{
			get
			{
				return this._tabControl.TabPages;
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00008088 File Offset: 0x00007088
		public override void Notify(TabGroupBase.NotifyCode code)
		{
			if (code != TabGroupBase.NotifyCode.StyleChanged)
			{
				switch (code)
				{
				case TabGroupBase.NotifyCode.DisplayTabMode:
					switch (this._tabbedGroups.DisplayTabMode)
					{
					case TabbedGroups.DisplayTabModes.HideAll:
						this._tabControl.HideTabsMode = TabControl.HideTabsModes.HideAlways;
						break;
					case TabbedGroups.DisplayTabModes.ShowAll:
						this._tabControl.HideTabsMode = TabControl.HideTabsModes.ShowAlways;
						break;
					case TabbedGroups.DisplayTabModes.ShowActiveLeaf:
						this._tabControl.HideTabsMode = ((this._tabbedGroups.ActiveLeaf == this) ? TabControl.HideTabsModes.ShowAlways : TabControl.HideTabsModes.HideAlways);
						break;
					case TabbedGroups.DisplayTabModes.ShowMouseOver:
						this._tabControl.HideTabsMode = TabControl.HideTabsModes.HideWithoutMouse;
						break;
					case TabbedGroups.DisplayTabModes.ShowActiveAndMouseOver:
						this._tabControl.HideTabsMode = ((this._tabbedGroups.ActiveLeaf == this) ? TabControl.HideTabsModes.ShowAlways : TabControl.HideTabsModes.HideWithoutMouse);
						break;
					}
					break;
				case TabGroupBase.NotifyCode.ImageListChanging:
					if (this._tabbedGroups.ImageList == this._tabControl.ImageList)
					{
						this._tabControl.ImageList = null;
					}
					break;
				case TabGroupBase.NotifyCode.ImageListChanged:
					if (this._tabControl.ImageList == null)
					{
						this._tabControl.ImageList = this._tabbedGroups.ImageList;
					}
					break;
				}
			}
			else
			{
				this._tabControl.Style = this._tabbedGroups.Style;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600020C RID: 524 RVA: 0x000081B4 File Offset: 0x000071B4
		public override int Count
		{
			get
			{
				return this._tabControl.TabPages.Count;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600020D RID: 525 RVA: 0x000081D8 File Offset: 0x000071D8
		public override bool IsLeaf
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600020E RID: 526 RVA: 0x000081EC File Offset: 0x000071EC
		public override bool IsSequence
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600020F RID: 527 RVA: 0x00008200 File Offset: 0x00007200
		public override Control GroupControl
		{
			get
			{
				return this._tabControl;
			}
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00008218 File Offset: 0x00007218
		public override bool ContainsProminent(bool recurse)
		{
			TabGroupLeaf prominentLeaf = this._tabbedGroups.ProminentLeaf;
			return prominentLeaf != null && this == prominentLeaf;
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00008240 File Offset: 0x00007240
		public override void SaveToXml(XmlTextWriter xmlOut)
		{
			xmlOut.WriteStartElement("Leaf");
			xmlOut.WriteAttributeString("Count", this.Count.ToString());
			xmlOut.WriteAttributeString("Unique", this._unique.ToString());
			xmlOut.WriteAttributeString("Space", this._space.ToString());
			foreach (object obj in this._tabControl.TabPages)
			{
				TabPage tabPage = (TabPage)obj;
				string value = "null";
				if (this._tabbedGroups.SaveControls && tabPage.Control != null)
				{
					value = tabPage.Control.GetType().AssemblyQualifiedName;
				}
				xmlOut.WriteStartElement("Page");
				xmlOut.WriteAttributeString("Title", tabPage.Title);
				xmlOut.WriteAttributeString("ImageList", (tabPage.ImageList != null).ToString());
				xmlOut.WriteAttributeString("ImageIndex", tabPage.ImageIndex.ToString());
				xmlOut.WriteAttributeString("Selected", tabPage.Selected.ToString());
				xmlOut.WriteAttributeString("Control", value);
				xmlOut.WriteStartElement("CustomPageData");
				this._tabbedGroups.OnPageSaving(new TGPageSavingEventArgs(tabPage, xmlOut));
				xmlOut.WriteEndElement();
				xmlOut.WriteEndElement();
			}
			xmlOut.WriteEndElement();
		}

		// Token: 0x06000212 RID: 530 RVA: 0x000083D4 File Offset: 0x000073D4
		public override void LoadFromXml(XmlTextReader xmlIn)
		{
			string attribute = xmlIn.GetAttribute(0);
			string attribute2 = xmlIn.GetAttribute(1);
			string attribute3 = xmlIn.GetAttribute(2);
			int num = Convert.ToInt32(attribute);
			int unique = Convert.ToInt32(attribute2);
			decimal space = Convert.ToDecimal(attribute3);
			this._unique = unique;
			this._space = space;
			for (int i = 0; i < num; i++)
			{
				if (!xmlIn.Read())
				{
					throw new ArgumentException("An element was expected but could not be read in");
				}
				if (!(xmlIn.Name == "Page"))
				{
					throw new ArgumentException("Unknown element was encountered");
				}
				TabPage tabPage = new TabPage();
				string attribute4 = xmlIn.GetAttribute(0);
				string attribute5 = xmlIn.GetAttribute(1);
				string attribute6 = xmlIn.GetAttribute(2);
				string attribute7 = xmlIn.GetAttribute(3);
				string attribute8 = xmlIn.GetAttribute(4);
				bool flag = Convert.ToBoolean(attribute5);
				int imageIndex = Convert.ToInt32(attribute6);
				bool selected = Convert.ToBoolean(attribute7);
				tabPage.Title = attribute4;
				tabPage.ImageIndex = imageIndex;
				tabPage.Selected = selected;
				if (flag)
				{
					tabPage.ImageList = this._tabbedGroups.ImageList;
				}
				if (attribute8 != "null")
				{
					try
					{
						Type type = Type.GetType(attribute8);
						if (type != null)
						{
							Assembly assembly = type.Assembly;
							if (assembly != null)
							{
								object obj = assembly.CreateInstance(type.FullName);
								Control control = obj as Control;
								if (control != null)
								{
									tabPage.Control = control;
								}
							}
						}
					}
					catch
					{
					}
				}
				if (!xmlIn.Read())
				{
					throw new ArgumentException("An element was expected but could not be read in");
				}
				if (xmlIn.Name != "CustomPageData")
				{
					throw new ArgumentException("Expected 'CustomPageData' element was not found");
				}
				bool flag2 = xmlIn.IsEmptyElement;
				TGPageLoadingEventArgs tgpageLoadingEventArgs = new TGPageLoadingEventArgs(tabPage, xmlIn);
				this._tabbedGroups.OnPageLoading(tgpageLoadingEventArgs);
				if (!tgpageLoadingEventArgs.Cancel)
				{
					this._tabControl.TabPages.Add(tabPage);
				}
				while (!flag2)
				{
					if (xmlIn.NodeType == XmlNodeType.EndElement)
					{
						flag2 = (xmlIn.Name == "CustomPageData");
					}
					if (!flag2 && !xmlIn.Read())
					{
						throw new ArgumentException("An element was expected but could not be read in");
					}
				}
				if (!xmlIn.Read())
				{
					throw new ArgumentException("An element was expected but could not be read in");
				}
				if (xmlIn.NodeType != XmlNodeType.EndElement)
				{
					throw new ArgumentException("End of 'page' element expected but missing");
				}
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00008628 File Offset: 0x00007628
		protected void OnGainedFocus(object sender, EventArgs e)
		{
			this._tabbedGroups.ActiveLeaf = this;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00008636 File Offset: 0x00007636
		protected void OnTabPagesCleared()
		{
			if (this._tabbedGroups.AutoCompact)
			{
				this._tabbedGroups.Compact();
			}
			if (this._tabbedGroups.AutoCalculateDirty)
			{
				this._tabbedGroups.Dirty = true;
			}
		}

		// Token: 0x06000215 RID: 533 RVA: 0x00008669 File Offset: 0x00007669
		protected void OnTabPagesInserted(int index, object value)
		{
			if (this._tabbedGroups.ActiveLeaf == null)
			{
				this._tabbedGroups.ActiveLeaf = this;
			}
			if (this._tabbedGroups.AutoCalculateDirty)
			{
				this._tabbedGroups.Dirty = true;
			}
		}

		// Token: 0x06000216 RID: 534 RVA: 0x000086A0 File Offset: 0x000076A0
		protected void OnTabPagesRemoved(int index, object value)
		{
			if (this._tabControl.TabPages.Count == 0 && this._tabbedGroups.AutoCompact)
			{
				this._tabbedGroups.Compact();
			}
			if (this._tabbedGroups.AutoCalculateDirty)
			{
				this._tabbedGroups.Dirty = true;
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x000086F0 File Offset: 0x000076F0
		protected void OnPopupMenuDisplay(object sender, CancelEventArgs e)
		{
			this._tabControl.ContextPopupMenu.MenuCommands.Clear();
			this._tabControl.ContextPopupMenu.MenuCommands.AddRange(new MenuCommand[]
			{
				this._mcClose,
				this._mcSep1,
				this._mcProm,
				this._mcReba,
				this._mcSep2,
				this._mcHorz,
				this._mcVert,
				this._mcNext,
				this._mcPrev
			});
			if (!this._tabbedGroups.LayoutLock)
			{
				bool flag = this._tabControl.SelectedIndex != -1;
				this._mcClose.Text = this._tabbedGroups.CloseMenuText;
				this._mcProm.Text = this._tabbedGroups.ProminentMenuText;
				this._mcReba.Text = this._tabbedGroups.RebalanceMenuText;
				this._mcPrev.Text = this._tabbedGroups.MovePreviousMenuText;
				this._mcNext.Text = this._tabbedGroups.MoveNextMenuText;
				this._mcVert.Text = this._tabbedGroups.NewVerticalMenuText;
				this._mcHorz.Text = this._tabbedGroups.NewHorizontalMenuText;
				this._mcClose.Visible = (this._tabControl.ShowClose && flag);
				this._mcSep1.Visible = (this._tabControl.ShowClose && flag);
				this._mcProm.Checked = (this._tabbedGroups.ProminentLeaf == this);
				bool flag2 = flag && this._tabControl.TabPages.Count > 1;
				bool visible = flag2;
				bool visible2 = flag2;
				TabGroupSequence tabGroupSequence = this._parent as TabGroupSequence;
				if (tabGroupSequence.Count > 1)
				{
					if (tabGroupSequence.Direction == Direction.Vertical)
					{
						visible = false;
					}
					else
					{
						visible2 = false;
					}
				}
				this._mcVert.Visible = visible;
				this._mcHorz.Visible = visible2;
				this._mcNext.Visible = (flag && this._tabbedGroups.NextLeaf(this) != null);
				this._mcPrev.Visible = (flag && this._tabbedGroups.PreviousLeaf(this) != null);
			}
			else
			{
				this._mcClose.Visible = false;
				this._mcProm.Visible = false;
				this._mcReba.Visible = false;
				this._mcPrev.Visible = false;
				this._mcNext.Visible = false;
				this._mcVert.Visible = false;
				this._mcHorz.Visible = false;
				this._mcSep1.Visible = false;
				this._mcSep2.Visible = false;
			}
			TGContextMenuEventArgs tgcontextMenuEventArgs = new TGContextMenuEventArgs(this, this._tabControl, this._tabControl.SelectedTab, this._tabControl.ContextPopupMenu);
			this._tabbedGroups.OnPageContextMenu(tgcontextMenuEventArgs);
			int num = 0;
			foreach (object obj in this._tabControl.ContextPopupMenu.MenuCommands)
			{
				MenuCommand menuCommand = (MenuCommand)obj;
				if (menuCommand.Visible)
				{
					num++;
				}
			}
			e.Cancel = (tgcontextMenuEventArgs.Cancel || num == 0);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00008A68 File Offset: 0x00007A68
		internal void OnClose(object sender, EventArgs e)
		{
			if (this._tabControl.TabPages.Count > 0 || this._tabbedGroups.PageCloseWhenEmpty)
			{
				TGCloseRequestEventArgs tgcloseRequestEventArgs = new TGCloseRequestEventArgs(this, this._tabControl, this._tabControl.SelectedTab);
				this._tabbedGroups.OnPageCloseRequested(tgcloseRequestEventArgs);
				if (!tgcloseRequestEventArgs.Cancel && this._tabControl.TabPages.Count > 0)
				{
					this._tabControl.TabPages.Remove(this._tabControl.SelectedTab);
				}
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00008AEF File Offset: 0x00007AEF
		internal void OnToggleProminent(object sender, EventArgs e)
		{
			if (this._tabbedGroups.ProminentLeaf == this)
			{
				this._tabbedGroups.ProminentLeaf = null;
			}
			else
			{
				this._tabbedGroups.ProminentLeaf = this;
			}
		}

		// Token: 0x0600021A RID: 538 RVA: 0x00008B19 File Offset: 0x00007B19
		internal void OnRebalance(object sender, EventArgs e)
		{
			this._tabbedGroups.Rebalance();
		}

		// Token: 0x0600021B RID: 539 RVA: 0x00008B28 File Offset: 0x00007B28
		internal void OnMovePrevious(object sender, EventArgs e)
		{
			TabGroupLeaf tabGroupLeaf = this._tabbedGroups.PreviousLeaf(this);
			if (tabGroupLeaf != null)
			{
				this.MovePageToLeaf(tabGroupLeaf);
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x00008B4C File Offset: 0x00007B4C
		internal void OnMoveNext(object sender, EventArgs e)
		{
			TabGroupLeaf tabGroupLeaf = this._tabbedGroups.NextLeaf(this);
			if (tabGroupLeaf != null)
			{
				this.MovePageToLeaf(tabGroupLeaf);
			}
		}

		// Token: 0x0600021D RID: 541 RVA: 0x00008B70 File Offset: 0x00007B70
		internal void OnNewVertical(object sender, EventArgs e)
		{
			this.NewVerticalGroup(this, false);
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00008B7A File Offset: 0x00007B7A
		protected void OnNewHorizontal(object sender, EventArgs e)
		{
			this.NewHorizontalGroup(this, false);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x00008B84 File Offset: 0x00007B84
		internal void NewVerticalGroup(TabGroupLeaf sourceLeaf, bool before)
		{
			TabGroupSequence tabGroupSequence = base.Parent as TabGroupSequence;
			if (tabGroupSequence != null)
			{
				tabGroupSequence.Direction = Direction.Vertical;
				this.AddGroupToSequence(tabGroupSequence, sourceLeaf, before);
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00008BB0 File Offset: 0x00007BB0
		internal void NewHorizontalGroup(TabGroupLeaf sourceLeaf, bool before)
		{
			TabGroupSequence tabGroupSequence = base.Parent as TabGroupSequence;
			if (tabGroupSequence != null)
			{
				tabGroupSequence.Direction = Direction.Horizontal;
				this.AddGroupToSequence(tabGroupSequence, sourceLeaf, before);
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00008BDC File Offset: 0x00007BDC
		internal void MovePageToLeaf(TabGroupLeaf leaf)
		{
			bool autoCompact = this._tabbedGroups.AutoCompact;
			this._tabbedGroups.AutoCompact = false;
			TabPage selectedTab = this._tabControl.SelectedTab;
			this._tabControl.TabPages.Remove(selectedTab);
			leaf.TabPages.Add(selectedTab);
			this._tabbedGroups.ActiveLeaf = leaf;
			TabControl tabControl = leaf.GroupControl as TabControl;
			tabControl.SelectedTab = selectedTab;
			this._tabbedGroups.AutoCompact = autoCompact;
			if (this._tabbedGroups.AutoCompact)
			{
				this._tabbedGroups.Compact();
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00008C70 File Offset: 0x00007C70
		protected void AddGroupToSequence(TabGroupSequence tgs, TabGroupLeaf sourceLeaf, bool before)
		{
			bool autoCompact = this._tabbedGroups.AutoCompact;
			this._tabbedGroups.AutoCompact = false;
			int num = tgs.IndexOf(this);
			TabGroupLeaf tabGroupLeaf;
			if (before)
			{
				tabGroupLeaf = tgs.InsertNewLeaf(num);
			}
			else if (num == tgs.Count - 1)
			{
				tabGroupLeaf = tgs.AddNewLeaf();
			}
			else
			{
				tabGroupLeaf = tgs.InsertNewLeaf(num + 1);
			}
			TabControl tabControl = sourceLeaf.GroupControl as TabControl;
			TabPage selectedTab = tabControl.SelectedTab;
			tabControl.TabPages.Remove(selectedTab);
			tabGroupLeaf.TabPages.Add(selectedTab);
			this._tabbedGroups.AutoCompact = autoCompact;
			if (this._tabbedGroups.AutoCompact)
			{
				this._tabbedGroups.Compact();
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00008D1D File Offset: 0x00007D1D
		protected void OnPageDragStart(object sender, MouseEventArgs e)
		{
			if (!this._tabbedGroups.LayoutLock)
			{
				this._savedCursor = this._tabControl.Cursor;
				this._targetManager = new TargetManager(this._tabbedGroups, this, this._tabControl);
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00008D58 File Offset: 0x00007D58
		protected void OnPageDragMove(object sender, MouseEventArgs e)
		{
			if (!this._tabbedGroups.LayoutLock)
			{
				Point mousePos = this._tabControl.PointToScreen(new Point(e.X, e.Y));
				this._targetManager.MouseMove(mousePos);
			}
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00008D9B File Offset: 0x00007D9B
		protected void OnPageDragEnd(object sender, MouseEventArgs e)
		{
			if (!this._tabbedGroups.LayoutLock)
			{
				this._targetManager.Exit();
				this._targetManager = null;
				this._tabControl.Cursor = this._savedCursor;
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00008DCD File Offset: 0x00007DCD
		protected void OnPageDragQuit(object sender, MouseEventArgs e)
		{
			if (!this._tabbedGroups.LayoutLock)
			{
				this._targetManager.Quit();
				this._targetManager = null;
				this._tabControl.Cursor = this._savedCursor;
			}
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00008DFF File Offset: 0x00007DFF
		protected void OnControlDragEnter(object sender, DragEventArgs drgevent)
		{
			if (!this._tabbedGroups.LayoutLock)
			{
				this._dragEntered = this.ValidFormat(drgevent);
				if (this._dragEntered)
				{
					this.DrawDragIndicator();
					drgevent.Effect = DragDropEffects.Copy;
				}
			}
			else
			{
				drgevent.Effect = DragDropEffects.None;
			}
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00008E39 File Offset: 0x00007E39
		protected void OnControlDragDrop(object sender, DragEventArgs drgevent)
		{
			if (this._dragEntered)
			{
				this.DrawDragIndicator();
				this._tabbedGroups.OnExternalDrop(this, this._tabControl, this.GetDragProvider(drgevent));
			}
			this._dragEntered = false;
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00008E69 File Offset: 0x00007E69
		protected void OnControlDragLeave(object sender, EventArgs e)
		{
			if (this._dragEntered)
			{
				this.DrawDragIndicator();
			}
			this._dragEntered = false;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00008E80 File Offset: 0x00007E80
		protected bool ValidFormat(DragEventArgs e)
		{
			return e.Data.GetDataPresent(typeof(TabbedGroups.DragProvider));
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00008EA8 File Offset: 0x00007EA8
		protected TabbedGroups.DragProvider GetDragProvider(DragEventArgs e)
		{
			return (TabbedGroups.DragProvider)e.Data.GetData(typeof(TabbedGroups.DragProvider));
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00008ED4 File Offset: 0x00007ED4
		protected void DrawDragIndicator()
		{
			Rectangle r = new Rectangle(new Point(0, 0), this._tabControl.ClientSize);
			TargetManager.DrawDragRectangle(this._tabControl.RectangleToScreen(r));
		}

		// Token: 0x0400008E RID: 142
		protected const int _imageWidth = 16;

		// Token: 0x0400008F RID: 143
		protected const int _imageHeight = 16;

		// Token: 0x04000090 RID: 144
		protected const int _imageHorzSplit = 0;

		// Token: 0x04000091 RID: 145
		protected const int _imageVertSplit = 1;

		// Token: 0x04000092 RID: 146
		protected static ImageList _internalImages = ResourceHelper.LoadBitmapStrip(Type.GetType("Crownwood.Magic.Controls.TabbedGroups"), "Crownwood.Magic.Resources.ImagesTabbedGroups.bmp", new Size(16, 16), new Point(0, 0));

		// Token: 0x04000093 RID: 147
		protected MenuCommand _mcClose;

		// Token: 0x04000094 RID: 148
		protected MenuCommand _mcSep1;

		// Token: 0x04000095 RID: 149
		protected MenuCommand _mcProm;

		// Token: 0x04000096 RID: 150
		protected MenuCommand _mcReba;

		// Token: 0x04000097 RID: 151
		protected MenuCommand _mcSep2;

		// Token: 0x04000098 RID: 152
		protected MenuCommand _mcPrev;

		// Token: 0x04000099 RID: 153
		protected MenuCommand _mcNext;

		// Token: 0x0400009A RID: 154
		protected MenuCommand _mcVert;

		// Token: 0x0400009B RID: 155
		protected MenuCommand _mcHorz;

		// Token: 0x0400009C RID: 156
		protected Cursor _savedCursor;

		// Token: 0x0400009D RID: 157
		protected bool _dragEntered;

		// Token: 0x0400009E RID: 158
		protected TargetManager _targetManager;

		// Token: 0x0400009F RID: 159
		protected TabControl _tabControl;
	}
}
