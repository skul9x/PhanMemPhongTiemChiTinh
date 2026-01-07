using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Win32;

namespace Crownwood.Magic.Docking
{
	// Token: 0x0200005A RID: 90
	public partial class FloatingForm : Form, IHotZoneSource, IMessageFilter
	{
		// Token: 0x14000036 RID: 54
		// (add) Token: 0x0600054A RID: 1354 RVA: 0x000186FF File Offset: 0x000176FF
		// (remove) Token: 0x0600054B RID: 1355 RVA: 0x00018718 File Offset: 0x00017718
		public event ContextHandler Context;

		// Token: 0x0600054C RID: 1356 RVA: 0x00018734 File Offset: 0x00017734
		public FloatingForm(DockingManager dockingManager, Zone zone, ContextHandler contextHandler)
		{
			base.StartPosition = FormStartPosition.Manual;
			base.ShowInTaskbar = false;
			base.Owner = dockingManager.Container.FindForm();
			base.ControlRemoved += this.OnZoneRemoved;
			base.Controls.Add(zone);
			this._redocker = null;
			this._intercept = false;
			this._zone = zone;
			this._dockingManager = dockingManager;
			if (contextHandler != null)
			{
				this.Context = (ContextHandler)Delegate.Combine(this.Context, contextHandler);
			}
			this.BackColor = this._dockingManager.BackColor;
			this.ForeColor = this._dockingManager.InactiveTextColor;
			this._zone.Windows.Inserted += this.OnWindowInserted;
			this._zone.Windows.Removing += this.OnWindowRemoving;
			this._zone.Windows.Removed += this.OnWindowRemoved;
			if (this._zone.Windows.Count == 1)
			{
				this._zone.Windows[0].HideDetails();
				this._zone.Windows[0].FullTitleChanged += this.OnFullTitleChanged;
				this.Text = this._zone.Windows[0].FullTitle;
			}
			Application.AddMessageFilter(this);
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x000188A0 File Offset: 0x000178A0
		public DockingManager DockingManager
		{
			get
			{
				return this._dockingManager;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x000188B8 File Offset: 0x000178B8
		public Zone Zone
		{
			get
			{
				return base.Controls[0] as Zone;
			}
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x000188DA File Offset: 0x000178DA
		public void PropogateNameValue(PropogateName name, object value)
		{
			if (this.Zone != null)
			{
				this.Zone.PropogateNameValue(name, value);
			}
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x000188F4 File Offset: 0x000178F4
		public void AddHotZones(Redocker redock, HotZoneCollection collection)
		{
			RedockerContent redockerContent = redock as RedockerContent;
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				IHotZoneSource hotZoneSource = control as IHotZoneSource;
				if (hotZoneSource != null)
				{
					hotZoneSource.AddHotZones(redock, collection);
				}
			}
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00018970 File Offset: 0x00017970
		protected void OnWindowInserted(int index, object value)
		{
			if (this._zone.Windows.Count == 1)
			{
				this._zone.Windows[0].HideDetails();
				this._zone.Windows[0].FullTitleChanged += this.OnFullTitleChanged;
				this.Text = this._zone.Windows[0].FullTitle;
			}
			else if (this._zone.Windows.Count == 2)
			{
				int num = 0;
				if (index == 0)
				{
					num++;
				}
				this._zone.Windows[num].ShowDetails();
				this._zone.Windows[num].FullTitleChanged -= this.OnFullTitleChanged;
				this.Text = "";
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00018A48 File Offset: 0x00017A48
		protected void OnWindowRemoving(int index, object value)
		{
			if (this._zone.Windows.Count == 1)
			{
				this._zone.Windows[0].ShowDetails();
				this._zone.Windows[0].FullTitleChanged -= this.OnFullTitleChanged;
				this.Text = "";
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00018AAC File Offset: 0x00017AAC
		protected void OnWindowRemoved(int index, object value)
		{
			if (this._zone.Windows.Count == 1)
			{
				this._zone.Windows[0].HideDetails();
				this._zone.Windows[0].FullTitleChanged += this.OnFullTitleChanged;
				this.Text = this._zone.Windows[0].FullTitle;
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00018B20 File Offset: 0x00017B20
		protected void OnFullTitleChanged(object sender, EventArgs e)
		{
			this.Text = (string)sender;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00018B30 File Offset: 0x00017B30
		protected void OnZoneRemoved(object sender, ControlEventArgs e)
		{
			if (e.Control == this._zone)
			{
				if (this._zone.Windows.Count == 1)
				{
					this._zone.Windows[0].ShowDetails();
					this._zone.Windows[0].FullTitleChanged -= this.OnFullTitleChanged;
				}
				this._zone.Windows.Inserted -= this.OnWindowInserted;
				this._zone.Windows.Removing -= this.OnWindowRemoving;
				this._zone.Windows.Removed -= this.OnWindowRemoved;
				base.Dispose();
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x00018BF4 File Offset: 0x00017BF4
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 128;
				return createParams;
			}
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00018C1F File Offset: 0x00017C1F
		public virtual void OnContext(Point screenPos)
		{
			if (this.Context != null)
			{
				this.Context(screenPos);
			}
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00018C38 File Offset: 0x00017C38
		public void ExitFloating()
		{
			if (this._zone != null)
			{
				ContentCollection contentCollection = ZoneHelper.Contents(this._zone);
				foreach (object obj in contentCollection)
				{
					Content content = (Content)obj;
					content.RecordFloatingRestore();
					content.Docked = true;
				}
			}
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00018CB4 File Offset: 0x00017CB4
		protected void Restore()
		{
			if (this._zone != null)
			{
				ContentCollection contentCollection = ZoneHelper.Contents(this._zone);
				foreach (object obj in contentCollection)
				{
					Content content = (Content)obj;
					content.RecordFloatingRestore();
					content.Docked = true;
				}
				foreach (object obj2 in contentCollection)
				{
					Content c = (Content)obj2;
					this._dockingManager.HideContent(c, false, true);
				}
				foreach (object obj3 in contentCollection)
				{
					Content c2 = (Content)obj3;
					this._dockingManager.ShowContent(c2);
				}
				this._dockingManager.UpdateInsideFill();
			}
			base.Close();
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00018E04 File Offset: 0x00017E04
		protected override void OnMove(EventArgs e)
		{
			Point location = base.Location;
			ContentCollection contentCollection = ZoneHelper.Contents(this._zone);
			foreach (object obj in contentCollection)
			{
				Content content = (Content)obj;
				content.DisplayLocation = location;
			}
			base.OnMove(e);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00018E84 File Offset: 0x00017E84
		protected override void OnClosing(CancelEventArgs e)
		{
			if (this._zone != null)
			{
				ContentCollection contentCollection = ZoneHelper.Contents(this._zone);
				foreach (object obj in contentCollection)
				{
					Content content = (Content)obj;
					content.RecordRestore();
				}
				foreach (object obj2 in contentCollection)
				{
					Content c = (Content)obj2;
					if (!this._dockingManager.OnContentHiding(c))
					{
						this._dockingManager.HideContent(c, false, true);
					}
					else
					{
						e.Cancel = true;
					}
				}
			}
			if (base.Owner != null)
			{
				base.Owner.Activate();
			}
			base.OnClosing(e);
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00018F8C File Offset: 0x00017F8C
		protected override void OnResize(EventArgs e)
		{
			ContentCollection contentCollection = ZoneHelper.Contents(this._zone);
			Size floatingSize = new Size(base.Width, base.Height - SystemInformation.ToolWindowCaptionHeight);
			foreach (object obj in contentCollection)
			{
				Content content = (Content)obj;
				content.FloatingSize = floatingSize;
			}
			base.OnResize(e);
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x0001901C File Offset: 0x0001801C
		public bool PreFilterMessage(ref Message m)
		{
			bool result;
			if (m.Msg == 256 && (int)m.WParam == 27 && this._intercept)
			{
				this._redocker.QuitTrackingMode(null);
				base.Capture = false;
				this._intercept = false;
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00019070 File Offset: 0x00018070
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == 163)
			{
				this.Restore();
			}
			else
			{
				if (m.Msg == 161)
				{
					if (!this._intercept)
					{
						uint num = User32.SendMessage(base.Handle, 132, 0U, (uint)((int)m.LParam));
						if (num == 2U)
						{
							this._intercept = true;
							base.Capture = true;
							base.Activate();
							POINT point;
							point.x = (int)((short)((int)m.LParam & 65535));
							point.y = (int)((short)((uint)((int)m.LParam & -65536) >> 16));
							Point point2 = base.PointToScreen(new Point(0, 0));
							point2.Y -= SystemInformation.CaptionHeight;
							point2.X -= SystemInformation.BorderSize.Width;
							this._redocker = new RedockerContent(this, new Point(point.x - point2.X, point.y - point2.Y));
							return;
						}
					}
				}
				else if (m.Msg == 512)
				{
					if (this._intercept)
					{
						POINT point3;
						point3.x = (int)((short)((int)m.LParam & 65535));
						point3.y = (int)((short)((uint)((int)m.LParam & -65536) >> 16));
						this._redocker.OnMouseMove(new MouseEventArgs(MouseButtons.Left, 0, point3.x, point3.y, 0));
						return;
					}
				}
				else if (m.Msg == 514)
				{
					if (this._intercept)
					{
						POINT point4;
						point4.x = (int)((short)((int)m.LParam & 65535));
						point4.y = (int)((short)((uint)((int)m.LParam & -65536) >> 16));
						this._redocker.OnMouseUp(new MouseEventArgs(MouseButtons.Left, 0, point4.x, point4.y, 0));
						base.Capture = false;
						this._intercept = false;
						return;
					}
				}
				else
				{
					if (m.Msg == 165 || m.Msg == 167 || m.Msg == 168 || m.Msg == 516 || m.Msg == 517 || m.Msg == 519 || m.Msg == 520)
					{
						return;
					}
					if (m.Msg == 164 && !this._intercept)
					{
						POINT point5;
						point5.x = (int)((short)((int)m.LParam & 65535));
						point5.y = (int)((short)((uint)((int)m.LParam & -65536) >> 16));
						this.OnContext(new Point(point5.x, point5.y));
						return;
					}
				}
				base.WndProc(ref m);
			}
		}

		// Token: 0x040001FE RID: 510
		private const int HITTEST_CAPTION = 2;

		// Token: 0x040001FF RID: 511
		protected Zone _zone;

		// Token: 0x04000200 RID: 512
		protected bool _intercept;

		// Token: 0x04000201 RID: 513
		protected RedockerContent _redocker;

		// Token: 0x04000202 RID: 514
		protected DockingManager _dockingManager;
	}
}
