using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Resources;
using System.Windows.Forms;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000007 RID: 7
	public class SchedulePrintDocument : PrintDocument
	{
		// Token: 0x06000445 RID: 1093 RVA: 0x0002837C File Offset: 0x0002657C
		public SchedulePrintDocument()
		{
			this.f = DateTime.Now.ToShortDateString();
			this.e = string.Empty;
			this.d = string.Empty;
			this.b = string.Empty;
			this.a = string.Empty;
			this.c = string.Empty;
			this.d = new Font(global::a.a("ᒪᓛᓒᓊᓕ"), 6f);
			this.e = new Font(global::a.a("ᒪᓛᓒᓊᓕ"), 6f, FontStyle.Bold);
			this.a();
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00028481 File Offset: 0x00026681
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.a != null)
			{
				this.a.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x000284A0 File Offset: 0x000266A0
		private string a(string A_1, int A_2, int A_3)
		{
			string text;
			if (this.a.TimeFormat == TimeFormat.TwelveHours)
			{
				text = A_1.Replace(global::a.a("ᓄᒽᓒᓖᓎᒉᒹᓛᓒᓗᓝᓎᓍᓆ"), DateTime.Now.ToShortTimeString());
			}
			else
			{
				text = A_1.Replace(global::a.a("ᓄᒽᓒᓖᓎᒉᒹᓛᓒᓗᓝᓎᓍᓆ"), DateTime.Now.ToString(global::a.a("ᒎᒱᒣᓖᓖ")));
			}
			text = text.Replace(global::a.a("ᓄᒹᓊᓐᓎᒉᒌᓆ"), A_2.ToString());
			text = text.Replace(global::a.a("ᓄᒽᓘᓝᓊᓕᒉᒹᓊᓐᓎᓜᓆ"), A_3.ToString());
			text = text.Replace(global::a.a("ᓄᒭᓊᓝᓎᒉᒹᓛᓒᓗᓝᓎᓍᓆ"), DateTime.Today.ToShortDateString());
			return text.Replace(global::a.a("ᓄᒾᓜᓎᓛᒉᒷᓊᓖᓎᓆ"), SystemInformation.UserName);
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000448 RID: 1096 RVA: 0x00028569 File Offset: 0x00026769
		// (set) Token: 0x06000449 RID: 1097 RVA: 0x00028571 File Offset: 0x00026771
		[DefaultValue(MonthViewHeaderNaming.Automatic)]
		[Description("Specifies the rule for printing the date header when the Schedule control is on MonthView.")]
		public MonthViewHeaderNaming MonthViewHeaderNaming
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600044A RID: 1098 RVA: 0x0002857A File Offset: 0x0002677A
		// (set) Token: 0x0600044B RID: 1099 RVA: 0x00028582 File Offset: 0x00026782
		[DefaultValue(true)]
		[Description("Specifies whether the header displaying the date is printed.")]
		public bool ShowDateHeader
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600044C RID: 1100 RVA: 0x0002858B File Offset: 0x0002678B
		// (set) Token: 0x0600044D RID: 1101 RVA: 0x00028593 File Offset: 0x00026793
		[DefaultValue(null)]
		[Description("The Schedule control to print.")]
		public Schedule Schedule
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != this.a && value != null)
				{
					this.a = value;
					this.e = this.Schedule.CompressWeekEnds;
					this.a = this.a.Interval;
				}
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600044E RID: 1102 RVA: 0x000285CA File Offset: 0x000267CA
		// (set) Token: 0x0600044F RID: 1103 RVA: 0x000285F9 File Offset: 0x000267F9
		[Localizable(true)]
		[Description("Indicates the start time to print for the day view.")]
		public TimeSpan StartTime
		{
			get
			{
				if (this.a != null)
				{
					return (TimeSpan)this.a;
				}
				if (this.a != null)
				{
					return this.a.WorkStartTime;
				}
				return TimeSpan.Zero;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00028607 File Offset: 0x00026807
		public bool ShouldSerializeStartTime()
		{
			return this.a != null;
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x00028615 File Offset: 0x00026815
		public void ResetStartTime()
		{
			this.a = null;
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x0002861E File Offset: 0x0002681E
		private void a()
		{
			this.a = new Container();
			new ResourceManager(typeof(SchedulePrintDocument));
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x0002863C File Offset: 0x0002683C
		// (set) Token: 0x06000454 RID: 1108 RVA: 0x00028696 File Offset: 0x00026896
		[Description("Gets or sets a value indicating the end time to print for the day view.")]
		[Localizable(true)]
		public TimeSpan EndTime
		{
			get
			{
				if (!this.a.Equals(TimeSpan.Zero) || this.a == null)
				{
					return this.a;
				}
				if (this.a.WorkEndTime != TimeSpan.Zero)
				{
					return this.a.WorkEndTime;
				}
				return new TimeSpan(24, 0, 0);
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x000286AD File Offset: 0x000268AD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeEndTime()
		{
			return !this.a.Equals(TimeSpan.Zero);
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x000286C2 File Offset: 0x000268C2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetEndTime()
		{
			this.a = TimeSpan.Zero;
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x000286CF File Offset: 0x000268CF
		// (set) Token: 0x06000458 RID: 1112 RVA: 0x000286E5 File Offset: 0x000268E5
		[Description("The Font object to apply to the text displayed on the header section.")]
		[Localizable(true)]
		public Font HeaderFont
		{
			get
			{
				if (this.a == null)
				{
					return Control.DefaultFont;
				}
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x000286EE File Offset: 0x000268EE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHeaderFont()
		{
			return this.a != null;
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x000286FC File Offset: 0x000268FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHeaderFont()
		{
			this.a = null;
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x00028705 File Offset: 0x00026905
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x0002871B File Offset: 0x0002691B
		[Description("The Font object to apply to the text displayed on the footer section.")]
		[Localizable(true)]
		public Font FooterFont
		{
			get
			{
				if (this.b == null)
				{
					return Control.DefaultFont;
				}
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00028724 File Offset: 0x00026924
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFooterFont()
		{
			return this.b != null;
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x00028732 File Offset: 0x00026932
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFooterFont()
		{
			this.b = null;
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0002873B File Offset: 0x0002693B
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x00028743 File Offset: 0x00026943
		[Description("The text displayed in the header section on the left corner of the page.")]
		[DefaultValue("")]
		[Localizable(true)]
		public string HeaderLeft
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0002874C File Offset: 0x0002694C
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x00028754 File Offset: 0x00026954
		[Localizable(true)]
		[DefaultValue("")]
		[Description("The text displayed in the header section on the center of the page.")]
		public string HeaderCenter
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

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0002875D File Offset: 0x0002695D
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x00028765 File Offset: 0x00026965
		[Localizable(true)]
		[DefaultValue("")]
		[Description("The text displayed in the header section on the right corner of the page.")]
		public string HeaderRight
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

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0002876E File Offset: 0x0002696E
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x00028776 File Offset: 0x00026976
		[Localizable(true)]
		[DefaultValue("")]
		[Description("The text displayed in the footer section on the left corner of the page.")]
		public string FooterLeft
		{
			get
			{
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x0002877F File Offset: 0x0002697F
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x00028787 File Offset: 0x00026987
		[Localizable(true)]
		[DefaultValue("")]
		[Description("The text displayed in the footer section on the center of the page.")]
		public string FooterCenter
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
				this.b = false;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x00028797 File Offset: 0x00026997
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x0002879F File Offset: 0x0002699F
		[Localizable(true)]
		[Description("The text displayed in the footer section on the right corner of the page.")]
		public string FooterRight
		{
			get
			{
				return this.f;
			}
			set
			{
				this.f = value;
			}
		}

		// Token: 0x0600046B RID: 1131 RVA: 0x000287A8 File Offset: 0x000269A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFooterRight()
		{
			string strA = DateTime.Today.ToShortDateString();
			return string.Compare(strA, this.f, true) != 0;
		}

		// Token: 0x0600046C RID: 1132 RVA: 0x000287D8 File Offset: 0x000269D8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFooterRight()
		{
			this.FooterRight = DateTime.Today.ToShortDateString();
		}

		// Token: 0x0600046D RID: 1133 RVA: 0x000287F8 File Offset: 0x000269F8
		private void a(Graphics A_1, int A_2, int A_3, int A_4, int A_5)
		{
			Size size = Size.Empty;
			StringFormat stringFormat = new StringFormat();
			stringFormat.LineAlignment = StringAlignment.Center;
			stringFormat.FormatFlags = StringFormatFlags.NoWrap;
			Rectangle empty = Rectangle.Empty;
			int a_ = this.o;
			int a_2 = this.k;
			if (this.a.View == ScheduleView.DayView || this.a.View == ScheduleView.WorkWeek)
			{
				if (this.a == DayViewPrintMode.PagePerView)
				{
					a_ = 1;
				}
				else
				{
					a_ = this.a.a.Count;
				}
				a_2 = this.n + 1;
			}
			if (this.a.Length > 0)
			{
				string text = this.a(this.a, a_2, a_);
				size = A_1.MeasureString(text, this.HeaderFont, 0, stringFormat).ToSize();
				empty = new Rectangle(A_2, A_3 - size.Height, size.Width + 1, size.Height + 1);
				A_1.DrawString(text, this.HeaderFont, this.b, empty, stringFormat);
			}
			if (this.b.Length > 0)
			{
				string text2 = this.a(this.b, a_2, a_);
				size = A_1.MeasureString(text2, this.HeaderFont, 0, stringFormat).ToSize();
				empty = new Rectangle(A_2 + (A_4 - size.Width) / 2, A_3 - size.Height, size.Width + 1, size.Height + 1);
				A_1.DrawString(text2, this.HeaderFont, this.b, empty, stringFormat);
			}
			if (this.d.Length > 0)
			{
				string text3 = this.a(this.d, a_2, a_);
				size = A_1.MeasureString(text3, this.FooterFont, 0, stringFormat).ToSize();
				empty = new Rectangle(A_2, A_3 + A_5, size.Width + 1, size.Height + 1);
				A_1.DrawString(text3, this.FooterFont, this.b, empty, stringFormat);
			}
			if (this.e.Length > 0)
			{
				string text4 = this.a(this.e, a_2, a_);
				size = A_1.MeasureString(text4, this.FooterFont, 0, stringFormat).ToSize();
				empty = new Rectangle(A_2 + (A_4 - size.Width) / 2, A_3 + A_5, size.Width + 1, size.Height + 1);
				A_1.DrawString(text4, this.FooterFont, this.b, empty, stringFormat);
			}
			stringFormat.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
			if (this.c.Length > 0)
			{
				string text5 = this.a(this.c, a_2, a_);
				size = A_1.MeasureString(text5, this.HeaderFont, 0, stringFormat).ToSize();
				empty = new Rectangle(A_2 + A_4 - size.Width, A_3 - size.Height, size.Width + 1, size.Height + 1);
				A_1.DrawString(text5, this.HeaderFont, this.b, empty, stringFormat);
			}
			if (this.f.Length > 0)
			{
				string text6 = this.a(this.f, a_2, a_);
				size = A_1.MeasureString(text6, this.FooterFont, 0, stringFormat).ToSize();
				empty = new Rectangle(A_2 + A_4 - size.Width, A_3 + A_5, size.Width + 1, size.Height + 1);
				A_1.DrawString(text6, this.FooterFont, this.b, empty, stringFormat);
			}
			stringFormat.Dispose();
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600046E RID: 1134 RVA: 0x00028B7C File Offset: 0x00026D7C
		// (set) Token: 0x0600046F RID: 1135 RVA: 0x00028B84 File Offset: 0x00026D84
		[Description("The Font object to apply to the text displayed on the date header section.")]
		[Localizable(true)]
		public Font DateHeadingsFont
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					if (value == null)
					{
						throw new ArgumentNullException();
					}
					this.c = value;
				}
			}
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x00028B9F File Offset: 0x00026D9F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDateHeadingsFont()
		{
			return !this.c.Equals(new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 24f));
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x00028BC3 File Offset: 0x00026DC3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDateHeadingsFont()
		{
			this.c = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 24f);
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x00028BE0 File Offset: 0x00026DE0
		private DayOfWeek a(ScheduleDayOfWeek A_1)
		{
			if (A_1 <= ScheduleDayOfWeek.Wednesday)
			{
				switch (A_1)
				{
				case ScheduleDayOfWeek.Monday:
					return DayOfWeek.Monday;
				case ScheduleDayOfWeek.Sunday | ScheduleDayOfWeek.Monday:
					break;
				case ScheduleDayOfWeek.Tuesday:
					return DayOfWeek.Tuesday;
				default:
					if (A_1 == ScheduleDayOfWeek.Wednesday)
					{
						return DayOfWeek.Wednesday;
					}
					break;
				}
			}
			else
			{
				if (A_1 == ScheduleDayOfWeek.Thursday)
				{
					return DayOfWeek.Thursday;
				}
				if (A_1 == ScheduleDayOfWeek.Friday)
				{
					return DayOfWeek.Friday;
				}
				if (A_1 == ScheduleDayOfWeek.Saturday)
				{
					return DayOfWeek.Saturday;
				}
			}
			return DayOfWeek.Sunday;
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x00028C2C File Offset: 0x00026E2C
		private bool b()
		{
			string name = CultureInfo.CurrentCulture.Name;
			return string.Compare(name, global::a.a("ᓣᓑᒖᒬᒱᒼ"), true) == 0 || string.Compare(name, global::a.a("ᓣᓑᒖᒶᒸ"), true) == 0 || (string.Compare(name, global::a.a("ᓣᓑᒖᒬᒷ"), true) == 0 || string.Compare(name, global::a.a("ᓣᓑᒖᒼᒰ"), true) == 0) || string.Compare(name, global::a.a("ᓣᓑᒖᒽᓀ"), true) == 0 || string.Compare(name, global::a.a("ᓑᓎᒖᒲᒵ"), true) == 0;
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x00028CC0 File Offset: 0x00026EC0
		private void c()
		{
			bool flag = this.b();
			int num = (int)JNSW.a(this.a.FirstDayOfWeek);
			for (int i = 0; i < 7; i++)
			{
				if (num == 7)
				{
					num = 0;
				}
				string text = DateTimeFormatInfo.CurrentInfo.GetAbbreviatedDayName((DayOfWeek)num);
				if (!flag)
				{
					text = text.Substring(0, 1);
				}
				else
				{
					text = DateTimeFormatInfo.CurrentInfo.GetShortestDayName((DayOfWeek)num);
				}
				this.a[i] = text;
				num++;
			}
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x00028D2C File Offset: 0x00026F2C
		private void a(Graphics A_1, Point A_2)
		{
			try
			{
				this.a = new JNSAI(null);
				SizeF sizeF = A_1.MeasureString(global::a.a("ᒡᒡ"), this.d);
				int height = new Size((int)sizeF.Width, (int)sizeF.Height).Height + 6;
				sizeF = A_1.MeasureString(global::a.a("ᒡᒡ"), this.e);
				Size size = new Size((int)sizeF.Width, (int)sizeF.Height);
				int num = size.Width + 2;
				int a_ = size.Height + 3;
				for (int i = 0; i < 7; i++)
				{
					sizeF = A_1.MeasureString(this.a[i], this.d);
					size = new Size((int)sizeF.Width, (int)sizeF.Height);
					if (size.Width + 4 > num)
					{
						num = size.Width + 2;
					}
				}
				int num2 = (int)((double)num * 0.66);
				Rectangle a_2 = new Rectangle(A_2.X, A_2.Y, num2 * 2 + num * 7, height);
				this.a.a(a_2);
				this.a.a(num, a_, num2, new Point(0, 0));
			}
			catch
			{
			}
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x00028E84 File Offset: 0x00027084
		private void a(Graphics A_1, string A_2, Font A_3, Brush A_4, RectangleF A_5, StringAlignment A_6, StringAlignment A_7, bool A_8)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = A_6;
			stringFormat.LineAlignment = A_7;
			if (A_8)
			{
				stringFormat.FormatFlags = StringFormatFlags.NoWrap;
			}
			if (A_4 != null)
			{
				A_1.DrawString(A_2, A_3, A_4, A_5, stringFormat);
			}
			stringFormat.Dispose();
		}

		// Token: 0x06000477 RID: 1143 RVA: 0x00028ED0 File Offset: 0x000270D0
		private void a(Graphics A_1, JNSAI A_2)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Far;
			stringFormat.LineAlignment = StringAlignment.Center;
			stringFormat.FormatFlags = StringFormatFlags.NoWrap;
			Pen pen;
			if (this.c)
			{
				Color color = SystemColors.ControlDark;
				if (this.a.f() != null)
				{
					color = this.a.f().ControlColor;
					color = ControlPaint.Dark(color, 0f);
				}
				pen = new Pen(color);
			}
			else
			{
				pen = new Pen(Color.Black);
			}
			for (int i = 0; i < 7; i++)
			{
				JNSBD jnsbd = A_2.a(i);
				Rectangle r = jnsbd.a();
				r.Height--;
				A_1.DrawLine(pen, r.Left, r.Bottom, r.Right, r.Bottom);
				RectangleF layoutRectangle = r;
				A_1.DrawString(this.a[i], this.d, this.b, layoutRectangle, stringFormat);
			}
			Brush brush;
			if (this.a.f() != null)
			{
				brush = new SolidBrush(this.a.f().GrayTextColor);
			}
			else
			{
				brush = new SolidBrush(SystemColors.GrayText);
			}
			for (int i = 0; i < 6; i++)
			{
				for (int j = 0; j < 7; j++)
				{
					JNSBD jnsbd = A_2.a(i, j);
					Brush brush2;
					if (jnsbd.a())
					{
						brush2 = brush;
					}
					else
					{
						brush2 = this.b;
					}
					Rectangle r = jnsbd.a();
					RectangleF layoutRectangle = r;
					Font font;
					if (jnsbd.d())
					{
						font = this.e;
					}
					else
					{
						font = this.d;
					}
					A_1.DrawString(jnsbd.a(), font, brush2, layoutRectangle, stringFormat);
				}
			}
			pen.Dispose();
			brush.Dispose();
			stringFormat.Dispose();
		}

		// Token: 0x06000478 RID: 1144 RVA: 0x0002908C File Offset: 0x0002728C
		private CalendarDayOfWeek b(ScheduleDayOfWeek A_1)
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

		// Token: 0x06000479 RID: 1145 RVA: 0x000290D8 File Offset: 0x000272D8
		private void a(Graphics A_1, Rectangle A_2)
		{
			Point a_ = new Point(A_2.Right - 110, A_2.Top + 5);
			this.c();
			this.a(A_1, a_);
			DateTime d = DateTime.MinValue;
			DateTime dateTime = DateTime.MinValue;
			if (this.a.IsValidRange())
			{
				d = this.a.DateRange.Start;
				dateTime = this.a.DateRange.End;
			}
			else
			{
				dateTime = this.a.Dates[0];
			}
			this.a.c(dateTime.Year);
			this.a.b(dateTime.Month);
			this.a.a(false, false, this.b(this.a.FirstDayOfWeek));
			this.a(A_1, this.a.a(), this.d, this.b, this.a.a(), StringAlignment.Center, StringAlignment.Center, false);
			this.a(A_1, this.a);
			if (d != DateTime.MinValue && d.Month != dateTime.Month)
			{
				a_.Offset(-110, 0);
				this.a(A_1, a_);
				this.a.c(d.Year);
				this.a.b(d.Month);
				this.a.a(false, false, this.b(this.a.FirstDayOfWeek));
				this.a(A_1, this.a.a(), this.d, this.b, this.a.a(), StringAlignment.Center, StringAlignment.Center, false);
				this.a(A_1, this.a);
			}
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x00029298 File Offset: 0x00027498
		private void a(Graphics A_1)
		{
			Font font = this.j();
			this.a = (int)font.GetHeight(A_1) + 3;
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x000292BC File Offset: 0x000274BC
		private void a(JNSAY A_1, DateTime A_2)
		{
			JNSAY jnsay = this.a.c(A_2);
			if (jnsay != null)
			{
				A_1.a(jnsay.a());
			}
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x000292E8 File Offset: 0x000274E8
		private void b(Graphics A_1)
		{
			long ticks = DateTime.Now.Ticks;
			this.a(A_1);
			int num = this.b.Top;
			int num2 = this.b.Height;
			if (this.a.ap() && this.a.ShowOwnersHeader)
			{
				num += this.a;
				num2 -= this.a;
			}
			int num3 = num2 / 3;
			int num4 = this.b.Width / 2;
			int num5 = this.b.Width % 2;
			int num6 = num2 % 3;
			num5++;
			num6++;
			Rectangle rectangle = Rectangle.Empty;
			int num7 = num3 / 2;
			int num8 = num3 % 2;
			int num9 = 1;
			int num10 = this.b.Left;
			this.a = this.b;
			this.a = new JNSAR();
			this.a = new JNSAP();
			int num11 = 1;
			foreach (object obj in this.a.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (num9 == 2)
				{
					num4 += num5;
					num8 += num5;
					num9 = 0;
				}
				JNSAY jnsay2 = new JNSAY(jnsay.a());
				jnsay2.b(num11);
				this.a(jnsay2, jnsay.a());
				int num12 = num3;
				if (jnsay2.a().DayOfWeek == DayOfWeek.Saturday)
				{
					rectangle = new Rectangle(num10, num, num4, num7);
					jnsay2.a = rectangle;
					num12 = num7;
				}
				else if (jnsay2.a().DayOfWeek == DayOfWeek.Sunday)
				{
					rectangle = new Rectangle(num10, num, num4, num7 + num8);
					jnsay2.a = rectangle;
					num12 = num7 + num8;
				}
				else
				{
					rectangle = new Rectangle(num10, num, num4, num3);
					jnsay2.a = rectangle;
				}
				if (rectangle.Bottom + num12 > this.b.Bottom)
				{
					JNSAY jnsay3 = jnsay2;
					jnsay3.a.Height = jnsay3.a.Height + num6;
					if (jnsay2.a().DayOfWeek != DayOfWeek.Saturday)
					{
						num10 += num4;
						num = this.b.Top;
						if (this.a.ap() && this.a.ShowOwnersHeader)
						{
							num += this.a;
						}
						num9++;
						if (this.a != LayoutPages.OnePage)
						{
							num11++;
						}
					}
				}
				else
				{
					num += num12;
				}
				this.a.a(jnsay2);
			}
			this.c(A_1);
			this.l();
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0002958C File Offset: 0x0002778C
		private void c(Graphics A_1)
		{
			bool flag = true;
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(PredefinedStyle.Header);
			scheduleFormatStyle.a(VisualStyle.Standard, this.a.f(), Office2007ColorScheme.Default, Color.Empty, null);
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				string text = jnsay.a().ToLongDateString();
				Rectangle rect = jnsay.a;
				rect.Height = this.a;
				if (jnsay.b() == 2)
				{
					rect.Width--;
				}
				JNSBC jnsbc = new JNSBC(rect, text);
				jnsbc.b(jnsay.b());
				jnsbc.a(jnsay.a());
				int num = (int)A_1.MeasureString(text, this.a(scheduleFormatStyle), 0).Width;
				if (num >= jnsbc.a.Width)
				{
					flag = false;
				}
				this.a.a(jnsbc);
			}
			if (this.a.CustomDateFormat != global::a.a(""))
			{
				using (IEnumerator enumerator2 = this.a.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						JNSBC jnsbc2 = (JNSBC)obj2;
						string text;
						try
						{
							text = jnsbc2.a().Date.ToString(this.a.CustomDateFormat, Application.CurrentCulture);
						}
						catch
						{
							text = global::a.a("");
						}
						jnsbc2.a(text);
					}
					goto IL_1FC;
				}
			}
			if (!flag)
			{
				foreach (object obj3 in this.a)
				{
					JNSBC jnsbc3 = (JNSBC)obj3;
					string text = jnsbc3.a().Date.ToShortDateString();
					jnsbc3.a(text);
				}
			}
			IL_1FC:
			scheduleFormatStyle.c();
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x000297D0 File Offset: 0x000279D0
		private void a(Graphics A_1, int A_2, int A_3)
		{
			Pen pen = null;
			if (!this.c)
			{
				pen = Pens.Black;
			}
			else
			{
				pen = this.a.ak();
			}
			Font monthFont = this.a.MonthFont;
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Far;
			stringFormat.LineAlignment = StringAlignment.Near;
			stringFormat.FormatFlags = StringFormatFlags.NoWrap;
			this.a.a(A_1, this.b, this.a, this.a.BackgroundImage, this.a);
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				Rectangle rectangle = jnsay.a;
				if (jnsay.b() <= A_3 && jnsay.b() >= A_2)
				{
					if (this.k > 1)
					{
						rectangle.X -= this.l;
					}
					DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.MonthViewDay, rectangle, jnsay);
					this.a.a(drawScheduleAreaEventArgs);
					if (!drawScheduleAreaEventArgs.Handled)
					{
						ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.a.MonthDaysFormatStyle);
						if (jnsay.a().Month % 2 == 0)
						{
							scheduleFormatStyle = scheduleFormatStyle.a(this.a.AlternatingMonthDaysFormatStyle);
						}
						if (jnsay.a() != null)
						{
							scheduleFormatStyle = scheduleFormatStyle.a(jnsay.a());
						}
						if (this.c)
						{
							Brush brush = scheduleFormatStyle.a(rectangle);
							if (brush != null)
							{
								A_1.FillRectangle(brush, rectangle);
							}
						}
						A_1.DrawLine(pen, rectangle.Right, rectangle.Top, rectangle.Right, rectangle.Bottom - 1);
						A_1.DrawLine(pen, rectangle.Left, rectangle.Bottom - 1, rectangle.Right - 1, rectangle.Bottom - 1);
						rectangle.Inflate(-1, -1);
						rectangle.Width--;
						if (this.c)
						{
							Brush brush2 = scheduleFormatStyle.a(this.a.r());
							if (brush2 != null)
							{
								A_1.DrawString(jnsay.a(), scheduleFormatStyle.a(this.MonthFont), brush2, rectangle, stringFormat);
							}
						}
						else
						{
							A_1.DrawString(jnsay.a(), scheduleFormatStyle.a(this.MonthFont), this.b, rectangle, stringFormat);
						}
						rectangle = jnsay.a;
						rectangle.X++;
						rectangle.Y++;
						scheduleFormatStyle.c();
					}
				}
			}
			this.b(A_1, A_2, A_3);
			A_1.DrawRectangle(pen, this.a.Left, this.b.Top, this.l, this.b.Bottom);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00029AC0 File Offset: 0x00027CC0
		private void d(Graphics A_1)
		{
			Pen pen = null;
			if (!this.c)
			{
				pen = new Pen(Color.Black);
			}
			else
			{
				pen = this.a.ak();
			}
			this.a.a(A_1, this.b, this.a, this.a.BackgroundImage, this.a);
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				Rectangle rectangle = jnsay.a;
				DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.WeekViewDay, rectangle, jnsay);
				this.a.a(drawScheduleAreaEventArgs);
				if (!drawScheduleAreaEventArgs.Handled && (jnsay.b() == this.k || this.a != LayoutPages.TwoPages))
				{
					if (rectangle.Left >= this.m)
					{
						if (this.k <= 1)
						{
							continue;
						}
						rectangle.X -= this.l;
					}
					rectangle.Y += this.a;
					rectangle.Height -= this.a;
					ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.a.WeekDaysBackgroundStyle);
					if (jnsay.a() != null)
					{
						scheduleFormatStyle = scheduleFormatStyle.a(jnsay.a());
					}
					if (this.c)
					{
						Brush brush = scheduleFormatStyle.a(rectangle);
						if (brush != null)
						{
							A_1.FillRectangle(brush, rectangle);
						}
					}
					scheduleFormatStyle.c();
				}
			}
			if (this.a == LayoutPages.TwoPages)
			{
				if (this.k > 1)
				{
					this.b(A_1, 2, 2);
				}
				else
				{
					this.b(A_1, 1, 1);
				}
			}
			else
			{
				this.b(A_1, 1, 2);
			}
			A_1.DrawRectangle(pen, this.a.Left, this.a.Top, this.l, this.a.Height);
			foreach (object obj2 in this.a)
			{
				JNSAY jnsay2 = (JNSAY)obj2;
				if (jnsay2.b() == this.k)
				{
					Rectangle rectangle2 = jnsay2.a;
					if (rectangle2.Left >= this.m)
					{
						if (this.k <= 1)
						{
							continue;
						}
						rectangle2.X -= this.l;
					}
					A_1.DrawLine(pen, rectangle2.Right - 1, rectangle2.Top, rectangle2.Right - 1, rectangle2.Bottom);
					A_1.DrawLine(pen, rectangle2.Left, rectangle2.Top, rectangle2.Left, rectangle2.Bottom);
					A_1.DrawLine(pen, rectangle2.Left, rectangle2.Bottom - 1, rectangle2.Right, rectangle2.Bottom - 1);
				}
			}
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x00029DE0 File Offset: 0x00027FE0
		private void b(Graphics A_1, int A_2, int A_3)
		{
			if (this.a.ap() && this.a.ShowOwnersHeader)
			{
				Rectangle rectangle = new Rectangle(this.b.Left, this.b.Top, this.b.Width, this.a);
				DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.OwnerHeader, rectangle, null);
				this.a.a(drawScheduleAreaEventArgs);
				if (!drawScheduleAreaEventArgs.Handled)
				{
					this.a(A_1, rectangle, this.a.CurrentOwner.Text);
				}
			}
			foreach (object obj in this.a)
			{
				JNSBC jnsbc = (JNSBC)obj;
				if (jnsbc.b() <= A_3 && jnsbc.b() >= A_2)
				{
					Rectangle rectangle2 = jnsbc.a;
					if (this.k > 1)
					{
						rectangle2.X -= this.l;
					}
					jnsbc.a = rectangle2;
					DrawScheduleAreaEventArgs drawScheduleAreaEventArgs2 = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.DateHeader, jnsbc.a, jnsbc);
					this.a.a(drawScheduleAreaEventArgs2);
					if (!drawScheduleAreaEventArgs2.Handled)
					{
						this.a(A_1, jnsbc.a, jnsbc.a());
					}
				}
			}
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00029F40 File Offset: 0x00028140
		private void a(Graphics A_1, Rectangle A_2, string A_3)
		{
			Color a_ = Color.Empty;
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(PredefinedStyle.Header);
			scheduleFormatStyle.a(VisualStyle.Standard, this.a.f(), Office2007ColorScheme.Default, Color.Empty, null);
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.FormatFlags = StringFormatFlags.NoWrap;
			stringFormat.LineAlignment = StringAlignment.Center;
			stringFormat.Trimming = StringTrimming.EllipsisCharacter;
			if (!this.c)
			{
				JNSW.a(A_1, Pens.Black, A_2);
			}
			else
			{
				Brush a_2 = scheduleFormatStyle.a(A_2);
				a_ = scheduleFormatStyle.BackColor;
				this.a.ScrollBarStyle.a(A_1, A_2, false, false, this.a.HeaderAppearance, a_, a_2);
			}
			if (this.c)
			{
				Brush brush = scheduleFormatStyle.a(this.a.r());
				if (brush != null)
				{
					A_1.DrawString(A_3, this.a(scheduleFormatStyle), brush, A_2, stringFormat);
				}
			}
			else
			{
				A_1.DrawString(A_3, this.a(scheduleFormatStyle), this.b, A_2, stringFormat);
			}
			stringFormat.Dispose();
			scheduleFormatStyle.c();
			this.a.ScrollBarStyle.j();
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0002A054 File Offset: 0x00028254
		private void e(Graphics A_1)
		{
			Rectangle rectangle = this.b;
			rectangle.Width = this.l;
			rectangle.Height = 120;
			StringFormat stringFormat = new StringFormat();
			stringFormat.FormatFlags = StringFormatFlags.NoWrap;
			stringFormat.FormatFlags |= StringFormatFlags.FitBlackBox;
			if (this.c)
			{
				Color color = SystemColors.Control;
				if (this.a.f() != null)
				{
					color = this.a.f().ControlColor;
				}
				Brush brush = new SolidBrush(color);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle);
					brush.Dispose();
				}
			}
			A_1.DrawRectangle(Pens.Black, rectangle.Left, rectangle.Top, rectangle.Width, rectangle.Height);
			if (this.k == 1)
			{
				rectangle.Width = this.b.Width - 250;
				string text = this.a.Dates[0].ToString(global::a.a("ᒶᒶᒶᒶᒉᓍᓍ"), Application.CurrentCulture);
				CultureInfo currentCulture = CultureInfo.CurrentCulture;
				string s;
				if (this.a.Dates.Count > 1)
				{
					text += global::a.a("ᒉᒖ");
					s = this.a.Dates[this.a.Dates.Count - 1].ToString(global::a.a("ᒶᒶᒶᒶᒉᓍᓍ"), Application.CurrentCulture);
				}
				else
				{
					s = currentCulture.DateTimeFormat.GetDayName(this.a.Dates[0].DayOfWeek);
				}
				Rectangle r = rectangle;
				int num = (int)A_1.MeasureString(text, this.c, 0, stringFormat).Height;
				A_1.DrawString(text, this.c, this.b, r, stringFormat);
				r.Y += num;
				r.Height -= num;
				A_1.DrawString(s, this.c, this.b, r, stringFormat);
			}
			this.b.Height = this.b.Height - 122;
			this.b.Y = this.b.Y + 122;
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x0002A28C File Offset: 0x0002848C
		private string d()
		{
			string result = global::a.a("");
			DateTime dateTime = this.a.Dates[0];
			DateTime dateTime2 = this.a.Dates[this.a.Dates.Count - 1];
			if (dateTime2.Month == dateTime.Month)
			{
				return dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture);
			}
			switch (this.a)
			{
			case MonthViewHeaderNaming.Range:
				break;
			case MonthViewHeaderNaming.MainMonth:
			{
				int count = this.a.Dates.Count;
				int num = DateTime.DaysInMonth(dateTime.Year, dateTime.Month) - this.a.Dates[0].Day;
				if (count - num > num)
				{
					return dateTime2.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture);
				}
				return dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture);
			}
			default:
			{
				dateTime2 = dateTime2.AddDays(1.0);
				if (dateTime.Day == 1)
				{
					return dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture);
				}
				DateTime dateTime3 = dateTime.AddMonths(1);
				if (dateTime3.Month != dateTime2.Month)
				{
					return dateTime3.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture);
				}
				break;
			}
			}
			if (dateTime2.Month != dateTime.Month)
			{
				result = dateTime.ToString(global::a.a("ᒶᒶᒶᒶ"), Application.CurrentCulture) + global::a.a("ᒖ") + dateTime2.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture);
			}
			else
			{
				result = dateTime.ToString(global::a.a("ᒶᒶᒶᒶᒉᓢᓢᓢᓢ"), Application.CurrentCulture);
			}
			return result;
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x0002A470 File Offset: 0x00028670
		private void f(Graphics A_1)
		{
			Rectangle rectangle = this.b;
			rectangle.Width = this.l;
			rectangle.Height = 120;
			StringFormat stringFormat = new StringFormat();
			stringFormat.FormatFlags = StringFormatFlags.NoWrap;
			stringFormat.FormatFlags |= StringFormatFlags.FitBlackBox;
			if (this.c)
			{
				Color color = SystemColors.Control;
				if (this.a.f() != null)
				{
					color = this.a.f().ControlColor;
				}
				Brush brush = new SolidBrush(color);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle);
					brush.Dispose();
				}
			}
			A_1.DrawRectangle(Pens.Black, rectangle.Left, rectangle.Top, rectangle.Width, rectangle.Height);
			rectangle.Width = this.b.Width - 250;
			if (this.k == 1)
			{
				string text = this.d();
				CultureInfo currentCulture = CultureInfo.CurrentCulture;
				Rectangle r = rectangle;
				float height = A_1.MeasureString(text, this.c, 0, stringFormat).Height;
				A_1.DrawString(text, this.c, this.b, r, stringFormat);
			}
			this.b.Height = this.b.Height - 122;
			this.b.Y = this.b.Y + 122;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0002A5B4 File Offset: 0x000287B4
		private void g(Graphics A_1)
		{
			Rectangle rectangle = new Rectangle(this.b.Left, this.b.Top, this.b.Width, this.c - this.b.Top + 1);
			DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.AllDayArea, rectangle, null);
			this.a.a(drawScheduleAreaEventArgs);
			if (drawScheduleAreaEventArgs.Handled)
			{
				return;
			}
			if (this.c)
			{
				ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(PredefinedStyle.TimeNavigator);
				scheduleFormatStyle.a(VisualStyle.Standard, this.a.f(), Office2007ColorScheme.Default, Color.Empty, null);
				Rectangle rectangle2 = rectangle;
				rectangle2.Width = this.b - rectangle.Left - 5;
				rectangle2.Height = this.b.Height;
				Rectangle rect = rectangle2;
				rect.Height = rectangle.Height;
				Brush brush = scheduleFormatStyle.a(rectangle2);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rect);
				}
				scheduleFormatStyle.c();
				Rectangle rectangle3 = new Rectangle(this.b - 5, this.b.Top + this.a, this.b.Right - this.b + 5, rectangle.Height - this.a);
				if (this.a.ap() && this.a.ShowOwnersHeader)
				{
					rectangle3.Y += this.a;
					rectangle3.Height -= this.a;
				}
				ScheduleFormatStyle scheduleFormatStyle2 = new ScheduleFormatStyle(PredefinedStyle.AllDay);
				scheduleFormatStyle2.a(VisualStyle.Standard, this.a.f(), Office2007ColorScheme.Default, Color.Empty, null);
				brush = scheduleFormatStyle2.a(rectangle3);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle3);
				}
				scheduleFormatStyle2.c();
			}
			if (this.c)
			{
				Color color = SystemColors.ControlDark;
				if (this.a.f() != null)
				{
					color = this.a.f().ControlColor;
					color = ControlPaint.Dark(color, 0f);
				}
				Pen pen = new Pen(color);
				JNSW.a(A_1, pen, rectangle);
				pen.Dispose();
				return;
			}
			JNSW.a(A_1, Pens.Black, rectangle);
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x0002A7D0 File Offset: 0x000289D0
		private JNSBC a(JNSAC A_1, DateTime A_2)
		{
			foreach (object obj in A_1.a)
			{
				JNSBC jnsbc = (JNSBC)obj;
				if (jnsbc.a().Date == A_2)
				{
					return jnsbc;
				}
			}
			return null;
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0002A844 File Offset: 0x00028A44
		private JNSBC b(JNSAC A_1, DateTime A_2)
		{
			int num = 0;
			foreach (object obj in A_1.b)
			{
				JNSBC jnsbc = (JNSBC)obj;
				if (jnsbc.a().Date == A_2 && num == this.n)
				{
					return jnsbc;
				}
				num++;
			}
			return null;
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0002A8C8 File Offset: 0x00028AC8
		private void a(Graphics A_1, int A_2)
		{
			int count = this.a.Dates.Count;
			int num = (this.b.Right - this.b + 5) / count;
			int num2 = this.b.Right - (num * count + this.b - 5) + 1;
			int num3 = this.b - 5;
			int num4 = 1;
			JNSAC jnsac = this.a.a;
			foreach (object obj in this.a.a.a)
			{
				JNSBC jnsbc = (JNSBC)obj;
				if (num4 == count)
				{
					num += num2;
				}
				Rectangle a_ = new Rectangle(num3, A_2, num, this.a);
				this.a(A_1, a_, jnsbc.a());
				num3 += num;
				if (!this.a.ap() && this.a.HeaderAppearance != Appearance.Flat && num4 != count)
				{
					A_1.DrawLine(Pens.Black, a_.Right, a_.Bottom + 1, a_.Right, this.c - 2);
				}
				num4++;
			}
			if (this.a.ap())
			{
				num4 = 1;
				count = this.a.Count;
				num = (this.b.Right - this.b + 5) / count;
				num2 = this.b.Right - (num * count + this.b - 5) + 1;
				num3 = this.b - 5;
				A_2 += this.a;
				foreach (object obj2 in this.a.a.b)
				{
					JNSBC jnsbc2 = (JNSBC)obj2;
					if (num4 == count)
					{
						num += num2;
					}
					Rectangle a_2 = new Rectangle(num3, A_2, num, this.a);
					this.a(A_1, a_2, jnsbc2.a());
					num3 += num;
					if (this.a.HeaderAppearance != Appearance.Flat && num4 != count)
					{
						A_1.DrawLine(Pens.Black, a_2.Right, a_2.Bottom + 1, a_2.Right, this.c - 2);
					}
					num4++;
				}
			}
			if (!this.c)
			{
				A_1.DrawLine(Pens.Black, this.b - 5, A_2, this.b - 5, this.c);
			}
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x0002AB5C File Offset: 0x00028D5C
		private void a(Graphics A_1, int A_2, DateTime A_3)
		{
			int width = this.b.Right - this.b + 5;
			int x = this.b - 5;
			JNSAC a_ = this.a.a;
			JNSBC jnsbc = this.a(a_, A_3.Date);
			Rectangle rectangle = new Rectangle(x, A_2, width, this.a);
			DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.DateHeader, rectangle, jnsbc);
			this.a.a(drawScheduleAreaEventArgs);
			if (!drawScheduleAreaEventArgs.Handled)
			{
				this.a(A_1, rectangle, jnsbc.a().Date.ToLongDateString());
			}
			DateTime date = jnsbc.a().Date;
			if (this.a.ap() && this.a.ShowOwnersHeader)
			{
				width = this.b.Right - this.b + 5;
				x = this.b - 5;
				A_2 += this.a;
				jnsbc = this.b(a_, A_3.Date);
				rectangle = new Rectangle(x, A_2, width, this.a);
				drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.OwnerHeader, rectangle, jnsbc);
				this.a.a(drawScheduleAreaEventArgs);
				if (!drawScheduleAreaEventArgs.Handled)
				{
					this.a(A_1, rectangle, jnsbc.a());
				}
			}
			if (!this.c)
			{
				A_1.DrawLine(Pens.Black, this.b - 5, A_2, this.b - 5, this.c);
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0002ACD4 File Offset: 0x00028ED4
		private void a(Graphics A_1, DateTime A_2)
		{
			Rectangle rectangle = this.b;
			rectangle.Height = 120;
			StringFormat stringFormat = new StringFormat();
			stringFormat.Trimming = StringTrimming.EllipsisCharacter;
			stringFormat.FormatFlags |= StringFormatFlags.FitBlackBox;
			if (this.c)
			{
				Color color = SystemColors.Control;
				if (this.a.f() != null)
				{
					color = this.a.f().ControlColor;
				}
				Brush brush = new SolidBrush(color);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle);
					brush.Dispose();
				}
			}
			A_1.DrawRectangle(Pens.Black, rectangle.Left, rectangle.Top, rectangle.Width - 1, rectangle.Height - 1);
			rectangle.Width = this.b.Width - 150;
			string text = A_2.ToLongDateString();
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			Rectangle r = rectangle;
			int num = (int)A_1.MeasureString(text, this.c, 0, stringFormat).Height;
			A_1.DrawString(text, this.c, this.b, r, stringFormat);
			r.Y += num;
			r.Height -= num;
			this.b.Height = this.b.Height - 122;
			this.b.Y = this.b.Y + 122;
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x0002AE25 File Offset: 0x00029025
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x0002AE2D File Offset: 0x0002902D
		[DefaultValue(true)]
		[Description("Indicates whether background and foreground colors should be printed.")]
		public bool GrayShading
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
				}
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0002AE40 File Offset: 0x00029040
		private int a(int A_1, int A_2, Interval A_3)
		{
			if (A_3 <= Interval.FourMinutes)
			{
				switch (A_3)
				{
				case Interval.ThirtyMinutes:
					this.a = Interval.SixtyMinutes;
					break;
				case Interval.TwentyMinutes:
				case (Interval)5:
					break;
				case Interval.FifteenMinutes:
					this.a = Interval.ThirtyMinutes;
					break;
				case Interval.TenMinutes:
					this.a = Interval.FifteenMinutes;
					break;
				default:
					switch (A_3)
					{
					case Interval.SixMinutes:
						this.a = Interval.TenMinutes;
						break;
					case (Interval)11:
						break;
					case Interval.FiveMinutes:
						this.a = Interval.SixMinutes;
						break;
					default:
						if (A_3 == Interval.FourMinutes)
						{
							this.a = Interval.FiveMinutes;
						}
						break;
					}
					break;
				}
			}
			else if (A_3 != Interval.ThreeMinutes)
			{
				if (A_3 != Interval.TwoMinutes)
				{
					if (A_3 == Interval.OneMinute)
					{
						this.a = Interval.TwoMinutes;
					}
				}
				else
				{
					this.a = Interval.ThreeMinutes;
				}
			}
			else
			{
				this.a = Interval.FourMinutes;
			}
			double num = this.EndTime.TotalHours - this.StartTime.TotalHours;
			int num2 = (int)(num * (double)this.a);
			if (num2 == 0)
			{
				num2++;
			}
			if (A_2 / num2 < 13 && this.a != Interval.SixtyMinutes)
			{
				return this.a(A_1, A_2, this.a);
			}
			if (A_2 / num2 > 13)
			{
				return A_2 / num2;
			}
			return 13;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0002AF4C File Offset: 0x0002914C
		private void a(int A_1, Graphics A_2, int A_3)
		{
			int num = A_3 / A_1;
			Font dayFont = this.DayFont;
			int num2 = (int)dayFont.GetHeight(A_2);
			if (num < 13)
			{
				num = this.a(A_1, A_3, this.a.Interval);
			}
			if (num2 > num - 2)
			{
				double num3 = (double)(num - 2) / (double)num2;
				float emSize = dayFont.SizeInPoints - dayFont.SizeInPoints * (float)(1.0 - num3);
				this.i = new Font(dayFont.FontFamily, emSize, dayFont.Style, dayFont.Unit);
			}
			this.a = num;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0002AFD8 File Offset: 0x000291D8
		private void h(Graphics A_1)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.LineAlignment = StringAlignment.Center;
			this.f();
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			string text = currentCulture.DateTimeFormat.AMDesignator;
			if (text == global::a.a(""))
			{
				text = global::a.a("ᒙᒙ");
			}
			int num = (int)A_1.MeasureString(text, this.DayFont, 0).Width + 2;
			int num2;
			if (this.a != Interval.SixtyMinutes)
			{
				num2 = (int)A_1.MeasureString(global::a.a("ᒚᒛ"), this.f, 0, stringFormat).Width + num;
			}
			else
			{
				num2 = (int)A_1.MeasureString(global::a.a("ᒚᒛᒣ"), this.f, 0, stringFormat).Width + num;
			}
			stringFormat.Dispose();
			this.b = this.b.Left + num2 + 10;
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0002B0BC File Offset: 0x000292BC
		private void i(Graphics A_1)
		{
			this.a = this.a.Interval;
			this.h(A_1);
			this.a = 0;
			int num = this.EndTime.Minutes;
			if (this.EndTime.TotalMinutes % 30.0 != 0.0)
			{
				if (num > 30)
				{
					num = 60 - this.EndTime.Minutes;
				}
				else if (num < 30)
				{
					num = 30 - this.EndTime.Minutes;
				}
				this.EndTime = this.EndTime.Add(new TimeSpan(0, num, 0));
			}
			this.a = new JNSAR();
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0002B174 File Offset: 0x00029374
		private void e()
		{
			long ticks = DateTime.Now.Ticks;
			int num = this.a;
			this.a = new ArrayList();
			DateRange a_ = new DateRange(this.a.a(0).a(), this.a.a(this.a.Count - 1).a());
			ArrayList arrayList;
			if (this.a.ap() || this.a.CurrentOwner != null)
			{
				arrayList = this.a.Appointments.a(a_, true, this.a.CurrentOwner);
			}
			else
			{
				arrayList = this.a.Appointments.a(a_, true);
			}
			foreach (object obj in arrayList)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				JNSAY jnsay = this.a.a(scheduleAppointment.StartTime.Date);
				if (jnsay == null || scheduleAppointment.StartTime.Date < this.a.a(0).a())
				{
					jnsay = this.a.a(0);
				}
				int left = jnsay.a.Left;
				int a_2 = jnsay.a.Top + num + 4;
				JNSAU jnsau = this.a(left, a_2, jnsay, scheduleAppointment, this.j(), false);
				if (jnsau != null)
				{
					jnsau.a = new Rectangle(jnsay.a.Left + 4, jnsau.d, 0, num);
					if (jnsau.a == scheduleAppointment.StartTime.Date)
					{
						jnsau.c(true);
					}
					else
					{
						jnsau.e(true);
					}
					this.b(jnsau, jnsay);
				}
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0002B36C File Offset: 0x0002956C
		private void a(JNSAU A_1, JNSAY A_2)
		{
			int num = A_2.c();
			int width = A_2.a.Width;
			DateTime t = A_2.a();
			int num2 = 6;
			if (this.a.FirstDayOfWeek == ScheduleDayOfWeek.Monday)
			{
				num2++;
			}
			bool flag = true;
			if (A_1.a().StartTime.Date != A_1.a().EndTime.Date)
			{
				int i = A_2.b();
				while (i <= num2)
				{
					if (num >= this.a.Count)
					{
						goto IL_3E7;
					}
					if ((t.DayOfWeek == DayOfWeek.Saturday || t.DayOfWeek == DayOfWeek.Sunday) && !flag)
					{
						JNSAY jnsay = this.a.a(num);
						if (t.DayOfWeek == DayOfWeek.Saturday)
						{
							if (A_1.d + this.a <= jnsay.a.Bottom)
							{
								A_1.a.Width = A_1.a.Width + width;
							}
							else
							{
								jnsay.e(true);
								A_1.f(false);
								A_1.d(true);
							}
						}
						else
						{
							int left = jnsay.a.Left;
							int a_ = jnsay.a.Top + this.a + 4;
							JNSAU jnsau = this.a(left, a_, jnsay, A_1.a(), this.MonthFont, true);
							if (jnsau != null)
							{
								jnsau.a = new Rectangle(jnsay.a.Left + 4, jnsau.d, width - 8, this.a);
								jnsau.c(false);
								A_1.f(false);
								if (jnsay.a().AddDays(1.0) < A_1.a().EndTime.Date)
								{
									jnsau.f(false);
								}
								if (jnsay.a() == A_1.a().StartTime.Date)
								{
									jnsau.c(true);
								}
							}
							else
							{
								A_1.f(false);
								A_1.d(true);
							}
						}
					}
					else if (t.DayOfWeek == DayOfWeek.Monday && !flag)
					{
						JNSAY jnsay2 = this.a.a(num);
						int left2 = jnsay2.a.Left;
						int a_2 = jnsay2.a.Top + this.a + 4;
						JNSAU jnsau2 = this.a(left2, a_2, jnsay2, A_1.a(), this.j(), true);
						if (jnsau2 != null)
						{
							jnsau2.a = new Rectangle(jnsay2.a.Left + 4, A_1.d, 0, this.a);
							jnsau2.c(false);
							A_1.f(false);
							A_1.d(false);
							this.a(jnsau2, jnsay2);
							goto IL_3E7;
						}
						A_1.f(false);
						A_1.d(true);
					}
					else
					{
						A_1.a.Width = A_1.a.Width + width;
					}
					flag = false;
					i++;
					num++;
					t = t.AddDays(1.0);
					if (!(t < A_1.a().EndTime))
					{
						goto IL_3E7;
					}
				}
				A_1.f(false);
				if (num < this.a.Count)
				{
					JNSAY jnsay3 = this.a.a(num);
					int left3 = jnsay3.a.Left;
					int a_3 = jnsay3.a.Top + this.a + 4;
					JNSAU jnsau3 = this.a(left3, a_3, jnsay3, A_1.a(), this.j(), false);
					if (jnsau3 != null)
					{
						Rectangle rectangle = this.a.a(num).a;
						jnsau3.a = new Rectangle(rectangle.Left + 4, jnsau3.d, 0, this.a);
						jnsau3.c(false);
						this.a(jnsau3, this.a.a(num));
					}
				}
			}
			else
			{
				A_1.a.Width = A_1.a.Width + width;
			}
			IL_3E7:
			A_1.a.Width = A_1.a.Width - 8;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0002B774 File Offset: 0x00029974
		private void b(JNSAU A_1, JNSAY A_2)
		{
			if (this.a.View == ScheduleView.MonthView && this.d)
			{
				this.a(A_1, A_2);
				return;
			}
			int num = A_2.c();
			int width = A_2.a.Width;
			DateTime t = A_2.a();
			int num2 = 7;
			if (A_1.a().StartTime.Date != A_1.a().EndTime.Date)
			{
				int i = A_2.b();
				while (i <= num2)
				{
					i++;
					num++;
					t = t.AddDays(1.0);
					Rectangle rectangle = A_1.a;
					rectangle.Width += width;
					A_1.a = rectangle;
					if (!(t < A_1.a().EndTime))
					{
						goto IL_19C;
					}
				}
				if (num < this.a.Count)
				{
					A_1.f(false);
					JNSAY jnsay = this.a.a(num);
					int left = jnsay.a.Left;
					int a_ = jnsay.a.Top + this.a + 4;
					JNSAU jnsau = this.a(left, a_, jnsay, A_1.a(), this.j(), false);
					if (jnsau != null)
					{
						Rectangle rectangle2 = this.a.a(num).a;
						jnsau.a = new Rectangle(rectangle2.Left + 4, jnsau.d, 0, this.a);
						jnsau.c(false);
						this.b(jnsau, this.a.a(num));
					}
				}
			}
			else
			{
				A_1.a.Width = width;
			}
			IL_19C:
			A_1.a.Width = A_1.a.Width - 8;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0002B930 File Offset: 0x00029B30
		private JNSAU a(int A_1, int A_2, JNSAY A_3, ScheduleAppointment A_4, Font A_5, bool A_6)
		{
			A_2 = this.a(A_1 + 5, A_2);
			JNSAU jnsau = null;
			DateTime t = A_3.a();
			if (A_2 + this.a > A_3.a.Bottom - 1)
			{
				try
				{
					if (!A_6)
					{
						A_3.e(true);
						int num = A_3.c();
						t = A_3.a().AddDays(1.0);
						while (t < A_4.EndTime)
						{
							if (num >= this.a.Count - 1)
							{
								break;
							}
							num++;
							t = t.AddDays(1.0);
							this.a.a(num).e(true);
						}
					}
					else
					{
						A_3.e(true);
					}
				}
				catch
				{
					return null;
				}
				return jnsau;
			}
			jnsau = new JNSAU(A_4, this.a, (int)this.a, false, this.a.View, A_3.a(), this.a, true);
			jnsau.a = A_5;
			jnsau.d = A_2;
			jnsau.m = this.a.ShowTimeAsClocks;
			if ((int)A_4.Duration.TotalDays >= 1)
			{
				jnsau.l = true;
			}
			else
			{
				jnsau.l = false;
			}
			this.a.Add(jnsau);
			return jnsau;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0002BA8C File Offset: 0x00029C8C
		private int a(int A_1, int A_2)
		{
			foreach (object obj in this.a)
			{
				JNSAU jnsau = (JNSAU)obj;
				if (jnsau.a.Contains(A_1, A_2 + 1))
				{
					A_2 += this.a + 4;
					return this.a(A_1, A_2);
				}
			}
			return A_2;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0002BB0C File Offset: 0x00029D0C
		internal Pen a(Color A_1)
		{
			if (A_1.IsEmpty)
			{
				A_1 = ControlPaint.LightLight(A_1);
			}
			return new Pen(A_1);
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0002BB28 File Offset: 0x00029D28
		private DateCollection a(DateTime A_1)
		{
			DateCollection dateCollection = new DateCollection(this.a);
			DateTime dateTime = A_1;
			if (this.a.View == ScheduleView.MonthView)
			{
				int num = this.a.a(A_1.DayOfWeek);
				int num2;
				if (this.d && this.a.FirstDayOfWeek == ScheduleDayOfWeek.Sunday)
				{
					this.a = ScheduleDayOfWeek.Monday;
					num = this.a.a(A_1.DayOfWeek);
					num2 = 2;
				}
				else
				{
					num2 = this.a.a(this.a.FirstDayOfWeek);
				}
				int days;
				if (num > num2)
				{
					days = num - num2;
				}
				else if (num == num2)
				{
					days = 0;
				}
				else
				{
					days = 7 - (num2 - num);
				}
				dateTime = A_1.Subtract(new TimeSpan(days, 0, 0, 0));
			}
			int num3 = this.a.Weeks * 7;
			A_1 = dateTime;
			dateTime = A_1;
			for (int i = 0; i < num3; i++)
			{
				dateCollection.a(dateTime);
				dateTime = dateTime.AddDays(1.0);
			}
			return dateCollection;
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0002BC24 File Offset: 0x00029E24
		private void j(Graphics A_1)
		{
			this.a(A_1);
			this.a = this.a.FirstDayOfWeek;
			int num = this.a;
			int num2 = this.b.Height - num;
			int num3 = this.b.Left;
			int num4 = this.b.Top + num;
			if (this.a.ap() && this.a.ShowOwnersHeader)
			{
				num4 += this.a;
				num2 -= this.a;
			}
			int num5 = 7;
			if (this.d)
			{
				num5--;
			}
			int num6 = 1;
			if (this.a == LayoutPages.TwoPages)
			{
				num6 = 2;
			}
			int num7 = this.b.Width / num6 % (num5 / num6);
			int num8 = num2 % this.a.Weeks;
			num8++;
			int num9 = num2 / this.a.Weeks;
			int num10 = this.b.Width / num5;
			Rectangle rectangle = Rectangle.Empty;
			int num11 = num9 / 2;
			int num12 = num9 % 2;
			int num13 = 1;
			string text = string.Empty;
			DateTimeFormatInfo currentInfo = DateTimeFormatInfo.CurrentInfo;
			bool flag = false;
			bool flag2 = false;
			int num14 = 1;
			int num15 = 0;
			this.a = new JNSAP();
			this.a = new Rectangle(this.b.Left, this.b.Top + this.a, this.b.Width, this.b.Height - this.a);
			this.a = new JNSAR();
			DateCollection dateCollection;
			if (this.CompressWeekEnds != this.a.CompressWeekEnds)
			{
				dateCollection = this.a(this.a.Date);
			}
			else
			{
				dateCollection = this.a.Dates;
			}
			foreach (object obj in dateCollection)
			{
				DateTime dateTime = (DateTime)obj;
				JNSAY jnsay = new JNSAY(dateTime);
				this.a(jnsay, dateTime);
				if (text == string.Empty || dateTime.Day == 1)
				{
					text = currentInfo.GetMonthName(dateTime.Month) + global::a.a("ᒉ") + dateTime.Day;
					int num16 = (int)A_1.MeasureString(text, this.j(), 0).Width;
					if (num16 >= num10)
					{
						text = currentInfo.GetAbbreviatedMonthName(dateTime.Month) + global::a.a("ᒉ") + dateTime.Day;
					}
				}
				else
				{
					text = dateTime.Day.ToString(Application.CurrentCulture);
				}
				int num17 = num9;
				if (this.d)
				{
					if (dateTime.DayOfWeek == DayOfWeek.Saturday)
					{
						num17 = num11;
						flag = true;
					}
					else if (dateTime.DayOfWeek == DayOfWeek.Sunday)
					{
						num17 = num11 + num12;
						flag2 = true;
					}
				}
				if (num13 == this.a.Weeks && !flag)
				{
					num17 += num8;
				}
				rectangle = new Rectangle(num3, num4, num10, num17);
				jnsay.a = rectangle;
				jnsay.a(text);
				jnsay.b(num14);
				if (rectangle.Right + num10 > this.b.Right)
				{
					JNSAY jnsay2 = jnsay;
					jnsay2.a.Width = jnsay2.a.Width + num7;
					if (flag2)
					{
						num4 += num17;
						num3 = this.b.Left;
						num13++;
						num14 = 1;
					}
					else if (!flag)
					{
						num3 = this.b.Left;
						num4 += num17;
						num13++;
						num14 = 1;
					}
					else
					{
						num4 += num17;
					}
				}
				else
				{
					num3 += num10;
					num14++;
					if (this.d)
					{
						if (flag)
						{
							num4 += num17;
							num3 -= num10;
							num14--;
						}
						else if (flag2)
						{
							num4 -= num17 - num12;
							if (num13 == this.a.Weeks)
							{
								num4 += num8;
							}
						}
					}
				}
				if (num6 > 1 && num14 == 4)
				{
					JNSAY jnsay3 = jnsay;
					jnsay3.a.Width = jnsay3.a.Width + num7;
					num3 += num7;
				}
				if (num15 < 7)
				{
					bool flag3 = false;
					DayOfWeek a_ = DayOfWeek.Monday;
					if (flag)
					{
						flag3 = true;
						a_ = dateTime.DayOfWeek;
					}
					else if (!flag2)
					{
						flag3 = true;
						a_ = dateTime.DayOfWeek;
					}
					if (flag3)
					{
						int num18 = this.b.Top;
						if (this.a.ap() && this.a.ShowOwnersHeader)
						{
							num18 += this.a;
						}
						JNSBC jnsbc = new JNSBC(new Rectangle(jnsay.a.Left, num18, jnsay.a.Width, this.a), global::a.a(""));
						jnsbc.a(a_);
						jnsbc.b(jnsay.b());
						if (num15 == 6)
						{
							JNSBC jnsbc2 = jnsbc;
							jnsbc2.a.Width = jnsbc2.a.Width - 1;
						}
						this.a.a(jnsbc);
					}
					num15++;
				}
				flag = false;
				flag2 = false;
				this.a.a(jnsay);
			}
			this.k(A_1);
			this.e();
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0002C14C File Offset: 0x0002A34C
		private void k(Graphics A_1)
		{
			DateTimeFormatInfo currentInfo = DateTimeFormatInfo.CurrentInfo;
			bool flag = true;
			foreach (object obj in this.a)
			{
				JNSBC jnsbc = (JNSBC)obj;
				string text;
				if (this.d && jnsbc.a() == DayOfWeek.Saturday)
				{
					text = currentInfo.GetDayName(jnsbc.a()) + global::a.a("ᒘ") + currentInfo.GetDayName(DayOfWeek.Sunday);
				}
				else
				{
					text = currentInfo.GetDayName(jnsbc.a());
				}
				int num = (int)A_1.MeasureString(text, this.j(), 0).Width;
				if (num >= jnsbc.a.Width)
				{
					flag = false;
					break;
				}
				jnsbc.a(text);
			}
			if (!flag)
			{
				foreach (object obj2 in this.a)
				{
					JNSBC jnsbc2 = (JNSBC)obj2;
					string text;
					if (this.d && jnsbc2.a() == DayOfWeek.Saturday)
					{
						text = currentInfo.GetAbbreviatedDayName(jnsbc2.a()) + global::a.a("ᒘ") + currentInfo.GetAbbreviatedDayName(DayOfWeek.Sunday);
					}
					else
					{
						text = currentInfo.GetAbbreviatedDayName(jnsbc2.a());
					}
					jnsbc2.a(text);
				}
			}
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0002C2C8 File Offset: 0x0002A4C8
		private void a(Graphics A_1, JNSAY A_2)
		{
			if (A_2 == null)
			{
				this.m(A_1);
				return;
			}
			int num = (int)this.a;
			double num2 = this.EndTime.TotalHours - this.StartTime.TotalHours;
			int num3 = (int)(num2 * (double)num);
			if (num3 == 0)
			{
				num3++;
			}
			else if (num3 < 0)
			{
				throw new InvalidOperationException();
			}
			if (this.a == 0)
			{
				this.a(num3, A_1, this.b.Height);
			}
			this.h(A_1);
			if (this.c == 0)
			{
				this.c = this.b.Top + this.a;
				if (this.a.ap() && this.a.ShowOwnersHeader)
				{
					this.c += this.a;
				}
				if (this.a.ShowAllDayArea)
				{
					this.c += 5;
					if (this.a.g.Count > 0)
					{
						this.c += this.a;
					}
				}
			}
			int a_ = this.b.Bottom - this.c;
			this.a(num3, A_1, a_);
			num3 = (int)(num2 * (double)this.a);
			int num4 = this.b.Right - this.b;
			this.g = num4;
			if (this.d(A_1, A_2))
			{
				return;
			}
			double num5 = ((double)this.b.Bottom - (double)this.c) / (double)this.a;
			int num6 = num3;
			num5 = (num5 - (double)num6) * (double)this.a;
			int num7 = (int)Math.Round(num5);
			if (this.a.ShowAllDayArea)
			{
				this.c += num7;
			}
			else
			{
				this.c = this.b.Top + this.a;
				if (this.a.ap() && this.a.ShowOwnersHeader)
				{
					this.c += this.a;
				}
			}
			this.d = this.c;
			int x = this.b;
			int width = num4;
			int num8 = (int)(Interval.OneMinute / this.a);
			JNSAY jnsay = new JNSAY(A_2.a(), A_2.a());
			jnsay.a(A_2.a());
			jnsay.a(A_2.a());
			this.d = this.c;
			DateTime dateTime = jnsay.a().Add(this.StartTime);
			for (int i = 0; i < num3; i++)
			{
				Rectangle bounds = new Rectangle(x, this.d, width, this.a);
				JNSBC jnsbc = new JNSBC(i, bounds);
				jnsbc.a(dateTime);
				this.d += this.a;
				jnsbc.a(jnsay.a().DayOfWeek);
				jnsbc.c(this.a.a(jnsay.a(), dateTime, new TimeSpan(0, this.a.MinuteInterval, 0)));
				jnsbc.c(i);
				jnsay.a().a(jnsbc);
				jnsbc.a(jnsay);
				dateTime = dateTime.AddMinutes((double)num8);
			}
			this.e = this.d;
			this.a = new Rectangle(this.b - 5, this.c, this.b.Right - (this.b - 5), this.e - this.c);
			jnsay.a = new Rectangle(x, this.c, width, this.e - this.c);
			this.a.a(jnsay);
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0002C670 File Offset: 0x0002A870
		private void f()
		{
			FontStyle fontStyle = FontStyle.Regular;
			string name = this.DayFont.FontFamily.Name;
			if (this.a.TimeNavigatorFormatStyle.FontUnderline == TriState.True)
			{
				fontStyle |= FontStyle.Underline;
			}
			if (this.a.TimeNavigatorFormatStyle.FontBold == TriState.True)
			{
				fontStyle |= FontStyle.Bold;
			}
			if (this.a.TimeNavigatorFormatStyle.FontItalic == TriState.True)
			{
				fontStyle |= FontStyle.Italic;
			}
			if (this.a.TimeNavigatorFormatStyle.FontStrikeout == TriState.True)
			{
				fontStyle |= FontStyle.Strikeout;
			}
			FontFamily fontFamily = new FontFamily(name);
			if (!fontFamily.IsStyleAvailable(fontStyle))
			{
				if (!fontFamily.IsStyleAvailable(FontStyle.Bold))
				{
					if (fontFamily.IsStyleAvailable(FontStyle.Italic))
					{
						fontStyle = FontStyle.Italic;
					}
					else if (fontFamily.IsStyleAvailable(FontStyle.Strikeout))
					{
						fontStyle = FontStyle.Strikeout;
					}
					else
					{
						if (!fontFamily.IsStyleAvailable(FontStyle.Underline))
						{
							if (this.f != null)
							{
								this.f.Dispose();
								this.f = null;
							}
							this.f = (Font)this.DayFont.Clone();
							return;
						}
						fontStyle = FontStyle.Underline;
					}
				}
				else
				{
					fontStyle = FontStyle.Bold;
				}
			}
			else
			{
				fontStyle = FontStyle.Regular;
			}
			if (this.f != null)
			{
				this.f.Dispose();
				this.f = null;
			}
			if (this.a != Interval.SixtyMinutes)
			{
				this.f = new Font(name, (float)((int)this.DayFont.Size * 2), fontStyle);
				return;
			}
			this.f = new Font(name, this.DayFont.SizeInPoints, fontStyle);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0002C7BC File Offset: 0x0002A9BC
		private void l(Graphics A_1)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.LineAlignment = StringAlignment.Center;
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.FormatFlags = (StringFormatFlags.FitBlackBox | StringFormatFlags.MeasureTrailingSpaces | StringFormatFlags.NoWrap);
			this.d = this.c;
			int num = this.StartTime.Hours;
			this.f();
			this.i = (int)(Interval.OneMinute / this.a);
			if (this.StartTime.Minutes != 0)
			{
				int num2 = this.StartTime.Minutes / (int)(Interval.OneMinute / this.a);
				this.d -= num2 * this.a;
				num++;
			}
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(PredefinedStyle.TimeNavigator);
			scheduleFormatStyle.a(VisualStyle.Standard, this.a.f(), Office2007ColorScheme.Default, Color.Empty, null);
			CultureInfo currentCulture = CultureInfo.CurrentCulture;
			string text = currentCulture.DateTimeFormat.AMDesignator;
			if (text == global::a.a(""))
			{
				text = global::a.a("ᒙᒙ");
			}
			Pen pen;
			if (this.c && !scheduleFormatStyle.BackColor.IsEmpty)
			{
				pen = new Pen(ControlPaint.Dark(scheduleFormatStyle.BackColor, 0f));
			}
			else
			{
				pen = new Pen(Color.Black);
			}
			int num3 = (int)A_1.MeasureString(text, this.DayFont, 0).Width + 2;
			int num4;
			if (this.a == Interval.SixtyMinutes)
			{
				num4 = (int)A_1.MeasureString(global::a.a("ᒚᒛᒣ"), this.f, 0, stringFormat).Width + num3;
			}
			else
			{
				num4 = (int)A_1.MeasureString(global::a.a("ᒚᒛ"), this.f, 0, stringFormat).Width + num3;
			}
			Rectangle rectangle = new Rectangle(this.b.Left, this.c - 1, num4 + 5, this.e - this.c + 1);
			int num5 = this.a;
			if (this.a != Interval.SixtyMinutes)
			{
				num5 *= 2;
			}
			Font font = scheduleFormatStyle.a(this.DayFont);
			this.b = this.b.Left + num4 + 10;
			int num6 = (int)A_1.MeasureString(global::a.a("ᒚᒛ"), this.f, rectangle.Width, stringFormat).Width + this.b.Left;
			string format = global::a.a("ᒎᓑ");
			string text2;
			string text3;
			if (this.a.TimeFormat == TimeFormat.TwentyFourHours)
			{
				format = global::a.a("ᒎᒱ");
				text2 = global::a.a("ᒙᒙ");
				text3 = global::a.a("ᒙᒙ");
			}
			else
			{
				text2 = text;
				text3 = currentCulture.DateTimeFormat.PMDesignator;
			}
			if (text2 == string.Empty)
			{
				text2 = global::a.a("ᒙᒙ");
			}
			if (text3 == string.Empty)
			{
				text3 = global::a.a("ᒙᒙ");
			}
			text2 = text2.ToLower(currentCulture);
			text3 = text3.ToLower(currentCulture);
			DateTime dateTime = this.a.Dates[0].Date.Add(this.StartTime);
			DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.TimeNavigator, rectangle, null);
			this.a.a(drawScheduleAreaEventArgs);
			if (drawScheduleAreaEventArgs.Handled)
			{
				return;
			}
			if (this.c)
			{
				Brush brush = scheduleFormatStyle.a(rectangle);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle);
				}
			}
			Region region = new Region(rectangle);
			Region clip = A_1.Clip;
			A_1.Clip = region;
			if (this.c)
			{
				Color color = SystemColors.ControlDark;
				if (this.a.f() != null)
				{
					color = this.a.f().ControlColor;
					color = ControlPaint.Dark(color, 0f);
				}
				Pen pen2 = new Pen(color);
				A_1.DrawRectangle(pen2, rectangle);
				pen2.Dispose();
			}
			else
			{
				A_1.DrawRectangle(Pens.Black, rectangle);
			}
			do
			{
				string s = global::a.a("ᒙᒙ");
				if (dateTime.TimeOfDay.Hours == 0)
				{
					s = text2;
				}
				else if (dateTime.TimeOfDay.Hours == 12)
				{
					s = text3;
				}
				else if (dateTime.TimeOfDay.Hours == num)
				{
					if (dateTime.TimeOfDay.Hours < 12)
					{
						s = text2;
					}
					else
					{
						s = text3;
					}
				}
				string text4 = dateTime.ToString(format, currentCulture);
				if (this.a == Interval.SixtyMinutes)
				{
					if (s == global::a.a("ᒙᒙ"))
					{
						text4 += global::a.a("ᒣ");
					}
					else
					{
						text4 += global::a.a("ᒉ");
					}
				}
				Brush brush2 = scheduleFormatStyle.a(this.a.r());
				stringFormat.Alignment = StringAlignment.Far;
				Rectangle r = new Rectangle(this.b.Left, this.d, num4 - num3 + 1, num5);
				if (this.c)
				{
					if (brush2 != null)
					{
						A_1.DrawString(text4, this.f, brush2, r, stringFormat);
					}
				}
				else
				{
					A_1.DrawString(text4, this.f, this.b, r, stringFormat);
				}
				Point pt = new Point(this.b.Left + 5, this.d);
				Point pt2 = new Point(this.b.Left + num4, this.d);
				A_1.DrawLine(pen, pt, pt2);
				Rectangle r2 = new Rectangle(num6 + 1, this.d, this.b.Left + num4 - num6, this.a);
				stringFormat.Alignment = StringAlignment.Center;
				if (this.c)
				{
					if (brush2 != null)
					{
						A_1.DrawString(s, font, brush2, r2, stringFormat);
					}
				}
				else
				{
					A_1.DrawString(s, font, this.b, r2, stringFormat);
				}
				int num7 = 0;
				for (int i = 1; i < (int)this.a; i++)
				{
					if (this.a.ShowMinutesInTimeNavigator)
					{
						if (num7 > 0)
						{
							r2 = new Rectangle(num6 + 1, this.d, num4 - num6 + this.b.Left + 1, this.a);
							if (brush2 != null)
							{
								A_1.DrawString(num7.ToString(), font, brush2, r2, stringFormat);
							}
						}
						num7 += this.i;
					}
					this.d += this.a;
					pt = new Point(num6, this.d);
					pt2 = new Point(this.b.Left + num4, this.d);
					A_1.DrawLine(pen, pt, pt2);
				}
				if (this.a.ShowMinutesInTimeNavigator)
				{
					if (num7 > 0)
					{
						r2 = new Rectangle(num6 + 1, this.d, num4 - num6 + this.b.Left + 1, this.a);
						if (brush2 != null)
						{
							A_1.DrawString(num7.ToString(), font, brush2, r2, stringFormat);
						}
					}
					num7 += this.i;
				}
				this.d += this.a;
				dateTime = dateTime.AddHours(1.0);
			}
			while (this.d <= rectangle.Bottom);
			A_1.Clip = clip;
			region.Dispose();
			stringFormat.Dispose();
			scheduleFormatStyle.c();
			if (pen != null)
			{
				pen.Dispose();
			}
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0002CF14 File Offset: 0x0002B114
		internal JNSAY a(DateTime A_1, ScheduleAppointmentOwner A_2)
		{
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (jnsay.a() == A_1.Date && jnsay.a() != null && jnsay.a().Equals(A_2))
				{
					return jnsay;
				}
			}
			return null;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0002CF98 File Offset: 0x0002B198
		private void b(Graphics A_1, JNSAY A_2)
		{
			int num = (int)(Interval.OneMinute / this.a);
			Rectangle rect = this.b;
			rect.Y = this.c + 1;
			rect.Height = this.e - rect.Y;
			Region region = new Region(rect);
			Region clip = A_1.Clip;
			A_1.Clip = region;
			Brush brush = this.a.an();
			if (A_2 != null)
			{
				Rectangle rect2 = new Rectangle(A_2.a.Left - 5, A_2.a.Top, 5, A_2.a.Height);
				float num2 = (float)A_2.a.Top;
				if (this.c)
				{
					if (brush != null)
					{
						A_1.FillRectangle(brush, rect2.Left, rect2.Top, rect2.Width, rect2.Height);
					}
				}
				else
				{
					A_1.FillRectangle(this.a, rect2);
				}
				DateTime dateTime = A_2.a().Add(this.StartTime);
				foreach (object obj in this.a.e)
				{
					ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
					if (!A_2.a().a(scheduleAppointment.Owner) || scheduleAppointment.StartTime.Date > A_2.a() || dateTime.Date > A_2.a())
					{
						break;
					}
					if (scheduleAppointment.EndTime > dateTime)
					{
						float num3 = (float)scheduleAppointment.Duration.TotalMinutes / (float)num;
						if (scheduleAppointment.StartTime < dateTime)
						{
							num3 -= (float)dateTime.Subtract(scheduleAppointment.StartTime).TotalMinutes / (float)num;
						}
						float height = num3 * (float)this.a;
						if (scheduleAppointment.StartTime > dateTime)
						{
							num2 += (float)scheduleAppointment.StartTime.Subtract(dateTime).TotalMinutes / (float)num * (float)this.a;
						}
						RectangleF rect3 = new RectangleF((float)rect2.Left, num2, (float)rect2.Width, height);
						if (this.c)
						{
							Brush brush2 = this.a.n(scheduleAppointment);
							if (brush2 != null)
							{
								A_1.FillRectangle(brush2, rect3);
							}
						}
						else
						{
							A_1.FillRectangle(this.a, rect3);
						}
						num2 = (float)scheduleAppointment.EndTime.TimeOfDay.Subtract(this.StartTime).TotalMinutes / (float)num * (float)this.a + (float)this.c;
						dateTime = scheduleAppointment.EndTime;
					}
				}
				JNSF jnsf = this.a.a.a(A_2.a(), A_2.a());
				ArrayList arrayList;
				if (jnsf != null)
				{
					arrayList = jnsf.a();
				}
				else
				{
					arrayList = new ArrayList();
				}
				foreach (object obj2 in arrayList)
				{
					ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj2;
					if (!A_2.a().a(scheduleAppointment2.Owner) || scheduleAppointment2.StartTime.Date > A_2.a() || dateTime.Date > A_2.a())
					{
						break;
					}
					if (scheduleAppointment2.EndTime > dateTime)
					{
						float num4 = (float)scheduleAppointment2.Duration.TotalMinutes / (float)num;
						if (scheduleAppointment2.StartTime < dateTime)
						{
							num4 -= (float)dateTime.Subtract(scheduleAppointment2.StartTime).TotalMinutes / (float)num;
						}
						float height2 = num4 * (float)this.a;
						if (scheduleAppointment2.StartTime > dateTime)
						{
							num2 += (float)scheduleAppointment2.StartTime.Subtract(dateTime).TotalMinutes / (float)num * (float)this.a;
						}
						RectangleF rect4 = new RectangleF((float)rect2.Left, num2, (float)rect2.Width, height2);
						if (rect4.Bottom > (float)this.b.Bottom)
						{
							rect4.Height = (float)this.b.Bottom - rect4.Top;
						}
						if (this.c)
						{
							Brush brush2 = this.a.n(scheduleAppointment2);
							if (brush2 != null)
							{
								A_1.FillRectangle(brush2, rect4);
							}
						}
						else
						{
							A_1.FillRectangle(this.a, rect4);
						}
						num2 = (float)scheduleAppointment2.EndTime.TimeOfDay.Subtract(this.StartTime).TotalMinutes / (float)num * (float)this.a + (float)this.c;
						dateTime = scheduleAppointment2.EndTime;
					}
				}
			}
			if (this.c)
			{
				ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(PredefinedStyle.TimeNavigator);
				scheduleFormatStyle.a(VisualStyle.Standard, this.a.f(), Office2007ColorScheme.Default, Color.Empty, null);
				Color color = scheduleFormatStyle.BackColor;
				color = ControlPaint.Dark(color, 0f);
				Pen pen = this.a(color);
				A_1.DrawLine(pen, this.b - 5, this.c - 1, this.b - 5, this.e);
				pen.Dispose();
			}
			else
			{
				A_1.DrawLine(Pens.Black, this.b - 5, this.c - 1, this.b - 5, this.e);
			}
			region.Dispose();
			region = null;
			A_1.Clip = clip;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0002D56C File Offset: 0x0002B76C
		private void c(Graphics A_1, JNSAY A_2)
		{
			if (this.a.ap() && this.a.ShowOwnersHeader)
			{
				this.b(A_1, A_2);
				return;
			}
			int num = (int)(Interval.OneMinute / this.a);
			Rectangle rect = this.b;
			rect.Y = this.c + 1;
			rect.Height = this.e - rect.Y;
			Region region = new Region(rect);
			Region clip = A_1.Clip;
			A_1.Clip = region;
			Brush brush = this.a.an();
			Rectangle rect2 = new Rectangle(A_2.a.Left - 5, A_2.a.Top, 5, A_2.a.Height);
			float num2 = (float)A_2.a.Top;
			if (this.c)
			{
				if (brush != null)
				{
					A_1.FillRectangle(brush, rect2.Left, rect2.Top, rect2.Width, rect2.Height);
				}
			}
			else
			{
				A_1.FillRectangle(this.a, rect2);
			}
			DateTime dateTime = A_2.a().Add(this.StartTime);
			foreach (object obj in this.a.e)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (scheduleAppointment.StartTime.Date > A_2.a() || dateTime.Date > A_2.a())
				{
					break;
				}
				if (scheduleAppointment.EndTime > dateTime)
				{
					float num3 = (float)scheduleAppointment.Duration.TotalMinutes / (float)num;
					if (scheduleAppointment.StartTime < dateTime)
					{
						num3 -= (float)dateTime.Subtract(scheduleAppointment.StartTime).TotalMinutes / (float)num;
					}
					float height = num3 * (float)this.a;
					if (scheduleAppointment.StartTime > dateTime)
					{
						num2 += (float)scheduleAppointment.StartTime.Subtract(dateTime).TotalMinutes / (float)num * (float)this.a;
					}
					RectangleF rect3 = new RectangleF((float)rect2.Left, num2, (float)rect2.Width, height);
					if (rect3.Bottom > (float)this.b.Bottom)
					{
						rect3.Height = (float)this.b.Bottom - rect3.Top;
					}
					if (this.c)
					{
						Brush brush2 = this.a.n(scheduleAppointment);
						if (brush2 != null)
						{
							A_1.FillRectangle(brush2, rect3);
						}
					}
					else
					{
						A_1.FillRectangle(this.a, rect3);
					}
					num2 = (float)scheduleAppointment.EndTime.TimeOfDay.Subtract(this.StartTime).TotalMinutes / (float)num * (float)this.a + (float)this.c;
					dateTime = scheduleAppointment.EndTime;
				}
			}
			foreach (object obj2 in this.a.d)
			{
				ScheduleAppointment scheduleAppointment2 = (ScheduleAppointment)obj2;
				if (scheduleAppointment2.StartTime.Date > A_2.a() || dateTime.Date > A_2.a())
				{
					break;
				}
				if (scheduleAppointment2.EndTime > dateTime)
				{
					float num4 = (float)scheduleAppointment2.Duration.TotalMinutes / (float)num;
					if (scheduleAppointment2.StartTime < dateTime)
					{
						num4 -= (float)dateTime.Subtract(scheduleAppointment2.StartTime).TotalMinutes / (float)num;
					}
					float height2 = num4 * (float)this.a;
					if (scheduleAppointment2.StartTime > dateTime)
					{
						num2 += (float)scheduleAppointment2.StartTime.Subtract(dateTime).TotalMinutes / (float)num * (float)this.a;
					}
					RectangleF rect4 = new RectangleF((float)rect2.Left, num2, (float)rect2.Width, height2);
					if (this.c)
					{
						Brush brush2 = this.a.n(scheduleAppointment2);
						if (brush2 != null)
						{
							A_1.FillRectangle(brush2, rect4);
						}
					}
					else
					{
						A_1.FillRectangle(this.a, rect4);
					}
					num2 = (float)scheduleAppointment2.EndTime.TimeOfDay.Subtract(this.StartTime).TotalMinutes / (float)num * (float)this.a + (float)this.c;
					dateTime = scheduleAppointment2.EndTime;
				}
			}
			if (this.c)
			{
				ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(PredefinedStyle.TimeNavigator);
				scheduleFormatStyle.a(VisualStyle.Standard, this.a.f(), Office2007ColorScheme.Default, Color.Empty, null);
				Color color = scheduleFormatStyle.BackColor;
				color = ControlPaint.Dark(color, 0f);
				Pen pen = this.a(color);
				A_1.DrawLine(pen, this.b - 5, this.c - 1, this.b - 5, this.e);
				pen.Dispose();
			}
			else
			{
				A_1.DrawLine(Pens.Black, this.b - 5, this.c - 1, this.b - 5, this.e);
			}
			region.Dispose();
			region = null;
			A_1.Clip = clip;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0002DB00 File Offset: 0x0002BD00
		private int b(int A_1, int A_2)
		{
			foreach (object obj in this.c)
			{
				JNSAU jnsau = (JNSAU)obj;
				if (jnsau.a.Contains(A_1, A_2))
				{
					A_2 += this.a;
					return this.b(A_1, A_2);
				}
			}
			return A_2;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0002DB7C File Offset: 0x0002BD7C
		private void a(JNSAU A_1, int A_2, bool A_3, bool A_4, int A_5)
		{
			A_2 -= 10;
			int num = this.a + this.b.Top + 5;
			if (this.a.ap() && this.a.ShowOwnersHeader)
			{
				num += this.a;
			}
			this.f = this.b(A_5, num);
			A_1.a = new Rectangle(A_5, this.f, A_2, this.a);
			A_1.c(A_3);
			A_1.f(A_4);
			if (!A_3)
			{
				A_1.e(true);
			}
			if (!A_4)
			{
				A_1.d(true);
			}
			if (this.f > this.c - this.a)
			{
				this.c = this.f + this.a;
				this.h++;
			}
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0002DC4C File Offset: 0x0002BE4C
		private void a(JNSAU A_1, DateTime A_2, JNSAY A_3)
		{
			int num = this.g;
			int num2 = 0;
			int num3 = this.b + 5;
			ScheduleAppointment scheduleAppointment = A_1.a();
			DateTime endTime = scheduleAppointment.EndTime;
			foreach (object obj in this.a.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				if (this.DayViewPrintMode != DayViewPrintMode.PagePerDay || A_3 == null || jnsay == A_3)
				{
					if (jnsay.a().a(scheduleAppointment.Owner))
					{
						DateTime dateTime = jnsay.a();
						bool a_ = dateTime == scheduleAppointment.StartTime.Date;
						bool a_2 = dateTime <= endTime && dateTime.AddDays(1.0) >= endTime;
						if (A_2 <= dateTime && endTime > dateTime)
						{
							num2 += num;
							if (num2 > 0)
							{
								this.a(A_1, num2, a_, a_2, num3);
								JNSAU jnsau = this.a(scheduleAppointment);
								if (jnsau != null && jnsay.a() < this.a.Dates[this.a.Dates.Count - 1].Date && jnsay.a() < scheduleAppointment.c.Date)
								{
									this.a(jnsau, jnsay.a().AddDays(1.0), A_3);
								}
								break;
							}
						}
						else
						{
							num3 += num + 5;
						}
					}
					else
					{
						num3 += num + 5;
					}
				}
			}
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0002DE28 File Offset: 0x0002C028
		private void c(JNSAU A_1, JNSAY A_2)
		{
			if (this.a.ap())
			{
				this.a(A_1, A_1.a().d.Date, A_2);
				return;
			}
			int num = this.g;
			int num2 = 0;
			int num3 = this.b + 5;
			ScheduleAppointment scheduleAppointment = A_1.a();
			DateTime endTime = scheduleAppointment.EndTime;
			DateTime date = scheduleAppointment.StartTime.Date;
			if (this.a == DayViewPrintMode.PagePerView)
			{
				using (IEnumerator enumerator = this.a.Dates.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						DateTime t = (DateTime)obj;
						if (scheduleAppointment.StartTime.Date <= t && scheduleAppointment.EndTime > t)
						{
							num2 += num;
						}
						else if (scheduleAppointment.StartTime.Date > t)
						{
							num3 += num;
						}
					}
					goto IL_F1;
				}
			}
			num2 += num;
			IL_F1:
			num2 -= 10;
			int a_ = this.a + this.b.Top + 5;
			this.f = this.b(num3, a_);
			A_1.a = new Rectangle(num3, this.f, num2, this.a - 2);
			if (this.f > this.c - this.a)
			{
				this.c = this.f + this.a;
				this.h++;
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0002DFB4 File Offset: 0x0002C1B4
		private void a(Graphics A_1, Pen A_2, PointF A_3, int A_4, float A_5, float A_6)
		{
			float x = A_3.X + A_6 * (float)Math.Cos((double)A_4 * 3.141592653589793 / 180.0);
			float y = A_3.Y + A_6 * (float)Math.Sin((double)A_4 * 3.141592653589793 / 180.0);
			PointF pt = new PointF(x, y);
			x = A_3.X + A_5 * (float)Math.Cos((double)A_4 * 3.141592653589793 / 180.0);
			y = A_3.Y + A_5 * (float)Math.Sin((double)A_4 * 3.141592653589793 / 180.0);
			PointF pt2 = new PointF(x, y);
			A_1.DrawLine(A_2, pt, pt2);
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0002E084 File Offset: 0x0002C284
		internal Pen g()
		{
			if (this.a == null)
			{
				if (this.c)
				{
					this.a = new Pen(this.a.AppointmentOutLineColor);
				}
				else
				{
					this.a = new Pen(Color.Black);
				}
			}
			return this.a;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0002E0C4 File Offset: 0x0002C2C4
		private void a(Graphics A_1, bool A_2, ScheduleAppointment A_3, Rectangle A_4)
		{
			float x = (float)(A_4.Left + 1);
			Pen a_ = this.g();
			Brush brush = null;
			float num = 14f;
			float y = (float)A_4.Top + ((float)A_4.Height - num) / 2f;
			bool flag = false;
			float num2;
			int num3;
			if (A_2)
			{
				x = (float)A_4.Right - num - 2f;
				num2 = (float)A_3.EndTime.TimeOfDay.TotalHours;
				num3 = A_3.EndTime.TimeOfDay.Minutes;
				if (A_3.EndTime.TimeOfDay.TotalHours >= 12.0)
				{
					a_ = Pens.White;
					brush = new SolidBrush(this.a.Color);
					flag = true;
				}
			}
			else
			{
				num2 = (float)A_3.StartTime.TimeOfDay.Hours;
				num3 = A_3.StartTime.TimeOfDay.Minutes;
				if (A_3.StartTime.TimeOfDay.TotalHours >= 12.0)
				{
					a_ = Pens.White;
					brush = new SolidBrush(this.a.Color);
					flag = true;
				}
			}
			if (num2 > 12f)
			{
				num2 -= 12f;
			}
			num2 -= 3f;
			num3 -= 15;
			RectangleF rect = new RectangleF(x, y, num, num);
			float num4 = rect.Width / 2f;
			PointF a_2 = new PointF(rect.Left + rect.Width / 2f, rect.Top + rect.Height / 2f);
			if (this.a.ClockStyle == ClockStyle.Flat || !this.c)
			{
				A_1.DrawEllipse(this.a, rect);
				if (brush != null)
				{
					A_1.FillEllipse(brush, rect);
				}
				for (int i = 0; i <= 360; i += 30)
				{
					this.a(A_1, a_, a_2, i, num4 - 1f, num4);
				}
			}
			else
			{
				a_ = Pens.Black;
				Bitmap image;
				if (flag)
				{
					image = JNSW.a(JNSAQ.b());
				}
				else
				{
					image = JNSW.a(JNSAQ.a());
				}
				if ((float)A_4.Right > rect.Right && (float)A_4.Left <= rect.Left)
				{
					A_1.DrawImageUnscaled(image, (int)rect.X, (int)rect.Y);
				}
			}
			float num5;
			if (num2 < 0f)
			{
				num5 = 360f + num2 * 30f;
			}
			else
			{
				num5 = num2 * 30f;
			}
			int a_3;
			if (num3 < 0)
			{
				a_3 = 360 + num3 * 6;
			}
			else
			{
				a_3 = num3 * 6;
			}
			this.a(A_1, a_, a_2, (int)num5, 0f, num4 / 2f - 1f);
			this.a(A_1, a_, a_2, a_3, 0f, num4 - 2f);
			if (flag)
			{
				brush.Dispose();
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0002E3BC File Offset: 0x0002C5BC
		private void a(Graphics A_1, JNSAU A_2, Rectangle A_3)
		{
			Rectangle rectangle = A_3;
			if (A_2.l)
			{
				rectangle = this.a(A_1, A_2.d(), A_2.g(), A_3);
			}
			Region region = null;
			ScheduleFormatStyle scheduleFormatStyle = null;
			ScheduleFormatStyle scheduleFormatStyle2 = null;
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Near;
			stringFormat.LineAlignment = StringAlignment.Center;
			stringFormat.FormatFlags = StringFormatFlags.NoWrap;
			stringFormat.Trimming = StringTrimming.EllipsisCharacter;
			scheduleFormatStyle = new ScheduleFormatStyle(this.a.AppointmentsFormatStyle);
			scheduleFormatStyle2 = scheduleFormatStyle.a(A_2.a().FormatStyle);
			int num = JNSW.a(A_2.a, A_2.a().ImageIndex1, A_2.a().ImageKey1);
			int num2 = JNSW.a(A_2.a, A_2.a().ImageIndex2, A_2.a().ImageKey2);
			int num3 = JNSW.a(A_2.a, A_2.a().ImageIndex3, A_2.a().ImageKey3);
			int num4 = JNSW.a(A_2.a, A_2.a().ImageIndex4, A_2.a().ImageKey4);
			foreach (object obj in this.a.FormatConditions)
			{
				ScheduleFormatCondition scheduleFormatCondition = (ScheduleFormatCondition)obj;
				if (scheduleFormatCondition.Enabled && scheduleFormatCondition.a(A_2.a()))
				{
					int num5 = JNSW.a(A_2.a, scheduleFormatCondition.ImageIndex1, scheduleFormatCondition.ImageKey1);
					int num6 = JNSW.a(A_2.a, scheduleFormatCondition.ImageIndex2, scheduleFormatCondition.ImageKey2);
					int num7 = JNSW.a(A_2.a, scheduleFormatCondition.ImageIndex3, scheduleFormatCondition.ImageKey3);
					int num8 = JNSW.a(A_2.a, scheduleFormatCondition.ImageIndex4, scheduleFormatCondition.ImageKey4);
					if (scheduleFormatCondition.AllowMerge)
					{
						scheduleFormatStyle2 = scheduleFormatStyle2.a(scheduleFormatCondition.FormatStyle);
						if (num5 != -1)
						{
							num = num5;
						}
						if (num6 != -1)
						{
							num2 = num6;
						}
						if (num7 != -1)
						{
							num3 = num7;
						}
						if (num8 != -1)
						{
							num4 = num8;
						}
					}
					else
					{
						scheduleFormatStyle2 = scheduleFormatStyle.a(A_2.a().FormatStyle).a(scheduleFormatCondition.FormatStyle);
						if (num5 != -1)
						{
							num = num5;
						}
						else
						{
							num = JNSW.a(A_2.a, A_2.a().ImageIndex1, A_2.a().ImageKey1);
						}
						if (num6 != -1)
						{
							num2 = num6;
						}
						else
						{
							num2 = JNSW.a(A_2.a, A_2.a().ImageIndex2, A_2.a().ImageKey2);
						}
						if (num7 != -1)
						{
							num3 = num7;
						}
						else
						{
							num3 = JNSW.a(A_2.a, A_2.a().ImageIndex3, A_2.a().ImageKey3);
						}
						if (num8 != -1)
						{
							num4 = num8;
						}
						else
						{
							num4 = JNSW.a(A_2.a, A_2.a().ImageIndex4, A_2.a().ImageKey4);
						}
					}
				}
			}
			if (this.c)
			{
				Brush brush = scheduleFormatStyle2.a(rectangle);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle);
				}
			}
			else
			{
				A_1.FillRectangle(this.a, rectangle);
			}
			if (A_2.l)
			{
				if (this.a.ClockStyle != ClockStyle.None)
				{
					if (A_2.d())
					{
						this.a(A_1, false, A_2.a(), A_3);
						rectangle.X += 15;
						rectangle.Width -= 15;
					}
					if (A_2.g())
					{
						this.a(A_1, true, A_2.a(), A_3);
						rectangle.Width -= 15;
					}
				}
			}
			else if (A_2.m)
			{
				if (this.a.ClockStyle != ClockStyle.None)
				{
					Rectangle rectangle2 = this.a(A_1, A_2.a(), A_3);
					rectangle.X = rectangle2.Right + 2;
					rectangle.Width -= rectangle2.Width + 5;
					stringFormat.Alignment = StringAlignment.Near;
				}
			}
			else
			{
				rectangle = A_2.a(A_1, rectangle);
				stringFormat.Alignment = StringAlignment.Near;
			}
			Region clip = A_1.Clip;
			if (A_2.a(num, num2, num3, num4))
			{
				int left = rectangle.Left;
				region = new Region(rectangle);
				A_1.Clip = region;
				A_2.a(A_1, rectangle.Width, rectangle.Left, rectangle.Top, rectangle.Height, A_2.a(), num, num2, num3, num4, false);
				rectangle.X = A_2.f;
				rectangle.Width -= rectangle.X - left;
				stringFormat.Alignment = StringAlignment.Near;
			}
			string text = global::a.a("");
			if (A_2.a().Prefix != global::a.a(""))
			{
				text = A_2.a().Prefix + global::a.a("ᒉ") + A_2.a().Text;
			}
			else if (this.a.AppointmentsPrefix != global::a.a(""))
			{
				text = this.a.AppointmentsPrefix + global::a.a("ᒉ") + A_2.a().Text;
			}
			else
			{
				text = A_2.a().Text;
			}
			if (text.Length > 0)
			{
				if (A_2.a().Duration.TotalDays >= 1.0)
				{
					stringFormat.Alignment = this.a.AllDayEventsAlignment;
				}
				if (this.c)
				{
					Color color = scheduleFormatStyle2.a(this.a.r());
					Brush brush2 = new SolidBrush(color);
					A_1.DrawString(text, scheduleFormatStyle2.a(this.j()), brush2, rectangle, stringFormat);
					brush2.Dispose();
				}
				else
				{
					A_1.DrawString(text, scheduleFormatStyle2.a(this.j()), this.b, rectangle, stringFormat);
				}
			}
			if (scheduleFormatStyle2 != null)
			{
				scheduleFormatStyle2.c();
			}
			if (scheduleFormatStyle != null)
			{
				scheduleFormatStyle.c();
			}
			stringFormat.Dispose();
			stringFormat = null;
			if (region != null)
			{
				region.Dispose();
				region = null;
				A_1.Clip = clip;
			}
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0002E9EC File Offset: 0x0002CBEC
		internal Rectangle a(Graphics A_1, ScheduleAppointment A_2, Rectangle A_3)
		{
			Rectangle empty = Rectangle.Empty;
			if (A_3.Width - 36 >= 50)
			{
				empty = new Rectangle(A_3.Left + 3, A_3.Top, 33, A_3.Height);
				this.a(A_1, false, A_2, empty);
				this.a(A_1, true, A_2, empty);
			}
			else if (A_3.Width - 18 >= 50)
			{
				empty = new Rectangle(A_3.Left + 3, A_3.Top, 18, A_3.Height);
				this.a(A_1, false, A_2, empty);
			}
			return empty;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0002EA7C File Offset: 0x0002CC7C
		internal bool a(ScheduleAppointment[] A_1, ScheduleAppointment A_2, DateTime A_3)
		{
			int num = (int)A_2.b(A_3).TotalMinutes;
			int num2 = (int)A_2.a(A_3).TotalMinutes;
			int num3 = num / this.i;
			if (num % this.i != 0 || num2 % this.i != 0)
			{
				num3++;
			}
			else if (num3 == 0)
			{
				num3++;
			}
			int num4 = num2 / this.i;
			if (num3 + num4 > A_1.Length)
			{
				num3 = A_1.Length - num4;
			}
			for (int i = num4; i < num4 + num3; i++)
			{
				if (A_1[i] != null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0002EB0C File Offset: 0x0002CD0C
		internal void a(ScheduleAppointment A_1, DateTime A_2, int A_3, int A_4, JNSAY A_5)
		{
			if (A_5 != null)
			{
				JNSAU jnsau = new JNSAU(A_1, this.a, (int)this.a, false, ScheduleView.DayView, A_2, this.a, true);
				jnsau.a = this.DayFont;
				jnsau.a(new TimeSpan(0, A_3 * this.i, 0));
				jnsau.b(new TimeSpan(0, (A_3 + A_4) * this.i, 0));
				if (this.a.ap())
				{
					jnsau.a(A_5.a());
				}
				else
				{
					jnsau.a(null);
				}
				this.a.Add(jnsau);
			}
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0002EBA8 File Offset: 0x0002CDA8
		private void a(ScheduleAppointment[] A_1, ScheduleAppointment A_2, DateTime A_3, JNSAY A_4)
		{
			int num = (int)A_2.b(A_3).TotalMinutes;
			int num2 = (int)A_2.a(A_3).TotalMinutes;
			int num3 = num2 / this.i;
			int num4 = (int)this.StartTime.TotalMinutes / this.i * this.a;
			int num5 = (num2 % this.i + num) / this.i;
			int num6 = this.c;
			if ((num2 % this.i + num) % this.i != 0)
			{
				num5++;
			}
			if (num5 == 0)
			{
				num5++;
			}
			if (this.a(A_1, A_2, A_3))
			{
				for (int i = num3; i < num3 + num5; i++)
				{
					A_1.SetValue(A_2, i);
				}
				A_2.e = this.b.IndexOf(A_1);
				A_2.a(num3 * this.a - num4 + num6);
				A_2.b(num5 * this.a);
				this.a(A_2, A_3, num3, num5, A_4);
				return;
			}
			int num7 = this.b.IndexOf(A_1);
			if (num7 == this.b.Count - 1)
			{
				ScheduleAppointment[] array = new ScheduleAppointment[A_1.Length];
				this.b.Add(array);
				this.a(array, A_2, A_3, A_4);
				return;
			}
			this.a((ScheduleAppointment[])this.b[num7 + 1], A_2, A_3, A_4);
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0002ED0C File Offset: 0x0002CF0C
		private void h()
		{
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					JNSAU jnsau = (JNSAU)obj;
					jnsau.a();
				}
				this.a.Clear();
			}
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0002ED78 File Offset: 0x0002CF78
		private void a(JNSAY A_1)
		{
			try
			{
				int num = (int)(this.a * (Interval)24);
				this.a = new ArrayList();
				this.i = (int)(Interval.OneMinute / this.a);
				this.b = new ArrayList();
				this.a = new ScheduleAppointment[num];
				this.b.Add(this.a);
				ArrayList arrayList;
				if (this.a.ap())
				{
					arrayList = this.a.a.a(A_1.a(), A_1.a()).a();
				}
				else if (this.a.CurrentOwner == null)
				{
					arrayList = this.a.a.a(A_1.a()).a();
				}
				else
				{
					arrayList = this.a.a.a(A_1.a(), this.a.CurrentOwner).a();
				}
				foreach (object obj in arrayList)
				{
					ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
					if (!this.a.ShowAllDayArea || scheduleAppointment.c() < 24)
					{
						this.a(this.a, scheduleAppointment, A_1.a(), A_1);
					}
				}
				foreach (object obj2 in this.a)
				{
					JNSAU jnsau = (JNSAU)obj2;
					if (!(jnsau.a != A_1.a()) && jnsau.a() == A_1.a())
					{
						ScheduleAppointment scheduleAppointment2 = jnsau.a();
						int num2 = scheduleAppointment2.e;
						int num3 = scheduleAppointment2.e + 1;
						while (num3 < this.b.Count && this.a((ScheduleAppointment[])this.b[num3], scheduleAppointment2, A_1.a()))
						{
							num2 = num3;
							num3++;
						}
						int num4 = A_1.a.Width + 5;
						int num5 = A_1.a.Left - 5;
						int num6 = num4 / this.b.Count;
						num4 = num6 * (num2 - scheduleAppointment2.e + 1) - 5;
						num5 += num6 * scheduleAppointment2.e;
						jnsau.a = new Rectangle(num5, scheduleAppointment2.a(), num4, scheduleAppointment2.b());
						A_1.a(this.b.Count);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0002F050 File Offset: 0x0002D250
		private Rectangle a(Graphics A_1, bool A_2, bool A_3, Rectangle A_4)
		{
			Pen pen = this.g();
			A_1.DrawLine(pen, A_4.Left, A_4.Top, A_4.Right, A_4.Top);
			A_1.DrawLine(pen, A_4.Left, A_4.Bottom - 1, A_4.Right, A_4.Bottom - 1);
			if (A_2)
			{
				A_1.DrawLine(pen, A_4.Left, A_4.Top, A_4.Left, A_4.Bottom);
				A_4.X++;
				A_4.Width--;
			}
			if (A_3)
			{
				A_1.DrawLine(pen, A_4.Right - 1, A_4.Top, A_4.Right - 1, A_4.Bottom);
				A_4.Width--;
			}
			A_4.Y++;
			A_4.Height -= 2;
			return A_4;
		}

		// Token: 0x060004AF RID: 1199 RVA: 0x0002F14C File Offset: 0x0002D34C
		private bool a(JNSAU A_1)
		{
			return this.a.ShowTimeHintOnAppointments != TimeHintOnAppointments.Never && (this.a.ShowTimeHintOnAppointments == TimeHintOnAppointments.Always || A_1.a() != A_1.a().StartTime.TimeOfDay || A_1.b() > this.EndTime);
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x0002F1B4 File Offset: 0x0002D3B4
		private void a(Graphics A_1, JNSAU A_2, Rectangle A_3, Rectangle A_4)
		{
			Region clip = A_1.Clip;
			Rectangle rectangle = new Rectangle(A_3.Left + 5, A_3.Top, A_3.Width - 5, A_3.Height);
			A_1.DrawRectangle(this.g(), rectangle.Left, rectangle.Top, rectangle.Width - 1, rectangle.Height - 1);
			Rectangle rectangle2 = rectangle;
			rectangle2.Inflate(-1, -1);
			ScheduleFormatStyle scheduleFormatStyle = null;
			ScheduleFormatStyle scheduleFormatStyle2 = null;
			scheduleFormatStyle = new ScheduleFormatStyle(this.a.AppointmentsFormatStyle);
			scheduleFormatStyle2 = scheduleFormatStyle.a(A_2.a().FormatStyle);
			int num = JNSW.a(A_2.a, A_2.a().ImageIndex1, A_2.a().ImageKey1);
			int num2 = JNSW.a(A_2.a, A_2.a().ImageIndex2, A_2.a().ImageKey2);
			int num3 = JNSW.a(A_2.a, A_2.a().ImageIndex3, A_2.a().ImageKey3);
			int num4 = JNSW.a(A_2.a, A_2.a().ImageIndex4, A_2.a().ImageKey4);
			Color borderColor = A_2.a().BorderColor;
			foreach (object obj in this.a.FormatConditions)
			{
				ScheduleFormatCondition scheduleFormatCondition = (ScheduleFormatCondition)obj;
				if (scheduleFormatCondition.Enabled && scheduleFormatCondition.a(A_2.a()))
				{
					int num5 = JNSW.a(A_2.a, scheduleFormatCondition.ImageIndex1, scheduleFormatCondition.ImageKey1);
					int num6 = JNSW.a(A_2.a, scheduleFormatCondition.ImageIndex2, scheduleFormatCondition.ImageKey2);
					int num7 = JNSW.a(A_2.a, scheduleFormatCondition.ImageIndex3, scheduleFormatCondition.ImageKey3);
					int num8 = JNSW.a(A_2.a, scheduleFormatCondition.ImageIndex4, scheduleFormatCondition.ImageKey4);
					if (scheduleFormatCondition.AllowMerge)
					{
						scheduleFormatStyle2 = scheduleFormatStyle2.a(scheduleFormatCondition.FormatStyle);
						if (num5 != -1)
						{
							num = num5;
						}
						if (num6 != -1)
						{
							num2 = num6;
						}
						if (num7 != -1)
						{
							num3 = num7;
						}
						if (num8 != -1)
						{
							num4 = num8;
						}
					}
					else
					{
						scheduleFormatStyle2 = scheduleFormatStyle.a(A_2.a().FormatStyle).a(scheduleFormatCondition.FormatStyle);
						if (num5 != -1)
						{
							num = num5;
						}
						else
						{
							num = JNSW.a(A_2.a, A_2.a().ImageIndex1, A_2.a().ImageKey1);
						}
						if (num6 != -1)
						{
							num2 = num6;
						}
						else
						{
							num2 = JNSW.a(A_2.a, A_2.a().ImageIndex2, A_2.a().ImageKey2);
						}
						if (num7 != -1)
						{
							num3 = num7;
						}
						else
						{
							num3 = JNSW.a(A_2.a, A_2.a().ImageIndex3, A_2.a().ImageKey3);
						}
						if (num8 != -1)
						{
							num4 = num8;
						}
						else
						{
							num4 = JNSW.a(A_2.a, A_2.a().ImageIndex4, A_2.a().ImageKey4);
						}
					}
					if (!scheduleFormatCondition.BorderColor.IsEmpty)
					{
						borderColor = scheduleFormatCondition.BorderColor;
					}
				}
			}
			A_2.a(A_1, A_2.a, borderColor, this.c, this.g());
			if (this.c)
			{
				Brush brush = scheduleFormatStyle2.a(rectangle2);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle2);
				}
			}
			else
			{
				A_1.FillRectangle(this.a, rectangle2);
			}
			A_4.Intersect(rectangle2);
			Region region = new Region(A_4);
			A_1.Clip = region;
			if (A_2.a(num, num2, num3, num4))
			{
				A_2.a(A_1, rectangle2.Width, rectangle2.Left, rectangle2.Top, rectangle2.Height, A_2.a(), num, num2, num3, num4, false);
				this.j = A_2.f;
			}
			else
			{
				this.j = rectangle2.Left;
			}
			string text = A_2.a().Text;
			Rectangle a_ = new Rectangle(this.j, rectangle2.Top, rectangle2.Right - this.j, A_3.Height);
			if (rectangle2.Top < this.c)
			{
				int num9 = this.c - rectangle2.Top;
				a_.Y += num9;
				a_.Height -= num9;
				A_2.a(this.StartTime);
			}
			string a_2 = global::a.a("");
			if (A_2.a().Prefix != global::a.a(""))
			{
				a_2 = A_2.a().Prefix + global::a.a("ᒉ") + A_2.a().Text;
			}
			else if (this.a.AppointmentsPrefix != global::a.a(""))
			{
				a_2 = this.a.AppointmentsPrefix + global::a.a("ᒉ") + A_2.a().Text;
			}
			else
			{
				a_2 = A_2.a().Text;
			}
			if (this.c)
			{
				A_2.a(A_1, a_2, a_, this.a(scheduleFormatStyle2), scheduleFormatStyle2.a(this.a.r()), this.a(A_2));
			}
			else
			{
				A_2.a(A_1, a_2, a_, this.a(scheduleFormatStyle2), Color.Black, this.a(A_2));
			}
			if (scheduleFormatStyle2 != null)
			{
				scheduleFormatStyle2.c();
			}
			if (scheduleFormatStyle != null)
			{
				scheduleFormatStyle.c();
			}
			if (region != null)
			{
				region.Dispose();
				A_1.Clip = clip;
			}
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0002F770 File Offset: 0x0002D970
		private void a(Graphics A_1, int A_2, int A_3, int A_4)
		{
			if (this.a.View == ScheduleView.DayView || this.a.View == ScheduleView.WorkWeek)
			{
				foreach (object obj in this.c)
				{
					JNSAU jnsau = (JNSAU)obj;
					DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.Appointments, jnsau.a, jnsau.a());
					this.a.a(drawScheduleAreaEventArgs);
					if (!drawScheduleAreaEventArgs.Handled)
					{
						Rectangle a_ = jnsau.a;
						if (A_4 > 0 && a_.Width > A_4)
						{
							a_.Width = A_4 - 10;
						}
						this.a(A_1, jnsau, a_);
					}
				}
				Region clip = A_1.Clip;
				Rectangle rectangle = this.b;
				rectangle.Y = this.c;
				rectangle.Height = this.e - rectangle.Y;
				Region region = new Region(rectangle);
				A_1.Clip = region;
				foreach (object obj2 in this.a)
				{
					JNSAU jnsau2 = (JNSAU)obj2;
					DrawScheduleAreaEventArgs drawScheduleAreaEventArgs2 = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.Appointments, jnsau2.a, jnsau2.a());
					this.a.a(drawScheduleAreaEventArgs2);
					if (!drawScheduleAreaEventArgs2.Handled)
					{
						this.a(A_1, jnsau2, jnsau2.a, rectangle);
					}
				}
				region.Dispose();
				region = null;
				A_1.Clip = clip;
				return;
			}
			foreach (object obj3 in this.a)
			{
				JNSAU jnsau3 = (JNSAU)obj3;
				DrawScheduleAreaEventArgs drawScheduleAreaEventArgs3 = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.Appointments, jnsau3.a, jnsau3.a());
				this.a.a(drawScheduleAreaEventArgs3);
				if (!drawScheduleAreaEventArgs3.Handled)
				{
					Rectangle a_2 = jnsau3.a;
					JNSAY jnsay = this.a.a(jnsau3.a);
					if (this.a == LayoutPages.TwoPages)
					{
						if (this.k == 1)
						{
							if (jnsay.b() > A_3)
							{
								continue;
							}
						}
						else if (this.a.View == ScheduleView.MonthView)
						{
							a_2.X -= this.l;
						}
						else if (this.k == 2)
						{
							if (jnsay.b() < A_2)
							{
								continue;
							}
							a_2.X -= this.l;
						}
					}
					this.a(A_1, jnsau3, a_2);
				}
			}
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x0002FA3C File Offset: 0x0002DC3C
		private bool d(Graphics A_1, JNSAY A_2)
		{
			this.h = 0;
			if (this.c != null && this.c.Count > 0)
			{
				for (int i = 0; i < this.c.Count; i++)
				{
					JNSAU jnsau = (JNSAU)this.c[i];
					this.c.Remove(jnsau);
					jnsau.a();
					i--;
				}
			}
			this.c = new ArrayList();
			foreach (object obj in this.a.e)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj;
				if (scheduleAppointment.c() >= 24 && (!this.a.ap() || A_2 == null || A_2.a().a(scheduleAppointment.Owner)) && (A_2 == null || (scheduleAppointment.StartTime.Date <= A_2.a() && scheduleAppointment.EndTime > A_2.a())))
				{
					JNSAU jnsau2 = this.a(scheduleAppointment);
					if (jnsau2 != null)
					{
						this.c(jnsau2, A_2);
					}
				}
			}
			if (this.h > 0)
			{
				this.a(A_1, A_2);
				return true;
			}
			return false;
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0002FB8C File Offset: 0x0002DD8C
		internal JNSAU a(ScheduleAppointment A_1)
		{
			JNSAU jnsau = new JNSAU(A_1, this.a, (int)this.a, true, ScheduleView.MonthView, A_1.StartTime, this.a, true);
			jnsau.a = this.DayFont;
			if (A_1.Selected)
			{
				jnsau.a(AppointmentState.Focus);
			}
			else
			{
				jnsau.a(AppointmentState.Normal);
			}
			jnsau.c = false;
			jnsau.a = Rectangle.Empty;
			jnsau.l = true;
			jnsau.m = true;
			this.c.Add(jnsau);
			return jnsau;
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0002FC10 File Offset: 0x0002DE10
		private int i()
		{
			int num = this.b.Top + this.a + 5;
			ArrayList arrayList = this.a.g;
			foreach (object obj in arrayList)
			{
				JNSAU jnsau = (JNSAU)obj;
				if (jnsau.a().a().Bottom > num)
				{
					num = jnsau.a().a().Bottom;
				}
			}
			return num;
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x0002FCB0 File Offset: 0x0002DEB0
		private void a(Graphics A_1, JNSBC A_2, ScheduleFormatStyle A_3, ScheduleFormatStyle A_4, ScheduleFormatStyle A_5, ScheduleFormatStyle A_6, JNSAY A_7)
		{
			ScheduleFormatStyle scheduleFormatStyle = this.a.a(A_2, A_3, A_4, A_5, A_6);
			Brush brush = scheduleFormatStyle.a(A_2.a);
			if (brush != null)
			{
				A_1.FillRectangle(brush, A_2.a);
			}
			scheduleFormatStyle.c();
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x0002FCF4 File Offset: 0x0002DEF4
		private void m(Graphics A_1)
		{
			int num = (int)this.a;
			double num2 = this.EndTime.TotalHours - this.StartTime.TotalHours;
			int num3 = (int)(num2 * (double)num);
			if (num3 == 0)
			{
				num3++;
			}
			else if (num3 < 0)
			{
				throw new InvalidOperationException();
			}
			if (this.a == 0)
			{
				this.a(num3, A_1, this.b.Height);
			}
			this.h(A_1);
			if (this.c == 0)
			{
				this.c = this.b.Top + this.a;
				if (this.a.ap() && this.a.ShowOwnersHeader)
				{
					this.c += this.a;
				}
				if (this.a.ShowAllDayArea)
				{
					this.c += 5;
					if (this.a.g.Count > 0)
					{
						this.c += this.a;
					}
				}
			}
			int a_ = this.b.Bottom - this.c;
			this.a(num3, A_1, a_);
			num3 = (int)(num2 * (double)this.a);
			int num4 = this.a.Dates.Count;
			if (this.a.ap())
			{
				num4 *= this.a.b.Count;
			}
			int num5 = (this.b.Right - this.b - (num4 - 1) * 5) / num4;
			this.g = num5;
			this.d(A_1, null);
			double num6 = ((double)this.b.Bottom - (double)this.c) / (double)this.a;
			int num7 = num3;
			num6 = (num6 - (double)num7) * (double)this.a;
			int num8 = (int)Math.Round(num6);
			if (this.a.ShowAllDayArea)
			{
				this.c += num8;
			}
			else
			{
				this.c = this.b.Top + this.a;
				if (this.a.ap() && this.a.ShowOwnersHeader)
				{
					this.c += this.a;
				}
			}
			this.d = this.c;
			int num9 = this.b;
			int num10 = this.b.Right - (num5 * num4 + (num4 - 1) * 5 + this.b);
			int num11 = num5;
			int num12 = (int)(Interval.OneMinute / this.a);
			this.a = new JNSAR();
			foreach (object obj in this.a.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				JNSAY jnsay2 = new JNSAY(jnsay.a(), jnsay.a());
				jnsay2.a(jnsay.a());
				jnsay2.a(jnsay.a());
				if (jnsay.c() == this.a.a.Count - 1)
				{
					num11 += num10;
				}
				this.d = this.c;
				DateTime dateTime = jnsay2.a().Add(this.StartTime);
				for (int i = 0; i < num3; i++)
				{
					Rectangle bounds = new Rectangle(num9, this.d, num11, this.a);
					JNSBC jnsbc = new JNSBC(i, bounds);
					jnsbc.a(dateTime);
					this.d += this.a;
					jnsbc.c(this.a.a(jnsay2.a(), dateTime, new TimeSpan(0, this.a.MinuteInterval, 0)));
					jnsbc.c(i);
					jnsay2.a().a(jnsbc);
					jnsbc.a(jnsay2);
					dateTime = dateTime.AddMinutes((double)num12);
				}
				this.e = this.d;
				jnsay2.a = new Rectangle(num9, this.c, num11, this.e - this.c);
				num9 += num11 + 5;
				this.a.a(jnsay2);
			}
			this.a = new Rectangle(this.b - 5, this.c, this.b.Right - (this.b - 5), this.e - this.c);
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00030174 File Offset: 0x0002E374
		private void e(Graphics A_1, JNSAY A_2)
		{
			long ticks = DateTime.Now.Ticks;
			Pen pen;
			if (!this.c)
			{
				pen = Pens.Black;
			}
			else
			{
				pen = this.a.ak();
			}
			ScheduleFormatStyle scheduleFormatStyle = new ScheduleFormatStyle(this.a.HourBackgroundStyle);
			ScheduleFormatStyle scheduleFormatStyle2 = scheduleFormatStyle.a(this.a.AlternatingHourBackgroundStyle);
			ScheduleFormatStyle scheduleFormatStyle3 = scheduleFormatStyle.a(this.a.WorkingHourBackgroundStyle);
			ScheduleFormatStyle scheduleFormatStyle4 = scheduleFormatStyle3.a(this.a.AlternatingWorkingHourBackgroundStyle);
			for (int i = 0; i < A_2.a().Count; i++)
			{
				JNSBC jnsbc = A_2.a().a(i);
				Rectangle rectangle = jnsbc.a;
				DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(A_1, this.a, OwnerDrawnArea.DayViewRow, jnsbc.a, jnsbc);
				this.a.a(drawScheduleAreaEventArgs);
				if (!drawScheduleAreaEventArgs.Handled)
				{
					if (this.c)
					{
						this.a(A_1, jnsbc, scheduleFormatStyle, scheduleFormatStyle2, scheduleFormatStyle3, scheduleFormatStyle4, A_2);
					}
					A_1.DrawLine(pen, rectangle.Left + 1, rectangle.Bottom - 1, rectangle.Right, rectangle.Bottom - 1);
				}
			}
			A_1.DrawLine(pen, A_2.a.Left, A_2.a.Top, A_2.a.Left, A_2.a.Bottom);
			A_1.DrawLine(pen, A_2.a.Right, A_2.a.Top, A_2.a.Right, A_2.a.Bottom);
			scheduleFormatStyle4.c();
			scheduleFormatStyle3.c();
			scheduleFormatStyle2.c();
			scheduleFormatStyle.c();
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x0003031C File Offset: 0x0002E51C
		// (set) Token: 0x060004B9 RID: 1209 RVA: 0x00030340 File Offset: 0x0002E540
		[Description("The Font object used by this print document when the Schedule is on month view.")]
		[Localizable(true)]
		public Font MonthFont
		{
			get
			{
				if (this.g != null || this.a == null)
				{
					return this.g;
				}
				return this.Schedule.MonthFont;
			}
			set
			{
				this.g = value;
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00030349 File Offset: 0x0002E549
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeMonthFont()
		{
			return this.g != null;
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00030357 File Offset: 0x0002E557
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetMonthFont()
		{
			this.g = null;
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x00030360 File Offset: 0x0002E560
		// (set) Token: 0x060004BD RID: 1213 RVA: 0x00030384 File Offset: 0x0002E584
		[Description("The Font object used by this print document when the Schedule is on week view.")]
		[Localizable(true)]
		public Font WeekFont
		{
			get
			{
				if (this.h != null || this.a == null)
				{
					return this.h;
				}
				return this.Schedule.WeekFont;
			}
			set
			{
				this.h = value;
			}
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x0003038D File Offset: 0x0002E58D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeWeekFont()
		{
			return this.h != null;
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x0003039B File Offset: 0x0002E59B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetWeekFont()
		{
			this.h = null;
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x000303A4 File Offset: 0x0002E5A4
		// (set) Token: 0x060004C1 RID: 1217 RVA: 0x000303C8 File Offset: 0x0002E5C8
		[Description("The Font object used by this print document when the Schedule is on day or work-week view.")]
		[Localizable(true)]
		public Font DayFont
		{
			get
			{
				if (this.i != null || this.a == null)
				{
					return this.i;
				}
				return this.Schedule.DayFont;
			}
			set
			{
				this.i = value;
			}
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x000303D1 File Offset: 0x0002E5D1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeDayFont()
		{
			return this.i != null;
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x000303DF File Offset: 0x0002E5DF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetDayFont()
		{
			this.i = null;
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x000303E8 File Offset: 0x0002E5E8
		private Font a(ScheduleFormatStyle A_1)
		{
			if (this.a.View == ScheduleView.MonthView)
			{
				return A_1.a(this.MonthFont);
			}
			if (this.a.View == ScheduleView.WeekView)
			{
				return A_1.a(this.WeekFont);
			}
			return A_1.a(this.DayFont);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00030437 File Offset: 0x0002E637
		private Font j()
		{
			if (this.a.View == ScheduleView.MonthView)
			{
				return this.MonthFont;
			}
			if (this.a.View == ScheduleView.WeekView)
			{
				return this.WeekFont;
			}
			return this.DayFont;
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x00030469 File Offset: 0x0002E669
		// (set) Token: 0x060004C7 RID: 1223 RVA: 0x00030471 File Offset: 0x0002E671
		[DefaultValue(false)]
		[Description("Indicates whether the weekends should be compressed in one day when printing the MonthView of the Schedule.")]
		[Localizable(true)]
		public bool CompressWeekEnds
		{
			get
			{
				return this.e;
			}
			set
			{
				this.e = value;
			}
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0003047A File Offset: 0x0002E67A
		protected override void OnBeginPrint(PrintEventArgs e)
		{
			base.OnBeginPrint(e);
			if (this.a == null)
			{
				e.Cancel = true;
			}
			this.n = -1;
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x00030499 File Offset: 0x0002E699
		// (set) Token: 0x060004CA RID: 1226 RVA: 0x000304A1 File Offset: 0x0002E6A1
		[Description("Specifies how the Schedule will be printed when the Schedule is on DayView.")]
		[DefaultValue(DayViewPrintMode.PagePerDay)]
		public DayViewPrintMode DayViewPrintMode
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x000304AC File Offset: 0x0002E6AC
		protected override void OnPrintPage(PrintPageEventArgs e)
		{
			base.OnPrintPage(e);
			try
			{
				this.a.Update();
				this.a.g = true;
				this.d = this.e;
				Region region = new Region(e.MarginBounds);
				Region clip = e.Graphics.Clip;
				e.Graphics.Clip = region;
				this.b = e.MarginBounds;
				this.l = e.MarginBounds.Width;
				this.m = e.MarginBounds.Right;
				int a_ = 7;
				this.o = 1;
				if (this.a == LayoutPages.TwoPages && this.a.View != ScheduleView.DayView && this.a.View != ScheduleView.WorkWeek)
				{
					this.b.Width = this.b.Width * 2;
					a_ = 3;
					this.d = true;
					this.o = 2;
				}
				else if (this.d && this.a.View == ScheduleView.MonthView)
				{
					a_ = 6;
				}
				if (this.k == 1)
				{
					this.a = Brushes.White;
					this.b = Brushes.Black;
					if (this.a.View == ScheduleView.WeekView)
					{
						if (this.a)
						{
							this.e(e.Graphics);
						}
						this.b(e.Graphics);
						this.d(e.Graphics);
						this.a(e.Graphics, 1, 1, -1);
					}
					else
					{
						if (this.a.View == ScheduleView.DayView || this.a.View == ScheduleView.WorkWeek)
						{
							this.c = 0;
							if (this.n < 0)
							{
								if (this.a)
								{
									this.a(e.Graphics, this.a.a.a(0).a());
								}
								this.i(e.Graphics);
								this.n = 0;
							}
							else
							{
								if (this.a)
								{
									this.a(e.Graphics, this.a.a.a(this.n).a());
								}
								this.h = 0;
							}
							if (this.DayViewPrintMode == DayViewPrintMode.PagePerDay)
							{
								this.h();
								JNSAY jnsay = this.a.a.a(this.n);
								this.a(e.Graphics, jnsay);
								jnsay = this.a.a(this.n);
								this.a(jnsay);
								DrawScheduleAreaEventArgs drawScheduleAreaEventArgs = new DrawScheduleAreaEventArgs(e.Graphics, this.a, OwnerDrawnArea.ControlBackground, this.b, null);
								this.a.a(drawScheduleAreaEventArgs);
								if (!drawScheduleAreaEventArgs.Handled)
								{
									this.a.a(e.Graphics, this.b, this.a, this.a.BackgroundImage, this.a);
								}
								this.e(e.Graphics, jnsay);
								this.l(e.Graphics);
								this.g(e.Graphics);
								this.a(e.Graphics, this.b.Top + 1, jnsay.a());
								this.c(e.Graphics, jnsay);
								this.a(e.Graphics, 0, 0, jnsay.a.Width);
								goto IL_51E;
							}
							this.m(e.Graphics);
							if (this.a)
							{
								this.g(e.Graphics);
								this.a(e.Graphics, this.b.Top + 1);
							}
							else
							{
								this.g(e.Graphics);
								this.a(e.Graphics, this.b.Top + 1);
							}
							DrawScheduleAreaEventArgs drawScheduleAreaEventArgs2 = new DrawScheduleAreaEventArgs(e.Graphics, this.a, OwnerDrawnArea.ControlBackground, this.b, null);
							this.a.a(drawScheduleAreaEventArgs2);
							if (!drawScheduleAreaEventArgs2.Handled)
							{
								this.a.a(e.Graphics, this.b, this.a, this.a.BackgroundImage, this.a);
							}
							this.l(e.Graphics);
							using (IEnumerator enumerator = this.a.GetEnumerator())
							{
								while (enumerator.MoveNext())
								{
									object obj = enumerator.Current;
									JNSAY jnsay2 = (JNSAY)obj;
									this.h();
									this.a(jnsay2);
									this.e(e.Graphics, jnsay2);
									this.c(e.Graphics, jnsay2);
									this.a(e.Graphics, 0, 0, -1);
								}
								goto IL_51E;
							}
						}
						if (this.a)
						{
							this.f(e.Graphics);
						}
						this.j(e.Graphics);
						this.a(e.Graphics, 1, a_);
						this.a(e.Graphics, 1, a_, -1);
					}
				}
				else if (this.a.View == ScheduleView.WeekView)
				{
					if (this.a)
					{
						this.e(e.Graphics);
					}
					this.d(e.Graphics);
					this.a(e.Graphics, 2, 2, -1);
				}
				else if (this.a.View == ScheduleView.MonthView)
				{
					if (this.a)
					{
						this.f(e.Graphics);
					}
					this.a(e.Graphics, 4, 6);
					this.a(e.Graphics, 4, 6, -1);
				}
				IL_51E:
				if (this.a)
				{
					if (this.LayoutPages == LayoutPages.OnePage || this.a.View == ScheduleView.DayView || this.a.View == ScheduleView.WorkWeek)
					{
						this.a(e.Graphics, e.MarginBounds);
					}
					else if (this.k == 2)
					{
						this.a(e.Graphics, e.MarginBounds);
					}
				}
				region.Dispose();
				region = null;
				e.Graphics.Clip = clip;
				if (this.b)
				{
					if (this.a.View == ScheduleView.DayView || this.a.View == ScheduleView.WorkWeek)
					{
						this.e = (this.n + 1).ToString();
					}
					else
					{
						this.e = this.k.ToString();
					}
				}
				this.a(e.Graphics, e.MarginBounds.Left, e.MarginBounds.Top, e.MarginBounds.Width, e.MarginBounds.Height);
				if (this.a.View != ScheduleView.DayView && this.a.View != ScheduleView.WorkWeek)
				{
					if (this.a == LayoutPages.TwoPages && this.k == 1)
					{
						e.HasMorePages = true;
						this.k++;
					}
					else
					{
						e.HasMorePages = false;
						this.k = 1;
					}
				}
				else if (this.DayViewPrintMode == DayViewPrintMode.PagePerDay && this.a.a.Count - 1 > this.n)
				{
					this.n++;
					e.HasMorePages = true;
				}
				else
				{
					this.n = -1;
				}
				this.a.g = false;
			}
			catch
			{
				e.HasMorePages = false;
				this.a.g = false;
			}
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00030BC8 File Offset: 0x0002EDC8
		private Font k()
		{
			if (this.j == null)
			{
				this.j = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 8f);
			}
			return this.j;
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x00030BF2 File Offset: 0x0002EDF2
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x00030BFA File Offset: 0x0002EDFA
		[DefaultValue(LayoutPages.OnePage)]
		[Description("Indicates the number of pages printed by the document.")]
		public LayoutPages LayoutPages
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00030C04 File Offset: 0x0002EE04
		private void l()
		{
			foreach (object obj in this.a)
			{
				JNSAY jnsay = (JNSAY)obj;
				jnsay.e(false);
			}
			this.a = new ArrayList();
			foreach (object obj2 in this.a.d)
			{
				ScheduleAppointment scheduleAppointment = (ScheduleAppointment)obj2;
				foreach (object obj3 in this.a)
				{
					JNSAY jnsay2 = (JNSAY)obj3;
					DateTime dateTime = scheduleAppointment.EndTime;
					if (dateTime > scheduleAppointment.StartTime && dateTime.TimeOfDay.TotalHours == 0.0)
					{
						dateTime = dateTime.Subtract(new TimeSpan(24, 0, 0));
					}
					if (jnsay2.a() >= scheduleAppointment.d.Date && jnsay2.a() <= dateTime)
					{
						int left = jnsay2.a.Left;
						int a_ = jnsay2.a.Top + this.a + 4;
						JNSAU jnsau = this.a(left, a_, jnsay2, scheduleAppointment, this.j(), false);
						if (jnsau != null)
						{
							jnsau.a = new Rectangle(jnsay2.a.Left + 4, jnsau.d, jnsay2.a.Width - 8, this.a);
							if (jnsay2.a() != scheduleAppointment.StartTime.Date)
							{
								jnsau.c(false);
							}
							if (jnsay2.a() != dateTime.Date)
							{
								jnsau.f(false);
							}
						}
					}
				}
			}
		}

		// Token: 0x0400018C RID: 396
		private IContainer a;

		// Token: 0x0400018D RID: 397
		private MonthViewHeaderNaming a;

		// Token: 0x0400018E RID: 398
		private bool a = true;

		// Token: 0x0400018F RID: 399
		private Schedule a;

		// Token: 0x04000190 RID: 400
		private object a;

		// Token: 0x04000191 RID: 401
		private TimeSpan a = TimeSpan.Zero;

		// Token: 0x04000192 RID: 402
		private Font a;

		// Token: 0x04000193 RID: 403
		private Font b;

		// Token: 0x04000194 RID: 404
		private string a;

		// Token: 0x04000195 RID: 405
		private string b;

		// Token: 0x04000196 RID: 406
		private string c;

		// Token: 0x04000197 RID: 407
		private string d;

		// Token: 0x04000198 RID: 408
		private bool b = true;

		// Token: 0x04000199 RID: 409
		private string e;

		// Token: 0x0400019A RID: 410
		private string f;

		// Token: 0x0400019B RID: 411
		private Font c = new Font(global::a.a("ᒽᓊᓑᓘᓖᓊ"), 24f);

		// Token: 0x0400019C RID: 412
		private string[] a = new string[7];

		// Token: 0x0400019D RID: 413
		private Font d;

		// Token: 0x0400019E RID: 414
		private Font e;

		// Token: 0x0400019F RID: 415
		private JNSAI a;

		// Token: 0x040001A0 RID: 416
		private int a;

		// Token: 0x040001A1 RID: 417
		private JNSAR a;

		// Token: 0x040001A2 RID: 418
		private JNSAP a;

		// Token: 0x040001A3 RID: 419
		private Rectangle a = Rectangle.Empty;

		// Token: 0x040001A4 RID: 420
		private bool c = true;

		// Token: 0x040001A5 RID: 421
		private Interval a;

		// Token: 0x040001A6 RID: 422
		private int b;

		// Token: 0x040001A7 RID: 423
		private Font f;

		// Token: 0x040001A8 RID: 424
		private int c;

		// Token: 0x040001A9 RID: 425
		private int d;

		// Token: 0x040001AA RID: 426
		private ScheduleDayOfWeek a = ScheduleDayOfWeek.Sunday;

		// Token: 0x040001AB RID: 427
		private ArrayList a;

		// Token: 0x040001AC RID: 428
		private int e;

		// Token: 0x040001AD RID: 429
		private int f;

		// Token: 0x040001AE RID: 430
		private int g;

		// Token: 0x040001AF RID: 431
		private int h;

		// Token: 0x040001B0 RID: 432
		private Pen a;

		// Token: 0x040001B1 RID: 433
		private ScheduleAppointment[] a;

		// Token: 0x040001B2 RID: 434
		internal ArrayList b;

		// Token: 0x040001B3 RID: 435
		private int i;

		// Token: 0x040001B4 RID: 436
		private int j;

		// Token: 0x040001B5 RID: 437
		private Brush a;

		// Token: 0x040001B6 RID: 438
		private Brush b;

		// Token: 0x040001B7 RID: 439
		private ArrayList c;

		// Token: 0x040001B8 RID: 440
		private Font g;

		// Token: 0x040001B9 RID: 441
		private Font h;

		// Token: 0x040001BA RID: 442
		private Font i;

		// Token: 0x040001BB RID: 443
		private Rectangle b;

		// Token: 0x040001BC RID: 444
		private int k = 1;

		// Token: 0x040001BD RID: 445
		private int l;

		// Token: 0x040001BE RID: 446
		private int m;

		// Token: 0x040001BF RID: 447
		private bool d;

		// Token: 0x040001C0 RID: 448
		private bool e;

		// Token: 0x040001C1 RID: 449
		private int n = -1;

		// Token: 0x040001C2 RID: 450
		private int o = 1;

		// Token: 0x040001C3 RID: 451
		private DayViewPrintMode a;

		// Token: 0x040001C4 RID: 452
		private Font j;

		// Token: 0x040001C5 RID: 453
		private LayoutPages a;
	}
}
