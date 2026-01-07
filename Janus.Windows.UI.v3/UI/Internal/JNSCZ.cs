using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.EditControls;
using Janus.Windows.UI.CommandBars;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x020000B6 RID: 182
	internal class JNSCZ : Control, JNSY, JNSAO
	{
		// Token: 0x060015C5 RID: 5573 RVA: 0x000891A0 File Offset: 0x000873A0
		internal JNSCZ(UICommandCollection commands, JNSE parentItem, JNSY owner, UIPopupSettings baseSettings, bool holdMessages)
		{
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
			base.SetStyle(ControlStyles.ContainerControl, true);
			base.SetStyle(ControlStyles.Selectable, false);
			this.n = holdMessages;
			this.a = commands;
			this.a = parentItem;
			if (parentItem != null)
			{
				this.c(parentItem.a.k());
			}
			this.a = new JNSCE(this);
			this.a = owner;
			if (parentItem != null)
			{
				this.a.SelectedCommand = parentItem.a;
			}
			if (this.a is UICommandBar)
			{
				this.b = ((UICommandBar)this.a).d;
				if (holdMessages && this.v().ShowFullMenuDelay > 0)
				{
					this.g = this.v().ShowFullMenuDelay;
					this.k = true;
				}
				this.r = this.v().ShowShadowUnderMenus;
				this.v = this.v().UseMnemonic;
			}
			else if (owner is JNSCZ)
			{
				this.e = ((JNSCZ)this.a).e;
				this.r = ((JNSCZ)this.a).r;
				this.v = ((JNSCZ)this.a).v;
			}
			else if (this.a is UIContextMenu)
			{
				this.r = ((UIContextMenu)this.a).q();
				if (holdMessages && this.v() != null && this.v().ShowFullMenuDelay > 0)
				{
					this.g = this.v().ShowFullMenuDelay;
					this.k = true;
				}
				this.v = ((UIContextMenu)this.a).UseMnemonic;
			}
			if (this.g <= 0)
			{
				this.l = false;
			}
			this.a = baseSettings;
			this.a = this.a.RealStyle;
			this.a = this.a.Office2007ColorScheme;
			this.a = this.a.Office2007CustomColor;
			if (this.G())
			{
				this.a.ImageAreaFormatStyle.BackgroundGradientMode = BackgroundGradientMode.Horizontal;
				this.a.InfrequentItemsFormatStyle.BackgroundGradientMode = BackgroundGradientMode.Horizontal;
			}
			if (baseSettings.StateStyles.FormatStyle.ForeColor.IsEmpty)
			{
				baseSettings.StateStyles.FormatStyle.ForeColor = JNSBD.a(ColorName.ControlText, this.a);
			}
			if (holdMessages)
			{
				this.a = this.a.RealAnimation;
			}
			else
			{
				this.a = DropDownAnimation.None;
			}
			this.q = this.a.UseSmallImages;
			this.Font = this.a.StateStyles.FormatStyle.a(this.a.Font);
			this.s = this.a.CanUseThemes;
			if (this.v() != null)
			{
				this.a = this.v().o();
			}
			if (!this.s || this.G())
			{
				if (this.a != VisualStyle.Standard)
				{
					this.b = new Size(1, 1);
				}
				else
				{
					this.b = new Size(2, 2);
				}
			}
			else
			{
				this.b = new Size(3, 3);
			}
			this.a();
		}

		// Token: 0x060015C6 RID: 5574 RVA: 0x000895D0 File Offset: 0x000877D0
		private void a()
		{
			foreach (object obj in this.a)
			{
				UICommand uicommand = (UICommand)obj;
				uicommand.a(new EventHandler(this.b));
			}
		}

		// Token: 0x060015C7 RID: 5575 RVA: 0x00089634 File Offset: 0x00087834
		private void b()
		{
			foreach (object obj in this.a)
			{
				UICommand uicommand = (UICommand)obj;
				uicommand.b(new EventHandler(this.b));
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x060015C8 RID: 5576 RVA: 0x00089698 File Offset: 0x00087898
		Control JNSAO.Control
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x060015C9 RID: 5577 RVA: 0x0008969B File Offset: 0x0008789B
		JNSCE JNSAO.LayoutItems
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x060015CA RID: 5578 RVA: 0x000896A3 File Offset: 0x000878A3
		// (set) Token: 0x060015CB RID: 5579 RVA: 0x000896AB File Offset: 0x000878AB
		UICommand JNSAO.SelectedCommand
		{
			get
			{
				return this.n();
			}
			set
			{
				this.b(value);
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x060015CC RID: 5580 RVA: 0x000896B4 File Offset: 0x000878B4
		// (set) Token: 0x060015CD RID: 5581 RVA: 0x000896C1 File Offset: 0x000878C1
		Point JNSY.MousePoint
		{
			get
			{
				return this.a.MousePoint;
			}
			set
			{
				this.a.MousePoint = value;
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x060015CE RID: 5582 RVA: 0x000896CF File Offset: 0x000878CF
		Size JNSY.LargeImageSize
		{
			get
			{
				if (this.a != null)
				{
					return this.a.LargeImageSize;
				}
				return Size.Empty;
			}
		}

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x060015CF RID: 5583 RVA: 0x000896EA File Offset: 0x000878EA
		Size JNSY.SmallImageSize
		{
			get
			{
				if (this.a != null)
				{
					return this.a.SmallImageSize;
				}
				return Size.Empty;
			}
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x060015D0 RID: 5584 RVA: 0x00089705 File Offset: 0x00087905
		bool JNSY.UseSmallImages
		{
			get
			{
				return this.a == null || this.a.UseSmallImages;
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x060015D1 RID: 5585 RVA: 0x0008971C File Offset: 0x0008791C
		Form JNSY.FindForm
		{
			get
			{
				return this.a.FindForm;
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x060015D2 RID: 5586 RVA: 0x00089729 File Offset: 0x00087929
		UICommandManager JNSY.CommandManagerOwner
		{
			get
			{
				return this.v();
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x060015D3 RID: 5587 RVA: 0x00089731 File Offset: 0x00087931
		// (set) Token: 0x060015D4 RID: 5588 RVA: 0x00089748 File Offset: 0x00087948
		bool JNSY.ShowInfrequentItems
		{
			get
			{
				return this.a == null || this.a.ShowInfrequentItems;
			}
			set
			{
				if (this.a != null)
				{
					this.a.ShowInfrequentItems = value;
				}
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x060015D5 RID: 5589 RVA: 0x0008975E File Offset: 0x0008795E
		bool JNSY.ShowToolTips
		{
			get
			{
				return this.L();
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x060015D6 RID: 5590 RVA: 0x00089766 File Offset: 0x00087966
		bool JNSY.CanUseThemes
		{
			get
			{
				return this.s;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x060015D7 RID: 5591 RVA: 0x0008976E File Offset: 0x0008796E
		Office2007ColorScheme JNSY.Office2007ColorScheme
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x060015D8 RID: 5592 RVA: 0x00089776 File Offset: 0x00087976
		Color JNSY.Office2007CustomColor
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060015D9 RID: 5593 RVA: 0x00089780 File Offset: 0x00087980
		protected override void Dispose(bool disposing)
		{
			try
			{
				base.AccessibilityNotifyClients(AccessibleEvents.SystemMenuPopupEnd, 0);
			}
			catch
			{
			}
			this.D();
			this.x = true;
			this.K();
			if (this.a != null && this.a.a != null && this.v() != null && !this.v().q)
			{
				this.a.a.an();
			}
			if (base.ContainsFocus && this.v() != null && this.v().z() != null)
			{
				JNSBD.a(this.v().z());
			}
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				control.Resize -= this.a;
				control.MouseMove -= this.a;
				control.LostFocus -= this.c;
			}
			this.DestroyHandle();
			base.Controls.Clear();
			if (this.a != null)
			{
				this.a.DestroyHandle();
				this.a = null;
			}
			if (this.a is JNSCZ)
			{
				((JNSCZ)this.a).a(null);
			}
			else if (this.a != null && this.a.SelectedCommand == this.a.a)
			{
				this.a.SelectedCommand = null;
			}
			else if (this.a is UICommandBar && this.t().K() != null)
			{
				this.t().K().b(null);
			}
			this.b();
			this.D();
			this.F();
			this.C();
			if (this.ChildMenu != null)
			{
				this.ChildMenu = null;
			}
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			if (this.a != null && this.a.FindForm != null && Environment.OSVersion.Version.Major < 6)
			{
				this.a.FindForm.Invalidate();
				this.a.FindForm.Update();
			}
			base.Dispose(disposing);
		}

		// Token: 0x060015DA RID: 5594 RVA: 0x000899CC File Offset: 0x00087BCC
		private Image a(UICommand A_1)
		{
			if (A_1.r() != null)
			{
				return A_1.r();
			}
			ImageList imageList = this.ImageList(A_1);
			if (imageList != null)
			{
				if (this.w() != Janus.Windows.UI.CommandBars.View.SmallIcons)
				{
					if (!this.q)
					{
						goto IL_9D;
					}
				}
				try
				{
					if (A_1.x().Length > 0 && imageList.Images.ContainsKey(A_1.x()))
					{
						return imageList.Images[A_1.x()];
					}
					if (A_1.w() >= 0 && A_1.w() < imageList.Images.Count)
					{
						return imageList.Images[A_1.w()];
					}
					goto IL_109;
				}
				catch
				{
					return null;
				}
				try
				{
					IL_9D:
					if (A_1.F().Length > 0 && imageList.Images.ContainsKey(A_1.F()))
					{
						return imageList.Images[A_1.F()];
					}
					if (A_1.E() >= 0 && A_1.E() < imageList.Images.Count)
					{
						return imageList.Images[A_1.E()];
					}
				}
				catch
				{
					return null;
				}
			}
			IL_109:
			return null;
		}

		// Token: 0x060015DB RID: 5595 RVA: 0x00089B04 File Offset: 0x00087D04
		private UIFormatStyle a(JNSD A_1, UIFormatStyle A_2)
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle(A_2);
			if (A_1.d() && A_1.c())
			{
				uiformatStyle = uiformatStyle.a(this.a.StateStyles.PressedFormatStyle);
			}
			else if (A_1.d())
			{
				uiformatStyle = uiformatStyle.a(this.a.StateStyles.SelectedFormatStyle);
			}
			else if (A_1.c())
			{
				uiformatStyle = uiformatStyle.a(this.a.StateStyles.HotFormatStyle);
			}
			return uiformatStyle;
		}

		// Token: 0x060015DC RID: 5596 RVA: 0x00089B84 File Offset: 0x00087D84
		internal UIFormatStyle a(JNSE A_1, UIFormatStyle A_2, bool A_3, bool A_4, bool A_5, bool A_6, bool A_7)
		{
			UIFormatStyle uiformatStyle = new UIFormatStyle(A_2);
			if (A_5)
			{
				bool a_ = false;
				if (this.a != VisualStyle.Standard || A_7)
				{
					a_ = true;
				}
				uiformatStyle = uiformatStyle.a(this.a.InfrequentItemsFormatStyle, a_);
			}
			if (!A_1.a.ac().FormatStyle.a())
			{
				uiformatStyle = uiformatStyle.a(A_1.a.ac().FormatStyle, A_7);
			}
			if (!A_1.b() && (this.s || this.a != VisualStyle.Standard))
			{
				uiformatStyle = uiformatStyle.a(this.a.StateStyles.DisabledFormatStyle, A_7);
				if (!A_1.a.ac().DisabledFormatStyle.a())
				{
					uiformatStyle = uiformatStyle.a(A_1.a.ac().DisabledFormatStyle, A_7);
				}
			}
			else if (A_6)
			{
				if (A_4 || A_1 == this.b)
				{
					uiformatStyle = uiformatStyle.a(this.a.StateStyles.PressedFormatStyle, A_7);
					if (!A_1.a.ac().PressedFormatStyle.a())
					{
						uiformatStyle = uiformatStyle.a(A_1.a.ac().PressedFormatStyle, A_7);
					}
				}
				else
				{
					uiformatStyle = uiformatStyle.a(this.a.StateStyles.SelectedFormatStyle, A_7);
					if (!A_1.a.ac().SelectedFormatStyle.a())
					{
						uiformatStyle = uiformatStyle.a(A_1.a.ac().SelectedFormatStyle, A_7);
					}
				}
			}
			else if (!this.f && (A_3 || A_4))
			{
				uiformatStyle = uiformatStyle.a(this.a.StateStyles.HotFormatStyle, A_7);
				if (!A_1.a.ac().HotFormatStyle.a())
				{
					uiformatStyle = uiformatStyle.a(A_1.a.ac().HotFormatStyle, A_7);
				}
			}
			return uiformatStyle;
		}

		// Token: 0x060015DD RID: 5597 RVA: 0x00089D70 File Offset: 0x00087F70
		internal Size a(Janus.Windows.UI.CommandBars.View A_1, UICommand A_2)
		{
			if (A_1 != Janus.Windows.UI.CommandBars.View.SmallIcons)
			{
				return this.a.LargeImageSize;
			}
			if (!this.a.SmallImageSize.IsEmpty)
			{
				return this.a.SmallImageSize;
			}
			if (A_2.q() != null)
			{
				return A_2.q().Size;
			}
			if (A_2.r() != null)
			{
				return A_2.r().Size;
			}
			ImageList imageList = this.ImageList(A_2);
			if (imageList != null)
			{
				return imageList.ImageSize;
			}
			return new Size(16, 16);
		}

		// Token: 0x060015DE RID: 5598 RVA: 0x00089DF4 File Offset: 0x00087FF4
		private Size a(Graphics A_1, JNSE A_2, string A_3, UICommand A_4, JNSBW A_5, UIFormatStyle A_6, ref int A_7)
		{
			if (!A_4.ag())
			{
				if (this.m && A_3.Length > 0)
				{
					A_3 += global::a.a("ᒉ");
				}
				int num = 0;
				if (A_3.Length > 0)
				{
					UIFormatStyle uiformatStyle = this.a(A_2, A_6, A_2.d(), A_2.c(), A_2.a.ak(), A_2.a.IsChecked, true);
					if (A_2.a.P() && A_2.a.IsEnabled)
					{
						uiformatStyle.FontBold = TriState.True;
					}
					num = (int)A_5.a(A_1, A_3, uiformatStyle.a(this.Font), 0).Width + 4;
				}
				int num2 = (int)this.Font.GetHeight(A_1);
				if (!this.s || this.G())
				{
					if (this.a == VisualStyle.Standard)
					{
						num2 += 2;
					}
					else
					{
						num2 += 7;
					}
				}
				int num3 = 8;
				if (this.a == VisualStyle.Standard)
				{
					num3 = 6;
				}
				int num4 = 0;
				if (A_4.q() != null)
				{
					this.o = true;
					Size size = this.a(this.w(), A_4);
					num4 = size.Width + num3;
					num += num4;
					if (size.Height + 2 > num2)
					{
						num2 = size.Height + 2;
					}
				}
				else
				{
					Image image = this.a(A_4);
					if (image != null)
					{
						Size size2 = this.a(this.w(), A_4);
						this.o = true;
						num4 = size2.Width + num3;
						num += num4;
						if (size2.Height + 2 > num2)
						{
							num2 = size2.Height + 2;
						}
					}
					else if (A_4.Control == null || A_4.CommandType == CommandType.ColorPickerCommand || A_4.CommandType == CommandType.ControlPopup)
					{
						num += A_7;
					}
				}
				if (A_4.Control != null && A_4.CommandType != CommandType.ControlPopup && A_4.CommandType != CommandType.ColorPickerCommand)
				{
					if (A_4.Control is UIComboBase)
					{
						UIComboBase uicomboBase = (UIComboBase)A_4.Control;
						uicomboBase.UseThemes = this.s;
						uicomboBase.VisualStyle = this.a;
						uicomboBase.a(A_1);
					}
					if (A_4.Control.Height + 2 > num2)
					{
						num2 = A_4.Control.Height + 2;
					}
					num += A_4.Control.Width + 4;
					if (A_4.IsParent)
					{
						num += 17;
					}
				}
				if (A_7 < num4)
				{
					A_7 = num4;
				}
				num2 += 4;
				num += 4;
				if (num2 % 2 != 0)
				{
					num2++;
				}
				if (this.s && !this.G())
				{
					num2 -= 2;
					if (num2 < 20)
					{
						num2 = 20;
					}
				}
				else if (num2 < 24)
				{
					if (this.G())
					{
						num2 = 24;
					}
					else if (num2 < 20)
					{
						num2 = 20;
					}
				}
				return new Size(num, num2);
			}
			if (this.s && !this.G())
			{
				return new Size(0, 8);
			}
			if (this.a == VisualStyle.Standard)
			{
				return new Size(0, 10);
			}
			return new Size(0, 3);
		}

		// Token: 0x060015DF RID: 5599 RVA: 0x0008A0D4 File Offset: 0x000882D4
		private void c()
		{
			Rectangle workingArea = Screen.GetWorkingArea(this.a);
			if (this.d)
			{
				if (workingArea.Bottom - this.a.Bottom < this.a.Top - workingArea.Top)
				{
					this.c = this.a.Top - workingArea.Top;
					if (this.h > 0)
					{
						this.c -= this.h;
					}
				}
				else
				{
					this.c = workingArea.Bottom - this.a.Bottom;
				}
				this.c -= this.b.Height;
				return;
			}
			this.c = workingArea.Height;
			this.c -= this.b.Height;
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x0008A1B0 File Offset: 0x000883B0
		private Point a(Size A_1)
		{
			this.a = this.f;
			Rectangle workingArea = Screen.GetWorkingArea(this.a);
			Point location = this.a.Location;
			if (this.e && !this.d)
			{
				location.X -= this.a.Width;
			}
			if ((this.m || this.u) && this.d)
			{
				location.X = this.a.Right - A_1.Width;
				if (location.X < workingArea.X)
				{
					location.X = workingArea.X;
				}
			}
			if (this.d)
			{
				if (!this.f)
				{
					this.e = false;
					if (location.Y + A_1.Height + this.a.Height > workingArea.Bottom && workingArea.Bottom - this.a.Bottom < this.a.Top - workingArea.Top)
					{
						this.e = true;
					}
				}
				if (!this.e)
				{
					location.Y = this.a.Bottom;
					this.c = workingArea.Bottom - this.a.Bottom;
					if (this.a == null && this.a != VisualStyle.Standard)
					{
						location.Y -= 3;
					}
				}
				else
				{
					if (this.h > 0)
					{
						this.a.Y = this.a.Y - this.h;
					}
					location.Y = this.a.Top - A_1.Height;
					if (location.Y < 0)
					{
						A_1.Height = location.Y;
						location.Y = 0;
					}
					if (this.a == null && this.a != VisualStyle.Standard)
					{
						location.Y += 3;
					}
					if (location.Y < workingArea.Top)
					{
						location.Y = workingArea.Top;
					}
					this.c = this.a.Top - workingArea.Top;
				}
				if (this.a.Left + A_1.Width > workingArea.Right)
				{
					if (this.a is UIContextMenu)
					{
						if (!this.c.IsEmpty)
						{
							location.X = this.a.Right - A_1.Width;
						}
						else
						{
							location.X = this.a.X - A_1.Width;
						}
					}
					else
					{
						location.X = workingArea.Right - A_1.Width;
					}
				}
				this.c -= this.b.Height;
			}
			else
			{
				if (!this.f && location.X + A_1.Width + this.a.Width > workingArea.Right && workingArea.Right - this.a.Right < this.a.X - workingArea.X)
				{
					this.e = true;
				}
				if (!this.e)
				{
					if (this.s && !this.G())
					{
						this.a.X = this.a.X - 3;
					}
					else if (this.a is JNSCZ)
					{
						JNSCZ jnscz = (JNSCZ)this.a;
						if (jnscz.m)
						{
							this.a.X = this.a.X - 3;
						}
					}
					location.X = this.a.Right;
				}
				else
				{
					if (this.s && !this.G())
					{
						this.a.X = this.a.X + 3;
					}
					else if (this.a is JNSCZ)
					{
						JNSCZ jnscz2 = (JNSCZ)this.a;
						if (jnscz2.m)
						{
							this.a.X = this.a.X + 3;
						}
					}
					location.X = this.a.Left - A_1.Width;
					if (location.X < workingArea.Left)
					{
						location.X = workingArea.Left;
					}
				}
				if (this.a.Top + A_1.Height > workingArea.Bottom)
				{
					location.Y = workingArea.Bottom - A_1.Height;
				}
				this.c = workingArea.Height;
				if (location.Y < workingArea.Top)
				{
					location.Y = workingArea.Top;
				}
				this.c -= this.b.Height;
			}
			return location;
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x060015E1 RID: 5601 RVA: 0x0008A654 File Offset: 0x00088854
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.Parent = IntPtr.Zero;
				createParams.Style = int.MinValue;
				createParams.Style |= 67108864;
				createParams.Style |= 33554432;
				createParams.ExStyle += 8;
				createParams.ExStyle += 128;
				if (Environment.OSVersion.Platform != PlatformID.Win32NT)
				{
					createParams.ExStyle += 134217728;
				}
				else if (Environment.OSVersion.Version.Major > 4)
				{
					createParams.ExStyle += 134217728;
				}
				return createParams;
			}
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x0008A708 File Offset: 0x00088908
		private bool a(JNSBI.j A_1)
		{
			Rectangle bounds = base.Bounds;
			if (!this.h && this.f)
			{
				bounds.Height += 13;
			}
			return bounds.Contains(A_1.a, A_1.b) || (this.a is JNSCZ && ((JNSCZ)this.a).a(A_1));
		}

		// Token: 0x060015E3 RID: 5603 RVA: 0x0008A778 File Offset: 0x00088978
		internal JNSCZ a(Point A_1)
		{
			Rectangle clientRectangle = base.ClientRectangle;
			Point pt = base.PointToClient(A_1);
			if (clientRectangle.Contains(pt))
			{
				return this;
			}
			if (this.ChildMenu != null)
			{
				return this.ChildMenu.a(A_1);
			}
			return null;
		}

		// Token: 0x060015E4 RID: 5604 RVA: 0x0008A7B8 File Offset: 0x000889B8
		private bool d()
		{
			JNSBI.b b = default(JNSBI.b);
			JNSBI.a(ref b, IntPtr.Zero, 0U, 0U);
			if (this.b != null && this.b.Count > 0)
			{
				this.f();
				return true;
			}
			if (this.a is UICommandBar)
			{
				UICommandBar uicommandBar = this.t();
				if (uicommandBar.a(CommandCloseReason.Keyboard))
				{
					uicommandBar.a(null);
					if (uicommandBar.I())
					{
						uicommandBar.a(this.a, false, true);
					}
					else
					{
						uicommandBar.a(this.a, false, false);
					}
				}
			}
			else if (this.a is JNSCZ)
			{
				((JNSCZ)this.a).a(CommandCloseReason.Keyboard);
			}
			return true;
		}

		// Token: 0x060015E5 RID: 5605 RVA: 0x0008A868 File Offset: 0x00088A68
		private bool e()
		{
			if (this.m && this.c != null && this.c.a.IsParent && this.c.b())
			{
				JNSBI.b b = default(JNSBI.b);
				JNSBI.a(ref b, IntPtr.Zero, 0U, 0U);
				this.a(this.c, true);
				return true;
			}
			return this.f();
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x0008A8D0 File Offset: 0x00088AD0
		private bool f()
		{
			int num = -1;
			if (this.c != null)
			{
				num = this.c.a - 1;
			}
			if (this.a.Count == 0)
			{
				return false;
			}
			if (num < 0)
			{
				num = this.a.Count - 1;
			}
			int num2 = this.a.Count - 1 - this.f;
			for (int i = num; i >= 0; i--)
			{
				JNSE jnse = (JNSE)this.a.a(i);
				if (!jnse.a.ag())
				{
					if (!jnse.a())
					{
						this.b(null);
						this.e = num;
						if (num < this.b)
						{
							this.P();
						}
						else
						{
							this.i = false;
							if (num <= num2)
							{
								this.b = num;
							}
							else
							{
								this.b = num2 + 1;
							}
							this.R();
						}
					}
					else
					{
						this.b(jnse);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x0008A9AC File Offset: 0x00088BAC
		private bool g()
		{
			int num = 0;
			if (this.c != null)
			{
				num = this.c.a + 1;
			}
			bool flag = false;
			int num2 = this.a.Count;
			if (num2 <= 0)
			{
				return false;
			}
			JNSE jnse = (JNSE)this.a.a(num2 - 1);
			if (jnse.a.ag())
			{
				num2--;
			}
			if (this.c != null)
			{
				num2++;
				flag = true;
			}
			if (num > num2 - 1)
			{
				num = 0;
			}
			for (int i = num; i < num2; i++)
			{
				if (num == num2 - 1 && flag)
				{
					this.c = null;
					this.b = true;
					if (this.a != null)
					{
						this.a.ShowInfrequentItems = true;
					}
					this.R();
					return true;
				}
				JNSE jnse2 = (JNSE)this.a.a(i);
				if (!jnse2.a.ag())
				{
					if (!jnse2.a())
					{
						this.b(null);
						this.e = num;
						if (num < this.b)
						{
							this.i = true;
							this.b = num;
							this.R();
						}
						else
						{
							this.O();
						}
					}
					else
					{
						this.b(jnse2);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x0008AAD4 File Offset: 0x00088CD4
		private bool h()
		{
			if (this.m && this.c != null && this.c.a.IsParent && this.c.b())
			{
				JNSBI.b b = default(JNSBI.b);
				JNSBI.a(ref b, IntPtr.Zero, 0U, 0U);
				this.a(this.c, true);
				return true;
			}
			return this.g();
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x0008AB3C File Offset: 0x00088D3C
		private bool i()
		{
			if (this.ChildMenu != null)
			{
				return false;
			}
			JNSBI.b b = default(JNSBI.b);
			JNSBI.a(ref b, IntPtr.Zero, 0U, 0U);
			if (this.b != null && this.b.Count > 0)
			{
				this.g();
				return true;
			}
			if (this.J() != null && this.c.a.IsParent && this.c.b())
			{
				this.a(this.c, true);
				return true;
			}
			UICommandBar uicommandBar = this.t();
			if (uicommandBar != null)
			{
				if (!uicommandBar.I())
				{
					return false;
				}
				if (uicommandBar.a(CommandCloseReason.Keyboard))
				{
					uicommandBar.a(this.a, true, false);
				}
			}
			return true;
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x0008ABF0 File Offset: 0x00088DF0
		private bool a(IntPtr A_1, Control.ControlCollection A_2)
		{
			foreach (object obj in A_2)
			{
				Control control = (Control)obj;
				if (control.Handle == A_1)
				{
					return true;
				}
				if (JNSBI.a(control.Handle, A_1))
				{
					return true;
				}
				Control control2 = Control.FromHandle(A_1);
				if (control2 != null)
				{
					for (control2 = JNSBD.b(control2); control2 != null; control2 = JNSBD.b(control2))
					{
						if (control2 == control)
						{
							return true;
						}
					}
				}
				if (control is JNSZ)
				{
					if (((JNSZ)control).DropWindowHandle == A_1)
					{
						return true;
					}
					if (JNSBI.a(((JNSZ)control).DropWindowHandle, A_1))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x0008ACCC File Offset: 0x00088ECC
		private UICommand a(Control A_1, ref bool A_2)
		{
			foreach (object obj in this.a)
			{
				JNSE jnse = (JNSE)obj;
				UICommand uicommand = jnse.a;
				if (uicommand != null && uicommand.R() && uicommand.Control != null)
				{
					if (uicommand.Control == A_1)
					{
						return uicommand;
					}
					if (JNSBI.a(uicommand.Control.Handle, A_1.Handle))
					{
						return uicommand;
					}
					if (uicommand.Control is JNSZ)
					{
						JNSZ jnsz = (JNSZ)uicommand.Control;
						if (jnsz.DropWindowHandle == A_1.Handle)
						{
							A_2 = true;
							return uicommand;
						}
						if (JNSBI.a(jnsz.DropWindowHandle, A_1.Handle))
						{
							return uicommand;
						}
					}
					for (Control control = JNSBD.b(A_1); control != null; control = JNSBD.b(control))
					{
						if (control == uicommand.Control)
						{
							return uicommand;
						}
					}
				}
			}
			if (this.a != null && this.a.a != null && (this.a.a.CommandType == CommandType.ControlPopup || this.a.a.CommandType == CommandType.ColorPickerCommand) && this.a.a.Control == A_1)
			{
				return this.a.a;
			}
			return null;
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x0008AE54 File Offset: 0x00089054
		private bool a(IntPtr A_1)
		{
			if (this.a is JNSCZ)
			{
				JNSCZ jnscz = (JNSCZ)this.a;
				while (jnscz != null)
				{
					if (jnscz.Handle == A_1)
					{
						return true;
					}
					if (jnscz.a is JNSCZ)
					{
						jnscz = (JNSCZ)jnscz.a;
					}
					else
					{
						jnscz = null;
					}
				}
			}
			return false;
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x0008AEB0 File Offset: 0x000890B0
		private bool j()
		{
			for (JNSY jnsy = this.a; jnsy != null; jnsy = ((JNSCZ)jnsy).a)
			{
				if (jnsy is UIContextMenu)
				{
					return true;
				}
				if (!(jnsy is JNSCZ))
				{
					return false;
				}
			}
			return false;
		}

		// Token: 0x060015EE RID: 5614 RVA: 0x0008AEEC File Offset: 0x000890EC
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessMnemonic(char charCode)
		{
			return base.ProcessMnemonic(charCode);
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x0008AEF8 File Offset: 0x000890F8
		private void k()
		{
			JNSBI.b b = default(JNSBI.b);
			bool flag = false;
			JNSBI.j a_ = default(JNSBI.j);
			bool flag2 = false;
			bool flag3 = false;
			while (!this.x)
			{
				if (JNSBI.a())
				{
					while (!this.x && JNSBI.a(ref b, 0, 0U, 0U, 0U))
					{
						bool flag4 = false;
						int width = this.d.Width;
						int height = this.d.Height;
						int num = b.a;
						Point position;
						switch (num)
						{
						case 161:
						case 164:
						case 167:
						case 171:
							goto IL_44F;
						case 162:
						case 163:
						case 165:
						case 166:
						case 168:
						case 169:
						case 172:
							goto IL_256;
						case 170:
							break;
						default:
							switch (num)
							{
							case 256:
								break;
							case 257:
							case 261:
								if (!this.a(b.a, base.Controls))
								{
									flag4 = true;
								}
								this.a.MousePoint = Cursor.Position;
								goto IL_AD8;
							case 258:
							case 262:
								flag4 = false;
								flag3 = false;
								if (!this.a(b.a, base.Controls))
								{
									flag3 = true;
									goto IL_AD8;
								}
								goto IL_AD8;
							case 259:
								goto IL_AD8;
							case 260:
								if ((int)b.b == 18)
								{
									this.x = true;
									flag4 = true;
									goto IL_AD8;
								}
								if (this.a(b.a, base.Controls))
								{
									goto IL_AD8;
								}
								b.a = 256;
								break;
							default:
								switch (num)
								{
								case 512:
								{
									if ((this.v() != null && this.B) || base.IsDisposed || !(b.a != base.Handle))
									{
										goto IL_AD8;
									}
									position = Cursor.Position;
									Point pt = base.PointToClient(position);
									if (base.ClientRectangle.Contains(pt))
									{
										JNSE jnse = this.a(pt.X, pt.Y);
										if (jnse != null && (!jnse.b() || jnse.a.ag()))
										{
											jnse = null;
										}
										if (jnse == this.J())
										{
											goto IL_AD8;
										}
										this.b(jnse);
										if (jnse != null && (this.ChildMenu == null || this.ChildMenu.a != jnse))
										{
											this.B();
											goto IL_AD8;
										}
										goto IL_AD8;
									}
									else
									{
										if (!this.j())
										{
											goto IL_AD8;
										}
										SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
										securityPermission.Assert();
										Control control = null;
										try
										{
											control = Control.FromHandle(b.a);
										}
										finally
										{
											CodeAccessPermission.RevertAssert();
										}
										if (control is JNSCZ)
										{
											goto IL_AD8;
										}
										if (this.t)
										{
											this.b(null);
											this.t = false;
										}
										UIContextMenu uicontextMenu = this.a as UIContextMenu;
										if (uicontextMenu != null && uicontextMenu.SourceControl != control)
										{
											if (this.w)
											{
												flag4 = true;
											}
											this.w = true;
											goto IL_AD8;
										}
										goto IL_AD8;
									}
									break;
								}
								case 513:
								case 516:
								case 519:
								case 523:
									goto IL_44F;
								case 514:
								case 515:
								case 517:
								case 518:
								case 520:
								case 521:
								case 524:
									goto IL_256;
								case 522:
									goto IL_AD8;
								default:
									goto IL_AD8;
								}
								break;
							}
							this.p = false;
							flag3 = false;
							if (!this.a(b.a, base.Controls))
							{
								flag4 = true;
								flag3 = true;
								int num2 = (int)b.b;
								if (num2 <= 13)
								{
									if (num2 != 9)
									{
										if (num2 == 13)
										{
											if (this.J() == null)
											{
												break;
											}
											if (this.J().b())
											{
												if (this.J().a.Control != null && this.J().a.R())
												{
													JNSBD.a(this.J().a.Control);
													break;
												}
												if (this.ChildMenu == null && this.J().a.IsParent && this.J().b() && !this.J().a.ag())
												{
													JNSBI.b b2 = default(JNSBI.b);
													JNSBI.a(ref b2, IntPtr.Zero, 0U, 0U);
													flag4 = false;
													flag = true;
													this.a(this.J(), true);
													break;
												}
												JNSBI.b b3 = default(JNSBI.b);
												JNSBI.a(ref b3, IntPtr.Zero, 0U, 0U);
												flag4 = false;
												flag = true;
												this.D();
												this.J().a.ar();
												if (this.t() != null && this.t().CommandManager != null)
												{
													this.t().CommandManager.d(null);
													break;
												}
												break;
											}
											else
											{
												if (!this.a(CommandCloseReason.Keyboard))
												{
													break;
												}
												this.x = true;
												if (this.t() != null)
												{
													this.t().CommandManager.d(null);
													break;
												}
												break;
											}
										}
									}
									else
									{
										if (Control.ModifierKeys == Keys.Control && this.v() != null)
										{
											JNSBI.b b4 = default(JNSBI.b);
											JNSBI.a(ref b4, IntPtr.Zero, 0U, 0U);
											this.v().L();
											flag4 = false;
											flag = true;
											break;
										}
										this.a.MousePoint = Cursor.Position;
										this.h();
										break;
									}
								}
								else if (num2 != 27)
								{
									switch (num2)
									{
									case 37:
										this.a.MousePoint = Cursor.Position;
										if (this.d())
										{
											flag4 = false;
											flag = true;
											goto IL_AD8;
										}
										goto IL_AD8;
									case 38:
										this.a.MousePoint = Cursor.Position;
										this.e();
										goto IL_AD8;
									case 39:
										this.a.MousePoint = Cursor.Position;
										if (this.i())
										{
											flag4 = false;
											flag = true;
											goto IL_AD8;
										}
										goto IL_AD8;
									case 40:
										if (Control.ModifierKeys != Keys.Control)
										{
											this.a.MousePoint = Cursor.Position;
											this.h();
											goto IL_AD8;
										}
										if (this.c != null)
										{
											this.Q();
											goto IL_AD8;
										}
										goto IL_AD8;
									}
								}
								else
								{
									if (this.B && this.v() != null)
									{
										JNSBI.b();
										UICommandBar uicommandBar = null;
										if (this.a != null)
										{
											uicommandBar = this.v().CommandBars.a(this.a.a);
										}
										if (uicommandBar != null)
										{
											this.v().CommandBars.Remove(uicommandBar);
										}
										base.Visible = true;
										this.B = false;
										break;
									}
									if (!this.a(CommandCloseReason.Keyboard))
									{
										break;
									}
									if (this.a is UICommandBar)
									{
										if (this.t().a(CommandCloseReason.Keyboard))
										{
											this.t().a(this.a, false, false);
											this.t().c = false;
											this.x = true;
											break;
										}
										break;
									}
									else
									{
										if (this.a is JNSCZ)
										{
											((JNSCZ)this.a).a(CommandCloseReason.Keyboard);
											break;
										}
										if (!(this.a is UIContextMenu))
										{
											break;
										}
										UIContextMenu uicontextMenu2 = (UIContextMenu)this.a;
										if (uicontextMenu2.a(CommandCloseReason.Keyboard))
										{
											this.x = true;
											break;
										}
										break;
									}
								}
								flag4 = false;
							}
							else if ((int)b.b == 13)
							{
								JNSBI.d(JNSBI.a(IntPtr.Zero, 32512U));
								if (this.J() != null)
								{
									this.D();
									JNSBI.b b5 = default(JNSBI.b);
									JNSBI.a(ref b5, IntPtr.Zero, 0U, 0U);
									this.J().a.ar();
								}
								this.x = true;
							}
							else if ((int)b.b == 27 && base.ContainsFocus)
							{
								JNSBD.a(this);
							}
							break;
						}
						IL_AD8:
						if (flag4)
						{
							JNSBI.b b6 = default(JNSBI.b);
							JNSBI.a(ref b6, IntPtr.Zero, 0U, 0U);
							continue;
						}
						if (!flag)
						{
							if (!JNSBI.a(ref b, IntPtr.Zero, 0U, 0U))
							{
								continue;
							}
							if ((b.a == 256 || b.a == 258) && flag3)
							{
								b.a = base.Handle;
							}
							JNSBI.a(ref b);
							try
							{
								JNSBI.b(ref b);
								continue;
							}
							catch (SEHException)
							{
								continue;
							}
						}
						flag = false;
						continue;
						IL_256:
						this.b = Point.Empty;
						position = Cursor.Position;
						if (base.Capture)
						{
							JNSBD.a(this, false);
							if (this.d != null)
							{
								Rectangle rectangle = this.d.c;
								rectangle.Inflate(10, 10);
								rectangle.Location = base.PointToScreen(rectangle.Location);
								if (rectangle.Contains(position))
								{
									flag4 = true;
									goto IL_AD8;
								}
							}
						}
						a_.a = position.X;
						a_.b = position.Y;
						UICommandBar uicommandBar2 = this.t();
						if (uicommandBar2 != null && uicommandBar2.Handle == b.a)
						{
							goto IL_AD8;
						}
						if (!this.a(a_))
						{
							if (this.a(b.a, base.Controls))
							{
								goto IL_AD8;
							}
							if (this.y)
							{
								this.y = false;
								goto IL_AD8;
							}
							if (this.b(CommandCloseReason.AppClicked))
							{
								this.x = true;
								goto IL_AD8;
							}
							goto IL_AD8;
						}
						else
						{
							if (!(b.a != base.Handle))
							{
								goto IL_AD8;
							}
							if (this.y)
							{
								this.y = false;
								goto IL_AD8;
							}
							SecurityPermission securityPermission2 = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
							securityPermission2.Assert();
							Control control2 = null;
							try
							{
								control2 = Control.FromHandle(b.a);
							}
							finally
							{
								CodeAccessPermission.RevertAssert();
							}
							if (control2 == null)
							{
								this.x = true;
								goto IL_AD8;
							}
							if (JNSBI.a(ref b, IntPtr.Zero, 0U, 0U))
							{
								JNSBI.a(ref b);
								JNSBI.b(ref b);
							}
							UICommand uicommand = this.a(control2, ref this.x);
							if (uicommand == null)
							{
								if (!control2.IsDisposed && !this.a(control2.Handle) && this.b(CommandCloseReason.AppFocusChange))
								{
									flag2 = true;
									this.x = true;
									goto IL_AD8;
								}
								goto IL_AD8;
							}
							else
							{
								if ((uicommand.CommandType == CommandType.ColorPickerCommand || uicommand.CommandType == CommandType.ControlPopup) && this.b(CommandCloseReason.AppFocusChange))
								{
									flag2 = true;
									this.x = true;
									goto IL_AD8;
								}
								goto IL_AD8;
							}
						}
						IL_44F:
						this.y = false;
						position = Cursor.Position;
						a_.a = position.X;
						a_.b = position.Y;
						if (!base.Bounds.Contains(a_.a, a_.b))
						{
							if (this.a(a_))
							{
								goto IL_AD8;
							}
							UICommandBar uicommandBar3 = this.t();
							if (uicommandBar3 != null)
							{
								Point point = uicommandBar3.PointToClient(new Point(a_.a, a_.b));
								JNSE jnse2 = uicommandBar3.a(point.X, point.Y);
								if (jnse2 != null && jnse2.Equals(this.a))
								{
									goto IL_AD8;
								}
							}
							if (this.a(b.a, base.Controls))
							{
								goto IL_AD8;
							}
							this.a.MousePoint = Cursor.Position;
							if (this.t() != null)
							{
								this.t().CommandManager.a(CommandCloseReason.AppClicked);
								goto IL_AD8;
							}
							this.b(CommandCloseReason.AppClicked);
							goto IL_AD8;
						}
						else
						{
							if (!(b.a == base.Handle))
							{
								goto IL_AD8;
							}
							Point pt2 = base.PointToClient(position);
							JNSE jnse3 = null;
							if (base.ClientRectangle.Contains(pt2))
							{
								jnse3 = this.a(pt2.X, pt2.Y);
								if (jnse3 != null && (!jnse3.b() || jnse3.a.ag()))
								{
									jnse3 = null;
								}
							}
							if (jnse3 != this.J())
							{
								this.b(jnse3);
								goto IL_AD8;
							}
							goto IL_AD8;
						}
					}
				}
			}
			if (flag2 && this.t() != null)
			{
				this.t().CommandManager.d(null);
			}
		}

		// Token: 0x060015F0 RID: 5616 RVA: 0x0008BABC File Offset: 0x00089CBC
		private void a(char A_1)
		{
			A_1 = char.ToLower(A_1);
			if (this.ChildMenu == null)
			{
				for (int i = 0; i < this.a.Count; i++)
				{
					UICommand uicommand = ((JNSE)this.a.a(i)).a;
					if (uicommand.af() && uicommand.IsEnabled && uicommand.ah() && base.Enabled && uicommand.CommandType != CommandType.Separator)
					{
						char c = char.ToLower(uicommand.Mnemonic);
						if (A_1 == c)
						{
							this.b(this.a.a(uicommand));
							if (uicommand.IsParent)
							{
								this.a(this.J(), true);
								return;
							}
							this.D();
							uicommand.ar();
							return;
						}
					}
				}
			}
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x0008BB80 File Offset: 0x00089D80
		internal void b(Point A_1)
		{
			try
			{
				base.AccessibilityNotifyClients(AccessibleEvents.SystemMenuPopupStart, 0);
			}
			catch
			{
			}
			if (this.a != null && this.a.a != null && this.v() != null && !this.v().q)
			{
				this.a.a.am();
				this.a = this.a.a.ao();
			}
			if (this.a is UIContextMenu)
			{
				((UIContextMenu)this.a).v();
			}
			if (base.IsDisposed)
			{
				return;
			}
			Graphics graphics = base.CreateGraphics();
			if (this.a != null)
			{
				this.f = new Rectangle(A_1, this.a.c.Size);
			}
			else if (this.c.IsEmpty)
			{
				this.f = new Rectangle(A_1, new Size(0, this.i));
			}
			else
			{
				this.f = new Rectangle(A_1, this.c);
			}
			if (!(this.a is UICommandBar))
			{
				if (this.a == VisualStyle.Standard || (this.s && !this.G()))
				{
					this.f.Y = this.f.Y - 3;
				}
				else if (this.a is JNSCZ)
				{
					if (this.a == null || !this.a.c)
					{
						this.f.Y = this.f.Y + 2;
					}
				}
				else
				{
					this.f.Y = this.f.Y + 1;
				}
			}
			else if (this.G())
			{
				this.f.Y = this.f.Y - 1;
			}
			this.a = this.f;
			if (this.a != DropDownAnimation.None && this.j)
			{
				if (this.a == DropDownAnimation.System)
				{
					if (SystemInformation.IsMenuAnimationEnabled)
					{
						if (SystemInformation.IsMenuFadeEnabled)
						{
							this.a = DropDownAnimation.Fade;
						}
						else
						{
							this.a = DropDownAnimation.Slide;
						}
					}
					else
					{
						this.a = DropDownAnimation.None;
					}
				}
				else if (this.a == DropDownAnimation.Random)
				{
					Random random = new Random();
					int num = random.Next(0, 3);
					if (num == 0)
					{
						this.a = DropDownAnimation.Slide;
					}
					else if (num == 1)
					{
						this.a = DropDownAnimation.Fade;
					}
					else
					{
						this.a = DropDownAnimation.Unfold;
					}
				}
			}
			this.a(graphics);
			if (this.a is UICommandBar)
			{
				this.t().Update();
				if (this.t().K() != null)
				{
					this.t().K().Invalidate();
					this.t().K().Update();
				}
			}
			this.a.MousePoint = Cursor.Position;
			if (this.a.Count == 0 && base.Controls.Count == 0 && this.c == null)
			{
				this.p();
				return;
			}
			if (base.IsDisposed)
			{
				return;
			}
			if (this.a == DropDownAnimation.None || !this.j)
			{
				JNSBI.a(base.Handle, 4);
				if (!base.Visible)
				{
					JNSBI.a(base.Handle, 1);
				}
				if (!base.Visible)
				{
					base.Show();
				}
			}
			else if (this.a == DropDownAnimation.Fade)
			{
				JNSBI.a(base.Handle, 200U, 524288U);
			}
			else
			{
				uint num2;
				if (!this.e)
				{
					num2 = 262149U;
					if (this.a == DropDownAnimation.Slide)
					{
						num2 += 262150U;
					}
				}
				else
				{
					num2 = 262153U;
					if (this.a == DropDownAnimation.Slide)
					{
						num2 += 262154U;
					}
				}
				JNSBI.a(base.Handle, 200U, num2);
			}
			if (this.a)
			{
				JNSBI.f(base.Handle);
				this.a = false;
			}
			if (this.n && (this.a != VisualStyle.Standard || this.s) && JNSG.b() && this.r)
			{
				this.a = new JNSAR();
				Point location = base.Location;
				Size size = new Size(base.Bounds.Width + 4, base.Bounds.Height + 4);
				if (this.m && this.t().I() && base.Right == this.e.Right && (!this.s || this.G()))
				{
					this.a.e = false;
				}
				Point location2 = base.PointToClient(this.e.Location);
				this.a.a = new Rectangle(location2, this.e.Size);
				this.a.a(new Rectangle(location, size), this.s, this.a, this.a);
			}
			graphics.Dispose();
			base.Invalidate();
			if (this.n)
			{
				if (Control.MouseButtons != MouseButtons.None)
				{
					this.y = true;
				}
				JNSBI.b();
				if (this.k)
				{
					if (this.c != null)
					{
						this.d(this.g);
					}
					else
					{
						this.k = false;
					}
				}
				this.k();
				if (!base.IsDisposed)
				{
					this.p();
				}
			}
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x0008C074 File Offset: 0x0008A274
		internal int l()
		{
			return this.j;
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x0008C07C File Offset: 0x0008A27C
		internal void a(int A_1)
		{
			if (this.j != A_1)
			{
				Graphics graphics = base.CreateGraphics();
				if (this.j >= 0)
				{
					this.b(graphics);
				}
				this.j = A_1;
				if (this.j >= 0)
				{
					this.b(graphics);
				}
				graphics.Dispose();
			}
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x0008C0C8 File Offset: 0x0008A2C8
		internal void a(UICommand A_1, Point A_2, UICommandCollection A_3, bool A_4)
		{
			Point a_ = base.PointToClient(A_2);
			JNSE jnse = this.b(a_.Y);
			int num = -1;
			bool flag = false;
			if (jnse != null)
			{
				flag = (a_.Y > jnse.c.Top + jnse.c.Height / 2);
				if (jnse.a.ag())
				{
					if (flag)
					{
						a_ = base.PointToScreen(new Point(jnse.c.X, jnse.c.Bottom + 1));
						this.a(A_1, a_, A_3, A_4);
						return;
					}
					a_ = base.PointToScreen(new Point(jnse.c.X, jnse.c.Top - 1));
					this.a(A_1, a_, A_3, A_4);
					return;
				}
				else
				{
					num = jnse.a;
					if (jnse.a != null)
					{
						num = this.Commands.IndexOf(jnse.a);
					}
				}
			}
			else if (this.d != null && this.d.c.Contains(a_.X, a_.Y))
			{
				num = 0;
				flag = false;
			}
			UICommand uicommand = A_1;
			if (A_4)
			{
				uicommand = A_1.Clone();
				if (A_1.l())
				{
					uicommand.a = CommandMergeType.Add;
				}
			}
			bool flag2 = false;
			if (A_3 != null)
			{
				flag2 = this.Commands.Contains(A_1);
			}
			int num2 = -1;
			bool flag3 = false;
			if (!A_4 && this.t() != null && this.t().Commands.Contains(A_1))
			{
				flag3 = true;
			}
			if (flag2 && !A_4)
			{
				JNSE jnse2 = this.a.a(A_1);
				if (jnse2 != null)
				{
					if (jnse2.a == num || (jnse2.a - 1 == num && flag) || (jnse2.a + 1 == num && !flag))
					{
						this.a(-1);
						this.ChildMenu = null;
						return;
					}
					num2 = jnse2.a;
				}
			}
			if (A_3 != null && !A_4)
			{
				if (A_1.l())
				{
					if (A_3 == this.a && num > 0)
					{
						if (this.a.a != null && this.a.a.Contains(A_1))
						{
							this.a.a.Remove(A_1);
						}
						this.a.Remove(A_1);
					}
					else
					{
						uicommand = A_1.Clone();
						uicommand.a = CommandMergeType.Add;
						InheritableBoolean inheritableBoolean = A_1.d;
						A_1.Visible = InheritableBoolean.False;
						uicommand.d = inheritableBoolean;
						uicommand.b(null);
					}
				}
				if (A_3.Contains(A_1))
				{
					A_3.Remove(A_1);
				}
			}
			if (num >= 0)
			{
				if (flag)
				{
					num++;
				}
				if (num2 >= 0 && num2 < num)
				{
					num--;
				}
				if (uicommand.BaseCommand == null)
				{
					uicommand = new UICommand(A_1);
					if (A_1.CommandManager != null && A_1.CommandManager != this.v())
					{
						uicommand.MergeType = CommandMergeType.Add;
						uicommand.a(A_1.CommandManager.Id, true);
					}
				}
				this.Commands.Insert(num, uicommand);
				uicommand.a(num);
				Graphics graphics = base.CreateGraphics();
				this.a(graphics);
				graphics.Dispose();
				this.b(uicommand);
			}
			this.a(-1);
			this.ChildMenu = null;
			if (flag3 && this.t() != null)
			{
				this.t().a(null);
			}
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x0008C3EE File Offset: 0x0008A5EE
		internal void m()
		{
			this.a(-1);
			if (this.ChildMenu != null)
			{
				this.ChildMenu.m();
			}
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x0008C40C File Offset: 0x0008A60C
		internal void b(UICommand A_1, Point A_2, UICommandCollection A_3, bool A_4)
		{
			if (this.t() != null)
			{
				this.t().h(-1);
			}
			if (this.a is JNSCZ)
			{
				JNSCZ jnscz = (JNSCZ)this.a;
				jnscz.a(-1);
			}
			Point a_ = base.PointToClient(A_2);
			JNSE jnse = this.b(a_.Y);
			int num = -1;
			bool flag = false;
			bool flag2 = false;
			if (A_3 != null)
			{
				flag2 = this.Commands.Contains(A_1);
			}
			if (jnse != null)
			{
				flag = (a_.Y > jnse.c.Top + jnse.c.Height / 2);
				if (jnse.a.ag())
				{
					if (flag)
					{
						a_ = base.PointToScreen(new Point(jnse.c.X, jnse.c.Bottom + 1));
						this.b(A_1, a_, A_3, A_4);
						return;
					}
					a_ = base.PointToScreen(new Point(jnse.c.X, jnse.c.Top - 1));
					this.b(A_1, a_, A_3, A_4);
					return;
				}
				else
				{
					num = jnse.a;
				}
			}
			else if (this.d != null && this.d.c.Contains(a_.X, a_.Y))
			{
				num = 0;
				flag = false;
			}
			if (this.z != flag)
			{
				if (this.j >= 0)
				{
					Graphics graphics = base.CreateGraphics();
					this.b(graphics);
					this.j = -1;
					graphics.Dispose();
				}
				this.z = flag;
			}
			if (flag2 && !A_4)
			{
				JNSE jnse2 = this.a.a(A_1);
				if (jnse2 != null)
				{
					if (jnse2.a == num || (jnse2.a - 1 == num && flag) || (jnse2.a + 1 == num && !flag))
					{
						num = -1;
					}
					if (jnse2 == jnse)
					{
						jnse = null;
					}
				}
			}
			this.a(num);
			if (jnse != null && jnse.a.IsParent && A_1 != jnse.a.BaseCommand && A_1.BaseCommand != jnse.a.BaseCommand)
			{
				this.a(jnse, false);
				return;
			}
			this.ChildMenu = null;
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x0008C624 File Offset: 0x0008A824
		internal void c(Point A_1)
		{
			if (this.t() != null)
			{
				this.t().h(null);
			}
			if (this.ChildMenu != null)
			{
				this.ChildMenu = null;
			}
			JNSE jnse = this.b(base.PointToClient(A_1).Y);
			if (jnse != null && !jnse.a.ag())
			{
				this.b = null;
				this.b(jnse.a);
				this.ChildMenu = null;
				this.v().a(Point.Empty, 0);
			}
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x0008C6A8 File Offset: 0x0008A8A8
		internal JNSE d(Point A_1)
		{
			if (this.a is JNSCZ)
			{
				JNSCZ jnscz = (JNSCZ)this.a;
				jnscz.b(null);
			}
			if (this.ChildMenu != null)
			{
				this.a.b(null);
			}
			JNSE jnse = this.b(base.PointToClient(A_1).Y);
			if (jnse != null && !jnse.a.ag())
			{
				this.b(jnse.a);
				Rectangle itemBounds = jnse.c;
				itemBounds.Location = base.PointToScreen(itemBounds.Location);
				JNSDF jnsdf = new JNSDF(this.t().CommandManager, jnse.a, this.Commands, itemBounds);
				jnsdf.a();
				return jnse;
			}
			return null;
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x0008C75F File Offset: 0x0008A95F
		public UICommand n()
		{
			return this.b;
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x0008C768 File Offset: 0x0008A968
		public void b(UICommand A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				if (this.b != null)
				{
					if (this.t().CommandManager != null)
					{
						this.t().CommandManager.a(this);
					}
					if (this.b.IsParent && !base.IsDisposed)
					{
						this.a(this.o(), false);
					}
					else
					{
						this.ChildMenu = null;
					}
				}
				this.v().b(A_1);
				base.Invalidate();
				return;
			}
			if (this.b != null)
			{
				if (this.a != null)
				{
					this.ChildMenu = null;
					return;
				}
				if (this.b.IsParent)
				{
					this.a(this.o(), false);
				}
			}
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x0008C81B File Offset: 0x0008AA1B
		internal JNSE o()
		{
			if (this.b != null)
			{
				return this.a.a(this.b);
			}
			return null;
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x060015FC RID: 5628 RVA: 0x0008C838 File Offset: 0x0008AA38
		// (set) Token: 0x060015FD RID: 5629 RVA: 0x0008C8B7 File Offset: 0x0008AAB7
		public override Cursor Cursor
		{
			get
			{
				Point pt = base.PointToClient(Cursor.Position);
				if (this.d != null && this.d.c.Contains(pt))
				{
					return Cursors.SizeAll;
				}
				JNSE jnse = this.a(pt.X, pt.Y);
				if (jnse != null && jnse.a != null && jnse.a.Cursor != null)
				{
					return jnse.a.Cursor;
				}
				return base.Cursor;
			}
			set
			{
				base.Cursor = value;
			}
		}

		// Token: 0x060015FE RID: 5630 RVA: 0x0008C8C0 File Offset: 0x0008AAC0
		public void c(UICommand A_1)
		{
			if (this.a != null)
			{
				if (this.a.a == A_1)
				{
					base.Dispose();
					return;
				}
				if (this.ChildMenu != null)
				{
					this.ChildMenu.c(A_1);
					return;
				}
			}
			else
			{
				this.p();
			}
		}

		// Token: 0x060015FF RID: 5631 RVA: 0x0008C8FC File Offset: 0x0008AAFC
		internal bool a(CommandCloseReason A_1)
		{
			if (this.a != null)
			{
				if (this.a.a != null && this.a.a.a != null)
				{
					UICommand uicommand = this.a.a.a;
					if (uicommand.a(A_1))
					{
						this.ChildMenu = null;
						if (A_1 == CommandCloseReason.AppClicked)
						{
							this.p();
						}
						return true;
					}
					return false;
				}
				else if (this.a is UIContextMenu)
				{
					if (((UIContextMenu)this.a).a(A_1))
					{
						this.ChildMenu = null;
						return true;
					}
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x0008C98C File Offset: 0x0008AB8C
		public void p()
		{
			if (this.a is UICommandBar)
			{
				UICommandBar uicommandBar = (UICommandBar)this.a;
				uicommandBar.a(null);
				uicommandBar.e(false);
				return;
			}
			if (this.a is JNSCZ)
			{
				((JNSCZ)this.a).p();
				return;
			}
			if (this.a is UIContextMenu)
			{
				UIContextMenu uicontextMenu = (UIContextMenu)this.a;
				uicontextMenu.a(null);
				uicontextMenu.b(false);
			}
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x0008CA08 File Offset: 0x0008AC08
		public bool b(CommandCloseReason A_1)
		{
			if (this.a is UICommandBar)
			{
				UICommandBar uicommandBar = (UICommandBar)this.a;
				if (uicommandBar.a(A_1))
				{
					uicommandBar.e(false);
					return true;
				}
				return false;
			}
			else
			{
				if (this.a is JNSCZ)
				{
					return ((JNSCZ)this.a).a(A_1);
				}
				if (!(this.a is UIContextMenu))
				{
					return true;
				}
				UIContextMenu uicontextMenu = (UIContextMenu)this.a;
				if (uicontextMenu.a(A_1))
				{
					uicontextMenu.b(false);
					return true;
				}
				return false;
			}
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x0008CA8F File Offset: 0x0008AC8F
		private void q()
		{
			this.a = new Container();
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x0008CA9C File Offset: 0x0008AC9C
		private void a(JNSE A_1, int A_2, int A_3, int A_4)
		{
			Rectangle rectangle = A_1.c;
			int num = 0;
			if (A_4 > 0)
			{
				num += A_4;
				A_3 -= A_4;
				A_1.b = new Rectangle(rectangle.X, rectangle.Y, A_4, rectangle.Height);
			}
			else
			{
				A_1.b = Rectangle.Empty;
			}
			int num2 = A_3 + num;
			rectangle.Width = A_2;
			A_1.c = rectangle;
			A_1.a = new Rectangle(rectangle.X + num, rectangle.Y, A_3, rectangle.Height);
			if (!this.s || this.G())
			{
				A_1.b = new Rectangle(rectangle.X + num2 + 6, rectangle.Y, rectangle.Width - num2 - 6, rectangle.Height);
			}
			else
			{
				A_1.b = new Rectangle(rectangle.X + num2 + 4, rectangle.Y, rectangle.Width - num2 - 4, rectangle.Height);
			}
			if (!this.m)
			{
				rectangle.Width += 17;
			}
			A_1.c = rectangle;
			if (A_1.a.Control != null && A_1.a.CommandType != CommandType.ControlPopup && A_1.a.CommandType != CommandType.ColorPickerCommand)
			{
				Control control = A_1.a.Control;
				Size size = control.Size;
				int num3 = A_1.c.Y + (A_1.c.Height - size.Height) / 2;
				int num4 = A_1.c.Right - size.Width - 2;
				if (A_1.a.IsParent)
				{
					num4 -= 17;
				}
				control.Location = new Point(num4, num3);
				control.Font = this.Font;
				control.Enabled = A_1.b();
				if (!base.Controls.Contains(control))
				{
					control.Resize += this.a;
					control.MouseMove += this.a;
					control.LostFocus += this.c;
					base.Controls.Add(control);
				}
				if (this.v() != null && control is UIFontPicker)
				{
					((UIFontPicker)control).UseFontInFontNames = this.v().UseFontInFontNames;
				}
				this.j = false;
			}
		}

		// Token: 0x06001604 RID: 5636 RVA: 0x0008CCEF File Offset: 0x0008AEEF
		private void a(object A_1, EventArgs A_2)
		{
			this.R();
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x0008CCF8 File Offset: 0x0008AEF8
		internal int a(Graphics A_1, ref int A_2, int A_3, int A_4, JNSBW A_5)
		{
			this.b = new JNSCE(this);
			ArrayList arrayList = new ArrayList();
			if (this.t().L() != null)
			{
				arrayList = this.t().L().a().a(this.t().L().e(), false);
			}
			else
			{
				arrayList.Add(this.t());
			}
			int num = A_3 + 1;
			int num2 = A_4 + 2;
			int num3 = 0;
			int num4 = 0;
			int num5 = A_2 - 2;
			JNSCE jnsce = new JNSCE(null);
			int num6 = 0;
			foreach (object obj in arrayList)
			{
				UICommandBar uicommandBar = (UICommandBar)obj;
				if (!uicommandBar.IsFullShown && uicommandBar.b != null)
				{
					UIFormatStyle formatStyle = uicommandBar.Y().FormatStyle;
					for (int i = 0; i < uicommandBar.b.Count; i++)
					{
						JNSE jnse = uicommandBar.b.a(i);
						jnse.c(false);
						jnse.a = uicommandBar;
						UIFormatStyle uiformatStyle = formatStyle;
						jnse.c = Rectangle.Empty;
						if (!jnse.a.ac().FormatStyle.a())
						{
							uiformatStyle = uiformatStyle.a(jnse.a.ac().FormatStyle);
						}
						Size size = uicommandBar.b(A_1, jnse, num, num2, A_5, uiformatStyle);
						if (size.Width > num5)
						{
							A_2 = size.Width + 4;
							return this.a(A_1, ref A_2, A_3, A_4, A_5);
						}
						num += size.Width;
						if (num > num5)
						{
							UICommandBar.a(num3, jnsce, TextAlign.Right);
							jnsce.Clear();
							num2 += num3;
							num = A_3 + 1;
							num4 += num3;
							num3 = 0;
							i--;
						}
						else
						{
							if (size.Height > num3)
							{
								num3 = size.Height;
							}
							jnse.a(jnse.a.IsParent);
							if (jnse.a.Control != null && !jnse.a())
							{
								Control control = jnse.a.Control;
								int num7 = jnse.c.X + (jnse.c.Width - control.Width) / 2;
								int num8 = jnse.c.Y + (jnse.c.Height - control.Height) / 2;
								Rectangle bounds = new Rectangle(num7, num8, control.Width, control.Height);
								control.Enabled = jnse.b();
								control.Font = this.Font;
								if (!base.Controls.Contains(control))
								{
									control.Resize += this.a;
									control.MouseMove += this.a;
									control.LostFocus += this.c;
									base.Controls.Add(control);
								}
								if (control is UIFontPicker)
								{
									((UIFontPicker)control).UseFontInFontNames = this.v().UseFontInFontNames;
								}
								this.j = false;
								control.Bounds = bounds;
							}
							jnsce.a(jnse);
							jnse.c = true;
							this.b.a(jnse);
							this.a.a(num6, jnse);
							num6++;
						}
					}
				}
			}
			num4 += num3;
			UICommandBar.a(num3, jnsce, TextAlign.Right);
			if (num4 > 0)
			{
				num4 += 5;
			}
			foreach (object obj2 in this.a)
			{
				JNSE jnse2 = (JNSE)obj2;
				if (!jnse2.c)
				{
					JNSE jnse3 = jnse2;
					jnse3.c.Y = jnse3.c.Y + num4;
					JNSE jnse4 = jnse2;
					jnse4.b.Y = jnse4.b.Y + num4;
					JNSE jnse5 = jnse2;
					jnse5.a.Y = jnse5.a.Y + num4;
				}
			}
			return num4;
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x0008D140 File Offset: 0x0008B340
		private void a(object A_1, CommandEventArgs A_2)
		{
			if (A_2.Command.Tag != null && A_2.Command.Tag is Form)
			{
				Form form = A_2.Command.Tag as Form;
				UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
				uipermission.Assert();
				try
				{
					form.Activate();
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			this.x = true;
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x0008D1B0 File Offset: 0x0008B3B0
		internal void a(Graphics A_1, JNSBW A_2)
		{
			bool flag = true;
			if (this.a != null)
			{
				flag = this.a.ShowInfrequentItems;
			}
			else if (this.v() != null)
			{
				flag = this.v().AlwaysShowFullMenus;
			}
			ArrayList arrayList = new ArrayList();
			bool flag2 = false;
			for (int i = 0; i < this.a.Count; i++)
			{
				UICommand uicommand = this.a[i];
				if (uicommand.ah())
				{
					if (uicommand.ag())
					{
						if (!flag2)
						{
							goto IL_76;
						}
						flag2 = false;
					}
					else if (!uicommand.ak() || flag)
					{
						flag2 = true;
					}
					arrayList.Add(uicommand);
				}
				IL_76:;
			}
			if (arrayList.Count > 0)
			{
				UICommand uicommand2 = (UICommand)arrayList[arrayList.Count - 1];
				if (uicommand2.ag())
				{
					arrayList.Remove(uicommand2);
				}
			}
			if (this.a != null)
			{
				foreach (UICommand uicommand3 in this.a)
				{
					uicommand3.Click += this.a;
					arrayList.Add(uicommand3);
				}
			}
			this.e = this.a;
			if (this.m && this.a != null && this.a is UICommandBar && this.t().K() == null)
			{
				Point location = this.t().PointToScreen(this.t().e.c.Location);
				this.e = new Rectangle(location, this.t().e.c.Size);
			}
			int num = 0;
			int num2 = this.b.Height;
			int num3 = 0;
			this.a.Clear();
			bool flag3 = false;
			int num4 = this.b.Height * 2;
			int height = base.Height;
			int num5 = 0;
			int num6 = 0;
			int num7 = this.b.Width;
			if (!this.m && this.a.SidebarVisible == InheritableBoolean.True)
			{
				num7 += this.a.SidebarWidth;
			}
			if (this.a != null && this.a.a.I() && this.v() != null)
			{
				if (this.d == null)
				{
					this.d = new JNSD(global::a.a("ᒯᓕᓘᓊᓝᓒᓗᓐᒫᓊᓛ"), this);
				}
				int num8 = 9;
				Rectangle rectangle = new Rectangle(num7, num2, 0, num8);
				num2 += num8;
				num3 += num8;
				this.d.c = rectangle;
			}
			else
			{
				this.d = null;
			}
			if (!this.s && this.a == VisualStyle.Standard)
			{
				num2++;
				num3 += 2;
				num4 += 2;
			}
			Control control = null;
			if (this.a != null && this.a.a.Control != null && (this.a.a.CommandType == CommandType.ColorPickerCommand || this.a.a.CommandType == CommandType.ControlPopup))
			{
				control = this.a.a.Control;
				if (control is UIColorPicker)
				{
					UIColorPicker uicolorPicker = (UIColorPicker)control;
					uicolorPicker.UseThemes = this.s;
					uicolorPicker.VisualStyle = this.a;
					uicolorPicker.BackColor = Color.Transparent;
					uicolorPicker.f();
				}
				if (!base.Controls.Contains(control))
				{
					base.Controls.Add(control);
					control.Resize += this.a;
				}
				control.Top = num2;
				control.Left = num7;
				int height2 = control.Height;
				num2 += height2;
				num3 += height2;
				num = control.Width;
				this.j = false;
				this.A = true;
			}
			if (arrayList.Count > 0)
			{
				UIFormatStyle formatStyle = this.a.StateStyles.FormatStyle;
				bool flag4 = false;
				if (this.b > 0)
				{
					this.b = new JNSD(global::a.a("ᒽᓘᓙᒻᓎᓋᓊᓛ"), this);
					int num9 = (int)this.Font.GetHeight(A_1);
					if (this.s && !this.G())
					{
						num9 += 3;
					}
					else
					{
						num9 += 9;
					}
					Rectangle rectangle2 = new Rectangle(num7, num2, 0, num9);
					num2 += num9;
					num3 += num9;
					this.b.c = rectangle2;
				}
				else
				{
					this.b = null;
				}
				string text = global::a.a("");
				int num10 = 15;
				if (!this.s || this.G())
				{
					num10 = 24;
				}
				num5 = num10;
				if (this.m)
				{
					num5 = 0;
				}
				bool flag5 = false;
				int num11 = num2;
				bool flag6 = this.a == VisualStyle.Standard;
				bool flag7 = this.v() != null && this.v().q;
				for (int k = this.b - 1; k >= 0; k--)
				{
					UICommand uicommand4 = (UICommand)arrayList[k];
					JNSE jnse = new JNSE(uicommand4, uicommand4.p());
					jnse.b(uicommand4.IsEnabled || flag7);
					text = jnse.a;
					if (uicommand4.o() != Shortcut.None)
					{
						jnse.a(JNSBD.a(uicommand4.o()));
						text = text + global::a.a("ᒉᒉᒉ") + jnse.a();
					}
					Size size = this.a(A_1, jnse, text, uicommand4, A_2, formatStyle, ref num5);
					if (size.Width > num)
					{
						num = size.Width;
					}
					if (!uicommand4.ak() || flag)
					{
						int num12 = size.Height;
						if (flag6 && k != this.b && uicommand4.ak() != flag5)
						{
							num12++;
							jnse.a = true;
						}
						flag5 = uicommand4.ak();
						if (uicommand4.ak() && this.f && size.Height > this.a)
						{
							num12 = this.a;
							flag3 = true;
						}
						num2 -= num12;
						Rectangle rectangle3 = new Rectangle(num7, num2, num, size.Height);
						jnse.c = rectangle3;
						this.a.a(jnse);
					}
					else
					{
						flag4 = true;
					}
				}
				num2 = num11;
				flag5 = false;
				for (int l = this.b; l < arrayList.Count; l++)
				{
					UICommand uicommand4 = (UICommand)arrayList[l];
					JNSE jnse2 = new JNSE(uicommand4, uicommand4.p());
					jnse2.b(uicommand4.IsEnabled || flag7);
					if (uicommand4.ag())
					{
						jnse2.b(false);
					}
					text = jnse2.a;
					if (text.Length > 0)
					{
						if (!this.s || this.G())
						{
							text += global::a.a("ᒉᒉᒉ");
						}
						else
						{
							text += global::a.a("ᒉᒉ");
						}
					}
					if (uicommand4.o() != Shortcut.None)
					{
						jnse2.a(JNSBD.a(uicommand4.o()));
						text += jnse2.a();
					}
					Size size2 = this.a(A_1, jnse2, text, uicommand4, A_2, formatStyle, ref num5);
					if (size2.Width > num)
					{
						num = size2.Width;
					}
					if (!uicommand4.ak() || flag)
					{
						if (flag6 && l != this.b && uicommand4.ak() != flag5)
						{
							size2.Height++;
							jnse2.a = true;
						}
						flag5 = uicommand4.ak();
						int num12 = size2.Height;
						num4 += num12;
						if (uicommand4.ak() && this.f && size2.Height > this.a)
						{
							num12 = this.a;
							flag3 = true;
						}
						Rectangle rectangle4 = new Rectangle(num7, num2, num, size2.Height);
						num2 += num12;
						num3 += num12;
						jnse2.c = rectangle4;
						this.a.a(jnse2);
					}
					else
					{
						flag4 = true;
					}
				}
				if (this.D)
				{
					if (this.o)
					{
						num += num10;
						num5 += num10;
					}
				}
				else
				{
					num10 = 0;
				}
				bool flag8 = true;
				if (control != null)
				{
					if (this.a == VisualStyle.Standard || (this.s && !this.G()))
					{
						flag8 = false;
						if (num < control.Width + this.b.Width)
						{
							num = control.Width + this.b.Width;
							control.Left = (num + this.b.Width * 2 - control.Width) / 2;
						}
						else
						{
							control.Left = (num + this.b.Width * 2 - control.Width) / 2;
						}
					}
					else
					{
						control.Left = num5 + num7;
						if (num + 17 < control.Width + num5 + this.b.Width)
						{
							num = control.Width + num5 + this.b.Width - 17;
						}
					}
				}
				foreach (object obj in this.a)
				{
					JNSE a_ = (JNSE)obj;
					this.a(a_, num, num5, num10);
				}
				if (!this.m)
				{
					if (flag8)
					{
						num += 17;
					}
					if (this.a.SidebarVisible == InheritableBoolean.True)
					{
						num += this.a.SidebarWidth;
					}
				}
				if (this.c == 0)
				{
					this.c();
				}
				this.f = this.a.Count;
				if (this.f && num4 + this.b.Height * 2 > this.c)
				{
					this.f = false;
					this.E();
					this.a = -1;
					this.c();
					this.a(A_1, A_2);
					return;
				}
				int num13 = 0;
				if (flag4)
				{
					this.c = new JNSD(global::a.a("ᒲᓗᓏᓛᓎᓚᓞᓎᓗᓝᒲᓝᓎᓖᓜᒫᓊᓛ"), this);
					num13 = (int)this.Font.GetHeight(A_1);
					if (this.G())
					{
						num13 += 8;
					}
					int num14 = num3 + this.b.Height;
					if (num14 + num13 > this.c)
					{
						num14 = this.c - num13;
					}
					Rectangle rectangle5 = new Rectangle(num7, num14, num, num13);
					this.c.c = rectangle5;
					num3 += num13;
				}
				else
				{
					this.c = null;
					this.l = false;
				}
				bool flag9 = num3 + this.b.Height * 2 > this.c;
				if (flag9)
				{
					int num15 = -1;
					if (!flag3)
					{
						this.a = new JNSD(global::a.a("ᒫᓘᓝᓝᓘᓖᒻᓎᓋᓊᓛ"), this);
						this.g = true;
						int num16 = (int)this.Font.GetHeight(A_1);
						if (this.s && !this.G())
						{
							num16 += 3;
						}
						else
						{
							num16 += 9;
						}
						int num17 = this.c - num16 - num13 - this.b.Height;
						JNSD jnsd = this.a(num7, num17);
						if (jnsd != null)
						{
							num6 = jnsd.c.Bottom - num17;
						}
						num15 = num17;
						Rectangle rectangle6 = new Rectangle(num7, num17, num, num16);
						this.a.c = rectangle6;
						if (this.i)
						{
							num3 = this.c;
						}
						else
						{
							num15 += num6;
						}
					}
					else
					{
						this.g = false;
						num3 = this.c;
						this.a = null;
					}
					if (num15 <= 0)
					{
						goto IL_BA9;
					}
					using (IEnumerator enumerator = this.a.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj2 = enumerator.Current;
							JNSD jnsd2 = (JNSD)obj2;
							if (jnsd2.c.Bottom > num15)
							{
								jnsd2.a(false);
								this.f--;
							}
						}
						goto IL_BA9;
					}
				}
				this.g = false;
				this.a = null;
				IL_BA9:
				if (this.d != null)
				{
					Rectangle rectangle7 = this.d.c;
					rectangle7.Width = num;
					this.d.c = rectangle7;
				}
				if (this.b != null)
				{
					Rectangle rectangle8 = this.b.c;
					rectangle8.Width = num;
					this.b.c = rectangle8;
					if (this.a == null)
					{
						num6 = num3 - this.c;
					}
					if (!this.i)
					{
						num3 = this.c;
					}
					this.f = 0;
					if (!this.i)
					{
						using (IEnumerator enumerator = this.a.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								object obj3 = enumerator.Current;
								JNSD jnsd3 = (JNSD)obj3;
								JNSD jnsd4 = jnsd3;
								jnsd4.c.Y = jnsd4.c.Y - num6;
								JNSD jnsd5 = jnsd3;
								jnsd5.b.Y = jnsd5.b.Y - num6;
								JNSD jnsd6 = jnsd3;
								jnsd6.a.Y = jnsd6.a.Y - num6;
								if (jnsd3.c.Y < rectangle8.Bottom)
								{
									jnsd3.a(false);
									this.f--;
								}
							}
							goto IL_D49;
						}
					}
					foreach (object obj4 in this.a)
					{
						JNSD jnsd7 = (JNSD)obj4;
						if (jnsd7.c.Y < rectangle8.Bottom)
						{
							jnsd7.a(false);
							this.f--;
						}
					}
				}
				IL_D49:
				if (this.c == null && this.b && this.a.Count > 0)
				{
					foreach (object obj5 in this.a)
					{
						JNSE jnse3 = (JNSE)obj5;
						if (jnse3.b() && jnse3.a() && !jnse3.a.ag())
						{
							this.b(jnse3);
							break;
						}
					}
					this.b = false;
				}
			}
			if (this.b != null && this.b.Enabled)
			{
				if (!flag3)
				{
					this.f = false;
					this.E();
					this.a = -1;
				}
				else if (this.e && this.a.Height > num3 + this.b.Height * 2)
				{
					num3 = this.a.Height - this.b.Height * 2;
				}
			}
			if (!this.m)
			{
				int num18 = 0;
				if (this.a.SidebarVisible == InheritableBoolean.True)
				{
					num18 = this.a.SidebarWidth;
					if (num18 < 0)
					{
						num18 = 0;
					}
				}
				if (num18 <= 0)
				{
					this.c = Rectangle.Empty;
				}
				int num19 = 1;
				if (this.a is UICommandBar)
				{
					if (this.d != null)
					{
						num19 = 9;
					}
				}
				else if (this.d != null)
				{
					num19 = 10;
				}
				else
				{
					num19 = 2;
				}
				if (num18 > 0)
				{
					this.c = new Rectangle(1, num19, num18, num3 - num19);
				}
				this.b = new Rectangle(1 + num18, num19, num5 + num7 - this.b.Width - num18, num3 - num19);
			}
			if (this.m)
			{
				num2 = this.b.Height;
				if (this.d != null)
				{
					num2 = this.d.c.Bottom;
				}
				num3 += this.a(A_1, ref num, num7, num2, A_2);
			}
			this.a = new Size(num + this.b.Width * 2, num3 + this.b.Height * 2);
			this.a = this.a(this.a);
			if (this.a is UICommandBar && this.e)
			{
				this.b.Y = this.b.Y + 1;
			}
			if (this.c == null)
			{
				if (this.e != -1)
				{
					this.b((JNSE)this.a.a(this.e));
					this.e = -1;
				}
				else if (this.a != null)
				{
					this.b(this.a.a(this.a));
					this.a = null;
				}
			}
			if (this.b != null)
			{
				this.a(this.a.a(this.b.a));
			}
			this.d = new Rectangle(new Point(0, 0), this.a);
			this.c = false;
			base.Bounds = new Rectangle(this.a, this.a);
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x0008E258 File Offset: 0x0008C458
		internal void a(Graphics A_1)
		{
			JNSBW jnsbw = this.A();
			this.a(A_1, jnsbw);
			jnsbw.c();
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x06001609 RID: 5641 RVA: 0x0008E27A File Offset: 0x0008C47A
		public UICommandCollection Commands
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x0008E282 File Offset: 0x0008C482
		internal bool r()
		{
			return this.B;
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x0008E28A File Offset: 0x0008C48A
		internal void a(bool A_1)
		{
			this.B = A_1;
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x0008E293 File Offset: 0x0008C493
		public JNSY s()
		{
			return this.a;
		}

		// Token: 0x0600160D RID: 5645 RVA: 0x0008E29B File Offset: 0x0008C49B
		public void a(JNSY A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600160E RID: 5646 RVA: 0x0008E2A4 File Offset: 0x0008C4A4
		public UICommandBar t()
		{
			if (this.a is UICommandBar)
			{
				return (UICommandBar)this.a;
			}
			if (this.a is JNSCZ)
			{
				return ((JNSCZ)this.a).t();
			}
			return null;
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x0008E2DE File Offset: 0x0008C4DE
		public bool u()
		{
			return this.v() != null && this.v().UseCompatibleTextRendering;
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x0008E2F5 File Offset: 0x0008C4F5
		public UICommandManager v()
		{
			return this.a.CommandManagerOwner;
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x0008E302 File Offset: 0x0008C502
		internal Janus.Windows.UI.CommandBars.View w()
		{
			if (this.t() != null)
			{
				return this.t().B();
			}
			if (this.a is UIContextMenu)
			{
				return ((UIContextMenu)this.a).p();
			}
			return Janus.Windows.UI.CommandBars.View.SmallIcons;
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x06001612 RID: 5650 RVA: 0x0008E337 File Offset: 0x0008C537
		// (set) Token: 0x06001613 RID: 5651 RVA: 0x0008E33F File Offset: 0x0008C53F
		public JNSCZ ChildMenu
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.C();
					this.j = -1;
					if (this.a != null)
					{
						this.a.Dispose();
					}
					this.a = value;
					this.l = false;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x0008E37E File Offset: 0x0008C57E
		public bool x()
		{
			return this.C;
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x0008E386 File Offset: 0x0008C586
		public void b(bool A_1)
		{
			this.C = A_1;
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x0008E38F File Offset: 0x0008C58F
		internal void b(object A_1, EventArgs A_2)
		{
			this.R();
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x0008E398 File Offset: 0x0008C598
		public Rectangle d(UICommand A_1)
		{
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSE jnse = (JNSE)obj;
					if (jnse.a == A_1)
					{
						return new Rectangle(base.PointToScreen(jnse.c.Location), jnse.c.Size);
					}
				}
			}
			if (this.a != null)
			{
				return this.a.d(A_1);
			}
			return Rectangle.Empty;
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x0008E43C File Offset: 0x0008C63C
		internal JNSE a(int A_1, int A_2)
		{
			foreach (object obj in this.a)
			{
				JNSE jnse = (JNSE)obj;
				if (jnse.a() && jnse.c.Contains(A_1, A_2))
				{
					return jnse;
				}
			}
			if (this.m && this.b != null && this.b.Count > 0)
			{
				foreach (object obj2 in this.b)
				{
					JNSE jnse2 = (JNSE)obj2;
					if (jnse2.c.Contains(A_1, A_2))
					{
						return jnse2;
					}
				}
			}
			return null;
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x0008E52C File Offset: 0x0008C72C
		public JNSE b(int A_1)
		{
			foreach (object obj in this.a)
			{
				JNSE jnse = (JNSE)obj;
				if (jnse.a() && jnse.c.Contains(jnse.c.X, A_1))
				{
					return jnse;
				}
			}
			return null;
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x0008E5A8 File Offset: 0x0008C7A8
		private JNSD b(int A_1, int A_2)
		{
			if (this.c != null && this.c.c.Contains(A_1, A_2))
			{
				return this.c;
			}
			if (this.a != null && this.a.c.Contains(A_1, A_2))
			{
				return this.a;
			}
			if (this.b != null && this.b.c.Contains(A_1, A_2))
			{
				return this.b;
			}
			if (this.d != null && this.d.c.Contains(A_1, A_2))
			{
				return this.d;
			}
			return null;
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x0008E642 File Offset: 0x0008C842
		internal bool y()
		{
			return this.D;
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x0008E64A File Offset: 0x0008C84A
		internal void c(bool A_1)
		{
			this.D = A_1;
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x0008E654 File Offset: 0x0008C854
		protected override void OnResize(EventArgs e)
		{
			if (this.a != null)
			{
				this.a.a(new Rectangle(this.a, new Size(base.Bounds.Width + 4, base.Bounds.Height + 4)));
			}
			base.OnResize(e);
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x0008E6AB File Offset: 0x0008C8AB
		private void a(object A_1, MouseEventArgs A_2)
		{
			this.OnMouseMove(JNSBD.a((Control)A_1, this, A_2));
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x0008E6C0 File Offset: 0x0008C8C0
		private void c(object A_1, EventArgs A_2)
		{
			if (A_1 is UIComboBase)
			{
				((UIComboBase)A_1).OnAcceptChanges(EventArgs.Empty);
			}
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x0008E6DC File Offset: 0x0008C8DC
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (!base.Visible)
			{
				if (this.a != null)
				{
					this.a.DestroyHandle();
					this.a = null;
					return;
				}
			}
			else if (this.a == null && this.n && (this.s || this.a != VisualStyle.Standard) && JNSG.b())
			{
				this.a = new JNSAR();
				this.a.a(new Rectangle(base.Location, new Size(base.Bounds.Width + 4, base.Bounds.Height + 4)), this.s, this.a, this.a);
			}
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x0008E798 File Offset: 0x0008C998
		private void z()
		{
			foreach (object obj in base.Controls)
			{
				Control control = (Control)obj;
				control.Resize -= this.a;
				control.MouseMove -= this.a;
				control.LostFocus -= this.c;
			}
			UICommandBar uicommandBar = this.v().CommandBars.a(this.a.a.BaseCommand);
			if (uicommandBar == null)
			{
				string key = this.v().a(this.a.a.Key);
				uicommandBar = new UICommandBar(key);
				uicommandBar.a(this.a.a.BaseCommand);
				this.v().CommandBars.Add(uicommandBar);
			}
			if (uicommandBar == null || !this.v().CommandBars.Contains(uicommandBar))
			{
				return;
			}
			uicommandBar.d(false);
			Point position = Cursor.Position;
			uicommandBar.FloatingLocation = position;
			if (uicommandBar.K() == null)
			{
				uicommandBar.k = true;
				uicommandBar.DockStyle = BarsDockStyle.Floating;
			}
			Rectangle rectangle = this.d.c;
			rectangle.Inflate(10, 10);
			rectangle.Location = base.PointToScreen(rectangle.Location);
			base.Visible = false;
			uicommandBar.K().a = ResizeMode.Floating;
			JNSBD.a(uicommandBar.K(), true);
			uicommandBar.K().a = position;
			uicommandBar.K().a = new JNSCT(uicommandBar, ResizeMode.Floating, position, this.b);
			uicommandBar.K().a.b.X = (int)((float)this.b.X / (float)base.Width * (float)uicommandBar.FloatingSize.Width);
			uicommandBar.K().a.a = rectangle;
			uicommandBar.K().a.a = this;
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x0008E9A4 File Offset: 0x0008CBA4
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.t() != null && !this.t().Q())
			{
				return;
			}
			if (this.f)
			{
				return;
			}
			if (this.t() != null && this.v().q)
			{
				return;
			}
			if (e.Button == MouseButtons.Left && !this.b.IsEmpty)
			{
				if (this.c(e.X, e.Y))
				{
					this.a(true);
					this.z();
				}
				return;
			}
			if (this.a != null)
			{
				this.a.SelectedCommand = this.a.a;
			}
			JNSD jnsd = this.b(e.X, e.Y);
			this.a(jnsd);
			if (jnsd != null)
			{
				this.b(null);
				this.a(null);
				return;
			}
			JNSE jnse = this.a(e.X, e.Y);
			if (jnse != this.J())
			{
				if (jnse != null && jnse.a != null && !jnse.a.e())
				{
					this.b(null);
					jnse.a.@as();
					this.c = jnse;
					return;
				}
				this.b(jnse);
				if (jnse != null && jnse.a != null && jnse.a.IsParent && jnse.a.IsEnabled && (this.ChildMenu == null || this.ChildMenu.a != jnse))
				{
					this.B();
				}
			}
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x0008EB09 File Offset: 0x0008CD09
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new JNSDA(this);
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x0008EB14 File Offset: 0x0008CD14
		protected override void OnDoubleClick(EventArgs e)
		{
			base.OnDoubleClick(e);
			Point point = base.PointToClient(Cursor.Position);
			JNSE jnse = this.a(point.X, point.Y);
			if (jnse != null && jnse.b() && jnse.a.IsParent)
			{
				foreach (object obj in jnse.a.Commands)
				{
					UICommand uicommand = (UICommand)obj;
					if (uicommand.IsEnabled && uicommand.IsVisible && uicommand.P())
					{
						this.D();
						uicommand.ar();
					}
				}
			}
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x0008EBD4 File Offset: 0x0008CDD4
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.b = Point.Empty;
			if (e.Button == MouseButtons.Left && this.h)
			{
				JNSE jnse = this.a(e.X, e.Y);
				if (jnse != null && jnse.a.d() && (!jnse.a.IsParent || (this.b != null && this.b.a(jnse))))
				{
					if (jnse.a.CommandManager != null && this.t() != null)
					{
						this.t().v = true;
					}
					this.D();
					jnse.a.ar();
					if (this.t() != null)
					{
						this.t().v = false;
					}
					if (this.v() != null)
					{
						this.v().d(null);
					}
					if (jnse.a.IsParent)
					{
						this.p();
					}
				}
			}
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x0008ECC8 File Offset: 0x0008CEC8
		internal bool c(int A_1, int A_2)
		{
			Rectangle rectangle = this.d.c;
			rectangle.Inflate(10, 10);
			return !rectangle.Contains(A_1, A_2);
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x0008ECFC File Offset: 0x0008CEFC
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			this.D();
			if (this.v() != null && this.v().q)
			{
				return;
			}
			JNSD jnsd = this.b(e.X, e.Y);
			if (e.Button == MouseButtons.Left && jnsd != null)
			{
				this.h = false;
				if (jnsd.a == global::a.a("ᒲᓗᓏᓛᓎᓚᓞᓎᓗᓝᒲᓝᓎᓖᓜᒫᓊᓛ"))
				{
					this.F();
					this.Q();
				}
				if (jnsd.a == global::a.a("ᒯᓕᓘᓊᓝᓒᓗᓐᒫᓊᓛ"))
				{
					this.b = new Point(e.X, e.Y);
				}
				return;
			}
			this.h = true;
			JNSE jnse = this.a(e.X, e.Y);
			if (jnse != null && jnse.a.IsParent && jnse.b() && !jnse.a.ag())
			{
				this.a(jnse, false);
			}
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x0008EDEF File Offset: 0x0008CFEF
		protected override void OnMouseEnter(EventArgs e)
		{
			base.OnMouseEnter(e);
			this.t = true;
		}

		// Token: 0x06001629 RID: 5673 RVA: 0x0008EDFF File Offset: 0x0008CFFF
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			if (this.N() != null && !this.B)
			{
				this.a(null);
			}
			this.b(null);
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x0008EE26 File Offset: 0x0008D026
		private Brush a(Color A_1, Color A_2, float A_3)
		{
			return JNSBD.a(JNSBD.a(A_2, A_1, A_3), 255, AlphaMode.Opaque);
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x0008EE3C File Offset: 0x0008D03C
		private void a(Graphics A_1, JNSE A_2)
		{
			if (this.s && !this.G())
			{
				Color a_ = JNSBD.a(ColorName.ControlDark, this.a);
				Color a_2 = JNSBD.a(ColorName.Window, this.a);
				Pen pen = new Pen(JNSBD.a(a_, a_2, 0.7f));
				A_1.DrawLine(pen, A_2.c.X + 1, A_2.c.Y + 3, A_2.c.Right - 2, A_2.c.Y + 3);
				pen.Dispose();
				return;
			}
			if (this.a == VisualStyle.Standard)
			{
				A_1.DrawLine(SystemPens.ControlDark, A_2.c.X + 13, A_2.c.Y + 5, A_2.c.Right - 13, A_2.c.Y + 5);
				A_1.DrawLine(SystemPens.ControlLightLight, A_2.c.X + 13, A_2.c.Y + 6, A_2.c.Right - 13, A_2.c.Y + 6);
				return;
			}
			Pen pen2;
			if (this.s)
			{
				pen2 = new Pen(this.a.K);
			}
			else
			{
				Color a_3 = JNSBD.a(ColorName.ControlDark, this.a);
				Color a_4 = JNSBD.a(ColorName.Window, this.a);
				pen2 = new Pen(JNSBD.a(a_3, a_4, 0.7f));
			}
			A_1.DrawLine(pen2, A_2.c.X + A_2.a.Width + 8, A_2.c.Y + 1, A_2.c.Right, A_2.c.Y + 1);
			pen2.Dispose();
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x0008EFF8 File Offset: 0x0008D1F8
		private void a(Graphics A_1, JNSE A_2, JNSBW A_3, UIFormatStyle A_4, UIFormatStyle A_5)
		{
			UIFormatStyle uiformatStyle = null;
			Rectangle rectangle = A_2.c;
			rectangle.Inflate(-2, -2);
			Brush brush = null;
			Color color = Color.Empty;
			if (this.RealStyle == VisualStyle.OfficeXP)
			{
				if (this.a != null)
				{
					uiformatStyle = new UIFormatStyle(this.a.ImageAreaFormatStyle);
				}
				else
				{
					uiformatStyle = this.a(A_2, A_4, false, false, A_2.c(), false, false);
				}
				color = ControlPaint.Dark(uiformatStyle.BackColor, 0.4f);
				brush = uiformatStyle.a(rectangle);
			}
			else if (this.G())
			{
				if (this.a != null)
				{
					if (this.a != null)
					{
						brush = new SolidBrush(this.a.a);
						color = this.a.b;
					}
					else
					{
						bool flag = A_2 == this.b || A_2.c();
						color = this.a.b(flag, flag);
						brush = this.a.a(A_2.b(), flag, flag);
					}
				}
				else
				{
					if (this.a != null)
					{
						uiformatStyle = new UIFormatStyle(this.a.ImageAreaFormatStyle);
						uiformatStyle.BackColor = uiformatStyle.b();
						uiformatStyle.BackgroundGradientMode = BackgroundGradientMode.Solid;
						uiformatStyle.Blend = -1f;
					}
					else
					{
						uiformatStyle = this.a(A_2, A_4, false, A_2.c(), false, false, false);
					}
					color = ControlPaint.Dark(this.a.StateStyles.FormatStyle.BackColor, 0.4f);
					brush = uiformatStyle.a(rectangle);
				}
			}
			else
			{
				uiformatStyle = A_5;
				rectangle.Inflate(2, 2);
				if (A_2.c() || this.a != null)
				{
					Color backColor = A_5.BackColor;
					JNSBD.a(A_1, backColor, rectangle, BorderStyle.SunkenLight3D);
				}
			}
			if (brush != null)
			{
				A_1.FillRectangle(brush, rectangle);
			}
			if ((A_2 == this.b || A_2.c()) && this.RealStyle != VisualStyle.Standard)
			{
				Pen pen = new Pen(color);
				JNSBD.a(A_1, pen, rectangle);
				pen.Dispose();
			}
			if (this.a != VisualStyle.Standard)
			{
				this.b(A_1, A_2, A_3, A_4, A_4);
			}
			else
			{
				this.b(A_1, A_2, A_3, A_5, A_5);
			}
			if (uiformatStyle != null)
			{
				uiformatStyle.b();
			}
		}

		// Token: 0x0600162D RID: 5677 RVA: 0x0008F20C File Offset: 0x0008D40C
		private void a(Graphics A_1, JNSE A_2, UIFormatStyle A_3, bool A_4, UIFormatStyle A_5)
		{
			if (!A_4 || A_2.c() || A_2.d())
			{
				Rectangle rectangle = A_2.c;
				if (A_2.a)
				{
					JNSBD.a(ColorName.Control, this.a);
					Pen pen;
					if (A_2.a.ak())
					{
						pen = new Pen(JNSBD.a(ColorName.ControlDark, this.a));
					}
					else
					{
						pen = new Pen(ControlPaint.LightLight(JNSBD.a(ColorName.Control, this.a)));
					}
					A_1.DrawLine(pen, rectangle.X, rectangle.Y, rectangle.Right - 1, rectangle.Y);
					pen.Dispose();
					rectangle.Y++;
					rectangle.Height--;
				}
				if (this.a != VisualStyle.Standard)
				{
					rectangle.Inflate(-1, -1);
				}
				else
				{
					rectangle.Inflate(-1, 0);
					if (A_2.c() || A_2.d())
					{
						Janus.Windows.UI.CommandBars.View view = this.w();
						if (view == Janus.Windows.UI.CommandBars.View.LargeIcons && this.q)
						{
							view = Janus.Windows.UI.CommandBars.View.SmallIcons;
						}
						Image image = JNSBD.a(this.ImageList(A_2.a), A_2, view);
						if (image != null)
						{
							rectangle.X += this.b.Width - 1;
							rectangle.Width -= this.b.Width - 1;
						}
						else if (A_2.a.IsChecked)
						{
							int width;
							if (this.D)
							{
								width = A_2.b.Width;
							}
							else
							{
								width = A_2.a.Width;
							}
							rectangle.X += width - 1;
							rectangle.Width -= width - 1;
						}
					}
				}
				Brush brush = null;
				bool flag = false;
				Pen pen2;
				if (this.a != null)
				{
					pen2 = this.a.a(A_2.c() || A_2 == this.b, false);
					brush = this.a.a(A_2.b(), false, A_2 == this.b || A_2.c());
					if (brush != null)
					{
						A_1.FillRectangle(brush, rectangle);
					}
					flag = true;
				}
				else
				{
					pen2 = new Pen(A_3.a(A_2.c() || A_2.d(), false, this.a));
					JNSBD.a(A_1, A_3, this.d, rectangle);
				}
				if (this.a != VisualStyle.Standard && (A_2.c() || A_2.d()) && !this.f)
				{
					JNSBD.a(A_1, pen2, rectangle);
				}
				if (pen2 != null)
				{
					pen2.Dispose();
				}
				if (flag && brush != null)
				{
					brush.Dispose();
					return;
				}
			}
			else if (this.a == null)
			{
				Rectangle a_ = A_2.b;
				a_.Width += A_2.c.Right - A_2.b.Right;
				a_.Inflate(-1, -1);
				JNSBD.a(A_1, A_3, this.d, a_);
				if (A_2.a.ak() && A_4 && this.a != VisualStyle.Standard)
				{
					JNSBD.a(A_1, A_5, this.d, A_2.a);
					return;
				}
			}
			else if (A_2.a.ak() && A_4)
			{
				Brush brush2 = this.a.b(A_2.a);
				if (brush2 != null)
				{
					A_1.FillRectangle(brush2, A_2.a);
					brush2.Dispose();
				}
			}
		}

		// Token: 0x0600162E RID: 5678 RVA: 0x0008F56C File Offset: 0x0008D76C
		private bool a(Graphics A_1, Rectangle A_2)
		{
			Brush brush = null;
			if (!this.m && this.b.Height > 0 && this.b.Width > 0 && this.a != VisualStyle.Standard)
			{
				if (this.a != null)
				{
					brush = this.a.a(this.b);
					if (brush != null)
					{
						A_1.FillRectangle(brush, this.b);
					}
					if (this.RealStyle != VisualStyle.Office2007)
					{
						goto IL_1AA;
					}
					using (Pen pen = new Pen(Color.FromArgb(197, 197, 197)))
					{
						A_1.DrawLine(pen, this.b.Right - 1, this.b.Y, this.b.Right - 1, this.b.Bottom - 1);
						goto IL_1AA;
					}
				}
				if (this.G())
				{
					Rectangle rectangle = this.b;
					rectangle.Width = 24;
					brush = this.a.ImageAreaFormatStyle.a(rectangle);
					JNSBD.a(A_1, this.a.ImageAreaFormatStyle, A_2, rectangle);
					if (this.b.Width > 24)
					{
						Brush brush2 = new SolidBrush(this.a.ImageAreaFormatStyle.BackColorGradient);
						if (brush2 != null)
						{
							rectangle.X = rectangle.Right;
							rectangle.Width = this.b.Right - rectangle.Width;
							A_1.FillRectangle(brush2, rectangle);
							brush2.Dispose();
						}
					}
				}
				else
				{
					brush = this.a.ImageAreaFormatStyle.a(this.b);
					JNSBD.a(A_1, this.a.ImageAreaFormatStyle, A_2, this.b);
				}
				IL_1AA:
				if (brush != null)
				{
					brush.Dispose();
					brush = null;
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600162F RID: 5679 RVA: 0x0008F744 File Offset: 0x0008D944
		private void a(Graphics A_1, UIFormatStyle A_2, JNSBW A_3, Rectangle A_4)
		{
			bool flag = this.a(A_1, A_4);
			UIFormatStyle uiformatStyle = new UIFormatStyle(this.a.InfrequentItemsFormatStyle);
			foreach (object obj in this.a)
			{
				JNSE jnse = (JNSE)obj;
				if (!jnse.c && jnse.a() && (!this.f || !jnse.a.ak()) && !Rectangle.Intersect(A_4, jnse.c).IsEmpty)
				{
					UIFormatStyle uiformatStyle2 = this.a(jnse, A_2, jnse.d(), jnse.c(), jnse.a.ak(), false, false);
					if (this.m)
					{
						this.a(A_1, jnse, A_3, uiformatStyle2, A_2);
					}
					else if (jnse.a.ag())
					{
						this.a(A_1, jnse);
					}
					else
					{
						this.a(A_1, jnse, uiformatStyle2, flag, uiformatStyle);
						this.b(A_1, jnse, A_3, uiformatStyle2, A_2);
						if (this.m && this.a == VisualStyle.OfficeXP)
						{
							Color baseColor = A_2.BackColor;
							if (baseColor.IsEmpty)
							{
								baseColor = JNSBD.a(ColorName.Control, this.a);
							}
							Pen pen = new Pen(ControlPaint.Dark(baseColor, 0.4f));
							pen.Dispose();
						}
					}
					uiformatStyle2.b();
				}
			}
			if (this.d != null && !Rectangle.Intersect(A_4, this.d.c).IsEmpty)
			{
				if (this.a != null)
				{
					this.a.a(A_1, this.d);
				}
				else if (this.a == VisualStyle.Standard)
				{
					Rectangle rect = this.d.c;
					rect.Inflate(-1, -1);
					if (this.d.c() || this.d.d())
					{
						A_1.FillRectangle(SystemBrushes.ActiveCaption, rect);
					}
					else
					{
						A_1.FillRectangle(SystemBrushes.InactiveCaption, rect);
					}
				}
				else
				{
					UIFormatStyle uiformatStyle2;
					if (this.G() && !this.d.c() && !this.d.d())
					{
						uiformatStyle2 = new UIFormatStyle(this.a.ImageAreaFormatStyle);
						if (!uiformatStyle2.BackColorGradient.IsEmpty)
						{
							uiformatStyle2.BackColor = JNSBD.a(JNSBD.a(ColorName.Control, this.a), JNSBD.a(ColorName.Window, this.a), 0.87f);
							uiformatStyle2.BackgroundGradientMode = BackgroundGradientMode.Solid;
						}
					}
					else
					{
						uiformatStyle2 = this.a(this.d, this.a.ImageAreaFormatStyle);
					}
					this.a(A_1, this.d, uiformatStyle2, false);
					uiformatStyle2.b();
				}
			}
			if (this.c != null && !Rectangle.Intersect(A_4, this.c.c).IsEmpty)
			{
				if (this.a != null)
				{
					Rectangle rectangle = this.c.c;
					rectangle.Inflate(-1, -1);
					Brush brush = this.a.a(true, this.c.d(), this.c.c());
					if (brush != null)
					{
						A_1.FillRectangle(brush, rectangle);
						brush.Dispose();
					}
					if (this.c.d() || this.c.c())
					{
						using (Pen pen2 = new Pen(this.a.b(this.c.c(), this.c.d())))
						{
							JNSBD.a(A_1, pen2, rectangle);
						}
					}
					Image a_ = JNSBD.a(JNSAC.f());
					rectangle.Inflate(0, -1);
					this.a(A_1, rectangle, false, a_);
				}
				else
				{
					UIFormatStyle uiformatStyle2 = this.a(this.c, A_2);
					if (this.a == VisualStyle.Standard)
					{
						uiformatStyle2 = uiformatStyle2.a(this.a.InfrequentItemsFormatStyle);
					}
					this.a(A_1, this.c, uiformatStyle2, flag);
					uiformatStyle2.b();
				}
			}
			if (this.b != null && !Rectangle.Intersect(A_4, this.b.c).IsEmpty)
			{
				this.a(A_1, this.b, null, A_2.BackColor, Color.Empty, A_2.ForeColor, flag);
			}
			if (this.a != null && !Rectangle.Intersect(A_4, this.a.c).IsEmpty)
			{
				this.a(A_1, this.a, null, A_2.BackColor, Color.Empty, A_2.ForeColor, flag);
			}
			this.a.ImageAreaFormatStyle.b();
			uiformatStyle.b();
		}

		// Token: 0x06001630 RID: 5680 RVA: 0x0008FC10 File Offset: 0x0008DE10
		private void b(Graphics A_1, UIFormatStyle A_2, JNSBW A_3, Rectangle A_4)
		{
			UIFormatStyle uiformatStyle = null;
			UIFormatStyle uiformatStyle2 = new UIFormatStyle(A_2);
			uiformatStyle2.ForeColor = JNSBD.a(ColorName.HighlightText, this.a);
			uiformatStyle2.BackColor = JNSBD.a(ColorName.Highlight, this.a);
			foreach (object obj in this.a)
			{
				JNSE jnse = (JNSE)obj;
				if (jnse.a() && (!this.f || !jnse.a.ak()) && !Rectangle.Intersect(A_4, jnse.c).IsEmpty)
				{
					if (jnse.a.ag())
					{
						uiformatStyle = this.a(jnse, A_2, false, false, false, false, true);
						this.a(A_1, jnse);
					}
					else if (jnse.c() || jnse.d())
					{
						Rectangle rect = jnse.c;
						A_1.FillRectangle(SystemBrushes.Highlight, rect);
						this.b(A_1, jnse, A_3, uiformatStyle2, uiformatStyle2);
					}
					else
					{
						uiformatStyle = this.a(jnse, A_2, jnse.d(), jnse.c(), jnse.a.ak(), jnse.a.IsChecked, true);
						this.b(A_1, jnse, A_3, uiformatStyle, A_2);
					}
					if (uiformatStyle != null)
					{
						uiformatStyle.b();
					}
				}
			}
			if (this.c != null && !Rectangle.Intersect(A_4, this.c.c).IsEmpty)
			{
				if (this.c.c())
				{
					this.a(A_1, this.c, uiformatStyle2, false);
				}
				else
				{
					this.a(A_1, this.c, A_2, false);
				}
			}
			if (this.b != null && !Rectangle.Intersect(A_4, this.b.c).IsEmpty)
			{
				this.a(A_1, this.b, null, A_2.BackColor, Color.Empty, A_2.ForeColor, false);
			}
			if (this.a != null && !Rectangle.Intersect(A_4, this.a.c).IsEmpty)
			{
				this.a(A_1, this.a, null, A_2.BackColor, Color.Empty, A_2.ForeColor, false);
			}
			if (this.d != null)
			{
				Rectangle a_ = this.d.c;
				a_.Inflate((40 - this.d.c.Width) / 2, -1);
				a_.Height--;
				if (this.d.c() || this.d.d())
				{
					A_1.FillRectangle(SystemBrushes.Highlight, this.d.c);
				}
				this.a.a(A_1, a_, false);
			}
			uiformatStyle2.b();
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x0008FED4 File Offset: 0x0008E0D4
		private void b(Graphics A_1, Rectangle A_2)
		{
			A_2.X = this.d.Left + this.b.Width;
			A_2.Width = this.d.Width - this.b.Width * 2;
			Pen pen = new Pen(Color.Black, 2f);
			JNSBD.a(A_1, pen, A_2);
			pen.Dispose();
		}

		// Token: 0x06001632 RID: 5682 RVA: 0x0008FF40 File Offset: 0x0008E140
		private void b(Graphics A_1)
		{
			int num = 0;
			JNSE jnse = null;
			if (this.a.Count == 0)
			{
				if (this.d != null)
				{
					num += this.d.c.Height;
				}
			}
			else if (this.j >= this.a.Count)
			{
				jnse = (JNSE)this.a.a(this.a.Count - 1);
			}
			else
			{
				jnse = (JNSE)this.a.a(this.j);
			}
			if (this.z)
			{
				if (this.j < this.a.Count - 1)
				{
					JNSE jnse2 = (JNSE)this.a.a(this.j + 1);
					if (!jnse2.a.ag())
					{
						num = jnse2.c.Top;
					}
					else
					{
						num = jnse.c.Bottom - 6;
					}
				}
				else
				{
					num = jnse.c.Bottom - 6;
				}
			}
			else
			{
				num = jnse.c.Top;
			}
			int num2 = base.ClientRectangle.Left + 1;
			int num3 = base.ClientRectangle.Width - 3;
			Point point = base.PointToScreen(new Point(num2, num));
			num2 = point.X;
			num = point.Y;
			Color backColor = JNSBD.a(ColorName.Window, this.a);
			ControlPaint.DrawReversibleLine(new Point(num2, num), new Point(num2, num + 5), backColor);
			ControlPaint.DrawReversibleLine(new Point(num2 + 1, num + 1), new Point(num2 + 1, num + 4), backColor);
			ControlPaint.DrawReversibleLine(new Point(num2 + 2, num + 2), new Point(num2 + num3, num + 2), backColor);
			ControlPaint.DrawReversibleLine(new Point(num2 + 2, num + 3), new Point(num2 + num3, num + 3), backColor);
			ControlPaint.DrawReversibleLine(new Point(num2 + num3, num), new Point(num2 + num3, num + 5), backColor);
			ControlPaint.DrawReversibleLine(new Point(num2 + num3 - 1, num + 1), new Point(num2 + num3 - 1, num + 4), backColor);
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x00090144 File Offset: 0x0008E344
		private JNSBW A()
		{
			JNSBW jnsbw = new JNSBW(!this.u());
			jnsbw.a(false);
			jnsbw.a(StringAlignment.Near);
			jnsbw.b(StringAlignment.Center);
			jnsbw.c(this.v);
			return jnsbw;
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x00090184 File Offset: 0x0008E384
		protected override void OnPaint(PaintEventArgs e)
		{
			this.j = -1;
			JNSBW jnsbw = this.A();
			if (this.c)
			{
				UICommand uicommand = null;
				if (this.J() != null && this.J().a != null)
				{
					uicommand = this.c.a;
				}
				this.a(e.Graphics, jnsbw);
				if (uicommand != null)
				{
					this.b(this.a.a(uicommand));
					this.C();
				}
			}
			UIFormatStyle uiformatStyle = null;
			if (this.s)
			{
				if (!this.G())
				{
					uiformatStyle = new UIFormatStyle();
					uiformatStyle.BackColor = SystemColors.Menu;
					uiformatStyle.ForeColor = JNSBD.a(ColorName.ControlText, this.a);
				}
				else
				{
					if (this.a == null)
					{
						this.a = new JNSAX(global::a.a("ᒶᓎᓗᓞ"), this.a, this.a, this.a);
					}
					uiformatStyle = new UIFormatStyle(this.a.StateStyles.FormatStyle);
				}
			}
			else
			{
				uiformatStyle = new UIFormatStyle(this.a.StateStyles.FormatStyle);
			}
			if (this.a == null)
			{
				JNSBD.a(e.Graphics, uiformatStyle, e.ClipRectangle, this.d);
			}
			else
			{
				this.a.a(e.Graphics, this.d);
			}
			if (!this.c.IsEmpty)
			{
				UIFormatStyle uiformatStyle2 = new UIFormatStyle(this.a.SidebarFormatStyle);
				JNSBD.a(e.Graphics, uiformatStyle2, this.d, this.c);
				uiformatStyle2.b();
			}
			if (!this.s || this.G())
			{
				this.a(e.Graphics, uiformatStyle, jnsbw, e.ClipRectangle);
				this.a(e.Graphics, uiformatStyle);
			}
			else
			{
				this.b(e.Graphics, uiformatStyle, jnsbw, e.ClipRectangle);
				JNSBD.a(e.Graphics, SystemPens.ControlDark, this.d);
			}
			if (this.m && this.b != null && this.b.Count > 0)
			{
				foreach (object obj in this.b)
				{
					JNSE jnse = (JNSE)obj;
					jnse.a.a(e.Graphics, this.a, jnse, jnse.a.Y(), jnsbw, e.ClipRectangle);
				}
			}
			if (this.o() != null)
			{
				this.b(e.Graphics, this.o().c);
			}
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			uiformatStyle.b();
			this.a.a();
			jnsbw.c();
		}

		// Token: 0x06001635 RID: 5685 RVA: 0x00090444 File Offset: 0x0008E644
		private void a(Graphics A_1, UIFormatStyle A_2)
		{
			Color color = A_2.BackColor;
			if (color.IsEmpty)
			{
				color = JNSBD.a(ColorName.Control, this.a);
			}
			if (this.a != VisualStyle.Standard)
			{
				Pen pen;
				if (this.a != null && this.G())
				{
					color = this.a.x;
					pen = new Pen(this.a.T);
				}
				else
				{
					pen = new Pen(ControlPaint.Dark(color, 0.4f));
				}
				JNSBD.a(A_1, pen, this.d);
				if (this.a is UICommandBar && (!this.G() || !this.m))
				{
					if (this.a != null)
					{
						pen = new Pen(color);
					}
					else
					{
						pen = new Pen(A_2.a());
					}
					Point point = this.e.Location;
					point = base.PointToClient(point);
					if (this.d)
					{
						if (!this.e)
						{
							A_1.DrawLine(pen, point.X + 1, this.d.Y, point.X + this.e.Width - 2, this.d.Y);
						}
						else
						{
							A_1.DrawLine(pen, point.X + 1, this.d.Bottom - 1, point.X + this.e.Width - 2, this.d.Bottom - 1);
						}
					}
					else if (!this.e)
					{
						A_1.DrawLine(pen, this.d.X, point.Y + 1, this.d.X, point.Y + this.e.Height - 2);
					}
					else
					{
						A_1.DrawLine(pen, this.d.Right - 1, point.Y + 1, this.d.Right - 1, point.Y + this.e.Height - 2);
					}
					pen.Dispose();
					return;
				}
				if (this.a is JNSCZ && this.a == VisualStyle.OfficeXP && ((JNSCZ)this.a).m && !this.a.c)
				{
					pen = new Pen(this.a.ImageAreaFormatStyle.a());
					Point point2 = this.a.Location;
					point2 = base.PointToClient(point2);
					if (!this.e)
					{
						A_1.DrawLine(pen, this.d.X, point2.Y + 1, this.d.X, point2.Y + this.a.Height - 6);
					}
					else
					{
						A_1.DrawLine(pen, this.d.Right - 1, point2.Y + 1, this.d.Right - 1, point2.Y + this.a.Height - 6);
					}
					pen.Dispose();
					return;
				}
			}
			else
			{
				Rectangle rectangle = this.d;
				Pen pen2 = new Pen(color);
				A_1.DrawLine(pen2, rectangle.X, rectangle.Y, rectangle.Right - 1, rectangle.Y);
				A_1.DrawLine(pen2, rectangle.X, rectangle.Y, rectangle.X, rectangle.Bottom - 1);
				pen2.Dispose();
				pen2 = new Pen(ControlPaint.DarkDark(color));
				A_1.DrawLine(pen2, rectangle.Right - 1, rectangle.Y, rectangle.Right - 1, rectangle.Bottom - 1);
				A_1.DrawLine(pen2, rectangle.X, rectangle.Bottom - 1, rectangle.Right - 1, rectangle.Bottom - 1);
				pen2.Dispose();
				rectangle.Inflate(-1, -1);
				pen2 = new Pen(ControlPaint.LightLight(color));
				A_1.DrawLine(pen2, rectangle.X, rectangle.Y, rectangle.Right - 1, rectangle.Y);
				A_1.DrawLine(pen2, rectangle.X, rectangle.Y, rectangle.X, rectangle.Bottom - 1);
				pen2.Dispose();
				pen2 = new Pen(ControlPaint.Dark(color, 0f));
				A_1.DrawLine(pen2, rectangle.Right - 1, rectangle.Y, rectangle.Right - 1, rectangle.Bottom - 1);
				A_1.DrawLine(pen2, rectangle.X, rectangle.Bottom - 1, rectangle.Right - 1, rectangle.Bottom - 1);
				pen2.Dispose();
			}
		}

		// Token: 0x06001636 RID: 5686 RVA: 0x000908E8 File Offset: 0x0008EAE8
		private void b(Graphics A_1, JNSE A_2, JNSBW A_3, UIFormatStyle A_4, UIFormatStyle A_5)
		{
			if (A_2.a.P() && A_2.a.IsEnabled)
			{
				A_4.FontBold = TriState.True;
			}
			this.a(A_1, A_2, A_3, A_4.a(this.Font), A_4.a(), A_5, A_4.BackColor, A_4.ForeColor);
		}

		// Token: 0x06001637 RID: 5687 RVA: 0x00090944 File Offset: 0x0008EB44
		private void a(Graphics A_1, Rectangle A_2, UIFormatStyle A_3, bool A_4, bool A_5, bool A_6)
		{
			A_2.Inflate(2, 2);
			if (A_4)
			{
				JNSAX.b(A_1, A_2, A_5);
				return;
			}
			if (A_3 != null)
			{
				Pen pen;
				if (A_6)
				{
					Brush brush = A_3.a(A_2);
					if (brush != null)
					{
						A_1.FillRectangle(brush, A_2);
					}
					pen = new Pen(A_3.a(A_5, true, this.a));
				}
				else if (A_3.ForeColor.IsEmpty)
				{
					pen = new Pen(SystemColors.GrayText);
				}
				else
				{
					pen = new Pen(A_3.ForeColor);
				}
				JNSBD.a(A_1, pen, A_2);
				pen.Dispose();
			}
		}

		// Token: 0x06001638 RID: 5688 RVA: 0x000909D8 File Offset: 0x0008EBD8
		private void a(Graphics A_1, JNSE A_2, Rectangle A_3, UIFormatStyle A_4, Color A_5)
		{
			UIFormatStyle uiformatStyle = null;
			if (this.a != VisualStyle.Standard)
			{
				if (this.a != null)
				{
					this.a.a(A_1, A_3, A_2);
				}
				else
				{
					if (!this.s || this.G())
					{
						uiformatStyle = this.a(A_2, A_4, true, A_2.c(), A_2.a.ak(), true, false);
					}
					this.a(A_1, A_3, uiformatStyle, this.s && !this.G(), A_2.c(), A_2.b());
				}
			}
			else
			{
				Color color = JNSBD.a(ColorName.Control, this.a);
				if (A_2.b() && (!A_2.c() || A_2.d()))
				{
					Brush brush = JNSBD.a(color);
					if (brush != null)
					{
						A_1.FillRectangle(brush, A_3);
						brush.Dispose();
					}
				}
				JNSBD.a(A_1, color, A_3, BorderStyle.SunkenLight3D);
			}
			if (uiformatStyle != null)
			{
				uiformatStyle.b();
			}
		}

		// Token: 0x06001639 RID: 5689 RVA: 0x00090AB8 File Offset: 0x0008ECB8
		private void a(Graphics A_1, JNSE A_2, JNSBW A_3, Font A_4, Brush A_5, UIFormatStyle A_6, Color A_7, Color A_8)
		{
			try
			{
				Rectangle rectangle = A_2.a;
				if (A_2.a)
				{
					rectangle.Y++;
					rectangle.Height--;
				}
				Size size = Size.Empty;
				bool flag = A_2.a.IsChecked;
				if (A_7.IsEmpty)
				{
					A_7 = JNSBD.a(ColorName.Control, this.a);
				}
				if (A_2.a.q() != null)
				{
					size = this.a(this.w(), A_2.a);
					rectangle.X += (rectangle.Width - size.Width) / 2;
					rectangle.Y += (rectangle.Height - size.Height) / 2;
					rectangle.Size = size;
					if (flag && !this.D)
					{
						this.a(A_1, A_2, rectangle, A_6, A_7);
						flag = false;
					}
					if (!A_2.a.n().IsEmpty && A_2.a.CommandType == CommandType.ColorPickerCommand)
					{
						ImageAttributes imageAttributes = new ImageAttributes();
						imageAttributes.SetRemapTable(new ColorMap[]
						{
							new ColorMap
							{
								NewColor = (Color)A_2.a.ControlValue,
								OldColor = A_2.a.n()
							}
						}, ColorAdjustType.Bitmap);
						JNSBD.a(A_1, A_2.a.q(), null, -1, null, rectangle, A_2.b(), A_2.c() || A_2.d(), false, A_7, this.a, this.s, imageAttributes);
						imageAttributes.Dispose();
					}
					else
					{
						JNSBD.a(A_1, A_2.a.q(), null, -1, null, rectangle, A_2.b(), A_2.c() || A_2.d(), false, A_7, this.a, this.s, null);
					}
				}
				else
				{
					Janus.Windows.UI.CommandBars.View view = this.w();
					if (view == Janus.Windows.UI.CommandBars.View.LargeIcons && this.q)
					{
						view = Janus.Windows.UI.CommandBars.View.SmallIcons;
					}
					ImageList imageList = this.ImageList(A_2.a);
					Image image = JNSBD.a(imageList, A_2, view);
					int a_ = JNSBD.a(imageList, A_2, view);
					if (image != null)
					{
						size = this.a(this.w(), A_2.a);
						rectangle.X += (rectangle.Width - size.Width) / 2;
						rectangle.Y += (rectangle.Height - size.Height) / 2;
						rectangle.Size = size;
						if (flag && !this.D)
						{
							Rectangle a_2 = rectangle;
							if (!this.s && this.a == VisualStyle.Standard)
							{
								a_2.Inflate(2, 2);
							}
							this.a(A_1, A_2, a_2, A_6, A_7);
							flag = false;
						}
						else if (!this.s && A_2.c() && this.a == VisualStyle.Standard)
						{
							Rectangle a_3 = rectangle;
							a_3.Inflate(2, 2);
							JNSBD.a(A_1, JNSBD.a(ColorName.Control, this.a), a_3, BorderStyle.RaisedLight3D);
						}
						if (!A_2.a.n().IsEmpty && A_2.a.CommandType == CommandType.ColorPickerCommand)
						{
							ImageAttributes imageAttributes2 = new ImageAttributes();
							imageAttributes2.SetRemapTable(new ColorMap[]
							{
								new ColorMap
								{
									NewColor = (Color)A_2.a.ControlValue,
									OldColor = A_2.a.n()
								}
							}, ColorAdjustType.Bitmap);
							JNSBD.a(A_1, null, image, a_, imageList, rectangle, A_2.b(), A_2.c() || A_2.d(), false, A_7, this.a, this.s, imageAttributes2);
							imageAttributes2.Dispose();
						}
						else
						{
							JNSBD.a(A_1, null, image, a_, imageList, rectangle, A_2.b(), A_2.c() || A_2.d(), false, A_7, this.a, this.s, null);
						}
					}
				}
				if (!A_2.b() && this.a == VisualStyle.Standard)
				{
					if (A_2.c() || A_2.d())
					{
						Color a_4 = JNSBD.a(ColorName.GrayText, this.a);
						A_3.a(A_1, A_2.a, A_2.b, A_4, a_4);
						if (A_2.a() != global::a.a(""))
						{
							A_3.a(StringAlignment.Far);
							A_3.a(A_1, A_2.a(), A_2.b, A_4, a_4);
							A_3.a(StringAlignment.Near);
						}
					}
					else
					{
						ControlPaint.DrawStringDisabled(A_1, A_2.a, A_4, A_7, A_2.b, A_3.a());
						if (A_2.a() != global::a.a(""))
						{
							A_3.a(StringAlignment.Far);
							ControlPaint.DrawStringDisabled(A_1, A_2.a(), A_4, A_7, A_2.b, A_3.a());
							A_3.a(StringAlignment.Near);
						}
					}
				}
				else if (A_5 != null)
				{
					Rectangle a_5 = A_2.b;
					if (A_2.a)
					{
						a_5.Y++;
						a_5.Height--;
					}
					A_3.a(A_1, A_2.a, a_5, A_4, A_5);
					if (A_2.a() != global::a.a(""))
					{
						A_3.a(StringAlignment.Far);
						A_3.a(A_1, A_2.a(), a_5, A_4, A_5);
						A_3.a(StringAlignment.Near);
					}
				}
				if (A_2.a.IsParent)
				{
					if (this.m)
					{
						if (A_8 == Color.Empty)
						{
							if (!A_2.b())
							{
								A_8 = JNSBD.a(ColorName.GrayText, this.a);
							}
							else
							{
								A_8 = JNSBD.a(ColorName.ControlText, this.a);
							}
						}
						Rectangle a_6;
						if (!this.s || this.G())
						{
							a_6 = new Rectangle(A_2.c.Right - 19, A_2.c.Y, 17, A_2.c.Height);
						}
						else
						{
							a_6 = new Rectangle(A_2.c.Right - 17, A_2.c.Y, 17, A_2.c.Height);
						}
						if (!A_2.b() && this.a == VisualStyle.Standard)
						{
							if (A_2.c() || A_2.d() || this.s)
							{
								Pen pen = new Pen(JNSBD.a(ColorName.GrayText, this.a));
								JNSBD.b(A_1, 10, a_6, 1, pen);
								pen.Dispose();
							}
							else
							{
								JNSBD.b(A_1, 10, a_6, 1, A_7);
							}
						}
						else
						{
							Pen pen2 = new Pen(A_8);
							JNSBD.b(A_1, 10, a_6, 1, pen2);
							pen2.Dispose();
						}
					}
					else
					{
						Rectangle a_6;
						if (!this.s || this.G())
						{
							a_6 = new Rectangle(A_2.c.Right - 19, A_2.c.Y, 17, A_2.c.Height);
						}
						else
						{
							a_6 = new Rectangle(A_2.c.Right - 17, A_2.c.Y, 17, A_2.c.Height);
						}
						if (!A_2.b() && this.a == VisualStyle.Standard)
						{
							if (A_2.c() || A_2.d() || this.s)
							{
								Pen pen3 = new Pen(JNSBD.a(ColorName.GrayText, this.a));
								JNSBD.a(A_1, 17, a_6, 1, pen3);
								pen3.Dispose();
							}
							else
							{
								JNSBD.a(A_1, 17, a_6, 1, A_7);
							}
						}
						else
						{
							Pen pen4 = new Pen(A_8);
							JNSBD.a(A_1, 17, a_6, 1, pen4);
							pen4.Dispose();
						}
					}
				}
				if (flag)
				{
					size = new Size(16, 16);
					if (!this.s && this.a == VisualStyle.Standard)
					{
						size = new Size(20, 20);
					}
					if (this.w() == Janus.Windows.UI.CommandBars.View.LargeIcons)
					{
						size = new Size(rectangle.Size.Height, rectangle.Size.Height);
						if (this.s || this.a != VisualStyle.Standard)
						{
							size.Height -= 8;
							size.Width -= 8;
						}
					}
					if (this.D)
					{
						rectangle = A_2.b;
					}
					rectangle.X += (rectangle.Width - size.Width) / 2;
					rectangle.Y += (rectangle.Height - size.Height) / 2;
					rectangle.Size = size;
					if (!this.s || this.G())
					{
						this.a(A_1, A_2, rectangle, A_6, JNSBD.a(ColorName.Control, this.a));
					}
					Image image2 = JNSBD.a(JNSAC.e());
					if (image2 != null)
					{
						JNSBD.a(A_1, image2, rectangle, A_8);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x00091394 File Offset: 0x0008F594
		private void a(Graphics A_1, JNSD A_2, UIFormatStyle A_3, bool A_4)
		{
			Brush a_ = A_3.a(A_2.c);
			if (A_3.ForeColor.IsEmpty)
			{
				A_3.ForeColor = JNSBD.a(ColorName.ControlText, this.a);
			}
			this.a(A_1, A_2, a_, A_3.BackColor, A_3.a(A_2.c() || A_2.d(), false, this.a), A_3.ForeColor, A_4);
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x00091408 File Offset: 0x0008F608
		private void a(Graphics A_1, JNSD A_2, Brush A_3, Color A_4, Color A_5, Color A_6, bool A_7)
		{
			Rectangle rectangle = A_2.c;
			if (A_3 != null)
			{
				if ((!A_7 && this.a != VisualStyle.Standard) || A_2.c() || A_2.d())
				{
					rectangle.Inflate(-1, -1);
					A_1.FillRectangle(A_3, rectangle);
					if (this.a != VisualStyle.Standard && (A_2.c() || A_2.d()) && !this.f)
					{
						Pen pen = new Pen(A_5);
						JNSBD.a(A_1, pen, rectangle);
						pen.Dispose();
					}
				}
				else if (this.a != VisualStyle.Standard && !this.s)
				{
					rectangle.Width -= this.b.Width;
					rectangle.X += this.b.Width;
					rectangle.Inflate(-1, -1);
					A_1.FillRectangle(A_3, rectangle);
				}
			}
			if (A_2.a == global::a.a("ᒯᓕᓘᓊᓝᓒᓗᓐᒫᓊᓛ"))
			{
				int num = 3;
				int num2 = rectangle.Y + 1;
				Pen pen2;
				if (A_2.c() || A_2.d())
				{
					pen2 = new Pen(JNSBD.a(ColorName.Highlight, this.a));
					num = 2;
					num2++;
				}
				else
				{
					Brush brush = new SolidBrush(JNSBD.a(A_6, A_4, 0.2f));
					pen2 = new Pen(brush);
					brush.Dispose();
				}
				int num3 = rectangle.X + (rectangle.Width - 33) / 2;
				if (num3 < 0)
				{
					num3 = 0;
				}
				for (int i = 0; i < num; i++)
				{
					A_1.DrawLine(pen2, num3, num2, num3 + 33, num2);
					num2 += 2;
				}
			}
			Image image = null;
			if (A_2.a == global::a.a("ᒲᓗᓏᓛᓎᓚᓞᓎᓗᓝᒲᓝᓎᓖᓜᒫᓊᓛ"))
			{
				if (this.a == VisualStyle.Standard && A_2.c() && A_2.c())
				{
					JNSBD.a(A_1, JNSBD.a(ColorName.Control, this.a), rectangle, BorderStyle.RaisedLight3D);
				}
				image = JNSBD.a(JNSAC.f());
				if (this.G())
				{
					Rectangle a_ = A_2.c;
					a_.Inflate(0, -2);
					this.a(A_1, a_, A_2.c(), image);
					return;
				}
			}
			else if (A_2.a == global::a.a("ᒫᓘᓝᓝᓘᓖᒻᓎᓋᓊᓛ"))
			{
				image = JNSBD.a(JNSAC.l());
			}
			else if (A_2.a == global::a.a("ᒽᓘᓙᒻᓎᓋᓊᓛ"))
			{
				image = JNSBD.a(JNSAC.F());
			}
			if (image != null)
			{
				rectangle = A_2.c;
				JNSBD.a(A_1, image, rectangle, A_6);
			}
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x00091684 File Offset: 0x0008F884
		public void a(Graphics A_1, Rectangle A_2, bool A_3, Image A_4)
		{
			A_2.Height--;
			A_2.X += (A_2.Width - A_2.Height) / 2;
			A_2.Width = A_2.Height;
			GraphicsPath graphicsPath = new GraphicsPath();
			A_2.Inflate(1, 1);
			graphicsPath.AddEllipse(A_2);
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			Color color;
			if (this.a == null)
			{
				color = JNSBD.a(this.a.ImageAreaFormatStyle.a(), this.a.ImageAreaFormatStyle.b(), 0.5f);
			}
			else
			{
				color = JNSBD.a(this.a.y, this.a.z, 0.5f);
			}
			PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterPoint = new Point(A_2.X, A_2.Y);
			pathGradientBrush.SurroundColors = new Color[]
			{
				color
			};
			pathGradientBrush.CenterColor = Color.White;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			A_2.Inflate(-1, -1);
			A_1.FillEllipse(pathGradientBrush, A_2);
			Pen pen = new Pen(pathGradientBrush);
			A_1.DrawEllipse(pen, A_2);
			A_1.SmoothingMode = smoothingMode;
			pen.Dispose();
			graphicsPath.Dispose();
			pathGradientBrush.Dispose();
			A_2.Offset(1, 1);
			if (A_4 != null)
			{
				Rectangle destRect = new Rectangle(A_2.Left + (A_2.Width - A_4.Width) / 2, A_2.Top + (A_2.Height - A_4.Height) / 2, A_4.Width, A_4.Height);
				destRect.Offset(-1, 0);
				A_1.DrawImage(A_4, destRect, 0, 0, A_4.Width, A_4.Height, GraphicsUnit.Pixel);
			}
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x00091850 File Offset: 0x0008FA50
		private void B()
		{
			if (this.a == null)
			{
				this.a = new Timer();
				if (this.b != null && this.b.a(this.c))
				{
					this.a.Interval = 600;
				}
				else
				{
					this.a.Interval = 400;
				}
				this.a.Tick += this.g;
			}
			this.a.Start();
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x000918D0 File Offset: 0x0008FAD0
		private void c(int A_1)
		{
			if (this.d == null)
			{
				this.d = new Timer();
				this.d.Tick += this.f;
				this.d.Interval = A_1;
				this.d.Start();
			}
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x00091920 File Offset: 0x0008FB20
		private void d(int A_1)
		{
			if (this.c == null)
			{
				this.c = new Timer();
				this.c.Tick += this.e;
			}
			else
			{
				this.c.Stop();
			}
			this.c.Interval = A_1;
			this.c.Start();
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x0009197C File Offset: 0x0008FB7C
		private void C()
		{
			try
			{
				if (this.d != null)
				{
					Timer timer = this.d;
					this.d = null;
					timer.Stop();
					if (timer != null)
					{
						timer.Tick -= this.f;
						if (timer != null)
						{
							timer.Dispose();
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x000919DC File Offset: 0x0008FBDC
		private void D()
		{
			try
			{
				if (this.a != null)
				{
					Timer timer = this.a;
					this.a = null;
					timer.Stop();
					if (timer != null)
					{
						timer.Tick -= this.g;
						if (timer != null)
						{
							timer.Dispose();
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x00091A3C File Offset: 0x0008FC3C
		private void E()
		{
			if (this.b != null)
			{
				try
				{
					Timer timer = this.b;
					this.b = null;
					timer.Stop();
					timer.Tick -= this.d;
					if (timer != null)
					{
						timer.Dispose();
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x00091A98 File Offset: 0x0008FC98
		private void F()
		{
			if (this.c != null)
			{
				try
				{
					Timer timer = this.c;
					this.c = null;
					timer.Stop();
					timer.Tick -= this.e;
					if (timer != null)
					{
						timer.Dispose();
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x00091AF4 File Offset: 0x0008FCF4
		public ImageList ImageList(UICommand cmd)
		{
			return this.a.ImageList(cmd);
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x06001645 RID: 5701 RVA: 0x00091B02 File Offset: 0x0008FD02
		public DropDownAnimation RealAnimation
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x00091B0A File Offset: 0x0008FD0A
		internal bool G()
		{
			return this.a == VisualStyle.Office2003 || this.a == VisualStyle.VS2005 || this.a == VisualStyle.Office2007;
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06001647 RID: 5703 RVA: 0x00091B2A File Offset: 0x0008FD2A
		public VisualStyle RealStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06001648 RID: 5704 RVA: 0x00091B32 File Offset: 0x0008FD32
		// (set) Token: 0x06001649 RID: 5705 RVA: 0x00091B49 File Offset: 0x0008FD49
		public UICommand SelectedCommand
		{
			get
			{
				if (this.H() != null)
				{
					return this.H().a;
				}
				return null;
			}
			set
			{
				this.a(this.a.a(value));
			}
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x00091B5D File Offset: 0x0008FD5D
		public JNSE H()
		{
			return this.b;
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x00091B65 File Offset: 0x0008FD65
		public void a(JNSE A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					this.b.d(false);
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.D();
					this.b.d(true);
				}
			}
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x00091BA5 File Offset: 0x0008FDA5
		internal UICommand I()
		{
			if (this.a != null && this.a.I() != null)
			{
				return this.a.I();
			}
			if (this.c != null)
			{
				return this.c.a;
			}
			return null;
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x00091BDD File Offset: 0x0008FDDD
		internal JNSE J()
		{
			return this.c;
		}

		// Token: 0x0600164E RID: 5710 RVA: 0x00091BE8 File Offset: 0x0008FDE8
		internal void b(JNSE A_1)
		{
			if (this.c != A_1)
			{
				if (this.k)
				{
					this.F();
					this.k = false;
				}
				if (this.l)
				{
					this.F();
					this.d(this.g);
				}
				if (this.c != null)
				{
					this.K();
					if (this.c.a.Control != null && this.c.a.Control.ContainsFocus)
					{
						return;
					}
					this.c.c(false);
					if (A_1 != null)
					{
						this.D();
					}
					this.c.a.at();
				}
				this.c = A_1;
				if (this.c != null)
				{
					if (this.c.a.ToolTipText != null && this.c.a.ToolTipText.Length > 0)
					{
						this.a(this.c.a.ToolTipText);
					}
					if (this.ChildMenu != null && A_1 != null)
					{
						if (this.ChildMenu.a != A_1)
						{
							this.c(400);
						}
						else
						{
							this.C();
						}
					}
					if (this.c != this.H())
					{
						if (this.ChildMenu != null && this.a.a == this.c)
						{
							this.a(this.c);
						}
						else
						{
							this.a(null);
						}
					}
					if (this.c.a != null)
					{
						this.c.a.@as();
					}
					this.c.c(true);
					this.c.a(AccessibleRole.MenuItem);
					try
					{
						base.AccessibilityNotifyClients(AccessibleEvents.Focus, this.c.a);
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x0600164F RID: 5711 RVA: 0x00091DAC File Offset: 0x0008FFAC
		internal void K()
		{
			if (this.a != null)
			{
				this.a.q();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06001650 RID: 5712 RVA: 0x00091DE2 File Offset: 0x0008FFE2
		private bool L()
		{
			return this.a != null && this.a.ShowToolTips;
		}

		// Token: 0x06001651 RID: 5713 RVA: 0x00091DFC File Offset: 0x0008FFFC
		internal void M()
		{
			if (this.L())
			{
				string a_ = this.v().BuiltInTexts[CommandsBuiltInText.ExpandToolTipText];
				this.a(a_);
			}
		}

		// Token: 0x06001652 RID: 5714 RVA: 0x00091E2C File Offset: 0x0009002C
		internal void a(string A_1)
		{
			if (this.L())
			{
				if (JNSG.c())
				{
					if (this.a == null)
					{
						this.a = new JNSCC(this.Font, this.a, this.u());
						this.a.a(A_1, this);
						return;
					}
					this.a.a(A_1);
					return;
				}
				else
				{
					if (this.a == null)
					{
						this.a = new ToolTip();
						this.a.ShowAlways = true;
					}
					this.a.SetToolTip(this, A_1);
				}
			}
		}

		// Token: 0x06001653 RID: 5715 RVA: 0x00091EB4 File Offset: 0x000900B4
		private JNSD N()
		{
			return this.e;
		}

		// Token: 0x06001654 RID: 5716 RVA: 0x00091EBC File Offset: 0x000900BC
		private void a(JNSD A_1)
		{
			if (this.e != A_1)
			{
				if (this.e != null)
				{
					this.e.c(false);
					this.F();
					this.K();
				}
				this.e = A_1;
				if (this.e != null)
				{
					this.l = false;
					if (this.e.a != global::a.a("ᒯᓕᓘᓊᓝᓒᓗᓐᒫᓊᓛ"))
					{
						int num = 100;
						if (this.e == this.c)
						{
							this.M();
							num = 750;
							this.e.c(true);
							if (this.g <= 0)
							{
								num = 0;
							}
						}
						if (num > 0)
						{
							this.d(num);
							return;
						}
					}
					else
					{
						this.e.c(true);
					}
				}
			}
		}

		// Token: 0x06001655 RID: 5717 RVA: 0x00091F74 File Offset: 0x00090174
		[SecurityPermission(SecurityAction.LinkDemand, UnmanagedCode = true)]
		protected override void WndProc(ref Message m)
		{
			if (!this.n)
			{
				base.WndProc(ref m);
				return;
			}
			int msg = m.Msg;
			if (msg != 28)
			{
				if (msg == 33)
				{
					m.Result = (IntPtr)3;
					return;
				}
				if (msg == 258)
				{
					this.a((char)((int)m.WParam));
					return;
				}
				base.WndProc(ref m);
			}
			else if (!this.a)
			{
				this.b(CommandCloseReason.AppFocusChange);
				return;
			}
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x00091FE4 File Offset: 0x000901E4
		private void d(object A_1, EventArgs A_2)
		{
			if (this.b.Interval == 25)
			{
				this.d = 4;
				this.b.Interval = 5;
			}
			else
			{
				this.d *= 3;
			}
			this.a += this.d;
			this.R();
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x0009203C File Offset: 0x0009023C
		private void e(object A_1, EventArgs A_2)
		{
			if (this.e != null)
			{
				if (this.e.a == global::a.a("ᒲᓗᓏᓛᓎᓚᓞᓎᓗᓝᒲᓝᓎᓖᓜᒫᓊᓛ"))
				{
					this.Q();
					return;
				}
				if (this.e.a == global::a.a("ᒫᓘᓝᓝᓘᓖᒻᓎᓋᓊᓛ"))
				{
					this.O();
					return;
				}
				if (this.e.a == global::a.a("ᒽᓘᓙᒻᓎᓋᓊᓛ"))
				{
					this.P();
					return;
				}
			}
			else
			{
				if (this.k)
				{
					this.Q();
					return;
				}
				if (this.l)
				{
					if (this.p)
					{
						this.Q();
					}
					else if (this.c != null)
					{
						this.c.c(true);
					}
					this.l = false;
				}
			}
		}

		// Token: 0x06001658 RID: 5720 RVA: 0x000920FC File Offset: 0x000902FC
		private void f(object A_1, EventArgs A_2)
		{
			this.C();
			if (this.a != null)
			{
				Point pt = this.a.PointToClient(Cursor.Position);
				if (!this.a.ClientRectangle.Contains(pt))
				{
					this.a(CommandCloseReason.CommandFocused);
				}
			}
		}

		// Token: 0x06001659 RID: 5721 RVA: 0x00092148 File Offset: 0x00090348
		private void g(object A_1, EventArgs A_2)
		{
			this.D();
			if (!base.IsDisposed && !base.Disposing)
			{
				if (this.c != null && this.c.a.IsParent)
				{
					try
					{
						this.a(this.c, false);
					}
					catch
					{
					}
					return;
				}
				this.a(CommandCloseReason.CommandFocused);
			}
		}

		// Token: 0x0600165A RID: 5722 RVA: 0x000921B0 File Offset: 0x000903B0
		internal void a(JNSE A_1, bool A_2)
		{
			if (!base.IsDisposed && !base.Disposing && base.IsHandleCreated && (this.ChildMenu == null || this.ChildMenu.a.a != A_1.a) && this.a(CommandCloseReason.CommandFocused))
			{
				UIPopupSettings baseSettings = this.a.a(A_1.a.ad(), null);
				JNSCZ jnscz = new JNSCZ(A_1.a.Commands, A_1, this, baseSettings, this.n);
				jnscz.d = false;
				jnscz.e = false;
				this.ChildMenu = jnscz;
				jnscz.b = A_2;
				jnscz.b(base.PointToScreen(A_1.c.Location));
			}
		}

		// Token: 0x0600165B RID: 5723 RVA: 0x0009226C File Offset: 0x0009046C
		internal void a(UICommand A_1, Point A_2)
		{
			this.n = false;
			this.b(A_2);
			JNSE jnse = this.a.a(A_1);
			if (jnse != null)
			{
				this.n = true;
				this.a(jnse, true);
				return;
			}
			foreach (object obj in this.a)
			{
				JNSE jnse2 = (JNSE)obj;
				if (!jnse2.a.ag() && this.a(A_1.Key, jnse2.a))
				{
					jnse = jnse2;
					break;
				}
			}
			if (jnse != null && this.a(CommandCloseReason.CommandFocused))
			{
				UIPopupSettings baseSettings = this.a.a(jnse.a.ad(), null);
				JNSCZ jnscz = new JNSCZ(jnse.a.Commands, jnse, this, baseSettings, this.n);
				jnscz.d = false;
				this.ChildMenu = jnscz;
				jnscz.b = true;
				jnscz.a(A_1, base.PointToScreen(jnse.c.Location));
			}
		}

		// Token: 0x0600165C RID: 5724 RVA: 0x00092384 File Offset: 0x00090584
		internal bool a(string A_1, UICommand A_2)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in A_2.Commands)
			{
				UICommand uicommand = (UICommand)obj;
				if (string.Compare(A_1, uicommand.Key, true, invariantCulture) == 0)
				{
					return true;
				}
				if (this.a(A_1, uicommand))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600165D RID: 5725 RVA: 0x00092404 File Offset: 0x00090604
		private void O()
		{
			if (this.g)
			{
				this.i = false;
				this.b++;
				this.R();
			}
		}

		// Token: 0x0600165E RID: 5726 RVA: 0x00092429 File Offset: 0x00090629
		private void P()
		{
			if (this.b > 0)
			{
				this.i = true;
				this.b--;
				this.R();
			}
		}

		// Token: 0x0600165F RID: 5727 RVA: 0x00092450 File Offset: 0x00090650
		private void Q()
		{
			if (this.a != null && !this.a.ShowInfrequentItems && this.a(CommandCloseReason.CommandFocused))
			{
				if (this.j)
				{
					this.f = true;
					this.b = new Timer();
					this.b.Interval = 25;
					this.b.Tick += this.d;
					if (this.a != null)
					{
						this.a.ShowInfrequentItems = true;
					}
					this.a = 1;
					this.b.Enabled = true;
					this.R();
					return;
				}
				if (this.c != null && this.c.a.Control != null && this.c.a.Control.ContainsFocus)
				{
					this.a = this.c.a;
					this.c = null;
				}
				if (this.a != null)
				{
					this.a.ShowInfrequentItems = true;
				}
				this.a = -1;
				this.R();
			}
		}

		// Token: 0x06001660 RID: 5728 RVA: 0x0009255A File Offset: 0x0009075A
		internal void R()
		{
			this.c = true;
			base.Invalidate(true);
			if (this.ChildMenu != null)
			{
				this.ChildMenu.R();
			}
		}

		// Token: 0x04000846 RID: 2118
		internal bool a;

		// Token: 0x04000847 RID: 2119
		internal bool b;

		// Token: 0x04000848 RID: 2120
		private bool c = true;

		// Token: 0x04000849 RID: 2121
		private Size a = Size.Empty;

		// Token: 0x0400084A RID: 2122
		private Point a = Point.Empty;

		// Token: 0x0400084B RID: 2123
		internal JNSE a;

		// Token: 0x0400084C RID: 2124
		internal bool d = true;

		// Token: 0x0400084D RID: 2125
		private Timer a;

		// Token: 0x0400084E RID: 2126
		private Timer b;

		// Token: 0x0400084F RID: 2127
		private Timer c;

		// Token: 0x04000850 RID: 2128
		private Timer d;

		// Token: 0x04000851 RID: 2129
		private IContainer a;

		// Token: 0x04000852 RID: 2130
		internal JNSCE a;

		// Token: 0x04000853 RID: 2131
		private JNSD a;

		// Token: 0x04000854 RID: 2132
		private JNSD b;

		// Token: 0x04000855 RID: 2133
		private JNSD c;

		// Token: 0x04000856 RID: 2134
		private JNSD d;

		// Token: 0x04000857 RID: 2135
		private int a = -1;

		// Token: 0x04000858 RID: 2136
		private int b;

		// Token: 0x04000859 RID: 2137
		private int c;

		// Token: 0x0400085A RID: 2138
		internal bool e;

		// Token: 0x0400085B RID: 2139
		private Rectangle a = Rectangle.Empty;

		// Token: 0x0400085C RID: 2140
		private bool f;

		// Token: 0x0400085D RID: 2141
		private bool g;

		// Token: 0x0400085E RID: 2142
		internal UIPopupSettings a;

		// Token: 0x0400085F RID: 2143
		private Rectangle b = Rectangle.Empty;

		// Token: 0x04000860 RID: 2144
		private Rectangle c = Rectangle.Empty;

		// Token: 0x04000861 RID: 2145
		private bool h = true;

		// Token: 0x04000862 RID: 2146
		private Rectangle d = Rectangle.Empty;

		// Token: 0x04000863 RID: 2147
		private JNSAR a;

		// Token: 0x04000864 RID: 2148
		private Size b = Size.Empty;

		// Token: 0x04000865 RID: 2149
		private int d = -1;

		// Token: 0x04000866 RID: 2150
		private int e = -1;

		// Token: 0x04000867 RID: 2151
		private UICommand a;

		// Token: 0x04000868 RID: 2152
		private bool i = true;

		// Token: 0x04000869 RID: 2153
		private int f;

		// Token: 0x0400086A RID: 2154
		private bool j = true;

		// Token: 0x0400086B RID: 2155
		private bool k;

		// Token: 0x0400086C RID: 2156
		private int g;

		// Token: 0x0400086D RID: 2157
		private bool l = true;

		// Token: 0x0400086E RID: 2158
		internal bool m;

		// Token: 0x0400086F RID: 2159
		private bool n = true;

		// Token: 0x04000870 RID: 2160
		private Point b = Point.Empty;

		// Token: 0x04000871 RID: 2161
		private bool o;

		// Token: 0x04000872 RID: 2162
		private Rectangle e = Rectangle.Empty;

		// Token: 0x04000873 RID: 2163
		private Rectangle f = Rectangle.Empty;

		// Token: 0x04000874 RID: 2164
		private bool p = true;

		// Token: 0x04000875 RID: 2165
		private bool q;

		// Token: 0x04000876 RID: 2166
		internal int h = -1;

		// Token: 0x04000877 RID: 2167
		private bool r = true;

		// Token: 0x04000878 RID: 2168
		private bool s;

		// Token: 0x04000879 RID: 2169
		private JanusColorScheme a;

		// Token: 0x0400087A RID: 2170
		private bool t;

		// Token: 0x0400087B RID: 2171
		internal bool u;

		// Token: 0x0400087C RID: 2172
		internal Size c = Size.Empty;

		// Token: 0x0400087D RID: 2173
		private bool v = true;

		// Token: 0x0400087E RID: 2174
		private Office2007ColorScheme a;

		// Token: 0x0400087F RID: 2175
		private Color a;

		// Token: 0x04000880 RID: 2176
		private bool w;

		// Token: 0x04000881 RID: 2177
		internal int i;

		// Token: 0x04000882 RID: 2178
		private bool x;

		// Token: 0x04000883 RID: 2179
		private UICommand[] a;

		// Token: 0x04000884 RID: 2180
		private bool y;

		// Token: 0x04000885 RID: 2181
		private bool z;

		// Token: 0x04000886 RID: 2182
		private int j = -1;

		// Token: 0x04000887 RID: 2183
		private UICommand b;

		// Token: 0x04000888 RID: 2184
		internal bool A;

		// Token: 0x04000889 RID: 2185
		internal JNSCE b;

		// Token: 0x0400088A RID: 2186
		private UICommandCollection a;

		// Token: 0x0400088B RID: 2187
		private bool B;

		// Token: 0x0400088C RID: 2188
		private JNSY a;

		// Token: 0x0400088D RID: 2189
		private JNSCZ a;

		// Token: 0x0400088E RID: 2190
		private bool C;

		// Token: 0x0400088F RID: 2191
		private bool D;

		// Token: 0x04000890 RID: 2192
		private JNSAX a;

		// Token: 0x04000891 RID: 2193
		private DropDownAnimation a;

		// Token: 0x04000892 RID: 2194
		private VisualStyle a;

		// Token: 0x04000893 RID: 2195
		private JNSE b;

		// Token: 0x04000894 RID: 2196
		private JNSE c;

		// Token: 0x04000895 RID: 2197
		private JNSCC a;

		// Token: 0x04000896 RID: 2198
		private ToolTip a;

		// Token: 0x04000897 RID: 2199
		private JNSD e;
	}
}
