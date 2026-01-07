using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Common;
using Crownwood.Magic.Controls;
using Crownwood.Magic.Win32;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000049 RID: 73
	[ToolboxItem(false)]
	public class AutoHidePanel : Panel, IMessageFilter
	{
		// Token: 0x06000435 RID: 1077 RVA: 0x00012F20 File Offset: 0x00011F20
		public AutoHidePanel(DockingManager manager, DockStyle dockEdge)
		{
			this._number = AutoHidePanel._num++;
			this._defaultColor = true;
			this._dismissRunning = false;
			this._slideRunning = false;
			this._ignoreDismiss = false;
			this._killing = false;
			this._manager = manager;
			this._currentWCT = null;
			this._currentPanel = null;
			this._slideRect = default(Rectangle);
			this._rememberRect = default(Rectangle);
			int num = TabStub.TabStubVector(this.Font);
			base.Size = new Size(num, num);
			this.Dock = dockEdge;
			base.Hide();
			this._manager.Container.Resize += this.OnContainerResized;
			Application.AddMessageFilter(this);
			this.CreateTimers();
		}

		// Token: 0x06000436 RID: 1078 RVA: 0x00012FE4 File Offset: 0x00011FE4
		public void PropogateNameValue(PropogateName name, object value)
		{
			if (name != PropogateName.BackColor)
			{
				if (name == PropogateName.CaptionFont)
				{
					this.Font = (Font)value;
					int num = TabStub.TabStubVector(this.Font);
					base.Size = new Size(num, num);
					base.Invalidate();
				}
			}
			else
			{
				this.BackColor = (Color)value;
				base.Invalidate();
			}
			foreach (object obj in base.Controls)
			{
				TabStub tabStub = (TabStub)obj;
				tabStub.PropogateNameValue(name, value);
			}
			if (this._currentPanel != null)
			{
				this._currentPanel.PropogateNameValue(name, value);
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x000130B4 File Offset: 0x000120B4
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x000130CB File Offset: 0x000120CB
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
					base.BackColor = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000439 RID: 1081 RVA: 0x000130F9 File Offset: 0x000120F9
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			if (this._defaultColor)
			{
				base.Invalidate();
			}
		}

		// Token: 0x0600043A RID: 1082 RVA: 0x0001310C File Offset: 0x0001210C
		protected void CreateTimers()
		{
			this._slideTimer = new Timer();
			this._slideTimer.Interval = AutoHidePanel._slideInterval;
			this._slideTimer.Tick += this.OnSlideTick;
			this._dismissTimer = new Timer();
			this._dismissTimer.Interval = AutoHidePanel._dismissInterval;
			this._dismissTimer.Tick += this.OnDismissTick;
		}

		// Token: 0x0600043B RID: 1083 RVA: 0x0001317D File Offset: 0x0001217D
		protected void StartDismissTimer()
		{
			if (!this._dismissRunning)
			{
				this._dismissRunning = true;
				this._dismissTimer.Start();
			}
		}

		// Token: 0x0600043C RID: 1084 RVA: 0x00013199 File Offset: 0x00012199
		protected void StopDismissTimer()
		{
			this._dismissRunning = false;
			this._dismissTimer.Stop();
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x000131AD File Offset: 0x000121AD
		protected void StartSlideTimer()
		{
			if (!this._slideRunning)
			{
				this._slideStep = 0;
				this._slideRunning = true;
				this._slideTimer.Start();
			}
		}

		// Token: 0x0600043E RID: 1086 RVA: 0x000131D0 File Offset: 0x000121D0
		protected void StopSlideTimer()
		{
			this._slideRunning = false;
			this._slideTimer.Stop();
		}

		// Token: 0x0600043F RID: 1087 RVA: 0x000131E4 File Offset: 0x000121E4
		public bool ContainsContent(Content c)
		{
			return this.TabStubForContent(c) != null;
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x00013204 File Offset: 0x00012204
		protected TabStub TabStubForContent(Content c)
		{
			foreach (object obj in base.Controls)
			{
				TabStub tabStub = (TabStub)obj;
				foreach (object obj2 in tabStub.TabPages)
				{
					Crownwood.Magic.Controls.TabPage tabPage = (Crownwood.Magic.Controls.TabPage)obj2;
					if (c.Title == (tabPage.Tag as Content).Title)
					{
						return tabStub;
					}
				}
			}
			return null;
		}

		// Token: 0x06000441 RID: 1089 RVA: 0x000132E0 File Offset: 0x000122E0
		public void BringContentIntoView(Content c)
		{
			foreach (object obj in base.Controls)
			{
				TabStub tabStub = (TabStub)obj;
				foreach (object obj2 in tabStub.TabPages)
				{
					Crownwood.Magic.Controls.TabPage tabPage = (Crownwood.Magic.Controls.TabPage)obj2;
					if (c.Title == (tabPage.Tag as Content).Title)
					{
						this.RemoveShowingWindow();
						this.OnPageClicked(tabStub, tabStub.TabPages.IndexOf(tabPage));
						return;
					}
				}
			}
		}

		// Token: 0x06000442 RID: 1090 RVA: 0x000133CC File Offset: 0x000123CC
		public Restore RestoreObjectForContent(Content c)
		{
			StringCollection stringCollection = new StringCollection();
			StringCollection stringCollection2 = new StringCollection();
			StringCollection stringCollection3 = new StringCollection();
			StringCollection stringCollection4 = new StringCollection();
			TabStub tabStub = this.TabStubForContent(c);
			bool flag = false;
			bool flag2 = false;
			int count = base.Controls.Count;
			for (int i = count - 1; i >= 0; i--)
			{
				TabStub tabStub2 = base.Controls[i] as TabStub;
				foreach (object obj in tabStub2.TabPages)
				{
					Crownwood.Magic.Controls.TabPage tabPage = (Crownwood.Magic.Controls.TabPage)obj;
					Content content = tabPage.Tag as Content;
					if (tabStub == tabStub2)
					{
						flag = true;
						if (content.Title == c.Title)
						{
							flag2 = true;
						}
						else if (!flag2)
						{
							stringCollection2.Add(content.Title);
						}
						else
						{
							stringCollection.Add(content.Title);
						}
					}
					else if (!flag)
					{
						stringCollection4.Add(content.Title);
					}
					else
					{
						stringCollection3.Add(content.Title);
					}
				}
			}
			State state = State.DockLeft;
			switch (this.Dock)
			{
			case DockStyle.Top:
				state = State.DockTop;
				break;
			case DockStyle.Bottom:
				state = State.DockBottom;
				break;
			case DockStyle.Left:
				state = State.DockLeft;
				break;
			case DockStyle.Right:
				state = State.DockRight;
				break;
			}
			return new RestoreAutoHideAffinity(null, state, c, stringCollection, stringCollection2, stringCollection3, stringCollection4);
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x00013560 File Offset: 0x00012560
		public void AddContent(Content content, StringCollection next, StringCollection previous, StringCollection nextAll, StringCollection previousAll)
		{
			int index = 0;
			int num = 0;
			TabStub tabStub = null;
			TabStub tabStub2 = null;
			TabStub tabStub3 = null;
			TabStub tabStub4 = null;
			int count = base.Controls.Count;
			for (int i = count - 1; i >= 0; i--)
			{
				TabStub tabStub5 = base.Controls[i] as TabStub;
				foreach (object obj in tabStub5.TabPages)
				{
					Crownwood.Magic.Controls.TabPage tabPage = (Crownwood.Magic.Controls.TabPage)obj;
					Content content2 = tabPage.Tag as Content;
					if (previous.Contains(content2.Title))
					{
						num = tabStub5.TabPages.IndexOf(tabPage);
						tabStub2 = tabStub5;
					}
					if (next.Contains(content2.Title) && tabStub == null)
					{
						index = tabStub5.TabPages.IndexOf(tabPage);
						tabStub = tabStub5;
					}
					if (previousAll.Contains(content2.Title))
					{
						tabStub4 = tabStub5;
					}
					if (nextAll.Contains(content2.Title) && tabStub3 == null)
					{
						tabStub3 = tabStub5;
					}
				}
			}
			if (tabStub2 == null && tabStub == null)
			{
				int index2 = base.Controls.Count;
				if (tabStub4 != null)
				{
					index2 = base.Controls.IndexOf(tabStub4);
				}
				else if (tabStub3 != null)
				{
					index2 = base.Controls.IndexOf(tabStub3) + 1;
				}
				this.AddContentsAsGroup(new ContentCollection
				{
					content
				}, index2);
			}
			else if (tabStub2 != null)
			{
				this.AddContentIntoTabStub(content, tabStub2, num + 1);
			}
			else
			{
				this.AddContentIntoTabStub(content, tabStub, index);
			}
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00013708 File Offset: 0x00012708
		public void AddContentIntoTabStub(Content content, TabStub ts, int index)
		{
			if (this._currentWCT != null && this._currentWCT == ts.WindowContentTabbed)
			{
				this.RemoveDisplayedWindow();
			}
			Crownwood.Magic.Controls.TabPage tabPage = new Crownwood.Magic.Controls.TabPage();
			tabPage.Title = content.Title;
			tabPage.ImageList = content.ImageList;
			tabPage.ImageIndex = content.ImageIndex;
			tabPage.Tag = content;
			ts.TabPages.Insert(index, tabPage);
			content.AutoHidePanel = this;
			content.AutoHidden = true;
			ts.WindowContentTabbed.Contents.Insert(index, content);
			if (!base.Visible)
			{
				base.Show();
			}
			base.Invalidate();
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x000137A3 File Offset: 0x000127A3
		public void AddContentsAsGroup(ContentCollection contents)
		{
			this.AddContentsAsGroup(contents, 0);
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x000137B0 File Offset: 0x000127B0
		public void AddContentsAsGroup(ContentCollection contents, int index)
		{
			TabStub tabStub = new TabStub(this._manager.Style);
			tabStub.Font = this._manager.CaptionFont;
			tabStub.BackColor = this._manager.BackColor;
			tabStub.ForeColor = this._manager.InactiveTextColor;
			tabStub.PageOver += this.OnPageOver;
			tabStub.PageClicked += this.OnPageClicked;
			tabStub.PagesLeave += this.OnPagesLeave;
			foreach (object obj in contents)
			{
				Content content = (Content)obj;
				Crownwood.Magic.Controls.TabPage tabPage = new Crownwood.Magic.Controls.TabPage();
				tabPage.Title = content.Title;
				tabPage.ImageList = content.ImageList;
				tabPage.ImageIndex = content.ImageIndex;
				tabPage.Tag = content;
				tabStub.TabPages.Add(tabPage);
				content.AutoHidePanel = this;
				content.AutoHidden = true;
			}
			State state = State.DockLeft;
			switch (this.Dock)
			{
			case DockStyle.Top:
				state = State.DockTop;
				tabStub.Edging = Edge.Top;
				tabStub.Dock = DockStyle.Left;
				break;
			case DockStyle.Bottom:
				state = State.DockBottom;
				tabStub.Edging = Edge.Bottom;
				tabStub.Dock = DockStyle.Left;
				break;
			case DockStyle.Left:
				state = State.DockLeft;
				tabStub.Edging = Edge.Left;
				tabStub.Dock = DockStyle.Top;
				break;
			case DockStyle.Right:
				state = State.DockRight;
				tabStub.Edging = Edge.Right;
				tabStub.Dock = DockStyle.Top;
				break;
			}
			base.Controls.Add(tabStub);
			base.Controls.SetChildIndex(tabStub, index);
			WindowContentTabbed windowContentTabbed = this._manager.CreateWindowForContent(null, new EventHandler(this.OnPageClose), null, new EventHandler(this.OnPageAutoHide), new ContextHandler(this.OnPageContextMenu)) as WindowContentTabbed;
			foreach (object obj2 in contents)
			{
				Content value = (Content)obj2;
				windowContentTabbed.Contents.Add(value);
			}
			windowContentTabbed.Size = contents[0].AutoHideSize;
			windowContentTabbed.State = state;
			windowContentTabbed.RedockAllowed = false;
			windowContentTabbed.TabControl.HideTabsMode = Crownwood.Magic.Controls.TabControl.HideTabsModes.HideAlways;
			tabStub.WindowContentTabbed = windowContentTabbed;
			if (!base.Visible)
			{
				base.Show();
			}
			base.Invalidate();
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00013A40 File Offset: 0x00012A40
		public void InvertAutoHideWindowContent(WindowContentTabbed wct)
		{
			this.UnAutoHideWindowContent(wct, true);
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x00013A4C File Offset: 0x00012A4C
		protected void RemoveDisplayedWindow()
		{
			if (this._currentPanel != null)
			{
				this.MonitorPanel(false);
				ControlHelper.Remove(this._currentPanel.Controls, this._currentWCT);
				ControlHelper.Remove(this._manager.Container.Controls, this._currentPanel);
			}
			if (this._currentWCT != null)
			{
				this._currentWCT.Width = this._rememberRect.Width;
				this._currentWCT.Height = this._rememberRect.Height;
			}
			if (this._currentPanel != null)
			{
				this._currentPanel.Dispose();
				this._currentPanel = null;
			}
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00013AE8 File Offset: 0x00012AE8
		protected void KillDisplayedWindow(WindowContentTabbed wct)
		{
			this._killing = true;
			this.StopDismissTimer();
			if (wct != null)
			{
				int count = wct.Contents.Count;
				for (int i = 0; i < count; i++)
				{
					wct.Contents.RemoveAt(0);
				}
				this.RemoveDisplayedWindow();
				wct.Dispose();
				if (wct == this._currentWCT)
				{
					this._currentWCT = null;
				}
			}
			this._killing = false;
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x00013B4C File Offset: 0x00012B4C
		protected void UpdateContentSize(int newVector, bool isWidth)
		{
			if (this._currentPanel != null && this._currentWCT != null)
			{
				foreach (object obj in this._currentWCT.Contents)
				{
					Content content = (Content)obj;
					Size autoHideSize = content.AutoHideSize;
					if (isWidth)
					{
						autoHideSize.Width = newVector;
					}
					else
					{
						autoHideSize.Height = newVector;
					}
					content.AutoHideSize = autoHideSize;
				}
			}
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x00013BE4 File Offset: 0x00012BE4
		protected void DefineRectangles()
		{
			this._rememberRect = this._currentWCT.ClientRectangle;
			this._slideRect = this._rememberRect;
			Rectangle rectangle = this._manager.InnerResizeRectangle(this);
			if (rectangle.Width < this._slideRect.Width)
			{
				this._slideRect.Width = rectangle.Width;
			}
			if (rectangle.Height < this._slideRect.Height)
			{
				this._slideRect.Height = rectangle.Height;
			}
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x00013C67 File Offset: 0x00012C67
		protected void SetFocusToWCT()
		{
			if (this._currentPanel != null && !this._currentWCT.ContainsFocus)
			{
				this._currentWCT.Focus();
				this._currentWCT.Refresh();
			}
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x00013C95 File Offset: 0x00012C95
		protected void OnPageClicked(TabStub sender, int pageIndex)
		{
			this._manager.RemoveShowingAutoHideWindowsExcept(this);
			this.OnPageOver(sender, pageIndex);
			this.SetFocusToWCT();
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00013CB4 File Offset: 0x00012CB4
		protected void OnPageOver(TabStub sender, int pageIndex)
		{
			this._manager.RemoveShowingAutoHideWindowsExcept(this);
			this.StopDismissTimer();
			if (this._currentWCT != sender.WindowContentTabbed)
			{
				if (this._currentWCT != null)
				{
					this.RemoveDisplayedWindow();
				}
			}
			else
			{
				if (pageIndex == this._currentWCT.TabControl.SelectedIndex)
				{
					return;
				}
				if (this._currentWCT != null)
				{
					this.RemoveDisplayedWindow();
				}
			}
			Edge borderEdge = Edge.None;
			switch (this.Dock)
			{
			case DockStyle.Top:
				borderEdge = Edge.Bottom;
				break;
			case DockStyle.Bottom:
				borderEdge = Edge.Top;
				break;
			case DockStyle.Left:
				borderEdge = Edge.Right;
				break;
			case DockStyle.Right:
				borderEdge = Edge.Left;
				break;
			}
			this._currentPanel = new AutoHidePanel.AutoHostPanel(this._manager, this, borderEdge);
			this._currentPanel.Hide();
			this._currentWCT = sender.WindowContentTabbed;
			this._currentWCT.TabControl.SelectedIndex = pageIndex;
			this._currentPanel.Controls.Add(this._currentWCT);
			this._manager.Container.Controls.Add(this._currentPanel);
			this._manager.Container.Controls.SetChildIndex(this._currentPanel, 0);
			this.DefineRectangles();
			this._currentWCT.Width = this._slideRect.Width;
			this._currentWCT.Height = this._slideRect.Height;
			Size size = this._currentPanel.ResizeBarSize();
			switch (this.Dock)
			{
			case DockStyle.Top:
				this._currentPanel.Size = new Size(base.Width, 0);
				this._currentPanel.Location = new Point(base.Left, base.Bottom);
				this._currentWCT.Width = base.Width;
				break;
			case DockStyle.Bottom:
				this._currentPanel.Size = new Size(base.Width, 0);
				this._currentPanel.Location = new Point(base.Left, base.Top);
				this._currentWCT.Width = base.Width;
				break;
			case DockStyle.Left:
				this._currentPanel.Size = new Size(0, base.Height);
				this._currentPanel.Location = new Point(base.Right, base.Top);
				this._currentWCT.Height = base.Height;
				break;
			case DockStyle.Right:
				this._currentPanel.Size = new Size(0, base.Height);
				this._currentPanel.Location = new Point(base.Left, base.Top);
				this._currentWCT.Height = base.Height;
				break;
			}
			this._currentPanel.Show();
			this.MonitorPanel(true);
			this._slideOut = true;
			this.StartSlideTimer();
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x00013F73 File Offset: 0x00012F73
		protected void OnPagesLeave(TabStub sender)
		{
			if (this._currentPanel != null && this._currentWCT != null && !this._currentPanel.ContainsFocus)
			{
				this.StartDismissTimer();
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00013F98 File Offset: 0x00012F98
		public void RemoveContent(Content c)
		{
			TabStub tabStub = null;
			Crownwood.Magic.Controls.TabPage tabPage = null;
			foreach (object obj in base.Controls)
			{
				TabStub tabStub2 = (TabStub)obj;
				foreach (object obj2 in tabStub2.TabPages)
				{
					Crownwood.Magic.Controls.TabPage tabPage2 = (Crownwood.Magic.Controls.TabPage)obj2;
					Content content = tabPage2.Tag as Content;
					if (content == c)
					{
						tabStub = tabStub2;
						tabPage = tabPage2;
						break;
					}
				}
			}
			if (tabStub != null && tabPage != null)
			{
				if (tabStub.TabPages.Count == 1)
				{
					int count = tabStub.WindowContentTabbed.Contents.Count;
					for (int i = 0; i < count; i++)
					{
						tabStub.WindowContentTabbed.Contents.RemoveAt(0);
					}
					if (tabStub.WindowContentTabbed == this._currentWCT)
					{
						this.KillDisplayedWindow(this._currentWCT);
					}
					ControlHelper.Remove(tabStub.Controls, tabStub.WindowContentTabbed);
					ControlHelper.Remove(base.Controls, tabStub);
					tabStub.Dispose();
				}
				else
				{
					if (tabStub.WindowContentTabbed == this._currentWCT)
					{
						bool flag = false;
						foreach (object obj3 in this._currentWCT.Contents)
						{
							Content content2 = (Content)obj3;
							if (content2 == c)
							{
								flag = true;
								break;
							}
						}
						if (flag)
						{
							int index = this._currentWCT.Contents.IndexOf(c);
							tabStub.TabPages.RemoveAt(index);
							this._currentWCT.Contents.RemoveAt(index);
						}
					}
					tabStub.TabPages.Remove(tabPage);
				}
				c.AutoHidePanel = null;
			}
			if (base.Controls.Count == 0)
			{
				base.Hide();
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x000141D4 File Offset: 0x000131D4
		protected void OnPageClose(object sender, EventArgs e)
		{
			foreach (object obj in base.Controls)
			{
				TabStub tabStub = (TabStub)obj;
				if (tabStub.WindowContentTabbed == this._currentWCT)
				{
					ContentCollection contentCollection = new ContentCollection();
					Content c = this._currentWCT.Contents[tabStub.SelectedIndex];
					if (!this._manager.OnContentHiding(c))
					{
						if (tabStub.TabPages.Count == 1)
						{
							foreach (object obj2 in this._currentWCT.Contents)
							{
								Content value = (Content)obj2;
								contentCollection.Add(value);
							}
							this.KillDisplayedWindow(this._currentWCT);
							ControlHelper.Remove(tabStub.Controls, tabStub.WindowContentTabbed);
							ControlHelper.Remove(base.Controls, tabStub);
							tabStub.Dispose();
						}
						else
						{
							int selectedIndex = tabStub.SelectedIndex;
							contentCollection.Add(this._currentWCT.Contents[selectedIndex]);
							tabStub.TabPages.RemoveAt(selectedIndex);
							this._currentWCT.Contents.RemoveAt(selectedIndex);
						}
						foreach (object obj3 in contentCollection)
						{
							Content content = (Content)obj3;
							content.RecordAutoHideRestore();
							content.AutoHidden = false;
							content.AutoHidePanel = null;
						}
					}
					this._manager.OnContentHidden(c);
					break;
				}
			}
			if (base.Controls.Count == 0)
			{
				base.Hide();
			}
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x000143E8 File Offset: 0x000133E8
		protected void OnPageAutoHide(object sender, EventArgs e)
		{
			this.UnAutoHideWindowContent(this._currentWCT, false);
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x000143F8 File Offset: 0x000133F8
		protected void UnAutoHideWindowContent(WindowContentTabbed wct, bool forceKill)
		{
			this._manager.SurpressVisibleEvents++;
			foreach (object obj in base.Controls)
			{
				TabStub tabStub = (TabStub)obj;
				if (tabStub.WindowContentTabbed == wct)
				{
					int count = tabStub.TabPages.Count;
					for (int i = count - 1; i >= 0; i--)
					{
						Content content = tabStub.TabPages[i].Tag as Content;
						content.RecordAutoHideRestore();
					}
					if (forceKill)
					{
						this.KillDisplayedWindow(wct);
					}
					else
					{
						this.KillDisplayedWindow(this._currentWCT);
					}
					ControlHelper.Remove(base.Controls, tabStub);
					for (int j = count - 1; j >= 0; j--)
					{
						Content content2 = tabStub.TabPages[j].Tag as Content;
						content2.AutoHidden = false;
						content2.AutoHidePanel = null;
						this._manager.ShowContent(content2);
					}
					break;
				}
			}
			if (base.Controls.Count == 0)
			{
				base.Hide();
			}
			this._manager.SurpressVisibleEvents--;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x00014550 File Offset: 0x00013550
		protected void OnPageContextMenu(Point screenPos)
		{
			this._manager.OnShowContextMenu(screenPos);
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00014560 File Offset: 0x00013560
		protected void OnSlideTick(object sender, EventArgs e)
		{
			if (this._slideRunning)
			{
				if (base.IsDisposed || this._currentPanel.IsDisposed || this._currentWCT.IsDisposed)
				{
					this.StopSlideTimer();
				}
				else
				{
					Rectangle rectangle = new Rectangle(this._currentPanel.Left, this._currentPanel.Top, this._currentPanel.Width, this._currentPanel.Height);
					Size size = this._currentPanel.ResizeBarSize();
					bool flag = this._slideStep + 1 >= AutoHidePanel._slideSteps;
					if (this._slideOut)
					{
						switch (this.Dock)
						{
						case DockStyle.Top:
							if (flag)
							{
								rectangle.Height = this._slideRect.Height + size.Height;
							}
							else
							{
								rectangle.Height = (this._slideRect.Height + size.Height) / AutoHidePanel._slideSteps * (this._slideStep + 1);
							}
							this._currentWCT.Location = new Point(0, rectangle.Height - this._currentWCT.Height - size.Height);
							break;
						case DockStyle.Bottom:
						{
							int bottom = this._currentPanel.Bottom;
							if (flag)
							{
								rectangle.Height = this._slideRect.Height + size.Height;
							}
							else
							{
								rectangle.Height = (this._slideRect.Height + size.Height) / AutoHidePanel._slideSteps * (this._slideStep + 1);
							}
							rectangle.Y -= rectangle.Bottom - bottom;
							this._currentWCT.Location = new Point(0, size.Height);
							break;
						}
						case DockStyle.Left:
							if (flag)
							{
								rectangle.Width = this._slideRect.Width + size.Width;
							}
							else
							{
								rectangle.Width = (this._slideRect.Width + size.Width) / AutoHidePanel._slideSteps * (this._slideStep + 1);
							}
							this._currentWCT.Location = new Point(rectangle.Width - this._currentWCT.Width - size.Width, 0);
							break;
						case DockStyle.Right:
						{
							int right = this._currentPanel.Right;
							if (flag)
							{
								rectangle.Width = this._slideRect.Width + size.Width;
							}
							else
							{
								rectangle.Width = (this._slideRect.Width + size.Width) / AutoHidePanel._slideSteps * (this._slideStep + 1);
							}
							rectangle.X -= rectangle.Right - right;
							this._currentWCT.Location = new Point(size.Width, 0);
							break;
						}
						}
						User32.MoveWindow(this._currentPanel.Handle, rectangle.Left, rectangle.Top, rectangle.Width, rectangle.Height, true);
						if (flag)
						{
							this.StopSlideTimer();
							if (this.Dock == DockStyle.Top)
							{
								this._currentPanel.Refresh();
							}
						}
					}
					else
					{
						int num = AutoHidePanel._slideSteps - this._slideStep;
						switch (this.Dock)
						{
						case DockStyle.Top:
							if (flag)
							{
								rectangle.Height = 0;
							}
							else
							{
								rectangle.Height = (this._slideRect.Height + size.Height) / AutoHidePanel._slideSteps * num;
							}
							break;
						case DockStyle.Bottom:
						{
							int bottom2 = this._currentPanel.Bottom;
							if (flag)
							{
								rectangle.Height = 0;
							}
							else
							{
								rectangle.Height = (this._slideRect.Height + size.Height) / AutoHidePanel._slideSteps * num;
							}
							rectangle.Y += bottom2 - rectangle.Bottom;
							break;
						}
						case DockStyle.Left:
							if (flag)
							{
								rectangle.Width = 0;
							}
							else
							{
								rectangle.Width = (this._slideRect.Width + size.Width) / AutoHidePanel._slideSteps * num;
							}
							break;
						case DockStyle.Right:
						{
							int right2 = this._currentPanel.Right;
							if (flag)
							{
								rectangle.Width = 0;
							}
							else
							{
								rectangle.Width = (this._slideRect.Width + size.Width) / AutoHidePanel._slideSteps * num;
							}
							rectangle.X += right2 - rectangle.Right;
							break;
						}
						}
						User32.MoveWindow(this._currentPanel.Handle, rectangle.Left, rectangle.Top, rectangle.Width, rectangle.Height, true);
						if (flag)
						{
							this.StopSlideTimer();
							this.RemoveDisplayedWindow();
							this._currentWCT = null;
						}
					}
					this._slideStep++;
				}
			}
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x00014A18 File Offset: 0x00013A18
		protected void OnDismissTick(object sender, EventArgs e)
		{
			if (base.IsDisposed || this._currentPanel == null || this._currentPanel.IsDisposed)
			{
				this.StopDismissTimer();
			}
			else
			{
				if (!this._ignoreDismiss && this._currentPanel != null)
				{
					this._slideOut = false;
					this.StartSlideTimer();
				}
				this.StopDismissTimer();
			}
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x00014A6D File Offset: 0x00013A6D
		protected void OnContainerResized(object sender, EventArgs e)
		{
			this.RemoveShowingWindow();
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00014A78 File Offset: 0x00013A78
		public void RemoveShowingWindow()
		{
			this._ignoreDismiss = false;
			if (this._currentWCT != null)
			{
				IntPtr focus = User32.GetFocus();
				this.StopDismissTimer();
				this.StopSlideTimer();
				this.RemoveDisplayedWindow();
				this._currentWCT = null;
				User32.SetFocus(focus);
			}
			base.Invalidate();
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00014AC0 File Offset: 0x00013AC0
		protected void OnPanelEnter(object sender, EventArgs e)
		{
			this._ignoreDismiss = true;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00014ACC File Offset: 0x00013ACC
		protected void OnPanelLeave(object sender, EventArgs e)
		{
			this._ignoreDismiss = false;
			if (!this._killing && this._currentWCT != null && !this._currentWCT.ContainsFocus)
			{
				IntPtr focus = User32.GetFocus();
				this.StopDismissTimer();
				this.StopSlideTimer();
				this.RemoveDisplayedWindow();
				this._currentWCT = null;
				User32.SetFocus(focus);
			}
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x00014B23 File Offset: 0x00013B23
		protected void MonitorPanel(bool add)
		{
			this.MonitorControl(this._currentPanel, add);
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00014B34 File Offset: 0x00013B34
		protected void MonitorControl(Control c, bool add)
		{
			if (add)
			{
				c.GotFocus += this.OnPanelEnter;
				c.LostFocus += this.OnPanelLeave;
			}
			else
			{
				c.GotFocus -= this.OnPanelEnter;
				c.LostFocus -= this.OnPanelLeave;
			}
			foreach (object obj in c.Controls)
			{
				Control c2 = (Control)obj;
				this.MonitorControl(c2, add);
			}
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00014BE8 File Offset: 0x00013BE8
		protected override void OnPaintBackground(PaintEventArgs e)
		{
			Color color = base.BackColor;
			if (this._manager.Style == VisualStyle.IDE)
			{
				if (this._defaultColor)
				{
					color = ColorHelper.TabBackgroundFromBaseColor(SystemColors.Control);
				}
				else
				{
					color = ColorHelper.TabBackgroundFromBaseColor(color);
				}
			}
			else if (this._defaultColor)
			{
				color = SystemColors.Control;
			}
			using (SolidBrush solidBrush = new SolidBrush(color))
			{
				e.Graphics.FillRectangle(solidBrush, base.ClientRectangle);
			}
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00014C78 File Offset: 0x00013C78
		public bool PreFilterMessage(ref Message msg)
		{
			Form form = base.FindForm();
			if (form != null && form == Form.ActiveForm && form.ContainsFocus && this._currentPanel != null && !this._currentPanel.IsDisposed)
			{
				int msg2 = msg.Msg;
				if (msg2 == 512)
				{
					POINT point;
					point.x = ((int)msg.LParam & 65535);
					point.y = (int)((uint)((int)msg.LParam & -65536) >> 16);
					User32.ClientToScreen(msg.HWnd, ref point);
					Rectangle rectangle = this._currentPanel.RectangleToScreen(this._currentPanel.ClientRectangle);
					Rectangle rectangle2 = base.RectangleToScreen(base.ClientRectangle);
					if (this._dismissRunning)
					{
						if (rectangle.Contains(new Point(point.x, point.y)))
						{
							this.StopDismissTimer();
						}
					}
					else if (!rectangle.Contains(new Point(point.x, point.y)) && !rectangle2.Contains(new Point(point.x, point.y)))
					{
						this.OnPagesLeave(null);
					}
				}
			}
			return false;
		}

		// Token: 0x04000184 RID: 388
		protected static int _num = 0;

		// Token: 0x04000185 RID: 389
		protected static int _slideSteps = 4;

		// Token: 0x04000186 RID: 390
		protected static int _slideInterval = 15;

		// Token: 0x04000187 RID: 391
		protected static int _dismissInterval = 1000;

		// Token: 0x04000188 RID: 392
		protected int _number;

		// Token: 0x04000189 RID: 393
		protected bool _killing;

		// Token: 0x0400018A RID: 394
		protected bool _defaultColor;

		// Token: 0x0400018B RID: 395
		protected bool _dismissRunning;

		// Token: 0x0400018C RID: 396
		protected bool _slideRunning;

		// Token: 0x0400018D RID: 397
		protected bool _ignoreDismiss;

		// Token: 0x0400018E RID: 398
		protected bool _slideOut;

		// Token: 0x0400018F RID: 399
		protected int _slideStep;

		// Token: 0x04000190 RID: 400
		protected Timer _slideTimer;

		// Token: 0x04000191 RID: 401
		protected Timer _dismissTimer;

		// Token: 0x04000192 RID: 402
		protected Rectangle _slideRect;

		// Token: 0x04000193 RID: 403
		protected Rectangle _rememberRect;

		// Token: 0x04000194 RID: 404
		protected DockingManager _manager;

		// Token: 0x04000195 RID: 405
		protected AutoHidePanel.AutoHostPanel _currentPanel;

		// Token: 0x04000196 RID: 406
		protected WindowContentTabbed _currentWCT;

		// Token: 0x0200004A RID: 74
		[ToolboxItem(false)]
		protected class AutoHostPanel : Panel, IResizeSource
		{
			// Token: 0x06000460 RID: 1120 RVA: 0x00014DD4 File Offset: 0x00013DD4
			public AutoHostPanel(DockingManager manager, AutoHidePanel autoHidePanel, Edge borderEdge)
			{
				this._manager = manager;
				this._autoHidePanel = autoHidePanel;
				this._borderEdge = borderEdge;
				Direction direction;
				if (borderEdge == Edge.Left || borderEdge == Edge.Right)
				{
					direction = Direction.Horizontal;
				}
				else
				{
					direction = Direction.Vertical;
				}
				this._resizeAutoBar = new ResizeAutoBar(direction, this);
				base.Controls.Add(this._resizeAutoBar);
				switch (this._borderEdge)
				{
				case Edge.Top:
					this._resizeAutoBar.Dock = DockStyle.Top;
					break;
				case Edge.Left:
					this._resizeAutoBar.Dock = DockStyle.Left;
					break;
				case Edge.Bottom:
					this._resizeAutoBar.Dock = DockStyle.Bottom;
					break;
				case Edge.Right:
					this._resizeAutoBar.Dock = DockStyle.Right;
					break;
				}
			}

			// Token: 0x06000461 RID: 1121 RVA: 0x00014E80 File Offset: 0x00013E80
			public Size ResizeBarSize()
			{
				return this._resizeAutoBar.Size;
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x06000462 RID: 1122 RVA: 0x00014E9C File Offset: 0x00013E9C
			public int MinimumWidth
			{
				get
				{
					return this._resizeAutoBar.Width * 5;
				}
			}

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x06000463 RID: 1123 RVA: 0x00014EBC File Offset: 0x00013EBC
			public int MinimumHeight
			{
				get
				{
					return this._resizeAutoBar.Height * 6;
				}
			}

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x06000464 RID: 1124 RVA: 0x00014EDC File Offset: 0x00013EDC
			public Color ResizeBarColor
			{
				get
				{
					return this._manager.ResizeBarColor;
				}
			}

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x06000465 RID: 1125 RVA: 0x00014EF8 File Offset: 0x00013EF8
			public int ResizeBarVector
			{
				get
				{
					return this._manager.ResizeBarVector;
				}
			}

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x06000466 RID: 1126 RVA: 0x00014F14 File Offset: 0x00013F14
			public VisualStyle Style
			{
				get
				{
					return this._manager.Style;
				}
			}

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x06000467 RID: 1127 RVA: 0x00014F30 File Offset: 0x00013F30
			public Color BackgroundColor
			{
				get
				{
					return this._manager.BackColor;
				}
			}

			// Token: 0x06000468 RID: 1128 RVA: 0x00014F4C File Offset: 0x00013F4C
			public bool CanResize(ResizeBar bar)
			{
				return true;
			}

			// Token: 0x06000469 RID: 1129 RVA: 0x00014F60 File Offset: 0x00013F60
			public bool StartResizeOperation(ResizeBar bar, ref Rectangle screenBoundary)
			{
				this._autoHidePanel.SetFocusToWCT();
				screenBoundary = base.Parent.RectangleToScreen(this._manager.InnerResizeRectangle(this));
				Rectangle rectangle = base.RectangleToScreen(base.ClientRectangle);
				int minimumHeight = this.MinimumHeight;
				int minimumWidth = this.MinimumWidth;
				switch (this._borderEdge)
				{
				case Edge.Top:
				{
					int num = rectangle.Bottom - screenBoundary.Bottom - minimumHeight;
					screenBoundary.Height += num;
					int height = this._manager.InnerMinimum.Height;
					screenBoundary.Y += height;
					screenBoundary.Height -= height;
					break;
				}
				case Edge.Left:
				{
					int num2 = rectangle.Right - screenBoundary.Right - minimumWidth;
					screenBoundary.Width += num2;
					int width = this._manager.InnerMinimum.Width;
					screenBoundary.X += width;
					screenBoundary.Width -= width;
					break;
				}
				case Edge.Bottom:
				{
					int num3 = rectangle.Top - screenBoundary.Top + minimumHeight;
					screenBoundary.Y += num3;
					screenBoundary.Height -= num3;
					int height2 = this._manager.InnerMinimum.Height;
					screenBoundary.Height -= height2;
					break;
				}
				case Edge.Right:
				{
					int num4 = rectangle.Left - screenBoundary.Left + minimumWidth;
					screenBoundary.X += num4;
					screenBoundary.Width -= num4;
					int width2 = this._manager.InnerMinimum.Width;
					screenBoundary.Width -= width2;
					break;
				}
				}
				return true;
			}

			// Token: 0x0600046A RID: 1130 RVA: 0x0001513C File Offset: 0x0001413C
			public void EndResizeOperation(ResizeBar bar, int delta)
			{
				switch (this._borderEdge)
				{
				case Edge.Top:
					base.Controls[1].Height -= delta;
					base.Height -= delta;
					base.Top += delta;
					this._autoHidePanel.UpdateContentSize(base.Controls[1].Height, false);
					break;
				case Edge.Left:
					base.Controls[1].Width -= delta;
					base.Width -= delta;
					base.Left += delta;
					this._autoHidePanel.UpdateContentSize(base.Controls[1].Width, true);
					break;
				case Edge.Bottom:
					base.Controls[1].Height += delta;
					base.Height += delta;
					this._autoHidePanel.UpdateContentSize(base.Controls[1].Height, false);
					break;
				case Edge.Right:
					base.Controls[1].Width += delta;
					base.Width += delta;
					this._autoHidePanel.UpdateContentSize(base.Controls[1].Width, true);
					break;
				}
				this._autoHidePanel.DefineRectangles();
			}

			// Token: 0x0600046B RID: 1131 RVA: 0x000152B0 File Offset: 0x000142B0
			public void PropogateNameValue(PropogateName name, object value)
			{
				if (name == PropogateName.BackColor)
				{
					this.BackColor = (Color)value;
					base.Invalidate();
				}
				this._resizeAutoBar.PropogateNameValue(name, value);
			}

			// Token: 0x0600046C RID: 1132 RVA: 0x000152EB File Offset: 0x000142EB
			protected override void OnPaintBackground(PaintEventArgs e)
			{
			}

			// Token: 0x0600046D RID: 1133 RVA: 0x000152EE File Offset: 0x000142EE
			protected override void OnPaint(PaintEventArgs e)
			{
			}

			// Token: 0x04000197 RID: 407
			protected Edge _borderEdge;

			// Token: 0x04000198 RID: 408
			protected ResizeAutoBar _resizeAutoBar;

			// Token: 0x04000199 RID: 409
			protected AutoHidePanel _autoHidePanel;

			// Token: 0x0400019A RID: 410
			protected DockingManager _manager;
		}
	}
}
