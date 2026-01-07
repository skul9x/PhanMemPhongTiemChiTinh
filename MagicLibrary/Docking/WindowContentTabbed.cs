using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Common;
using Crownwood.Magic.Controls;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000074 RID: 116
	[ToolboxItem(false)]
	public class WindowContentTabbed : WindowContent, IHotZoneSource, IMessageFilter
	{
		// Token: 0x0600063B RID: 1595 RVA: 0x0001E7D0 File Offset: 0x0001D7D0
		public WindowContentTabbed(DockingManager manager, VisualStyle vs) : base(manager, vs)
		{
			this._redocker = null;
			this._activeContent = null;
			this._tabControl = new Crownwood.Magic.Controls.TabControl();
			this._tabControl.Dock = DockStyle.Fill;
			this._tabControl.HideTabsMode = Crownwood.Magic.Controls.TabControl.HideTabsModes.HideUsingLogic;
			this._tabControl.GotFocus += this.OnTabControlGotFocus;
			this._tabControl.LostFocus += this.OnTabControlLostFocus;
			this._tabControl.PageGotFocus += this.OnTabControlGotFocus;
			this._tabControl.PageLostFocus += this.OnTabControlLostFocus;
			this._tabControl.SelectionChanged += this.OnSelectionChanged;
			this._tabControl.PageDragStart += this.OnPageDragStart;
			this._tabControl.PageDragMove += this.OnPageDragMove;
			this._tabControl.PageDragEnd += this.OnPageDragEnd;
			this._tabControl.PageDragQuit += this.OnPageDragQuit;
			this._tabControl.DoubleClickTab += this.OnDoubleClickTab;
			this._tabControl.Font = manager.TabControlFont;
			this._tabControl.BackColor = manager.BackColor;
			this._tabControl.ForeColor = manager.InactiveTextColor;
			this._tabControl.Style = vs;
			manager.OnTabControlCreated(this._tabControl);
			switch (vs)
			{
			case VisualStyle.IDE:
				base.Controls.Add(this._tabControl);
				break;
			case VisualStyle.Plain:
			{
				this._tabControl.InsetBorderPagesOnly = !this._manager.PlainTabBorder;
				BorderForControl borderForControl = new BorderForControl(this._tabControl, WindowContentTabbed._plainBorder);
				borderForControl.Dock = DockStyle.Fill;
				borderForControl.BackColor = this._manager.BackColor;
				base.Controls.Add(borderForControl);
				break;
			}
			}
			Application.AddMessageFilter(this);
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x0001E9C4 File Offset: 0x0001D9C4
		public Content CurrentContent
		{
			get
			{
				Crownwood.Magic.Controls.TabPage selectedTab = this._tabControl.SelectedTab;
				Content result;
				if (selectedTab != null)
				{
					result = (Content)selectedTab.Tag;
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0001E9F4 File Offset: 0x0001D9F4
		public Crownwood.Magic.Controls.TabControl TabControl
		{
			get
			{
				return this._tabControl;
			}
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0001EA0C File Offset: 0x0001DA0C
		public void HideCurrentContent()
		{
			Crownwood.Magic.Controls.TabPage selectedTab = this._tabControl.SelectedTab;
			int count = this._tabControl.TabPages.Count;
			int selectedIndex = this._tabControl.SelectedIndex;
			if (count > 1)
			{
				int num = selectedIndex + 1;
				if (num == count)
				{
					num = 0;
				}
				this._tabControl.SelectedIndex = num;
			}
			else
			{
				base.Hide();
				this._manager.Container.Focus();
			}
			if (selectedTab != null)
			{
				this._manager.HideContent(selectedTab.Tag as Content);
			}
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0001EA90 File Offset: 0x0001DA90
		public override void BringContentToFront(Content c)
		{
			foreach (object obj in this._tabControl.TabPages)
			{
				Crownwood.Magic.Controls.TabPage tabPage = (Crownwood.Magic.Controls.TabPage)obj;
				if (tabPage.Tag == c)
				{
					this._tabControl.SelectedTab = tabPage;
					break;
				}
			}
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0001EB0C File Offset: 0x0001DB0C
		public override void PropogateNameValue(PropogateName name, object value)
		{
			base.PropogateNameValue(name, value);
			if (name != PropogateName.BackColor)
			{
				if (name != PropogateName.InactiveTextColor)
				{
					switch (name)
					{
					case PropogateName.TabControlFont:
						this._tabControl.Font = (Font)value;
						break;
					case PropogateName.PlainTabBorder:
						this._tabControl.InsetBorderPagesOnly = !(bool)value;
						break;
					}
				}
				else
				{
					this._tabControl.ForeColor = (Color)value;
				}
			}
			else
			{
				Color backColor = (Color)value;
				if (this._style == VisualStyle.Plain)
				{
					BorderForControl borderForControl = base.Controls[0] as BorderForControl;
					borderForControl.BackColor = backColor;
				}
				this._tabControl.BackColor = backColor;
				this.BackColor = backColor;
				base.Invalidate();
			}
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x0001EBCF File Offset: 0x0001DBCF
		protected override void OnContentsClearing()
		{
			this._tabControl.TabPages.Clear();
			base.OnContentsClearing();
			if (!base.AutoDispose)
			{
				this.NotifyFullTitleText("");
			}
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0001EBFC File Offset: 0x0001DBFC
		protected override void OnContentInserted(int index, object value)
		{
			base.OnContentInserted(index, value);
			Content content = value as Content;
			Crownwood.Magic.Controls.TabPage tabPage = new Crownwood.Magic.Controls.TabPage();
			tabPage.Title = content.Title;
			tabPage.ImageList = content.ImageList;
			tabPage.ImageIndex = content.ImageIndex;
			tabPage.Control = content.Control;
			tabPage.Tag = content;
			this._tabControl.TabPages.Insert(index, tabPage);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0001EC68 File Offset: 0x0001DC68
		protected override void OnContentRemoving(int index, object value)
		{
			base.OnContentRemoving(index, value);
			Content content = value as Content;
			foreach (object obj in this._tabControl.TabPages)
			{
				Crownwood.Magic.Controls.TabPage tabPage = (Crownwood.Magic.Controls.TabPage)obj;
				if (tabPage.Tag == content)
				{
					this._tabControl.TabPages.Remove(tabPage);
					break;
				}
			}
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0001ECF8 File Offset: 0x0001DCF8
		public override void WindowDetailGotFocus(WindowDetail wd)
		{
			this._tabControl.Focus();
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0001ED08 File Offset: 0x0001DD08
		protected void OnSelectionChanged(object sender, EventArgs e)
		{
			if (this._tabControl.TabPages.Count == 0)
			{
				this.NotifyFullTitleText("");
			}
			else if (this._tabControl.SelectedIndex != -1)
			{
				Content content = this._tabControl.SelectedTab.Tag as Content;
				this.NotifyAutoHideImage(content.AutoHidden);
				this.NotifyCloseButton(content.CloseButton);
				this.NotifyHideButton(content.HideButton);
				this.NotifyFullTitleText(content.FullTitle);
				this.NotifyShowCaptionBar(content.CaptionBar);
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0001ED94 File Offset: 0x0001DD94
		protected void OnTabControlGotFocus(object sender, EventArgs e)
		{
			this.NotifyContentGotFocus();
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0001ED9C File Offset: 0x0001DD9C
		protected void OnTabControlLostFocus(object sender, EventArgs e)
		{
			this.NotifyContentLostFocus();
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0001EDA4 File Offset: 0x0001DDA4
		public void AddHotZones(Redocker redock, HotZoneCollection collection)
		{
			RedockerContent redockerContent = redock as RedockerContent;
			bool flag = false;
			bool flag2 = false;
			if (redockerContent.WindowContent != null && redockerContent.WindowContent == this)
			{
				flag = true;
			}
			if (flag && !this._contents.Contains(redockerContent.Content))
			{
				flag2 = true;
			}
			Rectangle newSize = base.RectangleToScreen(base.ClientRectangle);
			Rectangle hotArea = this._tabControl.RectangleToScreen(this._tabControl.ClientRectangle);
			foreach (object obj in this._windowDetails)
			{
				WindowDetail windowDetail = (WindowDetail)obj;
				WindowDetailCaption windowDetailCaption = windowDetail as WindowDetailCaption;
				if (windowDetailCaption != null)
				{
					hotArea = windowDetailCaption.RectangleToScreen(windowDetailCaption.ClientRectangle);
					hotArea.Inflate(WindowContentTabbed._hotAreaInflate, WindowContentTabbed._hotAreaInflate);
					break;
				}
			}
			if (flag2)
			{
				collection.Add(new HotZoneNull(hotArea));
			}
			else
			{
				collection.Add(new HotZoneTabbed(hotArea, newSize, this, flag));
			}
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001EEBC File Offset: 0x0001DEBC
		protected void OnDoubleClickTab(Crownwood.Magic.Controls.TabControl tc, Crownwood.Magic.Controls.TabPage page)
		{
			Content content = (Content)page.Tag;
			content.RecordRestore();
			content.Docked = !content.Docked;
			this._manager.HideContent(content, false, true);
			this._manager.ShowContent(content);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001EF08 File Offset: 0x0001DF08
		protected void OnPageDragStart(object sender, MouseEventArgs e)
		{
			if (base.RedockAllowed)
			{
				Crownwood.Magic.Controls.TabPage selectedTab = this._tabControl.SelectedTab;
				Content c = selectedTab.Tag as Content;
				this._dragPageIndex = this._tabControl.TabPages.IndexOf(selectedTab);
				this._tabControl.TabPages.Remove(selectedTab);
				this.Refresh();
				this._redocker = new RedockerContent(this._tabControl, c, this, new Point(e.X, e.Y));
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0001EF87 File Offset: 0x0001DF87
		protected void OnPageDragMove(object sender, MouseEventArgs e)
		{
			if (this._redocker != null)
			{
				this._redocker.OnMouseMove(e);
			}
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0001EFA0 File Offset: 0x0001DFA0
		protected void OnPageDragEnd(object sender, MouseEventArgs e)
		{
			if (this._redocker != null)
			{
				if (!this._redocker.OnMouseUp(e))
				{
					this.RestoreDraggingPage();
				}
				this._redocker = null;
			}
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0001EFD2 File Offset: 0x0001DFD2
		protected void OnPageDragQuit(object sender, MouseEventArgs e)
		{
			if (this._redocker != null)
			{
				this.RestoreDraggingPage();
				this._redocker = null;
			}
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0001EFEC File Offset: 0x0001DFEC
		protected override void OnContentChanged(Content obj, Content.Property prop)
		{
			foreach (object obj2 in this._tabControl.TabPages)
			{
				Crownwood.Magic.Controls.TabPage tabPage = (Crownwood.Magic.Controls.TabPage)obj2;
				if (tabPage.Tag == obj)
				{
					switch (prop)
					{
					case Content.Property.Control:
						tabPage.Control = obj.Control;
						break;
					case Content.Property.Title:
						tabPage.Title = obj.Title;
						break;
					case Content.Property.FullTitle:
						if (this._tabControl.SelectedTab == tabPage)
						{
							this.NotifyFullTitleText(obj.FullTitle);
						}
						break;
					case Content.Property.ImageList:
						tabPage.ImageList = obj.ImageList;
						break;
					case Content.Property.ImageIndex:
						tabPage.ImageIndex = obj.ImageIndex;
						break;
					case Content.Property.CaptionBar:
						if (this._tabControl.SelectedTab == tabPage)
						{
							Content content = tabPage.Tag as Content;
							this.NotifyShowCaptionBar(content.CaptionBar);
						}
						break;
					case Content.Property.CloseButton:
						if (this._tabControl.SelectedTab == tabPage)
						{
							Content content2 = tabPage.Tag as Content;
							this.NotifyCloseButton(content2.CloseButton);
						}
						break;
					case Content.Property.HideButton:
						if (this._tabControl.SelectedTab == tabPage)
						{
							Content content3 = tabPage.Tag as Content;
							this.NotifyHideButton(content3.HideButton);
						}
						break;
					}
					break;
				}
			}
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0001F174 File Offset: 0x0001E174
		protected override void OnResize(EventArgs e)
		{
			foreach (object obj in this._contents)
			{
				Content content = (Content)obj;
				switch (this._state)
				{
				case State.Floating:
				{
					Form form = base.FindForm();
					if (form == null)
					{
						content.DisplaySize = base.ClientSize;
					}
					else
					{
						content.DisplaySize = form.Size;
					}
					break;
				}
				case State.DockTop:
				case State.DockBottom:
					if (this.Dock != DockStyle.Fill)
					{
						content.DisplaySize = new Size(content.DisplaySize.Width, base.ClientSize.Height);
					}
					break;
				case State.DockLeft:
				case State.DockRight:
					if (this.Dock != DockStyle.Fill)
					{
						content.DisplaySize = new Size(base.ClientSize.Width, content.DisplaySize.Height);
					}
					break;
				}
			}
			base.OnResize(e);
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0001F298 File Offset: 0x0001E298
		public override Restore RecordRestore(object child)
		{
			Content content = child as Content;
			StringCollection stringCollection = new StringCollection();
			StringCollection stringCollection2 = new StringCollection();
			bool flag = true;
			foreach (object obj in this._contents)
			{
				Content content2 = (Content)obj;
				if (content2 == content)
				{
					flag = false;
				}
				else if (flag)
				{
					stringCollection2.Add(content2.Title);
				}
				else
				{
					stringCollection.Add(content2.Title);
				}
			}
			bool selected = false;
			if (this._tabControl.SelectedIndex != -1)
			{
				Content content3 = this._tabControl.SelectedTab.Tag as Content;
				selected = (content3 == content);
			}
			Restore restore = new RestoreWindowContent(null, content, stringCollection, stringCollection2, selected);
			if (this._parentZone != null)
			{
				restore = this._parentZone.RecordRestore(this, child, restore);
			}
			return restore;
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0001F39C File Offset: 0x0001E39C
		public bool PreFilterMessage(ref Message m)
		{
			bool result;
			if (m.Msg == 256 && (int)m.WParam == 27 && this._redocker != null)
			{
				this._redocker.QuitTrackingMode(null);
				this.RestoreDraggingPage();
				this._redocker = null;
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0001F3F0 File Offset: 0x0001E3F0
		protected void RestoreDraggingPage()
		{
			Crownwood.Magic.Controls.TabPage tabPage = new Crownwood.Magic.Controls.TabPage();
			Content content = this._redocker.Content;
			tabPage.Title = content.Title;
			tabPage.ImageList = content.ImageList;
			tabPage.ImageIndex = content.ImageIndex;
			tabPage.Control = content.Control;
			tabPage.Tag = content;
			tabPage.Selected = true;
			this._tabControl.TabPages.Insert(this._dragPageIndex, tabPage);
			this.NotifyFullTitleText(content.FullTitle);
		}

		// Token: 0x04000271 RID: 625
		protected static int _plainBorder = 3;

		// Token: 0x04000272 RID: 626
		protected static int _hotAreaInflate = -3;

		// Token: 0x04000273 RID: 627
		protected int _dragPageIndex;

		// Token: 0x04000274 RID: 628
		protected Content _activeContent;

		// Token: 0x04000275 RID: 629
		protected RedockerContent _redocker;

		// Token: 0x04000276 RID: 630
		protected Crownwood.Magic.Controls.TabControl _tabControl;
	}
}
