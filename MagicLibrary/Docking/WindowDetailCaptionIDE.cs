using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using Crownwood.Magic.Common;
using Crownwood.Magic.Controls;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000079 RID: 121
	public class WindowDetailCaptionIDE : WindowDetailCaption
	{
		// Token: 0x0600069D RID: 1693 RVA: 0x0002078C File Offset: 0x0001F78C
		static WindowDetailCaptionIDE()
		{
			WindowDetailCaption._images = ResourceHelper.LoadBitmapStrip(Type.GetType("Crownwood.Magic.Docking.WindowDetailCaptionIDE"), "Crownwood.Magic.Resources.ImagesCaptionIDE.bmp", new Size(12, 11), new Point(0, 0));
		}

		// Token: 0x0600069E RID: 1694 RVA: 0x000207B7 File Offset: 0x0001F7B7
		public WindowDetailCaptionIDE(DockingManager manager, EventHandler closeHandler, EventHandler restoreHandler, EventHandler invertAutoHideHandler, ContextHandler contextHandler) : base(manager, new Size(WindowDetailCaptionIDE._fixedLength, WindowDetailCaptionIDE._fixedLength), closeHandler, restoreHandler, invertAutoHideHandler, contextHandler)
		{
			this.UpdateCaptionHeight(manager.CaptionFont);
		}

		// Token: 0x0600069F RID: 1695 RVA: 0x000207E4 File Offset: 0x0001F7E4
		public override void PropogateNameValue(PropogateName name, object value)
		{
			base.PropogateNameValue(name, value);
			switch (name)
			{
			case PropogateName.ActiveTextColor:
			case PropogateName.InactiveTextColor:
				this.DefineButtonRemapping();
				base.Invalidate();
				break;
			case PropogateName.CaptionFont:
				this.UpdateCaptionHeight((Font)value);
				break;
			}
		}

		// Token: 0x060006A0 RID: 1696 RVA: 0x00020835 File Offset: 0x0001F835
		public override void WindowGotFocus()
		{
			this.SetButtonState();
			base.Invalidate();
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00020843 File Offset: 0x0001F843
		public override void WindowLostFocus()
		{
			this.SetButtonState();
			base.Invalidate();
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00020851 File Offset: 0x0001F851
		public override void NotifyFullTitleText(string title)
		{
			this.Text = title;
			base.Invalidate();
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x00020860 File Offset: 0x0001F860
		public override void ParentStateChanged(State newState)
		{
			this._ignoreHideButton = (this._parentWindow.State == State.Floating);
			this.Dock = DockStyle.Top;
			this.RecalculateButtons();
			base.Invalidate();
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x0002088C File Offset: 0x0001F88C
		public override void RemovedFromParent(Window parent)
		{
			if (parent != null)
			{
				Size minimalSize = parent.MinimalSize;
				minimalSize.Height -= WindowDetailCaptionIDE._fixedLength;
				minimalSize.Width -= WindowDetailCaptionIDE._fixedLength;
				parent.MinimalSize = minimalSize;
			}
		}

		// Token: 0x060006A5 RID: 1701 RVA: 0x000208D0 File Offset: 0x0001F8D0
		protected override void DefineButtonRemapping()
		{
			ColorMap colorMap = new ColorMap();
			ColorMap colorMap2 = new ColorMap();
			colorMap.OldColor = Color.Black;
			colorMap.NewColor = this._manager.ActiveTextColor;
			colorMap2.OldColor = Color.Black;
			colorMap2.NewColor = this._manager.InactiveTextColor;
			WindowDetailCaption._activeAttr.SetRemapTable(new ColorMap[]
			{
				colorMap
			}, ColorAdjustType.Bitmap);
			WindowDetailCaption._inactiveAttr.SetRemapTable(new ColorMap[]
			{
				colorMap2
			}, ColorAdjustType.Bitmap);
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00020950 File Offset: 0x0001F950
		public override void AddedToParent(Window parent)
		{
			if (parent != null)
			{
				Size minimalSize = parent.MinimalSize;
				minimalSize.Height += WindowDetailCaptionIDE._fixedLength;
				minimalSize.Width += WindowDetailCaptionIDE._fixedLength;
				parent.MinimalSize = minimalSize;
			}
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00020994 File Offset: 0x0001F994
		protected override void OnAddMaximizeInterface()
		{
			if (this._maxButton != null)
			{
				this._maxButton.Size = new Size(14, 13);
				this._maxButton.BorderWidth = 1;
				this._maxButton.BackColor = this.BackColor;
				this._maxButton.ImageAttributes = WindowDetailCaption._inactiveAttr;
				this.SetButtonState();
			}
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x000209F0 File Offset: 0x0001F9F0
		protected override void UpdateAutoHideImage()
		{
			if (this._pinnedImage)
			{
				this._hideButton.ImageIndexEnabled = 4;
			}
			else
			{
				this._hideButton.ImageIndexEnabled = 3;
			}
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x00020A14 File Offset: 0x0001FA14
		protected override void UpdateMaximizeImage()
		{
			if (this._maxButton != null && this._maxInterface != null)
			{
				if (!this._maxInterface.IsMaximizeAvailable())
				{
					if (this._maxButton.Visible)
					{
						this._maxButton.Hide();
					}
				}
				else
				{
					bool flag = this._maxInterface.IsWindowMaximized(base.ParentWindow);
					if (!this._maxButton.Visible)
					{
						this._maxButton.Show();
					}
					if (flag)
					{
						this._maxButton.ImageIndexEnabled = 2;
					}
					else
					{
						this._maxButton.ImageIndexEnabled = 1;
					}
				}
			}
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00020AA4 File Offset: 0x0001FAA4
		protected void SetButtonState()
		{
			if (base.ParentWindow != null)
			{
				if (base.ParentWindow.ContainsFocus)
				{
					if (this._closeButton.BackColor != this._manager.ActiveColor)
					{
						this._closeButton.BackColor = this._manager.ActiveColor;
						this._closeButton.ImageAttributes = WindowDetailCaption._activeAttr;
						this._closeButton.Invalidate();
					}
					if (this._hideButton != null && this._hideButton.BackColor != this._manager.ActiveColor)
					{
						this._hideButton.BackColor = this._manager.ActiveColor;
						this._hideButton.ImageAttributes = WindowDetailCaption._activeAttr;
						this._hideButton.Invalidate();
					}
					if (this._maxButton != null && this._maxButton.BackColor != this._manager.ActiveColor)
					{
						this._maxButton.BackColor = this._manager.ActiveColor;
						this._maxButton.ImageAttributes = WindowDetailCaption._activeAttr;
						this._maxButton.Invalidate();
					}
				}
				else
				{
					if (this._closeButton.BackColor != this.BackColor)
					{
						this._closeButton.BackColor = this.BackColor;
						this._closeButton.ImageAttributes = WindowDetailCaption._inactiveAttr;
						this._closeButton.Invalidate();
					}
					if (this._hideButton != null && this._hideButton.BackColor != this.BackColor)
					{
						this._hideButton.BackColor = this.BackColor;
						this._hideButton.ImageAttributes = WindowDetailCaption._inactiveAttr;
						this._hideButton.Invalidate();
					}
					if (this._maxButton != null && this._maxButton.BackColor != this.BackColor)
					{
						this._maxButton.BackColor = this.BackColor;
						this._maxButton.ImageAttributes = WindowDetailCaption._inactiveAttr;
						this._maxButton.Invalidate();
					}
				}
			}
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x00020CA8 File Offset: 0x0001FCA8
		protected override void RecalculateButtons()
		{
			int num = base.Width - 14 - 3;
			int y = (WindowDetailCaptionIDE._fixedLength - 6 - 13) / 2 + 3;
			if (this._showCloseButton)
			{
				this._closeButton.Location = new Point(num, y);
				this._closeButton.Size = new Size(14, 13);
				this._closeButton.BorderWidth = 1;
				this._closeButton.Anchor = AnchorStyles.Right;
				this._closeButton.Show();
				num -= 14;
			}
			else
			{
				this._closeButton.Hide();
			}
			if (this._showHideButton && !this._ignoreHideButton)
			{
				this._hideButton.Location = new Point(num, y);
				this._hideButton.Size = new Size(14, 13);
				this._hideButton.BorderWidth = 1;
				this._hideButton.Anchor = AnchorStyles.Right;
				this._hideButton.Show();
				num -= 14;
				this.UpdateAutoHideImage();
			}
			else
			{
				this._hideButton.Hide();
			}
			if (this._maxButton != null)
			{
				this._maxButton.Location = new Point(num, y);
				this._maxButton.Size = new Size(14, 13);
				this._maxButton.BorderWidth = 1;
				this._maxButton.Anchor = AnchorStyles.Right;
				num -= 14;
				this.UpdateMaximizeImage();
			}
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00020DF8 File Offset: 0x0001FDF8
		protected override void CreateButtons()
		{
			this._closeButton = new InertButton(WindowDetailCaption._images, 0);
			this._hideButton = new InertButton(WindowDetailCaption._images, 3);
			this._closeButton.Size = new Size(14, 13);
			this._hideButton.Size = new Size(14, 13);
			this._closeButton.Anchor = AnchorStyles.Right;
			this._hideButton.Anchor = AnchorStyles.Right;
			this._closeButton.Location = new Point(WindowDetailCaptionIDE._fixedLength - 14 - 3, (WindowDetailCaptionIDE._fixedLength - 6 - 13) / 2 + 3);
			this._hideButton.Location = new Point(WindowDetailCaptionIDE._fixedLength - 22, (WindowDetailCaptionIDE._fixedLength - 6 - 13) / 2 + 3);
			this._closeButton.BorderWidth = 1;
			this._hideButton.BorderWidth = 1;
			this._closeButton.BackColor = this.BackColor;
			this._closeButton.ImageAttributes = WindowDetailCaption._inactiveAttr;
			this._hideButton.BackColor = this.BackColor;
			this._hideButton.ImageAttributes = WindowDetailCaption._inactiveAttr;
			base.Controls.Add(this._closeButton);
			base.Controls.Add(this._hideButton);
			base.CreateButtons();
		}

		// Token: 0x060006AD RID: 1709 RVA: 0x00020F38 File Offset: 0x0001FF38
		protected void UpdateCaptionHeight(Font captionFont)
		{
			WindowDetailCaptionIDE._fixedLength = (int)captionFont.GetHeight() + 12;
			int num = 26;
			if (WindowDetailCaptionIDE._fixedLength < num)
			{
				WindowDetailCaptionIDE._fixedLength = num;
			}
			base.Size = new Size(WindowDetailCaptionIDE._fixedLength, WindowDetailCaptionIDE._fixedLength);
			this.RecalculateButtons();
			base.Invalidate();
		}

		// Token: 0x060006AE RID: 1710 RVA: 0x00020F86 File Offset: 0x0001FF86
		protected override void OnPaintBackground(PaintEventArgs e)
		{
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x00020F8C File Offset: 0x0001FF8C
		protected override void OnPaint(PaintEventArgs e)
		{
			bool flag = false;
			if (base.ParentWindow != null)
			{
				flag = base.ParentWindow.ContainsFocus;
			}
			this.UpdateMaximizeImage();
			this.SetButtonState();
			Size clientSize = base.ClientSize;
			int width = clientSize.Width;
			int num = clientSize.Height - 6;
			Rectangle rectangle = new Rectangle(0, 3, width, num - 3 + 1);
			using (SolidBrush solidBrush = new SolidBrush(this.BackColor))
			{
				using (SolidBrush solidBrush2 = new SolidBrush(this._manager.ActiveColor))
				{
					using (SolidBrush solidBrush3 = new SolidBrush(this._manager.ActiveTextColor))
					{
						using (SolidBrush solidBrush4 = new SolidBrush(this._manager.InactiveTextColor))
						{
							if (flag)
							{
								e.Graphics.FillRectangle(solidBrush, e.ClipRectangle);
								e.Graphics.FillRectangle(solidBrush2, rectangle);
								rectangle.X += 3;
								rectangle.Y++;
								rectangle.Height -= 2;
								rectangle.Width -= this._closeButton.Width + 3;
								if (this._maxButton != null && this._maxButton.Visible)
								{
									rectangle.Width -= this._closeButton.Width;
								}
								e.Graphics.DrawString(this.Text, this._manager.CaptionFont, solidBrush3, rectangle);
							}
							else
							{
								e.Graphics.FillRectangle(solidBrush, e.ClipRectangle);
								using (Pen pen = new Pen(ControlPaint.LightLight(this._manager.InactiveTextColor)))
								{
									e.Graphics.DrawLine(pen, 1, 3, width - 2, 3);
									e.Graphics.DrawLine(pen, 1, num, width - 2, num);
									e.Graphics.DrawLine(pen, 0, 4, 0, num - 1);
									e.Graphics.DrawLine(pen, width - 1, 4, width - 1, num - 1);
									rectangle.X += 3;
									rectangle.Y++;
									rectangle.Height -= 2;
									rectangle.Width -= this._closeButton.Width + 3;
									if (this._maxButton != null && this._maxButton.Visible)
									{
										rectangle.Width -= this._maxButton.Width;
									}
									e.Graphics.DrawString(this.Text, this._manager.CaptionFont, solidBrush4, rectangle);
								}
							}
						}
					}
				}
			}
			base.OnPaint(e);
			this._closeButton.Refresh();
		}

		// Token: 0x0400029C RID: 668
		protected const int _yInset = 3;

		// Token: 0x0400029D RID: 669
		protected const int _yInsetExtra = 3;

		// Token: 0x0400029E RID: 670
		protected const int _imageWidth = 12;

		// Token: 0x0400029F RID: 671
		protected const int _imageHeight = 11;

		// Token: 0x040002A0 RID: 672
		protected const int _buttonWidth = 14;

		// Token: 0x040002A1 RID: 673
		protected const int _buttonHeight = 13;

		// Token: 0x040002A2 RID: 674
		protected const int _buttonSpacer = 3;

		// Token: 0x040002A3 RID: 675
		protected static int _fixedLength;

		// Token: 0x0200007A RID: 122
		protected enum ImageIndex
		{
			// Token: 0x040002A5 RID: 677
			Close,
			// Token: 0x040002A6 RID: 678
			EnabledVerticalMax,
			// Token: 0x040002A7 RID: 679
			EnabledVerticalMin,
			// Token: 0x040002A8 RID: 680
			AutoHide,
			// Token: 0x040002A9 RID: 681
			AutoShow
		}
	}
}
