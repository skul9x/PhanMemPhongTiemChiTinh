using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Design;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200006D RID: 109
	[TypeConverter(typeof(HourRangeConverter))]
	public class TimeLineHourRange : JNSA, IJanusXmlLayoutsSupport
	{
		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x00034CD0 File Offset: 0x00032ED0
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x00034CD8 File Offset: 0x00032ED8
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x00034CDB File Offset: 0x00032EDB
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x00034CE0 File Offset: 0x00032EE0
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
			this.a = (TimeLineFormatStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(TimeLineFormatStyle), null);
			if (this.a != null)
			{
				this.a.a = this;
			}
			PropertyValue propertyValue = info[global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒹᓊᓝᓝᓎᓛᓗ")];
			if (propertyValue != null)
			{
				WorkingHourRecurrencePattern workingHourRecurrencePattern = new WorkingHourRecurrencePattern();
				propertyValue.DeserializeObject(workingHourRecurrencePattern);
				this.RecurrencePattern = workingHourRecurrencePattern;
			}
			else
			{
				this.RecurrencePattern = null;
			}
			this.a = (DayOfWeek)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓊᓢᒸᓏᓀᓎᓎᓔ"), typeof(DayOfWeek), DayOfWeek.Monday);
			this.a = (TimeSpan)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓝᓊᓛᓝᒽᓒᓖᓎ"), typeof(TimeSpan), new TimeSpan(8, 0, 0));
			this.b = (TimeSpan)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓗᓍᒽᓒᓖᓎ"), typeof(TimeSpan), new TimeSpan(17, 0, 0));
			this.a = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓜᓀᓘᓛᓔᓒᓗᓐᒽᓒᓖᓎ"), typeof(bool), true);
			string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐ"), typeof(string), null);
			if (text != null)
			{
				string text2 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), typeof(string), null);
				if (text2 != null)
				{
					try
					{
						Type type = Type.GetType(text2);
						this.a = PropertyValue.ConvertValue(text, type);
						return;
					}
					catch
					{
						this.a = text;
						return;
					}
				}
				this.a = text;
				return;
			}
			this.a = null;
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x00034EC8 File Offset: 0x000330C8
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != string.Empty)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.a);
			}
			if (this.a != DayOfWeek.Monday)
			{
				info.AddValue(global::a.a("ᒭᓊᓢᒸᓏᓀᓎᓎᓔ"), this.a);
			}
			if (this.a != null && !this.a.c())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.ShouldSerializeStartTime())
			{
				info.AddValue(global::a.a("ᒼᓝᓊᓛᓝᒽᓒᓖᓎ"), this.a);
			}
			if (this.ShouldSerializeEndTime())
			{
				info.AddValue(global::a.a("ᒮᓗᓍᒽᓒᓖᓎ"), this.b);
			}
			if (!this.a)
			{
				info.AddValue(global::a.a("ᒲᓜᓀᓘᓛᓔᓒᓗᓐᒽᓒᓖᓎ"), this.a);
			}
			if (this.a != null)
			{
				if (this.a.GetType() != typeof(string))
				{
					info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
				}
				if (this.a.GetType().IsEnum)
				{
					int num = (int)this.a;
					info.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
				}
				else
				{
					if (this.a.GetType() != typeof(string))
					{
						info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
					}
					info.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
				}
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒻᓎᓌᓞᓛᓛᓎᓗᓌᓎᒹᓊᓝᓝᓎᓛᓗ"), this.RecurrencePattern);
			}
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x00035098 File Offset: 0x00033298
		public TimeLineHourRange()
		{
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x000350F0 File Offset: 0x000332F0
		public TimeLineHourRange(DayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime)
		{
			this.a = dayOfWeek;
			this.a = startTime;
			this.b = endTime;
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000938 RID: 2360 RVA: 0x0003515A File Offset: 0x0003335A
		// (set) Token: 0x06000939 RID: 2361 RVA: 0x00035162 File Offset: 0x00033362
		[DefaultValue("")]
		[Description("The key used to identify an object in a colletion.")]
		public string Key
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

		// Token: 0x0600093A RID: 2362 RVA: 0x0003516C File Offset: 0x0003336C
		internal TimeLineHourRange a(DayOfWeek A_1, TimeSpan A_2, TimeSpan A_3)
		{
			TimeLineHourRange timeLineHourRange = this.a();
			timeLineHourRange.a = A_1;
			timeLineHourRange.a = A_2;
			timeLineHourRange.b = A_3;
			return timeLineHourRange;
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00035198 File Offset: 0x00033398
		internal TimeLineHourRange a()
		{
			TimeLineHourRange timeLineHourRange = new TimeLineHourRange();
			timeLineHourRange.a = this.a;
			timeLineHourRange.b = this.b;
			if (this.a != null)
			{
				timeLineHourRange.a = this.a.a();
				timeLineHourRange.a.a = this;
			}
			timeLineHourRange.a = this.a;
			timeLineHourRange.a = this.a;
			return timeLineHourRange;
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600093C RID: 2364 RVA: 0x00035201 File Offset: 0x00033401
		// (set) Token: 0x0600093D RID: 2365 RVA: 0x00035209 File Offset: 0x00033409
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		[DefaultValue(DayOfWeek.Monday)]
		[TypeConverter(typeof(FlagsEnumConverter))]
		public DayOfWeek DayOfWeek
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
					this.a();
				}
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x00035221 File Offset: 0x00033421
		// (set) Token: 0x0600093F RID: 2367 RVA: 0x00035229 File Offset: 0x00033429
		[Description("Specifies the minimum time for the rows that will be formatted.")]
		public TimeSpan StartTime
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
					this.a();
				}
			}
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x00035246 File Offset: 0x00033446
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeStartTime()
		{
			return !this.a.Equals(new TimeSpan(8, 0, 0));
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0003525E File Offset: 0x0003345E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetStartTime()
		{
			if (this.ShouldSerializeStartTime())
			{
				this.StartTime = new TimeSpan(8, 0, 0);
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x00035276 File Offset: 0x00033476
		// (set) Token: 0x06000943 RID: 2371 RVA: 0x0003527E File Offset: 0x0003347E
		[Description("Specifies the maximum time for the rows that will be formatted.")]
		public TimeSpan EndTime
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
					this.a();
				}
			}
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0003529B File Offset: 0x0003349B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeEndTime()
		{
			return !this.b.Equals(new TimeSpan(17, 0, 0));
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x000352B4 File Offset: 0x000334B4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetEndTime()
		{
			if (this.ShouldSerializeEndTime())
			{
				this.EndTime = new TimeSpan(17, 0, 0);
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x000352CD File Offset: 0x000334CD
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The TimeLineFormatStyle object used to draw the background of the TimeLine in the specified hour range.")]
		public TimeLineFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new TimeLineFormatStyle(this, PredefinedStyle.None);
				}
				return this.a;
			}
		}

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x000352EA File Offset: 0x000334EA
		// (set) Token: 0x06000948 RID: 2376 RVA: 0x000352F2 File Offset: 0x000334F2
		[Description("Specifies whether this hour range should be consider as working time.")]
		[Localizable(true)]
		[DefaultValue(true)]
		public bool IsWorkingTime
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
					this.a();
				}
			}
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x0003530A File Offset: 0x0003350A
		// (set) Token: 0x0600094A RID: 2378 RVA: 0x00035314 File Offset: 0x00033514
		[Description("Represents the recurrence attributes of the HourRange")]
		[TypeConverter(typeof(RecurrencePatternConverter))]
		[DefaultValue(null)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor(typeof(RecurrencePatternEditor), typeof(UITypeEditor))]
		public WorkingHourRecurrencePattern RecurrencePattern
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
					if (this.a != null)
					{
						if (this.a.PatternStartDate == DateTime.MinValue)
						{
							if (this.a != null)
							{
								this.a.PatternStartDate = this.a.MinDate.Date;
							}
							else
							{
								this.a.PatternStartDate = DateTime.MinValue.AddMonths(1);
							}
						}
						if (this.a.DayOfWeek == (DayOfWeek)0)
						{
							if (this.a != (DayOfWeek)0)
							{
								this.a.DayOfWeek = this.a;
							}
							else
							{
								this.a.DayOfWeek = (DayOfWeek.Sunday | DayOfWeek.Monday | DayOfWeek.Tuesday | DayOfWeek.Wednesday | DayOfWeek.Thursday | DayOfWeek.Friday | DayOfWeek.Saturday);
							}
						}
						if (this.a.StartTime == TimeSpan.Zero && this.RecurrencePattern.EndTime == TimeSpan.Zero)
						{
							this.a.BeginEdit();
							this.a.StartTime = this.StartTime;
							this.a.Duration = this.EndTime.Subtract(this.StartTime);
							this.a.EndEdit();
						}
						this.a.a = this;
					}
					this.a();
				}
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x00035452 File Offset: 0x00033652
		// (set) Token: 0x0600094C RID: 2380 RVA: 0x0003545A File Offset: 0x0003365A
		[Browsable(false)]
		public object Tag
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
				}
			}
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0003546C File Offset: 0x0003366C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFormatStyle()
		{
			this.FormatStyle.Reset();
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x00035479 File Offset: 0x00033679
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFormatStyle()
		{
			return this.a != null && (this.a.a != this || !this.a.c());
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x000354A3 File Offset: 0x000336A3
		internal void a()
		{
			if (this.a != null)
			{
				this.a.InvalidateWorkingTime();
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000950 RID: 2384 RVA: 0x000354B8 File Offset: 0x000336B8
		TimeLine JNSA.TimeLine
		{
			get
			{
				if (this.a != null)
				{
					return this.a.TimeLine;
				}
				return null;
			}
		}

		// Token: 0x040003DE RID: 990
		private string a = global::a.a("");

		// Token: 0x040003DF RID: 991
		private DayOfWeek a = DayOfWeek.Monday;

		// Token: 0x040003E0 RID: 992
		private TimeSpan a = new TimeSpan(8, 0, 0);

		// Token: 0x040003E1 RID: 993
		private TimeSpan b = new TimeSpan(17, 0, 0);

		// Token: 0x040003E2 RID: 994
		private TimeLineFormatStyle a;

		// Token: 0x040003E3 RID: 995
		private bool a = true;

		// Token: 0x040003E4 RID: 996
		private WorkingHourRecurrencePattern a;

		// Token: 0x040003E5 RID: 997
		private object a;

		// Token: 0x040003E6 RID: 998
		internal int a = -1;

		// Token: 0x040003E7 RID: 999
		internal JNSN a;
	}
}
