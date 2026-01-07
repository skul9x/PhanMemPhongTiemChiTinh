using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.Schedule.Design;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000077 RID: 119
	[DefaultProperty("CurrentDate")]
	[DefaultBindingProperty("CurrentDate")]
	[LicenseProvider(typeof(ScheduleLicenseProvider))]
	[DefaultEvent("DatesChanged")]
	public class Calendar : Control, ISupportInitialize, JNSL, JNSM, ISupportVisualStyles
	{
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000B07 RID: 2823 RVA: 0x00054CF7 File Offset: 0x00052EF7
		int JNSM.DefaultAlpha
		{
			get
			{
				return this.DefaultAlpha;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000B08 RID: 2824 RVA: 0x00054CFF File Offset: 0x00052EFF
		AlphaMode JNSM.BackColorAlphaMode
		{
			get
			{
				if (this.b == AlphaMode.Empty)
				{
					return this.a;
				}
				return this.b;
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000B09 RID: 2825 RVA: 0x00054D16 File Offset: 0x00052F16
		float JNSM.DefaultBlend
		{
			get
			{
				return this.DefaultBlend;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000B0A RID: 2826 RVA: 0x00054D1E File Offset: 0x00052F1E
		Color JNSM.BlendColor
		{
			get
			{
				return this.BlendColor;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000B0B RID: 2827 RVA: 0x00054D26 File Offset: 0x00052F26
		AlphaMode JNSM.ForeColorAlphaMode
		{
			get
			{
				if (this.c == AlphaMode.Empty)
				{
					return this.a;
				}
				return this.c;
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000B0C RID: 2828 RVA: 0x00054D3D File Offset: 0x00052F3D
		Schedule JNSM.Schedule
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000B0D RID: 2829 RVA: 0x00054D40 File Offset: 0x00052F40
		void JNSM.InvalidateFormatStyleLayout()
		{
			base.Invalidate();
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000B0E RID: 2830 RVA: 0x00054D48 File Offset: 0x00052F48
		ScheduleDayOfWeek JNSL.FirstDayOfWeek
		{
			get
			{
				return this.a(this.FirstDayOfWeek);
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000B0F RID: 2831 RVA: 0x00054D56 File Offset: 0x00052F56
		Schedule JNSL.Schedule
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000B10 RID: 2832 RVA: 0x00054D59 File Offset: 0x00052F59
		ScheduleDayOfWeek JNSL.WorkWeek
		{
			get
			{
				if (this.a != null)
				{
					return this.a.WorkWeek;
				}
				return ScheduleDayOfWeek.Monday | ScheduleDayOfWeek.Tuesday | ScheduleDayOfWeek.Wednesday | ScheduleDayOfWeek.Thursday | ScheduleDayOfWeek.Friday;
			}
		}

		// Token: 0x06000B11 RID: 2833 RVA: 0x00054D71 File Offset: 0x00052F71
		void JNSL.InvalidateHour()
		{
			this.c(false);
			this.d(false);
			base.Invalidate();
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x00054D87 File Offset: 0x00052F87
		void ISupportInitialize.BeginInit()
		{
			this.a = true;
		}

		// Token: 0x06000B13 RID: 2835 RVA: 0x00054D90 File Offset: 0x00052F90
		void ISupportInitialize.EndInit()
		{
			if (this.a)
			{
				this.a = false;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x00054DA1 File Offset: 0x00052FA1
		// (set) Token: 0x06000B15 RID: 2837 RVA: 0x00054DA9 File Offset: 0x00052FA9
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

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000B16 RID: 2838 RVA: 0x00054DB2 File Offset: 0x00052FB2
		// (set) Token: 0x06000B17 RID: 2839 RVA: 0x00054DBA File Offset: 0x00052FBA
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

		// Token: 0x06000B18 RID: 2840 RVA: 0x00054DC4 File Offset: 0x00052FC4
		public Calendar()
		{
			this.a();
			this.f();
			this.b();
			base.SetStyle(ControlStyles.Selectable, true);
			base.SetStyle(ControlStyles.Opaque, true);
			base.SetStyle(ControlStyles.ResizeRedraw, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			this.CurrentDate = DateTime.Today;
			this.AutoSize = true;
		}

		// Token: 0x06000B19 RID: 2841 RVA: 0x00054FC8 File Offset: 0x000531C8
		private void a()
		{
			if (Calendar.b)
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
						LicenseManager.CurrentContext = new JNSG();
						LicenseManager.LockContext(Calendar.a);
						this.a = (ScheduleLicenseProvider.a)LicenseManager.Validate(typeof(Calendar), this);
						if (this.a != null)
						{
							Calendar.b = true;
						}
					}
					finally
					{
						LicenseManager.UnlockContext(Calendar.a);
						LicenseManager.CurrentContext = currentContext;
					}
					return;
				}
			}
			this.a = (ScheduleLicenseProvider.a)LicenseManager.Validate(typeof(Calendar), this);
		}

		// Token: 0x06000B1A RID: 2842 RVA: 0x00055090 File Offset: 0x00053290
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			VisualStyleManager.Office2007DefaultChanged -= this.c;
			this.Schedule = null;
			if (this.a != null)
			{
				this.a.ColorSchemeChanged -= this.a;
				this.a = null;
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000B1B RID: 2843 RVA: 0x000550F8 File Offset: 0x000532F8
		private void b()
		{
			this.a = new Container();
			this.a = new JNSAH(!this.UseCompatibleTextRendering);
			this.a.a = this;
			this.BackColor = SystemColors.Window;
			this.Text = global::a.a("ᒬᓊᓕᓎᓗᓍᓊᓛ");
			this.a.Visible = false;
			this.a.a(new Calendar.a(this.a));
			base.Controls.Add(this.a);
		}

		// Token: 0x06000B1C RID: 2844 RVA: 0x00055180 File Offset: 0x00053380
		private void a(bool A_1, int A_2)
		{
			if (this.a == null)
			{
				this.a = new Timer();
				if (A_1)
				{
					this.a.Tick += this.b;
				}
				else
				{
					this.a.Tick += this.a;
				}
			}
			this.a.Interval = A_2;
			this.a.Enabled = true;
		}

		// Token: 0x06000B1D RID: 2845 RVA: 0x000551EC File Offset: 0x000533EC
		private void c()
		{
			try
			{
				if (this.a != null)
				{
					this.a.Enabled = false;
					this.a.Tick -= this.a;
					this.a.Tick -= this.b;
					this.a.Dispose();
					this.a = null;
				}
			}
			catch
			{
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000B1E RID: 2846 RVA: 0x00055264 File Offset: 0x00053464
		// (set) Token: 0x06000B1F RID: 2847 RVA: 0x0005526C File Offset: 0x0005346C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue("")]
		public override string Text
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

		// Token: 0x06000B20 RID: 2848 RVA: 0x00055278 File Offset: 0x00053478
		private Color d()
		{
			Color result = this.BackColor;
			if (!this.ShouldSerializeBackColor() && this.m() != null)
			{
				result = this.m().WindowColor;
			}
			return result;
		}

		// Token: 0x06000B21 RID: 2849 RVA: 0x000552A9 File Offset: 0x000534A9
		internal Color e()
		{
			if (this.ForeColor == SystemColors.ControlText && this.m() != null)
			{
				return this.m().ControlTextColor;
			}
			return base.ForeColor;
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x000552D7 File Offset: 0x000534D7
		// (set) Token: 0x06000B23 RID: 2851 RVA: 0x000552DF File Offset: 0x000534DF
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

		// Token: 0x06000B24 RID: 2852 RVA: 0x000552E8 File Offset: 0x000534E8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBackColor()
		{
			return !this.BackColor.Equals(SystemColors.Window);
		}

		// Token: 0x06000B25 RID: 2853 RVA: 0x00055316 File Offset: 0x00053516
		public new void ResetBackColor()
		{
			this.BackColor = SystemColors.Window;
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x00055323 File Offset: 0x00053523
		private void a(object A_1, EventArgs A_2)
		{
			if (!base.Capture)
			{
				this.a.Enabled = false;
				return;
			}
			this.FirstMonth = this.a.AddMonths(this.h);
			this.a.Interval = 200;
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x00055361 File Offset: 0x00053561
		private void b(object A_1, EventArgs A_2)
		{
			this.FirstMonth = this.a.AddMonths(this.h);
			this.a.Interval = 200;
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000B28 RID: 2856 RVA: 0x0005538A File Offset: 0x0005358A
		// (set) Token: 0x06000B29 RID: 2857 RVA: 0x00055394 File Offset: 0x00053594
		[DefaultValue(null)]
		[Description("The Janus.Windows.Schedule.Schedule control associated with the Calendar.")]
		public Schedule Schedule
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (value == null)
					{
						this.a.OwnersChanged -= this.e;
						this.a.CurrentOwnerChanged -= this.e;
						this.a.DatesChanged -= this.f;
						this.a.AppointmentAdded -= this.a;
						this.a.AppointmentRemoved -= this.b;
						this.a.AppointmentChanged -= this.a;
						this.a.AppointmentsLoaded -= this.d;
						this.a.b(new EventHandler(this.d));
						this.a.DataSourceChanged -= this.d;
						this.a.FilterApplied -= this.d;
						this.a.d(new EventHandler(this.d));
						this.a.MinDateChanged -= this.g;
						this.a.MaxDateChanged -= this.h;
						this.u();
					}
					this.a = value;
					if (this.a != null && this.a(this.a.FirstDayOfWeek) != this.FirstDayOfWeek)
					{
						this.a.FirstDayOfWeek = this.a(this.FirstDayOfWeek);
					}
					base.Invalidate();
					if (this.a != null)
					{
						if (this.SelectionStyle == CalendarSelectionStyle.Schedule)
						{
							this.f = this.a.MinDate;
							this.a.b = this.f;
							this.MaxDate = this.a.MaxDate;
							if (this.f > this.FirstMonth)
							{
								this.FirstMonth = this.f;
							}
						}
						this.a.OwnersChanged += this.e;
						this.a.CurrentOwnerChanged += this.e;
						this.a.DatesChanged += this.f;
						this.a.AppointmentAdded += this.a;
						this.a.AppointmentRemoved += this.b;
						this.a.AppointmentChanged += this.a;
						this.a.AppointmentsLoaded += this.d;
						this.a.DataSourceChanged += this.d;
						this.a.a(new EventHandler(this.d));
						this.a.c(new EventHandler(this.d));
						this.a.FilterApplied += this.d;
						this.a.MinDateChanged += this.g;
						this.a.MaxDateChanged += this.h;
						if (this.a == CalendarSelectionStyle.Schedule && !this.o)
						{
							DateTime[] array = new DateTime[this.a.Dates.Count];
							int num = 0;
							this.e = false;
							foreach (object obj in this.a.Dates)
							{
								DateTime dateTime = (DateTime)obj;
								array.SetValue(dateTime, num);
								num++;
							}
							if (array.Length > 0)
							{
								this.e(array[0]);
							}
							this.SelectedDates = array;
						}
						this.v();
					}
				}
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000B2A RID: 2858 RVA: 0x00055774 File Offset: 0x00053974
		[Browsable(false)]
		public Size MonthSize
		{
			get
			{
				if (this.c != null)
				{
					return this.c.a();
				}
				return Size.Empty;
			}
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x00055790 File Offset: 0x00053990
		private ScheduleDayOfWeek a(CalendarDayOfWeek A_1)
		{
			switch (this.b(A_1))
			{
			case DayOfWeek.Monday:
				return ScheduleDayOfWeek.Monday;
			case DayOfWeek.Tuesday:
				return ScheduleDayOfWeek.Tuesday;
			case DayOfWeek.Wednesday:
				return ScheduleDayOfWeek.Wednesday;
			case DayOfWeek.Thursday:
				return ScheduleDayOfWeek.Thursday;
			case DayOfWeek.Friday:
				return ScheduleDayOfWeek.Friday;
			case DayOfWeek.Saturday:
				return ScheduleDayOfWeek.Saturday;
			default:
				return ScheduleDayOfWeek.Sunday;
			}
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x000557DC File Offset: 0x000539DC
		private CalendarDayOfWeek a(ScheduleDayOfWeek A_1)
		{
			if (A_1 <= ScheduleDayOfWeek.Wednesday)
			{
				switch (A_1)
				{
				case ScheduleDayOfWeek.Monday:
					return CalendarDayOfWeek.Monday;
				case ScheduleDayOfWeek.Sunday | ScheduleDayOfWeek.Monday:
					break;
				case ScheduleDayOfWeek.Tuesday:
					return CalendarDayOfWeek.Tuesday;
				default:
					if (A_1 == ScheduleDayOfWeek.Wednesday)
					{
						return CalendarDayOfWeek.Wednesday;
					}
					break;
				}
			}
			else
			{
				if (A_1 == ScheduleDayOfWeek.Thursday)
				{
					return CalendarDayOfWeek.Thursday;
				}
				if (A_1 == ScheduleDayOfWeek.Friday)
				{
					return CalendarDayOfWeek.Friday;
				}
				if (A_1 == ScheduleDayOfWeek.Saturday)
				{
					return CalendarDayOfWeek.Saturday;
				}
			}
			return CalendarDayOfWeek.Sunday;
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x00055828 File Offset: 0x00053A28
		private void f()
		{
			this.a = new WorkingHoursSchema(this);
			Stream stream = new MemoryStream(JNSAQ.a());
			this.a = new Cursor(stream);
			stream.Close();
			stream.Dispose();
			this.c = new JNSAI(this.a);
			this.t();
			this.a = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
			if (this.c == null)
			{
				this.c = new Font(base.Font, FontStyle.Bold);
			}
			this.f = new ScheduleFormatStyle(this, PredefinedStyle.Header);
			this.d = new ScheduleFormatStyle(this, PredefinedStyle.None);
			this.a = new ScheduleFormatStyle(this, PredefinedStyle.Selected);
			this.c = new ScheduleFormatStyle(this, PredefinedStyle.SelectedInactive);
			this.i = new ScheduleFormatStyle(this, PredefinedStyle.None);
			this.e = new ScheduleFormatStyle(this, PredefinedStyle.None);
			this.h = new ScheduleFormatStyle(this, PredefinedStyle.None);
			this.b = new ScheduleFormatStyle(this, PredefinedStyle.Trailing);
			this.g = new ScheduleFormatStyle(this, PredefinedStyle.None);
			this.UseThemes = true;
			VisualStyleManager.Office2007DefaultChanged += this.c;
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x00055948 File Offset: 0x00053B48
		private void c(object A_1, EventArgs A_2)
		{
			this.n();
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x00055950 File Offset: 0x00053B50
		// (set) Token: 0x06000B30 RID: 2864 RVA: 0x000559B0 File Offset: 0x00053BB0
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
						return Control.DefaultFont;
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
				if (this.a == null || !this.a.Equals(value))
				{
					this.a = value;
					this.x();
					this.r();
					this.b(true);
					this.c(true);
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x000559EF File Offset: 0x00053BEF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHeaderFont()
		{
			return this.a != null;
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x000559FD File Offset: 0x00053BFD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHeaderFont()
		{
			this.HeaderFont = null;
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x00055A06 File Offset: 0x00053C06
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.c = new Font(base.Font, FontStyle.Bold);
			this.r();
			this.x();
			this.b(true);
			this.c(true);
			base.Invalidate();
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x00055A41 File Offset: 0x00053C41
		protected override void OnMouseLeave(EventArgs e)
		{
			base.OnMouseLeave(e);
			this.a(null);
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x00055A54 File Offset: 0x00053C54
		protected override void OnMouseUp(MouseEventArgs e)
		{
			try
			{
				base.OnMouseUp(e);
				JNSAI jnsai;
				try
				{
					jnsai = this.b(e.X, e.Y, true);
				}
				catch
				{
					this.c();
					this.d = false;
					this.q = false;
					return;
				}
				this.c();
				this.d = false;
				if (jnsai == null)
				{
					this.B();
					if (this.d.Length > 0)
					{
						DateTime dateTime = this.d[0];
						if (dateTime != DateTime.MinValue)
						{
							this.e(dateTime);
						}
					}
				}
				this.q = false;
			}
			catch
			{
			}
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x00055B04 File Offset: 0x00053D04
		private DateTime a(DateTime A_1)
		{
			int num = (int)this.b(this.FirstDayOfWeek);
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

		// Token: 0x06000B37 RID: 2871 RVA: 0x00055B4C File Offset: 0x00053D4C
		private DateTime b(DateTime A_1)
		{
			int num = (int)this.b(this.FirstDayOfWeek);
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

		// Token: 0x06000B38 RID: 2872 RVA: 0x00055B94 File Offset: 0x00053D94
		protected override void OnMouseMove(MouseEventArgs e)
		{
			base.OnMouseMove(e);
			JNSAI jnsai;
			JNSAI jnsai2;
			try
			{
				jnsai = this.b(e.X, e.Y);
				jnsai2 = this.b(e.X, e.Y, false);
			}
			catch
			{
				return;
			}
			if (jnsai2 != null)
			{
				if (jnsai2 != this.a)
				{
					this.a(jnsai2);
				}
			}
			else
			{
				this.a(null);
			}
			try
			{
				bool flag = false;
				if (this.SelectionStyle == CalendarSelectionStyle.Free || this.a == CalendarSelectionStyle.Schedule)
				{
					flag = true;
				}
				if (jnsai != null && flag)
				{
					JNSBD jnsbd = this.a(jnsai.c().Left - 2, e.Y, false);
					if (jnsbd != null && jnsbd.b())
					{
						this.b = new DateRange(jnsbd.a().AddDays(-6.0), jnsbd.a());
						this.c = true;
					}
				}
				else
				{
					this.c = false;
				}
				if (this.d)
				{
					JNSBD jnsbd2 = this.a(e.X, e.Y, true);
					if (jnsbd2 != null && jnsbd2.a() != this.b && jnsbd2.b())
					{
						switch (this.SelectionStyle)
						{
						case CalendarSelectionStyle.Range:
							this.SelectionRange = new DateRange(this.b, jnsbd2.a());
							break;
						case CalendarSelectionStyle.Free:
							if (Control.ModifierKeys == Keys.Control)
							{
								this.a(new DateRange(this.b, jnsbd2.a()), false);
							}
							else
							{
								this.a(new DateRange(this.b, jnsbd2.a()), true);
							}
							break;
						case CalendarSelectionStyle.Schedule:
							if (!this.q)
							{
								this.d(new DateRange(this.b, jnsbd2.a()));
							}
							else if (jnsbd2.a() > this.e.Start)
							{
								this.d(new DateRange(this.e.Start, this.b(jnsbd2.a())));
							}
							else
							{
								this.d(new DateRange(this.a(jnsbd2.a()), this.e.End));
							}
							break;
						}
					}
					else if (this.c && flag && !this.d.a() && this.b.Start != this.d.Start && this.b.End != this.d.End)
					{
						if (this.b.Start < this.d.Start)
						{
							if (this.SelectionStyle == CalendarSelectionStyle.Free)
							{
								this.a(new DateRange(this.b.Start, this.d.End), false);
							}
							else
							{
								this.d(new DateRange(this.b.Start, this.d.End));
							}
						}
						else if (this.SelectionStyle == CalendarSelectionStyle.Free)
						{
							this.a(new DateRange(this.d.Start, this.b.End), false);
						}
						else
						{
							this.d(new DateRange(this.d.Start, this.b.End));
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x00055F28 File Offset: 0x00054128
		public CalendarHitTest HitTest()
		{
			Point point = base.PointToClient(Cursor.Position);
			return this.HitTest(point.X, point.Y);
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x00055F55 File Offset: 0x00054155
		public CalendarHitTest HitTest(Point pt)
		{
			return this.HitTest(pt.X, pt.Y);
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x00055F6C File Offset: 0x0005416C
		public CalendarHitTest HitTest(int x, int y)
		{
			for (int i = 0; i < 2; i++)
			{
				if (this.a[i].Contains(x, y))
				{
					return CalendarHitTest.ScrollButton;
				}
			}
			JNSAI jnsai = this.b(x, y, true);
			if (jnsai != null)
			{
				return CalendarHitTest.Header;
			}
			JNSBD jnsbd = this.a(x, y, true);
			if (jnsbd != null)
			{
				return CalendarHitTest.Day;
			}
			jnsai = this.b(x, y);
			if (jnsai != null)
			{
				return CalendarHitTest.WeekNumber;
			}
			return CalendarHitTest.None;
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x00055FCC File Offset: 0x000541CC
		protected override void OnMouseDown(MouseEventArgs e)
		{
			base.OnMouseDown(e);
			try
			{
				if (e.Button == MouseButtons.Left)
				{
					if (this.k)
					{
						JNSW.a(this);
					}
					for (int i = 0; i < 2; i++)
					{
						if (this.a[i].Contains(e.X, e.Y))
						{
							int num = this.i;
							if (i == 0)
							{
								this.h = -this.i;
							}
							else
							{
								this.h = this.i;
							}
							this.FirstMonth = this.a.AddMonths(this.h);
							this.a(false, SystemInformation.DoubleClickTime);
							return;
						}
					}
					JNSAI jnsai = this.b(e.X, e.Y, true);
					if (jnsai != null && this.g)
					{
						this.b(jnsai);
						base.Update();
						this.j = jnsai.a();
						Rectangle rectangle = jnsai.a();
						rectangle.Width -= this.a.Width / 2;
						rectangle.Inflate(-12, -1);
						Point a_ = rectangle.Location;
						a_ = base.PointToScreen(a_);
						this.a.BackColor = this.d();
						Color foreColor = this.DaysFormatStyle.ForeColor;
						if (foreColor.IsEmpty)
						{
							foreColor = this.e();
						}
						this.a.ForeColor = foreColor;
						this.a.Font = this.Font;
						this.a.a(new DateTime(jnsai.c(), jnsai.b(), 1));
						this.a.a = this.a;
						if (this.l())
						{
							if (this.p())
							{
								this.a.a = this.h().m;
								this.a.b();
								this.a = null;
							}
							else if (this.m() == null)
							{
								this.a.a = SystemColors.ControlDark;
							}
							else
							{
								this.a.a = this.m().ControlDarkColor;
							}
						}
						else
						{
							this.a.a = this.a.BackColor;
						}
						this.a.a(a_, rectangle.Size, (DateTime)this.a.b());
					}
					else
					{
						JNSBD jnsbd = this.a(e.X, e.Y, true);
						if (jnsbd != null && jnsbd.b())
						{
							this.h(jnsbd.a());
							this.e = false;
							switch (this.a)
							{
							case CalendarSelectionStyle.Single:
								this.CurrentDate = jnsbd.a();
								break;
							case CalendarSelectionStyle.Range:
								if (Control.ModifierKeys == Keys.Shift)
								{
									this.d = true;
									this.SelectionRange = new DateRange(jnsbd.a(), this.b);
								}
								else
								{
									this.b = jnsbd.a();
									this.SelectionRange = new DateRange(jnsbd.a(), jnsbd.a());
									this.d = true;
								}
								break;
							case CalendarSelectionStyle.Free:
								if (!this.d.a())
								{
									this.d = new DateRange(DateTime.MinValue, DateTime.MinValue);
								}
								if (Control.ModifierKeys == Keys.Control)
								{
									this.d = true;
									if (this.a.Contains(jnsbd.a()))
									{
										this.b = jnsbd.a();
										jnsbd.e(false);
										this.a.Remove(jnsbd.a());
									}
									else if (this.a.Count < this.k)
									{
										this.b = jnsbd.a();
										jnsbd.e(true);
										this.a.Add(jnsbd.a());
									}
									else
									{
										this.h(this.b);
									}
									base.Invalidate(jnsbd.a());
								}
								else if (Control.ModifierKeys == Keys.Shift)
								{
									this.G();
									this.a(new DateRange(this.b, jnsbd.a()), true);
								}
								else
								{
									this.G();
									this.b = jnsbd.a();
									jnsbd.e(true);
									this.a.Add(jnsbd.a());
									base.Invalidate(jnsbd.a());
									this.d = true;
								}
								break;
							case CalendarSelectionStyle.Schedule:
								if (!this.d.a())
								{
									this.d = new DateRange(DateTime.MinValue, DateTime.MinValue);
								}
								if (Control.ModifierKeys == Keys.Control)
								{
									if (this.a.Count <= 14 && this.a.Count > 1 && this.a.Contains(jnsbd.a()))
									{
										jnsbd.e(false);
										this.a.Remove(jnsbd.a());
										base.Invalidate(jnsbd.a());
									}
									else if (this.a.Count < 14)
									{
										this.b = jnsbd.a();
										this.d = true;
										jnsbd.e(true);
										if (!this.a.Contains(jnsbd.a()))
										{
											this.a.Add(jnsbd.a());
										}
										base.Invalidate(jnsbd.a());
									}
								}
								else if (Control.ModifierKeys == Keys.Shift && this.b != DateTime.MinValue)
								{
									JNSBD jnsbd2 = jnsbd;
									if (jnsbd.a() > this.b)
									{
										int num2 = this.a(this.b, jnsbd.a());
										if (num2 > 14)
										{
											jnsbd2 = this.f(jnsbd.a().AddDays((double)(14 - num2)));
										}
										DateRange a_2 = new DateRange(this.b, jnsbd2.a());
										if (a_2.Start != this.d.Start || a_2.End != this.d.End)
										{
											this.G();
											this.a(a_2, true);
										}
									}
									else
									{
										int num2 = this.a(jnsbd.a(), this.b);
										if (num2 > 14)
										{
											jnsbd2 = this.f(jnsbd.a().AddDays((double)(num2 - 14)));
										}
										DateRange a_2 = new DateRange(jnsbd2.a(), this.b);
										if (a_2.Start != this.d.Start || a_2.End != this.d.End)
										{
											this.G();
											this.a(a_2, true);
										}
									}
								}
								else
								{
									this.G();
									this.q = false;
									this.b = jnsbd.a();
									jnsbd.e(true);
									this.a.Add(jnsbd.a());
									base.Invalidate(jnsbd.a());
									this.d = true;
								}
								break;
							}
						}
						else if (this.c)
						{
							this.d = this.b.Start;
							this.g();
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x00056750 File Offset: 0x00054950
		private void g()
		{
			this.d = true;
			this.e = true;
			if (this.SelectionStyle != CalendarSelectionStyle.Free || Control.ModifierKeys != Keys.Control)
			{
				if (this.e.a())
				{
					this.e = new DateRange(this.b, this.b);
				}
				if (this.b.Start != this.d.Start || this.b.End != this.d.End)
				{
					if (Control.ModifierKeys == Keys.Shift)
					{
						if (this.e.Start < this.b.Start)
						{
							this.d(new DateRange(this.e.Start, this.b.End));
							return;
						}
						this.d(new DateRange(this.b.Start, this.e.End));
						return;
					}
					else
					{
						this.G();
						this.b = this.b.Start;
						this.e = this.b;
						this.a(this.b, false);
					}
				}
				return;
			}
			this.b = this.b.Start;
			this.e = this.b;
			if (this.b(this.b))
			{
				this.c(this.b);
				return;
			}
			if (this.a.Count <= this.k - 7)
			{
				this.a(this.b, false);
			}
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x000568DC File Offset: 0x00054ADC
		internal JNSBD a(int A_1, int A_2, bool A_3)
		{
			JNSBD result;
			try
			{
				JNSAI jnsai = this.a(A_1, A_2);
				if (jnsai == null)
				{
					result = null;
				}
				else
				{
					result = jnsai.a(A_1, A_2, A_3);
				}
			}
			catch (Exception)
			{
				result = null;
			}
			return result;
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000B3F RID: 2879 RVA: 0x0005691C File Offset: 0x00054B1C
		// (set) Token: 0x06000B40 RID: 2880 RVA: 0x00056924 File Offset: 0x00054B24
		[DefaultValue(Appearance.Light3D)]
		[Description("Determines the appearance of the headers in the Calendar")]
		public Appearance HeaderAppearance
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

		// Token: 0x06000B41 RID: 2881 RVA: 0x0005693C File Offset: 0x00054B3C
		protected override void OnDragLeave(EventArgs e)
		{
			base.OnDragLeave(e);
			if (this.a != null)
			{
				Rectangle rc = this.a.a();
				rc.Inflate(1, 1);
				base.Invalidate(rc);
				this.a = null;
			}
			this.c();
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x00056984 File Offset: 0x00054B84
		protected override void OnDragOver(DragEventArgs e)
		{
			base.OnDragOver(e);
			if (this.a != null && this.a.a == DragType.Move && (e.Data.GetDataPresent(typeof(ScheduleAppointment)) || e.Data.GetDataPresent(typeof(AppointmentDragHelper))))
			{
				Point point = new Point(e.X, e.Y);
				point = base.PointToClient(point);
				JNSBD jnsbd = this.a(point.X, point.Y, true);
				if (this.a != null && this.a != jnsbd)
				{
					Rectangle rc = this.a.a();
					rc.Inflate(1, 1);
					base.Invalidate(rc);
					base.Update();
				}
				if (jnsbd != null && jnsbd.c() && jnsbd.b())
				{
					Graphics graphics = base.CreateGraphics();
					if (this.a.b && Control.ModifierKeys == Keys.Control)
					{
						e.Effect = DragDropEffects.Copy;
					}
					else
					{
						e.Effect = DragDropEffects.Move;
					}
					this.a = jnsbd;
					Pen pen = new Pen(this.SelectedFormatStyle.BackColor);
					JNSW.a(graphics, pen, jnsbd.a());
					pen.Dispose();
					graphics.Dispose();
				}
				else
				{
					for (int i = 0; i < 2; i++)
					{
						if (this.a[i].Contains(point.X, point.Y))
						{
							int num = this.i;
							if (i == 0)
							{
								this.h = -this.i;
							}
							else
							{
								this.h = this.i;
							}
							if (this.a == null)
							{
								this.a(true, 200);
							}
							e.Effect = DragDropEffects.None;
							this.a.d = true;
							return;
						}
					}
					e.Effect = DragDropEffects.None;
				}
				this.c();
			}
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x00056B57 File Offset: 0x00054D57
		protected override void OnLostFocus(EventArgs e)
		{
			if (this.a.a)
			{
				this.a.a(false);
			}
			base.OnLostFocus(e);
			base.Invalidate();
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x00056B7F File Offset: 0x00054D7F
		protected override void OnGotFocus(EventArgs e)
		{
			base.OnGotFocus(e);
			base.Invalidate();
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x00056B90 File Offset: 0x00054D90
		protected override void OnDragDrop(DragEventArgs e)
		{
			base.OnDragDrop(e);
			if (this.a != null && this.a.a == DragType.Move && (e.Data.GetDataPresent(typeof(ScheduleAppointment)) || e.Data.GetDataPresent(typeof(AppointmentDragHelper))) && this.a != null)
			{
				ArrayList arrayList = new ArrayList();
				foreach (object obj in this.a.SelectedAppointments)
				{
					ScheduleAppointment value = (ScheduleAppointment)obj;
					arrayList.Add(value);
				}
				this.a.f = true;
				ScheduleAppointment scheduleAppointment = null;
				if (e.Data.GetDataPresent(typeof(ScheduleAppointment)))
				{
					scheduleAppointment = (ScheduleAppointment)e.Data.GetData(typeof(ScheduleAppointment));
				}
				else if (e.Data.GetDataPresent(typeof(AppointmentDragHelper)))
				{
					scheduleAppointment = ((AppointmentDragHelper)e.Data.GetData(typeof(AppointmentDragHelper))).Appointment;
				}
				if (scheduleAppointment != null && (scheduleAppointment.StartTime.Date != this.a.a() || this.a.b))
				{
					int num = (int)this.a.a().Subtract(scheduleAppointment.StartTime.Date).TotalDays;
					if (!this.a.b || Control.ModifierKeys != Keys.Control)
					{
						foreach (object obj2 in arrayList)
						{
							ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj2;
							bool flag = !this.a.Appointments.Contains(scheduleAppointment2);
							DateTime startTime = scheduleAppointment2.StartTime.AddDays((double)num);
							DateTime endTime = startTime.Add(scheduleAppointment2.Duration);
							scheduleAppointment2.Move(startTime, endTime);
							if (scheduleAppointment2.a != RecurrenceState.Exception && flag)
							{
								this.a.Appointments.Add(scheduleAppointment2);
							}
						}
						this.a.@as();
					}
					else if (this.a.a != null)
					{
						foreach (object obj3 in this.a.a)
						{
							ScheduleAppointment scheduleAppointment3 = (ScheduleAppointment)obj3;
							DateTime startTime2 = scheduleAppointment3.StartTime.AddDays((double)num);
							DateTime endTime2 = startTime2.Add(scheduleAppointment3.Duration);
							scheduleAppointment3.Move(startTime2, endTime2);
							if (scheduleAppointment3.a != RecurrenceState.Exception && !this.a.Appointments.Contains(scheduleAppointment3))
							{
								this.a.Appointments.Add(scheduleAppointment3);
							}
						}
						this.a.a = false;
					}
					if (!this.a.Dates.Contains(this.a.a()))
					{
						if (!this.a.ap())
						{
							this.a.EnsureVisible(this.a.a().Date.Add(this.a.b.StartTime.TimeOfDay));
						}
						else
						{
							ScheduleAppointmentOwner owner = this.a.a(this.a.b.Owner);
							this.a.EnsureVisible(this.a.a().Date.Add(this.a.b.StartTime.TimeOfDay), owner);
						}
					}
				}
				this.a.n = true;
				this.a.@as();
				Rectangle rc = this.a.a();
				rc.Inflate(1, 1);
				base.Invalidate(rc);
			}
			this.c();
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x00056FE4 File Offset: 0x000551E4
		internal void a(Graphics A_1)
		{
			Rectangle a_ = base.ClientRectangle;
			if (!this.i || this.a == BorderStyle.None)
			{
				ScrollBarStyle scrollBarStyle = new ScrollBarStyle(null);
				scrollBarStyle.ControlColor = this.d();
				JNSW.a(A_1, scrollBarStyle, a_, this.q());
				scrollBarStyle.j();
				return;
			}
			if (this.l())
			{
				Pen pen = new Pen(this.h().m);
				a_ = JNSW.a(A_1, pen, a_);
				pen.Dispose();
				return;
			}
			a_ = JNSW.a(A_1, this.h().a(), a_);
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x00057074 File Offset: 0x00055274
		private void a(JNSAI A_1)
		{
			if (this.i || this.a == Appearance.PopUp)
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

		// Token: 0x06000B48 RID: 2888 RVA: 0x000570E4 File Offset: 0x000552E4
		private void b(JNSAI A_1)
		{
			if (this.i)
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

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x0005714A File Offset: 0x0005534A
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x00057154 File Offset: 0x00055354
		[Description("Indicates the default percentage of the BlendColor to use.")]
		[DefaultValue(0f)]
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

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x000571A1 File Offset: 0x000553A1
		// (set) Token: 0x06000B4C RID: 2892 RVA: 0x000571D0 File Offset: 0x000553D0
		[Description("The color that blends with the BackColor and BackColorGradient properties of the ScheduleFormatStyle and ScheduleFormatStyle when its Blend property is not zero.")]
		public Color BlendColor
		{
			get
			{
				if (!this.a.IsEmpty)
				{
					return this.a;
				}
				if (this.m() != null)
				{
					return this.m().WindowColor;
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

		// Token: 0x06000B4D RID: 2893 RVA: 0x000571F8 File Offset: 0x000553F8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBlendColor()
		{
			this.BlendColor = Color.Empty;
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x00057205 File Offset: 0x00055405
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBlendColor()
		{
			return !this.a.IsEmpty;
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x00057218 File Offset: 0x00055418
		protected override void OnPaint(PaintEventArgs e)
		{
			try
			{
				Graphics graphics = e.Graphics;
				if (this.UseThemes && JNSAV.a(this.l()))
				{
					this.a(true);
				}
				else
				{
					this.a(false);
				}
				this.b(false);
				this.a = new SolidBrush(this.d());
				ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.h);
				ScheduleFormatStyle scheduleFormatStyle2 = scheduleFormatStyle.a(this.i);
				ScheduleFormatStyle scheduleFormatStyle3 = new ScheduleFormatStyle(this.f);
				graphics.FillRectangle(this.a, e.ClipRectangle);
				if (this.BackgroundImage != null)
				{
					switch (this.a)
					{
					case ImageDrawMode.Stretched:
						JNSW.c(graphics, this.BackgroundImage, this.a, e.ClipRectangle);
						break;
					case ImageDrawMode.Tiled:
						JNSW.a(graphics, this.BackgroundImage, this.a, e.ClipRectangle);
						break;
					case ImageDrawMode.Centered:
						JNSW.b(graphics, this.BackgroundImage, this.a, e.ClipRectangle);
						break;
					}
				}
				if (this.WatermarkImage.Image != null)
				{
					this.a.a(graphics, this.a);
				}
				if (this.f == 0 || this.g == 0)
				{
					Rectangle rect = this.a;
					graphics.FillRectangle(this.a, rect);
				}
				else
				{
					for (int i = 0; i < this.g; i++)
					{
						for (int j = 0; j < this.f; j++)
						{
							JNSAI jnsai = this.a[i, j];
							Rectangle rectangle = new Rectangle(jnsai.b().Left, jnsai.a().Bottom, jnsai.a().Width, jnsai.a().Height);
							Brush brush = this.a(jnsai, rectangle, scheduleFormatStyle, scheduleFormatStyle2);
							if (brush != null)
							{
								graphics.FillRectangle(brush, rectangle);
							}
							if (this.l())
							{
								if (this.i)
								{
									Rectangle rect2 = jnsai.a();
									if (this.f > 1)
									{
										rect2.Width--;
										if (j > 0)
										{
											rect2.X++;
										}
									}
									Brush brush2 = new SolidBrush(this.h().h);
									graphics.FillRectangle(brush2, rect2);
									brush2.Dispose();
								}
								else
								{
									Brush brush3 = this.HeadersFormatStyle.a(jnsai.a());
									Rectangle rect3 = jnsai.a();
									if (this.f > 1)
									{
										rect3.Width--;
										if (j > 0)
										{
											rect3.X++;
										}
									}
									graphics.FillRectangle(brush3, rect3);
									this.HeadersFormatStyle.c();
								}
							}
							else if (this.i)
							{
								this.h().a(graphics, jnsai.a(), jnsai.a(), jnsai.b(), VisualStyle.Standard, BorderFlags.None, false);
							}
							else
							{
								this.a(graphics, jnsai.a(), scheduleFormatStyle3, jnsai.a());
							}
							if (i == 0)
							{
								this.a(graphics, -1, this.a[0], scheduleFormatStyle3);
								this.a(graphics, 1, this.a[1], scheduleFormatStyle3);
							}
							this.a(graphics, jnsai, jnsai.a(), scheduleFormatStyle3);
							this.a(graphics, jnsai, graphics.ClipBounds);
						}
					}
				}
				this.a(e.Graphics);
				this.i();
				scheduleFormatStyle2.c();
				scheduleFormatStyle.c();
				scheduleFormatStyle3.c();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x000575C8 File Offset: 0x000557C8
		private Brush a(JNSAI A_1, Rectangle A_2, ScheduleFormatStyle A_3, ScheduleFormatStyle A_4)
		{
			A_2.Inflate(1, 0);
			if (A_1.b() % 2 != 0)
			{
				return A_4.a(A_2);
			}
			return A_3.a(A_2);
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x000575ED File Offset: 0x000557ED
		private JNSV h()
		{
			if ((this.i || this.VisualStyle == VisualStyle.Office2007) && this.a == null)
			{
				this.a = new JNSV(this.VisualStyle, this.Office2007ColorScheme, this.Office2007CustomColor);
			}
			return this.a;
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0005762B File Offset: 0x0005582B
		private void i()
		{
			if (this.a != null)
			{
				this.a.b();
				this.a = null;
			}
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x00057664 File Offset: 0x00055864
		private JNSAI b(int A_1, int A_2, bool A_3)
		{
			int num = this.g * this.f;
			if ((long)num == this.a.LongLength && this.a != null && this.a.Length > 0)
			{
				for (int i = 0; i < this.g; i++)
				{
					for (int j = 0; j < this.f; j++)
					{
						JNSAI jnsai = this.a[i, j];
						Rectangle rectangle = jnsai.a();
						if (A_3)
						{
							rectangle.Inflate(-12, -1);
						}
						if (rectangle.Contains(A_1, A_2))
						{
							return jnsai;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x000576F8 File Offset: 0x000558F8
		private JNSAI a(int A_1, int A_2)
		{
			JNSAI result;
			try
			{
				for (int i = 0; i < this.g; i++)
				{
					for (int j = 0; j < this.f; j++)
					{
						JNSAI jnsai = this.a[i, j];
						if (jnsai.a(A_1, A_2, false) != null)
						{
							return jnsai;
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

		// Token: 0x06000B55 RID: 2901 RVA: 0x00057760 File Offset: 0x00055960
		private JNSAI b(int A_1, int A_2)
		{
			JNSAI result;
			try
			{
				int num = this.g * this.f;
				if (this.a != null && this.a.LongLength == (long)num)
				{
					for (int i = 0; i < this.g; i++)
					{
						for (int j = 0; j < this.f; j++)
						{
							JNSAI jnsai = this.a[i, j];
							if (jnsai.b().Contains(A_1, A_2))
							{
								return jnsai;
							}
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

		// Token: 0x06000B56 RID: 2902 RVA: 0x000577F8 File Offset: 0x000559F8
		private Font j()
		{
			if (this.b == null)
			{
				this.b = new Font(this.Font.FontFamily, this.Font.SizeInPoints - 2f);
			}
			return this.b;
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x0005782F File Offset: 0x00055A2F
		// (set) Token: 0x06000B58 RID: 2904 RVA: 0x00057837 File Offset: 0x00055A37
		[DefaultValue(CalendarWeekRule.FirstDay)]
		[Localizable(true)]
		[Description("Specifies which rule is used to determine the first calendar week of the year.")]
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

		// Token: 0x06000B59 RID: 2905 RVA: 0x00057850 File Offset: 0x00055A50
		private ScheduleFormatStyle a(JNSBD A_1, ScheduleFormatStyle A_2, bool A_3)
		{
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(A_2);
			if (A_3)
			{
				if (base.ContainsFocus || this.a == HideSelection.Highlight)
				{
					scheduleFormatStyle = scheduleFormatStyle.a(this.a);
				}
				else if (this.a == HideSelection.HighlightInactive)
				{
					scheduleFormatStyle = scheduleFormatStyle.a(this.c);
				}
			}
			if (A_1.a() || !A_1.b())
			{
				scheduleFormatStyle = scheduleFormatStyle.a(this.b);
			}
			return scheduleFormatStyle;
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x000578BC File Offset: 0x00055ABC
		private void a(Graphics A_1, JNSAI A_2, RectangleF A_3)
		{
			DayOfWeek firstDayOfWeek = this.b(this.FirstDayOfWeek);
			JNSA jnsa = new JNSA(!this.UseCompatibleTextRendering);
			jnsa.b(StringAlignment.Center);
			jnsa.b(true);
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.d);
			if (A_2.b() % 2 != 0)
			{
				scheduleFormatStyle = scheduleFormatStyle.a(this.e);
			}
			ScheduleFormatStyle scheduleFormatStyle2 = scheduleFormatStyle.a(this.g);
			if (this.l())
			{
				if (this.a != null)
				{
					this.a = new Pen(this.a.l);
				}
				else
				{
					this.a = new Pen(SystemColors.ControlDark);
				}
			}
			else
			{
				this.a = new Pen(ControlPaint.Dark(this.HeadersFormatStyle.BackColor, 0f));
			}
			DateTimeFormatInfo currentInfo = DateTimeFormatInfo.CurrentInfo;
			Font a_ = scheduleFormatStyle2.a(base.Font);
			Color a_2 = scheduleFormatStyle2.a(this.e());
			jnsa.a(StringAlignment.Center);
			for (int i = 0; i < 7; i++)
			{
				JNSBD jnsbd = A_2.a(i);
				Rectangle rectangle = jnsbd.a();
				rectangle.Height--;
				A_1.DrawLine(this.a, rectangle.Left, rectangle.Bottom, rectangle.Right, rectangle.Bottom);
				Brush brush = scheduleFormatStyle2.a(rectangle);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle);
				}
				rectangle.X += 2;
				jnsa.a(A_1, this.a[i], rectangle, a_, a_2);
			}
			jnsa.a(StringAlignment.Far);
			Rectangle rectangle2 = Rectangle.Empty;
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < 7; j++)
				{
					JNSBD jnsbd = A_2.a(i, j);
					if (!RectangleF.Intersect(A_3, jnsbd.a()).IsEmpty)
					{
						bool flag;
						if (this.a == CalendarSelectionStyle.Single)
						{
							flag = (jnsbd.a() == this.c && jnsbd.c());
						}
						else
						{
							flag = jnsbd.e();
						}
						ScheduleFormatStyle scheduleFormatStyle3 = new ScheduleFormatStyle(scheduleFormatStyle);
						if (jnsbd.c() && jnsbd.a() != null)
						{
							scheduleFormatStyle3 = scheduleFormatStyle3.a(jnsbd.a());
						}
						if (flag && this.l() && this.a != null)
						{
							flag = false;
							scheduleFormatStyle3 = this.a(jnsbd, scheduleFormatStyle3, flag);
							scheduleFormatStyle3.BackColor = this.a.g;
						}
						else
						{
							scheduleFormatStyle3 = this.a(jnsbd, scheduleFormatStyle3, flag);
						}
						Brush brush2 = scheduleFormatStyle3.a(jnsbd.a());
						Rectangle rectangle = jnsbd.a();
						if (brush2 != null)
						{
							A_1.FillRectangle(brush2, rectangle);
						}
						if (jnsbd.c())
						{
							Font font2;
							if (jnsbd.d())
							{
								Font font = scheduleFormatStyle3.a(this.Font);
								font2 = new Font(font, font.Style | FontStyle.Bold);
							}
							else
							{
								font2 = scheduleFormatStyle3.a(this.Font);
							}
							if (this.m && jnsbd.a() == DateTime.Today)
							{
								rectangle2 = rectangle;
							}
							if (!this.UseCompatibleTextRendering)
							{
								rectangle.Width -= 2;
							}
							jnsa.a(A_1, jnsbd.a(), rectangle, font2, scheduleFormatStyle3.a(this.e()));
							if (jnsbd.d())
							{
								font2.Dispose();
							}
						}
						scheduleFormatStyle3.c();
					}
				}
				if (this.f)
				{
					JNSBD jnsbd = A_2.a(i, 6);
					DateTime time = jnsbd.a();
					int y;
					if (jnsbd.c() || A_2.a(i, 0).c())
					{
						int weekOfYear = currentInfo.Calendar.GetWeekOfYear(time, this.a, firstDayOfWeek);
						Rectangle a_3 = jnsbd.a();
						a_3.X = A_2.b().X;
						if (!this.UseCompatibleTextRendering)
						{
							a_3.Width -= 2;
						}
						jnsa.a(A_1, weekOfYear.ToString(Application.CurrentCulture), a_3, this.j(), a_2);
						y = jnsbd.a().Bottom - 3;
					}
					else
					{
						y = jnsbd.a().Top;
					}
					int bottom = A_2.a(0).a().Bottom;
					int left = A_2.a(0).a().Left;
					A_1.DrawLine(this.a, left, bottom, left, y);
				}
				if (!rectangle2.IsEmpty)
				{
					Pen pen;
					if (this.l() && this.a != null)
					{
						pen = new Pen(this.a.k);
					}
					else
					{
						pen = new Pen(this.c);
					}
					A_1.DrawRectangle(pen, rectangle2.Left, rectangle2.Top, rectangle2.Width - 1, rectangle2.Height - 1);
					pen.Dispose();
				}
			}
			scheduleFormatStyle.c();
			this.a.Dispose();
			this.a = null;
			jnsa.c();
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x00057DB8 File Offset: 0x00055FB8
		// (set) Token: 0x06000B5C RID: 2908 RVA: 0x00057DC0 File Offset: 0x00055FC0
		[Localizable(true)]
		[Description("Indicates whether the Calendar control displays week numbers (1-52) to the left of each row of days.")]
		[DefaultValue(false)]
		public bool WeekNumbers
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
					this.r();
					this.x();
					this.b(false);
					this.c(true);
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x00057DF4 File Offset: 0x00055FF4
		protected override void OnResize(EventArgs e)
		{
			try
			{
				base.OnResize(e);
				if (!(base.Size == Size.Empty))
				{
					if (this.c == null || this.c.a().Width == 0 || this.c.a().Height == 0)
					{
						this.r();
					}
					this.x();
					this.a = base.ClientRectangle;
					this.a.Inflate(-this.a.Width / 2, -this.a.Height / 2);
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00057EA4 File Offset: 0x000560A4
		protected override void OnVisibleChanged(EventArgs e)
		{
			base.OnVisibleChanged(e);
			if (base.Visible)
			{
				this.b(true);
				this.x();
				this.r();
			}
		}

		// Token: 0x06000B5F RID: 2911 RVA: 0x00057EC8 File Offset: 0x000560C8
		private void a(Graphics A_1, int A_2, Rectangle A_3, ScheduleFormatStyle A_4)
		{
			Color color = A_4.ForeColor;
			if (this.VisualStyle == VisualStyle.Office2007)
			{
				color = this.h().q;
			}
			if (color == Color.Empty)
			{
				color = this.e();
			}
			if (this.i && !this.l())
			{
				Bitmap bitmap;
				if (A_2 == -1)
				{
					bitmap = JNSW.a(JNSAQ.c());
				}
				else
				{
					bitmap = JNSW.a(JNSAQ.g());
				}
				if (bitmap != null)
				{
					this.h().a(A_1, bitmap, A_3, color);
					return;
				}
			}
			else
			{
				Pen pen = new Pen(color);
				Point point;
				if (A_2 == -1)
				{
					point = new Point(A_3.Left + 6, A_3.Top + (A_3.Height - 9) / 2 + 4);
				}
				else
				{
					point = new Point(A_3.Right - 6, A_3.Top + (A_3.Height - 9) / 2 + 4);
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

		// Token: 0x06000B60 RID: 2912 RVA: 0x00058004 File Offset: 0x00056204
		private void k()
		{
			Office2007ControlRenderer a_ = null;
			if (this.VisualStyle == VisualStyle.Office2007)
			{
				a_ = Office2007SchemeInformation.GetControlRenderer(JNSW.a(this.Office2007ColorScheme), this.Office2007CustomColor);
			}
			this.HeadersFormatStyle.a(this.VisualStyle, this.m(), this.Office2007ColorScheme, this.Office2007CustomColor, a_);
			this.SelectedFormatStyle.a(this.VisualStyle, this.m(), this.Office2007ColorScheme, this.Office2007CustomColor, a_);
			this.SelectedInactiveFormatStyle.a(this.VisualStyle, this.m(), this.Office2007ColorScheme, this.Office2007CustomColor, a_);
			this.TrailingFormatStyle.a(this.VisualStyle, this.m(), this.Office2007ColorScheme, this.Office2007CustomColor, a_);
		}

		// Token: 0x06000B61 RID: 2913 RVA: 0x000580C3 File Offset: 0x000562C3
		internal bool l()
		{
			return this.VisualStyle == VisualStyle.Office2003 || this.VisualStyle == VisualStyle.VS2005 || this.VisualStyle == VisualStyle.Office2007;
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x000580E4 File Offset: 0x000562E4
		// (set) Token: 0x06000B63 RID: 2915 RVA: 0x00058130 File Offset: 0x00056330
		[Description("Specifies the the appearance for the Calendar control.")]
		public VisualStyle VisualStyle
		{
			get
			{
				if (this.m() == null)
				{
					return this.a;
				}
				if (this.m().VisualStyle == Janus.Windows.Common.VisualStyle.Standard)
				{
					return VisualStyle.Standard;
				}
				if (this.m().VisualStyle == Janus.Windows.Common.VisualStyle.VS2005)
				{
					return VisualStyle.VS2005;
				}
				if (this.m().VisualStyle == Janus.Windows.Common.VisualStyle.Office2007)
				{
					return VisualStyle.Office2007;
				}
				return VisualStyle.Office2003;
			}
			set
			{
				if (!Enum.IsDefined(typeof(VisualStyle), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == VisualStyle.Default)
				{
					value = VisualStyle.Standard;
				}
				if (this.a != value)
				{
					this.a = value;
					this.k();
					Size size = this.a;
					this.w();
					base.ClientRectangle.Inflate(new Size(this.a.Width - size.Width, this.a.Height - size.Height));
					this.x();
					this.r();
					this.b(true);
					this.c(true);
				}
			}
		}

		// Token: 0x06000B64 RID: 2916 RVA: 0x000581D6 File Offset: 0x000563D6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeVisualStyle()
		{
			return this.a != VisualStyle.Standard;
		}

		// Token: 0x06000B65 RID: 2917 RVA: 0x000581E4 File Offset: 0x000563E4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetVisualStyle()
		{
			this.VisualStyle = VisualStyle.Standard;
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000B66 RID: 2918 RVA: 0x000581ED File Offset: 0x000563ED
		// (set) Token: 0x06000B67 RID: 2919 RVA: 0x000581F8 File Offset: 0x000563F8
		[DefaultValue(null)]
		[Description("Represents the VisualStyleManager that defines the appearance of the control.")]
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
					this.n();
				}
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000B68 RID: 2920 RVA: 0x00058259 File Offset: 0x00056459
		// (set) Token: 0x06000B69 RID: 2921 RVA: 0x0005827A File Offset: 0x0005647A
		[Localizable(false)]
		[DefaultValue(Office2007ColorScheme.Default)]
		[Description("Specifies the color scheme used when VisualStyle of the control is Office2007.")]
		public Office2007ColorScheme Office2007ColorScheme
		{
			get
			{
				if (this.a != null)
				{
					return JNSW.a(this.a.Office2007ColorScheme);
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
					this.n();
				}
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x000582AF File Offset: 0x000564AF
		// (set) Token: 0x06000B6B RID: 2923 RVA: 0x000582CB File Offset: 0x000564CB
		[Description("Represents the base color used to paint the control when the Office2007ColorScheme property is set to Custom.")]
		public Color Office2007CustomColor
		{
			get
			{
				if (this.m() != null)
				{
					return this.m().Office2007CustomColor;
				}
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					this.n();
				}
			}
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x000582E8 File Offset: 0x000564E8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeOffice2007CustomColor()
		{
			return !this.b.IsEmpty;
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x000582F8 File Offset: 0x000564F8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetOffice2007CustomColor()
		{
			this.Office2007CustomColor = Color.Empty;
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000B6E RID: 2926 RVA: 0x00058305 File Offset: 0x00056505
		// (set) Token: 0x06000B6F RID: 2927 RVA: 0x0005830D File Offset: 0x0005650D
		[Description("Indicates the name of the ColorScheme in the VisualStyleManager that defines the appearance of the control.")]
		[Editor(typeof(ColorSchemeEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[TypeConverter(typeof(ColorSchemeConverter))]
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
					this.n();
				}
			}
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0005832A File Offset: 0x0005652A
		internal JanusColorScheme m()
		{
			return this.a;
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x00058332 File Offset: 0x00056532
		internal void a(JanusColorScheme A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0005833C File Offset: 0x0005653C
		private void n()
		{
			this.a(this.o());
			this.k();
			Size size = this.a;
			this.w();
			base.ClientRectangle.Inflate(new Size(this.a.Width - size.Width, this.a.Height - size.Height));
			this.x();
			this.r();
			this.b(true);
			this.c(true);
			base.Invalidate();
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x000583C1 File Offset: 0x000565C1
		internal JanusColorScheme o()
		{
			if (this.a != null)
			{
				return this.a.ColorSchemes[this.a];
			}
			return null;
		}

		// Token: 0x06000B74 RID: 2932 RVA: 0x000583E3 File Offset: 0x000565E3
		private void a(object A_1, ColorSchemeChangedEventArgs A_2)
		{
			if (A_2.ColorScheme == null || A_2.ColorScheme == this.o())
			{
				this.n();
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000B75 RID: 2933 RVA: 0x00058401 File Offset: 0x00056601
		// (set) Token: 0x06000B76 RID: 2934 RVA: 0x00058409 File Offset: 0x00056609
		[DefaultValue(true)]
		[Description("Specifying whether a window with a list of months is displayed when the user clicks on the month header")]
		public bool UseMonthSelector
		{
			get
			{
				return this.g;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x00058412 File Offset: 0x00056612
		// (set) Token: 0x06000B78 RID: 2936 RVA: 0x00058434 File Offset: 0x00056634
		[Description("Specifies whether the text rendering should be compatible with previous release of Windows Forms.")]
		public bool UseCompatibleTextRendering
		{
			get
			{
				if (this.a == null)
				{
					return VisualStyleManager.DefaultUseCompatibleTextRendering;
				}
				return this.a.Value;
			}
			set
			{
				if (this.a != value)
				{
					this.a = new bool?(value);
					this.t();
					this.r();
					this.x();
					this.b(true);
					this.r();
					this.c(true);
					this.x();
					this.b(true);
					this.r();
					base.Invalidate();
					if (this.a != null)
					{
						this.a.b = !this.UseCompatibleTextRendering;
					}
				}
			}
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x000584CC File Offset: 0x000566CC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseCompatibleTextRendering()
		{
			if (this.a != null)
			{
				this.a = null;
				this.b(false);
				this.c(true);
				this.t();
				if (this.a != null)
				{
					this.a.b = !this.UseCompatibleTextRendering;
				}
			}
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x00058522 File Offset: 0x00056722
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseCompatibleTextRendering()
		{
			return this.a != null;
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x0005852F File Offset: 0x0005672F
		// (set) Token: 0x06000B7C RID: 2940 RVA: 0x00058550 File Offset: 0x00056750
		[Description("Specifies if the Calendar will use visual styles.")]
		public bool UseThemes
		{
			get
			{
				if (this.m() != null)
				{
					return this.m().UseThemes;
				}
				return this.h;
			}
			set
			{
				if (this.h != value)
				{
					this.h = value;
					Size size = this.a;
					this.w();
					base.ClientRectangle.Inflate(new Size(this.a.Width - size.Width, this.a.Height - size.Height));
					this.x();
					this.r();
					this.b(true);
					this.c(true);
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x000585D3 File Offset: 0x000567D3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeUseThemes()
		{
			return !this.h;
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x000585DE File Offset: 0x000567DE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetUseThemes()
		{
			this.UseThemes = true;
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x000585E7 File Offset: 0x000567E7
		internal bool p()
		{
			return this.i;
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x000585F0 File Offset: 0x000567F0
		internal void a(bool A_1)
		{
			if (this.i != A_1)
			{
				this.i = A_1;
				Size size = this.a;
				this.w();
				base.ClientRectangle.Inflate(new Size(this.a.Width - size.Width, this.a.Height - size.Height));
				this.x();
				this.r();
				this.b(true);
				this.c(true);
				base.Invalidate();
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x00058673 File Offset: 0x00056873
		// (set) Token: 0x06000B82 RID: 2946 RVA: 0x0005867C File Offset: 0x0005687C
		[Description("Determines the default AlphaMode used in format styles with AlphaMode empty.")]
		[DefaultValue(AlphaMode.Opaque)]
		public AlphaMode DefaultAlphaMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == AlphaMode.Empty)
				{
					throw new InvalidOperationException(global::a.a("ᒭᓎᓏᓊᓞᓕᓝᒪᓕᓙᓑᓊᒶᓘᓍᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓎᓖᓙᓝᓢ"));
				}
				if (this.a != value)
				{
					this.a = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x000586CF File Offset: 0x000568CF
		// (set) Token: 0x06000B84 RID: 2948 RVA: 0x000586D7 File Offset: 0x000568D7
		[DefaultValue(AlphaMode.Empty)]
		[Description("Represents the default BackColorAlphaMode used in format styles with BackColorAlphaMode empty.")]
		public AlphaMode DefaultBackColorAlphaMode
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.b)
				{
					this.b = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x0005870C File Offset: 0x0005690C
		// (set) Token: 0x06000B86 RID: 2950 RVA: 0x00058714 File Offset: 0x00056914
		[DefaultValue(AlphaMode.Empty)]
		[Description("Represents the default ForeColorAlphaMode used in format styles with ForeColorAlphaMode empty.")]
		public AlphaMode DefaultForeColorAlphaMode
		{
			get
			{
				return this.c;
			}
			set
			{
				if (!Enum.IsDefined(typeof(AlphaMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.c)
				{
					this.c = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000B87 RID: 2951 RVA: 0x00058749 File Offset: 0x00056949
		// (set) Token: 0x06000B88 RID: 2952 RVA: 0x00058751 File Offset: 0x00056951
		[DefaultValue(255)]
		[Description("Determines the default alpha level used in format styles with Alpha property empty.")]
		public int DefaultAlpha
		{
			get
			{
				return this.e;
			}
			set
			{
				if (value < 0 || value > 255)
				{
					throw new ArgumentOutOfRangeException();
				}
				if (this.e != value)
				{
					this.e = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x0005877C File Offset: 0x0005697C
		private void a(Graphics A_1, Rectangle A_2, ScheduleFormatStyle A_3, bool A_4)
		{
			ScrollBarStyle scrollBarStyle = new ScrollBarStyle();
			scrollBarStyle.a(A_1, A_2, A_4, false, this.a, A_3.BackColor, A_3.a(A_2));
			scrollBarStyle.j();
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x000587B4 File Offset: 0x000569B4
		private void a(Graphics A_1, JNSAI A_2, Rectangle A_3, ScheduleFormatStyle A_4)
		{
			JNSA jnsa = new JNSA(!this.UseCompatibleTextRendering);
			jnsa.a(StringAlignment.Center);
			jnsa.a(this.RightToLeft);
			jnsa.a(A_1, A_2.a(), A_3, A_4.a(this.HeaderFont), A_4.a(this.e()));
			jnsa.c();
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x00058811 File Offset: 0x00056A11
		private BorderStyle q()
		{
			if (this.BorderStyle == BorderStyle.None)
			{
				return this.BorderStyle;
			}
			if (this.l())
			{
				return BorderStyle.Flat;
			}
			return this.BorderStyle;
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x00058832 File Offset: 0x00056A32
		// (set) Token: 0x06000B8D RID: 2957 RVA: 0x0005883A File Offset: 0x00056A3A
		[DefaultValue(BorderStyle.SunkenLight3D)]
		[Description("The Calendar´s border style.")]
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
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x00058852 File Offset: 0x00056A52
		// (set) Token: 0x06000B8F RID: 2959 RVA: 0x0005885C File Offset: 0x00056A5C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		[DefaultValue(true)]
		[Description("Indicates whether the control is automatically resized.")]
		[Browsable(true)]
		public new bool AutoSize
		{
			get
			{
				return this.j;
			}
			set
			{
				if (this.j != value)
				{
					this.j = value;
					if (!this.j)
					{
						base.Width++;
						base.Width--;
					}
					this.x();
					this.r();
					this.b(true);
				}
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x000588B0 File Offset: 0x00056AB0
		// (set) Token: 0x06000B91 RID: 2961 RVA: 0x000588B8 File Offset: 0x00056AB8
		[Description("Specifies if the control should take the focus when the user press it.")]
		[DefaultValue(true)]
		public bool FocusOnClick
		{
			get
			{
				return this.k;
			}
			set
			{
				this.k = value;
			}
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x000588C4 File Offset: 0x00056AC4
		private void r()
		{
			this.a = base.ClientRectangle;
			this.a.Inflate(-this.a.Width / 2, -this.a.Height / 2);
			JNSA jnsa = new JNSA(!this.UseCompatibleTextRendering);
			jnsa.b(true);
			try
			{
				if (this.HeaderFont == null || this.c == null)
				{
					return;
				}
				this.c = new JNSAI(this.a);
				Graphics graphics;
				try
				{
					graphics = base.CreateGraphics();
				}
				catch
				{
					return;
				}
				SizeF sizeF = jnsa.a(graphics, global::a.a("ᒡᒡ"), this.HeaderFont, 0);
				this.a = new Size((int)sizeF.Width, (int)sizeF.Height).Height + 6;
				sizeF = jnsa.a(graphics, global::a.a("ᒡᒡ"), this.c, 0);
				Size size = new Size((int)sizeF.Width, (int)sizeF.Height);
				this.b = size.Width + 2;
				this.c = size.Height + 3;
				for (int i = 0; i < 7; i++)
				{
					sizeF = jnsa.a(graphics, this.a[i], base.Font, 0);
					size = new Size((int)sizeF.Width, (int)sizeF.Height);
					if (size.Width + 2 > this.b)
					{
						this.b = size.Width + 2;
					}
				}
				this.d = this.b;
				int num = this.d * 2 + this.b * 7;
				int num2 = this.a + 1 + this.c * 7;
				int num3 = (this.a.Width - this.f * num) / 2;
				if (num3 < this.a.Left)
				{
					num3 = this.a.Left;
				}
				int num4 = (this.a.Height - this.g * num2 - this.c) / 2;
				if (num4 < this.a.Top)
				{
					num4 = this.a.Top;
				}
				Rectangle a_ = new Rectangle(num3, num4, num, this.a);
				this.c.a(a_);
				this.c.a(this.b, this.c, num3, this.d, new Point(0, 0));
				graphics.Dispose();
				graphics = null;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
			jnsa.c();
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x00058B78 File Offset: 0x00056D78
		private DayOfWeek b(CalendarDayOfWeek A_1)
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

		// Token: 0x06000B94 RID: 2964 RVA: 0x00058BC4 File Offset: 0x00056DC4
		private bool s()
		{
			string name = CultureInfo.CurrentCulture.Name;
			return string.Compare(name, global::a.a("ᓣᓑᒖᒬᒱᒼ"), true) == 0 || string.Compare(name, global::a.a("ᓣᓑᒖᒶᒸ"), true) == 0 || (string.Compare(name, global::a.a("ᓣᓑᒖᒬᒷ"), true) == 0 || string.Compare(name, global::a.a("ᓣᓑᒖᒼᒰ"), true) == 0) || string.Compare(name, global::a.a("ᓣᓑᒖᒽᓀ"), true) == 0 || string.Compare(name, global::a.a("ᓑᓎᒖᒲᒵ"), true) == 0;
		}

		// Token: 0x06000B95 RID: 2965 RVA: 0x00058C58 File Offset: 0x00056E58
		private void t()
		{
			bool flag = this.s();
			int num = (int)this.b(this.a);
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

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000B96 RID: 2966 RVA: 0x00058CC6 File Offset: 0x00056EC6
		// (set) Token: 0x06000B97 RID: 2967 RVA: 0x00058CD0 File Offset: 0x00056ED0
		[Description("Indicates if the days with appointments should be displayed in bold.")]
		[DefaultValue(BoldDatesMode.All)]
		public BoldDatesMode BoldDatesMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(BoldDatesMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (this.a != value)
				{
					this.a = value;
					if (value != BoldDatesMode.None && this.a != null)
					{
						this.v();
					}
					else
					{
						this.u();
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000B98 RID: 2968 RVA: 0x00058D2C File Offset: 0x00056F2C
		private void u()
		{
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					DateTime a_ = (DateTime)obj;
					JNSBD jnsbd = this.f(a_);
					if (jnsbd != null)
					{
						jnsbd.d(false);
					}
				}
				this.a.Clear();
				this.a = null;
			}
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00058DAC File Offset: 0x00056FAC
		private void v()
		{
			this.u();
			if (this.BoldDatesMode == BoldDatesMode.None || !this.a.Created)
			{
				return;
			}
			this.a = new DateCollection(null);
			if (this.a.Appointments.Count == 0)
			{
				base.Invalidate();
				return;
			}
			ArrayList arrayList = this.a.Appointments.b(this.a);
			DateTime dateTime = this.a.Start;
			foreach (object obj in arrayList)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (this.b(scheduleAppointment.d) && !(scheduleAppointment.EndTime <= dateTime))
				{
					dateTime = scheduleAppointment.StartTime.Date;
					while (scheduleAppointment.StartTime.Date <= dateTime && (scheduleAppointment.EndTime > dateTime || (scheduleAppointment.EndTime == dateTime && scheduleAppointment.Duration == TimeSpan.Zero)))
					{
						JNSBD jnsbd = this.f(dateTime);
						if (jnsbd != null)
						{
							jnsbd.d(true);
							this.a.a(dateTime);
						}
						dateTime = dateTime.AddDays(1.0);
					}
					dateTime = scheduleAppointment.EndTime.Date;
				}
			}
			base.Invalidate();
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000B9A RID: 2970 RVA: 0x00058F2C File Offset: 0x0005712C
		// (set) Token: 0x06000B9B RID: 2971 RVA: 0x00058F34 File Offset: 0x00057134
		[Localizable(true)]
		[Description("The first day of the week displayed in the Calendar.")]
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
					if (this.a != null && this.a(this.a.FirstDayOfWeek) != this.a)
					{
						this.a.FirstDayOfWeek = this.a(this.a);
					}
					this.b(false);
					this.c(true);
					this.t();
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x00058FA3 File Offset: 0x000571A3
		// (set) Token: 0x06000B9D RID: 2973 RVA: 0x00058FAB File Offset: 0x000571AB
		[DefaultValue(DayOfWeekAbbreviation.UseFirstLetter)]
		[Localizable(true)]
		[Description("Indicates the format for the days of the week.")]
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
					this.t();
					this.r();
					this.x();
					this.b(false);
					this.c(true);
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x00058FE4 File Offset: 0x000571E4
		private void w()
		{
			this.a = Size.Empty;
			if (this.UseThemes && JNSAV.a(this.l()) && this.q() != BorderStyle.None)
			{
				this.a = new Size(2, 2);
				return;
			}
			if (this.q() == BorderStyle.Sunken || this.q() == BorderStyle.Raised)
			{
				this.a = new Size(4, 4);
				return;
			}
			if (this.q() != BorderStyle.None)
			{
				this.a = new Size(2, 2);
			}
		}

		// Token: 0x06000B9F RID: 2975 RVA: 0x0005905C File Offset: 0x0005725C
		private void x()
		{
			this.a = base.ClientRectangle;
			Size size = this.c.a();
			if (size.Width == 0 | size.Height == 0)
			{
				return;
			}
			int num = this.g;
			int num2 = this.f;
			this.f = (this.a.Width - this.a.Width) / size.Width;
			if (this.f == 0)
			{
				this.f = 1;
			}
			this.g = (this.a.Height - this.a.Height) / size.Height;
			if (this.g == 0)
			{
				this.g = 1;
			}
			if (num2 != this.f || num != this.g)
			{
				base.Invalidate();
			}
			this.a.Inflate(-this.a.Width / 2, -this.a.Height / 2);
			if (!this.a)
			{
				if (this.AutoSize)
				{
					base.Size = new Size(size.Width * this.f + this.a.Width * 2, size.Height * this.g + this.a.Height * 2);
					return;
				}
				this.r();
				this.b(true);
			}
		}

		// Token: 0x06000BA0 RID: 2976 RVA: 0x000591B0 File Offset: 0x000573B0
		private void y()
		{
			ArrayList arrayList = new ArrayList();
			foreach (DateTime dateTime in this.d)
			{
				arrayList.Add(dateTime);
			}
			arrayList.Sort();
			DateTime dateTime2 = (DateTime)arrayList[0];
			DateTime[] array2 = new DateTime[arrayList.Count];
			for (int j = 0; j < this.d.Length; j++)
			{
				array2.SetValue(dateTime2, j);
				dateTime2 = dateTime2.AddDays(1.0);
			}
			this.d = array2;
		}

		// Token: 0x06000BA1 RID: 2977 RVA: 0x00059258 File Offset: 0x00057458
		private DateTime a(DateTime A_1, int A_2)
		{
			int num = A_1.Year;
			if (Math.Abs(A_2) > 12)
			{
				num = A_1.Year + A_2 / 12;
				A_2 %= 12;
			}
			int num2 = A_1.Month + A_2;
			if (num2 > 12)
			{
				num += num2 / 12;
				num2 -= 12 * (num2 / 12);
			}
			else if (num2 == 0)
			{
				num--;
				num2 = 12;
			}
			else if (num2 < 0)
			{
				num += num2 / 12;
				if (num2 % 12 != 0)
				{
					num--;
				}
				num2 = 12 + num2;
			}
			if (num2 == 0)
			{
				num2++;
			}
			int num3 = DateTime.DaysInMonth(num, num2);
			if (num3 < A_1.Day)
			{
				return new DateTime(num, num2, num3);
			}
			return new DateTime(num, num2, A_1.Day);
		}

		// Token: 0x06000BA2 RID: 2978 RVA: 0x00059304 File Offset: 0x00057504
		private ArrayList b(DateTime A_1, int A_2)
		{
			A_1 = this.a(A_1);
			DateTime t = A_1.AddDays((double)A_2);
			ArrayList arrayList = new ArrayList();
			if (this.a.View != ScheduleView.WorkWeek)
			{
				while (A_1 < t)
				{
					arrayList.Add(A_1);
					A_1 = A_1.AddDays(1.0);
				}
			}
			else
			{
				arrayList.Add(A_1);
			}
			return arrayList;
		}

		// Token: 0x06000BA3 RID: 2979 RVA: 0x00059374 File Offset: 0x00057574
		private DateTime z()
		{
			int num = this.e.Month - this.f.Month + (this.e.Year - this.f.Year) * 12;
			if (num < this.a.Length - 1)
			{
				return this.c(this.f).AddMonths(this.a.Length);
			}
			return this.e.AddMonths(1);
		}

		// Token: 0x06000BA4 RID: 2980 RVA: 0x000593F0 File Offset: 0x000575F0
		private DateTime c(DateTime A_1)
		{
			return new DateTime(A_1.Year, A_1.Month, 1);
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x00059406 File Offset: 0x00057606
		// (set) Token: 0x06000BA6 RID: 2982 RVA: 0x00059410 File Offset: 0x00057610
		[Description("Indicates the first month displayed by the Calendar control.")]
		public DateTime FirstMonth
		{
			get
			{
				return this.a;
			}
			set
			{
				try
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
						if (this.c(this.f) > value)
						{
							this.FirstMonth = this.f;
						}
						else
						{
							DateTime t2 = value;
							if (this.a.Length > 1)
							{
								t = value.AddMonths(this.a.Length - 1);
							}
							t = new DateTime(t.Year, t.Month, DateTime.DaysInMonth(t.Year, t.Month));
							if (this.z() <= t)
							{
								if (this.a.Length == 0)
								{
									this.FirstMonth = this.z().AddMonths(-1);
								}
								else
								{
									this.FirstMonth = this.z().AddMonths(-this.a.Length);
								}
							}
							else
							{
								this.a = value;
								this.b(false);
								ArrayList arrayList = new ArrayList();
								ArrayList arrayList2 = new ArrayList();
								if (this.l && this.d != null)
								{
									foreach (DateTime dateTime in this.d)
									{
										arrayList.Add(dateTime);
									}
									this.G();
								}
								this.c(false);
								if (this.l && arrayList.Count > 0)
								{
									bool flag = false;
									arrayList.Sort();
									if ((DateTime)arrayList[0] < t2 || (DateTime)arrayList[0] > t)
									{
										flag = true;
									}
									if (flag)
									{
										arrayList2 = new ArrayList();
										DateTime a_ = (DateTime)arrayList[0];
										DateTime dateTime2 = this.a(a_, num);
										if (this.a == CalendarSelectionStyle.Schedule && this.a != null && this.a.View != ScheduleView.DayView)
										{
											arrayList2 = this.b(this.FirstMonth, this.d.Length);
										}
										else
										{
											if (!this.C())
											{
												this.y();
											}
											for (int j = 0; j < this.d.Length; j++)
											{
												arrayList2.Add(dateTime2);
												dateTime2 = dateTime2.AddDays(1.0);
											}
										}
									}
									else
									{
										foreach (object obj in arrayList)
										{
											DateTime dateTime3 = (DateTime)obj;
											arrayList2.Add(dateTime3);
										}
									}
									DateTime[] array2 = new DateTime[arrayList2.Count];
									int num3 = 0;
									foreach (object obj2 in arrayList2)
									{
										DateTime dateTime4 = (DateTime)obj2;
										array2.SetValue(dateTime4, num3);
										num3++;
									}
									if (!this.a(arrayList2))
									{
										this.SelectedDates = array2;
									}
								}
								this.d(true);
								base.Invalidate();
							}
						}
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x06000BA7 RID: 2983 RVA: 0x000597D0 File Offset: 0x000579D0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFirstMonth()
		{
			DateTime value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
			return !this.a.Equals(value);
		}

		// Token: 0x06000BA8 RID: 2984 RVA: 0x00059810 File Offset: 0x00057A10
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFirstMonth()
		{
			DateTime firstMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
			this.FirstMonth = firstMonth;
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00059848 File Offset: 0x00057A48
		private void b(bool A_1)
		{
			Point a_ = new Point(this.a.Width / 2, this.a.Height / 2);
			int num = 0;
			if (this.c.a().Width == 0 || this.c.a().Height == 0)
			{
				this.r();
			}
			if (A_1 || this.a.GetUpperBound(0) + 1 != this.g || this.a.GetUpperBound(1) + 1 != this.f)
			{
				this.a = new JNSAI[this.g, this.f];
				for (int i = 0; i < this.g; i++)
				{
					for (int j = 0; j < this.f; j++)
					{
						JNSAI jnsai = new JNSAI(this.a);
						jnsai.a(num);
						jnsai.a(this.c.a());
						jnsai.a(this.b, this.c, this.c.a().Left, this.d, a_);
						this.a[i, j] = jnsai;
						a_.X += this.c.a().Width;
						num++;
					}
					a_.X = this.a.Width / 2;
					a_.Y += this.c.a().Height;
				}
				this.c(true);
				int top;
				int x;
				int left;
				if (this.a.Length > 0)
				{
					top = this.a[0, 0].a().Top;
					x = this.a[0, this.f - 1].a().Right - this.a - 1;
					left = this.a[0, 0].a().Left;
				}
				else
				{
					left = this.a.Left;
					x = this.a.Right - this.a - 1;
					top = this.a.Top;
				}
				if (this.a.Right <= 0)
				{
					x = left + this.c.a().Width - this.a - 1;
				}
				this.a[0] = new Rectangle(left, top, this.a - 1, this.a - 1);
				this.a[1] = new Rectangle(x, top, this.a - 1, this.a - 1);
				base.Invalidate();
			}
		}

		// Token: 0x06000BAA RID: 2986 RVA: 0x00059B1C File Offset: 0x00057D1C
		private void c(bool A_1)
		{
			DateTime dateTime = this.a;
			try
			{
				for (int i = 0; i < this.g; i++)
				{
					for (int j = 0; j < this.f; j++)
					{
						JNSAI jnsai = this.a[i, j];
						jnsai.b(dateTime.Month);
						jnsai.c(dateTime.Year);
						jnsai.a(this.f);
						jnsai.b(this.e);
						bool a_ = this.n && (i == 0 & j == 0);
						bool a_2 = this.n && (i == this.g - 1 & j == this.f - 1);
						jnsai.a(a_, a_2, this.a);
						dateTime = dateTime.AddMonths(1);
					}
				}
				if (this.a.Length > 0)
				{
					this.a(new DateRange(this.a[0, 0].a().Start, this.a[this.g - 1, this.f - 1].a().End));
				}
			}
			catch
			{
			}
			if (A_1)
			{
				this.d(true);
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x00059C84 File Offset: 0x00057E84
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DateRange DatesRange
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00059C8C File Offset: 0x00057E8C
		private void a(DateRange A_1)
		{
			if (this.a.Start != A_1.Start || this.a.End != A_1.End)
			{
				this.a = A_1;
				this.OnDatesChanged(EventArgs.Empty);
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x00059CDD File Offset: 0x00057EDD
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x00059CE5 File Offset: 0x00057EE5
		[DefaultValue(1)]
		[Description("The scroll rate for Calendar control.")]
		public int ScrollChange
		{
			get
			{
				return this.i;
			}
			set
			{
				if (value == 0)
				{
					value = 1;
				}
				this.i = value;
			}
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x00059CF4 File Offset: 0x00057EF4
		internal void a(object A_1)
		{
			this.b(null);
			DateTime d = (DateTime)A_1;
			if (d != DateTime.MinValue)
			{
				this.FirstMonth = d.AddMonths(-this.j);
			}
			this.c();
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x00059D36 File Offset: 0x00057F36
		// (set) Token: 0x06000BB1 RID: 2993 RVA: 0x00059D3E File Offset: 0x00057F3E
		[Localizable(true)]
		[Description("The array of DateTime objects that determines which nonrecurring dates are displayed in bold.")]
		public DateTime[] BoldedDates
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!this.a.Equals(value))
				{
					this.a(this.a, false);
					this.a = value;
					this.d(false);
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x00059D70 File Offset: 0x00057F70
		private void a(DateTime[] A_1, bool A_2)
		{
			if (!A_2)
			{
				if (A_1.Length > 0)
				{
					foreach (DateTime a_ in A_1)
					{
						JNSAI jnsai = this.d(a_);
						if (jnsai != null)
						{
							JNSBD jnsbd = jnsai.a(a_);
							if (jnsbd != null)
							{
								jnsbd.d(false);
							}
						}
					}
					return;
				}
			}
			else
			{
				foreach (DateTime dateTime in A_1)
				{
					for (int k = 0; k <= this.a.GetUpperBound(0); k++)
					{
						for (int l = 0; l <= this.a.GetUpperBound(1); l++)
						{
							JNSAI jnsai = this.a[k, l];
							DateTime dateTime2 = new DateTime(jnsai.c(), dateTime.Month, dateTime.Day);
							if (dateTime2 > jnsai.a().Start && dateTime2 < jnsai.a().End)
							{
								JNSBD jnsbd = jnsai.a(dateTime2);
								if (jnsbd != null)
								{
									jnsbd.d(false);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x00059EA3 File Offset: 0x000580A3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeBoldedDates()
		{
			return this.a.Length != 0;
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x00059EB3 File Offset: 0x000580B3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetBoldedDates()
		{
			this.BoldedDates = new DateTime[0];
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000BB5 RID: 2997 RVA: 0x00059EC1 File Offset: 0x000580C1
		// (set) Token: 0x06000BB6 RID: 2998 RVA: 0x00059EC9 File Offset: 0x000580C9
		[Description("The array of DateTime objects that determines which annual days are displayed in bold.")]
		[Localizable(true)]
		public DateTime[] AnnuallyBoldedDates
		{
			get
			{
				return this.b;
			}
			set
			{
				if (!this.b.Equals(value))
				{
					this.a(this.b, true);
					this.b = value;
					this.d(false);
					base.Invalidate();
				}
			}
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x00059EFA File Offset: 0x000580FA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAnnuallyBoldedDates()
		{
			return this.b.Length != 0;
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00059F0A File Offset: 0x0005810A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAnnuallyBoldedDates()
		{
			this.AnnuallyBoldedDates = new DateTime[0];
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x00059F18 File Offset: 0x00058118
		private void d(bool A_1)
		{
			try
			{
				for (int i = 0; i < this.a.Length; i++)
				{
					DateTime a_ = this.a[i];
					JNSAI jnsai = this.d(a_);
					if (jnsai != null)
					{
						JNSBD jnsbd = jnsai.a(a_);
						if (jnsbd != null)
						{
							jnsbd.d(true);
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
							JNSAI jnsai = this.a[j, k];
							DateTime dateTime = new DateTime(jnsai.c(), a_.Month, a_.Day);
							if (dateTime > jnsai.a().Start && dateTime < jnsai.a().End)
							{
								JNSBD jnsbd = jnsai.a(dateTime);
								if (jnsbd != null)
								{
									jnsbd.d(true);
								}
							}
						}
					}
				}
				if (this.a == CalendarSelectionStyle.Range)
				{
					DateRange selectionRange = this.c;
					this.c = new DateRange(DateTime.MinValue, DateTime.MinValue);
					this.SelectionRange = selectionRange;
				}
				else if (this.a != CalendarSelectionStyle.Single)
				{
					if (this.d == null)
					{
						return;
					}
					this.G();
					foreach (DateTime dateTime2 in this.d)
					{
						this.a.Add(dateTime2);
						JNSBD jnsbd2 = this.f(dateTime2);
						if (jnsbd2 != null)
						{
							jnsbd2.e(true);
						}
					}
				}
				if (A_1 && this.a != null && this.a != BoldDatesMode.None)
				{
					this.v();
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0005A128 File Offset: 0x00058328
		private JNSAI d(DateTime A_1)
		{
			if (A_1 == DateTime.MinValue)
			{
				return null;
			}
			if (A_1 < this.a.Start || A_1 > this.a.End)
			{
				return null;
			}
			for (int i = 0; i < this.g; i++)
			{
				for (int j = 0; j < this.f; j++)
				{
					JNSAI jnsai = this.a[i, j];
					if (A_1 >= jnsai.a().Start && A_1 <= jnsai.a().End)
					{
						return jnsai;
					}
				}
			}
			return null;
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0005A1CC File Offset: 0x000583CC
		private void e(DateTime A_1)
		{
			this.l = false;
			if (A_1 < this.DatesRange.Start)
			{
				this.FirstMonth = new DateTime(A_1.Year, A_1.Month, 1);
			}
			else
			{
				DateTime dateTime;
				if (this.a.Length > 0)
				{
					dateTime = this.a.AddMonths(this.a.Length - 1);
				}
				else
				{
					dateTime = this.a.AddMonths(1);
				}
				dateTime = new DateTime(dateTime.Year, dateTime.Month, DateTime.DaysInMonth(dateTime.Year, dateTime.Month));
				if (A_1 > dateTime)
				{
					dateTime = new DateTime(A_1.Year, A_1.Month, 1);
					dateTime = dateTime.AddMonths(-(this.a.Length - 1));
					this.FirstMonth = dateTime;
				}
			}
			this.l = true;
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000BBC RID: 3004 RVA: 0x0005A2B8 File Offset: 0x000584B8
		// (set) Token: 0x06000BBD RID: 3005 RVA: 0x0005A328 File Offset: 0x00058528
		[Description("The cursor that is displayed when the mouse pointer is over the command.")]
		[Localizable(true)]
		[Browsable(false)]
		public override Cursor Cursor
		{
			get
			{
				try
				{
					if (this.SelectionStyle == CalendarSelectionStyle.Free || this.a == CalendarSelectionStyle.Schedule)
					{
						Point point = base.PointToClient(Cursor.Position);
						if (this.b(point.X, point.Y) != null)
						{
							return this.a;
						}
					}
				}
				catch
				{
					return base.Cursor;
				}
				return base.Cursor;
			}
			set
			{
				base.Cursor = value;
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000BBE RID: 3006 RVA: 0x0005A331 File Offset: 0x00058531
		// (set) Token: 0x06000BBF RID: 3007 RVA: 0x0005A36C File Offset: 0x0005856C
		[Description("The current date. This property has only effect when the SelectionStyle property of the Calendar control is set as Single. Use the SelectedDates property when the SelectionStyle is other than Single.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		[Bindable(BindableSupport.Yes)]
		public DateTime CurrentDate
		{
			get
			{
				if (this.a == CalendarSelectionStyle.Single)
				{
					return this.c;
				}
				if (this.d != null && this.d.Length > 0)
				{
					return this.d[0];
				}
				return DateTime.MinValue;
			}
			set
			{
				value = value.Date;
				if (this.SelectionStyle == CalendarSelectionStyle.Single)
				{
					if (value != this.c)
					{
						this.g(this.c);
						this.c = value;
						if (this.a.Length == 0)
						{
							this.FirstMonth = new DateTime(this.c.Year, this.c.Month, 1);
							this.B();
							return;
						}
						if (this.c < this.a)
						{
							this.l = false;
							this.FirstMonth = new DateTime(this.c.Year, this.c.Month, 1);
							this.l = true;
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
							if (this.c > dateTime)
							{
								this.l = false;
								dateTime = new DateTime(this.c.Year, this.c.Month, 1);
								dateTime = dateTime.AddMonths(-(this.a.Length - 1));
								this.FirstMonth = dateTime;
								this.l = true;
								base.Invalidate();
							}
							else
							{
								this.g(this.c);
							}
						}
						this.B();
						this.OnCurrentDateChanged(EventArgs.Empty);
						return;
					}
					else
					{
						if (this.c < this.a)
						{
							this.l = false;
							this.FirstMonth = new DateTime(this.c.Year, this.c.Month, 1);
							this.l = true;
							return;
						}
						DateTime dateTime2;
						if (this.a.Length > 1)
						{
							dateTime2 = this.a.AddMonths(this.a.Length - 1);
						}
						else
						{
							dateTime2 = this.a.AddMonths(-1);
						}
						dateTime2 = new DateTime(dateTime2.Year, dateTime2.Month, DateTime.DaysInMonth(dateTime2.Year, dateTime2.Month));
						if (this.c > dateTime2)
						{
							this.l = false;
							dateTime2 = new DateTime(this.c.Year, this.c.Month, 1);
							dateTime2 = dateTime2.AddMonths(-(this.a.Length - 1));
							this.FirstMonth = dateTime2;
							this.l = true;
							base.Invalidate();
							return;
						}
						this.g(this.c);
					}
				}
			}
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0005A618 File Offset: 0x00058818
		public DateTime GetDateAt(int x, int y)
		{
			JNSBD jnsbd = this.a(x, y, true);
			if (jnsbd != null)
			{
				return jnsbd.a().Date;
			}
			return DateTime.MinValue;
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0005A646 File Offset: 0x00058846
		public DateTime GetDateAt(Point pt)
		{
			return this.GetDateAt(pt.X, pt.Y);
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0005A65C File Offset: 0x0005885C
		public DateTime GetDateAt()
		{
			Point point = base.PointToClient(Cursor.Position);
			return this.GetDateAt(point.X, point.Y);
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0005A68C File Offset: 0x0005888C
		private JNSBD f(DateTime A_1)
		{
			if (A_1 == DateTime.MinValue)
			{
				return null;
			}
			if (A_1 < this.a.Start || A_1 > this.a.End)
			{
				return null;
			}
			JNSAI jnsai = this.d(A_1);
			if (jnsai != null)
			{
				return jnsai.a(A_1);
			}
			return null;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0005A6E4 File Offset: 0x000588E4
		private void g(DateTime A_1)
		{
			JNSBD jnsbd = this.f(A_1);
			if (jnsbd != null)
			{
				base.Invalidate(jnsbd.a());
			}
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0005A708 File Offset: 0x00058908
		protected override bool IsInputKey(Keys keyData)
		{
			return keyData == Keys.Down || keyData == Keys.Up || keyData == Keys.Left || keyData == Keys.Right || base.IsInputKey(keyData);
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0005A727 File Offset: 0x00058927
		private DateTime A()
		{
			return this.d;
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0005A730 File Offset: 0x00058930
		private void h(DateTime A_1)
		{
			if (this.d != A_1)
			{
				int num = this.k;
				if (this.b == DateTime.MinValue)
				{
					this.d = A_1;
					return;
				}
				if (this.a == CalendarSelectionStyle.Schedule)
				{
					if (this.e)
					{
						num = 42;
					}
					else
					{
						num = 14;
					}
				}
				int num2 = this.a(A_1, this.b);
				if (num2 > num)
				{
					if (this.b > A_1)
					{
						A_1 = this.b.AddDays((double)(-(double)num + 1));
					}
					else
					{
						A_1 = this.b.AddDays((double)(num - 1));
					}
				}
				this.d = A_1;
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x0005A7D4 File Offset: 0x000589D4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The ScheduleFormatStyle object used to draw the selected days in the Calendar.")]
		public ScheduleFormatStyle SelectedFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0005A7DC File Offset: 0x000589DC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSelectedFormatStyle()
		{
			return this.a.ShouldSerialize();
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x0005A7E9 File Offset: 0x000589E9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSelectedFormatStyle()
		{
			this.a.Reset();
			base.Invalidate();
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x0005A7FC File Offset: 0x000589FC
		[Description("The ScheduleFormatStyle used to draw the trailing days.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ScheduleFormatStyle TrailingFormatStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x0005A804 File Offset: 0x00058A04
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTrailingFormatStyle()
		{
			return this.b.ShouldSerialize();
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0005A811 File Offset: 0x00058A11
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTrailingFormatStyle()
		{
			this.b.Reset();
			base.Invalidate();
		}

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000BCE RID: 3022 RVA: 0x0005A824 File Offset: 0x00058A24
		[Description("Indicates how to draw a watermark image in the background.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ScheduleWatermarkImage WatermarkImage
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ScheduleWatermarkImage(this);
				}
				return this.a;
			}
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x0005A840 File Offset: 0x00058A40
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWatermarkImage()
		{
			return this.a != null && this.a.ShouldSerialize();
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x0005A857 File Offset: 0x00058A57
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWatermarkImage()
		{
			this.WatermarkImage.Reset();
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x0005A864 File Offset: 0x00058A64
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x0005A86C File Offset: 0x00058A6C
		[DefaultValue(ImageDrawMode.Stretched)]
		[Description("Specifies how the background image of the Calendar is drawn")]
		public ImageDrawMode BackgroundImageDrawMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ImageDrawMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					this.a = value;
					base.Invalidate(this.a);
				}
			}
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x0005A8A7 File Offset: 0x00058AA7
		// (set) Token: 0x06000BD4 RID: 3028 RVA: 0x0005A8AF File Offset: 0x00058AAF
		[Description("Specifies how the selected items will be displayed when the Calendar control loses focus.")]
		[DefaultValue(HideSelection.HighlightInactive)]
		public HideSelection HideSelection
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

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x0005A8C7 File Offset: 0x00058AC7
		[Description("The ScheduleFormatStyle object used to draw the selected days in the Calendar when the control does not have the focus.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ScheduleFormatStyle SelectedInactiveFormatStyle
		{
			get
			{
				return this.c;
			}
		}

		// Token: 0x06000BD6 RID: 3030 RVA: 0x0005A8CF File Offset: 0x00058ACF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeSelectedInactiveFormatStyle()
		{
			return this.c.ShouldSerialize();
		}

		// Token: 0x06000BD7 RID: 3031 RVA: 0x0005A8DC File Offset: 0x00058ADC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetSelectedInactiveFormatStyle()
		{
			this.c.Reset();
			base.Invalidate();
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x0005A8EF File Offset: 0x00058AEF
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The ScheduleFormatStyle object used to draw the days of the months.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ScheduleFormatStyle DaysFormatStyle
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0005A8F7 File Offset: 0x00058AF7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDaysFormatStyle()
		{
			return this.d.ShouldSerialize();
		}

		// Token: 0x06000BDA RID: 3034 RVA: 0x0005A904 File Offset: 0x00058B04
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDaysFormatStyle()
		{
			this.d.Reset();
			base.Invalidate();
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x0005A917 File Offset: 0x00058B17
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The ScheduleFormatStyle object used to draw the days of the odd months.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ScheduleFormatStyle AlternatingMonthDaysFormatStyle
		{
			get
			{
				return this.e;
			}
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x0005A91F File Offset: 0x00058B1F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAlternatingMonthDaysFormatStyle()
		{
			return this.e.ShouldSerialize();
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x0005A92C File Offset: 0x00058B2C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAlternatingMonthDaysFormatStyle()
		{
			this.e.Reset();
			base.Invalidate();
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000BDE RID: 3038 RVA: 0x0005A93F File Offset: 0x00058B3F
		[Description("The ScheduleFormatStyle used to draw the headers in the Calendar control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ScheduleFormatStyle HeadersFormatStyle
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x06000BDF RID: 3039 RVA: 0x0005A947 File Offset: 0x00058B47
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHeadersFormatStyle()
		{
			return this.f.ShouldSerialize();
		}

		// Token: 0x06000BE0 RID: 3040 RVA: 0x0005A954 File Offset: 0x00058B54
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHeadersFormatStyle()
		{
			this.f.Reset();
			base.Invalidate();
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x0005A967 File Offset: 0x00058B67
		[Description("The ScheduleFormatStyle object used to draw the section that displays the day of the week.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ScheduleFormatStyle DaysHeadersFormatStyle
		{
			get
			{
				return this.g;
			}
		}

		// Token: 0x06000BE2 RID: 3042 RVA: 0x0005A96F File Offset: 0x00058B6F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDaysHeadersFormatStyle()
		{
			return this.g.ShouldSerialize();
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0005A97C File Offset: 0x00058B7C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDaysHeadersFormatStyle()
		{
			this.g.Reset();
			base.Invalidate();
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000BE4 RID: 3044 RVA: 0x0005A98F File Offset: 0x00058B8F
		[Description("The ScheduleFormatStyle object used to draw the background of the months in the Calendar.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ScheduleFormatStyle MonthBackgroundStyle
		{
			get
			{
				return this.h;
			}
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x0005A997 File Offset: 0x00058B97
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMonthBackgroundStyle()
		{
			return this.h.ShouldSerialize();
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x0005A9A4 File Offset: 0x00058BA4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMonthBackgroundStyle()
		{
			this.h.Reset();
			base.Invalidate();
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x0005A9B7 File Offset: 0x00058BB7
		[Description("The ScheduleFormatStyle object used to draw the background of the odd months.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		public ScheduleFormatStyle AlternatingMonthBackgroundStyle
		{
			get
			{
				return this.i;
			}
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x0005A9BF File Offset: 0x00058BBF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAlternatingMonthBackgroundStyle()
		{
			return this.i.ShouldSerialize();
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x0005A9CC File Offset: 0x00058BCC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAlternatingMonthBackgroundStyle()
		{
			this.i.Reset();
			base.Invalidate();
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x0005A9E0 File Offset: 0x00058BE0
		[UIPermission(SecurityAction.Assert, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			if (this.a == CalendarSelectionStyle.Single || this.d == DateTime.MinValue)
			{
				return base.ProcessDialogKey(keyData);
			}
			int num = 0;
			if (this.a.a && keyData == Keys.Escape)
			{
				this.a.a(true);
				return true;
			}
			switch (keyData)
			{
			case Keys.LButton | Keys.MButton | Keys.Space | Keys.Shift:
				num = -1;
				break;
			case Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift:
				num = -7;
				break;
			case Keys.LButton | Keys.RButton | Keys.MButton | Keys.Space | Keys.Shift:
				num = 1;
				break;
			case Keys.Back | Keys.Space | Keys.Shift:
				num = 7;
				break;
			}
			if (num != 0)
			{
				if (this.a == CalendarSelectionStyle.Range)
				{
					this.h(this.d.AddDays((double)num));
					if (this.b < this.d)
					{
						this.SelectionRange = new DateRange(this.b, this.d);
					}
					else
					{
						this.SelectionRange = new DateRange(this.d, this.b);
					}
				}
				else
				{
					if (this.e && Math.Abs(num) == 7)
					{
						int num2 = 42;
						if (this.a == CalendarSelectionStyle.Free)
						{
							num2 = this.MaxSelectionCount;
						}
						if (num < 0)
						{
							if (this.a.Count >= num2 && this.d.End == this.e.End)
							{
								return true;
							}
						}
						else if (this.a.Count >= num2 && this.d.Start == this.e.Start)
						{
							return true;
						}
						this.G();
						this.h(this.d.AddDays((double)num));
						this.b = new DateRange(this.a(this.d), this.b(this.d));
						this.g();
						this.d = false;
						this.B();
						return true;
					}
					this.h(this.d.AddDays((double)num));
					this.e = false;
					if (this.b < this.d)
					{
						this.a(new DateRange(this.b, this.d), false);
					}
					else
					{
						this.a(new DateRange(this.d, this.b), false);
					}
				}
				this.B();
				return true;
			}
			return base.ProcessDialogKey(keyData);
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0005AC14 File Offset: 0x00058E14
		protected override void OnKeyDown(KeyEventArgs e)
		{
			base.OnKeyDown(e);
			int num = 0;
			switch (e.KeyData)
			{
			case Keys.Left:
				if (this.a == CalendarSelectionStyle.Single)
				{
					this.CurrentDate = this.c.AddDays(-1.0);
				}
				else
				{
					num = -1;
				}
				break;
			case Keys.Up:
				if (this.a == CalendarSelectionStyle.Single)
				{
					this.CurrentDate = this.c.AddDays(-7.0);
				}
				else
				{
					num = -7;
				}
				break;
			case Keys.Right:
				if (this.a == CalendarSelectionStyle.Single)
				{
					this.CurrentDate = this.c.AddDays(1.0);
				}
				else
				{
					num = 1;
				}
				break;
			case Keys.Down:
				if (this.a == CalendarSelectionStyle.Single)
				{
					this.CurrentDate = this.c.AddDays(7.0);
				}
				else
				{
					num = 7;
				}
				break;
			}
			if (this.a != CalendarSelectionStyle.Single && num != 0)
			{
				JNSBD jnsbd = this.f(this.b);
				if (jnsbd == null)
				{
					return;
				}
				this.h(this.d.AddDays((double)num));
				this.b = this.b.AddDays((double)num);
				this.e(this.b);
				this.e = new DateRange(this.a(this.d), this.b(this.d));
				if (this.a == CalendarSelectionStyle.Range)
				{
					this.c(this.c);
				}
				else
				{
					if (this.e)
					{
						if (Math.Abs(num) == 7)
						{
							this.G();
							DateRange a_ = new DateRange(this.d.Start.AddDays((double)num), this.d.End.AddDays((double)num));
							this.d(a_);
							this.B();
						}
						return;
					}
					this.G();
				}
				jnsbd.e(false);
				base.Invalidate(jnsbd.a());
				if (this.SelectionStyle == CalendarSelectionStyle.Range)
				{
					this.SelectionRange = new DateRange(this.b, this.b);
				}
				else
				{
					this.a.Add(this.b);
					jnsbd = this.f(this.b);
					if (jnsbd != null)
					{
						jnsbd.e(true);
						base.Invalidate(jnsbd.a());
					}
				}
				this.B();
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000BEC RID: 3052 RVA: 0x0005AE4F File Offset: 0x0005904F
		// (set) Token: 0x06000BED RID: 3053 RVA: 0x0005AE57 File Offset: 0x00059057
		[Description("Indicates the color of the frame in today´s date.")]
		public Color TodayRectColor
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

		// Token: 0x06000BEE RID: 3054 RVA: 0x0005AE74 File Offset: 0x00059074
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeTodayRectColor()
		{
			return !this.c.Equals(Color.DarkRed);
		}

		// Token: 0x06000BEF RID: 3055 RVA: 0x0005AE94 File Offset: 0x00059094
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetTodayRectColor()
		{
			this.TodayRectColor = Color.DarkRed;
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x0005AEA1 File Offset: 0x000590A1
		// (set) Token: 0x06000BF1 RID: 3057 RVA: 0x0005AEA9 File Offset: 0x000590A9
		[DefaultValue(true)]
		[Description("Indicates whether today's date its framed.")]
		public bool TodayRect
		{
			get
			{
				return this.m;
			}
			set
			{
				if (this.m != value)
				{
					this.m = value;
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000BF2 RID: 3058 RVA: 0x0005AEC1 File Offset: 0x000590C1
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public WorkingHoursSchema WorkingHourSchema
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x0005AEC9 File Offset: 0x000590C9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWorkingHourSchema()
		{
			return this.a.a();
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x0005AED6 File Offset: 0x000590D6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWorkingHourSchema()
		{
			this.a.a();
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000BF5 RID: 3061 RVA: 0x0005AEE3 File Offset: 0x000590E3
		// (set) Token: 0x06000BF6 RID: 3062 RVA: 0x0005AEEB File Offset: 0x000590EB
		[DefaultValue(true)]
		[Description("Indicates whether the first days of the previous and next month will be displayed in the Calendar")]
		public bool ShowTrailingDays
		{
			get
			{
				return this.n;
			}
			set
			{
				if (this.n != value)
				{
					this.n = value;
					this.r();
					this.b(true);
					this.c(true);
					this.x();
					base.Invalidate();
				}
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000BF7 RID: 3063 RVA: 0x0005AF1D File Offset: 0x0005911D
		// (set) Token: 0x06000BF8 RID: 3064 RVA: 0x0005AF28 File Offset: 0x00059128
		[Localizable(true)]
		[Description("The maximum allowable date.")]
		public DateTime MaxDate
		{
			get
			{
				return this.e;
			}
			set
			{
				if (this.e != value.Date)
				{
					if (value.Date < this.f)
					{
						throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᒉᒶᓊᓡᒭᓊᓝᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓑᓊᓗᒉᓝᓑᓎᒉᒶᓒᓗᒭᓊᓝᓎ"));
					}
					if (value.Date > new DateTime(9998, 12, 31))
					{
						throw new ArgumentOutOfRangeException(value.ToShortDateString() + global::a.a("ᒉᓒᓜᒉᓗᓘᓝᒉᓊᒉᓟᓊᓕᓒᓍᒉᓟᓊᓕᓞᓎᒉᓏᓘᓛᒉᒐᒶᓊᓡᒭᓊᓝᓎᒐᒗᒉᒉᒐᒶᓊᓡᒭᓊᓝᓎᒐᒉᓖᓞᓜᓝᒉᓋᓎᒉᓕᓘᓠᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒚᒛᒘᒜᒚᒘᒢᒢᒢᒡ"));
					}
					this.e = value.Date;
					if (this.a != null && this.SelectionStyle == CalendarSelectionStyle.Schedule)
					{
						this.a.MaxDate = this.e;
					}
					this.a.a = this.e;
					DateTime t = this.a.AddMonths(1);
					if (this.a.Length > 1)
					{
						t = this.a.AddMonths(this.a.Length - 1);
					}
					t = new DateTime(t.Year, t.Month, DateTime.DaysInMonth(t.Year, t.Month));
					if (this.e < t)
					{
						this.FirstMonth = this.e.AddMonths(-(this.a.Length - 1));
					}
				}
			}
		}

		// Token: 0x06000BF9 RID: 3065 RVA: 0x0005B074 File Offset: 0x00059274
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMaxDate()
		{
			this.MaxDate = DateTime.MaxValue.Date.AddYears(-1);
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x0005B0A0 File Offset: 0x000592A0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMaxDate()
		{
			return !this.e.Equals(DateTime.MaxValue.Date.AddYears(-1));
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x0005B0D1 File Offset: 0x000592D1
		// (set) Token: 0x06000BFC RID: 3068 RVA: 0x0005B0DC File Offset: 0x000592DC
		[TypeConverter(typeof(System.ComponentModel.DateTimeConverter))]
		[Editor(typeof(DateTimeEditor), typeof(UITypeEditor))]
		[Localizable(true)]
		[Description("The minimum allowable date.")]
		public DateTime MinDate
		{
			get
			{
				return this.f;
			}
			set
			{
				if (this.f != value.Date)
				{
					if (value.Date > this.e)
					{
						throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᒉᒶᓒᓗᒭᓊᓝᓎᒉᓖᓞᓜᓝᒉᓋᓎᒉᓕᓘᓠᓎᓛᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓑᓊᓗᒉᓝᓑᓎᒉᒶᓊᓡᒭᓊᓝᓎ"));
					}
					if (value.Date < new DateTime(1, 2, 1))
					{
						throw new ArgumentOutOfRangeException(value.ToShortDateString() + global::a.a("ᒉᓒᓜᒉᓗᓘᓝᒉᓊᒉᓟᓊᓕᓒᓍᒉᓟᓊᓕᓞᓎᒉᓏᓘᓛᒉᒐᒶᓒᓗᒭᓊᓝᓎᒐᒗᒉᒉᒐᒶᓒᓗᒭᓊᓝᓎᒐᒉᓖᓞᓜᓝᒉᓋᓎᒉᓐᓛᓎᓊᓝᓎᓛᒉᓝᓑᓊᓗᒉᓘᓛᒉᓎᓚᓞᓊᓕᒉᓝᓘᒉᒛᒘᒚᒘᒙᒙᒙᒚ"));
					}
					this.f = value.Date;
					if (this.a != null && this.SelectionStyle == CalendarSelectionStyle.Schedule)
					{
						this.a.MinDate = this.f;
					}
					this.a.b = this.f;
					if (this.f > this.FirstMonth)
					{
						this.FirstMonth = this.f;
					}
				}
			}
		}

		// Token: 0x06000BFD RID: 3069 RVA: 0x0005B1B8 File Offset: 0x000593B8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMinDate()
		{
			return !this.f.Equals(DateTime.MinValue.AddMonths(1));
		}

		// Token: 0x06000BFE RID: 3070 RVA: 0x0005B1E4 File Offset: 0x000593E4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMinDate()
		{
			this.MinDate = DateTime.MinValue.AddMonths(1);
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000BFF RID: 3071 RVA: 0x0005B205 File Offset: 0x00059405
		// (set) Token: 0x06000C00 RID: 3072 RVA: 0x0005B210 File Offset: 0x00059410
		[DefaultValue(CalendarSelectionStyle.Single)]
		[Description("The date selection mode on the Calendar control that specifies whether the user can select a single day, a range, or multiples days without been contiguous.")]
		public CalendarSelectionStyle SelectionStyle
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
					if (this.a == CalendarSelectionStyle.Range)
					{
						if (this.c.a())
						{
							this.SelectionRange = new DateRange(this.c, this.c);
							return;
						}
						this.SelectionRange = this.c;
						return;
					}
					else if (this.a == CalendarSelectionStyle.Schedule && this.a != null)
					{
						if (this.a(this.a.FirstDayOfWeek) != this.a)
						{
							this.a.FirstDayOfWeek = this.a(this.a);
						}
						this.f = this.a.MinDate;
						this.a.b = this.f;
						this.MaxDate = this.a.MaxDate;
						if (this.f > this.FirstMonth)
						{
							this.FirstMonth = this.f;
						}
						if (this.a.Dates.Count > 0)
						{
							DateTime[] array = new DateTime[this.a.Dates.Count];
							int num = 0;
							this.e = false;
							foreach (object obj in this.a.Dates)
							{
								DateTime dateTime = (DateTime)obj;
								array.SetValue(dateTime, num);
								num++;
							}
							if (array.Length > 0)
							{
								this.e(array[0]);
							}
							this.SelectedDates = array;
						}
					}
				}
			}
		}

		// Token: 0x06000C01 RID: 3073 RVA: 0x0005B3B8 File Offset: 0x000595B8
		private bool a(ArrayList A_1)
		{
			if (this.d == null)
			{
				return A_1.Count <= 0;
			}
			if (A_1.Count != this.d.Length)
			{
				return false;
			}
			foreach (DateTime dateTime in this.d)
			{
				if (!A_1.Contains(dateTime))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000C02 RID: 3074 RVA: 0x0005B424 File Offset: 0x00059624
		private void B()
		{
			ArrayList arrayList = new ArrayList();
			if (this.a == CalendarSelectionStyle.Free || this.a == CalendarSelectionStyle.Schedule)
			{
				this.c = new DateTime[this.a.Count];
				foreach (object obj in this.a)
				{
					DateTime dateTime = (DateTime)obj;
					arrayList.Add(dateTime);
				}
				arrayList.Sort();
				for (int i = 0; i < arrayList.Count; i++)
				{
					DateTime dateTime2 = (DateTime)arrayList[i];
					this.c.SetValue(dateTime2, i);
				}
			}
			else if (this.a == CalendarSelectionStyle.Range)
			{
				int num = this.a(this.c.Start, this.c.End);
				this.c = new DateTime[num];
				DateTime dateTime3 = this.c.Start;
				int num2 = 0;
				while (dateTime3 <= this.c.End)
				{
					this.c.SetValue(dateTime3, num2);
					arrayList.Add(dateTime3);
					dateTime3 = dateTime3.AddDays(1.0);
					num2++;
				}
			}
			else
			{
				this.c = new DateTime[1];
				this.c.SetValue(this.CurrentDate, 0);
				arrayList.Add(this.CurrentDate);
			}
			if (!this.a(arrayList))
			{
				this.d = this.c;
				EventArgs eventArgs = new EventArgs();
				this.OnSelectionChanged(eventArgs);
			}
		}

		// Token: 0x06000C03 RID: 3075 RVA: 0x0005B5E8 File Offset: 0x000597E8
		private bool C()
		{
			if (this.d == null || this.d.Length == 0)
			{
				return false;
			}
			DateTime dateTime = this.d[0];
			for (int i = 1; i < this.d.Length; i++)
			{
				DateTime d = this.d[i];
				if (d != dateTime.AddDays(1.0))
				{
					return false;
				}
				dateTime = dateTime.AddDays(1.0);
			}
			return true;
		}

		// Token: 0x06000C04 RID: 3076 RVA: 0x0005B66C File Offset: 0x0005986C
		private bool D()
		{
			if (this.a.m)
			{
				if (this.a.Count == 1)
				{
					return true;
				}
				if (this.a.Count == this.a.Dates.Count)
				{
					foreach (object obj in this.a)
					{
						DateTime date = (DateTime)obj;
						if (!this.a.Dates.Contains(date))
						{
							return false;
						}
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000C05 RID: 3077 RVA: 0x0005B714 File Offset: 0x00059914
		private void E()
		{
			if (this.p || !this.a.Created || this.a.Dates.Count == 0)
			{
				return;
			}
			if (!this.a.B())
			{
				this.o = false;
				this.p = true;
				this.H();
				this.p = false;
				return;
			}
			this.o = true;
			bool flag = false;
			if (this.a.Count % 7 != 0)
			{
				flag = true;
			}
			else if (this.a.View == ScheduleView.DayView)
			{
				flag = true;
			}
			else if (!this.C())
			{
				flag = true;
			}
			else if (this.a.View == ScheduleView.WorkWeek)
			{
				flag = true;
			}
			if (this.a.Count <= 14 && !this.e && flag && !this.q)
			{
				if (this.D())
				{
					this.a.Date = (DateTime)this.a[0];
				}
				else
				{
					this.a.View = ScheduleView.DayView;
					this.a.Dates.a();
					foreach (object obj in this.a)
					{
						DateTime a_ = (DateTime)obj;
						this.a.Dates.a(a_);
					}
					this.a.e = this.a.Dates[0];
					this.a.aR();
					this.a.@as();
				}
			}
			else
			{
				ArrayList arrayList = new ArrayList();
				foreach (DateTime dateTime in this.d)
				{
					arrayList.Add(dateTime);
				}
				int num = arrayList.Count / 7;
				if (num > 1)
				{
					this.a.Weeks = num;
					this.a.View = ScheduleView.MonthView;
				}
				else
				{
					this.a.View = ScheduleView.WeekView;
				}
				arrayList.Sort();
				DateTime date = (DateTime)arrayList[0];
				if (date.DayOfWeek == DayOfWeek.Sunday)
				{
					date = date.AddDays(1.0);
				}
				this.a.Date = date;
				this.d = new DateRange((DateTime)arrayList[0], (DateTime)arrayList[arrayList.Count - 1]);
			}
			this.o = false;
		}

		// Token: 0x06000C06 RID: 3078 RVA: 0x0005B9A4 File Offset: 0x00059BA4
		private void F()
		{
			if (this.a == CalendarSelectionStyle.Free || this.a == CalendarSelectionStyle.Schedule)
			{
				Region region = new Region(Rectangle.Empty);
				this.G();
				this.d = new DateRange(DateTime.MinValue, DateTime.MinValue);
				for (int i = 0; i < this.d.Length; i++)
				{
					DateTime dateTime = this.d[i];
					this.a.Add(dateTime);
					JNSBD jnsbd = this.f(dateTime);
					if (jnsbd != null)
					{
						jnsbd.e(true);
						region.Union(jnsbd.a());
					}
				}
				if (this.d.Length > 0)
				{
					this.b = this.d[0];
				}
				base.Invalidate(region);
				region.Dispose();
				return;
			}
			if (this.a == CalendarSelectionStyle.Range)
			{
				ArrayList arrayList = new ArrayList();
				foreach (DateTime dateTime2 in this.d)
				{
					arrayList.Add(dateTime2);
				}
				arrayList.Sort();
				DateRange selectionRange = new DateRange((DateTime)arrayList[0], (DateTime)arrayList[arrayList.Count - 1]);
				this.SelectionRange = selectionRange;
				return;
			}
			if (this.d.Length > 0)
			{
				this.CurrentDate = this.d[0];
			}
		}

		// Token: 0x06000C07 RID: 3079 RVA: 0x0005BB18 File Offset: 0x00059D18
		private void a(DateTime[] A_1)
		{
			if (this.d != A_1)
			{
				ArrayList arrayList = new ArrayList();
				int num = 42;
				if (this.a == CalendarSelectionStyle.Single)
				{
					num = 1;
				}
				else if (this.a != CalendarSelectionStyle.Schedule)
				{
					num = this.k;
				}
				int num2 = 0;
				if (A_1 != null)
				{
					foreach (DateTime dateTime in A_1)
					{
						if (num2 >= num)
						{
							break;
						}
						arrayList.Add(dateTime);
						num2++;
					}
				}
				if (this.d == null || !this.a(arrayList))
				{
					this.d = A_1;
					if (this.d != null)
					{
						this.F();
						if (this.d.Length > 0)
						{
							this.d = this.d[0];
							this.b = this.d;
						}
						if (this.d.Length > 14 || (this.a != null && this.a.View != ScheduleView.DayView && this.a.View != ScheduleView.WorkWeek))
						{
							this.e = new DateRange(this.a(this.d), this.b(this.d));
							this.e = true;
						}
					}
					else
					{
						this.G();
					}
					this.c = A_1;
				}
				base.Invalidate();
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000C08 RID: 3080 RVA: 0x0005BC5D File Offset: 0x00059E5D
		// (set) Token: 0x06000C09 RID: 3081 RVA: 0x0005BC68 File Offset: 0x00059E68
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public DateTime[] SelectedDates
		{
			get
			{
				return this.d;
			}
			set
			{
				if (this.d != value)
				{
					ArrayList arrayList = new ArrayList();
					int num = 42;
					if (this.a == CalendarSelectionStyle.Single)
					{
						num = 1;
					}
					else if (this.a != CalendarSelectionStyle.Schedule)
					{
						num = this.k;
					}
					int num2 = 0;
					if (value != null)
					{
						for (int i = 0; i < value.Length; i++)
						{
							DateTime dateTime = value[i];
							if (num2 >= num)
							{
								break;
							}
							arrayList.Add(dateTime);
							num2++;
						}
					}
					if (this.d == null || !this.a(arrayList))
					{
						this.d = value;
						if (this.d != null)
						{
							this.F();
							if (this.d.Length > 0)
							{
								this.d = this.d[0];
								this.b = this.d;
							}
							if (this.d.Length > 14 || (this.a != null && this.a.View != ScheduleView.DayView && this.a.View != ScheduleView.WorkWeek))
							{
								this.e = new DateRange(this.a(this.d), this.b(this.d));
								this.e = true;
							}
						}
						else
						{
							this.G();
						}
						this.c = value;
						EventArgs eventArgs = new EventArgs();
						this.OnSelectionChanged(eventArgs);
					}
					base.Invalidate();
				}
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000C0A RID: 3082 RVA: 0x0005BDBC File Offset: 0x00059FBC
		// (set) Token: 0x06000C0B RID: 3083 RVA: 0x0005BE30 File Offset: 0x0005A030
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public DateRange SelectionRange
		{
			get
			{
				if (this.a != CalendarSelectionStyle.Range)
				{
					if (this.C())
					{
						this.c = new DateRange(this.d[0], this.d[this.d.Length - 1]);
					}
					else
					{
						this.c = new DateRange(DateTime.MinValue, DateTime.MinValue);
					}
				}
				return this.c;
			}
			set
			{
				Region region = new Region(Rectangle.Empty);
				DateRange dateRange = value;
				if (dateRange.Start > dateRange.End)
				{
					DateTime dateTime = dateRange.Start;
					dateRange.Start = dateRange.End;
					dateRange.End = dateTime;
				}
				int num = this.a(dateRange.Start, dateRange.End);
				if (num > this.k)
				{
					if (this.b == DateTime.MinValue)
					{
						dateRange.End = dateRange.Start.AddDays((double)this.k);
					}
					else if (this.b > dateRange.Start)
					{
						dateRange.Start = this.b.AddDays((double)(-(double)this.k + 1));
					}
					else
					{
						dateRange.End = this.b.AddDays((double)(this.k - 1));
					}
				}
				if (dateRange.Start == this.c.Start && dateRange.End == this.c.End)
				{
					return;
				}
				if (!this.c.a())
				{
					DateTime dateTime = this.c.Start;
					while (dateTime <= this.c.End)
					{
						JNSBD jnsbd = this.f(dateTime);
						if (jnsbd != null)
						{
							jnsbd.e(false);
							region.Union(jnsbd.a());
						}
						dateTime = dateTime.AddDays(1.0);
					}
				}
				if (dateRange.Start == DateTime.MinValue)
				{
					dateRange.Start = dateRange.End;
				}
				if (dateRange.End == DateTime.MinValue)
				{
					dateRange.End = dateRange.Start;
				}
				this.c = dateRange;
				if (!this.c.a())
				{
					DateTime dateTime = this.c.Start;
					while (dateTime <= this.c.End)
					{
						JNSBD jnsbd = this.f(dateTime);
						if (jnsbd != null)
						{
							jnsbd.e(true);
							region.Union(jnsbd.a());
						}
						dateTime = dateTime.AddDays(1.0);
					}
				}
				base.Invalidate(region);
				region.Dispose();
				this.B();
			}
		}

		// Token: 0x06000C0C RID: 3084 RVA: 0x0005C074 File Offset: 0x0005A274
		private void G()
		{
			Region region = new Region(Rectangle.Empty);
			for (int i = 0; i < this.a.Count; i++)
			{
				DateTime dateTime = (DateTime)this.a[i];
				JNSBD jnsbd = this.f(dateTime);
				if (jnsbd != null)
				{
					jnsbd.e(false);
					region.Union(jnsbd.a());
				}
				this.a.Remove(dateTime);
				i--;
			}
			base.Invalidate(region);
			region.Dispose();
		}

		// Token: 0x06000C0D RID: 3085 RVA: 0x0005C0F8 File Offset: 0x0005A2F8
		private bool b(DateRange A_1)
		{
			DateTime start = A_1.Start;
			while (start <= A_1.End)
			{
				if (!this.a.Contains(start))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000C0E RID: 3086 RVA: 0x0005C134 File Offset: 0x0005A334
		private void c(DateRange A_1)
		{
			Region region = new Region(Rectangle.Empty);
			DateTime dateTime = A_1.Start;
			while (dateTime <= A_1.End)
			{
				if (this.a.Contains(dateTime))
				{
					this.a.Remove(dateTime);
				}
				JNSBD jnsbd = this.f(dateTime);
				if (jnsbd != null)
				{
					jnsbd.e(false);
					region.Union(jnsbd.a());
				}
				dateTime = dateTime.AddDays(1.0);
			}
			if (A_1.Start == this.d.Start && A_1.End == this.d.End)
			{
				this.d = new DateRange(DateTime.MinValue, DateTime.MinValue);
			}
			base.Invalidate(region);
			region.Dispose();
		}

		// Token: 0x06000C0F RID: 3087 RVA: 0x0005C210 File Offset: 0x0005A410
		private void d(DateRange A_1)
		{
			Region region = new Region(Rectangle.Empty);
			if (A_1.Start == this.d.Start && A_1.End == this.d.End)
			{
				return;
			}
			if (!this.d.a())
			{
				this.c(this.d);
			}
			this.d = A_1;
			if (this.d.Start > this.d.End)
			{
				DateTime dateTime = this.d.Start;
				this.d.Start = this.d.End;
				this.d.End = dateTime;
			}
			int num = 42;
			if (this.a == CalendarSelectionStyle.Free)
			{
				num = this.k;
			}
			int num2 = this.a(this.d.Start, this.d.End);
			if (num2 > 8 && !this.q)
			{
				if (Control.ModifierKeys == Keys.Control && this.a.Count > 0)
				{
					num = 14 - this.a.Count;
				}
				else
				{
					this.q = true;
					this.e = new DateRange(this.a(this.b), this.b(this.b));
					this.d.Start = this.a(this.d.Start);
					this.d.End = this.b(this.d.End);
				}
			}
			num2 = this.a(this.d.Start, this.d.End);
			if (num2 > num)
			{
				if (this.q)
				{
					if (this.e.a())
					{
						this.d.End = this.d.Start.AddDays((double)num);
					}
					else if (this.e.Start > this.d.Start)
					{
						this.d.Start = this.e.End.AddDays((double)(-(double)num + 1));
						this.d.End = this.e.End;
					}
					else
					{
						this.d.End = this.e.Start.AddDays((double)(num - 1));
						this.d.Start = this.e.Start;
					}
				}
				else if (this.b == DateTime.MinValue)
				{
					this.d.End = this.d.Start.AddDays((double)num);
				}
				else if (this.b > this.d.Start)
				{
					this.d.Start = this.b.AddDays((double)(-(double)num + 1));
				}
				else
				{
					this.d.End = this.b.AddDays((double)(num - 1));
				}
			}
			if (!this.d.a())
			{
				DateTime dateTime = this.d.Start;
				while (dateTime <= this.d.End)
				{
					if (!this.a.Contains(dateTime))
					{
						this.a.Add(dateTime);
					}
					JNSBD jnsbd = this.f(dateTime);
					if (jnsbd != null)
					{
						jnsbd.e(true);
						region.Union(jnsbd.a());
					}
					dateTime = dateTime.AddDays(1.0);
				}
			}
			base.Invalidate(region);
			region.Dispose();
		}

		// Token: 0x06000C10 RID: 3088 RVA: 0x0005C5AC File Offset: 0x0005A7AC
		private void a(DateRange A_1, bool A_2)
		{
			Region region = new Region(Rectangle.Empty);
			int num = 42;
			if (this.a == CalendarSelectionStyle.Free)
			{
				num = this.k;
			}
			if (A_1.Start == this.d.Start && A_1.End == this.d.End && this.a.Count > 0)
			{
				return;
			}
			if (A_2)
			{
				if (!this.d.a())
				{
					this.c(this.d);
				}
			}
			else if (this.a.Count >= num)
			{
				return;
			}
			this.d = A_1;
			if (this.d.Start > this.d.End)
			{
				DateTime dateTime = this.d.Start;
				this.d.Start = this.d.End;
				this.d.End = dateTime;
			}
			int num2 = this.a(this.d.Start, this.d.End);
			num -= this.a.Count;
			if (num > 0 && num2 > num)
			{
				if (this.b == DateTime.MinValue)
				{
					this.d.End = this.d.Start.AddDays((double)num);
				}
				else if (this.b > this.d.Start)
				{
					this.d.Start = this.b.AddDays((double)(-(double)num + 1));
				}
				else
				{
					this.d.End = this.b.AddDays((double)(num - 1));
				}
			}
			if (this.d.Start == DateTime.MinValue)
			{
				this.d.Start = this.d.End;
			}
			if (this.d.End == DateTime.MinValue)
			{
				this.d.End = this.d.Start;
			}
			if (!this.d.a())
			{
				DateTime dateTime = this.d.Start;
				while (dateTime <= this.d.End)
				{
					if (!this.a.Contains(dateTime))
					{
						this.a.Add(dateTime);
					}
					JNSBD jnsbd = this.f(dateTime);
					if (jnsbd != null)
					{
						jnsbd.e(true);
						region.Union(jnsbd.a());
					}
					dateTime = dateTime.AddDays(1.0);
				}
			}
			base.Invalidate(region);
			region.Dispose();
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000C11 RID: 3089 RVA: 0x0005C843 File Offset: 0x0005AA43
		// (set) Token: 0x06000C12 RID: 3090 RVA: 0x0005C84B File Offset: 0x0005AA4B
		[DefaultValue(7)]
		[Description("The maximum number of days that can be selected in the Calendar control.")]
		public int MaxSelectionCount
		{
			get
			{
				return this.k;
			}
			set
			{
				if (this.k != value)
				{
					this.k = value;
					if (this.a == CalendarSelectionStyle.Range)
					{
						this.SelectionRange = this.c;
						return;
					}
					if (this.a == CalendarSelectionStyle.Free)
					{
						base.Invalidate();
					}
				}
			}
		}

		// Token: 0x06000C13 RID: 3091 RVA: 0x0005C884 File Offset: 0x0005AA84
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

		// Token: 0x06000C14 RID: 3092 RVA: 0x0005C8BC File Offset: 0x0005AABC
		private void a(object A_1, AppointmentChangeEventArgs A_2)
		{
			if (A_2.PropertyChanged == AppointmentChange.StartTime || A_2.PropertyChanged == AppointmentChange.EndTime || A_2.PropertyChanged == AppointmentChange.StartTimeEndTime)
			{
				this.v();
			}
		}

		// Token: 0x06000C15 RID: 3093 RVA: 0x0005C8DF File Offset: 0x0005AADF
		private bool b(object A_1)
		{
			return this.a == BoldDatesMode.All || this.a.CurrentOwner == null || this.a.CurrentOwner.a(A_1);
		}

		// Token: 0x06000C16 RID: 3094 RVA: 0x0005C914 File Offset: 0x0005AB14
		private void a(object A_1, AppointmentEventArgs A_2)
		{
			if (this.a != null && this.a != BoldDatesMode.None && this.a != null)
			{
				if (!this.b(A_2.Appointment.d))
				{
					return;
				}
				if (A_2.Appointment.IsRecurring)
				{
					return;
				}
				if (this.a == null)
				{
					this.v();
				}
				if (this.a.Start < A_2.Appointment.EndTime && A_2.Appointment.StartTime < this.a.End)
				{
					DateTime dateTime = A_2.Appointment.StartTime.Date;
					while (A_2.Appointment.StartTime.Date <= dateTime && A_2.Appointment.EndTime > dateTime)
					{
						JNSBD jnsbd = this.f(dateTime);
						if (jnsbd != null)
						{
							jnsbd.d(true);
							if (!this.a.Contains(dateTime))
							{
								this.a.a(dateTime);
							}
						}
						dateTime = dateTime.AddDays(1.0);
					}
				}
			}
			base.Invalidate();
		}

		// Token: 0x06000C17 RID: 3095 RVA: 0x0005CA3C File Offset: 0x0005AC3C
		private void d(object A_1, EventArgs A_2)
		{
			if (this.a != null && this.a != BoldDatesMode.None)
			{
				try
				{
					this.v();
				}
				catch
				{
				}
				base.Invalidate();
			}
		}

		// Token: 0x06000C18 RID: 3096 RVA: 0x0005CA7C File Offset: 0x0005AC7C
		private void e(object A_1, EventArgs A_2)
		{
			if (this.a != null && this.a != BoldDatesMode.None)
			{
				this.v();
				base.Invalidate();
			}
		}

		// Token: 0x06000C19 RID: 3097 RVA: 0x0005CA9B File Offset: 0x0005AC9B
		private void b(object A_1, AppointmentEventArgs A_2)
		{
			if (this.a != null && this.a.P && this.a != BoldDatesMode.None)
			{
				this.v();
			}
			base.Invalidate();
		}

		// Token: 0x06000C1A RID: 3098 RVA: 0x0005CAC7 File Offset: 0x0005ACC7
		private void f(object A_1, EventArgs A_2)
		{
			this.H();
		}

		// Token: 0x06000C1B RID: 3099 RVA: 0x0005CAD0 File Offset: 0x0005ACD0
		private void H()
		{
			if (this.a == CalendarSelectionStyle.Schedule && !this.o)
			{
				DateTime[] array = new DateTime[this.a.Dates.Count];
				int num = 0;
				this.e = false;
				foreach (object obj in this.a.Dates)
				{
					DateTime dateTime = (DateTime)obj;
					array.SetValue(dateTime, num);
					num++;
				}
				if (array.Length > 0)
				{
					this.e(array[0]);
				}
				this.SelectedDates = array;
			}
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x0005CB90 File Offset: 0x0005AD90
		private void g(object A_1, EventArgs A_2)
		{
			if (this.a == CalendarSelectionStyle.Schedule)
			{
				this.MinDate = this.a.MinDate;
			}
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x0005CBAC File Offset: 0x0005ADAC
		private void h(object A_1, EventArgs A_2)
		{
			if (this.a == CalendarSelectionStyle.Schedule)
			{
				this.MaxDate = this.a.MaxDate;
			}
		}

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x06000C1E RID: 3102 RVA: 0x0005CBC8 File Offset: 0x0005ADC8
		// (remove) Token: 0x06000C1F RID: 3103 RVA: 0x0005CBDB File Offset: 0x0005ADDB
		[Description("Event fired when the range of dates displayed by the Calendar is changed.")]
		public event EventHandler DatesChanged
		{
			add
			{
				base.Events.AddHandler(Calendar.b, value);
			}
			remove
			{
				base.Events.RemoveHandler(Calendar.b, value);
			}
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x0005CBF0 File Offset: 0x0005ADF0
		protected virtual void OnDatesChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Calendar.b] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06000C21 RID: 3105 RVA: 0x0005CC1E File Offset: 0x0005AE1E
		// (remove) Token: 0x06000C22 RID: 3106 RVA: 0x0005CC31 File Offset: 0x0005AE31
		[Description("Event fired when the CurrentDate property changes.")]
		public event EventHandler CurrentDateChanged
		{
			add
			{
				base.Events.AddHandler(Calendar.c, value);
			}
			remove
			{
				base.Events.RemoveHandler(Calendar.c, value);
			}
		}

		// Token: 0x06000C23 RID: 3107 RVA: 0x0005CC44 File Offset: 0x0005AE44
		protected virtual void OnCurrentDateChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Calendar.c] as EventHandler;
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x06000C24 RID: 3108 RVA: 0x0005CC72 File Offset: 0x0005AE72
		// (remove) Token: 0x06000C25 RID: 3109 RVA: 0x0005CC85 File Offset: 0x0005AE85
		[Description("Event fired when the current selection of days changes.")]
		public event EventHandler SelectionChanged
		{
			add
			{
				base.Events.AddHandler(Calendar.d, value);
			}
			remove
			{
				base.Events.RemoveHandler(Calendar.d, value);
			}
		}

		// Token: 0x06000C26 RID: 3110 RVA: 0x0005CC98 File Offset: 0x0005AE98
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			this.k();
			base.Invalidate();
		}

		// Token: 0x06000C27 RID: 3111 RVA: 0x0005CCB0 File Offset: 0x0005AEB0
		protected virtual void OnSelectionChanged(EventArgs e)
		{
			EventHandler eventHandler = base.Events[Calendar.d] as EventHandler;
			if (this.a == CalendarSelectionStyle.Schedule && this.a != null)
			{
				this.E();
				if (this.a == CalendarSelectionStyle.Schedule && !this.o)
				{
					DateTime[] array = new DateTime[this.a.Dates.Count];
					int num = 0;
					this.e = false;
					foreach (object obj in this.a.Dates)
					{
						DateTime dateTime = (DateTime)obj;
						array.SetValue(dateTime, num);
						num++;
					}
					if (array.Length > 0)
					{
						this.e(array[0]);
					}
					this.a(array);
					base.Update();
				}
			}
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x04000536 RID: 1334
		private bool a;

		// Token: 0x04000537 RID: 1335
		private IContainer a;

		// Token: 0x04000538 RID: 1336
		private DateRange a;

		// Token: 0x04000539 RID: 1337
		private Timer a;

		// Token: 0x0400053A RID: 1338
		private JNSAH a;

		// Token: 0x0400053B RID: 1339
		private JNSAI[,] a = new JNSAI[0, 0];

		// Token: 0x0400053C RID: 1340
		private ScheduleLicenseProvider.a a;

		// Token: 0x0400053D RID: 1341
		private Cursor a;

		// Token: 0x0400053E RID: 1342
		private static readonly object a = new object();

		// Token: 0x0400053F RID: 1343
		private static bool b;

		// Token: 0x04000540 RID: 1344
		private Schedule a;

		// Token: 0x04000541 RID: 1345
		internal Font a;

		// Token: 0x04000542 RID: 1346
		private DateRange b = new DateRange(DateTime.MinValue, DateTime.MinValue);

		// Token: 0x04000543 RID: 1347
		private bool c;

		// Token: 0x04000544 RID: 1348
		private bool d;

		// Token: 0x04000545 RID: 1349
		private bool e;

		// Token: 0x04000546 RID: 1350
		private Appearance a = Appearance.Light3D;

		// Token: 0x04000547 RID: 1351
		private JNSBD a;

		// Token: 0x04000548 RID: 1352
		private JNSAI a;

		// Token: 0x04000549 RID: 1353
		private JNSAI b;

		// Token: 0x0400054A RID: 1354
		private float a;

		// Token: 0x0400054B RID: 1355
		private Color a = Color.Empty;

		// Token: 0x0400054C RID: 1356
		private Brush a;

		// Token: 0x0400054D RID: 1357
		private Pen a;

		// Token: 0x0400054E RID: 1358
		private JNSV a;

		// Token: 0x0400054F RID: 1359
		private Font b;

		// Token: 0x04000550 RID: 1360
		private CalendarWeekRule a;

		// Token: 0x04000551 RID: 1361
		private bool f;

		// Token: 0x04000552 RID: 1362
		private int a;

		// Token: 0x04000553 RID: 1363
		private int b;

		// Token: 0x04000554 RID: 1364
		private int c;

		// Token: 0x04000555 RID: 1365
		private int d;

		// Token: 0x04000556 RID: 1366
		private Rectangle[] a = new Rectangle[2];

		// Token: 0x04000557 RID: 1367
		private VisualStyle a = VisualStyle.Standard;

		// Token: 0x04000558 RID: 1368
		private VisualStyleManager a;

		// Token: 0x04000559 RID: 1369
		private Office2007ColorScheme a;

		// Token: 0x0400055A RID: 1370
		private Color b;

		// Token: 0x0400055B RID: 1371
		private string a;

		// Token: 0x0400055C RID: 1372
		private JanusColorScheme a;

		// Token: 0x0400055D RID: 1373
		private bool g = true;

		// Token: 0x0400055E RID: 1374
		private bool? a;

		// Token: 0x0400055F RID: 1375
		private bool h;

		// Token: 0x04000560 RID: 1376
		private bool i = true;

		// Token: 0x04000561 RID: 1377
		private AlphaMode a = AlphaMode.Opaque;

		// Token: 0x04000562 RID: 1378
		private AlphaMode b;

		// Token: 0x04000563 RID: 1379
		private AlphaMode c;

		// Token: 0x04000564 RID: 1380
		private int e = 255;

		// Token: 0x04000565 RID: 1381
		private BorderStyle a = BorderStyle.SunkenLight3D;

		// Token: 0x04000566 RID: 1382
		private bool j;

		// Token: 0x04000567 RID: 1383
		private bool k = true;

		// Token: 0x04000568 RID: 1384
		private int f;

		// Token: 0x04000569 RID: 1385
		private int g;

		// Token: 0x0400056A RID: 1386
		private JNSAI c;

		// Token: 0x0400056B RID: 1387
		private string[] a = new string[7];

		// Token: 0x0400056C RID: 1388
		private BoldDatesMode a = BoldDatesMode.All;

		// Token: 0x0400056D RID: 1389
		private DateCollection a;

		// Token: 0x0400056E RID: 1390
		private CalendarDayOfWeek a = CalendarDayOfWeek.Default;

		// Token: 0x0400056F RID: 1391
		private DayOfWeekAbbreviation a;

		// Token: 0x04000570 RID: 1392
		private Rectangle a = Rectangle.Empty;

		// Token: 0x04000571 RID: 1393
		private Size a = Size.Empty;

		// Token: 0x04000572 RID: 1394
		private bool l = true;

		// Token: 0x04000573 RID: 1395
		private DateTime a;

		// Token: 0x04000574 RID: 1396
		private int h;

		// Token: 0x04000575 RID: 1397
		private int i = 1;

		// Token: 0x04000576 RID: 1398
		private int j;

		// Token: 0x04000577 RID: 1399
		private Font c;

		// Token: 0x04000578 RID: 1400
		private DateTime[] a = new DateTime[0];

		// Token: 0x04000579 RID: 1401
		private DateTime[] b = new DateTime[0];

		// Token: 0x0400057A RID: 1402
		private DateTime b;

		// Token: 0x0400057B RID: 1403
		private DateTime c = DateTime.MinValue;

		// Token: 0x0400057C RID: 1404
		private DateTime d = DateTime.MinValue;

		// Token: 0x0400057D RID: 1405
		private ScheduleFormatStyle a;

		// Token: 0x0400057E RID: 1406
		private ScheduleFormatStyle b;

		// Token: 0x0400057F RID: 1407
		private ScheduleWatermarkImage a;

		// Token: 0x04000580 RID: 1408
		private ImageDrawMode a;

		// Token: 0x04000581 RID: 1409
		private HideSelection a = HideSelection.HighlightInactive;

		// Token: 0x04000582 RID: 1410
		private ScheduleFormatStyle c;

		// Token: 0x04000583 RID: 1411
		private ScheduleFormatStyle d;

		// Token: 0x04000584 RID: 1412
		private ScheduleFormatStyle e;

		// Token: 0x04000585 RID: 1413
		private ScheduleFormatStyle f;

		// Token: 0x04000586 RID: 1414
		private ScheduleFormatStyle g;

		// Token: 0x04000587 RID: 1415
		private ScheduleFormatStyle h;

		// Token: 0x04000588 RID: 1416
		private ScheduleFormatStyle i;

		// Token: 0x04000589 RID: 1417
		private Color c = Color.DarkRed;

		// Token: 0x0400058A RID: 1418
		private bool m = true;

		// Token: 0x0400058B RID: 1419
		private WorkingHoursSchema a;

		// Token: 0x0400058C RID: 1420
		private bool n = true;

		// Token: 0x0400058D RID: 1421
		private DateTime e = DateTime.MaxValue.Date.AddYears(-1);

		// Token: 0x0400058E RID: 1422
		private DateTime f = DateTime.MinValue.AddMonths(1);

		// Token: 0x0400058F RID: 1423
		private CalendarSelectionStyle a;

		// Token: 0x04000590 RID: 1424
		private DateTime[] c;

		// Token: 0x04000591 RID: 1425
		private bool o;

		// Token: 0x04000592 RID: 1426
		private bool p;

		// Token: 0x04000593 RID: 1427
		private DateTime[] d = new DateTime[0];

		// Token: 0x04000594 RID: 1428
		private ArrayList a = new ArrayList();

		// Token: 0x04000595 RID: 1429
		private DateRange c = new DateRange(DateTime.Today, DateTime.Today);

		// Token: 0x04000596 RID: 1430
		private DateRange d = new DateRange(DateTime.MinValue, DateTime.MinValue);

		// Token: 0x04000597 RID: 1431
		private DateRange e = new DateRange(DateTime.MinValue, DateTime.MinValue);

		// Token: 0x04000598 RID: 1432
		private bool q;

		// Token: 0x04000599 RID: 1433
		private int k = 7;

		// Token: 0x0400059A RID: 1434
		private static readonly object b = new object();

		// Token: 0x0400059B RID: 1435
		private static readonly object c = new object();

		// Token: 0x0400059C RID: 1436
		private static readonly object d = new object();

		// Token: 0x02000078 RID: 120
		// (Invoke) Token: 0x06000C2A RID: 3114
		internal delegate void a(object selObject);
	}
}
