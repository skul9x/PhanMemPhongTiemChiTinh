using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Collections;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000072 RID: 114
	[ToolboxItem(false)]
	public class Window : ContainerControl
	{
		// Token: 0x1400003A RID: 58
		// (add) Token: 0x0600060D RID: 1549 RVA: 0x0001DD07 File Offset: 0x0001CD07
		// (remove) Token: 0x0600060E RID: 1550 RVA: 0x0001DD20 File Offset: 0x0001CD20
		public event EventHandler FullTitleChanged;

		// Token: 0x0600060F RID: 1551 RVA: 0x0001DD3C File Offset: 0x0001CD3C
		public Window(DockingManager manager)
		{
			if (manager == null)
			{
				throw new ArgumentNullException("DockingManager");
			}
			this._state = State.Floating;
			this._parentZone = null;
			this._zoneArea = 100m;
			this._minimalSize = new Size(0, 0);
			this._manager = manager;
			this._autoDispose = true;
			this._fullTitle = "";
			this._redockAllowed = true;
			this._floatingCaption = true;
			this._contentCaption = true;
			this._windowDetails = new WindowDetailCollection();
			this._windowDetails.Clearing += this.OnDetailsClearing;
			this._windowDetails.Inserted += this.OnDetailInserted;
			this._windowDetails.Removing += this.OnDetailRemoving;
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0001DE04 File Offset: 0x0001CE04
		public DockingManager DockingManager
		{
			get
			{
				return this._manager;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0001DE1C File Offset: 0x0001CE1C
		// (set) Token: 0x06000612 RID: 1554 RVA: 0x0001DE34 File Offset: 0x0001CE34
		public State State
		{
			get
			{
				return this._state;
			}
			set
			{
				if (this._state != value)
				{
					this._state = value;
					foreach (object obj in this._windowDetails)
					{
						WindowDetail windowDetail = (WindowDetail)obj;
						windowDetail.ParentStateChanged(this._state);
					}
				}
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0001DEB0 File Offset: 0x0001CEB0
		// (set) Token: 0x06000614 RID: 1556 RVA: 0x0001DEC8 File Offset: 0x0001CEC8
		public Zone ParentZone
		{
			get
			{
				return this._parentZone;
			}
			set
			{
				if (this._parentZone != value)
				{
					this._parentZone = value;
					foreach (object obj in this._windowDetails)
					{
						WindowDetail windowDetail = (WindowDetail)obj;
						windowDetail.ParentZone = this._parentZone;
					}
				}
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0001DF44 File Offset: 0x0001CF44
		// (set) Token: 0x06000616 RID: 1558 RVA: 0x0001DF5B File Offset: 0x0001CF5B
		public WindowDetailCollection WindowDetails
		{
			get
			{
				return this._windowDetails;
			}
			set
			{
				this._windowDetails.Clear();
				this._windowDetails = value;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0001DF70 File Offset: 0x0001CF70
		// (set) Token: 0x06000618 RID: 1560 RVA: 0x0001DF87 File Offset: 0x0001CF87
		public decimal ZoneArea
		{
			get
			{
				return this._zoneArea;
			}
			set
			{
				this._zoneArea = value;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0001DF90 File Offset: 0x0001CF90
		// (set) Token: 0x0600061A RID: 1562 RVA: 0x0001DFA7 File Offset: 0x0001CFA7
		public Size MinimalSize
		{
			get
			{
				return this._minimalSize;
			}
			set
			{
				this._minimalSize = value;
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0001DFB0 File Offset: 0x0001CFB0
		// (set) Token: 0x0600061C RID: 1564 RVA: 0x0001DFC7 File Offset: 0x0001CFC7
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

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0001DFD0 File Offset: 0x0001CFD0
		public string FullTitle
		{
			get
			{
				return this._fullTitle;
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x0001DFE8 File Offset: 0x0001CFE8
		// (set) Token: 0x0600061F RID: 1567 RVA: 0x0001DFFF File Offset: 0x0001CFFF
		public bool RedockAllowed
		{
			get
			{
				return this._redockAllowed;
			}
			set
			{
				this._redockAllowed = value;
			}
		}

		// Token: 0x06000620 RID: 1568 RVA: 0x0001E008 File Offset: 0x0001D008
		protected void OnDetailsClearing()
		{
			foreach (object obj in this._windowDetails)
			{
				WindowDetail windowDetail = (WindowDetail)obj;
				windowDetail.ParentWindow = null;
				windowDetail.ParentZone = null;
			}
		}

		// Token: 0x06000621 RID: 1569 RVA: 0x0001E074 File Offset: 0x0001D074
		protected void OnDetailInserted(int index, object value)
		{
			WindowDetail windowDetail = value as WindowDetail;
			windowDetail.ParentWindow = this;
			windowDetail.ParentZone = this._parentZone;
		}

		// Token: 0x06000622 RID: 1570 RVA: 0x0001E09C File Offset: 0x0001D09C
		protected void OnDetailRemoving(int index, object value)
		{
			WindowDetail windowDetail = value as WindowDetail;
			windowDetail.ParentWindow = null;
			windowDetail.ParentZone = null;
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x0001E0C0 File Offset: 0x0001D0C0
		public virtual void NotifyFullTitleText(string title)
		{
			foreach (object obj in this._windowDetails)
			{
				WindowDetail windowDetail = (WindowDetail)obj;
				windowDetail.NotifyFullTitleText(title);
			}
			this.OnFullTitleChanged(title);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0001E12C File Offset: 0x0001D12C
		public virtual void NotifyAutoHideImage(bool autoHidden)
		{
			foreach (object obj in this._windowDetails)
			{
				WindowDetail windowDetail = (WindowDetail)obj;
				windowDetail.NotifyAutoHideImage(autoHidden);
			}
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0001E194 File Offset: 0x0001D194
		public virtual void NotifyShowCaptionBar(bool show)
		{
			this._contentCaption = show;
			if (this._floatingCaption)
			{
				foreach (object obj in this._windowDetails)
				{
					WindowDetail windowDetail = (WindowDetail)obj;
					windowDetail.NotifyShowCaptionBar(show);
				}
			}
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0001E208 File Offset: 0x0001D208
		public virtual void NotifyCloseButton(bool show)
		{
			foreach (object obj in this._windowDetails)
			{
				WindowDetail windowDetail = (WindowDetail)obj;
				windowDetail.NotifyCloseButton(show);
			}
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001E270 File Offset: 0x0001D270
		public virtual void NotifyHideButton(bool show)
		{
			foreach (object obj in this._windowDetails)
			{
				WindowDetail windowDetail = (WindowDetail)obj;
				windowDetail.NotifyHideButton(show);
			}
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0001E2D8 File Offset: 0x0001D2D8
		public virtual void NotifyContentGotFocus()
		{
			foreach (object obj in this._windowDetails)
			{
				WindowDetail windowDetail = (WindowDetail)obj;
				windowDetail.WindowGotFocus();
			}
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0001E33C File Offset: 0x0001D33C
		public virtual void NotifyContentLostFocus()
		{
			foreach (object obj in this._windowDetails)
			{
				WindowDetail windowDetail = (WindowDetail)obj;
				windowDetail.WindowLostFocus();
			}
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0001E3A0 File Offset: 0x0001D3A0
		public virtual void WindowDetailGotFocus(WindowDetail wd)
		{
			this.NotifyContentGotFocus();
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0001E3A8 File Offset: 0x0001D3A8
		public virtual void WindowDetailLostFocus(WindowDetail wd)
		{
			this.NotifyContentLostFocus();
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0001E3B0 File Offset: 0x0001D3B0
		public void HideDetails()
		{
			foreach (object obj in this._windowDetails)
			{
				WindowDetail windowDetail = (WindowDetail)obj;
				windowDetail.Hide();
			}
			this._floatingCaption = false;
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001E41C File Offset: 0x0001D41C
		public void ShowDetails()
		{
			foreach (object obj in this._windowDetails)
			{
				WindowDetail windowDetail = (WindowDetail)obj;
				windowDetail.Show();
			}
			this._floatingCaption = true;
			if (!this._contentCaption)
			{
				this.NotifyShowCaptionBar(this._contentCaption);
			}
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001E49C File Offset: 0x0001D49C
		public virtual void OnFullTitleChanged(string fullTitle)
		{
			this._fullTitle = fullTitle;
			if (this.FullTitleChanged != null)
			{
				this.FullTitleChanged(fullTitle, EventArgs.Empty);
			}
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001E4C0 File Offset: 0x0001D4C0
		public virtual Restore RecordRestore(object child)
		{
			Restore result;
			if (this._parentZone != null)
			{
				result = this._parentZone.RecordRestore(this, child, null);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000630 RID: 1584 RVA: 0x0001E4EC File Offset: 0x0001D4EC
		public virtual void PropogateNameValue(PropogateName name, object value)
		{
			if (name == PropogateName.BackColor)
			{
				this.BackColor = (Color)value;
				base.Invalidate();
			}
			foreach (object obj in this._windowDetails)
			{
				WindowDetail windowDetail = (WindowDetail)obj;
				windowDetail.PropogateNameValue(name, value);
			}
		}

		// Token: 0x04000263 RID: 611
		protected State _state;

		// Token: 0x04000264 RID: 612
		protected Zone _parentZone;

		// Token: 0x04000265 RID: 613
		protected WindowDetailCollection _windowDetails;

		// Token: 0x04000266 RID: 614
		protected decimal _zoneArea;

		// Token: 0x04000267 RID: 615
		protected Size _minimalSize;

		// Token: 0x04000268 RID: 616
		protected DockingManager _manager;

		// Token: 0x04000269 RID: 617
		protected bool _autoDispose;

		// Token: 0x0400026A RID: 618
		protected bool _redockAllowed;

		// Token: 0x0400026B RID: 619
		protected bool _floatingCaption;

		// Token: 0x0400026C RID: 620
		protected bool _contentCaption;

		// Token: 0x0400026D RID: 621
		protected string _fullTitle;
	}
}
