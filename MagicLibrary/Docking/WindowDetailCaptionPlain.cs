using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Crownwood.Magic.Common;
using Crownwood.Magic.Controls;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000077 RID: 119
	[ToolboxItem(false)]
	public class WindowDetailCaptionPlain : WindowDetailCaption
	{
		// Token: 0x06000690 RID: 1680 RVA: 0x0001FD4F File Offset: 0x0001ED4F
		static WindowDetailCaptionPlain()
		{
			WindowDetailCaption._images = ResourceHelper.LoadBitmapStrip(Type.GetType("Crownwood.Magic.Docking.WindowDetailCaptionPlain"), "Crownwood.Magic.Resources.ImagesCaptionPlain.bmp", new Size(10, 10), new Point(0, 0));
		}

		// Token: 0x06000691 RID: 1681 RVA: 0x0001FD7A File Offset: 0x0001ED7A
		public WindowDetailCaptionPlain(DockingManager manager, EventHandler closeHandler, EventHandler restoreHandler, EventHandler invertAutoHideHandler, ContextHandler contextHandler) : base(manager, new Size(14, 14), closeHandler, restoreHandler, invertAutoHideHandler, contextHandler)
		{
			this._dockLeft = true;
			this._buttonOffset = 29;
		}

		// Token: 0x06000692 RID: 1682 RVA: 0x0001FDA4 File Offset: 0x0001EDA4
		public override void ParentStateChanged(State newState)
		{
			switch (newState)
			{
			case State.Floating:
			case State.DockLeft:
			case State.DockRight:
				this._dockLeft = false;
				break;
			case State.DockTop:
			case State.DockBottom:
				this._dockLeft = true;
				break;
			}
			this._ignoreHideButton = (this._parentWindow.State == State.Floating);
			this.RecalculateButtons();
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0001FDFC File Offset: 0x0001EDFC
		public override void RemovedFromParent(Window parent)
		{
			if (parent != null && this.Dock != DockStyle.None)
			{
				Size minimalSize = parent.MinimalSize;
				if (this.Dock == DockStyle.Left)
				{
					minimalSize.Width -= 14;
				}
				else
				{
					minimalSize.Height -= 14;
				}
				parent.MinimalSize = minimalSize;
			}
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0001FE50 File Offset: 0x0001EE50
		public override void AddedToParent(Window parent)
		{
			if (parent != null && this.Dock != DockStyle.None)
			{
				Size minimalSize = parent.MinimalSize;
				if (this.Dock == DockStyle.Left)
				{
					minimalSize.Width += 14;
				}
				else
				{
					minimalSize.Height += 14;
				}
				parent.MinimalSize = minimalSize;
			}
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x0001FEA4 File Offset: 0x0001EEA4
		protected override void DefineButtonRemapping()
		{
			ColorMap colorMap = new ColorMap();
			ColorMap colorMap2 = new ColorMap();
			colorMap.OldColor = Color.Black;
			colorMap.NewColor = this._manager.InactiveTextColor;
			colorMap2.OldColor = Color.Black;
			colorMap2.NewColor = Color.FromArgb(128, this._manager.InactiveTextColor);
			WindowDetailCaption._activeAttr.SetRemapTable(new ColorMap[]
			{
				colorMap
			}, ColorAdjustType.Bitmap);
			WindowDetailCaption._inactiveAttr.SetRemapTable(new ColorMap[]
			{
				colorMap2
			}, ColorAdjustType.Bitmap);
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x0001FF30 File Offset: 0x0001EF30
		protected override void OnAddMaximizeInterface()
		{
			if (this._maxButton != null)
			{
				this._maxButton.Size = new Size(12, 12);
				this._maxButton.PopupStyle = false;
				this._maxButton.ImageAttributes = WindowDetailCaption._inactiveAttr;
				this._buttonOffset += 14;
			}
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x0001FF84 File Offset: 0x0001EF84
		protected override void OnRemoveMaximizeInterface()
		{
			this._buttonOffset -= 14;
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x0001FF98 File Offset: 0x0001EF98
		protected override void CreateButtons()
		{
			this._closeButton = new InertButton(WindowDetailCaption._images, 0);
			this._hideButton = new InertButton(WindowDetailCaption._images, 5);
			this._closeButton.Size = new Size(12, 12);
			this._hideButton.Size = new Size(12, 12);
			this._closeButton.PopupStyle = false;
			this._hideButton.PopupStyle = false;
			this._closeButton.ImageAttributes = WindowDetailCaption._activeAttr;
			this._hideButton.ImageAttributes = WindowDetailCaption._activeAttr;
			base.Controls.Add(this._closeButton);
			base.Controls.Add(this._hideButton);
			base.CreateButtons();
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0002004F File Offset: 0x0001F04F
		protected override void UpdateAutoHideImage()
		{
			if (this._pinnedImage)
			{
				this._hideButton.ImageIndexEnabled = 6;
			}
			else
			{
				this._hideButton.ImageIndexEnabled = 5;
			}
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x00020074 File Offset: 0x0001F074
		protected override void UpdateMaximizeImage()
		{
			if (this._showCloseButton)
			{
				this._closeButton.ImageAttributes = WindowDetailCaption._activeAttr;
			}
			else
			{
				this._closeButton.ImageAttributes = WindowDetailCaption._inactiveAttr;
			}
			if (this._showHideButton && !this._ignoreHideButton)
			{
				this._hideButton.ImageAttributes = WindowDetailCaption._activeAttr;
			}
			else
			{
				this._hideButton.ImageAttributes = WindowDetailCaption._inactiveAttr;
			}
			if (this._maxButton != null)
			{
				if (this._maxInterface.IsMaximizeAvailable())
				{
					this._maxButton.ImageAttributes = WindowDetailCaption._activeAttr;
				}
				else
				{
					this._maxButton.ImageAttributes = WindowDetailCaption._inactiveAttr;
				}
				bool flag = this._maxInterface.IsWindowMaximized(base.ParentWindow);
				if (this._maxInterface.Direction == Direction.Vertical)
				{
					if (flag)
					{
						this._maxButton.ImageIndexEnabled = 4;
					}
					else
					{
						this._maxButton.ImageIndexEnabled = 3;
					}
				}
				else if (flag)
				{
					this._maxButton.ImageIndexEnabled = 2;
				}
				else
				{
					this._maxButton.ImageIndexEnabled = 1;
				}
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x00020174 File Offset: 0x0001F174
		protected override void RecalculateButtons()
		{
			if (this._dockLeft)
			{
				if (this.Dock != DockStyle.Left)
				{
					this.RemovedFromParent(base.ParentWindow);
					this.Dock = DockStyle.Left;
					this.AddedToParent(base.ParentWindow);
				}
				int num = 3;
				this._closeButton.Location = new Point(2, num);
				this._closeButton.Anchor = AnchorStyles.Top;
				this._closeButton.Show();
				num += 14;
				this._hideButton.Location = new Point(2, num);
				this._hideButton.Anchor = AnchorStyles.Top;
				this._hideButton.Show();
				num += 14;
				if (this._maxButton != null)
				{
					this._maxButton.Location = new Point(2, num);
					this._maxButton.Anchor = AnchorStyles.Top;
				}
			}
			else
			{
				if (this.Dock != DockStyle.Top)
				{
					this.RemovedFromParent(base.ParentWindow);
					this.Dock = DockStyle.Top;
					this.AddedToParent(base.ParentWindow);
				}
				Size clientSize = base.ClientSize;
				int num2 = 3;
				this._closeButton.Location = new Point(clientSize.Width - num2 - 12, 2);
				this._closeButton.Anchor = AnchorStyles.Right;
				this._closeButton.Show();
				num2 += 14;
				this._hideButton.Location = new Point(clientSize.Width - num2 - 12, 2);
				this._hideButton.Anchor = AnchorStyles.Right;
				this._hideButton.Show();
				num2 += 14;
				if (this._maxButton != null)
				{
					this._maxButton.Location = new Point(clientSize.Width - num2 - 12, 2);
					this._maxButton.Anchor = AnchorStyles.Right;
				}
			}
			this.UpdateMaximizeImage();
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00020318 File Offset: 0x0001F318
		protected override void OnPaint(PaintEventArgs e)
		{
			Size clientSize = base.ClientSize;
			Point[] array = new Point[4];
			Point[] array2 = new Point[4];
			if (this._dockLeft)
			{
				int y = clientSize.Height - 3 - 1;
				int num = 7;
				int y2 = 3 + this._buttonOffset;
				array[3].X = (array[2].X = (array[0].X = 5));
				array[2].Y = (array[1].Y = (array[0].Y = y2));
				array[1].X = 6;
				array[3].Y = y;
				array2[2].X = (array2[1].X = (array2[0].X = num));
				array2[3].Y = (array2[2].Y = (array2[1].Y = y));
				array2[0].Y = y2;
				array2[3].X = num - 1;
			}
			else
			{
				int y3 = 7;
				int x = clientSize.Width - (3 + this._buttonOffset);
				array[3].X = (array[2].X = (array[0].X = 3));
				array[1].Y = (array[2].Y = (array[0].Y = 5));
				array[1].X = x;
				array[3].Y = 6;
				array2[2].X = (array2[1].X = (array2[0].X = x));
				array2[3].Y = (array2[2].Y = (array2[1].Y = y3));
				array2[0].Y = 5;
				array2[3].X = 3;
			}
			using (Pen pen = new Pen(ControlPaint.LightLight(this._manager.BackColor)))
			{
				using (Pen pen2 = new Pen(ControlPaint.Dark(this._manager.BackColor)))
				{
					e.Graphics.DrawLine(pen, array[0], array[1]);
					e.Graphics.DrawLine(pen, array[2], array[3]);
					e.Graphics.DrawLine(pen2, array2[0], array2[1]);
					e.Graphics.DrawLine(pen2, array2[2], array2[3]);
					if (this._dockLeft)
					{
						for (int i = 0; i < 4; i++)
						{
							Point[] array3 = array;
							int num2 = i;
							array3[num2].X = array3[num2].X + 4;
							Point[] array4 = array2;
							int num3 = i;
							array4[num3].X = array4[num3].X + 4;
						}
					}
					else
					{
						for (int j = 0; j < 4; j++)
						{
							Point[] array5 = array;
							int num4 = j;
							array5[num4].Y = array5[num4].Y + 4;
							Point[] array6 = array2;
							int num5 = j;
							array6[num5].Y = array6[num5].Y + 4;
						}
					}
					e.Graphics.DrawLine(pen, array[0], array[1]);
					e.Graphics.DrawLine(pen, array[2], array[3]);
					e.Graphics.DrawLine(pen2, array2[0], array2[1]);
					e.Graphics.DrawLine(pen2, array2[2], array2[3]);
				}
			}
			base.OnPaint(e);
		}

		// Token: 0x0400028A RID: 650
		protected const int _inset = 3;

		// Token: 0x0400028B RID: 651
		protected const int _offset = 5;

		// Token: 0x0400028C RID: 652
		protected const int _fixedLength = 14;

		// Token: 0x0400028D RID: 653
		protected const int _imageWidth = 10;

		// Token: 0x0400028E RID: 654
		protected const int _imageHeight = 10;

		// Token: 0x0400028F RID: 655
		protected const int _buttonWidth = 12;

		// Token: 0x04000290 RID: 656
		protected const int _buttonHeight = 12;

		// Token: 0x04000291 RID: 657
		protected const int _insetButton = 2;

		// Token: 0x04000292 RID: 658
		protected bool _dockLeft;

		// Token: 0x04000293 RID: 659
		protected int _buttonOffset;

		// Token: 0x02000078 RID: 120
		protected enum ImageIndex
		{
			// Token: 0x04000295 RID: 661
			Close,
			// Token: 0x04000296 RID: 662
			EnabledHorizontalMax,
			// Token: 0x04000297 RID: 663
			EnabledHorizontalMin,
			// Token: 0x04000298 RID: 664
			EnabledVerticalMax,
			// Token: 0x04000299 RID: 665
			EnabledVerticalMin,
			// Token: 0x0400029A RID: 666
			AutoHide,
			// Token: 0x0400029B RID: 667
			AutoShow
		}
	}
}
