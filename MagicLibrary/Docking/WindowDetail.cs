using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Crownwood.Magic.Common;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000075 RID: 117
	[ToolboxItem(false)]
	public class WindowDetail : Control
	{
		// Token: 0x06000654 RID: 1620 RVA: 0x0001F47F File Offset: 0x0001E47F
		public WindowDetail(DockingManager manager)
		{
			this._parentZone = null;
			this._parentWindow = null;
			this._manager = manager;
			this.BackColor = this._manager.BackColor;
			this.ForeColor = this._manager.InactiveTextColor;
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000655 RID: 1621 RVA: 0x0001F4C0 File Offset: 0x0001E4C0
		// (set) Token: 0x06000656 RID: 1622 RVA: 0x0001F4D7 File Offset: 0x0001E4D7
		public virtual Zone ParentZone
		{
			get
			{
				return this._parentZone;
			}
			set
			{
				this._parentZone = value;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0001F4E0 File Offset: 0x0001E4E0
		// (set) Token: 0x06000658 RID: 1624 RVA: 0x0001F4F8 File Offset: 0x0001E4F8
		public Window ParentWindow
		{
			get
			{
				return this._parentWindow;
			}
			set
			{
				this.RemovedFromParent(this._parentWindow);
				if (value == null)
				{
					if (this._parentWindow != null)
					{
						ControlHelper.Remove(this._parentWindow.Controls, this);
					}
				}
				else
				{
					if (this._parentWindow != null && this._parentWindow != value)
					{
						this.RemovedFromParent(this._parentWindow);
						ControlHelper.Remove(this._parentWindow.Controls, this);
					}
					value.Controls.Add(this);
				}
				this._parentWindow = value;
				this.AddedToParent(this._parentWindow);
				if (this._parentWindow != null)
				{
					this.ParentStateChanged(this._parentWindow.State);
				}
			}
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x0001F595 File Offset: 0x0001E595
		public virtual void WindowGotFocus()
		{
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x0001F598 File Offset: 0x0001E598
		public virtual void WindowLostFocus()
		{
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0001F59B File Offset: 0x0001E59B
		public virtual void NotifyRedockAllowed(bool redockAllowed)
		{
		}

		// Token: 0x0600065C RID: 1628 RVA: 0x0001F59E File Offset: 0x0001E59E
		public virtual void NotifyAutoHideImage(bool autoHidden)
		{
		}

		// Token: 0x0600065D RID: 1629 RVA: 0x0001F5A1 File Offset: 0x0001E5A1
		public virtual void NotifyCloseButton(bool show)
		{
		}

		// Token: 0x0600065E RID: 1630 RVA: 0x0001F5A4 File Offset: 0x0001E5A4
		public virtual void NotifyHideButton(bool show)
		{
		}

		// Token: 0x0600065F RID: 1631 RVA: 0x0001F5A7 File Offset: 0x0001E5A7
		public virtual void NotifyShowCaptionBar(bool show)
		{
		}

		// Token: 0x06000660 RID: 1632 RVA: 0x0001F5AA File Offset: 0x0001E5AA
		public virtual void NotifyFullTitleText(string title)
		{
		}

		// Token: 0x06000661 RID: 1633 RVA: 0x0001F5AD File Offset: 0x0001E5AD
		public virtual void ParentStateChanged(State newState)
		{
		}

		// Token: 0x06000662 RID: 1634 RVA: 0x0001F5B0 File Offset: 0x0001E5B0
		public virtual void RemovedFromParent(Window parent)
		{
		}

		// Token: 0x06000663 RID: 1635 RVA: 0x0001F5B3 File Offset: 0x0001E5B3
		public virtual void AddedToParent(Window parent)
		{
		}

		// Token: 0x06000664 RID: 1636 RVA: 0x0001F5B6 File Offset: 0x0001E5B6
		public virtual void PropogateNameValue(PropogateName name, object value)
		{
			if (name == PropogateName.BackColor)
			{
				this.BackColor = (Color)value;
				base.Invalidate();
			}
		}

		// Token: 0x06000665 RID: 1637 RVA: 0x0001F5D2 File Offset: 0x0001E5D2
		protected override void OnGotFocus(EventArgs e)
		{
			if (this._parentWindow != null)
			{
				this._parentWindow.WindowDetailGotFocus(this);
			}
			base.OnGotFocus(e);
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x0001F5EF File Offset: 0x0001E5EF
		protected override void OnLostFocus(EventArgs e)
		{
			if (this._parentWindow != null)
			{
				this._parentWindow.WindowDetailLostFocus(this);
			}
			base.OnLostFocus(e);
		}

		// Token: 0x04000277 RID: 631
		protected Zone _parentZone;

		// Token: 0x04000278 RID: 632
		protected Window _parentWindow;

		// Token: 0x04000279 RID: 633
		protected DockingManager _manager;
	}
}
