using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using Janus.Data;
using Janus.Windows.TimeLine.Data;
using Janus.Windows.TimeLine.Internal;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000002 RID: 2
	public class TimeLinePrintDocument : PrintDocument
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x00002207 File Offset: 0x00000407
		// (set) Token: 0x06000003 RID: 3 RVA: 0x00002235 File Offset: 0x00000435
		[Localizable(true)]
		[Description("Indicates the first date to print.")]
		public DateTime StartDate
		{
			get
			{
				if (this.c == DateTime.MinValue && this.a != null)
				{
					return this.a.FirstDate;
				}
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

		// Token: 0x06000004 RID: 4 RVA: 0x0000224C File Offset: 0x0000044C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeStartDate()
		{
			return this.c != DateTime.MinValue;
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000225E File Offset: 0x0000045E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetStartDate()
		{
			this.c = DateTime.MinValue;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000006 RID: 6 RVA: 0x0000226B File Offset: 0x0000046B
		[Browsable(false)]
		public int TotalPages
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002273 File Offset: 0x00000473
		[Browsable(false)]
		public int Page
		{
			get
			{
				return this.f;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000008 RID: 8 RVA: 0x0000227B File Offset: 0x0000047B
		// (set) Token: 0x06000009 RID: 9 RVA: 0x00002283 File Offset: 0x00000483
		[Description("The text displayed in the footer section on the center of the page.")]
		[DefaultValue("")]
		public string PageFooterCenter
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

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000A RID: 10 RVA: 0x0000228C File Offset: 0x0000048C
		// (set) Token: 0x0600000B RID: 11 RVA: 0x00002294 File Offset: 0x00000494
		[Description("The text displayed in the footer section on the left of the page.")]
		[DefaultValue("")]
		public string PageFooterLeft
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

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000C RID: 12 RVA: 0x0000229D File Offset: 0x0000049D
		// (set) Token: 0x0600000D RID: 13 RVA: 0x000022A5 File Offset: 0x000004A5
		[Description("The text displayed in the footer section on the right of the page.")]
		[DefaultValue("")]
		public string PageFooterRight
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

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000E RID: 14 RVA: 0x000022AE File Offset: 0x000004AE
		// (set) Token: 0x0600000F RID: 15 RVA: 0x000022B6 File Offset: 0x000004B6
		[Description("The text displayed in the header section on the center of the page.")]
		[DefaultValue("")]
		public string PageHeaderCenter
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

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000022BF File Offset: 0x000004BF
		// (set) Token: 0x06000011 RID: 17 RVA: 0x000022C7 File Offset: 0x000004C7
		[DefaultValue("")]
		[Description("The text displayed in the header section on the left of the page.")]
		public string PageHeaderLeft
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

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000022D0 File Offset: 0x000004D0
		// (set) Token: 0x06000013 RID: 19 RVA: 0x000022D8 File Offset: 0x000004D8
		[Description("The text displayed in the header section on the right of the page.")]
		[DefaultValue("")]
		public string PageHeaderRight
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

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000022E1 File Offset: 0x000004E1
		[Description("The format settings used to draw page headers.")]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineFormatStyle PageHeaderFormatStyle
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000022E9 File Offset: 0x000004E9
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("Format settings used to draw page footers.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineFormatStyle PageFooterFormatStyle
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000022F1 File Offset: 0x000004F1
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002307 File Offset: 0x00000507
		[Localizable(true)]
		[Description("The Font object to apply to the text displayed on the header section.")]
		public Font PageHeaderFont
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

		// Token: 0x06000018 RID: 24 RVA: 0x00002310 File Offset: 0x00000510
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializePageHeaderFont()
		{
			return this.a != null;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x0000231E File Offset: 0x0000051E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetPageHeaderFont()
		{
			this.a = null;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002327 File Offset: 0x00000527
		// (set) Token: 0x0600001B RID: 27 RVA: 0x0000233D File Offset: 0x0000053D
		[Localizable(true)]
		[Description("The Font object to apply to the text displayed on the footer section.")]
		public Font PageFooterFont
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

		// Token: 0x0600001C RID: 28 RVA: 0x00002346 File Offset: 0x00000546
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializePageFooterFont()
		{
			return this.b != null;
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002354 File Offset: 0x00000554
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetPageFooterFont()
		{
			this.b = null;
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001E RID: 30 RVA: 0x0000235D File Offset: 0x0000055D
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000238B File Offset: 0x0000058B
		[Description("Gets or sets a value indicating the last date to print.")]
		public DateTime EndDate
		{
			get
			{
				if (this.d == DateTime.MinValue && this.a != null)
				{
					return this.a.LastDate;
				}
				return this.d;
			}
			set
			{
				this.d = value;
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002394 File Offset: 0x00000594
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeEndDate()
		{
			return this.d != DateTime.MinValue;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x000023A6 File Offset: 0x000005A6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetEndTime()
		{
			this.d = DateTime.MinValue;
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000023B3 File Offset: 0x000005B3
		// (set) Token: 0x06000023 RID: 35 RVA: 0x000023BB File Offset: 0x000005BB
		[DefaultValue(true)]
		[Description("Determines whether collapsed rows should be printed.")]
		public bool PrintCollapsedRows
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

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000023C4 File Offset: 0x000005C4
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000023CC File Offset: 0x000005CC
		[DefaultValue(true)]
		[Description("Indicates whether background and foreground colors should be printed.")]
		public bool GrayShading
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
				}
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000023DE File Offset: 0x000005DE
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000023E6 File Offset: 0x000005E6
		[Description("Specifies whether the expand box of the groups should be printed")]
		[DefaultValue(true)]
		public bool PrintExpandBox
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

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000023EF File Offset: 0x000005EF
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000023F7 File Offset: 0x000005F7
		[Description("The TimeLine control to print.")]
		[DefaultValue(null)]
		public TimeLine TimeLine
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

		// Token: 0x0600002A RID: 42 RVA: 0x00002400 File Offset: 0x00000600
		private Rectangle a()
		{
			QueryPageSettingsEventArgs queryPageSettingsEventArgs = new QueryPageSettingsEventArgs(base.DefaultPageSettings);
			this.OnQueryPageSettings(queryPageSettingsEventArgs);
			Rectangle bounds = queryPageSettingsEventArgs.PageSettings.Bounds;
			Margins margins = queryPageSettingsEventArgs.PageSettings.Margins;
			Rectangle result = new Rectangle(bounds.Left + margins.Left, bounds.Top + margins.Top, bounds.Width, bounds.Height);
			result.Width -= margins.Left + margins.Right;
			result.Height -= margins.Top + margins.Bottom;
			return result;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000024A0 File Offset: 0x000006A0
		private string a(string A_1)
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
			text = text.Replace(global::a.a("ᓄᒹᓊᓐᓎᒉᒌᓆ"), this.f.ToString());
			text = text.Replace(global::a.a("ᓄᒽᓘᓝᓊᓕᒉᒹᓊᓐᓎᓜᓆ"), this.a.ToString());
			text = text.Replace(global::a.a("ᓄᒭᓊᓝᓎᒉᒹᓛᓒᓗᓝᓎᓍᓆ"), DateTime.Today.ToShortDateString());
			return text.Replace(global::a.a("ᓄᒾᓜᓎᓛᒉᒷᓊᓖᓎᓆ"), SystemInformation.UserName);
		}

		// Token: 0x0600002C RID: 44 RVA: 0x00002574 File Offset: 0x00000774
		private void a(DateTime A_1, float A_2)
		{
			if (this.a.BottomTier.Interval == TimeLineInterval.Year)
			{
				int value = (int)(A_2 * (float)this.a.BottomTier.Count);
				this.b = A_1.AddYears(value);
				return;
			}
			if (this.a.BottomTier.Interval == TimeLineInterval.Month)
			{
				int months = (int)(A_2 * (float)this.a.BottomTier.Count);
				this.b = A_1.AddMonths(months);
				return;
			}
			this.b = A_1.AddSeconds((double)((float)this.a.j * A_2));
		}

		// Token: 0x0600002D RID: 45 RVA: 0x0000260C File Offset: 0x0000080C
		private int b()
		{
			this.d = this.a.IntervalWidth;
			long ticks = this.EndDate.Subtract(this.StartDate).Ticks;
			int num = this.b.Width;
			if (!this.c.Equals(DateTime.MinValue))
			{
				num = this.b.Width;
				if (this.a.Groups.Count > 0)
				{
					num -= this.a.GroupIndent * (this.a.Groups.Count - 1);
					if (this.a.ShowLastGroupAsRowHeader)
					{
						num -= this.a.RowHeaderWidth;
					}
				}
			}
			this.b = (float)(num / this.d);
			this.a(this.StartDate, this.b);
			int num2;
			int num3;
			if (this.a.BottomTier.Interval == TimeLineInterval.Year)
			{
				num2 = this.EndDate.Year - this.StartDate.Year;
				num3 = (int)((float)num2 / this.b);
				if ((float)num2 % this.b != 0f || num3 == 0)
				{
					num3++;
				}
			}
			else if (this.a.BottomTier.Interval == TimeLineInterval.Month)
			{
				int num4 = this.EndDate.Year - this.StartDate.Year;
				num2 = num4 * 12 + (this.EndDate.Month - this.StartDate.Month);
				num3 = (int)((float)num2 / this.b);
				if ((float)num2 % this.b != 0f || num3 == 0)
				{
					num3++;
				}
			}
			else
			{
				long ticks2 = this.b.Subtract(this.StartDate).Ticks;
				num2 = (int)(ticks / ((long)this.a.j * 10000000L));
				if (num2 == 0 || ticks % ((long)this.a.j * 10000000L) != 0L)
				{
					num2++;
				}
				num3 = (int)(ticks / ticks2);
				if (ticks % ticks2 != 0L || num3 == 0)
				{
					num3++;
				}
			}
			this.d = num3 * num / num2;
			if (this.a.BottomTier.Interval == TimeLineInterval.Year || this.a.BottomTier.Interval == TimeLineInterval.Month)
			{
				this.b = (float)(num / this.d);
				while (this.b * (float)num3 < (float)num2)
				{
					num3++;
					this.d = num3 * num / num2;
				}
			}
			else
			{
				this.b = (float)num / (float)this.d;
			}
			this.a(this.StartDate, this.b);
			if (this.b > this.EndDate)
			{
				this.b = this.EndDate;
			}
			return num3;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000028CC File Offset: 0x00000ACC
		private void a(DateTime A_1)
		{
			this.a = A_1;
			if (!this.c.Equals(DateTime.MinValue))
			{
				int num = 0;
				if (this.a.Groups.Count > 0)
				{
					num = (int)((float)(this.a.GroupIndent * (this.a.Groups.Count - 1)) / (float)this.d * (float)this.a.j) + 1;
					if (this.a.ShowLastGroupAsRowHeader)
					{
						num += (int)((float)this.a.RowHeaderWidth / (float)this.d * (float)this.a.j) + 1;
					}
				}
				this.a = this.a.AddSeconds((double)(-(double)num));
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000298C File Offset: 0x00000B8C
		private void a(Graphics A_1)
		{
			try
			{
				this.a = 0;
				this.b = this.a();
				this.a = 0;
				this.a = this.b;
				this.b = this.a.RowHeight;
				this.c = this.a.F();
				int num = this.b();
				this.a(this.StartDate);
				this.b(A_1);
				this.c(A_1);
				this.a = 1;
				int height = this.b.Height;
				this.a.g();
				int num2 = this.g / (this.b.Height - this.a.g() + 1);
				if (this.g % (this.b.Height - this.a.g() + 1) != 0)
				{
					num2++;
				}
				if (num2 == 0)
				{
					num2++;
				}
				this.a = num2 * num;
				base.PrinterSettings.MinimumPage = 1;
				base.PrinterSettings.MaximumPage = this.a;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.ToString());
			}
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002AB8 File Offset: 0x00000CB8
		internal void b(Graphics A_1)
		{
			this.a = new JNSP();
			if (this.a.ai().RootRow != null)
			{
				JNSAG a_ = new JNSAG(RowType.SourceRow, this.a.ai().RootRow, null);
				this.a(A_1, this.a.ai().RootRow.Rows, a_);
				this.c();
			}
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002B20 File Offset: 0x00000D20
		private void c()
		{
			this.a = new ArrayList();
			this.b = new ArrayList();
			if (this.a.Count == 0)
			{
				return;
			}
			bool flag = true;
			int num = 0;
			this.g = 0;
			foreach (object obj in this.a)
			{
				JNSAG jnsag = (JNSAG)obj;
				if (jnsag.a() == RowType.Group)
				{
					if (!flag && !this.PrintCollapsedRows && jnsag.a().Group.Index > num)
					{
						continue;
					}
					jnsag.b(this.a.Count);
					if (jnsag.a().Group.Index != this.TimeLine.Groups.Count - 1 || !this.TimeLine.ShowLastGroupAsRowHeader)
					{
						this.a.Add(jnsag);
						flag = jnsag.a().Expanded;
						this.g += this.c - 1;
					}
					else
					{
						flag = true;
					}
					num = jnsag.a().Group.Index;
					if (jnsag.a().Rows.Group != null || (!flag && !this.a))
					{
						continue;
					}
					using (IEnumerator enumerator2 = ((IEnumerable)jnsag.a().Rows).GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							object obj2 = enumerator2.Current;
							JanusRow janusRow = (JanusRow)obj2;
							JanusDataRow janusDataRow = janusRow as JanusDataRow;
							if (janusDataRow != null && janusDataRow.Visible && janusDataRow.DataHolder != null)
							{
								JNSG jnsg = janusDataRow.DataHolder.Tag as JNSG;
								if (jnsg != null)
								{
									TimeLineItem timeLineItem = JNSL.a(janusRow);
									timeLineItem = timeLineItem.a();
									timeLineItem.b(this.a.Count);
									this.b.Add(timeLineItem);
								}
							}
						}
						continue;
					}
				}
				if ((flag || this.PrintCollapsedRows) && jnsag.a() == RowType.Record)
				{
					jnsag.b(this.a.Count);
					this.a.Add(jnsag);
					this.g += this.b - 1;
				}
			}
			if (this.TimeLine.Groups.Count == 0)
			{
				foreach (object obj3 in ((IEnumerable)this.a.ai().RootRow.Rows))
				{
					JanusRow janusRow2 = (JanusRow)obj3;
					if (janusRow2.Visible)
					{
						TimeLineItem timeLineItem2 = JNSL.a(janusRow2);
						timeLineItem2 = timeLineItem2.a();
						timeLineItem2.b(0);
						this.b.Add(timeLineItem2);
					}
				}
			}
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002E3C File Offset: 0x0000103C
		private void a(Graphics A_1, JanusRowCollection A_2, JNSAG A_3)
		{
			if (A_2.Group != null)
			{
				foreach (object obj in ((IEnumerable)A_2))
				{
					JanusRow janusRow = (JanusRow)obj;
					if (janusRow.Visible)
					{
						JNSAG jnsag = new JNSAG(RowType.Group, janusRow, A_3);
						jnsag.c(A_2.Group.Index);
						this.a.a(jnsag);
						this.a(A_1, janusRow.Rows, jnsag);
					}
				}
				return;
			}
			if (A_3.a().Group != null)
			{
				this.a(A_2, A_1, A_3, A_3.a().Group.Index);
				return;
			}
			this.a(A_2, A_1, A_3, 0);
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002F00 File Offset: 0x00001100
		private bool a(double A_1, double A_2)
		{
			return (A_1 >= this.a && A_1 <= this.b) || (A_2 > this.a && A_1 < this.b);
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002F2C File Offset: 0x0000112C
		private void c(Graphics A_1)
		{
			this.a = this.a.a(this.a.MinDate, this.a);
			int num = this.b.Width / this.d;
			this.a = (float)this.b.Left;
			DateTime dateTime = this.a.a(this.a, this.TimeLine.BottomTier.Interval, this.TimeLine.BottomTier.Count);
			int j = this.a.j;
			switch (this.TimeLine.BottomTier.Interval)
			{
			case TimeLineInterval.Year:
				DateTimeFormatInfo.CurrentInfo.Calendar.GetDaysInMonth(this.a.Year, this.a.Month);
				if (dateTime.Year != this.a.Year)
				{
					this.a -= (float)(this.a.Year - this.a.Year) * (float)this.d / (float)this.TimeLine.BottomTier.Count;
				}
				if (DateTime.IsLeapYear(this.a.Year))
				{
					this.a -= (float)(this.a.DayOfYear - 1) * ((float)this.d / 366f);
				}
				else
				{
					this.a -= (float)this.a.DayOfYear * ((float)this.d / 365f);
				}
				break;
			case TimeLineInterval.Month:
			{
				int num2 = DateTime.DaysInMonth(this.a.Year, this.a.Month);
				if (dateTime.Month != this.a.Month || dateTime.Year != this.a.Year)
				{
					this.a -= (float)((this.a.Year - dateTime.Year) * 12) * (float)this.d / (float)this.TimeLine.BottomTier.Interval;
					this.a -= (float)(this.a.Month - dateTime.Month) * (float)this.d / (float)this.TimeLine.BottomTier.Count;
				}
				this.a -= (float)(this.a.Day - 1) * ((float)this.d / (float)num2) / (float)this.TimeLine.BottomTier.Count;
				break;
			}
			case TimeLineInterval.Week:
				this.a -= (float)this.a.Subtract(dateTime).TotalSeconds / (float)j * (float)this.d;
				break;
			case TimeLineInterval.Day:
				if (dateTime != this.a)
				{
					this.a -= (float)this.a.Subtract(dateTime).TotalSeconds / (float)j * (float)this.d;
				}
				else
				{
					this.a -= (float)this.a.TimeOfDay.TotalSeconds / (float)j * (float)this.d;
				}
				break;
			case TimeLineInterval.Hour:
				if (dateTime != this.a)
				{
					this.a -= (float)this.a.Subtract(dateTime).TotalSeconds / (float)j * (float)this.d;
				}
				else
				{
					this.a -= (float)(this.a.TimeOfDay.Minutes * 60 + this.a.TimeOfDay.Seconds) / (float)j * (float)this.d;
				}
				break;
			case TimeLineInterval.Minute:
				if (dateTime != this.a)
				{
					this.a -= (float)this.a.Subtract(dateTime).TotalSeconds / (float)j * (float)this.d;
				}
				else
				{
					this.a -= (float)this.a.TimeOfDay.Seconds / (float)j * (float)this.d;
				}
				break;
			case TimeLineInterval.Second:
				if (dateTime != this.a)
				{
					this.a -= (float)this.a.Subtract(dateTime).TotalSeconds / (float)j * (float)this.d;
				}
				break;
			}
			this.b = this.a.a(this.a.MinDate, this.b);
			this.d();
		}

		// Token: 0x06000035 RID: 53 RVA: 0x000033E0 File Offset: 0x000015E0
		private void d()
		{
			if (this.b == null)
			{
				return;
			}
			this.c = new ArrayList();
			this.a.g();
			int top = this.b.Top;
			foreach (object obj in this.b)
			{
				TimeLineItem timeLineItem = (TimeLineItem)obj;
				if (this.a(timeLineItem.b, timeLineItem.a))
				{
					this.c.Add(timeLineItem);
				}
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00003480 File Offset: 0x00001680
		private void a(int A_1)
		{
			int num = this.e + A_1;
			int num2 = this.a.g() + this.b.Top + 1;
			for (int i = this.e; i < this.a.Count; i++)
			{
				JNSAG jnsag = (JNSAG)this.a[i];
				if (jnsag.a() == RowType.Group)
				{
					int num3 = this.b.Left + this.a.GroupIndent * jnsag.c();
					jnsag.a(new Rectangle(num3, num2, this.b.Right - num3, this.c));
					num2 += this.c - 1;
				}
				else
				{
					int num4 = this.b.Left + this.a.GroupIndent * jnsag.c();
					jnsag.a(new Rectangle(num4, num2, this.b.Right - num4, this.b));
					if (jnsag.a() != null && !jnsag.b().IsEmpty)
					{
						jnsag.b(new Rectangle(jnsag.b().Left, num2, jnsag.b().Width, jnsag.b().Height));
					}
					num2 += this.b - 1;
				}
			}
			num2 = this.a.g() + this.b.Top + 1;
			for (int j = this.e - 1; j >= 0; j--)
			{
				JNSAG jnsag2 = (JNSAG)this.a[j];
				if (jnsag2.a() == RowType.Group)
				{
					int num5 = this.b.Left + this.a.GroupIndent * jnsag2.c();
					num2 -= this.c - 1;
					jnsag2.a(new Rectangle(num5, num2, this.b.Right - num5, this.c));
				}
				else
				{
					int num6 = this.b.Left + this.a.GroupIndent * jnsag2.c();
					num2 -= this.b - 1;
					jnsag2.a(new Rectangle(num6, num2, this.b.Right - num6, this.b));
					if (jnsag2.a() != null && !jnsag2.b().IsEmpty)
					{
						jnsag2.b(new Rectangle(jnsag2.b().Left, num2, jnsag2.b().Width, jnsag2.b().Height));
					}
				}
			}
			foreach (object obj in this.b)
			{
				TimeLineItem timeLineItem = (TimeLineItem)obj;
				if (timeLineItem.d() + timeLineItem.c() >= this.e && timeLineItem.d() + timeLineItem.c() <= num)
				{
					float x = (float)this.b.Left + (float)((timeLineItem.b - this.a) * (double)this.d);
					JNSAG jnsag3 = (JNSAG)this.a[timeLineItem.c()];
					int num7 = jnsag3.a().Y + 1;
					num7 += timeLineItem.d() * (this.b - 1);
					timeLineItem.a = new RectangleF(x, (float)num7, (float)((timeLineItem.a - timeLineItem.b) * (double)this.d), (float)(this.b - 2));
					timeLineItem.g = timeLineItem.f * (double)this.d;
					timeLineItem.d = timeLineItem.e * (double)this.d;
					timeLineItem.a((double)((float)this.b.Left + (float)((timeLineItem.c - this.a) * (double)this.d)));
					timeLineItem.b((double)((float)this.b.Left + (float)((timeLineItem.h - this.a) * (double)this.d)));
					this.c.Add(timeLineItem);
				}
				else
				{
					timeLineItem.a = Rectangle.Empty;
					timeLineItem.b = Rectangle.Empty;
					timeLineItem.a = Rectangle.Empty;
				}
			}
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00003914 File Offset: 0x00001B14
		private void a(JanusRowCollection A_1, Graphics A_2, JNSAG A_3, int A_4)
		{
			int num = 0;
			JNSB jnsb = new JNSB();
			float num2 = (float)this.d;
			JNSE jnse = new JNSE(false);
			jnse.b(StringAlignment.Center);
			string a_ = global::a.a("");
			TimeLineFormatStyle timeLineFormatStyle = new TimeLineFormatStyle(this.a.ItemsFormatStyle);
			bool flag = this.a.ShowLastGroupAsRowHeader && this.a.Groups.Count > 0 && !A_3.c() && !this.PrintCollapsedRows;
			if (!flag && this.TimeLine.ItemLayoutMode == ItemLayoutMode.AllItemsOnOneRow)
			{
				flag = true;
			}
			bool flag2 = this.a.ShowLastGroupAsRowHeader && this.a.Groups.Count > 0;
			int count = this.a.Count;
			foreach (object obj in ((IEnumerable)A_1))
			{
				JanusRow janusRow = (JanusRow)obj;
				if (janusRow.Visible)
				{
					TimeLineItem timeLineItem = JNSL.a(janusRow);
					timeLineItem.a(A_4);
					object obj2 = timeLineItem.StartTime;
					DateTime endTime = timeLineItem.EndTime;
					DateTime dateTime = timeLineItem.EstimatedStartTime;
					DateTime estimatedEndTime = timeLineItem.EstimatedEndTime;
					if (obj2 != DBNull.Value)
					{
						DateTime dateTime2 = DateTime.MinValue;
						try
						{
							dateTime2 = (DateTime)obj2;
						}
						catch
						{
						}
						double num3 = this.a.a(this.a.MinDate, dateTime2);
						double num4;
						if (dateTime != DateTime.MinValue)
						{
							num4 = this.a.a(this.a.MinDate, dateTime);
						}
						else
						{
							num4 = num3;
							dateTime = dateTime2;
						}
						if (this.a.ShowLabel)
						{
							a_ = this.a.g(timeLineItem);
						}
						bool flag3 = true;
						if (flag || this.a.ItemLayoutMode == ItemLayoutMode.NewRowOnOverlap)
						{
							foreach (object obj3 in jnsb)
							{
								JNSI jnsi = (JNSI)obj3;
								if (flag || (jnsi.a() <= num3 && jnsi.a() <= num4))
								{
									flag3 = false;
									double num5 = this.a.a(dateTime2, endTime);
									double num6;
									if (estimatedEndTime != DateTime.MinValue)
									{
										num6 = this.a.a(dateTime, estimatedEndTime);
									}
									else
									{
										num6 = 0.0;
									}
									jnsi.a(num3 + (double)(this.a.a(A_2, a_, timeLineItem, jnse, timeLineFormatStyle) / num2));
									timeLineItem.f = num5;
									timeLineItem.e = num6;
									if (num5 + num3 > jnsi.a())
									{
										jnsi.a(num5 + num3);
									}
									if (num6 + num4 > jnsi.a())
									{
										jnsi.a(num4 + num6);
									}
									timeLineItem.h = num3;
									timeLineItem.b = num3;
									timeLineItem.c(jnsi.a());
									if (timeLineItem.h <= timeLineItem.c)
									{
										timeLineItem.b = timeLineItem.h;
									}
									else
									{
										timeLineItem.b = timeLineItem.c;
									}
									timeLineItem.a = jnsi.a();
									break;
								}
							}
						}
						if (flag3)
						{
							num++;
							JNSAG jnsag = new JNSAG(RowType.Record, A_4, A_3);
							if (flag2 && A_3 != null)
							{
								TimeLineGroupRow a_2 = this.a.c(A_3.a());
								jnsag.a(a_2);
							}
							JNSI jnsi2 = jnsb.a();
							double num5 = this.a.a(dateTime2, endTime);
							double num6;
							if (estimatedEndTime != DateTime.MinValue)
							{
								num6 = this.a.a(dateTime, estimatedEndTime);
							}
							else
							{
								num6 = 0.0;
							}
							jnsi2.a(num3 + (double)(this.a.a(A_2, a_, timeLineItem, jnse, timeLineFormatStyle) / num2));
							if (num5 < 0.0)
							{
								num5 = 0.0;
							}
							timeLineItem.f = num5;
							timeLineItem.e = num6;
							if (num5 + num3 > jnsi2.a())
							{
								jnsi2.a(num5 + num3);
							}
							if (num6 + num4 > jnsi2.a())
							{
								jnsi2.a(num4 + num6);
							}
							timeLineItem.h = num3;
							timeLineItem.c = num4;
							timeLineItem.c(jnsi2.a());
							if (timeLineItem.h <= timeLineItem.c)
							{
								timeLineItem.b = timeLineItem.h;
							}
							else
							{
								timeLineItem.b = timeLineItem.c;
							}
							timeLineItem.a = jnsi2.a();
							timeLineItem.c(jnsi2.a());
							this.a.a(jnsag);
						}
					}
				}
			}
			if (flag2)
			{
				JNSAG jnsag2 = this.a.a(count);
				int rowHeaderWidth = this.a.RowHeaderWidth;
				int x = this.b.Left + this.a.GroupIndent * A_4 - 1;
				Rectangle a_3 = new Rectangle(x, 0, rowHeaderWidth, this.b * (this.a.Count - count) - (this.a.Count - (count + 1)));
				jnsag2.b(a_3);
				for (int i = count + 1; i < this.a.Count; i++)
				{
					JNSAG jnsag3 = this.a.a(i);
					jnsag3.b(Rectangle.Empty);
				}
			}
			A_3.a(num);
			timeLineFormatStyle.c();
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00003EE8 File Offset: 0x000020E8
		private bool b(int A_1)
		{
			return base.PrinterSettings.PrintRange != PrintRange.SomePages || (A_1 >= base.PrinterSettings.FromPage && A_1 <= base.PrinterSettings.ToPage);
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003F1C File Offset: 0x0000211C
		private int a(ref int A_1)
		{
			int num = this.a.g() + 1;
			for (int i = this.e; i < this.a.Count; i++)
			{
				JNSAG jnsag = (JNSAG)this.a[i];
				if (jnsag.a() == RowType.Group)
				{
					if (num + this.c > this.b.Height)
					{
						return num;
					}
					num += this.c - 1;
				}
				else
				{
					if (num + this.b > this.b.Height)
					{
						return num;
					}
					num += this.b - 1;
				}
				A_1++;
			}
			return num;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003FBC File Offset: 0x000021BC
		public void PrepareDocument()
		{
			if (this.a == null)
			{
				return;
			}
			Graphics graphics = base.PrinterSettings.CreateMeasurementGraphics();
			PrintEventArgs printEventArgs = new PrintEventArgs();
			base.OnBeginPrint(printEventArgs);
			if (printEventArgs.Cancel)
			{
				return;
			}
			this.a(graphics);
			base.PrinterSettings.FromPage = 1;
			base.PrinterSettings.ToPage = this.a;
			graphics.Dispose();
			base.OnEndPrint(printEventArgs);
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00004028 File Offset: 0x00002228
		protected override void OnPrintPage(PrintPageEventArgs e)
		{
			if (this.f == 0)
			{
				this.a(e.Graphics);
				this.e = 0;
			}
			int num = 0;
			int height = this.a(ref num);
			if (this.e + num > this.a.Count)
			{
				num = this.a.Count - this.e;
			}
			this.a(num);
			this.f++;
			if (this.b(this.f))
			{
				base.OnPrintPage(e);
			}
			Region clip = e.Graphics.Clip;
			Rectangle rectangle = this.b;
			if (this.a.BottomTier.Interval == TimeLineInterval.Year)
			{
				int num2 = this.b.Year - this.a.Year;
				rectangle.Width = num2 * this.d;
			}
			else if (this.a.BottomTier.Interval == TimeLineInterval.Month)
			{
				int num3 = this.b.Year - this.a.Year;
				int num4 = num3 * 12 + (this.b.Month - this.a.Month);
				rectangle.Width = num4 * this.d;
			}
			else
			{
				long ticks = this.b.Subtract(this.a).Ticks;
				float num5 = (float)ticks / (float)((long)this.a.j * 10000000L);
				rectangle.Width = (int)(num5 * (float)this.d);
			}
			rectangle.Height = height;
			if (this.b(this.f))
			{
				Region region = new Region(rectangle);
				e.Graphics.Clip = region;
				StringFormat stringFormat = new StringFormat();
				stringFormat.FormatFlags |= StringFormatFlags.NoWrap;
				stringFormat.FormatFlags |= StringFormatFlags.FitBlackBox;
				stringFormat.LineAlignment = StringAlignment.Center;
				stringFormat.Trimming = StringTrimming.EllipsisCharacter;
				if (this.a.Q() && this.a.a == null)
				{
					this.a.a = new JNSY(this.a.VisualStyle, this.a.Office2007ColorScheme, this.a.Office2007CustomColor);
				}
				if (this.b)
				{
					DrawTimeLineAreaEventArgs drawTimeLineAreaEventArgs = new DrawTimeLineAreaEventArgs(e.Graphics, this.TimeLine, OwnerDrawnArea.ControlBackground, this.b, null, null, DateTime.MinValue);
					this.a.a(drawTimeLineAreaEventArgs);
					if (!drawTimeLineAreaEventArgs.Handled)
					{
						this.a.a(e.Graphics, rectangle, this.a.BackgroundImage, rectangle);
					}
					if (this.a.BottomTier.Interval != TimeLineInterval.Year && this.a.BottomTier.Interval != TimeLineInterval.Month && this.a.BottomTier.Interval != TimeLineInterval.Week)
					{
						this.a.a(e.Graphics, this.b, this.a, this.d, (int)this.a);
					}
				}
				this.a(e.Graphics, this.b);
				this.a(e.Graphics, this.b, this.e + num, rectangle, stringFormat);
				this.b(e.Graphics, rectangle);
				region.Dispose();
				int num6 = this.a.f(this.b.Left);
				new Rectangle(num6, this.a.g() + rectangle.Top + 1, rectangle.Width - num6, rectangle.Height - this.a.g());
				region = new Region(new Rectangle(num6, this.a.g() + rectangle.Top + 1, rectangle.Right - num6, rectangle.Height - this.a.g()));
				e.Graphics.Clip = region;
				this.a(e.Graphics, stringFormat, this.b);
				region.Dispose();
				e.Graphics.Clip = clip;
				if (!this.b)
				{
					JNSAP.a(e.Graphics, Pens.Black, rectangle);
				}
				else
				{
					this.a.a(e.Graphics, rectangle, null, BorderStyle.Flat);
				}
				this.a(e.Graphics, e.MarginBounds, stringFormat);
				stringFormat.Dispose();
			}
			if (this.e < this.a.Count)
			{
				e.HasMorePages = true;
			}
			else
			{
				this.e = 0;
				if (this.b < this.EndDate)
				{
					this.a(this.b);
					this.a(this.b, this.b);
					if (this.b > this.EndDate)
					{
						this.b = this.EndDate;
					}
					this.c(e.Graphics);
					e.HasMorePages = true;
				}
				else
				{
					this.a.U();
					this.a.P();
				}
			}
			if (base.PrinterSettings.PrintRange == PrintRange.SomePages && this.f == base.PrinterSettings.ToPage)
			{
				e.HasMorePages = false;
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00004540 File Offset: 0x00002740
		private void a(Graphics A_1, StringFormat A_2, Rectangle A_3)
		{
			A_2.LineAlignment = StringAlignment.Far;
			TimeLineFormatStyle timeLineFormatStyle = new TimeLineFormatStyle(this.a.ItemsFormatStyle, this.a.D(), this.a.B(), this.a.C());
			TimeLineFormatStyle timeLineFormatStyle2 = new TimeLineFormatStyle(this.a.ItemsBarFormatStyle, this.a.D(), this.a.B(), this.a.C());
			TimeLineFormatStyle timeLineFormatStyle3 = new TimeLineFormatStyle(this.a.ItemsEstimatedBarFormatStyle, this.a.D(), this.a.B(), this.a.C());
			int a_ = this.a.f(this.b.Left);
			TimeLineFormatStyle timeLineFormatStyle4 = new TimeLineFormatStyle();
			timeLineFormatStyle4.ForeColor = Color.Black;
			timeLineFormatStyle4.BackColor = Color.White;
			foreach (object obj in this.c)
			{
				TimeLineItem timeLineItem = (TimeLineItem)obj;
				if (timeLineItem.b() && !Rectangle.Intersect(A_3, JNSAP.a(timeLineItem.a)).IsEmpty)
				{
					TimeLineFormatStyle timeLineFormatStyle5 = timeLineFormatStyle;
					TimeLineFormatStyle timeLineFormatStyle6 = timeLineFormatStyle2;
					TimeLineFormatStyle timeLineFormatStyle7 = timeLineFormatStyle3;
					TimeLineFormatStyle timeLineFormatStyle8 = timeLineFormatStyle5;
					TimeLineFormatStyle timeLineFormatStyle9 = timeLineFormatStyle6;
					TimeLineFormatStyle timeLineFormatStyle10 = timeLineFormatStyle7;
					int num = -1;
					ImageList a_2 = this.a.al();
					foreach (object obj2 in this.TimeLine.FormatConditions)
					{
						TimeLineFormatCondition timeLineFormatCondition = (TimeLineFormatCondition)obj2;
						if (timeLineFormatCondition.Enabled && timeLineFormatCondition.EvaluateItem(timeLineItem))
						{
							int num2 = JNSAP.a(a_2, timeLineFormatCondition.ImageIndex, timeLineFormatCondition.ImageKey);
							if (timeLineFormatCondition.AllowMerge)
							{
								if (num2 != -1)
								{
									num = num2;
								}
								timeLineFormatStyle8 = timeLineFormatStyle8.a(timeLineFormatCondition.FormatStyle);
								timeLineFormatStyle9 = timeLineFormatStyle9.a(timeLineFormatCondition.ItemsBarFormatStyle);
								timeLineFormatStyle10 = timeLineFormatStyle10.a(timeLineFormatCondition.ItemsEstimatedBarFormatStyle);
							}
							else
							{
								num = num2;
								timeLineFormatStyle8 = timeLineFormatStyle5.a(timeLineFormatCondition.FormatStyle);
								timeLineFormatStyle9 = timeLineFormatStyle6.a(timeLineFormatCondition.ItemsBarFormatStyle);
								timeLineFormatStyle10 = timeLineFormatStyle7.a(timeLineFormatCondition.ItemsEstimatedBarFormatStyle);
							}
						}
					}
					timeLineFormatStyle5 = timeLineFormatStyle8;
					timeLineFormatStyle6 = timeLineFormatStyle9;
					timeLineFormatStyle7 = timeLineFormatStyle10;
					if (!timeLineItem.FormatStyle.c())
					{
						timeLineFormatStyle5 = timeLineFormatStyle5.a(timeLineItem.FormatStyle);
					}
					if (!timeLineItem.ItemBarFomatStyle.c())
					{
						timeLineFormatStyle6 = timeLineFormatStyle6.a(timeLineItem.ItemBarFomatStyle);
					}
					if (!timeLineItem.ItemEstimatedBarFormatStyle.c())
					{
						timeLineFormatStyle7 = timeLineFormatStyle7.a(timeLineItem.ItemEstimatedBarFormatStyle);
					}
					if (!this.b)
					{
						timeLineFormatStyle5 = timeLineFormatStyle4;
					}
					if (num == -1)
					{
						num = JNSAP.a(a_2, timeLineItem.ImageIndex, timeLineItem.ImageKey);
					}
					DrawTimeLineAreaEventArgs drawTimeLineAreaEventArgs = new DrawTimeLineAreaEventArgs(A_1, this.TimeLine, OwnerDrawnArea.Items, JNSAP.a(timeLineItem.a), timeLineItem, null, timeLineItem.StartTime);
					this.a.a(drawTimeLineAreaEventArgs);
					if (!drawTimeLineAreaEventArgs.Handled)
					{
						this.a.a(A_1, timeLineItem, timeLineFormatStyle5, timeLineFormatStyle6, timeLineFormatStyle7, A_3, false);
						this.a(A_1, timeLineItem, num, a_, timeLineFormatStyle5, A_2);
					}
					if (!this.b)
					{
						JNSAP.a(A_1, Pens.Black, JNSAP.a(timeLineItem.a));
					}
					timeLineFormatStyle5.c();
					timeLineFormatStyle6.c();
					timeLineFormatStyle7.c();
					timeLineFormatStyle4.c();
				}
			}
			A_2.LineAlignment = StringAlignment.Center;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00004904 File Offset: 0x00002B04
		internal void a(Graphics A_1, TimeLineItem A_2, int A_3, int A_4, TimeLineFormatStyle A_5, StringFormat A_6)
		{
			Brush brush = A_5.a(this.a.aj());
			Rectangle rectangle = JNSAP.a(A_2.a);
			Rectangle rectangle2 = rectangle;
			Image image = this.a.a(A_2, A_3);
			if (image != null)
			{
				Size size = image.Size;
				if (rectangle2.Left < A_4)
				{
					rectangle2.Width -= A_4 - rectangle2.Left;
					rectangle2.X = A_4;
				}
				if (rectangle2.Width > size.Width)
				{
					A_1.DrawImage(image, rectangle2.X, rectangle2.Bottom - size.Height - 1, size.Width, size.Height);
					A_4 += size.Width + 4;
					rectangle.X += size.Width + 4;
					rectangle.Width -= size.Width + 4;
				}
			}
			if (this.a.ShowLabel && A_2.a() && rectangle.Width > 0)
			{
				string text = this.a.g(A_2);
				if (brush != null)
				{
					if (rectangle.Left < A_4)
					{
						rectangle.Width -= A_4 - rectangle.Left;
						rectangle.X = A_4;
						text = global::a.a("ᒗᒗᒗ") + text;
					}
					if (rectangle.Width > 0 && brush != null)
					{
						A_1.DrawString(text, A_5.a(this.a.Font), brush, rectangle, A_6);
					}
				}
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00004A9C File Offset: 0x00002C9C
		private void a(Graphics A_1, Rectangle A_2, StringFormat A_3)
		{
			Size size = Size.Empty;
			Rectangle empty = Rectangle.Empty;
			Font font = this.PageHeaderFormatStyle.a(this.PageHeaderFont);
			Font font2 = this.PageFooterFormatStyle.a(this.PageFooterFont);
			Brush brush = this.PageHeaderFormatStyle.a(Color.Black);
			Brush brush2 = this.PageFooterFormatStyle.a(Color.Black);
			if (this.PageHeaderLeft.Length > 0)
			{
				string text = this.a(this.e);
				size = A_1.MeasureString(text, font, 0, A_3).ToSize();
				empty = new Rectangle(A_2.Left, A_2.Top - size.Height, size.Width + 1, size.Height + 1);
				A_1.DrawString(text, font, brush, empty, A_3);
			}
			if (this.PageHeaderCenter.Length > 0)
			{
				string text2 = this.a(this.d);
				size = A_1.MeasureString(text2, font, 0, A_3).ToSize();
				empty = new Rectangle(A_2.Left + (A_2.Width - size.Width) / 2, A_2.Top - size.Height, size.Width + 1, size.Height + 1);
				A_1.DrawString(text2, font, brush, empty, A_3);
			}
			if (this.PageFooterLeft.Length > 0)
			{
				string text3 = this.a(this.b);
				size = A_1.MeasureString(text3, font2, 0, A_3).ToSize();
				empty = new Rectangle(A_2.Left, A_2.Top + A_2.Height, size.Width + 1, size.Height + 1);
				A_1.DrawString(text3, font2, brush2, empty, A_3);
			}
			if (this.PageFooterCenter.Length > 0)
			{
				string text4 = this.a(this.a);
				size = A_1.MeasureString(text4, font2, 0, A_3).ToSize();
				empty = new Rectangle(A_2.Left + (A_2.Width - size.Width) / 2, A_2.Top + A_2.Height, size.Width + 1, size.Height + 1);
				A_1.DrawString(text4, font2, brush2, empty, A_3);
			}
			A_3.FormatFlags |= StringFormatFlags.DirectionRightToLeft;
			if (this.PageHeaderRight.Length > 0)
			{
				string text5 = this.a(this.f);
				size = A_1.MeasureString(text5, font, 0, A_3).ToSize();
				empty = new Rectangle(A_2.Left + A_2.Width - size.Width, A_2.Top - size.Height, size.Width + 1, size.Height + 1);
				A_1.DrawString(text5, font, brush, empty, A_3);
			}
			if (this.PageFooterRight.Length > 0)
			{
				string text6 = this.a(this.c);
				size = A_1.MeasureString(text6, font2, 0, A_3).ToSize();
				empty = new Rectangle(A_2.Left + A_2.Width - size.Width, A_2.Top + A_2.Height, size.Width + 1, size.Height + 1);
				A_1.DrawString(text6, font2, brush2, empty, A_3);
			}
			this.PageHeaderFormatStyle.c();
			this.PageFooterFormatStyle.c();
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00004E14 File Offset: 0x00003014
		private void a(Graphics A_1, Rectangle A_2)
		{
			if (this.TimeLine.GridLines == GridLines.None)
			{
				return;
			}
			Pen pen = null;
			if (this.b)
			{
				pen = new Pen(this.a.GridLineColor);
			}
			else
			{
				pen = new Pen(Color.Black);
			}
			if (this.TimeLine.GridLineStyle == GridLineStyle.SmallDots)
			{
				pen.DashStyle = DashStyle.Dot;
			}
			if (this.TimeLine.GridLines == GridLines.Vertical || this.TimeLine.GridLines == GridLines.Both)
			{
				int i = (int)this.a;
				int y = A_2.Top + this.TimeLine.g() + 1;
				int bottom = A_2.Bottom;
				while (i <= A_2.Right)
				{
					A_1.DrawLine(pen, i, y, i, bottom);
					i += this.d;
				}
			}
			if (this.TimeLine.GridLines == GridLines.Horizontal || this.a.GridLines == GridLines.Both)
			{
				int left = A_2.Left;
				int right = A_2.Right;
				foreach (object obj in this.a)
				{
					JNSAG jnsag = (JNSAG)obj;
					if (!jnsag.a().IsEmpty)
					{
						int top = jnsag.a().Top;
						if (top > A_2.Bottom)
						{
							break;
						}
						A_1.DrawLine(pen, left, top, right, top);
					}
				}
			}
			pen.Dispose();
			pen = null;
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00004F90 File Offset: 0x00003190
		private void a(Graphics A_1, Rectangle A_2, int A_3, Rectangle A_4, StringFormat A_5)
		{
			if (this.a == null || this.a.Count == 0)
			{
				return;
			}
			int num = this.a.g() + A_2.Top + 1;
			int a_ = num;
			JNSAG jnsag = null;
			TimeLineFormatStyle timeLineFormatStyle = new TimeLineFormatStyle(PredefinedStyle.GroupRow);
			timeLineFormatStyle.a(VisualStyle.Standard, this.TimeLine.k(), null);
			TimeLineFormatStyle timeLineFormatStyle2 = new TimeLineFormatStyle(PredefinedStyle.RowHeader);
			timeLineFormatStyle2.a(VisualStyle.Standard, this.TimeLine.k(), null);
			if (!this.b)
			{
				timeLineFormatStyle.ForeColor = Color.Black;
				timeLineFormatStyle2.ForeColor = Color.Black;
				timeLineFormatStyle.BackColor = Color.White;
				timeLineFormatStyle.BackColorGradient = Color.White;
				timeLineFormatStyle2.BackColor = Color.White;
				timeLineFormatStyle2.BackColorGradient = Color.White;
			}
			try
			{
				for (int i = 0; i < this.a.Count; i++)
				{
					JNSAG jnsag2 = (JNSAG)this.a[i];
					num = jnsag2.a().Y;
					if (i > A_3)
					{
						this.e = i - 1;
						break;
					}
					if (i >= this.e)
					{
						if (jnsag2.a() == RowType.Group)
						{
							TimeLineGroup a_2 = (TimeLineGroup)jnsag2.a().Group;
							DrawTimeLineAreaEventArgs drawTimeLineAreaEventArgs = new DrawTimeLineAreaEventArgs(A_1, this.TimeLine, OwnerDrawnArea.GroupRow, jnsag2.a(), jnsag2, null, DateTime.MinValue);
							drawTimeLineAreaEventArgs.a(jnsag);
							this.TimeLine.a(drawTimeLineAreaEventArgs);
							if (!drawTimeLineAreaEventArgs.Handled)
							{
								this.a(A_1, jnsag2.a(), jnsag2, A_5, jnsag, a_2, timeLineFormatStyle, A_4);
							}
						}
						else
						{
							if (jnsag2.a() != null && !jnsag2.b().IsEmpty)
							{
								DrawTimeLineAreaEventArgs drawTimeLineAreaEventArgs2 = new DrawTimeLineAreaEventArgs(A_1, this.TimeLine, OwnerDrawnArea.RowHeader, jnsag2.b(), jnsag2, null, DateTime.MinValue);
								drawTimeLineAreaEventArgs2.a(jnsag);
								this.TimeLine.a(drawTimeLineAreaEventArgs2);
								if (!drawTimeLineAreaEventArgs2.Handled)
								{
									this.a(A_1, a_, jnsag2, jnsag2.a(), jnsag, A_5, timeLineFormatStyle2, A_4);
								}
							}
							this.a.a(A_1, this.b, jnsag2, num, jnsag2.c(), false, timeLineFormatStyle, !this.b);
						}
						jnsag = jnsag2;
					}
					else if (jnsag2.a() != null && i + jnsag2.b().Height / (this.b - 1) > this.e && !jnsag2.b().IsEmpty)
					{
						DrawTimeLineAreaEventArgs drawTimeLineAreaEventArgs3 = new DrawTimeLineAreaEventArgs(A_1, this.TimeLine, OwnerDrawnArea.RowHeader, jnsag2.b(), jnsag2, null, DateTime.MinValue);
						drawTimeLineAreaEventArgs3.a(jnsag);
						this.TimeLine.a(drawTimeLineAreaEventArgs3);
						if (!drawTimeLineAreaEventArgs3.Handled)
						{
							this.a(A_1, a_, jnsag2, jnsag2.a(), jnsag, A_5, timeLineFormatStyle, A_4);
						}
					}
					if (i == this.e)
					{
						this.e = i + 1;
					}
				}
				if (jnsag != null && this.TimeLine.Groups.Count > 0)
				{
					int num2 = jnsag.a().Bottom - 1;
					if (num2 > A_2.Bottom - 1)
					{
						num2 = A_2.Bottom - 1;
					}
					if (this.b)
					{
						Pen pen = new Pen(this.a.FlatBorderColor);
						A_1.DrawLine(pen, A_2.Left, num2, A_2.Width, num2);
						pen.Dispose();
					}
					else
					{
						A_1.DrawLine(Pens.Black, A_2.Left, num2, A_2.Right, num2);
					}
				}
			}
			catch
			{
			}
			timeLineFormatStyle.c();
		}

		// Token: 0x06000041 RID: 65 RVA: 0x00005344 File Offset: 0x00003544
		private void a(Graphics A_1, Rectangle A_2, JNSAG A_3, StringFormat A_4, JNSAG A_5, TimeLineGroup A_6, TimeLineFormatStyle A_7, Rectangle A_8)
		{
			int index = A_6.Index;
			TimeLineGroupRow timeLineGroupRow = this.a.c(A_3.a());
			int left = this.b.Left;
			int groupIndent = this.a.GroupIndent;
			Rectangle rectangle = new Rectangle(A_2.Left + (this.a.GroupIndent - 14) / 2 + index, A_2.Top + (this.c - 14) / 2, 12, 12);
			A_3.c(rectangle);
			Rectangle rectangle2 = new Rectangle(A_2.Left + this.a.GroupIndent + 5, A_2.Top, A_2.Width - A_2.Left + 1, this.c);
			Rectangle rectangle3 = rectangle2;
			Pen pen;
			if (!this.b)
			{
				pen = new Pen(Color.Black);
			}
			else
			{
				pen = new Pen(ControlPaint.Dark(A_7.BackColor, 0f));
			}
			if (index > 0)
			{
				Rectangle rectangle4 = new Rectangle(this.b.Left, A_2.Top, A_2.Left, this.c);
				Rectangle a_ = rectangle4;
				a_.Width = this.b.Width;
				TimeLineGroup timeLineGroup = (TimeLineGroup)A_3.a().a().Group;
				Brush brush = A_7.a(a_);
				if (brush != null)
				{
					A_1.FillRectangle(brush, rectangle4);
				}
				for (int i = index - 1; i > 0; i--)
				{
					int num = this.b.Left + i * this.a.GroupIndent;
					A_1.DrawLine(pen, num, A_2.Top, num, A_2.Bottom - 1);
				}
			}
			Brush brush2 = A_7.a(A_2);
			if (brush2 != null)
			{
				A_1.FillRectangle(brush2, A_2);
			}
			if (A_5 != null)
			{
				A_1.DrawLine(pen, A_2.Left, A_2.Top, A_2.Right, A_2.Top);
			}
			A_1.DrawLine(pen, A_2.Left, A_2.Bottom - 1, A_2.Right, A_2.Bottom - 1);
			if (index > 0)
			{
				A_1.DrawLine(pen, A_2.Left, A_2.Top, A_2.Left, A_2.Bottom - 1);
			}
			if (A_2.Width < 0)
			{
				return;
			}
			Image image = this.a.c(timeLineGroupRow);
			if (image != null)
			{
				Size size = image.Size;
				A_1.DrawImage(image, rectangle3.X, rectangle3.Y + (rectangle3.Height - size.Height) / 2, size.Width, size.Height);
				rectangle2.X += size.Width + 2;
			}
			A_7.a(this.a.Font);
			Brush brush3 = A_7.a(this.TimeLine.aj());
			string text = timeLineGroupRow.GroupCaption + timeLineGroupRow.a();
			text = text.Replace(global::a.a("ᑶᑳ"), global::a.a("ᒉ"));
			if (text.Length > 0 && brush3 != null)
			{
				A_1.DrawString(text, A_7.a(this.a.Font), brush3, rectangle2, A_4);
			}
			if (A_7.ForeColor.IsEmpty)
			{
				A_7.ForeColor = this.TimeLine.aj();
			}
			if (this.PrintExpandBox)
			{
				this.a(A_1, rectangle, A_7, A_3.c(), false);
			}
		}

		// Token: 0x06000042 RID: 66 RVA: 0x000056B8 File Offset: 0x000038B8
		private void a(Graphics A_1, int A_2, JNSAG A_3, TimeLineGroupRow A_4, JNSAG A_5, StringFormat A_6, TimeLineFormatStyle A_7, Rectangle A_8)
		{
			TimeLineGroup group = A_4.Group;
			Rectangle rectangle = A_3.b();
			int num = rectangle.Top;
			if (num < A_2)
			{
				num = A_2;
			}
			Rectangle empty = Rectangle.Empty;
			int num2 = 0;
			if (this.a.AllowExpandRowHeader && this.PrintExpandBox)
			{
				empty = new Rectangle(rectangle.Left + (this.a.GroupIndent - 14) / 2 + group.Index, num + (this.b - 14) / 2, 12, 12);
				num2 = 16;
			}
			A_3.c(empty);
			Rectangle rectangle2 = new Rectangle(rectangle.Left + num2, num, rectangle.Width - num2, this.b);
			Rectangle rectangle3 = rectangle2;
			Pen pen;
			if (!this.b)
			{
				pen = new Pen(Color.Black);
			}
			else
			{
				pen = new Pen(ControlPaint.Dark(A_7.BackColor, 0f));
			}
			if (this.b)
			{
				Brush a_ = A_7.a(rectangle);
				Color backColor = A_7.BackColor;
				this.a.a.a(A_1, rectangle, false, false, this.a.HeaderAppearance, backColor, a_);
			}
			else
			{
				A_1.FillRectangle(Brushes.White, rectangle);
				JNSAP.a(A_1, pen, rectangle);
			}
			if (A_5 != null)
			{
				A_1.DrawLine(pen, rectangle.Left, rectangle.Top, rectangle.Right - 1, rectangle.Top);
			}
			if (rectangle.Width < 0)
			{
				return;
			}
			Image image = this.a.c(A_4);
			if (image != null)
			{
				Size size = image.Size;
				rectangle3.Inflate(-4, 0);
				A_1.DrawImage(image, rectangle3.X, rectangle3.Y + (rectangle3.Height - size.Height) / 2, size.Width, size.Height);
				rectangle2.X += size.Width + 8;
				rectangle2.Width -= size.Width + 8;
			}
			A_7.a(this.a.Font);
			Brush brush = A_7.a(this.a.aj());
			string text = A_4.GroupCaption;
			text = text.Replace(global::a.a("ᑶᑳ"), global::a.a("ᒉ"));
			if (text.Length > 0 && brush != null)
			{
				A_1.DrawString(text, A_7.a(this.a.Font), brush, rectangle2, A_6);
			}
			if (this.a.AllowExpandRowHeader && this.PrintExpandBox)
			{
				this.a(A_1, empty, A_7, A_3.a().c(), true);
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000595C File Offset: 0x00003B5C
		private void a(Graphics A_1, Rectangle A_2, TimeLineFormatStyle A_3, bool A_4, bool A_5)
		{
			if (this.b)
			{
				this.a.a(A_1, A_2, this.a.HeaderAppearance, A_3, VisualStyle.Standard, A_4, A_5, false, false);
				return;
			}
			Rectangle rect = new Rectangle(0, 0, 10, 10);
			rect.X = A_2.X + (A_2.Width - rect.Width) / 2;
			rect.Y = A_2.Y + (A_2.Height - rect.Height) / 2;
			rect.Width++;
			rect.Height++;
			JNSAP.a(A_1, Pens.Black, A_2);
			rect.Inflate(-2, -2);
			if (A_5)
			{
				Image image;
				if (A_4)
				{
					image = JNSAP.a(JNSAM.b());
				}
				else
				{
					image = JNSAP.a(JNSAM.a());
				}
				if (image != null)
				{
					rect.Offset(-1, -1);
					A_1.DrawImageUnscaled(image, rect);
					return;
				}
			}
			else
			{
				A_1.DrawLine(Pens.Black, rect.Left, rect.Top + rect.Height / 2, rect.Right - 1, rect.Top + rect.Height / 2);
				if (!A_4)
				{
					A_1.DrawLine(Pens.Black, rect.Left + rect.Width / 2, rect.Top, rect.Left + rect.Width / 2, rect.Bottom - 1);
				}
			}
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00005AD0 File Offset: 0x00003CD0
		internal void a(Graphics A_1, Timescale A_2, DateTime A_3, Rectangle A_4, Rectangle A_5, ThemedArea A_6, bool A_7, bool A_8, bool A_9)
		{
			JNSE jnse = new JNSE(false);
			jnse.b(StringAlignment.Center);
			jnse.a(StringAlignment.Near);
			TimeLineFormatStyle timeLineFormatStyle = new TimeLineFormatStyle(PredefinedStyle.UpperScale);
			timeLineFormatStyle.a(VisualStyle.Standard, this.a.k(), null);
			if (this.b)
			{
				Brush brush = timeLineFormatStyle.a(Rectangle.Ceiling(A_4));
				if (brush != null)
				{
					A_1.FillRectangle(brush, A_4);
				}
			}
			else
			{
				A_1.FillRectangle(Brushes.White, A_4);
			}
			Pen pen;
			if (this.b)
			{
				if (this.a.k() != null)
				{
					pen = new Pen(this.a.k().ControlDarkColor);
				}
				else
				{
					pen = new Pen(SystemColors.ControlDark);
				}
			}
			else
			{
				pen = new Pen(Color.Black);
				timeLineFormatStyle.BackColor = Color.Black;
			}
			this.TimeLine.a(A_1, A_2, A_3, A_4, jnse, timeLineFormatStyle, A_7, A_8, (float)this.d, A_9);
			A_1.DrawLine(pen, A_4.Left, A_4.Bottom, A_4.Right - 1, A_4.Bottom);
			pen.Dispose();
			jnse.c();
			timeLineFormatStyle.c();
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00005BF0 File Offset: 0x00003DF0
		internal void a(Graphics A_1, DateTime A_2, Rectangle A_3, float A_4, int A_5, Rectangle A_6, bool A_7)
		{
			if (A_3.Height == 0 || A_3.Width == 0)
			{
				return;
			}
			TimeLineFormatStyle timeLineFormatStyle = new TimeLineFormatStyle(PredefinedStyle.LowerScale);
			timeLineFormatStyle.a(VisualStyle.Standard, this.a.k(), null);
			if (this.b)
			{
				Brush brush = timeLineFormatStyle.a(A_3);
				if (brush != null)
				{
					A_1.FillRectangle(brush, A_3);
				}
			}
			else
			{
				A_1.FillRectangle(Brushes.White, A_3);
				timeLineFormatStyle.ForeColor = Color.Black;
			}
			JNSE jnse = new JNSE(false);
			jnse.b(StringAlignment.Far);
			jnse.a(StringAlignment.Near);
			this.TimeLine.a(A_1, jnse, A_2, A_3, A_4, A_5, false, timeLineFormatStyle, Rectangle.Empty);
			timeLineFormatStyle.c();
			jnse.c();
		}

		// Token: 0x06000046 RID: 70 RVA: 0x00005CA4 File Offset: 0x00003EA4
		private void b(Graphics A_1, Rectangle A_2)
		{
			Rectangle rectangle = A_2;
			rectangle.Height = this.a.g() + 1;
			Region clip = A_1.Clip;
			Region region = new Region(new Rectangle(rectangle.Left, rectangle.Top, rectangle.Width, rectangle.Height + 1));
			A_1.Clip = region;
			A_2.Y++;
			Rectangle rectangle2 = A_2;
			if (this.a.TimescaleTiers == TimescaleTiers.ThreeTiers)
			{
				rectangle2.Height = this.a.TopTier.a().Height;
				bool flag = this.a.ShowWeekNumbers;
				if (flag && (this.a.MiddleTier.Interval == TimeLineInterval.Month || this.a.MiddleTier.Interval == TimeLineInterval.Week || this.a.MiddleTier.Interval == TimeLineInterval.Day))
				{
					flag = false;
				}
				this.a(A_1, this.TimeLine.TopTier, this.a, rectangle2, A_2, ThemedArea.UpperTierScale, flag, true, true);
				rectangle2.Y += rectangle2.Height;
			}
			if (this.a.TimescaleTiers != TimescaleTiers.OneTier)
			{
				rectangle2.Height = this.a.MiddleTier.a();
				bool flag2 = this.a.ShowWeekNumbers;
				if (flag2 && this.TimeLine.BottomTier.Interval == TimeLineInterval.Week)
				{
					flag2 = false;
				}
				this.a(A_1, this.a.MiddleTier, this.a, rectangle2, A_2, ThemedArea.UpperTierScale, flag2, this.a.TimescaleTiers == TimescaleTiers.TwoTiers, false);
				if (this.a.TimescaleTiers == TimescaleTiers.ThreeTiers && this.GrayShading)
				{
					A_1.DrawLine(SystemPens.ControlLightLight, rectangle2.Left, rectangle2.Top, rectangle2.Right, rectangle2.Top);
				}
				rectangle2.Y += rectangle2.Height;
			}
			rectangle2.Height = this.a.BottomTier.a().Height;
			this.a(A_1, this.a, rectangle2, this.a, this.d, A_2, false);
			region.Dispose();
			A_1.Clip = clip;
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00005EDC File Offset: 0x000040DC
		protected override void OnBeginPrint(PrintEventArgs e)
		{
			base.OnBeginPrint(e);
			if (this.a == null)
			{
				e.Cancel = true;
			}
			this.a.Update();
			if (this.StartDate == this.EndDate)
			{
				this.EndDate = this.StartDate.AddSeconds((double)this.a.j);
			}
			this.f = 0;
		}

		// Token: 0x04000001 RID: 1
		private Rectangle a = Rectangle.Empty;

		// Token: 0x04000002 RID: 2
		private Rectangle b;

		// Token: 0x04000003 RID: 3
		private int a;

		// Token: 0x04000004 RID: 4
		private JNSP a;

		// Token: 0x04000005 RID: 5
		private int b;

		// Token: 0x04000006 RID: 6
		private int c;

		// Token: 0x04000007 RID: 7
		private ArrayList a;

		// Token: 0x04000008 RID: 8
		private ArrayList b;

		// Token: 0x04000009 RID: 9
		private ArrayList c;

		// Token: 0x0400000A RID: 10
		private double a;

		// Token: 0x0400000B RID: 11
		private double b;

		// Token: 0x0400000C RID: 12
		private int d = 84;

		// Token: 0x0400000D RID: 13
		private float a;

		// Token: 0x0400000E RID: 14
		private int e;

		// Token: 0x0400000F RID: 15
		private int f;

		// Token: 0x04000010 RID: 16
		private int g;

		// Token: 0x04000011 RID: 17
		private DateTime a;

		// Token: 0x04000012 RID: 18
		private DateTime b;

		// Token: 0x04000013 RID: 19
		private float b;

		// Token: 0x04000014 RID: 20
		private DateTime c = DateTime.MinValue;

		// Token: 0x04000015 RID: 21
		private string a = global::a.a("");

		// Token: 0x04000016 RID: 22
		private string b = global::a.a("");

		// Token: 0x04000017 RID: 23
		private string c = global::a.a("");

		// Token: 0x04000018 RID: 24
		private string d = global::a.a("");

		// Token: 0x04000019 RID: 25
		private string e = global::a.a("");

		// Token: 0x0400001A RID: 26
		private string f = global::a.a("");

		// Token: 0x0400001B RID: 27
		private TimeLineFormatStyle a = new TimeLineFormatStyle();

		// Token: 0x0400001C RID: 28
		private TimeLineFormatStyle b = new TimeLineFormatStyle();

		// Token: 0x0400001D RID: 29
		private Font a;

		// Token: 0x0400001E RID: 30
		private Font b;

		// Token: 0x0400001F RID: 31
		private DateTime d = DateTime.MinValue;

		// Token: 0x04000020 RID: 32
		private bool a = true;

		// Token: 0x04000021 RID: 33
		private bool b = true;

		// Token: 0x04000022 RID: 34
		private bool c = true;

		// Token: 0x04000023 RID: 35
		private TimeLine a;
	}
}
