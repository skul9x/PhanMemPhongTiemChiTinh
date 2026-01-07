using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Schedule.Design;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000046 RID: 70
	[TypeConverter(typeof(ExceptionConverter))]
	public class WorkingHourException : JNSL, IJanusXmlLayoutsSupport
	{
		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x00047521 File Offset: 0x00045721
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060008FB RID: 2299 RVA: 0x00047529 File Offset: 0x00045729
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x0004752C File Offset: 0x0004572C
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x00047530 File Offset: 0x00045730
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
			this.a = new DateRange(DateTime.MinValue, DateTime.MinValue);
			this.a.Start = (DateTime)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓊᓝᓎᒼᓝᓊᓛᓝ"), typeof(DateTime), DateTime.MinValue);
			this.a.End = (DateTime)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓊᓝᓎᒮᓗᓍ"), typeof(DateTime), DateTime.MinValue);
			PropertyValue propertyValue = info[global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ")];
			this.a = new ScheduleHourRange();
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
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

		// Token: 0x060008FE RID: 2302 RVA: 0x00047698 File Offset: 0x00045898
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a != string.Empty)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.a);
			}
			if (this.a.Start != DateTime.MinValue)
			{
				info.AddValue(global::a.a("ᒭᓊᓝᓎᒼᓝᓊᓛᓝ"), this.a.Start);
			}
			if (this.a.End != DateTime.MinValue)
			{
				info.AddValue(global::a.a("ᒭᓊᓝᓎᒮᓗᓍ"), this.a.End);
			}
			info.AddValue(global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ"), this.a);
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
					return;
				}
				if (this.a.GetType() != typeof(string))
				{
					info.AddValue(global::a.a("ᒽᓊᓐᒽᓢᓙᓎᒷᓊᓖᓎ"), this.a.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒽᓊᓐ"), this.a);
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060008FF RID: 2303 RVA: 0x00047815 File Offset: 0x00045A15
		ScheduleDayOfWeek JNSL.FirstDayOfWeek
		{
			get
			{
				if (this.a != null && this.a.a() != null)
				{
					return this.a.a().FirstDayOfWeek;
				}
				return ScheduleDayOfWeek.Sunday;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x06000900 RID: 2304 RVA: 0x0004783E File Offset: 0x00045A3E
		ScheduleDayOfWeek JNSL.WorkWeek
		{
			get
			{
				if (this.a != null && this.a.a() != null)
				{
					return this.a.a().WorkWeek;
				}
				return ScheduleDayOfWeek.Monday | ScheduleDayOfWeek.Tuesday | ScheduleDayOfWeek.Wednesday | ScheduleDayOfWeek.Thursday | ScheduleDayOfWeek.Friday;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000901 RID: 2305 RVA: 0x00047868 File Offset: 0x00045A68
		Schedule JNSL.Schedule
		{
			get
			{
				return this.Schedule;
			}
		}

		// Token: 0x06000902 RID: 2306 RVA: 0x00047870 File Offset: 0x00045A70
		void JNSL.InvalidateHour()
		{
			if (this.Schedule != null)
			{
				this.Schedule.z = true;
				this.Schedule.@as();
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000903 RID: 2307 RVA: 0x00047894 File Offset: 0x00045A94
		DateTime JNSL.MinDate
		{
			get
			{
				if (this.Schedule != null)
				{
					return this.Schedule.MinDate;
				}
				return DateTime.MinValue.AddMonths(1);
			}
		}

		// Token: 0x06000904 RID: 2308 RVA: 0x000478C4 File Offset: 0x00045AC4
		public WorkingHourException(DateRange dateRange)
		{
			this.a = dateRange;
			ScheduleDayOfWeek dayOfWeek = ScheduleDayOfWeek.Sunday | ScheduleDayOfWeek.Monday | ScheduleDayOfWeek.Tuesday | ScheduleDayOfWeek.Wednesday | ScheduleDayOfWeek.Thursday | ScheduleDayOfWeek.Friday | ScheduleDayOfWeek.Saturday;
			this.a = new ScheduleHourRange(dayOfWeek, TimeSpan.Zero, new TimeSpan(24, 0, 0));
			this.a.a(this);
		}

		// Token: 0x06000905 RID: 2309 RVA: 0x00047918 File Offset: 0x00045B18
		public WorkingHourException(DateTime date) : this(new DateRange(date.Date, date.Date.AddDays(1.0)))
		{
		}

		// Token: 0x06000906 RID: 2310 RVA: 0x00047950 File Offset: 0x00045B50
		public WorkingHourException() : this(new DateRange(DateTime.Today, DateTime.Today.AddDays(1.0)))
		{
		}

		// Token: 0x06000907 RID: 2311 RVA: 0x00047984 File Offset: 0x00045B84
		public WorkingHourException Clone()
		{
			return new WorkingHourException
			{
				DateRange = this.a,
				a = this.a.Clone(),
				a = this.a,
				a = this.a
			};
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x000479CD File Offset: 0x00045BCD
		// (set) Token: 0x06000909 RID: 2313 RVA: 0x000479D5 File Offset: 0x00045BD5
		[Description("Specifies the date at which this exception occurs.")]
		public DateRange DateRange
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
				this.a();
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x000479E4 File Offset: 0x00045BE4
		[Description("Represents the object used to format the background of the rows in the Schedule control.")]
		[TypeConverter(typeof(HourRangeConverter))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public ScheduleHourRange HourRange
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600090B RID: 2315 RVA: 0x000479EC File Offset: 0x00045BEC
		// (set) Token: 0x0600090C RID: 2316 RVA: 0x000479F4 File Offset: 0x00045BF4
		[Description("The key used to identify an object in a colletion.")]
		[DefaultValue("")]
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

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600090D RID: 2317 RVA: 0x000479FD File Offset: 0x00045BFD
		[Browsable(false)]
		public object Tag
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x00047A05 File Offset: 0x00045C05
		[Browsable(false)]
		public Schedule Schedule
		{
			get
			{
				if (this.a != null)
				{
					return this.a.Schedule;
				}
				return null;
			}
		}

		// Token: 0x0600090F RID: 2319 RVA: 0x00047A1C File Offset: 0x00045C1C
		private void a()
		{
			if (this.a != null)
			{
				this.a.a();
			}
		}

		// Token: 0x040003DC RID: 988
		private DateRange a;

		// Token: 0x040003DD RID: 989
		private ScheduleHourRange a;

		// Token: 0x040003DE RID: 990
		private string a = global::a.a("");

		// Token: 0x040003DF RID: 991
		private object a;

		// Token: 0x040003E0 RID: 992
		internal WorkingHourExceptionCollection a;
	}
}
