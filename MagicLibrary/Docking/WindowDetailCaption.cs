using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Crownwood.Magic.Common;
using Crownwood.Magic.Controls;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000076 RID: 118
	[ToolboxItem(false)]
	public class WindowDetailCaption : WindowDetail, IMessageFilter
	{
		// Token: 0x1400003B RID: 59
		// (add) Token: 0x06000667 RID: 1639 RVA: 0x0001F60C File Offset: 0x0001E60C
		// (remove) Token: 0x06000668 RID: 1640 RVA: 0x0001F625 File Offset: 0x0001E625
		public event EventHandler Close;

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x06000669 RID: 1641 RVA: 0x0001F63E File Offset: 0x0001E63E
		// (remove) Token: 0x0600066A RID: 1642 RVA: 0x0001F657 File Offset: 0x0001E657
		public event EventHandler Restore;

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x0600066B RID: 1643 RVA: 0x0001F670 File Offset: 0x0001E670
		// (remove) Token: 0x0600066C RID: 1644 RVA: 0x0001F689 File Offset: 0x0001E689
		public event EventHandler InvertAutoHide;

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x0600066D RID: 1645 RVA: 0x0001F6A2 File Offset: 0x0001E6A2
		// (remove) Token: 0x0600066E RID: 1646 RVA: 0x0001F6BB File Offset: 0x0001E6BB
		public event ContextHandler Context;

		// Token: 0x0600066F RID: 1647 RVA: 0x0001F6D4 File Offset: 0x0001E6D4
		public WindowDetailCaption(DockingManager manager, Size fixedSize, EventHandler closeHandler, EventHandler restoreHandler, EventHandler invertAutoHideHandler, ContextHandler contextHandler) : base(manager)
		{
			this.DefineButtonRemapping();
			this._maxButton = null;
			this._hideButton = null;
			this._maxInterface = null;
			this._redocker = null;
			this._showCloseButton = true;
			this._showHideButton = true;
			this._ignoreHideButton = false;
			this._pinnedImage = false;
			base.SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.DoubleBuffer, true);
			base.Size = fixedSize;
			if (closeHandler != null)
			{
				this.Close = (EventHandler)Delegate.Combine(this.Close, closeHandler);
			}
			if (restoreHandler != null)
			{
				this.Restore = (EventHandler)Delegate.Combine(this.Restore, restoreHandler);
			}
			if (invertAutoHideHandler != null)
			{
				this.InvertAutoHide = (EventHandler)Delegate.Combine(this.InvertAutoHide, invertAutoHideHandler);
			}
			if (contextHandler != null)
			{
				this.Context = (ContextHandler)Delegate.Combine(this.Context, contextHandler);
			}
			this.CreateButtons();
			Application.AddMessageFilter(this);
		}

		// Token: 0x1700012E RID: 302
		// (set) Token: 0x06000670 RID: 1648 RVA: 0x0001F7B3 File Offset: 0x0001E7B3
		public override Zone ParentZone
		{
			set
			{
				base.ParentZone = value;
				this.RecalculateMaximizeButton();
				this.RecalculateButtons();
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0001F7C8 File Offset: 0x0001E7C8
		public virtual void OnClose()
		{
			if (this.Close != null)
			{
				this.Close(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0001F7E3 File Offset: 0x0001E7E3
		public virtual void OnInvertAutoHide()
		{
			if (this.InvertAutoHide != null)
			{
				this.InvertAutoHide(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0001F7FE File Offset: 0x0001E7FE
		public virtual void OnRestore()
		{
			if (this.Restore != null)
			{
				this.Restore(this, EventArgs.Empty);
			}
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0001F819 File Offset: 0x0001E819
		public virtual void OnContext(Point screenPos)
		{
			if (this.Context != null)
			{
				this.Context(screenPos);
			}
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0001F830 File Offset: 0x0001E830
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this._closeButton != null)
				{
					this._closeButton.Click -= this.OnButtonClose;
					this._closeButton.GotFocus -= this.OnButtonGotFocus;
				}
				if (this._hideButton != null)
				{
					this._hideButton.Click -= this.OnButtonHide;
					this._hideButton.GotFocus -= this.OnButtonGotFocus;
				}
				if (this._maxButton != null)
				{
					this._maxButton.Click -= this.OnButtonMax;
					this._maxButton.GotFocus -= this.OnButtonGotFocus;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0001F8EC File Offset: 0x0001E8EC
		public override void NotifyAutoHideImage(bool autoHidden)
		{
			this._pinnedImage = autoHidden;
			this.UpdateAutoHideImage();
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0001F8FB File Offset: 0x0001E8FB
		public override void NotifyCloseButton(bool show)
		{
			this._showCloseButton = show;
			this.RecalculateButtons();
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0001F90A File Offset: 0x0001E90A
		public override void NotifyHideButton(bool show)
		{
			this._ignoreHideButton = (this._parentWindow.State == State.Floating);
			this._showHideButton = show;
			this.RecalculateButtons();
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0001F92D File Offset: 0x0001E92D
		public override void NotifyShowCaptionBar(bool show)
		{
			base.Visible = show;
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0001F938 File Offset: 0x0001E938
		protected void RecalculateMaximizeButton()
		{
			if (this.ParentZone != null)
			{
				IZoneMaximizeWindow zoneMaximizeWindow = this.ParentZone as IZoneMaximizeWindow;
				if (zoneMaximizeWindow != null)
				{
					this.AddMaximizeInterface(zoneMaximizeWindow);
					return;
				}
			}
			this.RemoveMaximizeInterface();
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0001F96C File Offset: 0x0001E96C
		protected void AddMaximizeInterface(IZoneMaximizeWindow zmw)
		{
			if (this._maxInterface == null)
			{
				this._maxButton = new InertButton(WindowDetailCaption._images, 0);
				this._maxButton.Click += this.OnButtonMax;
				this._maxButton.GotFocus += this.OnButtonGotFocus;
				this._maxButton.ImageAttributes = WindowDetailCaption._inactiveAttr;
				this.OnAddMaximizeInterface();
				base.Controls.Add(this._maxButton);
				this._maxInterface = zmw;
				this._maxInterface.RefreshMaximize += this.OnRefreshMaximize;
				this.RecalculateButtons();
			}
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0001FA10 File Offset: 0x0001EA10
		protected void RemoveMaximizeInterface()
		{
			if (this._maxInterface != null)
			{
				this._maxInterface.RefreshMaximize -= this.OnRefreshMaximize;
				this._maxInterface = null;
				ControlHelper.Remove(base.Controls, this._maxButton);
				this.OnRemoveMaximizeInterface();
				this._maxButton.Click -= this.OnButtonMax;
				this._maxButton.GotFocus -= this.OnButtonGotFocus;
				this._maxButton.Dispose();
				this._maxButton = null;
				this.RecalculateButtons();
			}
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0001FAA0 File Offset: 0x0001EAA0
		protected void OnRefreshMaximize(object sender, EventArgs e)
		{
			this.UpdateMaximizeImage();
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x0001FAA8 File Offset: 0x0001EAA8
		protected void OnButtonMax(object sender, EventArgs e)
		{
			if (base.ParentWindow != null && this._maxInterface.IsMaximizeAvailable())
			{
				if (this._maxInterface.IsWindowMaximized(base.ParentWindow))
				{
					this._maxInterface.RestoreWindow();
				}
				else
				{
					this._maxInterface.MaximizeWindow(base.ParentWindow);
				}
			}
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x0001FAFB File Offset: 0x0001EAFB
		protected void OnButtonClose(object sender, EventArgs e)
		{
			if (this._showCloseButton)
			{
				this.OnClose();
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0001FB0B File Offset: 0x0001EB0B
		protected void OnButtonHide(object sender, EventArgs e)
		{
			if (this._showHideButton && !this._ignoreHideButton)
			{
				this.OnInvertAutoHide();
			}
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x0001FB23 File Offset: 0x0001EB23
		protected void OnButtonGotFocus(object sender, EventArgs e)
		{
			if (base.ParentWindow != null)
			{
				base.ParentWindow.WindowDetailGotFocus(this);
			}
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x0001FB39 File Offset: 0x0001EB39
		protected override void OnDoubleClick(EventArgs e)
		{
			if (!base.IsDisposed && this._redocker != null)
			{
				this._redocker = null;
			}
			this.OnRestore();
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x0001FB58 File Offset: 0x0001EB58
		protected override void OnMouseDown(MouseEventArgs e)
		{
			if (!base.IsDisposed)
			{
				if (e.Button == MouseButtons.Left && base.ParentWindow.RedockAllowed)
				{
					WindowContent windowContent = base.ParentWindow as WindowContent;
					if (windowContent != null)
					{
						this._redocker = new RedockerContent(this, windowContent, new Point(e.X, e.Y));
					}
				}
				base.Focus();
			}
			base.OnMouseDown(e);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x0001FBC2 File Offset: 0x0001EBC2
		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (!base.IsDisposed && this._redocker != null)
			{
				this._redocker.OnMouseMove(e);
			}
			base.OnMouseMove(e);
		}

		// Token: 0x06000685 RID: 1669 RVA: 0x0001FBE8 File Offset: 0x0001EBE8
		protected override void OnMouseUp(MouseEventArgs e)
		{
			if (!base.IsDisposed)
			{
				if (this._redocker != null)
				{
					this._redocker.OnMouseUp(e);
					this._redocker = null;
				}
				if (e.Button == MouseButtons.Right)
				{
					Point screenPos = base.PointToScreen(new Point(e.X, e.Y));
					this.OnContext(screenPos);
				}
			}
			base.OnMouseUp(e);
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x0001FC4C File Offset: 0x0001EC4C
		protected override void OnResize(EventArgs e)
		{
			base.Invalidate();
			base.OnResize(e);
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x0001FC5B File Offset: 0x0001EC5B
		protected virtual void DefineButtonRemapping()
		{
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0001FC5E File Offset: 0x0001EC5E
		protected virtual void OnAddMaximizeInterface()
		{
		}

		// Token: 0x06000689 RID: 1673 RVA: 0x0001FC61 File Offset: 0x0001EC61
		protected virtual void OnRemoveMaximizeInterface()
		{
		}

		// Token: 0x0600068A RID: 1674 RVA: 0x0001FC64 File Offset: 0x0001EC64
		protected virtual void UpdateMaximizeImage()
		{
		}

		// Token: 0x0600068B RID: 1675 RVA: 0x0001FC67 File Offset: 0x0001EC67
		protected virtual void UpdateAutoHideImage()
		{
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0001FC6A File Offset: 0x0001EC6A
		protected virtual void RecalculateButtons()
		{
		}

		// Token: 0x0600068D RID: 1677 RVA: 0x0001FC70 File Offset: 0x0001EC70
		protected virtual void CreateButtons()
		{
			if (this._closeButton != null)
			{
				this._closeButton.Click += this.OnButtonClose;
				this._closeButton.GotFocus += this.OnButtonGotFocus;
			}
			if (this._hideButton != null)
			{
				this._hideButton.Click += this.OnButtonHide;
				this._hideButton.GotFocus += this.OnButtonGotFocus;
			}
		}

		// Token: 0x0600068E RID: 1678 RVA: 0x0001FCEC File Offset: 0x0001ECEC
		public bool PreFilterMessage(ref Message m)
		{
			bool result;
			if (m.Msg == 256 && (int)m.WParam == 27 && this._redocker != null)
			{
				this._redocker.QuitTrackingMode(null);
				this._redocker = null;
				result = true;
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x0400027A RID: 634
		protected static ImageList _images;

		// Token: 0x0400027F RID: 639
		protected InertButton _maxButton;

		// Token: 0x04000280 RID: 640
		protected InertButton _closeButton;

		// Token: 0x04000281 RID: 641
		protected InertButton _hideButton;

		// Token: 0x04000282 RID: 642
		protected RedockerContent _redocker;

		// Token: 0x04000283 RID: 643
		protected IZoneMaximizeWindow _maxInterface;

		// Token: 0x04000284 RID: 644
		protected bool _showCloseButton;

		// Token: 0x04000285 RID: 645
		protected bool _showHideButton;

		// Token: 0x04000286 RID: 646
		protected bool _ignoreHideButton;

		// Token: 0x04000287 RID: 647
		protected bool _pinnedImage;

		// Token: 0x04000288 RID: 648
		protected static ImageAttributes _activeAttr = new ImageAttributes();

		// Token: 0x04000289 RID: 649
		protected static ImageAttributes _inactiveAttr = new ImageAttributes();
	}
}
