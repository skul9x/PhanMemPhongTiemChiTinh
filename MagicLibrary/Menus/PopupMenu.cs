using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Threading;
using System.Windows.Forms;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Common;
using Crownwood.Magic.Win32;

namespace Crownwood.Magic.Menus
{
	// Token: 0x0200008B RID: 139
	[ToolboxItem(false)]
	[DefaultProperty("MenuCommands")]
	public class PopupMenu : NativeWindow
	{
		// Token: 0x14000047 RID: 71
		// (add) Token: 0x060007D8 RID: 2008 RVA: 0x00027DEE File Offset: 0x00026DEE
		// (remove) Token: 0x060007D9 RID: 2009 RVA: 0x00027E07 File Offset: 0x00026E07
		public event CommandHandler Selected;

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x060007DA RID: 2010 RVA: 0x00027E20 File Offset: 0x00026E20
		// (remove) Token: 0x060007DB RID: 2011 RVA: 0x00027E39 File Offset: 0x00026E39
		public event CommandHandler Deselected;

		// Token: 0x060007DC RID: 2012 RVA: 0x00027F08 File Offset: 0x00026F08
		static PopupMenu()
		{
			PopupMenu._menuImages = ResourceHelper.LoadBitmapStrip(Type.GetType("Crownwood.Magic.Menus.PopupMenu"), "Crownwood.Magic.Resources.ImagesPopupMenu.bmp", new Size(16, 16), new Point(0, 0));
			PopupMenu._supportsLayered = (OSFeature.Feature.GetVersionPresent(OSFeature.LayeredWindows) != null);
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00027FC4 File Offset: 0x00026FC4
		public PopupMenu()
		{
			this._drawCommands = new ArrayList();
			this._menuCommands = new MenuCommandCollection();
			this._returnDir = 0;
			this._extraSize = 0;
			this._popupItem = -1;
			this._trackItem = -1;
			this._childMenu = null;
			this._exitLoop = false;
			this._popupDown = true;
			this._mouseOver = false;
			this._excludeTop = true;
			this._popupRight = true;
			this._parentMenu = null;
			this._excludeOffset = 0;
			this._parentControl = null;
			this._returnCommand = null;
			this._controlLBrush = null;
			this._controlEBrush = null;
			this._controlLLBrush = null;
			this._highlightInfrequent = false;
			this._showInfrequent = false;
			this._style = VisualStyle.IDE;
			this._rememberExpansion = true;
			this._lastMousePos = new Point(-1, -1);
			this._direction = Direction.Horizontal;
			this._textFont = SystemInformation.MenuFont;
			this._animateTime = 100;
			this._animate = Animate.System;
			this._animateStyle = Animation.System;
			this._animateFirst = true;
			this._animateIn = true;
			this._timer = new System.Windows.Forms.Timer();
			this._timer.Interval = PopupMenu._selectionDelay;
			this._timer.Tick += this.OnTimerExpire;
			this._textColor = SystemColors.MenuText;
			this._highlightTextColor = SystemColors.HighlightText;
			this.DefineHighlightColors(SystemColors.Highlight);
			this.DefineColors(SystemColors.Control);
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x0002813C File Offset: 0x0002713C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Category("Appearance")]
		public MenuCommandCollection MenuCommands
		{
			get
			{
				return this._menuCommands;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x00028154 File Offset: 0x00027154
		// (set) Token: 0x060007E0 RID: 2016 RVA: 0x0002816B File Offset: 0x0002716B
		[Category("Appearance")]
		[DefaultValue(typeof(VisualStyle), "IDE")]
		public VisualStyle Style
		{
			get
			{
				return this._style;
			}
			set
			{
				this._style = value;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x00028174 File Offset: 0x00027174
		// (set) Token: 0x060007E2 RID: 2018 RVA: 0x0002818B File Offset: 0x0002718B
		[Category("Appearance")]
		public Font Font
		{
			get
			{
				return this._textFont;
			}
			set
			{
				this._textFont = value;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x00028194 File Offset: 0x00027194
		// (set) Token: 0x060007E4 RID: 2020 RVA: 0x000281AB File Offset: 0x000271AB
		[DefaultValue(false)]
		[Category("Behaviour")]
		public bool ShowInfrequent
		{
			get
			{
				return this._showInfrequent;
			}
			set
			{
				this._showInfrequent = value;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060007E5 RID: 2021 RVA: 0x000281B4 File Offset: 0x000271B4
		// (set) Token: 0x060007E6 RID: 2022 RVA: 0x000281CB File Offset: 0x000271CB
		[DefaultValue(true)]
		[Category("Behaviour")]
		public bool RememberExpansion
		{
			get
			{
				return this._rememberExpansion;
			}
			set
			{
				this._rememberExpansion = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060007E7 RID: 2023 RVA: 0x000281D4 File Offset: 0x000271D4
		// (set) Token: 0x060007E8 RID: 2024 RVA: 0x000281EB File Offset: 0x000271EB
		[Category("Behaviour")]
		[DefaultValue(true)]
		public bool HighlightInfrequent
		{
			get
			{
				return this._highlightInfrequent;
			}
			set
			{
				this._highlightInfrequent = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060007E9 RID: 2025 RVA: 0x000281F4 File Offset: 0x000271F4
		// (set) Token: 0x060007EA RID: 2026 RVA: 0x0002820B File Offset: 0x0002720B
		[Category("Behaviour")]
		public Color BackColor
		{
			get
			{
				return this._backColor;
			}
			set
			{
				this.DefineColors(value);
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x060007EB RID: 2027 RVA: 0x00028214 File Offset: 0x00027214
		// (set) Token: 0x060007EC RID: 2028 RVA: 0x0002822B File Offset: 0x0002722B
		[Category("Behaviour")]
		public Color TextColor
		{
			get
			{
				return this._textColor;
			}
			set
			{
				this._textColor = value;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060007ED RID: 2029 RVA: 0x00028234 File Offset: 0x00027234
		// (set) Token: 0x060007EE RID: 2030 RVA: 0x0002824B File Offset: 0x0002724B
		[Category("Behaviour")]
		public Color HighlightTextColor
		{
			get
			{
				return this._highlightTextColor;
			}
			set
			{
				this._highlightTextColor = value;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x00028254 File Offset: 0x00027254
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x0002826B File Offset: 0x0002726B
		[Category("Behaviour")]
		public Color HighlightColor
		{
			get
			{
				return this._highlightColor;
			}
			set
			{
				this.DefineHighlightColors(value);
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00028274 File Offset: 0x00027274
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x0002828B File Offset: 0x0002728B
		[DefaultValue(typeof(Animate), "System")]
		[Category("Animate")]
		public Animate Animate
		{
			get
			{
				return this._animate;
			}
			set
			{
				this._animate = value;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060007F3 RID: 2035 RVA: 0x00028294 File Offset: 0x00027294
		// (set) Token: 0x060007F4 RID: 2036 RVA: 0x000282AB File Offset: 0x000272AB
		[Category("AnimateTime")]
		public int AnimateTime
		{
			get
			{
				return this._animateTime;
			}
			set
			{
				this._animateTime = value;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x060007F5 RID: 2037 RVA: 0x000282B4 File Offset: 0x000272B4
		// (set) Token: 0x060007F6 RID: 2038 RVA: 0x000282CB File Offset: 0x000272CB
		[Category("AnimateStyle")]
		public Animation AnimateStyle
		{
			get
			{
				return this._animateStyle;
			}
			set
			{
				this._animateStyle = value;
			}
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x000282D4 File Offset: 0x000272D4
		public MenuCommand TrackPopup(Point screenPos)
		{
			return this.TrackPopup(screenPos, false);
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x000282F0 File Offset: 0x000272F0
		public MenuCommand TrackPopup(Point screenPos, bool selectFirst)
		{
			MenuCommand result;
			if (this._menuCommands.VisibleItems())
			{
				this._direction = Direction.Horizontal;
				this._screenPos = screenPos;
				this._aboveScreenPos = screenPos;
				this._leftScreenPos = screenPos;
				result = this.InternalTrackPopup(selectFirst);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x00028338 File Offset: 0x00027338
		internal MenuCommand TrackPopup(Point screenPos, Point aboveScreenPos, Direction direction, MenuCommandCollection menuCollection, int borderGap, bool selectFirst, MenuControl parentControl, bool animateIn, ref int returnDir)
		{
			this._direction = direction;
			this._parentControl = parentControl;
			this._borderGap = borderGap;
			this._animateIn = animateIn;
			MenuCommandCollection menuCommands = this._menuCommands;
			this._menuCommands = menuCollection;
			this._screenPos = screenPos;
			this._aboveScreenPos = aboveScreenPos;
			this._leftScreenPos = screenPos;
			MenuCommand result = this.InternalTrackPopup(selectFirst);
			this._menuCommands = menuCommands;
			this._parentControl = null;
			returnDir = this._returnDir;
			return result;
		}

		// Token: 0x060007FA RID: 2042 RVA: 0x000283B0 File Offset: 0x000273B0
		protected MenuCommand InternalTrackPopup(Point screenPosTR, Point screenPosTL, MenuCommandCollection menuCollection, PopupMenu parentMenu, bool selectFirst, MenuControl parentControl, bool popupRight, bool popupDown, bool animateIn, ref int returnDir)
		{
			this._direction = Direction.Horizontal;
			this._parentControl = parentControl;
			this._parentMenu = parentMenu;
			this._animateIn = animateIn;
			MenuCommandCollection menuCommands = this._menuCommands;
			this._menuCommands = menuCollection;
			this._screenPos = screenPosTR;
			this._aboveScreenPos = screenPosTR;
			this._leftScreenPos = screenPosTL;
			this._popupRight = popupRight;
			this._popupDown = popupDown;
			MenuCommand result = this.InternalTrackPopup(selectFirst);
			this._menuCommands = menuCommands;
			this._parentControl = null;
			this._parentMenu = null;
			returnDir = this._returnDir;
			return result;
		}

		// Token: 0x060007FB RID: 2043 RVA: 0x0002843C File Offset: 0x0002743C
		protected MenuCommand InternalTrackPopup(bool selectFirst)
		{
			this._returnCommand = null;
			this._trackItem = -1;
			this._exitLoop = false;
			this._mouseOver = false;
			this._returnDir = 0;
			bool flag = false;
			this._animateFirst = true;
			this.CreateAndShowWindow();
			MSG msg = default(MSG);
			if (selectFirst)
			{
				this.ProcessKeyDown();
			}
			User32.SetCursor(User32.LoadCursor(IntPtr.Zero, 32512U));
			bool flag2 = User32.HideCaret(IntPtr.Zero);
			while (!this._exitLoop)
			{
				if (User32.WaitMessage())
				{
					while (!this._exitLoop && User32.PeekMessage(ref msg, 0, 0U, 0U, 0U))
					{
						bool flag3 = false;
						int num = this._currentSize.Width - PopupMenu._position[(int)this._style, 16];
						int num2 = this._currentSize.Height - PopupMenu._position[(int)this._style, 17];
						if (msg.message == 514 || msg.message == 520 || msg.message == 517 || msg.message == 524 || msg.message == 162 || msg.message == 168 || msg.message == 165 || msg.message == 172)
						{
							POINT screenPos = this.MousePositionToScreen(msg);
							if (screenPos.x >= this._currentPoint.X && screenPos.x <= this._currentPoint.X + num && screenPos.y >= this._currentPoint.Y && screenPos.y <= this._currentPoint.Y + num2)
							{
								this.OnWM_YBUTTONUP(screenPos.x, screenPos.y);
								flag3 = true;
							}
							else
							{
								PopupMenu popupMenu = this.ParentPopupMenuWantsMouseMessage(screenPos, ref msg);
								if (popupMenu != null)
								{
									popupMenu.OnWM_YBUTTONUP(screenPos.x, screenPos.y);
									flag3 = true;
								}
							}
						}
						if (msg.message == 513 || msg.message == 519 || msg.message == 516 || msg.message == 523 || msg.message == 161 || msg.message == 167 || msg.message == 164 || msg.message == 171)
						{
							POINT screenPos2 = this.MousePositionToScreen(msg);
							if (screenPos2.x >= this._currentPoint.X && screenPos2.x <= this._currentPoint.X + num && screenPos2.y >= this._currentPoint.Y && screenPos2.y <= this._currentPoint.Y + num2)
							{
								flag3 = true;
							}
							else if (this.ParentPopupMenuWantsMouseMessage(screenPos2, ref msg) == null)
							{
								if (this.ParentControlWantsMouseMessage(screenPos2, ref msg))
								{
									this._parentControl.OnWM_MOUSEDOWN(screenPos2);
									flag3 = true;
								}
								else
								{
									this._exitLoop = true;
									flag = true;
									if (this._parentControl != null && msg.hwnd == this._parentControl.Handle)
									{
										flag = false;
									}
								}
							}
							else
							{
								flag3 = true;
							}
						}
						if (msg.message == 512)
						{
							POINT screenPos3 = this.MousePositionToScreen(msg);
							if (screenPos3.x >= this._currentPoint.X && screenPos3.x <= this._currentPoint.X + num && screenPos3.y >= this._currentPoint.Y && screenPos3.y <= this._currentPoint.Y + num2)
							{
								this.OnWM_MOUSEMOVE(screenPos3.x, screenPos3.y);
							}
							else
							{
								if (this._mouseOver)
								{
									this.OnWM_MOUSELEAVE();
								}
								PopupMenu popupMenu2 = this.ParentPopupMenuWantsMouseMessage(screenPos3, ref msg);
								if (popupMenu2 != null)
								{
									popupMenu2.OnWM_MOUSEMOVE(screenPos3.x, screenPos3.y);
								}
								else if (this.ParentControlWantsMouseMessage(screenPos3, ref msg))
								{
									this._parentControl.OnWM_MOUSEMOVE(screenPos3);
								}
							}
							flag3 = true;
						}
						if (msg.message == 32)
						{
							this.OnWM_SETCURSOR();
							flag3 = true;
						}
						if (msg.message == 260)
						{
							if ((int)msg.wParam == 18)
							{
								this._exitLoop = true;
							}
							else
							{
								msg.message = 256;
							}
						}
						if (msg.message == 256)
						{
							int num3 = (int)msg.wParam;
							if (num3 != 13)
							{
								if (num3 != 27)
								{
									switch (num3)
									{
									case 37:
										this.ProcessKeyLeft();
										break;
									case 38:
										this.ProcessKeyUp();
										break;
									case 39:
										if (this.ProcessKeyRight())
										{
											flag = true;
										}
										break;
									case 40:
										this.ProcessKeyDown();
										break;
									default:
									{
										int num4 = this.ProcessMnemonicKey((char)((int)msg.wParam));
										if (num4 != -1)
										{
											DrawCommand drawCommand = this._drawCommands[num4] as DrawCommand;
											this._returnCommand = drawCommand.MenuCommand;
											this._exitLoop = true;
											flag = true;
										}
										break;
									}
									}
								}
								else
								{
									this._exitLoop = true;
								}
							}
							else if (this._trackItem != -1)
							{
								DrawCommand drawCommand2 = this._drawCommands[this._trackItem] as DrawCommand;
								if (drawCommand2.SubMenu)
								{
									this.OperateSubMenu(this._trackItem, false);
									flag = true;
								}
								else if (drawCommand2.Expansion)
								{
									this.RegenerateExpansion();
								}
								else
								{
									this._returnCommand = drawCommand2.MenuCommand;
									this._exitLoop = true;
								}
							}
						}
						if (msg.message == 256 || msg.message == 257 || msg.message == 260 || msg.message == 261)
						{
							flag3 = true;
						}
						if (flag3)
						{
							MSG msg2 = default(MSG);
							User32.GetMessage(ref msg2, 0, 0U, 0U);
						}
						else if (!flag)
						{
							if (User32.GetMessage(ref msg, 0, 0U, 0U))
							{
								User32.TranslateMessage(ref msg);
								User32.DispatchMessage(ref msg);
							}
						}
						else
						{
							flag = false;
						}
					}
				}
			}
			if (flag2)
			{
				User32.ShowCaret(IntPtr.Zero);
			}
			this.SwitchSelection(this._trackItem, -1, false, false);
			this.HideMenuWindow();
			this.DestroyHandle();
			if (this._parentMenu == null && this._returnCommand != null && this._parentControl == null)
			{
				this._returnCommand.OnClick(EventArgs.Empty);
			}
			return this._returnCommand;
		}

		// Token: 0x060007FC RID: 2044 RVA: 0x00028A84 File Offset: 0x00027A84
		public void Dismiss()
		{
			if (base.Handle != IntPtr.Zero)
			{
				this._timer.Stop();
				if (this._childMenu != null)
				{
					this._childMenu.Dismiss();
				}
				this._exitLoop = true;
				this.HideMenuWindow();
				User32.PostMessage(base.Handle, this.WM_DISMISS, 0U, 0U);
			}
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00028AE2 File Offset: 0x00027AE2
		protected void HideMenuWindow()
		{
			User32.ShowWindow(base.Handle, 0);
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00028AF4 File Offset: 0x00027AF4
		protected void ManualAnimateBlend(bool show)
		{
			this.UpdateLayeredWindow(0);
			User32.ShowWindow(base.Handle, 4);
			int num = this._animateTime / PopupMenu._blendSteps;
			for (int i = 0; i < PopupMenu._blendSteps; i++)
			{
				byte alpha = (byte)(63 + 192 / PopupMenu._blendSteps * (i + 1));
				DateTime now = DateTime.Now;
				this.UpdateLayeredWindow(alpha);
				TimeSpan timeSpan = DateTime.Now.Subtract(now);
				if (this._animateTime > 0 && timeSpan.Milliseconds < num)
				{
					Thread.Sleep(num - timeSpan.Milliseconds);
				}
			}
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x00028B88 File Offset: 0x00027B88
		protected void CreateAndShowWindow()
		{
			this._layered = (PopupMenu._supportsLayered && this._style == VisualStyle.IDE);
			Size size = this.GenerateDrawPositions();
			Point currentPoint = this.CorrectPositionForScreen(size);
			if (this._menuCommands.Count == 0)
			{
				size = new Size(0, 0);
			}
			CreateParams createParams = new CreateParams();
			createParams.Caption = "NativePopupMenu";
			createParams.X = currentPoint.X;
			createParams.Y = currentPoint.Y;
			createParams.Height = size.Height;
			createParams.Width = size.Width;
			createParams.Parent = IntPtr.Zero;
			createParams.Style = int.MinValue;
			createParams.ExStyle = 136;
			if (this._layered)
			{
				createParams.ExStyle += 524288;
			}
			if (this._style == VisualStyle.Plain)
			{
				createParams.Style += 4194304;
			}
			this.CreateHandle(createParams);
			if (!this._layered)
			{
				this.SetWindowRegion(size);
			}
			this._currentSize = size;
			this._currentPoint = currentPoint;
			bool flag = false;
			if (this._layered)
			{
				this.UpdateLayeredWindow();
				bool flag2 = false;
				switch (this._animate)
				{
				case Animate.No:
					flag2 = false;
					break;
				case Animate.Yes:
					flag2 = true;
					break;
				case Animate.System:
				{
					int num = 0;
					User32.SystemParametersInfo(4098U, 0U, ref num, 0U);
					flag2 = (num != 0);
					break;
				}
				}
				if (flag2 && this._animateIn)
				{
					uint num2 = (uint)this._animateStyle;
					if (this._animateStyle == Animation.System)
					{
						int num3 = 0;
						User32.SystemParametersInfo(4114U, 0U, ref num3, 0U);
						if (num3 != 0)
						{
							num2 = 524288U;
						}
						else
						{
							num2 = 262149U;
						}
					}
					if ((num2 & 524288U) != 0U)
					{
						this.ManualAnimateBlend(true);
					}
					else
					{
						User32.AnimateWindow(base.Handle, (uint)this._animateTime, num2);
					}
					flag = true;
				}
			}
			if (!flag)
			{
				User32.ShowWindow(base.Handle, 4);
			}
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x00028D6D File Offset: 0x00027D6D
		protected void UpdateLayeredWindow()
		{
			this.UpdateLayeredWindow(this._currentPoint, this._currentSize, byte.MaxValue);
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x00028D86 File Offset: 0x00027D86
		protected void UpdateLayeredWindow(byte alpha)
		{
			this.UpdateLayeredWindow(this._currentPoint, this._currentSize, alpha);
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00028D9C File Offset: 0x00027D9C
		protected void UpdateLayeredWindow(Point point, Size size, byte alpha)
		{
			Bitmap bitmap = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppArgb);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				Rectangle rectWin = new Rectangle(0, 0, size.Width, size.Height);
				this.DrawBackground(graphics, rectWin);
				this.DrawAllCommands(graphics);
				IntPtr dc = User32.GetDC(IntPtr.Zero);
				IntPtr intPtr = Gdi32.CreateCompatibleDC(dc);
				IntPtr hbitmap = bitmap.GetHbitmap(Color.FromArgb(0));
				IntPtr hObject = Gdi32.SelectObject(intPtr, hbitmap);
				SIZE size2;
				size2.cx = size.Width;
				size2.cy = size.Height;
				POINT point2;
				point2.x = point.X;
				point2.y = point.Y;
				POINT point3;
				point3.x = 0;
				point3.y = 0;
				BLENDFUNCTION blendfunction = default(BLENDFUNCTION);
				blendfunction.BlendOp = 0;
				blendfunction.BlendFlags = 0;
				blendfunction.SourceConstantAlpha = alpha;
				blendfunction.AlphaFormat = 1;
				User32.UpdateLayeredWindow(base.Handle, dc, ref point2, ref size2, intPtr, ref point3, 0, ref blendfunction, 2);
				Gdi32.SelectObject(intPtr, hObject);
				User32.ReleaseDC(IntPtr.Zero, dc);
				Gdi32.DeleteObject(hbitmap);
				Gdi32.DeleteDC(intPtr);
			}
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00028EF4 File Offset: 0x00027EF4
		protected void SetWindowRegion(Size winSize)
		{
			if (this._style == VisualStyle.IDE)
			{
				int num = PopupMenu._position[(int)this._style, 17];
				int num2 = PopupMenu._position[(int)this._style, 16];
				Region region = new Region();
				region.MakeInfinite();
				region.Xor(new Rectangle(winSize.Width - num2, 0, num2, num));
				if (this._direction != Direction.Vertical || this._excludeTop)
				{
					region.Xor(new Rectangle(0, winSize.Height - num, num2, num));
				}
				using (Graphics graphics = Graphics.FromHwnd(base.Handle))
				{
					User32.SetWindowRgn(base.Handle, region.GetHrgn(graphics), false);
				}
			}
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x00028FC4 File Offset: 0x00027FC4
		protected Point CorrectPositionForScreen(Size winSize)
		{
			Rectangle workingArea = Screen.GetWorkingArea(this._screenPos);
			Point screenPos = this._screenPos;
			int width = workingArea.Width;
			int left = workingArea.Left;
			int right = workingArea.Right;
			int height = workingArea.Height;
			int bottom = workingArea.Bottom;
			int top = workingArea.Top;
			this._excludeTop = true;
			this._excludeOffset = 0;
			winSize.Width -= PopupMenu._position[(int)this._style, 16];
			if (this._popupDown)
			{
				if (screenPos.Y + winSize.Height > bottom)
				{
					if (this._parentControl != null && this._parentMenu == null && this._aboveScreenPos.Y - winSize.Height > top)
					{
						screenPos.Y = this._aboveScreenPos.Y - winSize.Height;
						this._popupDown = false;
						this._excludeTop = false;
						this._parentControl.DrawSelectionUpwards();
					}
					if (screenPos.Y + winSize.Height > bottom)
					{
						if (this._parentMenu != null)
						{
							this._popupDown = false;
							if (this._aboveScreenPos.Y - winSize.Height > top)
							{
								screenPos.Y = this._aboveScreenPos.Y - winSize.Height;
							}
							else
							{
								screenPos.Y = top;
							}
						}
						else
						{
							screenPos.Y = bottom - winSize.Height - 1;
						}
					}
				}
			}
			else if (screenPos.Y - winSize.Height < top)
			{
				this._popupDown = true;
				if (screenPos.Y + winSize.Height > bottom)
				{
					screenPos.Y = bottom - winSize.Height - 1;
				}
			}
			else
			{
				screenPos.Y -= winSize.Height;
			}
			if (this._popupRight)
			{
				if (screenPos.X + winSize.Width > right)
				{
					if (this._parentMenu != null)
					{
						this._popupRight = false;
						screenPos.X = this._leftScreenPos.X - winSize.Width;
						if (screenPos.X < left)
						{
							screenPos.X = left;
						}
					}
					else
					{
						int num = right - winSize.Width - 1;
						this._excludeOffset = screenPos.X - num;
						screenPos.X = num;
					}
				}
			}
			else
			{
				screenPos.X = this._leftScreenPos.X;
				if (screenPos.X - winSize.Width < left)
				{
					this._popupRight = true;
					if (this._screenPos.X + winSize.Width > right)
					{
						screenPos.X = right - winSize.Width - 1;
					}
					else
					{
						screenPos.X = this._screenPos.X;
					}
				}
				else
				{
					screenPos.X -= winSize.Width;
				}
			}
			return screenPos;
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x00029298 File Offset: 0x00028298
		protected void RegenerateExpansion()
		{
			this._drawCommands.Clear();
			this._showInfrequent = true;
			if (this._rememberExpansion)
			{
				this._menuCommands.ShowInfrequent = true;
			}
			Size size = this.GenerateDrawPositions();
			Point currentPoint = this.CorrectPositionForScreen(size);
			this._currentPoint = currentPoint;
			this._currentSize = size;
			if (!this._layered)
			{
				this.SetWindowRegion(size);
				User32.MoveWindow(base.Handle, currentPoint.X, currentPoint.Y, size.Width, size.Height, true);
				RECT rect = default(RECT);
				rect.left = 0;
				rect.top = 0;
				rect.right = size.Width;
				rect.bottom = size.Height;
				User32.InvalidateRect(base.Handle, ref rect, true);
			}
			else
			{
				this.UpdateLayeredWindow();
				this.RefreshAllCommands();
			}
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x00029374 File Offset: 0x00028374
		protected Size GenerateDrawPositions()
		{
			this._drawCommands = new ArrayList();
			int num = PopupMenu._position[(int)this._style, 4] + PopupMenu._imageHeight + PopupMenu._position[(int)this._style, 6];
			int num2 = PopupMenu._position[(int)this._style, 5] + PopupMenu._imageWidth + PopupMenu._position[(int)this._style, 7] + PopupMenu._position[(int)this._style, 8] + PopupMenu._position[(int)this._style, 9] + PopupMenu._position[(int)this._style, 10] + PopupMenu._position[(int)this._style, 11] + PopupMenu._position[(int)this._style, 12];
			int num3 = this._textFont.Height;
			if (num3 < num)
			{
				num3 = num;
			}
			int height = SystemInformation.WorkingArea.Height;
			int num4 = PopupMenu._position[(int)this._style, 1];
			int num5 = PopupMenu._position[(int)this._style, 0];
			int num6 = num5;
			int num7 = num2;
			int num8 = 0;
			int num9 = 0;
			int num10 = 0;
			int num11 = 0;
			bool flag = false;
			bool flag2 = false;
			IntPtr dc = User32.GetDC(IntPtr.Zero);
			ArrayList arrayList = new ArrayList();
			using (Graphics graphics = Graphics.FromHdc(dc))
			{
				if (this._menuCommands.ExtraText.Length > 0)
				{
					int num12 = (int)graphics.MeasureString(this._menuCommands.ExtraText, this._menuCommands.ExtraFont).Height + 1;
					this._extraSize = num12 + PopupMenu._position[(int)this._style, 20] + PopupMenu._position[(int)this._style, 18] * 2;
					num4 += this._extraSize;
					num8 = this._extraSize;
				}
				foreach (object obj in this._menuCommands)
				{
					MenuCommand menuCommand = (MenuCommand)obj;
					menuCommand.OnUpdate(EventArgs.Empty);
					if (menuCommand.Visible)
					{
						if (menuCommand.MenuCommands.Count <= 0 || menuCommand.MenuCommands.VisibleItems())
						{
							if (menuCommand.Infrequent && !this._showInfrequent)
							{
								flag = true;
							}
							else
							{
								if (menuCommand.Break)
								{
									num10 = 0;
									num11++;
									this.ApplySizeToColumnList(arrayList, num7);
									num4 += num7;
									int num13 = PopupMenu._position[(int)this._style, 14];
									DrawCommand value = new DrawCommand(new Rectangle(num4, 0, num13, 0), false);
									this._drawCommands.Add(value);
									num4 += num13;
									num6 = num5;
									num8 += num7 + num13;
									num7 = num2;
								}
								int num14;
								int num15;
								if (menuCommand.Text == "-")
								{
									num14 = num2;
									num15 = PopupMenu._position[(int)this._style, 13];
								}
								else
								{
									num15 = num3;
									num14 = num2 + (int)graphics.MeasureString(menuCommand.Text, this._textFont).Width + 1;
									if (menuCommand.Shortcut != Shortcut.None)
									{
										SizeF sizeF = graphics.MeasureString(this.GetShortcutText(menuCommand.Shortcut), this._textFont);
										num14 += PopupMenu._position[(int)this._style, 15] + (int)sizeF.Width + 1;
									}
								}
								if (num6 + num15 >= height)
								{
									num10 = 0;
									num11++;
									this.ApplySizeToColumnList(arrayList, num7);
									num4 += num7;
									int num16 = PopupMenu._position[(int)this._style, 14];
									DrawCommand drawCommand = new DrawCommand(new Rectangle(num4, num5, num16, 0), false);
									this._drawCommands.Add(drawCommand);
									num4 += num16;
									num6 = num5;
									num8 += num7 + num16;
									num7 = num2;
									drawCommand.Infrequent = flag2;
								}
								Rectangle drawRect = new Rectangle(num4, num6, num14, num15);
								DrawCommand drawCommand2 = new DrawCommand(menuCommand, drawRect, num10, num11);
								if (flag2 != menuCommand.Infrequent)
								{
									if (menuCommand.Infrequent)
									{
										drawCommand2.TopBorder = true;
									}
									else if (this._drawCommands.Count > 0)
									{
										for (int i = this._drawCommands.Count - 1; i >= 0; i--)
										{
											if (!(this._drawCommands[i] as DrawCommand).Separator)
											{
												(this._drawCommands[i] as DrawCommand).BottomBorder = true;
												break;
											}
										}
									}
								}
								if (!drawCommand2.Separator)
								{
									flag2 = menuCommand.Infrequent;
								}
								this._drawCommands.Add(drawCommand2);
								arrayList.Add(drawCommand2);
								if (num14 > num7)
								{
									num7 = num14;
								}
								num6 += num15;
								if (num6 > num9)
								{
									num9 = num6;
								}
								num10++;
							}
						}
					}
				}
				if (flag)
				{
					Rectangle drawRect2 = new Rectangle(num4, num6, num2, num);
					DrawCommand value2 = new DrawCommand(drawRect2, true);
					this._drawCommands.Add(value2);
					arrayList.Add(value2);
					num6 += num;
					if (num6 > num9)
					{
						num9 = num6;
					}
				}
				this.ApplySizeToColumnList(arrayList, num7);
			}
			User32.ReleaseDC(IntPtr.Zero, dc);
			int num17 = PopupMenu._position[(int)this._style, 1] + num8 + num7 + PopupMenu._position[(int)this._style, 3];
			int num18 = PopupMenu._position[(int)this._style, 0] + num9 + PopupMenu._position[(int)this._style, 2];
			this.ApplyVerticalSeparators(num9);
			int num19 = PopupMenu._position[(int)this._style, 17];
			int num20 = PopupMenu._position[(int)this._style, 16];
			if (this._style == VisualStyle.Plain)
			{
				num19 += SystemInformation.Border3DSize.Width * 2;
				num20 += SystemInformation.Border3DSize.Height * 2;
			}
			return new Size(num17 + num19, num18 + num20);
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x000299A8 File Offset: 0x000289A8
		protected void DefineHighlightColors(Color baseColor)
		{
			this._highlightColor = baseColor;
			if (this._highlightColor == SystemColors.Highlight)
			{
				this._highlightColorDark = SystemColors.Highlight;
				this._highlightColorLight = Color.FromArgb(70, this._highlightColorDark);
				this._highlightColorLightLight = Color.FromArgb(20, this._highlightColorDark);
			}
			else
			{
				this._highlightColorDark = ControlPaint.Dark(baseColor);
				this._highlightColorLight = baseColor;
				this._highlightColorLightLight = Color.FromArgb(70, baseColor);
			}
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x00029A24 File Offset: 0x00028A24
		protected void DefineColors(Color backColor)
		{
			this._backColor = backColor;
			this._controlLL = ControlPaint.LightLight(this._backColor);
			this._controlLBrush = new SolidBrush(Color.FromArgb(200, this._backColor));
			this._controlEBrush = new SolidBrush(Color.FromArgb(150, this._backColor));
			this._controlLLBrush = new SolidBrush(this._controlLL);
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x00029A90 File Offset: 0x00028A90
		protected void ApplyVerticalSeparators(int sepHeight)
		{
			foreach (object obj in this._drawCommands)
			{
				DrawCommand drawCommand = (DrawCommand)obj;
				if (drawCommand.VerticalSeparator)
				{
					Rectangle drawRect = drawCommand.DrawRect;
					drawCommand.DrawRect = new Rectangle(drawRect.Left, drawRect.Top, drawRect.Width, sepHeight);
				}
			}
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x00029B20 File Offset: 0x00028B20
		protected void ApplySizeToColumnList(ArrayList columnList, int cellWidth)
		{
			foreach (object obj in columnList)
			{
				DrawCommand drawCommand = (DrawCommand)obj;
				Rectangle drawRect = drawCommand.DrawRect;
				drawCommand.DrawRect = new Rectangle(drawRect.Left, drawRect.Top, cellWidth, drawRect.Height);
			}
			columnList.Clear();
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x00029BA8 File Offset: 0x00028BA8
		protected void RefreshAllCommands()
		{
			RECT rect = default(RECT);
			User32.GetWindowRect(base.Handle, ref rect);
			Rectangle rectWin = new Rectangle(0, 0, rect.right - rect.left, rect.bottom - rect.top);
			using (Graphics graphics = Graphics.FromHwnd(base.Handle))
			{
				this.DrawBackground(graphics, rectWin);
				this.DrawAllCommands(graphics);
			}
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00029C38 File Offset: 0x00028C38
		protected void DrawBackground(Graphics g, Rectangle rectWin)
		{
			Rectangle rectangle = new Rectangle(0, 0, rectWin.Width - 1 - PopupMenu._position[(int)this._style, 16], rectWin.Height - 1 - PopupMenu._position[(int)this._style, 17]);
			switch (this._style)
			{
			case VisualStyle.IDE:
			{
				int width = PopupMenu._position[(int)this._style, 5] + PopupMenu._imageWidth + PopupMenu._position[(int)this._style, 7];
				int x = PopupMenu._position[(int)this._style, 1];
				int num = PopupMenu._position[(int)this._style, 0];
				int height = rectangle.Height - num - PopupMenu._position[(int)this._style, 2] - 1;
				g.FillRectangle(this._controlLLBrush, rectangle);
				using (Pen pen = new Pen(ControlPaint.Dark(this._backColor)))
				{
					g.DrawRectangle(pen, rectangle);
					if (this._borderGap > 0)
					{
						if (this._direction == Direction.Horizontal)
						{
							if (this._excludeTop)
							{
								g.FillRectangle(Brushes.White, rectangle.Left + 1 + this._excludeOffset, rectangle.Top, this._borderGap - 1, 1);
								g.FillRectangle(this._controlLBrush, rectangle.Left + 1 + this._excludeOffset, rectangle.Top, this._borderGap - 1, 1);
							}
							else
							{
								g.FillRectangle(Brushes.White, rectangle.Left + 1 + this._excludeOffset, rectangle.Bottom, this._borderGap - 1, 1);
								g.FillRectangle(this._controlLBrush, rectangle.Left + 1 + this._excludeOffset, rectangle.Bottom, this._borderGap - 1, 1);
							}
						}
						else if (this._excludeTop)
						{
							g.FillRectangle(Brushes.White, rectangle.Left, rectangle.Top + 1 + this._excludeOffset, 1, this._borderGap - 1);
							g.FillRectangle(this._controlLBrush, rectangle.Left, rectangle.Top + 1 + this._excludeOffset, 1, this._borderGap - 1);
						}
						else if (this._popupDown)
						{
							g.FillRectangle(Brushes.White, rectangle.Left, rectangle.Bottom - 1 - this._excludeOffset, 1, this._borderGap - 1);
							g.FillRectangle(this._controlLBrush, rectangle.Left, rectangle.Bottom - 1 - this._excludeOffset, 1, this._borderGap - 1);
						}
						else
						{
							g.FillRectangle(Brushes.White, rectangle.Left, rectangle.Bottom - this._borderGap + 1, 1, this._borderGap - 1);
							g.FillRectangle(this._controlLBrush, rectangle.Left, rectangle.Bottom - this._borderGap + 1, 1, this._borderGap - 1);
						}
					}
				}
				Rectangle rect = new Rectangle(x, num, width, height);
				g.FillRectangle(Brushes.White, rect);
				g.FillRectangle(this._controlLBrush, rect);
				foreach (object obj in this._drawCommands)
				{
					DrawCommand drawCommand = (DrawCommand)obj;
					if (drawCommand.Separator && drawCommand.VerticalSeparator)
					{
						rect.X = drawCommand.DrawRect.Right;
						g.FillRectangle(Brushes.White, rect);
						g.FillRectangle(this._controlLBrush, rect);
					}
				}
				int num2 = rectangle.Right + 1;
				int num3 = rectangle.Top + PopupMenu._position[(int)this._style, 17];
				int num4 = rectangle.Bottom + 1;
				int num5 = rectangle.Left + PopupMenu._position[(int)this._style, 16];
				int num6 = rectangle.Left + this._excludeOffset;
				int num7 = rectangle.Left + this._excludeOffset + this._borderGap;
				if (this._borderGap > 0 && !this._excludeTop && this._direction == Direction.Horizontal)
				{
					int width2 = rectWin.Width;
					if (num6 >= num5)
					{
						this.DrawShadowHorizontal(g, num5, num4, num6 - num5, PopupMenu._position[(int)this._style, 17], PopupMenu.Shadow.Left);
					}
					if (num7 <= width2)
					{
						this.DrawShadowHorizontal(g, num7, num4, width2 - num7, PopupMenu._position[(int)this._style, 17], PopupMenu.Shadow.Right);
					}
				}
				else
				{
					if (this._direction == Direction.Vertical && !this._excludeTop)
					{
						num5 = 0;
					}
					this.DrawShadowHorizontal(g, num5, num4, num2, PopupMenu._position[(int)this._style, 17], PopupMenu.Shadow.All);
				}
				this.DrawShadowVertical(g, num2, num3, PopupMenu._position[(int)this._style, 16], num4 - num3 - 1);
				break;
			}
			case VisualStyle.Plain:
				using (SolidBrush solidBrush = new SolidBrush(this._backColor))
				{
					g.FillRectangle(solidBrush, rectWin);
				}
				break;
			}
			if (this._menuCommands.ExtraText.Length > 0)
			{
				this.DrawColumn(g, rectangle);
			}
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x0002A1B0 File Offset: 0x000291B0
		protected void DrawShadowVertical(Graphics g, int left, int top, int width, int height)
		{
			if (this._layered)
			{
				Color color = Color.FromArgb(64, 0, 0, 0);
				Color color2 = Color.FromArgb(48, 0, 0, 0);
				Color color3 = Color.FromArgb(0, 0, 0, 0);
				if (height >= PopupMenu._shadowLength)
				{
					using (LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new Point(left - PopupMenu._shadowLength, top + PopupMenu._shadowLength), new Point(left + PopupMenu._shadowLength, top), color, color3))
					{
						g.FillRectangle(linearGradientBrush, left, top, PopupMenu._shadowLength, PopupMenu._shadowLength);
						top += PopupMenu._shadowLength;
						height -= PopupMenu._shadowLength;
					}
				}
				using (LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(new Point(left, 0), new Point(left + width, 0), color2, color3))
				{
					g.FillRectangle(linearGradientBrush2, left, top, width, height + 1);
				}
			}
			else
			{
				using (SolidBrush solidBrush = new SolidBrush(ControlPaint.Dark(this._backColor)))
				{
					g.FillRectangle(solidBrush, left, top, width, height + 1);
				}
			}
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0002A304 File Offset: 0x00029304
		protected void DrawShadowHorizontal(Graphics g, int left, int top, int width, int height, PopupMenu.Shadow op)
		{
			if (this._layered)
			{
				Color color = Color.FromArgb(64, 0, 0, 0);
				Color color2 = Color.FromArgb(48, 0, 0, 0);
				Color color3 = Color.FromArgb(0, 0, 0, 0);
				if (op != PopupMenu.Shadow.Right && width >= PopupMenu._shadowLength)
				{
					using (LinearGradientBrush linearGradientBrush = new LinearGradientBrush(new Point(left + PopupMenu._shadowLength, top - PopupMenu._shadowLength), new Point(left, top + height), color, color3))
					{
						g.FillRectangle(linearGradientBrush, left, top, PopupMenu._shadowLength, height);
						left += PopupMenu._shadowLength;
						width -= PopupMenu._shadowLength;
					}
				}
				if (op != PopupMenu.Shadow.Left && width >= PopupMenu._shadowLength)
				{
					try
					{
						g.DrawImageUnscaled(PopupMenu.GetShadowCache(PopupMenu._shadowLength, height), left + width - PopupMenu._shadowLength, top);
					}
					catch
					{
					}
					width -= PopupMenu._shadowLength;
				}
				using (LinearGradientBrush linearGradientBrush2 = new LinearGradientBrush(new Point(9999, top), new Point(9999, top + height), color2, color3))
				{
					g.FillRectangle(linearGradientBrush2, left, top, width, height);
				}
			}
			else
			{
				using (SolidBrush solidBrush = new SolidBrush(ControlPaint.Dark(this._backColor)))
				{
					g.FillRectangle(solidBrush, left, top, width, height);
				}
			}
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0002A4AC File Offset: 0x000294AC
		protected void DrawColumn(Graphics g, Rectangle main)
		{
			Rectangle rectangle = new Rectangle(main.Left, main.Top, this._extraSize - PopupMenu._position[(int)this._style, 20], main.Height);
			bool flag = true;
			Brush brush;
			if (this._menuCommands.ExtraBackBrush != null)
			{
				brush = this._menuCommands.ExtraBackBrush;
				flag = false;
				rectangle.Width++;
			}
			else
			{
				brush = new SolidBrush(this._menuCommands.ExtraBackColor);
			}
			g.FillRectangle(brush, rectangle);
			if (flag)
			{
				brush.Dispose();
			}
			rectangle.X += PopupMenu._position[(int)this._style, 18];
			rectangle.Y += PopupMenu._position[(int)this._style, 19];
			rectangle.Width -= PopupMenu._position[(int)this._style, 18] * 2;
			rectangle.Height -= PopupMenu._position[(int)this._style, 19] * 2;
			if (this._style == VisualStyle.Plain)
			{
				rectangle.Height -= SystemInformation.Border3DSize.Height * 2;
			}
			StringFormat stringFormat = new StringFormat();
			stringFormat.FormatFlags = (StringFormatFlags.DirectionVertical | StringFormatFlags.NoWrap | StringFormatFlags.NoClip);
			stringFormat.Alignment = StringAlignment.Near;
			stringFormat.LineAlignment = StringAlignment.Center;
			bool flag2 = true;
			Brush brush2;
			if (this._menuCommands.ExtraTextBrush != null)
			{
				brush2 = this._menuCommands.ExtraTextBrush;
				flag2 = false;
			}
			else
			{
				brush2 = new SolidBrush(this._menuCommands.ExtraTextColor);
			}
			DrawHelper.DrawReverseString(g, this._menuCommands.ExtraText, this._menuCommands.ExtraFont, rectangle, brush2, stringFormat);
			if (flag2)
			{
				brush2.Dispose();
			}
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0002A66C File Offset: 0x0002966C
		internal void DrawSingleCommand(Graphics g, DrawCommand dc, bool hotCommand)
		{
			Rectangle drawRect = dc.DrawRect;
			MenuCommand menuCommand = dc.MenuCommand;
			int num = PopupMenu._position[(int)this._style, 8];
			int num2 = PopupMenu._position[(int)this._style, 5];
			int num3 = PopupMenu._position[(int)this._style, 7];
			int num4 = drawRect.Left + num2;
			int num5 = num2 + PopupMenu._imageWidth + num3;
			int num6 = PopupMenu._position[(int)this._style, 10] + PopupMenu._position[(int)this._style, 11] + PopupMenu._position[(int)this._style, 12];
			int num7 = drawRect.Right - PopupMenu._position[(int)this._style, 12] - PopupMenu._position[(int)this._style, 11];
			int num8 = num7 - PopupMenu._position[(int)this._style, 10] - PopupMenu._position[(int)this._style, 9];
			if (dc.Expansion)
			{
				Rectangle rectangle = drawRect;
				if (this._style == VisualStyle.IDE)
				{
					rectangle.X += num5;
					rectangle.Width -= num5;
				}
				int x = rectangle.Left + (rectangle.Width - PopupMenu._imageHeight) / 2;
				int y = rectangle.Top + (rectangle.Height - PopupMenu._imageHeight) / 2;
				if (hotCommand)
				{
					switch (this._style)
					{
					case VisualStyle.IDE:
					{
						Rectangle rect = new Rectangle(drawRect.Left + 1, drawRect.Top, drawRect.Width - 3, drawRect.Height - 1);
						using (Pen pen = new Pen(this._highlightColorDark))
						{
							using (SolidBrush solidBrush = new SolidBrush(Color.White))
							{
								g.FillRectangle(solidBrush, rect);
							}
							using (SolidBrush solidBrush2 = new SolidBrush(this._highlightColorLight))
							{
								g.FillRectangle(solidBrush2, rect);
								g.DrawRectangle(pen, rect);
							}
						}
						break;
					}
					case VisualStyle.Plain:
						rectangle.Inflate(-2, -2);
						using (Pen pen2 = new Pen(ControlPaint.LightLight(this._backColor)))
						{
							using (Pen pen3 = new Pen(ControlPaint.DarkDark(this._backColor)))
							{
								g.DrawLine(pen2, rectangle.Right, rectangle.Top, rectangle.Left, rectangle.Top);
								g.DrawLine(pen2, rectangle.Left, rectangle.Top, rectangle.Left, rectangle.Bottom);
								g.DrawLine(pen3, rectangle.Left, rectangle.Bottom, rectangle.Right, rectangle.Bottom);
								g.DrawLine(pen3, rectangle.Right, rectangle.Bottom, rectangle.Right, rectangle.Top);
							}
						}
						break;
					}
				}
				else
				{
					switch (this._style)
					{
					case VisualStyle.IDE:
						g.FillRectangle(this._controlLLBrush, new Rectangle(drawRect.Left + 1, drawRect.Top, drawRect.Width - 1, drawRect.Height));
						g.FillRectangle(Brushes.White, new Rectangle(drawRect.Left, drawRect.Top, num5, drawRect.Height));
						g.FillRectangle(this._controlLBrush, new Rectangle(drawRect.Left, drawRect.Top, num5, drawRect.Height));
						break;
					case VisualStyle.Plain:
						using (SolidBrush solidBrush3 = new SolidBrush(this._backColor))
						{
							g.FillRectangle(solidBrush3, new Rectangle(drawRect.Left, drawRect.Top, drawRect.Width, drawRect.Height));
						}
						break;
					}
				}
				g.DrawImage(PopupMenu._menuImages.Images[6], x, y);
			}
			else if (dc.Separator)
			{
				if (dc.VerticalSeparator)
				{
					switch (this._style)
					{
					case VisualStyle.IDE:
						using (Pen pen4 = new Pen(ControlPaint.Dark(this._backColor)))
						{
							g.DrawLine(pen4, drawRect.Left, drawRect.Top, drawRect.Left, drawRect.Bottom);
						}
						break;
					case VisualStyle.Plain:
					{
						ButtonBorderStyle buttonBorderStyle = ButtonBorderStyle.Inset;
						ButtonBorderStyle buttonBorderStyle2 = ButtonBorderStyle.Inset;
						Rectangle bounds = new Rectangle(drawRect.Left + 1, drawRect.Top, 2, drawRect.Height);
						ControlPaint.DrawBorder(g, bounds, this._backColor, 1, buttonBorderStyle, this._backColor, 0, buttonBorderStyle2, this._backColor, 1, buttonBorderStyle, this._backColor, 0, buttonBorderStyle2);
						break;
					}
					}
				}
				else
				{
					switch (this._style)
					{
					case VisualStyle.IDE:
					{
						Rectangle rect2 = new Rectangle(drawRect.Left, drawRect.Top, num5, drawRect.Height);
						g.FillRectangle(Brushes.White, rect2);
						g.FillRectangle(this._controlLBrush, rect2);
						using (Pen pen5 = new Pen(Color.FromArgb(75, this._textColor)))
						{
							g.DrawLine(pen5, drawRect.Left + num5 + num, drawRect.Top + 2, drawRect.Right, drawRect.Top + 2);
						}
						break;
					}
					case VisualStyle.Plain:
					{
						if (dc.Infrequent && this._highlightInfrequent)
						{
							using (Brush brush = new SolidBrush(ControlPaint.Light(this._backColor)))
							{
								g.FillRectangle(brush, drawRect);
							}
						}
						ButtonBorderStyle buttonBorderStyle3 = ButtonBorderStyle.Inset;
						ButtonBorderStyle buttonBorderStyle4 = ButtonBorderStyle.Inset;
						Rectangle bounds2 = new Rectangle(drawRect.Left + 2, drawRect.Top + 2, drawRect.Width - 4, 2);
						ControlPaint.DrawBorder(g, bounds2, this._backColor, 0, buttonBorderStyle4, this._backColor, 1, buttonBorderStyle3, this._backColor, 0, buttonBorderStyle4, this._backColor, 1, buttonBorderStyle3);
						break;
					}
					}
				}
			}
			else
			{
				int num9 = drawRect.Left + num5 + num;
				if (hotCommand)
				{
					switch (this._style)
					{
					case VisualStyle.IDE:
					{
						Rectangle rect3 = new Rectangle(drawRect.Left + 1, drawRect.Top, drawRect.Width - 3, drawRect.Height - 1);
						using (Pen pen6 = new Pen(this._highlightColorDark))
						{
							using (SolidBrush solidBrush4 = new SolidBrush(Color.White))
							{
								g.FillRectangle(solidBrush4, rect3);
							}
							using (SolidBrush solidBrush5 = new SolidBrush(this._highlightColorLight))
							{
								g.FillRectangle(solidBrush5, rect3);
								g.DrawRectangle(pen6, rect3);
							}
						}
						break;
					}
					case VisualStyle.Plain:
						using (SolidBrush solidBrush6 = new SolidBrush(this._highlightColorDark))
						{
							g.FillRectangle(solidBrush6, drawRect);
						}
						break;
					}
				}
				else
				{
					switch (this._style)
					{
					case VisualStyle.IDE:
					{
						g.FillRectangle(this._controlLLBrush, new Rectangle(drawRect.Left + 1, drawRect.Top, drawRect.Width - 1, drawRect.Height));
						if (dc.Infrequent && this._highlightInfrequent)
						{
							g.FillRectangle(Brushes.White, new Rectangle(num9, drawRect.Top, drawRect.Right - num9 - num, drawRect.Height));
							g.FillRectangle(this._controlEBrush, new Rectangle(num9, drawRect.Top, drawRect.Right - num9 - num, drawRect.Height));
						}
						Rectangle rect4 = new Rectangle(drawRect.Left, drawRect.Top, num5, drawRect.Height);
						g.FillRectangle(Brushes.White, rect4);
						g.FillRectangle(this._controlLBrush, rect4);
						break;
					}
					case VisualStyle.Plain:
						if (dc.Infrequent && this._highlightInfrequent)
						{
							using (Brush brush2 = new SolidBrush(ControlPaint.Light(this._backColor)))
							{
								g.FillRectangle(brush2, new Rectangle(drawRect.Left, drawRect.Top, drawRect.Width, drawRect.Height));
							}
						}
						else
						{
							using (Brush brush3 = new SolidBrush(this._backColor))
							{
								g.FillRectangle(brush3, new Rectangle(drawRect.Left, drawRect.Top, drawRect.Width, drawRect.Height));
							}
						}
						if (dc.TopBorder && this._highlightInfrequent)
						{
							using (Pen pen7 = new Pen(ControlPaint.Dark(this._backColor)))
							{
								g.DrawLine(pen7, drawRect.Left, drawRect.Top, drawRect.Right, drawRect.Top);
							}
						}
						if (dc.BottomBorder && this._highlightInfrequent)
						{
							using (Pen pen8 = new Pen(ControlPaint.LightLight(this._backColor)))
							{
								g.DrawLine(pen8, drawRect.Left, drawRect.Bottom - 1, drawRect.Right, drawRect.Bottom - 1);
							}
						}
						break;
					}
				}
				Rectangle rectangle2 = new Rectangle(num9, drawRect.Top, num8 - num9, drawRect.Height);
				StringFormat stringFormat = new StringFormat();
				stringFormat.FormatFlags = (StringFormatFlags.NoWrap | StringFormatFlags.NoClip);
				stringFormat.Alignment = StringAlignment.Near;
				stringFormat.LineAlignment = StringAlignment.Center;
				stringFormat.HotkeyPrefix = HotkeyPrefix.Show;
				SolidBrush brush4;
				if (menuCommand.Enabled)
				{
					if (!hotCommand || this._style == VisualStyle.IDE)
					{
						brush4 = new SolidBrush(this._textColor);
					}
					else
					{
						brush4 = new SolidBrush(this._highlightTextColor);
					}
				}
				else
				{
					brush4 = new SolidBrush(SystemColors.GrayText);
				}
				Rectangle r = rectangle2;
				r.Offset(1, 1);
				if (menuCommand.Enabled || this._style == VisualStyle.IDE)
				{
					g.DrawString(menuCommand.Text, this._textFont, brush4, rectangle2, stringFormat);
				}
				else
				{
					if (this._style == VisualStyle.Plain)
					{
						using (SolidBrush solidBrush7 = new SolidBrush(Color.White))
						{
							g.DrawString(menuCommand.Text, this._textFont, solidBrush7, r, stringFormat);
						}
					}
					g.DrawString(menuCommand.Text, this._textFont, brush4, rectangle2, stringFormat);
				}
				if (menuCommand.Shortcut != Shortcut.None)
				{
					stringFormat.Alignment = StringAlignment.Far;
					if (menuCommand.Enabled || this._style == VisualStyle.IDE)
					{
						g.DrawString(this.GetShortcutText(menuCommand.Shortcut), this._textFont, brush4, rectangle2, stringFormat);
					}
					else
					{
						if (this._style == VisualStyle.Plain)
						{
							using (SolidBrush solidBrush8 = new SolidBrush(Color.White))
							{
								g.DrawString(this.GetShortcutText(menuCommand.Shortcut), this._textFont, solidBrush8, r, stringFormat);
							}
						}
						g.DrawString(this.GetShortcutText(menuCommand.Shortcut), this._textFont, brush4, rectangle2, stringFormat);
					}
				}
				int num10 = drawRect.Top + (drawRect.Height - PopupMenu._imageHeight) / 2;
				Image image = null;
				if (menuCommand.Checked)
				{
					switch (this._style)
					{
					case VisualStyle.IDE:
					{
						Pen pen9;
						Brush brush5;
						if (menuCommand.Enabled)
						{
							pen9 = new Pen(this._highlightColorDark);
							brush5 = new SolidBrush(this._highlightColorLightLight);
						}
						else
						{
							pen9 = new Pen(SystemColors.GrayText);
							brush5 = new SolidBrush(Color.FromArgb(20, SystemColors.GrayText));
						}
						Rectangle rect5 = new Rectangle(num4 - 1, num10 - 1, PopupMenu._imageHeight + 2, PopupMenu._imageWidth + 2);
						g.FillRectangle(brush5, rect5);
						g.DrawRectangle(pen9, rect5);
						pen9.Dispose();
						brush5.Dispose();
						break;
					}
					}
					if (menuCommand.RadioCheck)
					{
						if (hotCommand && this._style == VisualStyle.Plain)
						{
							image = PopupMenu._menuImages.Images[4];
						}
						else
						{
							image = PopupMenu._menuImages.Images[1];
						}
					}
					else if (hotCommand && this._style == VisualStyle.Plain)
					{
						image = PopupMenu._menuImages.Images[3];
					}
					else
					{
						image = PopupMenu._menuImages.Images[0];
					}
				}
				else
				{
					try
					{
						if (menuCommand.Image != null)
						{
							image = menuCommand.Image;
						}
						else if (menuCommand.ImageList != null && menuCommand.ImageIndex >= 0)
						{
							image = menuCommand.ImageList.Images[menuCommand.ImageIndex];
						}
					}
					catch (Exception)
					{
						image = PopupMenu._menuImages.Images[7];
					}
				}
				if (image != null)
				{
					if (menuCommand.Enabled)
					{
						if (hotCommand && !menuCommand.Checked && this._style == VisualStyle.IDE)
						{
							Bitmap bitmap = new Bitmap((Bitmap)image);
							Color color = Color.FromArgb(154, 156, 146);
							Color right = Color.FromArgb(0, 0, 0, 0);
							for (int i = 0; i < image.Width; i++)
							{
								for (int j = 0; j < image.Height; j++)
								{
									if (bitmap.GetPixel(i, j) != right)
									{
										bitmap.SetPixel(i, j, color);
									}
								}
							}
							g.DrawImage(bitmap, num4 + 1, num10 + 1);
							g.DrawImage(image, num4 - 1, num10 - 1);
						}
						else
						{
							Bitmap bitmap2 = new Bitmap(image);
							Color right2 = Color.FromArgb(0, 0, 0, 0);
							for (int k = 0; k < image.Width; k++)
							{
								for (int l = 0; l < image.Height; l++)
								{
									Color pixel = bitmap2.GetPixel(k, l);
									if (pixel != right2)
									{
										Color color2 = Color.FromArgb((int)(pixel.R + 76 - (pixel.R + 32) / 64 * 19), (int)(pixel.G + 76 - (pixel.G + 32) / 64 * 19), (int)(pixel.B + 76 - (pixel.B + 32) / 64 * 19));
										bitmap2.SetPixel(k, l, color2);
									}
								}
							}
							g.DrawImage(bitmap2, num4, num10);
						}
					}
					else
					{
						ControlPaint.DrawImageDisabled(g, image, num4, num10, SystemColors.HighlightText);
					}
				}
				if (dc.SubMenu)
				{
					if (menuCommand.Enabled)
					{
						int index = 2;
						if (hotCommand && this._style == VisualStyle.Plain)
						{
							index = 5;
						}
						g.DrawImage(PopupMenu._menuImages.Images[index], num7, num10);
					}
					else
					{
						ControlPaint.DrawImageDisabled(g, PopupMenu._menuImages.Images[2], num7, num10, this._highlightTextColor);
					}
				}
			}
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x0002B70C File Offset: 0x0002A70C
		protected void DrawAllCommands(Graphics g)
		{
			for (int i = 0; i < this._drawCommands.Count; i++)
			{
				DrawCommand dc = this._drawCommands[i] as DrawCommand;
				this.DrawSingleCommand(g, dc, i == this._trackItem);
			}
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x0002B754 File Offset: 0x0002A754
		protected string GetShortcutText(Shortcut shortcut)
		{
			char c = (char)(shortcut & (Shortcut)65535);
			string result;
			if (c >= '0' && c <= '9')
			{
				string text = "";
				int num = (int)((long)shortcut & (long)((ulong)-65536));
				if ((num & 65536) != 0)
				{
					text += "Shift+";
				}
				if ((num & 131072) != 0)
				{
					text += "Ctrl+";
				}
				if ((num & 262144) != 0)
				{
					text += "Alt+";
				}
				text += c;
				result = text;
			}
			else
			{
				result = TypeDescriptor.GetConverter(typeof(Keys)).ConvertToString((Keys)shortcut);
			}
			return result;
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x0002B7F4 File Offset: 0x0002A7F4
		protected bool ProcessKeyUp()
		{
			int num = this._trackItem;
			int num2 = num;
			int i = 0;
			while (i < this._drawCommands.Count)
			{
				num--;
				bool result;
				if (num == num2)
				{
					result = false;
				}
				else
				{
					if (num < 0)
					{
						num = this._drawCommands.Count - 1;
					}
					DrawCommand drawCommand = this._drawCommands[num] as DrawCommand;
					if (drawCommand.Separator || !drawCommand.Enabled || num == this._trackItem)
					{
						i++;
						continue;
					}
					this.SwitchSelection(this._trackItem, num, false, false);
					result = true;
				}
				return result;
			}
			return false;
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x0002B888 File Offset: 0x0002A888
		protected bool ProcessKeyDown()
		{
			int num = this._trackItem;
			for (int i = 0; i < this._drawCommands.Count; i++)
			{
				num++;
				if (num >= this._drawCommands.Count)
				{
					num = 0;
				}
				DrawCommand drawCommand = this._drawCommands[num] as DrawCommand;
				if (!drawCommand.Separator && drawCommand.Enabled && num != this._trackItem)
				{
					this.SwitchSelection(this._trackItem, num, false, false);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x0002B910 File Offset: 0x0002A910
		protected void ProcessKeyLeft()
		{
			bool flag = this._parentMenu != null || this._parentControl != null;
			bool flag2 = false;
			if (this._trackItem != -1)
			{
				DrawCommand drawCommand = this._drawCommands[this._trackItem] as DrawCommand;
				int col = drawCommand.Col;
				int row = drawCommand.Row;
				if (col > 0)
				{
					int newItem = -1;
					int num = -1;
					int num2 = col - 1;
					DrawCommand drawCommand2 = null;
					for (int i = 0; i < this._drawCommands.Count; i++)
					{
						DrawCommand drawCommand3 = this._drawCommands[i] as DrawCommand;
						if (drawCommand3.Col == num2 && drawCommand3.Row <= row && drawCommand3.Row > num && !drawCommand3.Separator && drawCommand3.Enabled)
						{
							num = drawCommand3.Row;
							drawCommand2 = drawCommand3;
							newItem = i;
						}
					}
					if (drawCommand2 != null)
					{
						this.SwitchSelection(this._trackItem, newItem, false, false);
					}
					else
					{
						flag2 = true;
					}
				}
				else
				{
					flag2 = true;
				}
			}
			else if (this._parentMenu != null)
			{
				if (!this.ProcessKeyUp())
				{
					flag2 = true;
				}
			}
			else
			{
				flag2 = true;
			}
			if (flag && flag2)
			{
				this._returnCommand = null;
				this._timer.Stop();
				this._exitLoop = true;
				if (this._parentMenu == null)
				{
					this._returnDir = -1;
				}
			}
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x0002BA54 File Offset: 0x0002AA54
		protected bool ProcessKeyRight()
		{
			bool flag = this._parentControl != null;
			bool flag2 = false;
			bool result = false;
			if (this._trackItem != -1)
			{
				DrawCommand drawCommand = this._drawCommands[this._trackItem] as DrawCommand;
				if (drawCommand.SubMenu)
				{
					this.OperateSubMenu(this._trackItem, true);
					result = true;
				}
				else
				{
					int col = drawCommand.Col;
					int row = drawCommand.Row;
					int newItem = -1;
					int num = -1;
					int num2 = col + 1;
					DrawCommand drawCommand2 = null;
					for (int i = 0; i < this._drawCommands.Count; i++)
					{
						DrawCommand drawCommand3 = this._drawCommands[i] as DrawCommand;
						if (drawCommand3.Col == num2 && drawCommand3.Row <= row && drawCommand3.Row > num && !drawCommand3.Separator && drawCommand3.Enabled)
						{
							num = drawCommand3.Row;
							drawCommand2 = drawCommand3;
							newItem = i;
						}
					}
					if (drawCommand2 != null)
					{
						this.SwitchSelection(this._trackItem, newItem, false, false);
					}
					else
					{
						flag2 = true;
					}
				}
			}
			else if (this._parentMenu != null)
			{
				if (!this.ProcessKeyDown())
				{
					flag2 = true;
				}
			}
			else
			{
				flag2 = true;
			}
			if (flag && flag2)
			{
				this._returnCommand = null;
				this._timer.Stop();
				this._exitLoop = true;
				this._returnDir = 1;
			}
			return result;
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x0002BBA0 File Offset: 0x0002ABA0
		protected int ProcessMnemonicKey(char key)
		{
			for (int i = 0; i < this._drawCommands.Count; i++)
			{
				DrawCommand drawCommand = this._drawCommands[i] as DrawCommand;
				if (drawCommand.Enabled && key == drawCommand.Mnemonic)
				{
					int result;
					if (drawCommand.SubMenu)
					{
						if (this._trackItem != i)
						{
							this.SwitchSelection(this._trackItem, i, true, false);
						}
						result = -1;
					}
					else
					{
						result = i;
					}
					return result;
				}
			}
			return -1;
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x0002BC14 File Offset: 0x0002AC14
		protected POINT MousePositionToScreen(MSG msg)
		{
			POINT result;
			result.x = (int)((short)((int)msg.lParam & 65535));
			result.y = (int)((short)((uint)((int)msg.lParam & -65536) >> 16));
			User32.ClientToScreen(msg.hwnd, ref result);
			return result;
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x0002BC6C File Offset: 0x0002AC6C
		protected bool ParentControlWantsMouseMessage(POINT screenPos, ref MSG msg)
		{
			if (msg.message == 512 && this._parentControl != null)
			{
				RECT rect = default(RECT);
				User32.GetWindowRect(this._parentControl.Handle, ref rect);
				if (screenPos.x >= rect.left && screenPos.x <= rect.right && screenPos.y >= rect.top && screenPos.y <= rect.bottom)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x0002BCF4 File Offset: 0x0002ACF4
		internal PopupMenu ParentPopupMenuWantsMouseMessage(POINT screenPos, ref MSG msg)
		{
			PopupMenu result;
			if (this._parentMenu != null)
			{
				result = this._parentMenu.WantMouseMessage(screenPos);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x0002BD20 File Offset: 0x0002AD20
		protected PopupMenu WantMouseMessage(POINT screenPos)
		{
			RECT rect = default(RECT);
			User32.GetWindowRect(base.Handle, ref rect);
			PopupMenu result;
			if (screenPos.x >= rect.left && screenPos.x <= rect.right && screenPos.y >= rect.top && screenPos.y <= rect.bottom)
			{
				result = this;
			}
			else if (this._parentMenu != null)
			{
				result = this._parentMenu.WantMouseMessage(screenPos);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x0002BDA4 File Offset: 0x0002ADA4
		protected void SwitchSelection(int oldItem, int newItem, bool mouseChange, bool reverting)
		{
			bool flag = false;
			using (Graphics graphics = Graphics.FromHwnd(base.Handle))
			{
				if (oldItem != -1)
				{
					DrawCommand drawCommand = this._drawCommands[oldItem] as DrawCommand;
					if (this._layered)
					{
						flag = true;
					}
					else
					{
						this.DrawSingleCommand(graphics, this._drawCommands[oldItem] as DrawCommand, false);
					}
					if (drawCommand.MenuCommand != null)
					{
						this.OnDeselected(drawCommand.MenuCommand);
					}
				}
				if (newItem != -1)
				{
					this._timer.Stop();
					if (!reverting && this._childMenu != null)
					{
						this._timer.Interval = PopupMenu._selectionDelay;
						this._timer.Start();
					}
					DrawCommand drawCommand2 = this._drawCommands[newItem] as DrawCommand;
					if (!drawCommand2.Separator && drawCommand2.Enabled)
					{
						if (this._layered)
						{
							flag = true;
						}
						else
						{
							this.DrawSingleCommand(graphics, drawCommand2, true);
						}
						if (!reverting && mouseChange)
						{
							if (drawCommand2.Expansion)
							{
								this._timer.Interval = PopupMenu._expansionDelay;
							}
							else
							{
								this._timer.Interval = PopupMenu._selectionDelay;
							}
							this._timer.Start();
						}
						if (drawCommand2.MenuCommand != null)
						{
							this.OnSelected(drawCommand2.MenuCommand);
						}
					}
					else
					{
						newItem = -1;
					}
				}
				this._trackItem = newItem;
				if (this._layered && flag)
				{
					this.UpdateLayeredWindow();
				}
			}
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x0002BF14 File Offset: 0x0002AF14
		protected void OnTimerExpire(object sender, EventArgs e)
		{
			this._timer.Stop();
			bool flag = true;
			if (this._childMenu != null)
			{
				if (this._popupItem != this._trackItem)
				{
					User32.PostMessage(this._childMenu.Handle, this.WM_DISMISS, 0U, 0U);
				}
				else
				{
					flag = false;
				}
			}
			if (flag && this._trackItem != -1)
			{
				DrawCommand drawCommand = this._drawCommands[this._trackItem] as DrawCommand;
				if (drawCommand.SubMenu)
				{
					this.OperateSubMenu(this._trackItem, false);
				}
				else if (drawCommand.Expansion)
				{
					this.RegenerateExpansion();
				}
			}
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x0002BFA9 File Offset: 0x0002AFA9
		protected void OperateSubMenu(int popupItem, bool selectFirst)
		{
			User32.PostMessage(base.Handle, this.WM_OPERATE_SUBMENU, (uint)popupItem, selectFirst ? 1U : 0U);
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x0002BFC8 File Offset: 0x0002AFC8
		protected void OnWM_OPERATE_SUBMENU(ref Message m)
		{
			int num = (int)m.WParam;
			bool selectFirst = m.LParam != IntPtr.Zero;
			this._popupItem = num;
			this._childMenu = new PopupMenu();
			DrawCommand drawCommand = this._drawCommands[num] as DrawCommand;
			POINT point;
			point.x = drawCommand.DrawRect.Right;
			point.y = drawCommand.DrawRect.Top;
			User32.ClientToScreen(base.Handle, ref point);
			POINT point2;
			point2.x = drawCommand.DrawRect.Left;
			point2.y = drawCommand.DrawRect.Top;
			User32.ClientToScreen(base.Handle, ref point2);
			this._childMenu.Style = this.Style;
			this._childMenu.Font = this.Font;
			this._childMenu.BackColor = this.BackColor;
			this._childMenu.TextColor = this.TextColor;
			this._childMenu.HighlightTextColor = this.HighlightTextColor;
			this._childMenu.HighlightColor = this.HighlightColor;
			this._childMenu.Animate = this.Animate;
			this._childMenu.AnimateStyle = this.AnimateStyle;
			this._childMenu.AnimateTime = this.AnimateTime;
			int num2 = 0;
			this._childMenu.RememberExpansion = this._rememberExpansion;
			this._childMenu._showInfrequent = drawCommand.MenuCommand.MenuCommands.ShowInfrequent;
			this._childMenu.HighlightInfrequent = this._highlightInfrequent;
			drawCommand.MenuCommand.OnPopupStart();
			this._returnCommand = this._childMenu.InternalTrackPopup(new Point(point.x, point.y), new Point(point2.x, point2.y), drawCommand.MenuCommand.MenuCommands, this, selectFirst, this._parentControl, this._popupRight, this._popupDown, this._animateFirst, ref num2);
			drawCommand.MenuCommand.OnPopupEnd();
			this._popupItem = -1;
			this._childMenu = null;
			this._animateFirst = false;
			if (this._returnCommand != null || num2 != 0)
			{
				this._timer.Stop();
				this._exitLoop = true;
				this._returnDir = num2;
			}
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x0002C214 File Offset: 0x0002B214
		public virtual void OnSelected(MenuCommand mc)
		{
			if (this._parentControl != null)
			{
				this._parentControl.OnSelected(mc);
			}
			else if (this.Selected != null)
			{
				this.Selected(mc);
			}
			else if (this._parentMenu != null)
			{
				this._parentMenu.OnSelected(mc);
			}
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x0002C264 File Offset: 0x0002B264
		public virtual void OnDeselected(MenuCommand mc)
		{
			if (this._parentControl != null)
			{
				this._parentControl.OnDeselected(mc);
			}
			else if (this.Deselected != null)
			{
				this.Deselected(mc);
			}
			else if (this._parentMenu != null)
			{
				this._parentMenu.OnDeselected(mc);
			}
		}

		// Token: 0x06000822 RID: 2082 RVA: 0x0002C2B4 File Offset: 0x0002B2B4
		protected void OnWM_PAINT(ref Message m)
		{
			PAINTSTRUCT paintstruct = default(PAINTSTRUCT);
			IntPtr hdc = User32.BeginPaint(m.HWnd, ref paintstruct);
			RECT rect = default(RECT);
			User32.GetWindowRect(base.Handle, ref rect);
			Rectangle rectWin = new Rectangle(0, 0, rect.right - rect.left, rect.bottom - rect.top);
			using (Graphics graphics = Graphics.FromHdc(hdc))
			{
				Bitmap image = new Bitmap(rectWin.Width, rectWin.Height);
				using (Graphics graphics2 = Graphics.FromImage(image))
				{
					this.DrawBackground(graphics2, rectWin);
					this.DrawAllCommands(graphics2);
				}
				graphics.DrawImageUnscaled(image, 0, 0);
			}
			User32.EndPaint(m.HWnd, ref paintstruct);
		}

		// Token: 0x06000823 RID: 2083 RVA: 0x0002C3B4 File Offset: 0x0002B3B4
		protected void OnWM_ACTIVATEAPP(ref Message m)
		{
			this._timer.Stop();
			this._exitLoop = true;
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x0002C3C8 File Offset: 0x0002B3C8
		protected void SubMenuMovement()
		{
			this._timer.Stop();
			if (this._popupItem != this._trackItem)
			{
				this.SwitchSelection(this._trackItem, this._popupItem, false, true);
			}
			if (this._parentMenu != null)
			{
				this._parentMenu.SubMenuMovement();
			}
		}

		// Token: 0x06000825 RID: 2085 RVA: 0x0002C418 File Offset: 0x0002B418
		protected void OnWM_MOUSEMOVE(int xPos, int yPos)
		{
			xPos -= this._currentPoint.X;
			yPos -= this._currentPoint.Y;
			if (this._parentMenu != null)
			{
				this._parentMenu.SubMenuMovement();
			}
			this._mouseOver = true;
			Point point = new Point(xPos, yPos);
			if (this._lastMousePos != point)
			{
				for (int i = 0; i < this._drawCommands.Count; i++)
				{
					DrawCommand drawCommand = this._drawCommands[i] as DrawCommand;
					if (drawCommand.DrawRect.Contains(point) && this._trackItem != i)
					{
						this.SwitchSelection(this._trackItem, i, true, false);
					}
				}
				this._lastMousePos = point;
			}
		}

		// Token: 0x06000826 RID: 2086 RVA: 0x0002C4CC File Offset: 0x0002B4CC
		protected void OnWM_MOUSELEAVE()
		{
			if (this._trackItem != -1 && this._childMenu == null)
			{
				this.SwitchSelection(this._trackItem, -1, false, false);
			}
			this._mouseOver = false;
			this._lastMousePos = new Point(-1, -1);
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0002C504 File Offset: 0x0002B504
		protected void OnWM_YBUTTONUP(int xPos, int yPos)
		{
			xPos -= this._currentPoint.X;
			yPos -= this._currentPoint.Y;
			Point pt = new Point(xPos, yPos);
			for (int i = 0; i < this._drawCommands.Count; i++)
			{
				DrawCommand drawCommand = this._drawCommands[i] as DrawCommand;
				if (drawCommand.DrawRect.Contains(pt) && this._trackItem != i)
				{
					this.SwitchSelection(this._trackItem, i, false, false);
				}
			}
			if (this._trackItem != -1)
			{
				DrawCommand drawCommand2 = this._drawCommands[this._trackItem] as DrawCommand;
				if (drawCommand2.SubMenu)
				{
					if (this._popupItem != this._trackItem)
					{
						if (this._childMenu != null)
						{
							User32.PostMessage(this._childMenu.Handle, this.WM_DISMISS, 0U, 0U);
						}
						this.OperateSubMenu(this._trackItem, false);
					}
				}
				else if (drawCommand2.Expansion)
				{
					this.RegenerateExpansion();
				}
				else
				{
					if (this._childMenu != null)
					{
						User32.PostMessage(this._childMenu.Handle, this.WM_DISMISS, 0U, 0U);
					}
					this._returnCommand = drawCommand2.MenuCommand;
					this._timer.Stop();
					this._exitLoop = true;
				}
			}
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0002C642 File Offset: 0x0002B642
		protected void OnWM_MOUSEACTIVATE(ref Message m)
		{
			m.Result = (IntPtr)3L;
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x0002C651 File Offset: 0x0002B651
		protected void OnWM_SETCURSOR()
		{
			User32.SetCursor(User32.LoadCursor(IntPtr.Zero, 32512U));
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0002C668 File Offset: 0x0002B668
		protected void OnWM_DISMISS()
		{
			if (this._childMenu != null)
			{
				User32.PostMessage(this._childMenu.Handle, this.WM_DISMISS, 0U, 0U);
			}
			this._returnCommand = null;
			this._timer.Stop();
			this._exitLoop = true;
			this.HideMenuWindow();
			this.DestroyHandle();
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x0002C6BC File Offset: 0x0002B6BC
		protected bool OnWM_NCHITTEST(ref Message m)
		{
			POINT point;
			point.x = (int)((short)((int)m.LParam & 65535));
			point.y = (int)((short)((uint)((int)m.LParam & -65536) >> 16));
			if (this._style == VisualStyle.IDE)
			{
				POINT point2;
				point2.x = this._currentSize.Width - PopupMenu._position[(int)this._style, 16];
				point2.y = this._currentSize.Height - PopupMenu._position[(int)this._style, 17];
				User32.ClientToScreen(base.Handle, ref point2);
				if (point.x > point2.x || point.y > point2.y)
				{
					m.Result = (IntPtr)(-1L);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x0002C798 File Offset: 0x0002B798
		protected override void WndProc(ref Message m)
		{
			if (m.Msg == this.WM_DISMISS)
			{
				this.OnWM_DISMISS();
			}
			else if (m.Msg == this.WM_OPERATE_SUBMENU)
			{
				this.OnWM_OPERATE_SUBMENU(ref m);
			}
			else
			{
				int msg = m.Msg;
				if (msg <= 28)
				{
					if (msg == 15)
					{
						this.OnWM_PAINT(ref m);
						return;
					}
					if (msg == 28)
					{
						this.OnWM_ACTIVATEAPP(ref m);
						return;
					}
				}
				else
				{
					switch (msg)
					{
					case 32:
						this.OnWM_SETCURSOR();
						return;
					case 33:
						this.OnWM_MOUSEACTIVATE(ref m);
						return;
					default:
						if (msg == 132)
						{
							if (!this.OnWM_NCHITTEST(ref m))
							{
								base.WndProc(ref m);
							}
							return;
						}
						break;
					}
				}
				base.WndProc(ref m);
			}
		}

		// Token: 0x0600082D RID: 2093 RVA: 0x0002C848 File Offset: 0x0002B848
		protected unsafe static Bitmap GetShadowCache(int width, int height)
		{
			Bitmap shadowCache;
			if (PopupMenu._shadowCacheWidth == width && PopupMenu._shadowCacheHeight == height && PopupMenu._shadowCache != null)
			{
				shadowCache = PopupMenu._shadowCache;
			}
			else
			{
				if (PopupMenu._shadowCache != null)
				{
					PopupMenu._shadowCache.Dispose();
				}
				Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);
				BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
				uint* ptr = (uint*)((void*)bitmapData.Scan0);
				for (int i = 0; i < height; i++)
				{
					int num = bitmapData.Stride * i / 4;
					int num2 = 64 * (height - i) / (height + 1);
					for (int j = 0; j < width; j++)
					{
						int num3 = num2 * (width - j) / (width + 1);
						ptr[4 * (num + j) / 4] = (uint)((uint)num3 << 24);
					}
				}
				bitmap.UnlockBits(bitmapData);
				PopupMenu._shadowCache = bitmap;
				PopupMenu._shadowCacheWidth = width;
				PopupMenu._shadowCacheHeight = height;
				shadowCache = PopupMenu._shadowCache;
			}
			return shadowCache;
		}

		// Token: 0x04000347 RID: 839
		protected static readonly int[,] _position = new int[,]
		{
			{
				2,
				1,
				0,
				1,
				2,
				3,
				3,
				5,
				4,
				4,
				2,
				6,
				5,
				5,
				1,
				10,
				4,
				4,
				2,
				2,
				0,
				0
			},
			{
				1,
				0,
				1,
				2,
				2,
				1,
				3,
				4,
				3,
				3,
				2,
				8,
				5,
				5,
				5,
				10,
				0,
				0,
				2,
				2,
				2,
				5
			}
		};

		// Token: 0x04000348 RID: 840
		protected static int _selectionDelay = 400;

		// Token: 0x04000349 RID: 841
		protected static int _expansionDelay = 1100;

		// Token: 0x0400034A RID: 842
		protected static int _imageWidth = 16;

		// Token: 0x0400034B RID: 843
		protected static int _imageHeight = 16;

		// Token: 0x0400034C RID: 844
		protected static int _shadowLength = 4;

		// Token: 0x0400034D RID: 845
		protected static int _shadowHalf = 2;

		// Token: 0x0400034E RID: 846
		protected static int _blendSteps = 6;

		// Token: 0x0400034F RID: 847
		protected static Bitmap _shadowCache = null;

		// Token: 0x04000350 RID: 848
		protected static int _shadowCacheWidth = 0;

		// Token: 0x04000351 RID: 849
		protected static int _shadowCacheHeight = 0;

		// Token: 0x04000352 RID: 850
		protected static ImageList _menuImages = null;

		// Token: 0x04000353 RID: 851
		protected static bool _supportsLayered = false;

		// Token: 0x04000354 RID: 852
		protected readonly int WM_DISMISS = 1025;

		// Token: 0x04000355 RID: 853
		protected readonly int WM_OPERATE_SUBMENU = 1026;

		// Token: 0x04000356 RID: 854
		protected System.Windows.Forms.Timer _timer;

		// Token: 0x04000357 RID: 855
		protected Font _textFont;

		// Token: 0x04000358 RID: 856
		protected int _popupItem;

		// Token: 0x04000359 RID: 857
		protected int _trackItem;

		// Token: 0x0400035A RID: 858
		protected int _borderGap;

		// Token: 0x0400035B RID: 859
		protected int _returnDir;

		// Token: 0x0400035C RID: 860
		protected int _extraSize;

		// Token: 0x0400035D RID: 861
		protected int _excludeOffset;

		// Token: 0x0400035E RID: 862
		protected int _animateTime;

		// Token: 0x0400035F RID: 863
		protected bool _animateFirst;

		// Token: 0x04000360 RID: 864
		protected bool _animateIn;

		// Token: 0x04000361 RID: 865
		protected bool _layered;

		// Token: 0x04000362 RID: 866
		protected bool _exitLoop;

		// Token: 0x04000363 RID: 867
		protected bool _mouseOver;

		// Token: 0x04000364 RID: 868
		protected bool _popupDown;

		// Token: 0x04000365 RID: 869
		protected bool _popupRight;

		// Token: 0x04000366 RID: 870
		protected bool _excludeTop;

		// Token: 0x04000367 RID: 871
		protected bool _showInfrequent;

		// Token: 0x04000368 RID: 872
		protected bool _rememberExpansion;

		// Token: 0x04000369 RID: 873
		protected bool _highlightInfrequent;

		// Token: 0x0400036A RID: 874
		protected Color _backColor;

		// Token: 0x0400036B RID: 875
		protected Color _textColor;

		// Token: 0x0400036C RID: 876
		protected Color _highlightTextColor;

		// Token: 0x0400036D RID: 877
		protected Color _highlightColor;

		// Token: 0x0400036E RID: 878
		protected Color _highlightColorDark;

		// Token: 0x0400036F RID: 879
		protected Color _highlightColorLight;

		// Token: 0x04000370 RID: 880
		protected Color _highlightColorLightLight;

		// Token: 0x04000371 RID: 881
		protected Color _controlLL;

		// Token: 0x04000372 RID: 882
		protected Color _controlLLight;

		// Token: 0x04000373 RID: 883
		protected Size _currentSize;

		// Token: 0x04000374 RID: 884
		protected VisualStyle _style;

		// Token: 0x04000375 RID: 885
		protected Point _screenPos;

		// Token: 0x04000376 RID: 886
		protected Point _lastMousePos;

		// Token: 0x04000377 RID: 887
		protected Point _currentPoint;

		// Token: 0x04000378 RID: 888
		protected Point _leftScreenPos;

		// Token: 0x04000379 RID: 889
		protected Point _aboveScreenPos;

		// Token: 0x0400037A RID: 890
		protected Direction _direction;

		// Token: 0x0400037B RID: 891
		protected PopupMenu _parentMenu;

		// Token: 0x0400037C RID: 892
		protected PopupMenu _childMenu;

		// Token: 0x0400037D RID: 893
		protected SolidBrush _controlLBrush;

		// Token: 0x0400037E RID: 894
		protected SolidBrush _controlEBrush;

		// Token: 0x0400037F RID: 895
		protected SolidBrush _controlLLBrush;

		// Token: 0x04000380 RID: 896
		protected Animate _animate;

		// Token: 0x04000381 RID: 897
		protected Animate _animateTrack;

		// Token: 0x04000382 RID: 898
		protected Animation _animateStyle;

		// Token: 0x04000383 RID: 899
		protected ArrayList _drawCommands;

		// Token: 0x04000384 RID: 900
		protected MenuControl _parentControl;

		// Token: 0x04000385 RID: 901
		protected MenuCommand _returnCommand;

		// Token: 0x04000386 RID: 902
		protected MenuCommandCollection _menuCommands;

		// Token: 0x0200008C RID: 140
		protected enum PI
		{
			// Token: 0x0400038A RID: 906
			BorderTop,
			// Token: 0x0400038B RID: 907
			BorderLeft,
			// Token: 0x0400038C RID: 908
			BorderBottom,
			// Token: 0x0400038D RID: 909
			BorderRight,
			// Token: 0x0400038E RID: 910
			ImageGapTop,
			// Token: 0x0400038F RID: 911
			ImageGapLeft,
			// Token: 0x04000390 RID: 912
			ImageGapBottom,
			// Token: 0x04000391 RID: 913
			ImageGapRight,
			// Token: 0x04000392 RID: 914
			TextGapLeft,
			// Token: 0x04000393 RID: 915
			TextGapRight,
			// Token: 0x04000394 RID: 916
			SubMenuGapLeft,
			// Token: 0x04000395 RID: 917
			SubMenuWidth,
			// Token: 0x04000396 RID: 918
			SubMenuGapRight,
			// Token: 0x04000397 RID: 919
			SeparatorHeight,
			// Token: 0x04000398 RID: 920
			SeparatorWidth,
			// Token: 0x04000399 RID: 921
			ShortcutGap,
			// Token: 0x0400039A RID: 922
			ShadowWidth,
			// Token: 0x0400039B RID: 923
			ShadowHeight,
			// Token: 0x0400039C RID: 924
			ExtraWidthGap,
			// Token: 0x0400039D RID: 925
			ExtraHeightGap,
			// Token: 0x0400039E RID: 926
			ExtraRightGap,
			// Token: 0x0400039F RID: 927
			ExtraReduce
		}

		// Token: 0x0200008D RID: 141
		protected enum ImageIndex
		{
			// Token: 0x040003A1 RID: 929
			Check,
			// Token: 0x040003A2 RID: 930
			Radio,
			// Token: 0x040003A3 RID: 931
			SubMenu,
			// Token: 0x040003A4 RID: 932
			CheckSelected,
			// Token: 0x040003A5 RID: 933
			RadioSelected,
			// Token: 0x040003A6 RID: 934
			SubMenuSelected,
			// Token: 0x040003A7 RID: 935
			Expansion,
			// Token: 0x040003A8 RID: 936
			ImageError
		}

		// Token: 0x0200008E RID: 142
		protected enum Shadow
		{
			// Token: 0x040003AA RID: 938
			Left,
			// Token: 0x040003AB RID: 939
			Right,
			// Token: 0x040003AC RID: 940
			All
		}
	}
}
