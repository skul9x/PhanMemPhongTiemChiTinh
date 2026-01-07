using System;
using System.ComponentModel;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Design;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200006F RID: 111
	[TypeConverter(typeof(ExceptionConverter))]
	public class WorkingHourException : JNSN, IJanusXmlLayoutsSupport
	{
		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x000354CF File Offset: 0x000336CF
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000957 RID: 2391 RVA: 0x000354D7 File Offset: 0x000336D7
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x000354DA File Offset: 0x000336DA
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000959 RID: 2393 RVA: 0x000354E0 File Offset: 0x000336E0
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
			this.a = new DateRange(DateTime.MinValue, DateTime.MinValue);
			this.a.Start = (DateTime)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓊᓝᓎᒼᓝᓊᓛᓝ"), typeof(DateTime), DateTime.MinValue);
			this.a.End = (DateTime)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒭᓊᓝᓎᒮᓗᓍ"), typeof(DateTime), DateTime.MinValue);
			PropertyValue propertyValue = info[global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ")];
			this.a = new TimeLineHourRange();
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

		// Token: 0x0600095A RID: 2394 RVA: 0x00035648 File Offset: 0x00033848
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

		// Token: 0x0600095B RID: 2395 RVA: 0x000357C8 File Offset: 0x000339C8
		public WorkingHourException(DateRange dateRange)
		{
			this.a = dateRange;
			DayOfWeek dayOfWeek = DayOfWeek.Sunday | DayOfWeek.Monday | DayOfWeek.Tuesday | DayOfWeek.Wednesday | DayOfWeek.Thursday | DayOfWeek.Friday | DayOfWeek.Saturday;
			this.a = new TimeLineHourRange(dayOfWeek, TimeSpan.Zero, new TimeSpan(24, 0, 0));
			this.a.a = this;
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0003581C File Offset: 0x00033A1C
		public WorkingHourException() : this(new DateRange(DateTime.Today, DateTime.Today.AddDays(1.0)))
		{
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x0003584F File Offset: 0x00033A4F
		// (set) Token: 0x0600095E RID: 2398 RVA: 0x00035857 File Offset: 0x00033A57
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

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x00035866 File Offset: 0x00033A66
		[TypeConverter(typeof(HourRangeConverter))]
		[Description("Represents the object used to format the background of the rows in the TimeLine control.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		public TimeLineHourRange HourRange
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000960 RID: 2400 RVA: 0x0003586E File Offset: 0x00033A6E
		// (set) Token: 0x06000961 RID: 2401 RVA: 0x00035876 File Offset: 0x00033A76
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

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x0003587F File Offset: 0x00033A7F
		[Browsable(false)]
		public object Tag
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x00035887 File Offset: 0x00033A87
		[Browsable(false)]
		public TimeLine TimeLine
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

		// Token: 0x06000964 RID: 2404 RVA: 0x0003589E File Offset: 0x00033A9E
		private void a()
		{
			if (this.a != null)
			{
				this.a.a();
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000965 RID: 2405 RVA: 0x000358B3 File Offset: 0x00033AB3
		TimeLine JNSN.TimeLine
		{
			get
			{
				return this.TimeLine;
			}
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x000358BB File Offset: 0x00033ABB
		void JNSN.InvalidateWorkingTime()
		{
			if (this.TimeLine != null)
			{
				this.TimeLine.Invalidate();
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x000358D0 File Offset: 0x00033AD0
		DateTime JNSN.MinDate
		{
			get
			{
				if (this.TimeLine != null)
				{
					return this.TimeLine.MinDate;
				}
				return DateTime.MinValue.AddMonths(1);
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000968 RID: 2408 RVA: 0x000358FF File Offset: 0x00033AFF
		DayOfWeek JNSN.FirstDayOfWeek
		{
			get
			{
				if (this.a != null && this.a.a != null)
				{
					return this.a.a.FirstDayOfWeek;
				}
				return DayOfWeek.Sunday;
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x00035928 File Offset: 0x00033B28
		DayOfWeek JNSN.WorkWeek
		{
			get
			{
				if (this.a != null && this.a.a != null)
				{
					return this.a.a.WorkWeek;
				}
				return DayOfWeek.Monday | DayOfWeek.Tuesday | DayOfWeek.Wednesday | DayOfWeek.Thursday | DayOfWeek.Friday;
			}
		}

		// Token: 0x040003E8 RID: 1000
		private DateRange a;

		// Token: 0x040003E9 RID: 1001
		private TimeLineHourRange a;

		// Token: 0x040003EA RID: 1002
		private string a = global::a.a("");

		// Token: 0x040003EB RID: 1003
		private object a;

		// Token: 0x040003EC RID: 1004
		internal WorkingHourExceptionCollection a;
	}
}
