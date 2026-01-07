using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Common;
using Crownwood.Magic.Controls;

namespace Crownwood.Magic.Docking
{
	// Token: 0x0200007D RID: 125
	[ToolboxItem(false)]
	public class ZoneSequence : Zone, IHotZoneSource, IZoneMaximizeWindow, IResizeSource
	{
		// Token: 0x1400003F RID: 63
		// (add) Token: 0x060006C6 RID: 1734 RVA: 0x00021954 File Offset: 0x00020954
		// (remove) Token: 0x060006C7 RID: 1735 RVA: 0x0002196D File Offset: 0x0002096D
		public event EventHandler RefreshMaximize;

		// Token: 0x060006C8 RID: 1736 RVA: 0x00021986 File Offset: 0x00020986
		public ZoneSequence(DockingManager manager) : base(manager)
		{
			this.InternalConstruct(VisualStyle.IDE, Direction.Vertical, true);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00021998 File Offset: 0x00020998
		public ZoneSequence(DockingManager manager, State state, VisualStyle style, Direction direction, bool zoneMinMax) : base(manager, state)
		{
			this.InternalConstruct(style, direction, zoneMinMax);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x000219B0 File Offset: 0x000209B0
		protected void InternalConstruct(VisualStyle style, Direction direction, bool zoneMinMax)
		{
			this._style = style;
			this._direction = direction;
			this._maximizedWindow = null;
			this._suppressReposition = false;
			this._zoneMinMax = zoneMinMax;
			this._resizeBar = new ResizeBar(this._direction, this);
			base.Controls.Add(this._resizeBar);
			base.Size = new Size(0, 0);
			this.BackColor = SystemColors.Control;
			this.ForeColor = SystemColors.ControlText;
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x00021A28 File Offset: 0x00020A28
		public override int MinimumWidth
		{
			get
			{
				return this._resizeBar.Width * 5;
			}
		}

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x00021A48 File Offset: 0x00020A48
		public override int MinimumHeight
		{
			get
			{
				return this._resizeBar.Height * 6;
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x00021A68 File Offset: 0x00020A68
		// (set) Token: 0x060006CE RID: 1742 RVA: 0x00021A7F File Offset: 0x00020A7F
		public override DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				base.Dock = value;
				this.RepositionControls();
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x00021A90 File Offset: 0x00020A90
		// (set) Token: 0x060006D0 RID: 1744 RVA: 0x00021AA7 File Offset: 0x00020AA7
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
				}
			}
		}

		// Token: 0x17000139 RID: 313
		// (set) Token: 0x060006D1 RID: 1745 RVA: 0x00021ABC File Offset: 0x00020ABC
		public override State State
		{
			set
			{
				base.State = value;
				foreach (object obj in this._windows)
				{
					Window window = (Window)obj;
					window.State = value;
				}
				this.RepositionControls();
			}
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x00021B30 File Offset: 0x00020B30
		public void SuppressReposition()
		{
			this._suppressReposition = true;
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x00021B3C File Offset: 0x00020B3C
		public bool IsMaximizeAvailable()
		{
			return this._windows.Count > 1 && this._zoneMinMax;
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00021B64 File Offset: 0x00020B64
		public bool IsWindowMaximized(Window w)
		{
			return w == this._maximizedWindow;
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x00021B7E File Offset: 0x00020B7E
		public void MaximizeWindow(Window w)
		{
			this._maximizedWindow = w;
			this.OnRefreshMaximize(EventArgs.Empty);
			this.RepositionControls();
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x00021B98 File Offset: 0x00020B98
		public void RestoreWindow()
		{
			this._maximizedWindow = null;
			this.OnRefreshMaximize(EventArgs.Empty);
			this.RepositionControls();
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x00021BB2 File Offset: 0x00020BB2
		public virtual void OnRefreshMaximize(EventArgs e)
		{
			if (this.RefreshMaximize != null)
			{
				this.RefreshMaximize(this, e);
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060006D8 RID: 1752 RVA: 0x00021BCC File Offset: 0x00020BCC
		public Color ResizeBarColor
		{
			get
			{
				return this._manager.ResizeBarColor;
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060006D9 RID: 1753 RVA: 0x00021BE8 File Offset: 0x00020BE8
		public int ResizeBarVector
		{
			get
			{
				return this._manager.ResizeBarVector;
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060006DA RID: 1754 RVA: 0x00021C04 File Offset: 0x00020C04
		public VisualStyle Style
		{
			get
			{
				return this._manager.Style;
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x00021C20 File Offset: 0x00020C20
		public Color BackgroundColor
		{
			get
			{
				return this._manager.BackColor;
			}
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x00021C3C File Offset: 0x00020C3C
		public bool CanResize(ResizeBar bar)
		{
			if (bar != this._resizeBar)
			{
				int num = base.Controls.IndexOf(bar);
				Window window = base.Controls[num - 1] as Window;
				Window window2 = this._windows[this._windows.IndexOf(window) + 1];
				if (window.ZoneArea <= 0m && window2.ZoneArea <= 0m)
				{
					return false;
				}
				if (this._maximizedWindow != null && this._maximizedWindow != window && this._maximizedWindow != window2)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x00021CE0 File Offset: 0x00020CE0
		public bool StartResizeOperation(ResizeBar bar, ref Rectangle screenBoundary)
		{
			if (bar == this._resizeBar)
			{
				screenBoundary = base.Parent.RectangleToScreen(this._manager.InnerResizeRectangle(this));
				Rectangle rectangle = base.RectangleToScreen(base.ClientRectangle);
				int minimumHeight = this.MinimumHeight;
				int minimumWidth = this.MinimumWidth;
				switch (this._state)
				{
				case State.DockTop:
				{
					int num = rectangle.Top - screenBoundary.Top + minimumHeight;
					screenBoundary.Y += num;
					screenBoundary.Height -= num;
					int height = this._manager.InnerMinimum.Height;
					screenBoundary.Height -= height;
					break;
				}
				case State.DockBottom:
				{
					int num2 = rectangle.Bottom - screenBoundary.Bottom - minimumHeight;
					screenBoundary.Height += num2;
					int height2 = this._manager.InnerMinimum.Height;
					screenBoundary.Y += height2;
					screenBoundary.Height -= height2;
					break;
				}
				case State.DockLeft:
				{
					int num3 = rectangle.Left - screenBoundary.Left + minimumWidth;
					screenBoundary.X += num3;
					screenBoundary.Width -= num3;
					int width = this._manager.InnerMinimum.Width;
					screenBoundary.Width -= width;
					break;
				}
				case State.DockRight:
				{
					int num4 = rectangle.Right - screenBoundary.Right - minimumWidth;
					screenBoundary.Width += num4;
					int width2 = this._manager.InnerMinimum.Width;
					screenBoundary.X += width2;
					screenBoundary.Width -= width2;
					break;
				}
				}
			}
			else
			{
				int num5 = base.Controls.IndexOf(bar);
				screenBoundary = base.RectangleToScreen(base.ClientRectangle);
				Window window = base.Controls[num5 - 1] as Window;
				Window window2 = this._windows[this._windows.IndexOf(window) + 1];
				Rectangle rectangle2 = window.RectangleToScreen(window.ClientRectangle);
				Rectangle rectangle3 = window2.RectangleToScreen(window2.ClientRectangle);
				if (this._direction == Direction.Vertical)
				{
					screenBoundary.Y = rectangle2.Y + window.MinimalSize.Height;
					screenBoundary.Height -= screenBoundary.Bottom - rectangle3.Bottom;
					screenBoundary.Height -= window2.MinimalSize.Height;
				}
				else
				{
					screenBoundary.X = rectangle2.X + window.MinimalSize.Width;
					screenBoundary.Width -= screenBoundary.Right - rectangle3.Right;
					screenBoundary.Width -= window2.MinimalSize.Width;
				}
			}
			return true;
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x00021FEC File Offset: 0x00020FEC
		public void EndResizeOperation(ResizeBar bar, int delta)
		{
			if (bar == this._resizeBar)
			{
				switch (this.Dock)
				{
				case DockStyle.Top:
					base.Height += delta;
					break;
				case DockStyle.Bottom:
					base.Height -= delta;
					break;
				case DockStyle.Left:
					base.Width += delta;
					break;
				case DockStyle.Right:
					base.Width -= delta;
					break;
				}
			}
			else
			{
				int num = base.Controls.IndexOf(bar);
				Window w = base.Controls[num - 1] as Window;
				this.ModifyWindowSpace(w, delta);
			}
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00022090 File Offset: 0x00021090
		public override Restore RecordRestore(Window w, object child, Restore childRestore)
		{
			Content content = child as Content;
			Restore result;
			if (content != null)
			{
				StringCollection best;
				StringCollection next;
				StringCollection previous;
				this.GetWindowContentFriends(w, out best, out next, out previous);
				Restore child2 = new RestoreZoneAffinity(childRestore, content, best, next, previous);
				if (this._state == State.Floating)
				{
					result = new RestoreContentFloatingAffinity(child2, this._state, content, best, ZoneHelper.ContentNames(this));
				}
				else
				{
					StringCollection best2;
					StringCollection next2;
					StringCollection previous2;
					StringCollection nextAll;
					StringCollection previousAll;
					this.GetZoneContentFriends(content, out best2, out next2, out previous2, out nextAll, out previousAll);
					result = new RestoreContentDockingAffinity(child2, this._state, content, best2, next2, previous2, nextAll, previousAll);
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00022118 File Offset: 0x00021118
		public override void PropogateNameValue(PropogateName name, object value)
		{
			base.PropogateNameValue(name, value);
			base.SuspendLayout();
			if (name == PropogateName.ZoneMinMax && this._zoneMinMax != (bool)value)
			{
				this._zoneMinMax = (bool)value;
				if (!this._zoneMinMax)
				{
					this._maximizedWindow = null;
				}
				this.OnRefreshMaximize(EventArgs.Empty);
			}
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				ResizeBar resizeBar = control as ResizeBar;
				if (resizeBar != null)
				{
					resizeBar.PropogateNameValue(name, value);
				}
			}
			this.RepositionControls();
			base.ResumeLayout();
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x000221DC File Offset: 0x000211DC
		protected void GetZoneContentFriends(Content c, out StringCollection zoneBest, out StringCollection zoneNext, out StringCollection zonePrevious, out StringCollection zoneNextAll, out StringCollection zonePreviousAll)
		{
			zoneBest = ZoneHelper.ContentNamesInPriority(this, c);
			zoneNext = new StringCollection();
			zonePrevious = new StringCollection();
			zoneNextAll = new StringCollection();
			zonePreviousAll = new StringCollection();
			bool flag = true;
			foreach (object obj in this._manager.Container.Controls)
			{
				Control control = (Control)obj;
				Zone zone = control as Zone;
				if (zone != null)
				{
					if (zone == this)
					{
						flag = false;
					}
					else
					{
						ContentCollection contentCollection = ZoneHelper.Contents(zone);
						foreach (object obj2 in contentCollection)
						{
							Content content = (Content)obj2;
							if (flag)
							{
								if (zone.State == this.State)
								{
									zonePrevious.Add(content.Title);
								}
								zonePreviousAll.Add(content.Title);
							}
							else
							{
								if (zone.State == this.State)
								{
									zoneNext.Add(content.Title);
								}
								zoneNextAll.Add(content.Title);
							}
						}
						contentCollection.Clear();
					}
				}
			}
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x00022350 File Offset: 0x00021350
		protected void GetWindowContentFriends(Window match, out StringCollection best, out StringCollection next, out StringCollection previous)
		{
			best = new StringCollection();
			next = new StringCollection();
			previous = new StringCollection();
			bool flag = true;
			foreach (object obj in this._windows)
			{
				Window window = (Window)obj;
				WindowContent windowContent = window as WindowContent;
				if (window == match)
				{
					if (windowContent != null)
					{
						foreach (object obj2 in windowContent.Contents)
						{
							Content content = (Content)obj2;
							best.Add(content.Title);
						}
					}
					flag = false;
				}
				else if (windowContent != null)
				{
					foreach (object obj3 in windowContent.Contents)
					{
						Content content2 = (Content)obj3;
						if (flag)
						{
							previous.Add(content2.Title);
						}
						else
						{
							next.Add(content2.Title);
						}
					}
				}
			}
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x000224C4 File Offset: 0x000214C4
		public void AddHotZones(Redocker redock, HotZoneCollection collection)
		{
			RedockerContent redockerContent = redock as RedockerContent;
			foreach (object obj in this._windows)
			{
				Window window = (Window)obj;
				IHotZoneSource hotZoneSource = window as IHotZoneSource;
				if (hotZoneSource != null)
				{
					hotZoneSource.AddHotZones(redock, collection);
				}
			}
			bool flag = false;
			WindowContent windowContent = redockerContent.WindowContent;
			if (this._windows.Count == 1)
			{
				if (windowContent != null && windowContent == this._windows[0] && (redockerContent.Content == null || windowContent.Contents.Count == 1))
				{
					return;
				}
			}
			else if (this._windows.Contains(windowContent) && (redockerContent.Content == null || windowContent.Contents.Count == 1))
			{
				flag = true;
			}
			Rectangle rectangle = base.RectangleToScreen(base.ClientRectangle);
			int num;
			if (this._direction == Direction.Vertical)
			{
				num = rectangle.Height / (this._windows.Count + 1);
			}
			else
			{
				num = rectangle.Width / (this._windows.Count + 1);
			}
			this.AddHotZoneWithIndex(collection, rectangle, num, 0);
			int num2 = 0;
			int count = this._windows.Count;
			for (int i = 1; i < count; i++)
			{
				WindowContent windowContent2 = this._windows[i] as WindowContent;
				if (flag && windowContent2 == windowContent)
				{
					num2--;
				}
				this.AddHotZoneWithIndex(collection, windowContent2.RectangleToScreen(windowContent2.ClientRectangle), num, i + num2);
			}
			if (this._windows.Count > 0)
			{
				Rectangle hotArea = rectangle;
				Rectangle newSize = rectangle;
				if (this._direction == Direction.Vertical)
				{
					hotArea.Y = hotArea.Bottom - 5;
					hotArea.Height = 5;
					newSize.Y = newSize.Bottom - num;
					newSize.Height = num;
				}
				else
				{
					hotArea.X = hotArea.Right - 5;
					hotArea.Width = 5;
					newSize.X = newSize.Right - num;
					newSize.Width = num;
				}
				collection.Add(new HotZoneSequence(hotArea, newSize, this, this._windows.Count + num2));
			}
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0002270C File Offset: 0x0002170C
		public void ModifyWindowSpace(Window w, decimal newSpace)
		{
			if (this._windows.Contains(w) && this._windows.Count > 1)
			{
				int num = this._windows.Count - 1;
				if (newSpace > 100m)
				{
					newSpace = 100m;
				}
				if (newSpace <= 0m)
				{
					newSpace = 0m;
				}
				if (newSpace != w.ZoneArea)
				{
					decimal num2 = w.ZoneArea - newSpace;
					if (num2 > 0m)
					{
						decimal d = num2 / num;
						decimal num3 = 0m;
						int num4 = 0;
						foreach (object obj in this._windows)
						{
							Window window = (Window)obj;
							if (window != w)
							{
								window.ZoneArea += d;
								num3 += d;
								num4++;
								if (num4 == num)
								{
									window.ZoneArea += num2 - num3;
								}
							}
						}
					}
					else
					{
						num2 = -num2;
						while (num2 > 0m)
						{
							decimal d2 = num2 / num;
							foreach (object obj2 in this._windows)
							{
								Window window2 = (Window)obj2;
								if (window2 != w && window2.ZoneArea > 0m)
								{
									if (window2.ZoneArea < d2)
									{
										num2 -= window2.ZoneArea;
										window2.ZoneArea = 0m;
									}
									else
									{
										window2.ZoneArea -= d2;
										num2 -= d2;
									}
								}
							}
						}
					}
					w.ZoneArea = newSpace;
				}
			}
			this.RepositionControls();
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x00022950 File Offset: 0x00021950
		protected void AddHotZoneWithIndex(HotZoneCollection collection, Rectangle zoneArea, int length, int index)
		{
			Rectangle hotArea = zoneArea;
			Rectangle newSize = zoneArea;
			if (this._direction == Direction.Vertical)
			{
				hotArea.Height = 5;
				newSize.Height = length;
			}
			else
			{
				hotArea.Width = 5;
				newSize.Width = length;
			}
			collection.Add(new HotZoneSequence(hotArea, newSize, this, index));
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0002299C File Offset: 0x0002199C
		protected override void OnWindowsClearing()
		{
			base.OnWindowsClearing();
			this._maximizedWindow = null;
			base.Controls.Clear();
			if (!base.AutoDispose)
			{
				base.Controls.Add(this._resizeBar);
				base.Invalidate();
			}
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x000229D8 File Offset: 0x000219D8
		protected override void OnWindowInserted(int index, object value)
		{
			base.OnWindowInserted(index, value);
			Window window = value as Window;
			if (this._windows.Count == 1)
			{
				Size size = window.Size;
				switch (this.Dock)
				{
				case DockStyle.Top:
				case DockStyle.Bottom:
					size.Height += this._resizeBar.Height;
					break;
				case DockStyle.Left:
				case DockStyle.Right:
					size.Width += this._resizeBar.Width;
					break;
				}
				base.Size = size;
				base.Controls.Add(window);
				base.Controls.SetChildIndex(window, 0);
			}
			else
			{
				ResizeBar resizeBar = new ResizeBar(this._direction, this);
				base.Controls.Add(resizeBar);
				base.Controls.Add(window);
				if (index == 0)
				{
					base.Controls.SetChildIndex(resizeBar, 0);
					base.Controls.SetChildIndex(window, 0);
				}
				else
				{
					int newIndex = index * 2 - 1;
					base.Controls.SetChildIndex(resizeBar, newIndex++);
					base.Controls.SetChildIndex(window, newIndex);
				}
			}
			this.AllocateWindowSpace(window);
			this.RepositionControls();
			this.OnRefreshMaximize(EventArgs.Empty);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x00022B08 File Offset: 0x00021B08
		protected override void OnWindowRemoving(int index, object value)
		{
			base.OnWindowRemoving(index, value);
			Window window = value as Window;
			if (this._maximizedWindow == window)
			{
				this._maximizedWindow = null;
			}
			if (this._windows.Count == 1)
			{
				ControlHelper.RemoveAt(base.Controls, 0);
			}
			else
			{
				int index2 = 0;
				if (index != 0)
				{
					index2 = index * 2 - 1;
				}
				ControlHelper.RemoveAt(base.Controls, index2);
				ControlHelper.RemoveAt(base.Controls, index2);
			}
			this.RemoveWindowSpace(window);
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x00022B7A File Offset: 0x00021B7A
		protected override void OnWindowRemoved(int index, object value)
		{
			base.OnWindowRemoved(index, value);
			this.RepositionControls();
			this.OnRefreshMaximize(EventArgs.Empty);
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x00022B98 File Offset: 0x00021B98
		protected void AllocateWindowSpace(Window w)
		{
			if (this._windows.Count == 1)
			{
				w.ZoneArea = 100m;
			}
			else
			{
				decimal d = 100m / this._windows.Count;
				decimal num = d / (this._windows.Count - 1);
				decimal num2 = 0m;
				foreach (object obj in this._windows)
				{
					Window window = (Window)obj;
					if (window != w)
					{
						decimal num3 = window.ZoneArea;
						decimal d2 = num;
						if (num3 < d2)
						{
							d2 = num3;
						}
						num3 -= d2;
						num3 = decimal.Round(num3, 3);
						window.ZoneArea = num3;
						num2 += num3;
					}
				}
				w.ZoneArea = 100m - num2;
			}
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x00022CB4 File Offset: 0x00021CB4
		protected void ModifyWindowSpace(Window w, int vector)
		{
			if (this._maximizedWindow != null)
			{
				foreach (object obj in this._windows)
				{
					Window window = (Window)obj;
					if (window == this._maximizedWindow)
					{
						window.ZoneArea = 100m;
					}
					else
					{
						window.ZoneArea = 0m;
					}
				}
				this._maximizedWindow = null;
				this.OnRefreshMaximize(EventArgs.Empty);
			}
			Rectangle clientRectangle = base.ClientRectangle;
			this.RepositionZoneBar(ref clientRectangle);
			int num;
			int num2;
			if (this._direction == Direction.Vertical)
			{
				num = clientRectangle.Height;
				num2 = vector + w.Height;
				num2 -= w.MinimalSize.Height;
			}
			else
			{
				num = clientRectangle.Width;
				num2 = vector + w.Width;
				num2 -= w.MinimalSize.Width;
			}
			int num3 = 0;
			ZoneSequence.Position[] array = new ZoneSequence.Position[checked((uint)(unchecked(base.Controls.Count - 1)))];
			this.AllocateMandatorySizes(ref array, ref num3, ref num);
			decimal d = 0m;
			if (num2 > 0 && num > 0)
			{
				d = num2 / num * 100m;
			}
			decimal d2 = d - w.ZoneArea;
			Window window2 = this._windows[this._windows.IndexOf(w) + 1];
			if (window2.ZoneArea - d2 < 0m)
			{
				d2 = window2.ZoneArea;
			}
			w.ZoneArea += d2;
			window2.ZoneArea -= d2;
			this.RepositionControls();
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x00022E88 File Offset: 0x00021E88
		protected decimal ReduceAreaEvenly(int thisIndex, decimal windowAllocation)
		{
			decimal num = 0m;
			for (int i = thisIndex + 1; i < this._windows.Count; i++)
			{
				decimal zoneArea = this._windows[i].ZoneArea;
				if (zoneArea > 0m)
				{
					if (zoneArea >= windowAllocation)
					{
						this._windows[i].ZoneArea -= windowAllocation;
						num += windowAllocation;
					}
					else
					{
						this._windows[i].ZoneArea = 0m;
						num += zoneArea;
					}
				}
			}
			return num;
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00022F2C File Offset: 0x00021F2C
		protected void RemoveWindowSpace(Window w)
		{
			if (this._windows.Count == 1)
			{
				this._windows[0].ZoneArea = 100m;
			}
			else if (w.ZoneArea > 0m)
			{
				decimal num = 0m;
				decimal d = w.ZoneArea / (this._windows.Count - 1);
				foreach (object obj in this._windows)
				{
					Window window = (Window)obj;
					if (window != w)
					{
						decimal num2 = decimal.Round(window.ZoneArea + d, 3);
						window.ZoneArea = num2;
						num += num2;
					}
				}
				if (num > 100m)
				{
					decimal num3 = num - 100m;
					foreach (object obj2 in this._windows)
					{
						Window window2 = (Window)obj2;
						if (window2 != w)
						{
							window2.ZoneArea = num - 100m;
							break;
						}
					}
				}
				else if (num < 100m)
				{
					decimal num4 = 100m - num;
					foreach (object obj3 in this._windows)
					{
						Window window3 = (Window)obj3;
						if (window3 != w)
						{
							window3.ZoneArea += 100m - num;
							break;
						}
					}
				}
				w.ZoneArea = 0m;
			}
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x00023158 File Offset: 0x00022158
		protected void RepositionControls()
		{
			if (this._suppressReposition)
			{
				this._suppressReposition = false;
			}
			else
			{
				Rectangle clientRectangle = base.ClientRectangle;
				this.RepositionZoneBar(ref clientRectangle);
				if (this._windows.Count > 0)
				{
					int num;
					int delta;
					if (this._direction == Direction.Vertical)
					{
						num = clientRectangle.Height;
						delta = clientRectangle.Top;
					}
					else
					{
						num = clientRectangle.Width;
						delta = clientRectangle.Left;
					}
					if (num < 0)
					{
						num = 0;
					}
					int num2 = 0;
					ZoneSequence.Position[] array = new ZoneSequence.Position[checked((uint)(unchecked(base.Controls.Count - 1)))];
					this.AllocateMandatorySizes(ref array, ref num2, ref num);
					if (num > 0)
					{
						this.AllocateRemainingSpace(ref array, num);
					}
					this.RepositionControls(ref array, clientRectangle, delta);
				}
			}
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x00023204 File Offset: 0x00022204
		protected void AllocateMandatorySizes(ref ZoneSequence.Position[] positions, ref int barSpace, ref int space)
		{
			for (int i = 0; i < base.Controls.Count - 1; i++)
			{
				ResizeBar resizeBar = base.Controls[i] as ResizeBar;
				if (resizeBar != null)
				{
					positions[i].length = resizeBar.Length;
					barSpace += positions[i].length;
				}
				else
				{
					Window window = base.Controls[i] as Window;
					if (window != null)
					{
						Size minimalSize = window.MinimalSize;
						if (this._direction == Direction.Vertical)
						{
							positions[i].length = minimalSize.Height;
						}
						else
						{
							positions[i].length = minimalSize.Width;
						}
					}
				}
				space -= positions[i].length;
			}
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x000232CC File Offset: 0x000222CC
		protected void AllocateRemainingSpace(ref ZoneSequence.Position[] positions, int windowSpace)
		{
			int num = 0;
			for (int i = 0; i < base.Controls.Count - 1; i++)
			{
				Window window = base.Controls[i] as Window;
				if (window != null && (this._maximizedWindow == null || (this._maximizedWindow != null && this._maximizedWindow == window)))
				{
					int num2;
					if (this._maximizedWindow == null)
					{
						num2 = (int)(windowSpace / 100m * window.ZoneArea);
						if (i == base.Controls.Count - 1)
						{
							num2 = windowSpace - num;
						}
					}
					else
					{
						num2 = windowSpace - num;
					}
					ZoneSequence.Position[] array = positions;
					int num3 = i;
					array[num3].length = array[num3].length + num2;
					num += num2;
				}
			}
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x00023388 File Offset: 0x00022388
		protected void RepositionControls(ref ZoneSequence.Position[] positions, Rectangle clientRect, int delta)
		{
			for (int i = 0; i < base.Controls.Count - 1; i++)
			{
				int length = positions[i].length;
				ResizeBar resizeBar = base.Controls[i] as ResizeBar;
				if (resizeBar != null)
				{
					if (this._direction == Direction.Vertical)
					{
						resizeBar.Location = new Point(clientRect.X, delta);
						resizeBar.Width = clientRect.Width;
						resizeBar.Height = length;
						delta += length;
					}
					else
					{
						resizeBar.Location = new Point(delta, clientRect.Y);
						resizeBar.Height = clientRect.Height;
						resizeBar.Width = length;
						delta += length;
					}
				}
				else
				{
					Window window = base.Controls[i] as Window;
					if (window != null)
					{
						if (length == 0)
						{
							window.Hide();
						}
						else
						{
							if (this._direction == Direction.Vertical)
							{
								window.Location = new Point(clientRect.X, delta);
								window.Width = clientRect.Width;
								window.Height = length;
							}
							else
							{
								window.Location = new Point(delta, clientRect.Y);
								window.Height = clientRect.Height;
								window.Width = length;
							}
							if (!window.Visible)
							{
								window.Show();
							}
							delta += length;
						}
					}
				}
			}
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x000234C8 File Offset: 0x000224C8
		protected void RepositionZoneBar(ref Rectangle clientRect)
		{
			int length = this._resizeBar.Length;
			bool flag = this.Dock != DockStyle.Fill && this.Dock != DockStyle.None;
			Rectangle rectangle;
			switch (this._state)
			{
			case State.DockTop:
				this._resizeBar.Direction = Direction.Vertical;
				rectangle = new Rectangle(0, base.Height - length, base.Width, length);
				if (flag)
				{
					clientRect.Height -= length;
				}
				goto IL_150;
			case State.DockBottom:
				this._resizeBar.Direction = Direction.Vertical;
				rectangle = new Rectangle(0, 0, base.Width, length);
				if (flag)
				{
					clientRect.Y += length;
					clientRect.Height -= length;
				}
				goto IL_150;
			case State.DockLeft:
				this._resizeBar.Direction = Direction.Horizontal;
				rectangle = new Rectangle(base.Width - length, 0, length, base.Height);
				if (flag)
				{
					clientRect.Width -= length;
				}
				goto IL_150;
			case State.DockRight:
				this._resizeBar.Direction = Direction.Horizontal;
				rectangle = new Rectangle(0, 0, length, base.Height);
				if (flag)
				{
					clientRect.X += length;
					clientRect.Width -= length;
				}
				goto IL_150;
			}
			this._resizeBar.Direction = Direction.Horizontal;
			rectangle = new Rectangle(0, 0, 0, 0);
			IL_150:
			if (flag)
			{
				this._resizeBar.Location = new Point(rectangle.X, rectangle.Y);
				this._resizeBar.Size = new Size(rectangle.Width, rectangle.Height);
				if (!this._resizeBar.Visible)
				{
					this._resizeBar.Show();
				}
			}
			else if (this._resizeBar.Visible)
			{
				this._resizeBar.Hide();
			}
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x00023696 File Offset: 0x00022696
		protected override void OnResize(EventArgs e)
		{
			this.RepositionControls();
			base.OnResize(e);
		}

		// Token: 0x040002AE RID: 686
		protected const int _spacePrecision = 3;

		// Token: 0x040002AF RID: 687
		protected const int _hotVectorBeforeControl = 5;

		// Token: 0x040002B0 RID: 688
		protected VisualStyle _style;

		// Token: 0x040002B1 RID: 689
		protected Direction _direction;

		// Token: 0x040002B2 RID: 690
		protected ResizeBar _resizeBar;

		// Token: 0x040002B3 RID: 691
		protected Window _maximizedWindow;

		// Token: 0x040002B4 RID: 692
		protected bool _suppressReposition;

		// Token: 0x040002B5 RID: 693
		protected bool _zoneMinMax;

		// Token: 0x0200007E RID: 126
		protected struct Position
		{
			// Token: 0x040002B7 RID: 695
			public int length;
		}
	}
}
