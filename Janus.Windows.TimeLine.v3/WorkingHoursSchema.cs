using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200008E RID: 142
	public class WorkingHoursSchema : IJanusXmlLayoutsSupport
	{
		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x000418D7 File Offset: 0x0003FAD7
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x000418DA File Offset: 0x0003FADA
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x000418DD File Offset: 0x0003FADD
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x000418E0 File Offset: 0x0003FAE0
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			PropertyValue propertyValue = info[global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᓜᒻᓊᓗᓐᓎ")];
			this.a = new TimeLineHourRangeCollection(this.a);
			if (propertyValue != null)
			{
				propertyValue.DeserializeObject(this.a);
			}
			PropertyValue propertyValue2 = info[global::a.a("ᒮᓡᓌᓎᓙᓝᓒᓘᓗᓜ")];
			this.a = new WorkingHourExceptionCollection(this.a);
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.a);
			}
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x00041950 File Offset: 0x0003FB50
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᓀᓘᓛᓔᓒᓗᓐᒱᓘᓞᓛᓜᒻᓊᓗᓐᓎ"), this.a);
			}
			if (this.a.Count > 0)
			{
				info.AddValue(global::a.a("ᒮᓡᓌᓎᓙᓝᓒᓘᓗᓜ"), this.a);
			}
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x000419A5 File Offset: 0x0003FBA5
		internal WorkingHoursSchema(TimeLine timeLine)
		{
			this.a = timeLine;
			this.a = new TimeLineHourRangeCollection(this.a);
			this.a = new WorkingHourExceptionCollection(this.a);
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000AAF RID: 2735 RVA: 0x000419D6 File Offset: 0x0003FBD6
		[Editor(typeof(CollectionEditor), typeof(UITypeEditor))]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Description("Represents the collection of TimeLineHourRange objects used to format the background of the TimeLine control.")]
		public TimeLineHourRangeCollection WorkingHoursRange
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x000419DE File Offset: 0x0003FBDE
		[Description("Represents the collection of TimeLineExceptionDay objects that will follow a different working time.")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[Editor(typeof(CollectionEditor), typeof(UITypeEditor))]
		public WorkingHourExceptionCollection Exceptions
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x000419E8 File Offset: 0x0003FBE8
		internal void a(DateRange A_1, TimeLineHourRangeCollection A_2)
		{
			foreach (object obj in this.a)
			{
				WorkingHourException ex = (WorkingHourException)obj;
				if (ex.DateRange.Start < A_1.End && ex.DateRange.End > A_1.Start && JNSAP.a(A_1, ex.HourRange.DayOfWeek, ex.HourRange))
				{
					A_2.Add(ex.HourRange);
				}
			}
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x00041A9C File Offset: 0x0003FC9C
		internal TimeLineHourRange a(DateRange A_1)
		{
			foreach (object obj in this.a)
			{
				WorkingHourException ex = (WorkingHourException)obj;
				if (ex.DateRange.Start < A_1.End && ex.DateRange.End > A_1.Start && JNSAP.a(A_1, ex.HourRange.DayOfWeek, ex.HourRange))
				{
					return ex.HourRange;
				}
			}
			foreach (object obj2 in this.WorkingHoursRange)
			{
				TimeLineHourRange timeLineHourRange = (TimeLineHourRange)obj2;
				if (timeLineHourRange.RecurrencePattern != null)
				{
					TimeLineHourRange[] occurrences = timeLineHourRange.RecurrencePattern.GetOccurrences(A_1);
					foreach (TimeLineHourRange timeLineHourRange2 in occurrences)
					{
						if (JNSAP.a(A_1, timeLineHourRange2.DayOfWeek, timeLineHourRange2))
						{
							return timeLineHourRange2;
						}
					}
				}
				else if (JNSAP.a(A_1, timeLineHourRange.DayOfWeek, timeLineHourRange))
				{
					return timeLineHourRange;
				}
			}
			return null;
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x00041BFC File Offset: 0x0003FDFC
		internal TimeLineHourRangeCollection a(DateRange A_1)
		{
			TimeLineHourRangeCollection timeLineHourRangeCollection = new TimeLineHourRangeCollection(null);
			this.a(A_1, timeLineHourRangeCollection);
			foreach (object obj in this.WorkingHoursRange)
			{
				TimeLineHourRange timeLineHourRange = (TimeLineHourRange)obj;
				if (timeLineHourRange.RecurrencePattern != null)
				{
					timeLineHourRangeCollection.AddRange(timeLineHourRange.RecurrencePattern.GetOccurrences(A_1));
				}
				else if (JNSAP.a(A_1, timeLineHourRange.DayOfWeek, timeLineHourRange))
				{
					timeLineHourRangeCollection.Add(timeLineHourRange);
				}
			}
			return timeLineHourRangeCollection;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x00041C90 File Offset: 0x0003FE90
		internal void a()
		{
			this.a.Clear();
			this.a.Clear();
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x00041CA8 File Offset: 0x0003FEA8
		internal bool a()
		{
			return this.a.Count > 0 || this.a.Count > 0;
		}

		// Token: 0x040004F5 RID: 1269
		private TimeLine a;

		// Token: 0x040004F6 RID: 1270
		private TimeLineHourRangeCollection a;

		// Token: 0x040004F7 RID: 1271
		private WorkingHourExceptionCollection a;
	}
}
