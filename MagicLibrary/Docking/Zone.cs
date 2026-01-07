using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Collections;

namespace Crownwood.Magic.Docking
{
	// Token: 0x0200007B RID: 123
	[ToolboxItem(false)]
	public class Zone : Panel
	{
		// Token: 0x060006B0 RID: 1712 RVA: 0x000212D8 File Offset: 0x000202D8
		public Zone(DockingManager manager)
		{
			this.InternalConstruct(manager, State.DockLeft);
		}

		// Token: 0x060006B1 RID: 1713 RVA: 0x000212E8 File Offset: 0x000202E8
		public Zone(DockingManager manager, State state)
		{
			this.InternalConstruct(manager, state);
		}

		// Token: 0x060006B2 RID: 1714 RVA: 0x000212F8 File Offset: 0x000202F8
		protected void InternalConstruct(DockingManager manager, State state)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("DockingManager");
			}
			this._state = state;
			this._manager = manager;
			this._autoDispose = true;
			this.BackColor = this._manager.BackColor;
			this.ForeColor = this._manager.InactiveTextColor;
			this._windows = new WindowCollection();
			this._windows.Clearing += this.OnWindowsClearing;
			this._windows.Inserted += this.OnWindowInserted;
			this._windows.Removing += this.OnWindowRemoving;
			this._windows.Removed += this.OnWindowRemoved;
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060006B3 RID: 1715 RVA: 0x000213B8 File Offset: 0x000203B8
		// (set) Token: 0x060006B4 RID: 1716 RVA: 0x000213CF File Offset: 0x000203CF
		public virtual State State
		{
			get
			{
				return this._state;
			}
			set
			{
				this._state = value;
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060006B5 RID: 1717 RVA: 0x000213D8 File Offset: 0x000203D8
		// (set) Token: 0x060006B6 RID: 1718 RVA: 0x000213EF File Offset: 0x000203EF
		public bool AutoDispose
		{
			get
			{
				return this._autoDispose;
			}
			set
			{
				this._autoDispose = value;
			}
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x060006B7 RID: 1719 RVA: 0x000213F8 File Offset: 0x000203F8
		public DockingManager DockingManager
		{
			get
			{
				return this._manager;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00021410 File Offset: 0x00020410
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x00021427 File Offset: 0x00020427
		public WindowCollection Windows
		{
			get
			{
				return this._windows;
			}
			set
			{
				this._windows.Clear();
				this._windows = value;
			}
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x0002143C File Offset: 0x0002043C
		public virtual Restore RecordRestore(Window w, object child, Restore childRestore)
		{
			return null;
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x060006BB RID: 1723 RVA: 0x00021450 File Offset: 0x00020450
		public virtual int MinimumWidth
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060006BC RID: 1724 RVA: 0x00021464 File Offset: 0x00020464
		public virtual int MinimumHeight
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00021478 File Offset: 0x00020478
		public virtual void PropogateNameValue(PropogateName name, object value)
		{
			if (name == PropogateName.BackColor)
			{
				this.BackColor = (Color)value;
				base.Invalidate();
			}
			foreach (object obj in this._windows)
			{
				Window window = (Window)obj;
				window.PropogateNameValue(name, value);
			}
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x000214F8 File Offset: 0x000204F8
		protected virtual void OnWindowsClearing()
		{
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				Window window = control as Window;
				if (window != null)
				{
					window.ParentZone = null;
				}
			}
			if (this.AutoDispose)
			{
				this._windows.Clearing -= this.OnWindowsClearing;
				this._windows.Inserted -= this.OnWindowInserted;
				this._windows.Removing -= this.OnWindowRemoving;
				this._windows.Removed -= this.OnWindowRemoved;
				base.Dispose();
			}
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x000215D8 File Offset: 0x000205D8
		protected virtual void OnWindowInserted(int index, object value)
		{
			Window window = value as Window;
			window.ParentZone = this;
			window.State = this._state;
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00021600 File Offset: 0x00020600
		protected virtual void OnWindowRemoving(int index, object value)
		{
			Window window = value as Window;
			window.ParentZone = null;
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x0002161B File Offset: 0x0002061B
		protected virtual void OnWindowRemoved(int index, object value)
		{
			if (this._windows.Count == 0 && this.AutoDispose)
			{
				base.Dispose();
			}
		}

		// Token: 0x040002AA RID: 682
		protected State _state;

		// Token: 0x040002AB RID: 683
		protected bool _autoDispose;

		// Token: 0x040002AC RID: 684
		protected DockingManager _manager;

		// Token: 0x040002AD RID: 685
		protected WindowCollection _windows;
	}
}
