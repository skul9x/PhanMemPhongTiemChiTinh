using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Resources;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.CalendarCombo.Design;
using Janus.Windows.Common;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000012 RID: 18
	[ToolboxItem(false)]
	public class Calendar : Control, JNSC, ISupportVisualStyles
	{
		// Token: 0x06000173 RID: 371 RVA: 0x00009804 File Offset: 0x00007A04
		internal Calendar() : this(null)
		{
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00009810 File Offset: 0x00007A10
		internal Calendar(CalendarCombo calendarCombo)
		{
			this.a = calendarCombo;
			this.b();
			this.a();
			base.SetStyle(ControlStyles.Selectable, true);
			base.SetStyle(ControlStyles.Opaque, true);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00009994 File Offset: 0x00007B94
		protected override void Dispose(bool disposing)
		{
			if (this.a != null)
			{
				this.a.ColorSchemeChanged -= this.a;
				this.a = null;
			}
			VisualStyleManager.Office2007DefaultChanged -= this.b;
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000176 RID: 374 RVA: 0x000099F5 File Offset: 0x00007BF5
		Calendar JNSC.Calendar
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000177 RID: 375 RVA: 0x000099F8 File Offset: 0x00007BF8
		void JNSC.Invalidate()
		{
			base.Invalidate();
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00009A00 File Offset: 0x00007C00
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00009A08 File Offset: 0x00007C08
		string ISupportVisualStyles.ColorScheme
		{
			get
			{
				return this.ColorScheme;
			}
			set
			{
				this.ColorScheme = value;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00009A11 File Offset: 0x00007C11
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00009A19 File Offset: 0x00007C19
		VisualStyleManager ISupportVisualStyles.VisualStyleManager
		{
			get
			{
				return this.VisualStyleManager;
			}
			set
			{
				this.VisualStyleManager = value;
			}
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00009A24 File Offset: 0x00007C24
		private void a()
		{
			this.a = new Container();
			new ResourceManager(typeof(Calendar));
			this.a = new Timer(this.a);
			this.a.Interval = 200;
			this.a.Tick += this.a;
			this.BackColor = SystemColors.Window;
			this.ForeColor = SystemColors.WindowText;
			this.Text = global::a.a("ᒬᓊᓕᓎᓗᓍᓊᓛ");
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00009AAA File Offset: 0x00007CAA
		private void a(object A_1, EventArgs A_2)
		{
			this.FirstMonth = this.a.AddMonths(this.g);
			this.a.Interval = 200;
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00009AD4 File Offset: 0x00007CD4
		private void b()
		{
			VisualStyleManager.Office2007DefaultChanged += this.b;
			this.a = new JNSO(this, 0);
			this.b = new JNSO(this, 0);
			this.c = new JNSU();
			this.s();
			this.a = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
			if (this.c == null)
			{
				this.c = new Font(base.Font, FontStyle.Bold);
			}
			this.d = new CalendarFormatStyle(this, PredefinedStyle.Header);
			this.c = new CalendarFormatStyle(this, PredefinedStyle.None);
			this.a = new CalendarFormatStyle(this, PredefinedStyle.Selected);
			this.a = new CalendarBackgroundStyle(this);
			this.b = new CalendarFormatStyle(this, PredefinedStyle.Trailing);
			this.e = new CalendarFormatStyle(this, PredefinedStyle.None);
			this.a(true);
			this.a = Office2007ColorScheme.Default;
			this.a = new JNSP(!this.n());
			this.a.a = this;
			this.a.Visible = false;
			this.a.Location = new Point(7, 34);
			this.a.TabIndex = 0;
			this.a.Size = new Size(0, 0);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00009C15 File Offset: 0x00007E15
		private void b(object A_1, EventArgs A_2)
		{
			this.a = null;
			base.Invalidate();
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000180 RID: 384 RVA: 0x00009C24 File Offset: 0x00007E24
		// (set) Token: 0x06000181 RID: 385 RVA: 0x00009C84 File Offset: 0x00007E84
		[Localizable(true)]
		[Description("The font of the text displayed in the header by the Calendar.")]
		public Font HeaderFont
		{
			get
			{
				if (this.a == null)
				{
					UIPermission uipermission = new UIPermission(UIPermissionWindow.AllWindows);
					uipermission.Assert();
					try
					{
						if (base.Parent != null)
						{
							return base.Parent.Font;
						}
						return this.Font;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
				}
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.q();
					this.ComputeDroppedControlSize(this.e, this.f);
					this.c(true);
					this.d(true);
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00009CC2 File Offset: 0x00007EC2
		protected override void OnParentFontChanged(EventArgs e)
		{
			base.OnParentFontChanged(e);
			if (this.a == null)
			{
				this.q();
				this.ComputeDroppedControlSize(this.e, this.f);
				this.c(true);
				this.d(true);
				base.Invalidate();
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00009CFF File Offset: 0x00007EFF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHeaderFont()
		{
			return this.a != null;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00009D0D File Offset: 0x00007F0D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHeaderFont()
		{
			this.HeaderFont = null;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00009D16 File Offset: 0x00007F16
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.a(null);
			this.a(null);
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00009D2D File Offset: 0x00007F2D
		// (set) Token: 0x06000187 RID: 391 RVA: 0x00009D5C File Offset: 0x00007F5C
		[Description("The color that blends with the BackColor and BackColorGradient properties of the CalendarFormatStyle and CalendarBackgroundStyle when its Blend property is not zero.")]
		public Color BlendColor
		{
			get
			{
				if (!this.a.IsEmpty)
				{
					return this.a;
				}
				if (this.e() != null)
				{
					return this.e().WindowColor;
				}
				return SystemColors.Window;
			}
			set
			{
				if (!this.a.Equals(value))
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x00009D84 File Offset: 0x00007F84
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBlendColor()
		{
			this.BlendColor = Color.Empty;
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00009D91 File Offset: 0x00007F91
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBlendColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00009DA1 File Offset: 0x00007FA1
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00009DAC File Offset: 0x00007FAC
		[DefaultValue(0f)]
		[Description("Indicates the default percentage of the BlendColor to use.")]
		public float DefaultBlend
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value < 0f || value > 1f)
					{
						throw new ArgumentOutOfRangeException(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒿᓊᓕᓞᓎ"), global::a.a("ᒽᓑᓎᒉᓟᓊᓕᓞᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓋᓎᓝᓠᓎᓎᓗᒉᒙᒉᓊᓗᓍᒉᒚ"));
					}
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00009DFC File Offset: 0x00007FFC
		protected override void OnMouseUp(MouseEventArgs e)
		{
			base.OnMouseUp(e);
			this.a.Enabled = false;
			this.a.Interval = 200;
			if (this.d == this.a)
			{
				if (this.a.a.Contains(e.X, e.Y))
				{
					this.F();
				}
				else
				{
					JNSN.a(this, true);
				}
				this.b(null);
				return;
			}
			if (this.d == this.b)
			{
				if (this.b.a.Contains(e.X, e.Y))
				{
					this.G();
				}
				this.b(null);
				return;
			}
			this.a.Enabled = false;
			this.a.Interval = 200;
			if (base.ClientRectangle.Contains(e.X, e.Y))
			{
				JNSR jnsr = this.a(e.X, e.Y, false);
				if (jnsr != null)
				{
					this.e(jnsr.a());
					this.f(false);
				}
			}
			if (this.Visible && this.h)
			{
				this.b = new Timer();
				this.b.Interval = 20;
				this.b.Tick += this.c;
				this.b.Enabled = true;
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00009F58 File Offset: 0x00008158
		private void c(object A_1, EventArgs A_2)
		{
			if (this.Visible)
			{
				JNSN.a(this, true);
			}
			if (this.b != null)
			{
				this.b.Tick -= this.c;
				this.b.Dispose();
				this.b = null;
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00009FA8 File Offset: 0x000081A8
		protected override void WndProc(ref Message msg)
		{
			if (msg.Msg == 533)
			{
				base.WndProc(ref msg);
				if (this.a && msg.LParam == IntPtr.Zero && this.Visible)
				{
					JNSN.a(this, true);
					this.a = false;
					return;
				}
			}
			else
			{
				if (msg.Msg == 31)
				{
					this.f(true);
					base.WndProc(ref msg);
					return;
				}
				base.WndProc(ref msg);
			}
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000A01C File Offset: 0x0000821C
		private DateTime a(DateTime A_1)
		{
			int num = (int)this.a(this.FirstDayOfWeek);
			int dayOfWeek = (int)A_1.DayOfWeek;
			int num2;
			if (dayOfWeek > num)
			{
				num2 = dayOfWeek - num;
			}
			else if (dayOfWeek == num)
			{
				num2 = 0;
			}
			else
			{
				num2 = 7 - (num - dayOfWeek);
			}
			return A_1.AddDays((double)(-(double)num2));
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000A064 File Offset: 0x00008264
		private DateTime b(DateTime A_1)
		{
			int num = (int)this.a(this.FirstDayOfWeek);
			int dayOfWeek = (int)A_1.DayOfWeek;
			int num2;
			if (dayOfWeek > num)
			{
				num2 = 6 - (dayOfWeek - num);
			}
			else if (dayOfWeek == num)
			{
				num2 = 6;
			}
			else
			{
				num2 = num - dayOfWeek - 1;
			}
			return A_1.AddDays((double)num2);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000A0AC File Offset: 0x000082AC
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			if (this.d == null)
			{
				if (e.Button == MouseButtons.None)
				{
					this.a(this.a(e.X, e.Y));
				}
				JNSU jnsu;
				try
				{
					this.b(e.X, e.Y);
					jnsu = this.b(e.X, e.Y, false);
				}
				catch
				{
					return;
				}
				if (jnsu != null)
				{
					if (jnsu != this.a)
					{
						this.a(jnsu);
						return;
					}
				}
				else
				{
					this.a(null);
					if (e.Button == MouseButtons.Left)
					{
						JNSR jnsr = this.a(e.X, e.Y, false);
						if (jnsr != null)
						{
							this.e(jnsr.a());
						}
					}
				}
				return;
			}
			if (this.a(e.X, e.Y) != this.d)
			{
				this.d.a(false);
				return;
			}
			this.d.a(true);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000A1A4 File Offset: 0x000083A4
		protected override void OnMouseDown(MouseEventArgs e)
		{
			try
			{
				base.OnMouseDown(e);
				if (this.h && !base.ClientRectangle.Contains(e.X, e.Y))
				{
					JNSN.a(this, false);
					this.f(true);
				}
				else
				{
					for (int i = 0; i < 2; i++)
					{
						if (this.a[i].Contains(e.X, e.Y))
						{
							int num = this.h;
							if (i == 0)
							{
								this.g = -this.h;
							}
							else
							{
								this.g = this.h;
							}
							this.FirstMonth = this.a.AddMonths(this.g);
							this.a.Interval = SystemInformation.DoubleClickTime;
							this.a.Enabled = true;
							return;
						}
					}
					JNSU jnsu = this.b(e.X, e.Y, true);
					if (jnsu != null)
					{
						this.b(jnsu);
						base.Update();
						this.i = jnsu.a();
						Rectangle rectangle = jnsu.a();
						rectangle.Width -= this.a.Width / 2;
						rectangle.Inflate(-12, -1);
						Point point = rectangle.Location;
						point = base.PointToScreen(point);
						this.a.BackColor = this.y();
						this.a.ForeColor = this.z();
						this.a.Font = this.Font;
						this.a.a(new DateTime(jnsu.c(), jnsu.b(), 1));
						this.a.a = this.a;
						if (this.VisualStyle == VisualStyle.Office2007)
						{
							this.a.a = this.d().b;
						}
						else if (this.c())
						{
							if (this.o())
							{
								this.a = new JNSL(this.VisualStyle);
								this.a.a = this.a.f;
								this.a.a();
								this.a = null;
							}
							else if (this.e() != null)
							{
								this.a.a = this.e().ControlDarkColor;
							}
							else
							{
								this.a.a = SystemColors.ControlDark;
							}
						}
						else
						{
							this.a.a = this.a.BackColor;
						}
						this.a.a(point, rectangle.Size, (DateTime)this.a.b());
					}
					else
					{
						JNSR jnsr = this.a(e.X, e.Y, true);
						if (jnsr != null && jnsr.b())
						{
							this.b = false;
							this.e(jnsr.a());
							this.b = true;
						}
						this.b(this.a(e.X, e.Y));
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000A4A8 File Offset: 0x000086A8
		private JNSO a(int A_1, int A_2)
		{
			if (this.a.a(A_1, A_2))
			{
				return this.a;
			}
			if (this.b.a(A_1, A_2))
			{
				return this.b;
			}
			return null;
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000A4D8 File Offset: 0x000086D8
		internal JNSR a(int A_1, int A_2, bool A_3)
		{
			JNSR result;
			try
			{
				int num = A_2 / this.c.a().Height;
				int num2 = A_1 / this.c.a().Width;
				if (num > this.f - 1 || num2 > this.e - 1)
				{
					result = null;
				}
				else
				{
					JNSU jnsu = this.a[num, num2];
					result = jnsu.a(A_1, A_2, A_3);
				}
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000195 RID: 405 RVA: 0x0000A560 File Offset: 0x00008760
		// (set) Token: 0x06000196 RID: 406 RVA: 0x0000A568 File Offset: 0x00008768
		[Description("Determines the appearance of the headers in the Calendar")]
		[DefaultValue(ButtonAppearance.Light3D)]
		public ButtonAppearance HeaderAppearance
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

		// Token: 0x06000197 RID: 407 RVA: 0x0000A580 File Offset: 0x00008780
		internal void a(Graphics A_1)
		{
			Rectangle a_ = base.ClientRectangle;
			if (this.e && this.a != BorderStyle.None)
			{
				if (this.VisualStyle == VisualStyle.Office2007)
				{
					using (Pen pen = new Pen(this.d().b))
					{
						JNSN.a(A_1, pen, a_);
						return;
					}
				}
				if (this.a == null)
				{
					this.a = new JNSL(this.VisualStyle);
				}
				if (this.c())
				{
					Pen pen2 = new Pen(this.a.f);
					a_ = JNSN.a(A_1, pen2, a_);
					pen2.Dispose();
					return;
				}
				a_ = JNSN.a(A_1, this.a.a(), a_);
				JNSN.a(A_1, SystemPens.ControlLightLight, a_);
				return;
			}
			else
			{
				ControlStyle controlStyle = new ControlStyle(null);
				controlStyle.ControlColor = this.y();
				JNSN.a(A_1, controlStyle, a_, this.p());
				controlStyle.a();
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000A67C File Offset: 0x0000887C
		internal bool c()
		{
			return this.VisualStyle == VisualStyle.Office2003 || this.VisualStyle == VisualStyle.VS2005 || this.VisualStyle == VisualStyle.Office2007;
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000199 RID: 409 RVA: 0x0000A69C File Offset: 0x0000889C
		// (set) Token: 0x0600019A RID: 410 RVA: 0x0000A704 File Offset: 0x00008904
		[Description("Specifies the the appearance for the control.")]
		public VisualStyle VisualStyle
		{
			get
			{
				if (this.e() != null)
				{
					if (this.e().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
					{
						return VisualStyle.Standard;
					}
					if (this.e().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
					{
						return VisualStyle.VS2005;
					}
					if (this.e().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
					{
						return VisualStyle.Office2007;
					}
					return VisualStyle.Office2003;
				}
				else
				{
					if (this.a == VisualStyle.Default && this.a != null)
					{
						return this.a.VisualStyle;
					}
					return this.a;
				}
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.a = null;
					this.i();
					this.h();
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x0600019B RID: 411 RVA: 0x0000A751 File Offset: 0x00008951
		// (set) Token: 0x0600019C RID: 412 RVA: 0x0000A790 File Offset: 0x00008990
		[Localizable(false)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		public Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				if (this.a != null)
				{
					return JNSN.a(this.a.Office2007ColorScheme);
				}
				if (this.a == Office2007ColorScheme.Default && this.a != null)
				{
					return this.a.Office2007ColorScheme;
				}
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Office2007ColorScheme), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.a = null;
					this.i();
					this.h();
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600019D RID: 413 RVA: 0x0000A7DD File Offset: 0x000089DD
		// (set) Token: 0x0600019E RID: 414 RVA: 0x0000A7F9 File Offset: 0x000089F9
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.e() != null)
				{
					return this.e().Office2007CustomColor;
				}
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.a = null;
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000A81D File Offset: 0x00008A1D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000A82D File Offset: 0x00008A2D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000A83A File Offset: 0x00008A3A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007ColorScheme()
		{
			return this.a != Office2007ColorScheme.Default;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000A848 File Offset: 0x00008A48
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007ColorScheme()
		{
			this.Office2007ColorScheme = Office2007ColorScheme.Default;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x0000A851 File Offset: 0x00008A51
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != VisualStyle.Default;
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x0000A85F File Offset: 0x00008A5F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = VisualStyle.Default;
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000A868 File Offset: 0x00008A68
		internal JNSM d()
		{
			if (this.a == null)
			{
				this.a = new JNSM(JNSN.a(this.Office2007ColorScheme), this.Office2007CustomColor);
			}
			return this.a;
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x0000A894 File Offset: 0x00008A94
		internal void a(JNSM A_1)
		{
			this.a = A_1;
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x0000A89D File Offset: 0x00008A9D
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x0000A8A8 File Offset: 0x00008AA8
		[Category("Appearance")]
		[Description("Represents the VisualStyleManager that defines the appearance of the control.")]
		[DefaultValue(null)]
		public VisualStyleManager VisualStyleManager
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null)
					{
						this.a.ColorSchemeChanged -= this.a;
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.ColorSchemeChanged += this.a;
					}
					this.f();
				}
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x0000A909 File Offset: 0x00008B09
		// (set) Token: 0x060001AA RID: 426 RVA: 0x0000A911 File Offset: 0x00008B11
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
		[Category("Appearance")]
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(ColorSchemeConverter))]
		[DefaultValue(null)]
		public string ColorScheme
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

		// Token: 0x060001AB RID: 427 RVA: 0x0000A92E File Offset: 0x00008B2E
		internal JanusColorScheme e()
		{
			if (this.a == null && this.a != null)
			{
				return this.a.Q();
			}
			return this.a;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x0000A952 File Offset: 0x00008B52
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000A95B File Offset: 0x00008B5B
		internal void f()
		{
			this.a(this.g());
			this.i();
			this.h();
		}

		// Token: 0x060001AE RID: 430 RVA: 0x0000A975 File Offset: 0x00008B75
		internal JanusColorScheme g()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.a];
			}
			return null;
		}

		// Token: 0x060001AF RID: 431 RVA: 0x0000A997 File Offset: 0x00008B97
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			this.a = null;
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.g())
			{
				this.f();
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x0000A9BC File Offset: 0x00008BBC
		internal void h()
		{
			Size size = this.a;
			this.t();
			base.ClientRectangle.Inflate(new Size(this.a.Width - size.Width, this.a.Height - size.Height));
			this.ComputeDroppedControlSize(this.e, this.f);
			this.q();
			this.c(true);
			this.d(true);
			base.Invalidate();
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000AA3C File Offset: 0x00008C3C
		internal void i()
		{
			Office2007ControlRenderer a_ = null;
			if (this.VisualStyle == VisualStyle.Office2007)
			{
				a_ = Office2007SchemeInformation.GetControlRenderer(JNSN.a(this.Office2007ColorScheme), this.Office2007CustomColor);
			}
			this.HeaderFormatStyle.a(this.VisualStyle, this.e(), a_);
			this.SelectedFormatStyle.a(this.VisualStyle, this.e(), a_);
			this.TrailingFormatStyle.a(this.VisualStyle, this.e(), a_);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x0000AAB4 File Offset: 0x00008CB4
		private void a(JNSU A_1)
		{
			if (this.e || this.a == ButtonAppearance.PopUp)
			{
				if (this.a != null)
				{
					this.a.a(false);
					base.Invalidate(this.a.a());
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.a(true);
					base.Invalidate(this.a.a());
				}
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x0000AB24 File Offset: 0x00008D24
		private void b(JNSU A_1)
		{
			if (this.e)
			{
				if (this.b != null)
				{
					this.b.b(false);
					base.Invalidate(this.b.a());
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.b.b(true);
					base.Invalidate(this.b.a());
				}
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x0000AB8C File Offset: 0x00008D8C
		private void a(Graphics A_1, string A_2, Rectangle A_3)
		{
			if (A_2.Length > 0)
			{
				JNSQ jnsq = new JNSQ(!this.n());
				jnsq.a(StringAlignment.Center);
				jnsq.a(this.RightToLeft);
				jnsq.a(A_1, A_2, A_3, this.HeaderFont, this.A().ControlTextColor);
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x0000ABE0 File Offset: 0x00008DE0
		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			if (this.VisualStyle == VisualStyle.Office2007 || (this.l() && JNSL.a(this.c())))
			{
				this.b(true);
			}
			else
			{
				this.b(false);
			}
			this.c(false);
			this.a = new SolidBrush(this.y());
			graphics.FillRectangle(this.a, base.ClientRectangle);
			CalendarBackgroundStyle calendarBackgroundStyle = CalendarBackgroundStyle.a(this.a);
			CalendarFormatStyle calendarFormatStyle = CalendarFormatStyle.a(this.d);
			graphics.FillRectangle(calendarBackgroundStyle.a(base.ClientRectangle, 255), e.ClipRectangle);
			if (this.e == 0 || this.f == 0)
			{
				return;
			}
			for (int i = 0; i < this.f; i++)
			{
				JNSU jnsu = this.a[i, 0];
				int left = jnsu.a().Left;
				jnsu = this.a[i, this.e - 1];
				Rectangle a_ = new Rectangle(left, jnsu.a().Top, jnsu.a().Right - left, jnsu.a().Height);
				if (!this.e)
				{
					this.a(graphics, a_, jnsu, calendarFormatStyle);
					if (i == 0)
					{
						this.a(graphics, -1, this.a[0], calendarFormatStyle);
						this.a(graphics, 1, this.a[1], calendarFormatStyle);
					}
				}
				else if (this.a == null)
				{
					this.a = new JNSL(this.VisualStyle);
				}
				for (int j = 0; j < this.e; j++)
				{
					jnsu = this.a[i, j];
					Rectangle rectangle = new Rectangle(jnsu.b().Left, jnsu.a().Bottom, jnsu.a().Width, jnsu.a().Height);
					graphics.FillRectangle(this.a(jnsu, rectangle, calendarBackgroundStyle), rectangle);
					if (this.c())
					{
						if (this.e)
						{
							Rectangle rect = jnsu.a();
							if (this.e > 1)
							{
								rect.Width--;
								if (j > 0)
								{
									rect.X++;
								}
							}
							Brush brush;
							if (this.VisualStyle != VisualStyle.Office2007)
							{
								brush = new SolidBrush(this.a.o);
							}
							else
							{
								brush = new SolidBrush(this.d().i);
							}
							graphics.FillRectangle(brush, rect);
							brush.Dispose();
						}
						else
						{
							Rectangle rectangle2 = jnsu.a();
							rectangle2.Height++;
							Brush brush2 = this.HeaderFormatStyle.a(rectangle2);
							rectangle2.Height--;
							if (this.e > 1)
							{
								rectangle2.Width--;
								if (j > 0)
								{
									rectangle2.X++;
								}
							}
							graphics.FillRectangle(brush2, rectangle2);
							this.HeaderFormatStyle.c();
						}
					}
					else if (this.e)
					{
						this.a.a(graphics, jnsu.a(), jnsu.a(), jnsu.b());
					}
					else
					{
						this.a(graphics, jnsu.a(), jnsu, calendarFormatStyle);
					}
					if (i == 0)
					{
						this.a(graphics, -1, this.a[0], calendarFormatStyle);
						this.a(graphics, 1, this.a[1], calendarFormatStyle);
					}
					this.a(graphics, jnsu, jnsu.a(), calendarFormatStyle);
					this.a(graphics, jnsu);
				}
			}
			if (!this.a.a.IsEmpty)
			{
				if (this.VisualStyle == VisualStyle.Office2007 || (this.l() && JNSL.a(this.c())))
				{
					if (this.c())
					{
						if (this.VisualStyle == VisualStyle.Office2007)
						{
							this.d().a(graphics, this.a.a, this.a.b(), this.a.a(), base.Enabled, false, true, false);
						}
						else
						{
							this.a.a(graphics, this.a.a, this.a.a, this.a.b(), this.a.a(), base.Enabled, false, true, false);
						}
						this.a(graphics, this.D(), this.a.a);
					}
					else
					{
						JNSJ.a(graphics, this.a.a, this.HeaderFont, this.b, this.a.b(), this.a.a());
					}
				}
				else
				{
					this.a.a(graphics, this.b, this.HeaderFont, this.A(), this.RightToLeft, !this.n());
				}
			}
			if (!this.b.a.IsEmpty)
			{
				if (this.VisualStyle == VisualStyle.Office2007 || (this.l() && JNSL.a(this.c())))
				{
					if (this.c())
					{
						if (this.VisualStyle == VisualStyle.Office2007)
						{
							this.d().a(graphics, this.b.a, this.b.b(), this.b.a(), base.Enabled, false, true, false);
						}
						else
						{
							this.a.a(graphics, this.b.a, this.b.a, this.b.b(), this.b.a(), base.Enabled, false, true, false);
						}
						this.a(graphics, this.E(), this.b.a);
					}
					else
					{
						JNSJ.a(graphics, this.b.a, this.HeaderFont, this.E(), this.b.b(), this.b.a());
					}
				}
				else
				{
					this.b.a(graphics, this.c, this.HeaderFont, this.A(), this.RightToLeft, !this.n());
				}
			}
			this.a(e.Graphics);
			this.j();
			calendarBackgroundStyle.b();
			calendarFormatStyle.c();
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x0000B262 File Offset: 0x00009462
		private Brush a(JNSU A_1, Rectangle A_2, CalendarBackgroundStyle A_3)
		{
			A_2.Inflate(1, 0);
			return A_3.a(A_2, 255);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x0000B279 File Offset: 0x00009479
		private void j()
		{
			if (this.a != null)
			{
				this.a.a();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000B2B0 File Offset: 0x000094B0
		private JNSU b(int A_1, int A_2, bool A_3)
		{
			for (int i = 0; i < this.f; i++)
			{
				for (int j = 0; j < this.e; j++)
				{
					JNSU jnsu = this.a[i, j];
					Rectangle rectangle = jnsu.a();
					if (A_3)
					{
						rectangle.Inflate(-12, -1);
					}
					if (rectangle.Contains(A_1, A_2))
					{
						return jnsu;
					}
				}
			}
			return null;
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000B310 File Offset: 0x00009510
		private JNSU b(int A_1, int A_2)
		{
			JNSU result;
			try
			{
				for (int i = 0; i < this.f; i++)
				{
					for (int j = 0; j < this.e; j++)
					{
						JNSU jnsu = this.a[i, j];
						if (jnsu.b().Contains(A_1, A_2))
						{
							return jnsu;
						}
					}
				}
				result = null;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060001BA RID: 442 RVA: 0x0000B384 File Offset: 0x00009584
		private Font k()
		{
			if (this.b == null)
			{
				this.b = new Font(this.Font.FontFamily, this.Font.SizeInPoints - 2f);
			}
			return this.b;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001BB RID: 443 RVA: 0x0000B3BB File Offset: 0x000095BB
		// (set) Token: 0x060001BC RID: 444 RVA: 0x0000B3C3 File Offset: 0x000095C3
		[DefaultValue(CalendarWeekRule.FirstDay)]
		[Description("Specifies which rule is used to determine the first calendar week of the year.")]
		[Localizable(true)]
		public CalendarWeekRule WeekRule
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

		// Token: 0x060001BD RID: 445 RVA: 0x0000B3DB File Offset: 0x000095DB
		private Brush a(JNSR A_1, CalendarFormatStyle A_2, CalendarFormatStyle A_3, CalendarFormatStyle A_4, bool A_5)
		{
			if (A_5)
			{
				return A_3.a(A_1.a());
			}
			if (A_1.a())
			{
				return A_4.a(A_1.a());
			}
			return A_2.a(A_1.a());
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000B410 File Offset: 0x00009610
		private Font b(JNSR A_1, CalendarFormatStyle A_2, CalendarFormatStyle A_3, CalendarFormatStyle A_4, bool A_5)
		{
			Font result;
			if (A_5)
			{
				result = A_3.a(base.Font);
			}
			else if (A_1.a())
			{
				result = A_4.a(base.Font);
			}
			else
			{
				result = A_2.a(base.Font);
			}
			return result;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000B458 File Offset: 0x00009658
		private Brush c(JNSR A_1, CalendarFormatStyle A_2, CalendarFormatStyle A_3, CalendarFormatStyle A_4, bool A_5)
		{
			if (!A_1.b())
			{
				if (this.e() != null)
				{
					return new SolidBrush(this.e().GrayTextColor);
				}
				return new SolidBrush(SystemColors.GrayText);
			}
			else
			{
				if (A_5)
				{
					return A_3.b(this.z());
				}
				if (A_1.a())
				{
					return A_4.b(this.z());
				}
				return A_2.b(this.z());
			}
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000B4C4 File Offset: 0x000096C4
		private void a(Graphics A_1, JNSU A_2)
		{
			DayOfWeek firstDayOfWeek = this.a(this.FirstDayOfWeek);
			JNSQ jnsq = new JNSQ(!this.n());
			jnsq.b(StringAlignment.Center);
			jnsq.b(true);
			CalendarFormatStyle calendarFormatStyle = CalendarFormatStyle.a(this.c);
			CalendarFormatStyle calendarFormatStyle2 = calendarFormatStyle.a(this.a);
			CalendarFormatStyle calendarFormatStyle3 = calendarFormatStyle.a(this.b);
			CalendarFormatStyle calendarFormatStyle4 = calendarFormatStyle.a(this.e);
			if (this.VisualStyle == VisualStyle.Office2007)
			{
				this.a = new Pen(this.d().m);
			}
			else if (this.c())
			{
				this.a = new Pen(SystemColors.ControlDark);
			}
			else
			{
				this.a = new Pen(ControlPaint.Dark(this.d.BackColor, 0f));
			}
			DateTimeFormatInfo dateTimeFormat = Application.CurrentCulture.DateTimeFormat;
			Color a_ = calendarFormatStyle4.ForeColor;
			if (a_.IsEmpty)
			{
				a_ = this.z();
			}
			Font a_2 = calendarFormatStyle4.a(base.Font);
			int y = 0;
			jnsq.a(StringAlignment.Center);
			for (int i = 0; i < 7; i++)
			{
				JNSR jnsr = A_2.a(i);
				Rectangle rectangle = jnsr.a();
				rectangle.Height--;
				A_1.DrawLine(this.a, rectangle.Left, rectangle.Bottom, rectangle.Right, rectangle.Bottom);
				A_1.FillRectangle(calendarFormatStyle4.a(rectangle), rectangle);
				rectangle.X += 2;
				jnsq.a(A_1, this.a[i], rectangle, a_2, a_);
			}
			jnsq.a(StringAlignment.Far);
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < 7; j++)
				{
					JNSR jnsr = A_2.a(i, j);
					bool flag = jnsr.a() == this.b && !this.i && jnsr.c();
					Brush brush;
					Brush a_3;
					if (flag && this.VisualStyle == VisualStyle.Office2007)
					{
						brush = new SolidBrush(this.d().j);
						a_3 = this.c(jnsr, calendarFormatStyle, calendarFormatStyle2, calendarFormatStyle3, false);
					}
					else if (flag && this.c() && this.a != null)
					{
						brush = new SolidBrush(this.a.e);
						a_3 = this.c(jnsr, calendarFormatStyle, calendarFormatStyle2, calendarFormatStyle3, false);
					}
					else
					{
						brush = this.a(jnsr, calendarFormatStyle, calendarFormatStyle2, calendarFormatStyle3, flag);
						a_3 = this.c(jnsr, calendarFormatStyle, calendarFormatStyle2, calendarFormatStyle3, flag);
					}
					Rectangle rectangle = jnsr.a();
					A_1.FillRectangle(brush, rectangle);
					if (jnsr.c())
					{
						Font font2;
						if (jnsr.d())
						{
							Font font = this.b(jnsr, calendarFormatStyle, calendarFormatStyle2, calendarFormatStyle3, flag);
							font2 = new Font(font, font.Style | FontStyle.Bold);
						}
						else
						{
							font2 = this.b(jnsr, calendarFormatStyle, calendarFormatStyle2, calendarFormatStyle3, flag);
						}
						if (!this.n())
						{
							rectangle.Width -= 2;
						}
						jnsq.a(A_1, jnsr.a(), rectangle, font2, a_3);
						if (!this.n())
						{
							rectangle.Width += 2;
						}
						if (jnsr.d())
						{
							font2.Dispose();
						}
						if (this.f && jnsr.a() == DateTime.Today)
						{
							Pen pen;
							if (this.c() && this.a != null)
							{
								pen = new Pen(Color.FromArgb(187, 85, 3));
							}
							else
							{
								pen = new Pen(this.TodayRectColor);
							}
							A_1.DrawRectangle(pen, rectangle.Left, rectangle.Top, rectangle.Width - 1, rectangle.Height - 1);
							pen.Dispose();
						}
					}
					if (i == 5 && (this.k || this.l))
					{
						A_1.DrawLine(this.a, rectangle.Left, rectangle.Bottom, rectangle.Right, rectangle.Bottom);
					}
				}
				if (this.c)
				{
					JNSR jnsr = A_2.a(i, 6);
					DateTime dateTime = jnsr.a();
					if (!jnsr.c())
					{
						jnsr = A_2.a(i, 0);
					}
					if (jnsr.c())
					{
						int weekOfYear = dateTimeFormat.Calendar.GetWeekOfYear(dateTime.AddDays(-6.0), this.a, firstDayOfWeek);
						Rectangle a_4 = jnsr.a();
						a_4.X = A_2.b().X;
						if (!this.n())
						{
							a_4.Width -= 2;
						}
						jnsq.a(A_1, weekOfYear.ToString(), a_4, this.k(), a_);
						y = jnsr.a().Bottom - 3;
					}
					else
					{
						y = jnsr.a().Top;
					}
				}
			}
			if (this.c)
			{
				int bottom = A_2.a(0).a().Bottom;
				A_1.DrawLine(this.a, A_2.b().Right, bottom, A_2.b().Right, y);
			}
			calendarFormatStyle2.c();
			calendarFormatStyle.c();
			calendarFormatStyle3.c();
			this.a.Dispose();
			this.a = null;
			jnsq.c();
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x0000BA05 File Offset: 0x00009C05
		// (set) Token: 0x060001C2 RID: 450 RVA: 0x0000BA0D File Offset: 0x00009C0D
		[Description("Indicates whether the Calendar control displays week numbers (1-52) to the left of each row of days.")]
		[Localizable(true)]
		[DefaultValue(false)]
		public bool WeekNumbers
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000BA28 File Offset: 0x00009C28
		private void a(Graphics A_1, int A_2, Rectangle A_3, CalendarFormatStyle A_4)
		{
			Color color = A_4.ForeColor;
			if (this.VisualStyle == VisualStyle.Office2007)
			{
				color = this.d().l;
			}
			else if (color == Color.Empty)
			{
				color = this.z();
			}
			if (this.e && !this.c())
			{
				Bitmap bitmap;
				if (A_2 == -1)
				{
					bitmap = JNSS.a();
				}
				else
				{
					bitmap = JNSS.b();
				}
				if (bitmap != null)
				{
					bitmap.MakeTransparent(Color.Magenta);
					this.a.a(A_1, bitmap, A_3, color, A_2, this.a.Width / 2);
					return;
				}
			}
			else
			{
				Pen pen = new Pen(color);
				Point point;
				if (A_2 == -1)
				{
					point = new Point(A_3.Left + 6, A_3.Top + A_3.Height / 2);
				}
				else
				{
					point = new Point(A_3.Right - 6, A_3.Top + A_3.Height / 2);
				}
				Point pt = point;
				A_1.DrawLine(pen, point.X, point.Y, point.X - A_2, point.Y);
				for (int i = 0; i < 4; i++)
				{
					point.Offset(-A_2, -1);
					pt.Offset(-A_2, 1);
					A_1.DrawLine(pen, point, pt);
				}
				pen.Dispose();
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000BB6B File Offset: 0x00009D6B
		internal bool l()
		{
			if (this.e() != null)
			{
				return this.e().UseThemes;
			}
			return this.d;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000BB87 File Offset: 0x00009D87
		internal void a(bool A_1)
		{
			if (this.d != A_1)
			{
				this.d = A_1;
				this.h();
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000BB9F File Offset: 0x00009D9F
		internal void m()
		{
			this.c(false);
			this.d(true);
			this.s();
			if (this.a != null)
			{
				this.a.b = !this.n();
			}
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000BBD1 File Offset: 0x00009DD1
		internal bool n()
		{
			return this.a != null && this.a.UseCompatibleTextRendering;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000BBE8 File Offset: 0x00009DE8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return !this.d;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000BBF3 File Offset: 0x00009DF3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.a(true);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000BBFC File Offset: 0x00009DFC
		private bool o()
		{
			return this.e;
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000BC04 File Offset: 0x00009E04
		private void b(bool A_1)
		{
			if (this.e != A_1)
			{
				this.e = A_1;
				this.h();
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000BC1C File Offset: 0x00009E1C
		private void a(Graphics A_1, Rectangle A_2, JNSU A_3, CalendarFormatStyle A_4)
		{
			ControlStyle controlStyle = new ControlStyle(null);
			controlStyle.ControlColor = A_4.BackColor;
			controlStyle.ButtonAppearance = this.a;
			controlStyle.a(A_1, A_2, A_3 == this.a, false, A_4.a(A_2), null);
			controlStyle.a();
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000BC70 File Offset: 0x00009E70
		private void a(Graphics A_1, JNSU A_2, Rectangle A_3, CalendarFormatStyle A_4)
		{
			JNSQ jnsq = new JNSQ(!this.n());
			jnsq.a(StringAlignment.Center);
			jnsq.a(this.RightToLeft);
			jnsq.a(A_1, A_2.a(), A_3, A_4.a(this.HeaderFont), A_4.b(this.z()));
			jnsq.c();
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000BCD0 File Offset: 0x00009ED0
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.c = new Font(base.Font, FontStyle.Bold);
			this.ComputeDroppedControlSize(this.e, this.f);
			this.q();
			this.c(true);
			this.d(true);
			base.Invalidate();
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000BD22 File Offset: 0x00009F22
		private BorderStyle p()
		{
			if (this.BorderStyle == BorderStyle.None)
			{
				return this.BorderStyle;
			}
			if (this.c())
			{
				return BorderStyle.Flat;
			}
			return this.BorderStyle;
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x0000BD43 File Offset: 0x00009F43
		// (set) Token: 0x060001D1 RID: 465 RVA: 0x0000BD4B File Offset: 0x00009F4B
		[Description("The Calendar´s border style.")]
		[DefaultValue(BorderStyle.Flat)]
		public BorderStyle BorderStyle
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
					this.h();
				}
			}
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000BD64 File Offset: 0x00009F64
		internal void q()
		{
			this.a = base.ClientRectangle;
			this.a.Inflate(-this.a.Width / 2, -this.a.Height / 2);
			JNSQ jnsq = new JNSQ(!this.n());
			jnsq.b(true);
			if (this.HeaderFont == null || this.c == null)
			{
				return;
			}
			this.c = new JNSU();
			Graphics graphics = base.CreateGraphics();
			SizeF sizeF = jnsq.a(graphics, global::a.a("ᒡᒡ"), this.HeaderFont, 0);
			Size size = new Size((int)sizeF.Width, (int)sizeF.Height);
			this.a = size.Height + 6;
			sizeF = jnsq.a(graphics, global::a.a("ᒡᒡ"), this.c, 0);
			size = new Size((int)sizeF.Width, (int)sizeF.Height);
			this.b = size.Width + 2;
			this.c = size.Height + 3;
			for (int i = 0; i < 7; i++)
			{
				sizeF = jnsq.a(graphics, this.a[i], this.c, 0);
				size = new Size((int)sizeF.Width, (int)sizeF.Height);
				if (size.Width + 2 > this.b)
				{
					this.b = size.Width + 2;
				}
			}
			if (!this.n())
			{
				this.b += 2;
			}
			this.d = this.b;
			Rectangle a_ = new Rectangle(0, 0, this.d * 2 + this.b * 7, this.a);
			this.c.a(a_);
			this.c.a(this.b, this.c, this.d, new Point(0, 0), this.a);
			graphics.Dispose();
			this.ComputeDroppedControlSize(this.e, this.f);
			base.Invalidate();
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000BF64 File Offset: 0x0000A164
		private DayOfWeek a(CalendarDayOfWeek A_1)
		{
			switch (A_1)
			{
			case CalendarDayOfWeek.Sunday:
				return DayOfWeek.Sunday;
			case CalendarDayOfWeek.Monday:
				return DayOfWeek.Monday;
			case CalendarDayOfWeek.Tuesday:
				return DayOfWeek.Tuesday;
			case CalendarDayOfWeek.Wednesday:
				return DayOfWeek.Wednesday;
			case CalendarDayOfWeek.Thursday:
				return DayOfWeek.Thursday;
			case CalendarDayOfWeek.Friday:
				return DayOfWeek.Friday;
			case CalendarDayOfWeek.Saturday:
				return DayOfWeek.Saturday;
			default:
				return DateTimeFormatInfo.CurrentInfo.FirstDayOfWeek;
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000BFB0 File Offset: 0x0000A1B0
		private bool r()
		{
			string name = Application.CurrentCulture.Name;
			return string.Compare(name, global::a.a("ᓣᓑᒖᒬᒱᒼ"), true) == 0 || string.Compare(name, global::a.a("ᓣᓑᒖᒶᒸ"), true) == 0 || (string.Compare(name, global::a.a("ᓣᓑᒖᒬᒷ"), true) == 0 || string.Compare(name, global::a.a("ᓣᓑᒖᒼᒰ"), true) == 0) || string.Compare(name, global::a.a("ᓣᓑᒖᒽᓀ"), true) == 0 || string.Compare(name, global::a.a("ᓑᓎᒖᒲᒵ"), true) == 0;
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000C044 File Offset: 0x0000A244
		internal void s()
		{
			bool flag = this.r();
			int num = (int)this.a(this.a);
			for (int i = 0; i < 7; i++)
			{
				if (num == 7)
				{
					num = 0;
				}
				string text = DateTimeFormatInfo.CurrentInfo.GetAbbreviatedDayName((DayOfWeek)num);
				if (this.a == DayOfWeekAbbreviation.UseFirstLetter)
				{
					if (!flag)
					{
						text = text.Substring(0, 1);
					}
					else
					{
						text = DateTimeFormatInfo.CurrentInfo.GetShortestDayName((DayOfWeek)num);
					}
				}
				this.a[i] = text;
				num++;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000C0B2 File Offset: 0x0000A2B2
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x0000C0BA File Offset: 0x0000A2BA
		[Description("The first day of the week as displayed in the Calendar.")]
		[Localizable(true)]
		[DefaultValue(CalendarDayOfWeek.Default)]
		public CalendarDayOfWeek FirstDayOfWeek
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
					this.c(false);
					this.d(true);
					this.s();
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000C0E6 File Offset: 0x0000A2E6
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x0000C0F0 File Offset: 0x0000A2F0
		[Description("Indicates the format for the days of the week.")]
		[DefaultValue(DayOfWeekAbbreviation.UseFirstLetter)]
		[Localizable(true)]
		public DayOfWeekAbbreviation DayOfWeekAbbreviation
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
					this.s();
					this.q();
					this.ComputeDroppedControlSize(this.e, this.f);
					this.c(true);
					this.d(true);
					base.Invalidate();
				}
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000C140 File Offset: 0x0000A340
		private void t()
		{
			this.a = Size.Empty;
			if (this.l() && JNSL.a(this.c()) && this.p() != BorderStyle.None)
			{
				this.a = new Size(2, 2);
			}
			else if (this.p() == BorderStyle.Sunken || this.p() == BorderStyle.Raised)
			{
				this.a = new Size(4, 4);
			}
			else if (this.p() != BorderStyle.None)
			{
				this.a = new Size(2, 2);
			}
			if (this.c())
			{
				this.a = new Size(this.a.Width + 6, this.a.Height + 6);
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000C1E8 File Offset: 0x0000A3E8
		private DateTime u()
		{
			int num = this.c.Month - this.d.Month + (this.c.Year - this.d.Year) * 12;
			if (num < this.a.Length - 1)
			{
				return this.c(this.d).AddMonths(this.a.Length);
			}
			return this.c.AddMonths(1);
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000C264 File Offset: 0x0000A464
		private DateTime c(DateTime A_1)
		{
			return new DateTime(A_1.Year, A_1.Month, 1);
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001DD RID: 477 RVA: 0x0000C27A File Offset: 0x0000A47A
		// (set) Token: 0x060001DE RID: 478 RVA: 0x0000C284 File Offset: 0x0000A484
		[Description("Indicates the first month displayed by the Calendar control.")]
		public DateTime FirstMonth
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value.Day != 1)
					{
						value = new DateTime(value.Year, value.Month, 1);
					}
					int num = value.Month - this.a.Month;
					int num2 = value.Year - this.a.Year;
					num += num2 * 12;
					DateTime t = value;
					if (this.c(this.d) > value)
					{
						this.FirstMonth = this.d;
						return;
					}
					if (this.a.Length > 1)
					{
						t = value.AddMonths(this.a.Length - 1);
					}
					t = new DateTime(t.Year, t.Month, DateTime.DaysInMonth(t.Year, t.Month));
					if (this.u() <= t)
					{
						if (this.a.Length <= 0)
						{
							this.FirstMonth = this.u().AddMonths(-1);
							return;
						}
						this.FirstMonth = this.u().AddMonths(-this.a.Length);
						return;
					}
					else
					{
						this.a = value;
						this.c(false);
						this.d(true);
					}
				}
			}
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000C3C8 File Offset: 0x0000A5C8
		internal void c(bool A_1)
		{
			Point a_ = new Point(this.a.Width / 2, this.a.Height / 2);
			int num = 0;
			if (this.c.a().Width == 0 || this.c.a().Height == 0)
			{
				this.q();
			}
			if (A_1 || this.a.GetUpperBound(0) + 1 != this.f || this.a.GetUpperBound(1) + 1 != this.e)
			{
				this.a = new JNSU[this.f, this.e];
				for (int i = 0; i < this.f; i++)
				{
					for (int j = 0; j < this.e; j++)
					{
						JNSU jnsu = new JNSU();
						jnsu.a(num);
						jnsu.a(this.c.a());
						jnsu.a(this.b, this.c, this.d, a_, this.a);
						this.a[i, j] = jnsu;
						a_.X += this.c.a().Width;
						num++;
					}
					a_.X = this.a.Width / 2;
					a_.Y += this.c.a().Height;
				}
				this.d(true);
				int left = this.a.Left;
				int top = this.a.Top;
				int x = this.a.Right - this.a - 1;
				if (this.a.Right <= 0)
				{
					x = left + this.c.a().Width - this.a - 1;
				}
				this.a[0] = new Rectangle(left, top, this.a - 1, this.a - 1);
				this.a[1] = new Rectangle(x, top, this.a - 1, this.a - 1);
				base.Invalidate();
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000C60C File Offset: 0x0000A80C
		private void d(bool A_1)
		{
			DateTime dateTime = this.a;
			for (int i = 0; i < this.f; i++)
			{
				for (int j = 0; j < this.e; j++)
				{
					JNSU jnsu = this.a[i, j];
					jnsu.b(dateTime.Month);
					jnsu.c(dateTime.Year);
					jnsu.a(this.d);
					jnsu.b(this.c);
					bool a_ = this.g && (i == 0 & j == 0);
					bool a_2 = this.g && (i == this.f - 1 & j == this.e - 1);
					jnsu.a(a_, a_2, this.a, Application.CurrentCulture.DateTimeFormat);
					dateTime = dateTime.AddMonths(1);
				}
			}
			if (this.a.Length > 0)
			{
				this.a(new JNSD(this.a[0, 0].a().a, this.a[this.f - 1, this.e - 1].a().b));
			}
			if (A_1)
			{
				this.e(true);
			}
			base.Invalidate();
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000C759 File Offset: 0x0000A959
		private void a(JNSD A_1)
		{
			if (this.a.a != A_1.a || this.a.b != A_1.b)
			{
				this.a = A_1;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x0000C794 File Offset: 0x0000A994
		// (set) Token: 0x060001E3 RID: 483 RVA: 0x0000C79C File Offset: 0x0000A99C
		[DefaultValue(1)]
		[Description("The scroll rate for Calendar control.")]
		public int ScrollChange
		{
			get
			{
				return this.h;
			}
			set
			{
				if (value == 0)
				{
					value = 1;
				}
				this.h = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x0000C7AB File Offset: 0x0000A9AB
		// (set) Token: 0x060001E5 RID: 485 RVA: 0x0000C7B3 File Offset: 0x0000A9B3
		[Description("The array of DateTime objects that determines which nonrecurring dates are displayed in bold.")]
		[Localizable(true)]
		public DateTime[] BoldedDates
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				this.e(false);
				base.Invalidate();
			}
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000C7C9 File Offset: 0x0000A9C9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBoldedDates()
		{
			this.BoldedDates = new DateTime[0];
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000C7D7 File Offset: 0x0000A9D7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBoldedDates()
		{
			return this.a.Length > 0;
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000C7E4 File Offset: 0x0000A9E4
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x0000C7EC File Offset: 0x0000A9EC
		[Localizable(true)]
		[Description("The array of DateTime objects that determines which annual days are displayed in bold.")]
		public DateTime[] AnnuallyBoldedDates
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
				this.e(false);
				base.Invalidate();
			}
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000C802 File Offset: 0x0000AA02
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAnnuallyBoldedDates()
		{
			return this.b.Length > 0;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000C80F File Offset: 0x0000AA0F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAnnuallyBoldedDates()
		{
			this.AnnuallyBoldedDates = new DateTime[0];
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000C820 File Offset: 0x0000AA20
		private void e(bool A_1)
		{
			for (int i = 0; i < this.a.Length; i++)
			{
				DateTime a_ = this.a[i];
				JNSU jnsu = this.d(a_);
				if (jnsu != null)
				{
					JNSR jnsr = jnsu.a(a_);
					if (jnsr != null)
					{
						jnsr.d(true);
					}
				}
			}
			for (int i = 0; i < this.b.Length; i++)
			{
				DateTime a_ = this.b[i];
				for (int j = 0; j <= this.a.GetUpperBound(0); j++)
				{
					for (int k = 0; k <= this.a.GetUpperBound(1); k++)
					{
						JNSU jnsu = this.a[j, k];
						DateTime dateTime = new DateTime(jnsu.c(), a_.Month, a_.Day);
						if (dateTime > jnsu.a().a && dateTime < jnsu.a().b)
						{
							JNSR jnsr = jnsu.a(dateTime);
							if (jnsr != null)
							{
								jnsr.d(true);
							}
						}
					}
				}
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000C950 File Offset: 0x0000AB50
		private JNSU d(DateTime A_1)
		{
			if (A_1 == DateTime.MinValue)
			{
				return null;
			}
			if (A_1 < this.a.a || A_1 > this.a.b)
			{
				return null;
			}
			for (int i = 0; i < this.f; i++)
			{
				for (int j = 0; j < this.e; j++)
				{
					JNSU jnsu = this.a[i, j];
					if (A_1 >= jnsu.a().a && A_1 <= jnsu.a().b)
					{
						return jnsu;
					}
				}
			}
			return null;
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000C9ED File Offset: 0x0000ABED
		internal DateTime v()
		{
			return this.b;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000C9F8 File Offset: 0x0000ABF8
		internal void e(DateTime A_1)
		{
			this.i = false;
			if (this.b != A_1.Date)
			{
				this.b = A_1.Date;
				if (this.b)
				{
					if (this.b < this.a)
					{
						this.FirstMonth = new DateTime(this.b.Year, this.b.Month, 1);
					}
					else
					{
						DateTime dateTime;
						if (this.a.Length > 1)
						{
							dateTime = this.a.AddMonths(this.a.Length - 1);
						}
						else
						{
							dateTime = this.a.AddMonths(-1);
						}
						dateTime = new DateTime(dateTime.Year, dateTime.Month, DateTime.DaysInMonth(dateTime.Year, dateTime.Month));
						if (this.b > dateTime)
						{
							dateTime = new DateTime(this.b.Year, this.b.Month, 1);
							dateTime = dateTime.AddMonths(-(this.a.Length - 1));
							this.FirstMonth = dateTime;
						}
					}
				}
				base.Invalidate();
			}
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000CB24 File Offset: 0x0000AD24
		public DateTime GetDateAt(int x, int y)
		{
			JNSR jnsr = this.a(x, y, true);
			if (jnsr != null)
			{
				return jnsr.a().Date;
			}
			return DateTime.MinValue;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000CB52 File Offset: 0x0000AD52
		public DateTime GetDateAt(Point pt)
		{
			return this.GetDateAt(pt.X, pt.Y);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000CB68 File Offset: 0x0000AD68
		public DateTime GetDateAt()
		{
			Point point = base.PointToClient(Cursor.Position);
			return this.GetDateAt(point.X, point.Y);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000CB98 File Offset: 0x0000AD98
		private JNSR f(DateTime A_1)
		{
			if (A_1 == DateTime.MinValue)
			{
				return null;
			}
			if (A_1 < this.a.a || A_1 > this.a.b)
			{
				return null;
			}
			JNSU jnsu = this.d(A_1);
			if (jnsu != null)
			{
				return jnsu.a(A_1);
			}
			return null;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000CBF0 File Offset: 0x0000ADF0
		private void g(DateTime A_1)
		{
			JNSR jnsr = this.f(A_1);
			if (jnsr != null)
			{
				base.Invalidate(jnsr.a());
			}
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000CC14 File Offset: 0x0000AE14
		protected override bool IsInputKey(Keys keyData)
		{
			return keyData == Keys.Down || keyData == Keys.Up || keyData == Keys.Left || keyData == Keys.Right || base.IsInputKey(keyData);
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000CC33 File Offset: 0x0000AE33
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The CalendarFormatStyle object used to draw the selected days in the Calendar.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public CalendarFormatStyle SelectedFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000CC3B File Offset: 0x0000AE3B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSelectedFormatStyle()
		{
			return this.a.ShouldSerialize();
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000CC48 File Offset: 0x0000AE48
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSelectedFormatStyle()
		{
			this.a.Reset();
			base.Invalidate();
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000CC5B File Offset: 0x0000AE5B
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The CalendarFormatStyle used to draw the trailing days.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public CalendarFormatStyle TrailingFormatStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000CC63 File Offset: 0x0000AE63
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTrailingFormatStyle()
		{
			return this.b.ShouldSerialize();
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000CC70 File Offset: 0x0000AE70
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTrailingFormatStyle()
		{
			this.b.Reset();
			base.Invalidate();
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000CC83 File Offset: 0x0000AE83
		// (set) Token: 0x060001FD RID: 509 RVA: 0x0000CC8B File Offset: 0x0000AE8B
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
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

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0000CC94 File Offset: 0x0000AE94
		// (set) Token: 0x060001FF RID: 511 RVA: 0x0000CC9C File Offset: 0x0000AE9C
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new int TabIndex
		{
			get
			{
				return base.TabIndex;
			}
			set
			{
				base.TabIndex = value;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000CCA5 File Offset: 0x0000AEA5
		// (set) Token: 0x06000201 RID: 513 RVA: 0x0000CCAD File Offset: 0x0000AEAD
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new bool TabStop
		{
			get
			{
				return base.TabStop;
			}
			set
			{
				base.TabStop = value;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000CCB6 File Offset: 0x0000AEB6
		// (set) Token: 0x06000203 RID: 515 RVA: 0x0000CCBE File Offset: 0x0000AEBE
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public new Size Size
		{
			get
			{
				return base.Size;
			}
			set
			{
				base.Size = value;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000CCC7 File Offset: 0x0000AEC7
		// (set) Token: 0x06000205 RID: 517 RVA: 0x0000CCCF File Offset: 0x0000AECF
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Point Location
		{
			get
			{
				return base.Location;
			}
			set
			{
				base.Location = value;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000CCD8 File Offset: 0x0000AED8
		// (set) Token: 0x06000207 RID: 519 RVA: 0x0000CCE0 File Offset: 0x0000AEE0
		[Browsable(false)]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000CCE9 File Offset: 0x0000AEE9
		// (set) Token: 0x06000209 RID: 521 RVA: 0x0000CCF1 File Offset: 0x0000AEF1
		[Browsable(false)]
		[DefaultValue(DockStyle.None)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new DockStyle Dock
		{
			get
			{
				return base.Dock;
			}
			set
			{
				base.Dock = value;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000CCFA File Offset: 0x0000AEFA
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The CalendarFormatStyle object used to draw the days of the months.")]
		public CalendarFormatStyle DaysFormatStyle
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000CD02 File Offset: 0x0000AF02
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDaysFormatStyle()
		{
			return this.c.ShouldSerialize();
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000CD0F File Offset: 0x0000AF0F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDaysFormatStyle()
		{
			this.c.Reset();
			base.Invalidate();
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x0600020D RID: 525 RVA: 0x0000CD22 File Offset: 0x0000AF22
		[Description("The CalendarFormatStyle used to draw the header in the Calendar control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public CalendarFormatStyle HeaderFormatStyle
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000CD2A File Offset: 0x0000AF2A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHeaderFormatStyle()
		{
			return this.d.ShouldSerialize();
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000CD37 File Offset: 0x0000AF37
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHeaderFormatStyle()
		{
			this.d.Reset();
			base.Invalidate();
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000210 RID: 528 RVA: 0x0000CD4A File Offset: 0x0000AF4A
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The CalendarFormatStyle object used to draw the section that displays the day of the week.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public CalendarFormatStyle DayHeadersFormatStyle
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000CD52 File Offset: 0x0000AF52
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDayHeadersFormatStyle()
		{
			return this.e.ShouldSerialize();
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000CD5F File Offset: 0x0000AF5F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDayHeadersFormatStyle()
		{
			this.e.Reset();
			base.Invalidate();
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000213 RID: 531 RVA: 0x0000CD72 File Offset: 0x0000AF72
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The CalendarBackgroundStyle object used to draw the background of the month in the Calendar.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public CalendarBackgroundStyle MonthBackgroundStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000CD7A File Offset: 0x0000AF7A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMonthBackgroundStyle()
		{
			return this.a.ShouldSerialize();
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000CD87 File Offset: 0x0000AF87
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMonthBackgroundStyle()
		{
			this.a.Reset();
			base.Invalidate();
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000CD9C File Offset: 0x0000AF9C
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			switch (e.KeyData)
			{
			case Keys.Left:
				this.e(this.b.AddDays(-1.0));
				return;
			case Keys.Up:
				this.e(this.b.AddDays(-7.0));
				return;
			case Keys.Right:
				this.e(this.b.AddDays(1.0));
				return;
			case Keys.Down:
				this.e(this.b.AddDays(7.0));
				return;
			default:
				return;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000217 RID: 535 RVA: 0x0000CE3C File Offset: 0x0000B03C
		// (set) Token: 0x06000218 RID: 536 RVA: 0x0000CE6C File Offset: 0x0000B06C
		[Description("Indicates the color of the frame in today´s date.")]
		public Color TodayRectColor
		{
			get
			{
				if (!this.c.IsEmpty)
				{
					return this.c;
				}
				if (this.VisualStyle == VisualStyle.Office2007)
				{
					return this.d().k;
				}
				return Color.DarkRed;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000CE89 File Offset: 0x0000B089
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTodayRectColor()
		{
			return !this.c.IsEmpty;
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000CE99 File Offset: 0x0000B099
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTodayRectColor()
		{
			this.TodayRectColor = Color.Empty;
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000CEA6 File Offset: 0x0000B0A6
		// (set) Token: 0x0600021C RID: 540 RVA: 0x0000CEAE File Offset: 0x0000B0AE
		[DefaultValue(true)]
		[Description("Indicates whether today's date its framed.")]
		public bool TodayRect
		{
			get
			{
				return this.f;
			}
			set
			{
				if (this.f != value)
				{
					this.f = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x0600021D RID: 541 RVA: 0x0000CEC6 File Offset: 0x0000B0C6
		// (set) Token: 0x0600021E RID: 542 RVA: 0x0000CECE File Offset: 0x0000B0CE
		[Description("Indicates whether the first days of the previous and next month will be displayed in the Calendar")]
		[DefaultValue(true)]
		public bool ShowTrailingDays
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
					this.q();
					this.c(true);
					this.d(true);
					base.Invalidate();
				}
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000CEFA File Offset: 0x0000B0FA
		internal DateTime w()
		{
			return this.c;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x0000CF04 File Offset: 0x0000B104
		internal void h(DateTime A_1)
		{
			if (this.c != A_1)
			{
				if (A_1.Date < this.d)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᒉᒶᓊᓡᒭᓊᓝᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓑᓊᓗᒉᓝᓑᓎᒉᒶᓒᓗᒭᓊᓝᓎ"));
				}
				if (A_1 > new DateTime(9998, 12, 31))
				{
					throw new ArgumentOutOfRangeException(A_1.ToShortDateString() + global::a.a("ᒉᓒᓜᒉᓗᓘᓝᒉᓊᒉᓟᓊᓕᓒᓍᒉᓟᓊᓕᓞᓎᒉᓏᓘᓛᒉᒐᒶᓊᓡᒭᓊᓝᓎᒐᒗᒉᒉᒐᒶᓊᓡᒭᓊᓝᓎᒐᒉᓖᓞᓜᓝᒉᓋᓎᒉᓕᓘᓠᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒚᒛᒘᒜᒚᒘᒢᒢᒢᒡ"));
				}
				this.c = A_1;
				this.a.a = this.c;
				DateTime t = this.a.AddMonths(1);
				if (this.a.Length > 1)
				{
					t = this.a.AddMonths(this.a.Length - 1);
				}
				t = new DateTime(t.Year, t.Month, DateTime.DaysInMonth(t.Year, t.Month));
				if (this.c < t)
				{
					this.FirstMonth = this.c.AddMonths(-(this.a.Length - 1));
				}
			}
		}

		// Token: 0x06000221 RID: 545 RVA: 0x0000D019 File Offset: 0x0000B219
		internal DateTime x()
		{
			return this.d;
		}

		// Token: 0x06000222 RID: 546 RVA: 0x0000D024 File Offset: 0x0000B224
		internal void i(DateTime A_1)
		{
			if (this.d != A_1)
			{
				if (A_1.Date > this.c)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᒉᒶᓒᓗᒭᓊᓝᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓕᓘᓠᓎᓛᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓑᓊᓗᒉᓝᓑᓎᒉᒶᓊᓡᒭᓊᓝᓎ"));
				}
				if (A_1 < new DateTime(1, 2, 1))
				{
					throw new ArgumentOutOfRangeException(A_1.ToShortDateString() + global::a.a("ᒉᓒᓜᒉᓗᓘᓝᒉᓊᒉᓟᓊᓕᓒᓍᒉᓟᓊᓕᓞᓎᒉᓏᓘᓛᒉᒐᒶᓒᓗᒭᓊᓝᓎᒐᒗᒉᒉᒐᒶᓒᓗᒭᓊᓝᓎᒐᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒛᒘᒚᒘᒙᒙᒙᒚ"));
				}
				this.d = A_1;
				this.a.b = this.d;
				if (this.d > this.FirstMonth)
				{
					this.FirstMonth = this.d;
				}
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x0000D0CC File Offset: 0x0000B2CC
		private int a(DateTime A_1, DateTime A_2)
		{
			DateTime date = A_1.Date;
			DateTime date2 = A_2.Date;
			int num = date.Subtract(date2).Days;
			if (num < 0)
			{
				num = -num;
			}
			return num + 1;
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000224 RID: 548 RVA: 0x0000D104 File Offset: 0x0000B304
		// (set) Token: 0x06000225 RID: 549 RVA: 0x0000D10C File Offset: 0x0000B30C
		public new Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x06000226 RID: 550 RVA: 0x0000D118 File Offset: 0x0000B318
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.BackColor.Equals(SystemColors.Window);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000D146 File Offset: 0x0000B346
		public new void ResetBackColor()
		{
			this.BackColor = SystemColors.Window;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x0000D154 File Offset: 0x0000B354
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFirstMonth()
		{
			DateTime value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
			return !this.a.Equals(value);
		}

		// Token: 0x06000229 RID: 553 RVA: 0x0000D194 File Offset: 0x0000B394
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFirstMonth()
		{
			DateTime firstMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
			this.FirstMonth = firstMonth;
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x0600022A RID: 554 RVA: 0x0000D1CA File Offset: 0x0000B3CA
		// (set) Token: 0x0600022B RID: 555 RVA: 0x0000D1D2 File Offset: 0x0000B3D2
		public new Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000D1DC File Offset: 0x0000B3DC
		private Color y()
		{
			Color result = this.BackColor;
			if (!this.ShouldSerializeBackColor() && this.e() != null)
			{
				result = this.e().WindowColor;
			}
			return result;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x0000D20D File Offset: 0x0000B40D
		internal Color z()
		{
			if (this.ForeColor == SystemColors.WindowText && this.e() != null)
			{
				return this.e().WindowTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600022E RID: 558 RVA: 0x0000D23C File Offset: 0x0000B43C
		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 128;
				return createParams;
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x0000D264 File Offset: 0x0000B464
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeForeColor()
		{
			return !this.ForeColor.Equals(SystemColors.WindowText);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000D292 File Offset: 0x0000B492
		public new void ResetForeColor()
		{
			base.ForeColor = SystemColors.WindowText;
		}

		// Token: 0x06000231 RID: 561 RVA: 0x0000D29F File Offset: 0x0000B49F
		internal ControlStyle A()
		{
			if (this.a == null)
			{
				this.a = new ControlStyle(null);
			}
			return this.a;
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000D2BB File Offset: 0x0000B4BB
		internal void a(ControlStyle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000233 RID: 563 RVA: 0x0000D2C4 File Offset: 0x0000B4C4
		// (set) Token: 0x06000234 RID: 564 RVA: 0x0000D2CC File Offset: 0x0000B4CC
		[DefaultValue(true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Browsable(false)]
		public new bool Visible
		{
			get
			{
				return base.Visible;
			}
			set
			{
				base.Visible = value;
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000D2D8 File Offset: 0x0000B4D8
		internal void a(Rectangle A_1, object A_2, int A_3, int A_4)
		{
			this.h = true;
			base.Parent = (CalendarCombo)A_2;
			this.Font = this.a.Font;
			this.a = (JNSF)A_2;
			this.ComputeDroppedControlSize(A_3, A_4);
			this.q();
			this.c(true);
			this.a = JNSG.b(base.Handle, IntPtr.Zero);
			JNSG.a(base.Handle, (IntPtr)(-1), 0, 0, 0, 0, 67);
			int x = A_1.Right - base.Bounds.Width;
			int bottom = A_1.Bottom;
			Point location = new Point(x, bottom);
			if (location.X + base.Width > SystemInformation.VirtualScreen.Right)
			{
				location.X = SystemInformation.VirtualScreen.Right - base.Width;
			}
			if (location.X < SystemInformation.VirtualScreen.Left)
			{
				location.X = SystemInformation.VirtualScreen.Left;
			}
			if (location.Y + base.Height > SystemInformation.VirtualScreen.Bottom)
			{
				if (A_1.Y > SystemInformation.VirtualScreen.Bottom - A_1.Bottom)
				{
					location.Y = A_1.Y - base.Height;
					if (location.Y < SystemInformation.VirtualScreen.Top)
					{
						location.Y = SystemInformation.VirtualScreen.Top;
						base.Height = A_1.Y;
					}
				}
				else
				{
					base.Height = SystemInformation.VirtualScreen.Bottom - A_1.Bottom;
				}
			}
			this.Location = location;
			this.c(true);
			this.Visible = true;
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000D4A8 File Offset: 0x0000B6A8
		internal void f(bool A_1)
		{
			if (!this.h)
			{
				return;
			}
			this.g(A_1);
			this.h = false;
			if (this.a != null)
			{
				this.a.OnDropListHide(A_1);
				this.a = null;
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000D4DC File Offset: 0x0000B6DC
		internal void g(bool A_1)
		{
			this.h = false;
			base.Hide();
			JNSG.b(base.Handle, this.a);
			JNSN.a(this, false);
			this.a = IntPtr.Zero;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000D50F File Offset: 0x0000B70F
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		internal bool a(Keys A_1)
		{
			return this.ProcessDialogKey(A_1);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000D518 File Offset: 0x0000B718
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (keyData <= Keys.Escape)
			{
				if (keyData != Keys.Return)
				{
					if (keyData != Keys.Escape)
					{
						return false;
					}
					if (this.a != null)
					{
						this.a.a(false);
					}
					this.f(true);
					return true;
				}
			}
			else
			{
				switch (keyData)
				{
				case Keys.Prior:
					this.e(this.b.AddMonths(-1));
					return true;
				case Keys.Next:
					this.e(this.b.AddMonths(1));
					return true;
				case Keys.End:
				case Keys.Home:
					return false;
				case Keys.Left:
					this.e(this.b.AddDays(-1.0));
					return true;
				case Keys.Up:
					this.e(this.b.AddDays(-7.0));
					return true;
				case Keys.Right:
					this.e(this.b.AddDays(1.0));
					return true;
				case Keys.Down:
					this.e(this.b.AddDays(7.0));
					return true;
				default:
					if (keyData != Keys.F4)
					{
						switch (keyData)
						{
						case Keys.RButton | Keys.MButton | Keys.Space | Keys.Alt:
						case Keys.Back | Keys.Space | Keys.Alt:
							break;
						case Keys.LButton | Keys.RButton | Keys.MButton | Keys.Space | Keys.Alt:
							return false;
						default:
							return false;
						}
					}
					break;
				}
			}
			this.f(false);
			return true;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000D656 File Offset: 0x0000B856
		private JNSO B()
		{
			return this.c;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000D65E File Offset: 0x0000B85E
		private void a(JNSO A_1)
		{
			if (this.c != A_1)
			{
				if (this.c != null)
				{
					this.c.b(false);
				}
				this.c = A_1;
				if (this.c != null)
				{
					this.c.b(true);
				}
			}
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000D698 File Offset: 0x0000B898
		private JNSO C()
		{
			return this.d;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000D6A0 File Offset: 0x0000B8A0
		private void b(JNSO A_1)
		{
			if (this.d != A_1)
			{
				if (this.d != null)
				{
					this.d.a(false);
				}
				this.d = A_1;
				if (this.d != null)
				{
					this.d.a(true);
				}
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000D6DA File Offset: 0x0000B8DA
		internal string D()
		{
			return this.b;
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000D6E2 File Offset: 0x0000B8E2
		internal void a(string A_1)
		{
			this.b = A_1;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000D6EB File Offset: 0x0000B8EB
		internal string E()
		{
			return this.c;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000D6F3 File Offset: 0x0000B8F3
		internal void b(string A_1)
		{
			this.c = A_1;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000D6FC File Offset: 0x0000B8FC
		internal void a(object A_1)
		{
			this.b(null);
			if (A_1 != null && (DateTime)A_1 != DateTime.MinValue)
			{
				this.FirstMonth = ((DateTime)A_1).AddMonths(-this.i);
			}
			this.a.Interval = 200;
			this.a.Enabled = false;
			if (this.h)
			{
				JNSN.a(this, true);
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000D76C File Offset: 0x0000B96C
		private void F()
		{
			this.e(DateTime.Today);
			if (this.a is CalendarCombo)
			{
				CalendarCombo calendarCombo = (CalendarCombo)this.a;
				this.f(false);
				calendarCombo.M();
				return;
			}
			this.f(false);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000D7B4 File Offset: 0x0000B9B4
		private void G()
		{
			this.i = true;
			if (this.a is CalendarCombo)
			{
				CalendarCombo calendarCombo = (CalendarCombo)this.a;
				this.f(false);
				calendarCombo.N();
				return;
			}
			this.f(false);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000D7F8 File Offset: 0x0000B9F8
		internal bool H()
		{
			return this.i;
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000D800 File Offset: 0x0000BA00
		internal void h(bool A_1)
		{
			this.i = A_1;
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000D809 File Offset: 0x0000BA09
		internal bool I()
		{
			return this.j;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000D811 File Offset: 0x0000BA11
		internal void i(bool A_1)
		{
			this.j = A_1;
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000D81A File Offset: 0x0000BA1A
		internal bool J()
		{
			return this.k;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000D822 File Offset: 0x0000BA22
		internal void j(bool A_1)
		{
			this.k = A_1;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000D82B File Offset: 0x0000BA2B
		internal bool K()
		{
			return this.l;
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000D833 File Offset: 0x0000BA33
		internal void k(bool A_1)
		{
			this.l = A_1;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000D83C File Offset: 0x0000BA3C
		protected internal void ComputeDroppedControlSize(int columns, int rows)
		{
			this.f = rows;
			this.e = columns;
			Size size = this.c.a();
			int num = size.Height;
			int num2 = size.Width * columns + this.a.Width / 2;
			int num3 = size.Height * rows + this.a.Height / 2;
			if (this.l || this.k)
			{
				JNSQ jnsq = new JNSQ(!this.n());
				jnsq.a(StringAlignment.Center);
				Graphics graphics = base.CreateGraphics();
				int num4 = (int)this.HeaderFont.GetHeight(graphics);
				num += num4 + 21;
				this.b = new Rectangle(0, size.Height, size.Width, num4 + 21);
				int num5 = size.Width / 3;
				int num6 = 0;
				int num7 = 0;
				if (this.l)
				{
					num6 = (int)jnsq.a(graphics, this.b, this.HeaderFont, 0).Width + 8;
					if (num6 < num5)
					{
						num6 = num5;
					}
				}
				if (this.k)
				{
					num7 = (int)jnsq.a(graphics, this.c, this.HeaderFont, 0).Width + 8;
					if (num7 < num5)
					{
						num7 = num5;
					}
				}
				if (num6 > num7)
				{
					num7 = num6;
				}
				else if (this.l)
				{
					num6 = num7;
				}
				num5 = size.Width - 3;
				if (num6 + num7 > num5)
				{
					if (this.c.Length > 0 && this.b.Length > 0)
					{
						num6 = num5 / 2;
						num7 = num6;
					}
					else if (this.c.Length > 0)
					{
						num7 = num5;
					}
					else
					{
						num6 = num5;
					}
				}
				if (this.k)
				{
					if (this.l && this.b.Length > 0)
					{
						int x = (num2 - (18 + num6 + num7)) / 2;
						this.a.a = new Rectangle(x, num3 + 7, num6, num4 + 8);
						this.b.a = this.a.a;
						this.b.a.Offset(18 + num6, 0);
					}
					else
					{
						int x2 = (num2 - num7) / 2;
						this.b.a = new Rectangle(x2, num3 + 7, num7, num4 + 8);
						this.a.a = Rectangle.Empty;
					}
				}
				else if (this.l)
				{
					int x3 = (num2 - num6) / 2;
					this.a.a = new Rectangle(x3, num3 + 7, num6, num4 + 8);
					this.b.a = Rectangle.Empty;
				}
				graphics.Dispose();
			}
			else
			{
				this.b = Rectangle.Empty;
				this.a.a = Rectangle.Empty;
				this.b.a = Rectangle.Empty;
			}
			this.Size = new Size(size.Width * columns + this.a.Width, size.Height * (rows - 1) + num + this.a.Width);
		}

		// Token: 0x04000081 RID: 129
		private IContainer a;

		// Token: 0x04000082 RID: 130
		internal Timer a;

		// Token: 0x04000083 RID: 131
		internal JNSP a;

		// Token: 0x04000084 RID: 132
		private bool a;

		// Token: 0x04000085 RID: 133
		private JNSU[,] a = new JNSU[0, 0];

		// Token: 0x04000086 RID: 134
		private IntPtr a = IntPtr.Zero;

		// Token: 0x04000087 RID: 135
		private Office2007ColorScheme a;

		// Token: 0x04000088 RID: 136
		private CalendarCombo a;

		// Token: 0x04000089 RID: 137
		internal Font a;

		// Token: 0x0400008A RID: 138
		private Color a = Color.Empty;

		// Token: 0x0400008B RID: 139
		private float a;

		// Token: 0x0400008C RID: 140
		private Timer b;

		// Token: 0x0400008D RID: 141
		private bool b = true;

		// Token: 0x0400008E RID: 142
		private ButtonAppearance a = ButtonAppearance.Light3D;

		// Token: 0x0400008F RID: 143
		private VisualStyle a;

		// Token: 0x04000090 RID: 144
		private Color b;

		// Token: 0x04000091 RID: 145
		private JNSM a;

		// Token: 0x04000092 RID: 146
		private VisualStyleManager a;

		// Token: 0x04000093 RID: 147
		private string a;

		// Token: 0x04000094 RID: 148
		private JanusColorScheme a;

		// Token: 0x04000095 RID: 149
		private JNSU a;

		// Token: 0x04000096 RID: 150
		private JNSU b;

		// Token: 0x04000097 RID: 151
		private Brush a;

		// Token: 0x04000098 RID: 152
		private Pen a;

		// Token: 0x04000099 RID: 153
		private JNSL a;

		// Token: 0x0400009A RID: 154
		private Font b;

		// Token: 0x0400009B RID: 155
		private CalendarWeekRule a;

		// Token: 0x0400009C RID: 156
		private bool c;

		// Token: 0x0400009D RID: 157
		private int a;

		// Token: 0x0400009E RID: 158
		private int b;

		// Token: 0x0400009F RID: 159
		private int c;

		// Token: 0x040000A0 RID: 160
		private int d;

		// Token: 0x040000A1 RID: 161
		private Rectangle[] a = new Rectangle[2];

		// Token: 0x040000A2 RID: 162
		private bool d;

		// Token: 0x040000A3 RID: 163
		private bool e = true;

		// Token: 0x040000A4 RID: 164
		private BorderStyle a = BorderStyle.Flat;

		// Token: 0x040000A5 RID: 165
		private int e = 1;

		// Token: 0x040000A6 RID: 166
		private int f = 1;

		// Token: 0x040000A7 RID: 167
		private JNSU c;

		// Token: 0x040000A8 RID: 168
		private string[] a = new string[7];

		// Token: 0x040000A9 RID: 169
		private CalendarDayOfWeek a = CalendarDayOfWeek.Default;

		// Token: 0x040000AA RID: 170
		private DayOfWeekAbbreviation a;

		// Token: 0x040000AB RID: 171
		private Rectangle a = Rectangle.Empty;

		// Token: 0x040000AC RID: 172
		private Size a = new Size(2, 2);

		// Token: 0x040000AD RID: 173
		private DateTime a;

		// Token: 0x040000AE RID: 174
		private int g;

		// Token: 0x040000AF RID: 175
		private int h = 1;

		// Token: 0x040000B0 RID: 176
		private int i;

		// Token: 0x040000B1 RID: 177
		private Font c;

		// Token: 0x040000B2 RID: 178
		private DateTime[] a = new DateTime[0];

		// Token: 0x040000B3 RID: 179
		private DateTime[] b = new DateTime[0];

		// Token: 0x040000B4 RID: 180
		private DateTime b = DateTime.Today;

		// Token: 0x040000B5 RID: 181
		private CalendarFormatStyle a;

		// Token: 0x040000B6 RID: 182
		private CalendarFormatStyle b;

		// Token: 0x040000B7 RID: 183
		private CalendarFormatStyle c;

		// Token: 0x040000B8 RID: 184
		private CalendarFormatStyle d;

		// Token: 0x040000B9 RID: 185
		private CalendarFormatStyle e;

		// Token: 0x040000BA RID: 186
		private CalendarBackgroundStyle a;

		// Token: 0x040000BB RID: 187
		private JNSD a;

		// Token: 0x040000BC RID: 188
		private Color c = Color.Empty;

		// Token: 0x040000BD RID: 189
		private bool f = true;

		// Token: 0x040000BE RID: 190
		private bool g = true;

		// Token: 0x040000BF RID: 191
		private DateTime c = DateTime.MaxValue.Date.AddYears(-1);

		// Token: 0x040000C0 RID: 192
		private DateTime d = DateTime.MinValue.AddMonths(1);

		// Token: 0x040000C1 RID: 193
		private ControlStyle a;

		// Token: 0x040000C2 RID: 194
		private JNSF a;

		// Token: 0x040000C3 RID: 195
		private Rectangle b;

		// Token: 0x040000C4 RID: 196
		private JNSO a;

		// Token: 0x040000C5 RID: 197
		private JNSO b;

		// Token: 0x040000C6 RID: 198
		private JNSO c;

		// Token: 0x040000C7 RID: 199
		private JNSO d;

		// Token: 0x040000C8 RID: 200
		internal bool h;

		// Token: 0x040000C9 RID: 201
		private string b = global::a.a("ᒽᓘᓍᓊᓢ");

		// Token: 0x040000CA RID: 202
		private string c = global::a.a("ᒷᓘᓗᓎ");

		// Token: 0x040000CB RID: 203
		private bool i;

		// Token: 0x040000CC RID: 204
		private bool j;

		// Token: 0x040000CD RID: 205
		private bool k;

		// Token: 0x040000CE RID: 206
		private bool l = true;

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x0600024F RID: 591
		internal delegate void a(DateTime SelDate);
	}
}
