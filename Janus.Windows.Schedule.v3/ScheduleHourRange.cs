using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Schedule.Design;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200003F RID: 63
	[TypeConverter(typeof(HourRangeConverter))]
	public class ScheduleHourRange : JNSM, IJanusXmlLayoutsSupport
	{
		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x000456B4 File Offset: 0x000438B4
		int JNSM.DefaultAlpha
		{
			get
			{
				return -1;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x000456B7 File Offset: 0x000438B7
		AlphaMode JNSM.BackColorAlphaMode
		{
			get
			{
				return AlphaMode.Empty;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x000456BA File Offset: 0x000438BA
		float JNSM.DefaultBlend
		{
			get
			{
				return -1f;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x000456C1 File Offset: 0x000438C1
		Color JNSM.BlendColor
		{
			get
			{
				return Color.Empty;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x000456C8 File Offset: 0x000438C8
		AlphaMode JNSM.ForeColorAlphaMode
		{
			get
			{
				return AlphaMode.Empty;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x000456CB File Offset: 0x000438CB
		Schedule JNSM.Schedule
		{
			get
			{
				if (this.a() != null)
				{
					return this.a().Schedule;
				}
				return null;
			}
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x000456E2 File Offset: 0x000438E2
		void JNSM.InvalidateFormatStyleLayout()
		{
			this.a();
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x000456EA File Offset: 0x000438EA
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x000456F2 File Offset: 0x000438F2
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x000456F5 File Offset: 0x000438F5
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600088F RID: 2191 RVA: 0x000456F8 File Offset: 0x000438F8
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
			this.a = (ScheduleFormatStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(ScheduleFormatStyle), null);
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
			this.b = (ScheduleFormatStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(ScheduleFormatStyle), null);
			if (this.b != null)
			{
				this.b.a = this;
			}
			this.a = (ScheduleDayOfWeek)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓊᓢᒸᓏᓀᓎᓎᓔ"), typeof(ScheduleDayOfWeek), ScheduleDayOfWeek.Monday);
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

		// Token: 0x06000890 RID: 2192 RVA: 0x00045918 File Offset: 0x00043B18
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != string.Empty)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.a);
			}
			if (this.a != ScheduleDayOfWeek.Monday)
			{
				info.AddValue(global::a.a("ᒭᓊᓢᒸᓏᓀᓎᓎᓔ"), this.a);
			}
			if (this.a != null && !this.a.b())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
			if (this.b != null && !this.b.b())
			{
				info.AddValue(global::a.a("ᒪᓕᓝᓎᓛᓗᓊᓝᓒᓗᓐᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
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

		// Token: 0x06000891 RID: 2193 RVA: 0x00045B14 File Offset: 0x00043D14
		public ScheduleHourRange()
		{
		}

		// Token: 0x06000892 RID: 2194 RVA: 0x00045B6C File Offset: 0x00043D6C
		public ScheduleHourRange(ScheduleDayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime)
		{
			this.a = dayOfWeek;
			this.a = startTime;
			this.b = endTime;
		}

		// Token: 0x06000893 RID: 2195 RVA: 0x00045BD8 File Offset: 0x00043DD8
		public ScheduleHourRange(ScheduleDayOfWeek dayOfWeek, TimeSpan startTime, TimeSpan endTime, bool workingTime)
		{
			this.a = dayOfWeek;
			this.a = startTime;
			this.b = endTime;
			this.a = workingTime;
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000894 RID: 2196 RVA: 0x00045C4A File Offset: 0x00043E4A
		// (set) Token: 0x06000895 RID: 2197 RVA: 0x00045C52 File Offset: 0x00043E52
		[DefaultValue(true)]
		[Description("Indicates whether the time range represented by this class is considered as working time")]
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

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x00045C6A File Offset: 0x00043E6A
		// (set) Token: 0x06000897 RID: 2199 RVA: 0x00045C72 File Offset: 0x00043E72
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

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x00045C84 File Offset: 0x00043E84
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x00045C8C File Offset: 0x00043E8C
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

		// Token: 0x0600089A RID: 2202 RVA: 0x00045C98 File Offset: 0x00043E98
		internal ScheduleHourRange a(ScheduleDayOfWeek A_1, TimeSpan A_2, TimeSpan A_3)
		{
			ScheduleHourRange scheduleHourRange = this.Clone();
			scheduleHourRange.a = A_1;
			scheduleHourRange.a = A_2;
			scheduleHourRange.b = A_3;
			return scheduleHourRange;
		}

		// Token: 0x0600089B RID: 2203 RVA: 0x00045CC4 File Offset: 0x00043EC4
		public ScheduleHourRange Clone()
		{
			ScheduleHourRange scheduleHourRange = new ScheduleHourRange();
			if (this.b != null)
			{
				scheduleHourRange.b = this.b.a();
				scheduleHourRange.b.a = this;
			}
			scheduleHourRange.a = this.a;
			scheduleHourRange.b = this.b;
			if (this.a != null)
			{
				scheduleHourRange.a = this.a.a();
				scheduleHourRange.a.a = this;
			}
			scheduleHourRange.a = this.a;
			scheduleHourRange.a = this.a;
			scheduleHourRange.a = this.a;
			scheduleHourRange.a = this.a;
			return scheduleHourRange;
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x00045D6A File Offset: 0x00043F6A
		// (set) Token: 0x0600089D RID: 2205 RVA: 0x00045D72 File Offset: 0x00043F72
		[Editor(typeof(FlagsEnumEditor), typeof(UITypeEditor))]
		[DefaultValue(ScheduleDayOfWeek.Monday)]
		[TypeConverter(typeof(FlagsEnumConverter))]
		public ScheduleDayOfWeek DayOfWeek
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

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x00045D8A File Offset: 0x00043F8A
		// (set) Token: 0x0600089F RID: 2207 RVA: 0x00045D94 File Offset: 0x00043F94
		[DefaultValue(null)]
		[TypeConverter(typeof(RecurrencePatternConverter))]
		[Description("The a RecurrencePattern object that represents the recurrence attributes of the HourRange")]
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
							if (this.a() != null)
							{
								this.a.PatternStartDate = this.a().MinDate.Date;
							}
							else
							{
								this.a.PatternStartDate = DateTime.MinValue.AddMonths(1);
							}
						}
						if (this.a.DayOfWeek == (ScheduleDayOfWeek)0)
						{
							if (this.a != (ScheduleDayOfWeek)0)
							{
								this.a.DayOfWeek = this.a;
							}
							else
							{
								this.a.DayOfWeek = (ScheduleDayOfWeek.Sunday | ScheduleDayOfWeek.Monday | ScheduleDayOfWeek.Tuesday | ScheduleDayOfWeek.Wednesday | ScheduleDayOfWeek.Thursday | ScheduleDayOfWeek.Friday | ScheduleDayOfWeek.Saturday);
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

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x00045ED2 File Offset: 0x000440D2
		// (set) Token: 0x060008A1 RID: 2209 RVA: 0x00045EDA File Offset: 0x000440DA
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

		// Token: 0x060008A2 RID: 2210 RVA: 0x00045EF7 File Offset: 0x000440F7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeStartTime()
		{
			return !this.a.Equals(new TimeSpan(8, 0, 0));
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x00045F0F File Offset: 0x0004410F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetStartTime()
		{
			if (this.ShouldSerializeStartTime())
			{
				this.StartTime = new TimeSpan(8, 0, 0);
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x00045F27 File Offset: 0x00044127
		// (set) Token: 0x060008A5 RID: 2213 RVA: 0x00045F2F File Offset: 0x0004412F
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

		// Token: 0x060008A6 RID: 2214 RVA: 0x00045F4C File Offset: 0x0004414C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeEndTime()
		{
			return !this.b.Equals(new TimeSpan(17, 0, 0));
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00045F65 File Offset: 0x00044165
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetEndTime()
		{
			if (this.ShouldSerializeEndTime())
			{
				this.EndTime = new TimeSpan(17, 0, 0);
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060008A8 RID: 2216 RVA: 0x00045F7E File Offset: 0x0004417E
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("The ScheduleFormatStyle object used to draw the background of the rows, in the hour range, when the Schedule is in day or work week views.")]
		public ScheduleFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new ScheduleFormatStyle(this, PredefinedStyle.None);
				}
				return this.a;
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00045F9B File Offset: 0x0004419B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFormatStyle()
		{
			this.FormatStyle.Reset();
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00045FA8 File Offset: 0x000441A8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFormatStyle()
		{
			return this.a != null && (this.a.a != this || !this.a.b());
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x00045FD2 File Offset: 0x000441D2
		[TypeConverter(typeof(ExpandableObjectConverter))]
		[Description("The ScheduleFormatStyle object used to draw the background of alternating rows, in the hour range, when the Schedule is in day or work week views.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ScheduleFormatStyle AlternatingFormatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new ScheduleFormatStyle(this, PredefinedStyle.None);
				}
				return this.b;
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00045FEF File Offset: 0x000441EF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetAlternatingFormatStyle()
		{
			this.AlternatingFormatStyle.Reset();
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00045FFC File Offset: 0x000441FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeAlternatingFormatStyle()
		{
			return this.b != null && (this.b.a != this || !this.b.b());
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00046026 File Offset: 0x00044226
		internal JNSL a()
		{
			return this.a;
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0004602E File Offset: 0x0004422E
		internal void a(JNSL A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
			}
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x00046040 File Offset: 0x00044240
		internal void a()
		{
			if (this.a() != null)
			{
				this.a().InvalidateHour();
			}
		}

		// Token: 0x040003BF RID: 959
		private bool a = true;

		// Token: 0x040003C0 RID: 960
		private object a;

		// Token: 0x040003C1 RID: 961
		private string a = global::a.a("");

		// Token: 0x040003C2 RID: 962
		private ScheduleDayOfWeek a = ScheduleDayOfWeek.Monday;

		// Token: 0x040003C3 RID: 963
		private WorkingHourRecurrencePattern a;

		// Token: 0x040003C4 RID: 964
		private TimeSpan a = new TimeSpan(8, 0, 0);

		// Token: 0x040003C5 RID: 965
		private TimeSpan b = new TimeSpan(17, 0, 0);

		// Token: 0x040003C6 RID: 966
		private ScheduleFormatStyle a;

		// Token: 0x040003C7 RID: 967
		private ScheduleFormatStyle b;

		// Token: 0x040003C8 RID: 968
		internal int a = -1;

		// Token: 0x040003C9 RID: 969
		private JNSL a;
	}
}
