using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Janus.Windows.UI;
using Janus.Windows.UI.Internal;

namespace Janus.Windows.EditControls
{
	// Token: 0x02000177 RID: 375
	[DefaultProperty("Value")]
	[ToolboxItem(true)]
	[DefaultEvent("ValueChanged")]
	[LicenseProvider(typeof(UIBarsLicenseProvider))]
	[DefaultBindingProperty("Value")]
	public class UITrackBar : Control
	{
		// Token: 0x06001E89 RID: 7817 RVA: 0x000C0B9C File Offset: 0x000BED9C
		public UITrackBar()
		{
			this.c();
			this.a();
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
			base.SetStyle(ControlStyles.Selectable, true);
		}

		// Token: 0x06001E8A RID: 7818 RVA: 0x000C0C40 File Offset: 0x000BEE40
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06001E8B RID: 7819 RVA: 0x000C0C5F File Offset: 0x000BEE5F
		private void a()
		{
			this.a = new Container();
			this.a = new Timer();
			this.a.Tick += this.a;
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x000C0C8E File Offset: 0x000BEE8E
		internal UIBarsLicenseProvider.b b()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x06001E8D RID: 7821 RVA: 0x000C0CA8 File Offset: 0x000BEEA8
		private void c()
		{
			if (UITrackBar.d)
			{
				return;
			}
			if (LicenseManager.CurrentContext.UsageMode == LicenseUsageMode.Runtime)
			{
				lock (typeof(LicenseManager))
				{
					LicenseContext currentContext = LicenseManager.CurrentContext;
					try
					{
						LicenseManager.CurrentContext = new JNSBH();
						LicenseManager.LockContext(UITrackBar.a);
						this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UITrackBar), this);
						if (this.a != null)
						{
							UITrackBar.d = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(UITrackBar.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (UIBarsLicenseProvider.a)LicenseManager.Validate(typeof(UITrackBar), this);
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06001E8E RID: 7822 RVA: 0x000C0D70 File Offset: 0x000BEF70
		// (set) Token: 0x06001E8F RID: 7823 RVA: 0x000C0D78 File Offset: 0x000BEF78
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Browsable(false)]
		public new string Text
		{
			get
			{
				return base.Text;
			}
			set
			{
				base.Text = value;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06001E90 RID: 7824 RVA: 0x000C0D81 File Offset: 0x000BEF81
		// (set) Token: 0x06001E91 RID: 7825 RVA: 0x000C0D89 File Offset: 0x000BEF89
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Image BackgroundImage
		{
			get
			{
				return base.BackgroundImage;
			}
			set
			{
				base.BackgroundImage = value;
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06001E92 RID: 7826 RVA: 0x000C0D92 File Offset: 0x000BEF92
		// (set) Token: 0x06001E93 RID: 7827 RVA: 0x000C0D9A File Offset: 0x000BEF9A
		[DefaultValue(5)]
		[Description("The number of positions added to or subtracted from the Value property when the slider is moved a large distance.")]
		public int LargeChange
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001E94 RID: 7828 RVA: 0x000C0DA3 File Offset: 0x000BEFA3
		// (set) Token: 0x06001E95 RID: 7829 RVA: 0x000C0DAB File Offset: 0x000BEFAB
		[Description("The number of positions added to or subtracted from the Value property when the slider is moved a small distance.")]
		[DefaultValue(1)]
		public int SmallChange
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06001E96 RID: 7830 RVA: 0x000C0DB4 File Offset: 0x000BEFB4
		// (set) Token: 0x06001E97 RID: 7831 RVA: 0x000C0DBC File Offset: 0x000BEFBC
		[Description("Indicates whether the control should display focus rectangles.")]
		[DefaultValue(true)]
		public bool ShowFocusRectangle
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					this.e = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06001E98 RID: 7832 RVA: 0x000C0DD4 File Offset: 0x000BEFD4
		// (set) Token: 0x06001E99 RID: 7833 RVA: 0x000C0DDC File Offset: 0x000BEFDC
		[Bindable(BindableSupport.Yes)]
		[DefaultValue(0)]
		[Description("Represents the current position for the progress bar, in the range specified by the Minimum and Maximum properties.")]
		public int Value
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value < this.f)
				{
					value = this.f;
				}
				if (value > this.e)
				{
					value = this.e;
				}
				if (this.d != value)
				{
					this.d = value;
					if (this.f)
					{
						this.OnScroll(EventArgs.Empty);
					}
					this.OnValueChanged(EventArgs.Empty);
					this.f();
					base.Update();
				}
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001E9A RID: 7834 RVA: 0x000C0E45 File Offset: 0x000BF045
		// (set) Token: 0x06001E9B RID: 7835 RVA: 0x000C0E50 File Offset: 0x000BF050
		[DefaultValue(10)]
		[Description("Represents the maximum value of the range of the control.")]
		public int Maximum
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value)
				{
					if (value < this.f)
					{
						this.f = value;
					}
					this.e = value;
					if (this.Value > this.e)
					{
						this.Value = this.e;
					}
					this.f();
				}
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06001E9C RID: 7836 RVA: 0x000C0E9D File Offset: 0x000BF09D
		// (set) Token: 0x06001E9D RID: 7837 RVA: 0x000C0EA8 File Offset: 0x000BF0A8
		[Description("Represents the minimum value of the range of the control.")]
		[DefaultValue(0)]
		public int Minimum
		{
			get
			{
				return this.f;
			}
			set
			{
				if (this.f != value)
				{
					if (value > this.e)
					{
						this.e = value;
					}
					this.f = value;
					if (this.Value < this.f)
					{
						this.Value = this.f;
					}
					this.f();
				}
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06001E9E RID: 7838 RVA: 0x000C0EF5 File Offset: 0x000BF0F5
		// (set) Token: 0x06001E9F RID: 7839 RVA: 0x000C0EFD File Offset: 0x000BF0FD
		[Description("Specifies whether the control will be drawn using Windows XP Visual Styles.")]
		[DefaultValue(true)]
		public bool UseThemes
		{
			get
			{
				return this.g;
			}
			set
			{
				if (this.g != value)
				{
					this.g = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06001EA0 RID: 7840 RVA: 0x000C0F15 File Offset: 0x000BF115
		// (set) Token: 0x06001EA1 RID: 7841 RVA: 0x000C0F1D File Offset: 0x000BF11D
		[Description("Indicates how to display the tick marks on the track bar. ")]
		[DefaultValue(TickStyle.BottomRight)]
		public TickStyle TickStyle
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.f();
				}
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06001EA2 RID: 7842 RVA: 0x000C0F35 File Offset: 0x000BF135
		// (set) Token: 0x06001EA3 RID: 7843 RVA: 0x000C0F3D File Offset: 0x000BF13D
		[Description("The color of the scroll box")]
		public Color ThumbColor
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x000C0F5A File Offset: 0x000BF15A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeThumbColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06001EA5 RID: 7845 RVA: 0x000C0F6A File Offset: 0x000BF16A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetThumbColor()
		{
			this.ThumbColor = Color.Empty;
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06001EA6 RID: 7846 RVA: 0x000C0F77 File Offset: 0x000BF177
		// (set) Token: 0x06001EA7 RID: 7847 RVA: 0x000C0F7F File Offset: 0x000BF17F
		[Description("Indicates the horizontal or vertical orientation of the track bar.")]
		[DefaultValue(Orientation.Horizontal)]
		public Orientation Orientation
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					int height = base.Height;
					int width = base.Width;
					this.a = value;
					base.Size = new Size(base.Height, base.Width);
					this.f();
				}
			}
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x000C0FBC File Offset: 0x000BF1BC
		private bool d()
		{
			return this.h;
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x000C0FC4 File Offset: 0x000BF1C4
		private void a(bool A_1)
		{
			if (this.h != A_1)
			{
				this.h = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x000C0FDC File Offset: 0x000BF1DC
		private bool e()
		{
			return this.i;
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x000C0FE4 File Offset: 0x000BF1E4
		private void b(bool A_1)
		{
			if (this.i != A_1)
			{
				this.i = A_1;
				base.Invalidate();
			}
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x000C0FFC File Offset: 0x000BF1FC
		internal void f()
		{
			this.b = true;
			base.Invalidate();
		}

		// Token: 0x1400008F RID: 143
		// (add) Token: 0x06001EAD RID: 7853 RVA: 0x000C100B File Offset: 0x000BF20B
		// (remove) Token: 0x06001EAE RID: 7854 RVA: 0x000C101E File Offset: 0x000BF21E
		[Description("Event fired when the Value property has changed.")]
		public event EventHandler ValueChanged
		{
			add
			{
				base.Events.AddHandler(UITrackBar.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(UITrackBar.b, value);
			}
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x000C1034 File Offset: 0x000BF234
		protected virtual void OnValueChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[UITrackBar.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000090 RID: 144
		// (add) Token: 0x06001EB0 RID: 7856 RVA: 0x000C1062 File Offset: 0x000BF262
		// (remove) Token: 0x06001EB1 RID: 7857 RVA: 0x000C107B File Offset: 0x000BF27B
		[Description("Event fired when either a mouse or keyboard action moves the slider.")]
		public event EventHandler Scroll
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (EventHandler)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (EventHandler)Delegate.Remove(this.a, value);
			}
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x000C1094 File Offset: 0x000BF294
		protected virtual void OnScroll(EventArgs e)
		{
			if (this.a != null)
			{
				this.a(this, e);
			}
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x000C10AC File Offset: 0x000BF2AC
		private int a(int A_1)
		{
			Rectangle rectangle = this.a;
			rectangle.Inflate(-5, -5);
			int num = this.e - this.f;
			if (this.a == Orientation.Horizontal)
			{
				A_1 -= rectangle.X;
				return (int)Math.Round((double)((float)A_1 / (float)rectangle.Width * (float)num)) + this.f;
			}
			A_1 = rectangle.Bottom - A_1;
			return (int)Math.Round((double)((float)A_1 / (float)rectangle.Height * (float)num)) + this.f;
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x000C1134 File Offset: 0x000BF334
		private int b(int A_1)
		{
			float num = (float)A_1;
			Rectangle rectangle = this.a;
			rectangle.Inflate(-5, -5);
			if (this.e - this.f > 0)
			{
				num = (num - (float)this.f) / (float)(this.e - this.f) * 100f;
			}
			else
			{
				num = 0f;
			}
			if (this.a == Orientation.Horizontal)
			{
				num = (float)this.a.X + (float)rectangle.Width * num / 100f;
			}
			else
			{
				num = (float)rectangle.Bottom - (float)rectangle.Height * num / 100f - 5f;
			}
			return (int)Math.Round((double)num, 0);
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x000C11E0 File Offset: 0x000BF3E0
		private void g()
		{
			if (this.a == Orientation.Horizontal)
			{
				int num = 10;
				if (this.a == TickStyle.TopLeft || this.a == TickStyle.Both)
				{
					num += 10;
				}
				this.a = new Rectangle(base.ClientRectangle.Left + 8, num, base.ClientRectangle.Width - 16, 4);
				this.b = this.a;
				this.b.Offset(0, -8);
				this.b.Height = 21;
				this.b.Width = 11;
				this.b.X = this.b(this.Value);
				return;
			}
			int num2 = 10;
			if (this.a == TickStyle.TopLeft || this.a == TickStyle.Both)
			{
				num2 += 10;
			}
			this.a = new Rectangle(num2, base.ClientRectangle.Top + 8, 4, base.ClientRectangle.Height - 16);
			this.b = this.a;
			this.b.Offset(-8, 0);
			this.b.Height = 11;
			this.b.Width = 21;
			this.b.Y = this.b(this.Value);
		}

		// Token: 0x06001EB6 RID: 7862 RVA: 0x000C1321 File Offset: 0x000BF521
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			base.Invalidate();
		}

		// Token: 0x06001EB7 RID: 7863 RVA: 0x000C1330 File Offset: 0x000BF530
		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			JNSBD.a(this, false);
			base.Invalidate();
		}

		// Token: 0x06001EB8 RID: 7864 RVA: 0x000C1346 File Offset: 0x000BF546
		protected override void OnResize(EventArgs e)
		{
			base.OnResize(e);
			this.f();
		}

		// Token: 0x06001EB9 RID: 7865 RVA: 0x000C1358 File Offset: 0x000BF558
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.b)
			{
				this.g();
				this.b = false;
			}
			if (this.UseThemes && JNSG.a(false))
			{
				this.a = new JNSAX(global::a.a("ᒹᓛᓘᓐᓎᓜᓜᒫᓊᓛ"), VisualStyle.Standard, Office2007ColorScheme.Blue, Color.Empty);
			}
			Bitmap bitmap = new Bitmap(base.Width, base.Height);
			Graphics graphics = Graphics.FromImage(bitmap);
			if (this.a != null)
			{
				this.a.a(graphics, base.ClientRectangle, this.a, this.b, this.a, this.a, base.Enabled, this.d(), this.e(), this.Focused);
			}
			else
			{
				this.b(graphics);
				if (this.a == Orientation.Horizontal)
				{
					this.a(graphics, this.b);
				}
				else
				{
					this.b(graphics, this.b);
				}
			}
			if (base.ContainsFocus && this.ShowFocusRectangle)
			{
				Pen pen = new Pen(SystemColors.WindowFrame);
				pen.DashStyle = DashStyle.Dot;
				JNSBD.a(graphics, pen, base.ClientRectangle);
				pen.Dispose();
			}
			if (this.a == Orientation.Vertical)
			{
				this.a(graphics);
			}
			else
			{
				this.c(graphics);
			}
			if (this.RightToLeft == RightToLeft.Yes)
			{
				bitmap.RotateFlip(RotateFlipType.RotateNoneFlipX);
			}
			e.Graphics.DrawImage(bitmap, base.ClientRectangle);
			graphics.Dispose();
			bitmap.Dispose();
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			base.OnPaint(e);
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x000C14DC File Offset: 0x000BF6DC
		private void a(Graphics A_1, Rectangle A_2)
		{
			Brush brush = new SolidBrush(this.ThumbColor);
			if (this.a == TickStyle.Both)
			{
				A_2 = JNSBD.a(A_1, this.ThumbColor, A_2, Janus.Windows.UI.BorderStyle.Raised);
				A_1.FillRectangle(brush, A_2);
				return;
			}
			Pen pen = new Pen(ControlPaint.Light(this.ThumbColor, 0f));
			Pen pen2 = new Pen(ControlPaint.Dark(this.ThumbColor, 0f));
			Pen pen3 = new Pen(ControlPaint.DarkDark(this.ThumbColor));
			Pen pen4 = new Pen(ControlPaint.LightLight(this.ThumbColor));
			if (this.a == TickStyle.BottomRight || this.a == TickStyle.None)
			{
				GraphicsPath graphicsPath = new GraphicsPath();
				graphicsPath.AddLine(A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
				graphicsPath.AddLine(A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 6);
				graphicsPath.AddLine(A_2.Right - 1, A_2.Bottom - 6, A_2.Right - 6, A_2.Bottom - 1);
				graphicsPath.AddLine(A_2.Right - 6, A_2.Bottom - 1, A_2.Left, A_2.Bottom - 6);
				graphicsPath.AddLine(A_2.Left, A_2.Bottom - 6, A_2.Left, A_2.Top);
				A_1.FillPath(brush, graphicsPath);
				A_1.DrawLine(pen4, A_2.Left, A_2.Top, A_2.Right - 1, A_2.Top);
				A_1.DrawLine(pen4, A_2.Left, A_2.Top, A_2.Left, A_2.Bottom - 6);
				A_1.DrawLine(pen, A_2.Left + 1, A_2.Top + 1, A_2.Right - 2, A_2.Top + 1);
				A_1.DrawLine(pen, A_2.Left + 1, A_2.Top + 1, A_2.Left + 1, A_2.Bottom - 6);
				A_1.DrawLine(pen3, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 6);
				A_1.DrawLine(pen2, A_2.Right - 2, A_2.Top + 1, A_2.Right - 2, A_2.Bottom - 6);
				A_1.DrawLine(pen4, A_2.Left, A_2.Bottom - 6, A_2.Left + 5, A_2.Bottom - 1);
				A_1.DrawLine(pen, A_2.Left + 2, A_2.Bottom - 5, A_2.Left + 5, A_2.Bottom - 2);
				A_1.DrawLine(pen3, A_2.Right - 1, A_2.Bottom - 6, A_2.Right - 6, A_2.Bottom - 1);
				A_1.DrawLine(pen2, A_2.Right - 3, A_2.Bottom - 5, A_2.Right - 6, A_2.Bottom - 2);
			}
			else
			{
				GraphicsPath graphicsPath2 = new GraphicsPath();
				graphicsPath2.AddLine(A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top + 5);
				graphicsPath2.AddLine(A_2.Left, A_2.Top + 5, A_2.Left + 5, A_2.Top);
				graphicsPath2.AddLine(A_2.Left + 5, A_2.Top, A_2.Right - 1, A_2.Top + 5);
				graphicsPath2.AddLine(A_2.Right - 1, A_2.Top + 5, A_2.Right - 1, A_2.Bottom - 1);
				graphicsPath2.AddLine(A_2.Right - 1, A_2.Bottom - 1, A_2.Left, A_2.Bottom - 1);
				A_1.FillPath(brush, graphicsPath2);
				A_1.DrawLine(pen4, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top + 5);
				A_1.DrawLine(pen4, A_2.Left, A_2.Top + 5, A_2.Left + 5, A_2.Top);
				A_1.DrawLine(pen, A_2.Left + 1, A_2.Bottom - 1, A_2.Left + 1, A_2.Top + 5);
				A_1.DrawLine(pen, A_2.Left + 1, A_2.Top + 5, A_2.Left + 5, A_2.Top + 1);
				A_1.DrawLine(pen3, A_2.Left + 5, A_2.Top, A_2.Right - 1, A_2.Top + 5);
				A_1.DrawLine(pen3, A_2.Right - 1, A_2.Top + 5, A_2.Right - 1, A_2.Bottom - 1);
				A_1.DrawLine(pen3, A_2.Right - 1, A_2.Bottom - 1, A_2.Left, A_2.Bottom - 1);
				A_1.DrawLine(pen2, A_2.Left + 5, A_2.Top + 1, A_2.Right - 2, A_2.Top + 5);
				A_1.DrawLine(pen2, A_2.Right - 2, A_2.Top + 5, A_2.Right - 2, A_2.Bottom - 2);
				A_1.DrawLine(pen2, A_2.Right - 2, A_2.Bottom - 2, A_2.Left + 1, A_2.Bottom - 2);
			}
			brush.Dispose();
			pen.Dispose();
			pen2.Dispose();
			pen3.Dispose();
			pen4.Dispose();
		}

		// Token: 0x06001EBB RID: 7867 RVA: 0x000C1AA0 File Offset: 0x000BFCA0
		private void b(Graphics A_1, Rectangle A_2)
		{
			Brush brush = new SolidBrush(this.ThumbColor);
			if (this.a == TickStyle.Both)
			{
				A_2 = JNSBD.a(A_1, this.ThumbColor, A_2, Janus.Windows.UI.BorderStyle.Raised);
				A_1.FillRectangle(brush, A_2);
				return;
			}
			Pen pen = new Pen(ControlPaint.Light(this.ThumbColor, 0f));
			Pen pen2 = new Pen(ControlPaint.Dark(this.ThumbColor, 0f));
			Pen pen3 = new Pen(ControlPaint.DarkDark(this.ThumbColor));
			Pen pen4 = new Pen(ControlPaint.LightLight(this.ThumbColor));
			if (this.a == TickStyle.BottomRight || this.a == TickStyle.None)
			{
				GraphicsPath graphicsPath = new GraphicsPath();
				graphicsPath.AddLine(A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
				graphicsPath.AddLine(A_2.Left, A_2.Top, A_2.Right - 6, A_2.Top);
				graphicsPath.AddLine(A_2.Right - 6, A_2.Top, A_2.Right - 1, A_2.Top + 5);
				graphicsPath.AddLine(A_2.Right - 1, A_2.Top + 5, A_2.Right - 6, A_2.Bottom - 1);
				graphicsPath.AddLine(A_2.Right - 6, A_2.Bottom - 1, A_2.Left, A_2.Bottom - 1);
				A_1.FillPath(brush, graphicsPath);
				A_1.DrawLine(pen4, A_2.Left, A_2.Bottom - 1, A_2.Left, A_2.Top);
				A_1.DrawLine(pen4, A_2.Left, A_2.Top, A_2.Right - 6, A_2.Top);
				A_1.DrawLine(pen4, A_2.Right - 6, A_2.Top, A_2.Right - 1, A_2.Top + 5);
				A_1.DrawLine(pen, A_2.Left + 1, A_2.Bottom - 1, A_2.Left + 1, A_2.Top + 1);
				A_1.DrawLine(pen, A_2.Left + 1, A_2.Top + 1, A_2.Right - 6, A_2.Top + 1);
				A_1.DrawLine(pen, A_2.Right - 6, A_2.Top + 1, A_2.Right - 2, A_2.Top + 5);
				A_1.DrawLine(pen3, A_2.Right - 1, A_2.Top + 5, A_2.Right - 6, A_2.Bottom - 1);
				A_1.DrawLine(pen3, A_2.Right - 6, A_2.Bottom - 1, A_2.Left, A_2.Bottom - 1);
				A_1.DrawLine(pen2, A_2.Right - 2, A_2.Top + 5, A_2.Right - 6, A_2.Bottom - 2);
				A_1.DrawLine(pen2, A_2.Right - 6, A_2.Bottom - 2, A_2.Left + 1, A_2.Bottom - 2);
			}
			else
			{
				GraphicsPath graphicsPath2 = new GraphicsPath();
				graphicsPath2.AddLine(A_2.Left, A_2.Top + 5, A_2.Left + 5, A_2.Top);
				graphicsPath2.AddLine(A_2.Left + 5, A_2.Top, A_2.Right - 1, A_2.Top);
				graphicsPath2.AddLine(A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
				graphicsPath2.AddLine(A_2.Right - 1, A_2.Bottom - 1, A_2.Left + 5, A_2.Bottom - 1);
				graphicsPath2.AddLine(A_2.Left + 5, A_2.Bottom - 1, A_2.Left, A_2.Top + 5);
				A_1.FillPath(brush, graphicsPath2);
				A_1.DrawLine(pen4, A_2.Left, A_2.Top + 5, A_2.Left + 5, A_2.Top);
				A_1.DrawLine(pen4, A_2.Left + 5, A_2.Top, A_2.Right - 1, A_2.Top);
				A_1.DrawLine(pen, A_2.Left + 1, A_2.Top + 5, A_2.Left + 5, A_2.Top + 1);
				A_1.DrawLine(pen, A_2.Left + 5, A_2.Top + 1, A_2.Right - 1, A_2.Top + 1);
				A_1.DrawLine(pen3, A_2.Right - 1, A_2.Top, A_2.Right - 1, A_2.Bottom - 1);
				A_1.DrawLine(pen3, A_2.Right - 1, A_2.Bottom - 1, A_2.Left + 5, A_2.Bottom - 1);
				A_1.DrawLine(pen3, A_2.Left + 5, A_2.Bottom - 1, A_2.Left, A_2.Top + 5);
				A_1.DrawLine(pen2, A_2.Right - 2, A_2.Top + 1, A_2.Right - 2, A_2.Bottom - 2);
				A_1.DrawLine(pen2, A_2.Right - 2, A_2.Bottom - 2, A_2.Left + 5, A_2.Bottom - 2);
				A_1.DrawLine(pen2, A_2.Left + 5, A_2.Bottom - 2, A_2.Left + 1, A_2.Top + 5);
			}
			brush.Dispose();
			pen.Dispose();
			pen2.Dispose();
			pen3.Dispose();
			pen4.Dispose();
		}

		// Token: 0x06001EBC RID: 7868 RVA: 0x000C2064 File Offset: 0x000C0264
		private void a(Graphics A_1)
		{
			Rectangle rectangle = this.a;
			rectangle.Inflate(0, 0);
			float num = (float)(this.a.Y + 5);
			float num2 = (float)(this.a.Height - 10) / (float)(this.e - this.f);
			Pen pen;
			if (this.a != null)
			{
				pen = new Pen(SystemColors.ControlDark);
			}
			else
			{
				pen = new Pen(this.ForeColor);
			}
			if (this.a == TickStyle.Both || this.a == TickStyle.TopLeft)
			{
				float num3 = (float)(base.ClientRectangle.X + 6);
				for (int i = this.f; i < this.e + 1; i++)
				{
					float num4;
					if (i == this.f || i == this.e)
					{
						num4 = 3f;
					}
					else
					{
						num4 = 2f;
					}
					A_1.DrawLine(pen, num3, num, num3 + num4, num);
					num += num2;
				}
			}
			num = (float)(this.a.Y + 5);
			if (this.a == TickStyle.Both || this.a == TickStyle.BottomRight)
			{
				float num3 = (float)(this.a.Right + 10);
				for (int j = this.f; j < this.e + 1; j++)
				{
					float num4;
					if (j == this.f || j == this.e)
					{
						num4 = 3f;
					}
					else
					{
						num4 = 2f;
					}
					A_1.DrawLine(pen, num3, num, num3 + num4, num);
					num += num2;
				}
			}
			pen.Dispose();
		}

		// Token: 0x06001EBD RID: 7869 RVA: 0x000C21E4 File Offset: 0x000C03E4
		private void b(Graphics A_1)
		{
			Brush brush = new SolidBrush(this.BackColor);
			A_1.FillRectangle(brush, base.ClientRectangle);
			brush.Dispose();
			Color color = this.ThumbColor;
			if (color.IsEmpty)
			{
				color = this.BackColor;
			}
			brush = new SolidBrush(color);
			A_1.FillRectangle(brush, this.a);
			brush.Dispose();
			JNSBD.a(A_1, this.ThumbColor, this.a, Janus.Windows.UI.BorderStyle.Sunken);
		}

		// Token: 0x06001EBE RID: 7870 RVA: 0x000C2258 File Offset: 0x000C0458
		private void c(Graphics A_1)
		{
			Rectangle rectangle = this.a;
			rectangle.Inflate(-5, 0);
			float num = (float)(this.a.X + 5);
			float num2 = (float)(this.a.Width - 10) / (float)(this.e - this.f);
			Pen pen;
			if (this.a != null)
			{
				pen = new Pen(SystemColors.ControlDark);
			}
			else
			{
				pen = new Pen(this.ForeColor);
			}
			if (this.a == TickStyle.Both || this.a == TickStyle.TopLeft)
			{
				float num3 = (float)(base.ClientRectangle.Y + 6);
				for (int i = this.f; i < this.e + 1; i++)
				{
					float num4;
					if (i == this.f || i == this.e)
					{
						num4 = 3f;
					}
					else
					{
						num4 = 2f;
					}
					A_1.DrawLine(pen, num, num3, num, num3 + num4);
					num += num2;
				}
			}
			num = (float)(this.a.X + 5);
			if (this.a == TickStyle.Both || this.a == TickStyle.BottomRight)
			{
				float num3 = (float)(this.a.Bottom + 10);
				for (int j = this.f; j < this.e + 1; j++)
				{
					float num4;
					if (j == this.f || j == this.e)
					{
						num4 = 3f;
					}
					else
					{
						num4 = 2f;
					}
					A_1.DrawLine(pen, num, num3, num, num3 + num4);
					num += num2;
				}
			}
			pen.Dispose();
		}

		// Token: 0x06001EBF RID: 7871 RVA: 0x000C23D8 File Offset: 0x000C05D8
		private void a(int A_1, int A_2)
		{
			int value = this.Value;
			if (this.a == Orientation.Vertical)
			{
				value = this.a(A_2);
			}
			else
			{
				value = this.a(A_1);
			}
			this.f = true;
			this.Value = value;
			this.f = false;
		}

		// Token: 0x06001EC0 RID: 7872 RVA: 0x000C241C File Offset: 0x000C061C
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.a)
			{
				this.a(e.X, e.Y);
				return;
			}
			if (this.b.Contains(e.X, e.Y))
			{
				this.a(true);
				return;
			}
			this.a(false);
		}

		// Token: 0x06001EC1 RID: 7873 RVA: 0x000C2474 File Offset: 0x000C0674
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			JNSBD.a(this);
			if (this.b.Contains(e.X, e.Y))
			{
				this.b(true);
				this.a = this.Value;
				this.a = true;
				return;
			}
			this.b(false);
			Rectangle rectangle = this.a;
			rectangle.Inflate(3, 3);
			if (rectangle.Contains(e.X, e.Y))
			{
				if (this.a == Orientation.Horizontal)
				{
					if (e.X > this.b(this.Value))
					{
						this.c = true;
					}
					else
					{
						this.c = false;
					}
				}
				else if (e.Y < this.b(this.Value))
				{
					this.c = true;
				}
				else
				{
					this.c = false;
				}
				this.h();
				this.a.Interval = 500;
				this.a.Enabled = true;
			}
		}

		// Token: 0x06001EC2 RID: 7874 RVA: 0x000C2563 File Offset: 0x000C0763
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.a(false);
			if (this.a)
			{
				this.a = false;
			}
			this.a.Stop();
			this.a.Enabled = false;
		}

		// Token: 0x06001EC3 RID: 7875 RVA: 0x000C2599 File Offset: 0x000C0799
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			if (this.a)
			{
				this.a = false;
			}
			this.a.Stop();
			this.a.Enabled = false;
			this.b(false);
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x000C25D0 File Offset: 0x000C07D0
		protected override bool IsInputKey(Keys keyData)
		{
			switch (keyData)
			{
			case Keys.Prior:
			case Keys.Next:
			case Keys.Left:
			case Keys.Up:
			case Keys.Right:
			case Keys.Down:
				return true;
			}
			return base.IsInputKey(keyData);
		}

		// Token: 0x06001EC5 RID: 7877 RVA: 0x000C2614 File Offset: 0x000C0814
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			if (e.Handled)
			{
				return;
			}
			int num = this.Value;
			Keys keyData = e.KeyData;
			if (keyData != Keys.Escape)
			{
				switch (keyData)
				{
				case Keys.Prior:
					if (this.a == Orientation.Vertical)
					{
						num += this.LargeChange;
						if (num > this.Maximum)
						{
							num = this.Maximum;
						}
					}
					else
					{
						num -= this.LargeChange;
						if (num < this.Minimum)
						{
							num = this.Minimum;
						}
					}
					this.f = true;
					this.Value = num;
					this.f = false;
					e.Handled = true;
					break;
				case Keys.Next:
					if (this.a == Orientation.Vertical)
					{
						num -= this.LargeChange;
						if (num < this.Minimum)
						{
							num = this.Minimum;
						}
					}
					else
					{
						num += this.LargeChange;
						if (num > this.Maximum)
						{
							num = this.Maximum;
						}
					}
					this.f = true;
					this.Value = num;
					this.f = false;
					e.Handled = true;
					return;
				case Keys.End:
				case Keys.Home:
					break;
				case Keys.Left:
				case Keys.Up:
					if (this.a == Orientation.Vertical)
					{
						num += this.SmallChange;
						if (num > this.Maximum)
						{
							num = this.Maximum;
						}
					}
					else
					{
						num -= this.SmallChange;
						if (num < this.Minimum)
						{
							num = this.Minimum;
						}
					}
					this.f = true;
					this.Value = num;
					this.f = false;
					e.Handled = true;
					return;
				case Keys.Right:
				case Keys.Down:
					if (this.a == Orientation.Vertical)
					{
						num -= this.SmallChange;
						if (num < this.Minimum)
						{
							num = this.Minimum;
						}
					}
					else
					{
						num += this.SmallChange;
						if (num > this.Maximum)
						{
							num = this.Maximum;
						}
					}
					this.f = true;
					this.Value = num;
					this.f = false;
					e.Handled = true;
					return;
				default:
					return;
				}
			}
			else if (this.a)
			{
				this.Value = this.a;
				this.a = false;
				return;
			}
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x000C27F4 File Offset: 0x000C09F4
		private void a(object A_1, EventArgs A_2)
		{
			try
			{
				this.h();
				if (this.a.Interval != 30)
				{
					this.a.Interval = 30;
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001EC7 RID: 7879 RVA: 0x000C2838 File Offset: 0x000C0A38
		private void h()
		{
			int num = this.Value;
			Point point = base.PointToClient(Cursor.Position);
			if (this.c)
			{
				if (this.a == Orientation.Horizontal)
				{
					if (this.b(this.Value) >= point.X)
					{
						return;
					}
				}
				else if (this.b(this.Value) <= point.Y)
				{
					return;
				}
				num += this.LargeChange;
				if (num > this.Maximum)
				{
					num = this.Maximum;
				}
			}
			else
			{
				if (this.a == Orientation.Horizontal)
				{
					if (this.b(this.Value) <= point.X)
					{
						return;
					}
				}
				else if (this.b(this.Value) >= point.Y)
				{
					return;
				}
				num -= this.LargeChange;
				if (num < this.Minimum)
				{
					num = this.Minimum;
				}
			}
			this.f = true;
			this.Value = num;
			this.f = false;
		}

		// Token: 0x04000D59 RID: 3417
		private Container a;

		// Token: 0x04000D5A RID: 3418
		private Timer a;

		// Token: 0x04000D5B RID: 3419
		private bool a;

		// Token: 0x04000D5C RID: 3420
		private bool b = true;

		// Token: 0x04000D5D RID: 3421
		private bool c = true;

		// Token: 0x04000D5E RID: 3422
		private int a;

		// Token: 0x04000D5F RID: 3423
		private Rectangle a;

		// Token: 0x04000D60 RID: 3424
		private Rectangle b;

		// Token: 0x04000D61 RID: 3425
		private UIBarsLicenseProvider.a a;

		// Token: 0x04000D62 RID: 3426
		private static readonly object a = new object();

		// Token: 0x04000D63 RID: 3427
		private static bool d;

		// Token: 0x04000D64 RID: 3428
		private int b = 5;

		// Token: 0x04000D65 RID: 3429
		private int c = 1;

		// Token: 0x04000D66 RID: 3430
		private bool e = true;

		// Token: 0x04000D67 RID: 3431
		private int d;

		// Token: 0x04000D68 RID: 3432
		private bool f;

		// Token: 0x04000D69 RID: 3433
		private int e = 10;

		// Token: 0x04000D6A RID: 3434
		private int f;

		// Token: 0x04000D6B RID: 3435
		private bool g = true;

		// Token: 0x04000D6C RID: 3436
		private TickStyle a = TickStyle.BottomRight;

		// Token: 0x04000D6D RID: 3437
		private Color a = SystemColors.Control;

		// Token: 0x04000D6E RID: 3438
		private Orientation a;

		// Token: 0x04000D6F RID: 3439
		private bool h;

		// Token: 0x04000D70 RID: 3440
		private bool i;

		// Token: 0x04000D71 RID: 3441
		private static readonly object b = new object();

		// Token: 0x04000D72 RID: 3442
		private EventHandler a;

		// Token: 0x04000D73 RID: 3443
		private JNSAX a;
	}
}
