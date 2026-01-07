using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000027 RID: 39
	public class ScheduleHourRangeCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000757 RID: 1879 RVA: 0x00040D08 File Offset: 0x0003EF08
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x00040D0B File Offset: 0x0003EF0B
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00040D10 File Offset: 0x0003EF10
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ") + num])
			{
				ScheduleHourRange scheduleHourRange = new ScheduleHourRange();
				base.InnerList.Add(scheduleHourRange);
				scheduleHourRange.a(this.a);
				scheduleHourRange.a = num;
				num++;
			}
			num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ") + num])
			{
				propertyValue.DeserializeObject(this[num]);
				num++;
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00040DDC File Offset: 0x0003EFDC
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				ScheduleHourRange value = (ScheduleHourRange)obj;
				info.AddValue(global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ") + num, value);
				num++;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x00040E4C File Offset: 0x0003F04C
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ");
			}
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x00040E58 File Offset: 0x0003F058
		private ScheduleHourRangeCollection()
		{
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x00040E60 File Offset: 0x0003F060
		internal ScheduleHourRangeCollection(JNSL owner)
		{
			this.a = owner;
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x00040E6F File Offset: 0x0003F06F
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

		// Token: 0x0600075F RID: 1887 RVA: 0x00040E86 File Offset: 0x0003F086
		public void Add(ScheduleHourRange hourRange)
		{
			if (this.a != null)
			{
				hourRange.a(this.a);
			}
			base.List.Add(hourRange);
			this.a();
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x00040EB0 File Offset: 0x0003F0B0
		public void AddRange(ScheduleHourRange[] hourRanges)
		{
			foreach (ScheduleHourRange scheduleHourRange in hourRanges)
			{
				if (this.a != null)
				{
					scheduleHourRange.a(this.a);
				}
				base.List.Add(scheduleHourRange);
			}
			this.a();
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00040EF8 File Offset: 0x0003F0F8
		public void Remove(ScheduleHourRange hourRange)
		{
			hourRange.a(null);
			base.List.Remove(hourRange);
			this.a();
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00040F13 File Offset: 0x0003F113
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.a();
		}

		// Token: 0x17000141 RID: 321
		public ScheduleHourRange this[int index]
		{
			get
			{
				return (ScheduleHourRange)base.List[index];
			}
		}

		// Token: 0x17000142 RID: 322
		public ScheduleHourRange this[string key]
		{
			get
			{
				foreach (object obj in base.List)
				{
					ScheduleHourRange scheduleHourRange = (ScheduleHourRange)obj;
					if (scheduleHourRange.Key == key)
					{
						return scheduleHourRange;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x00040FBC File Offset: 0x0003F1BC
		internal ScheduleFormatStyle a(TimeSpan A_1, bool A_2, ScheduleFormatStyle A_3)
		{
			foreach (object obj in base.List)
			{
				ScheduleHourRange scheduleHourRange = (ScheduleHourRange)obj;
				if (A_1 >= scheduleHourRange.StartTime && A_1 < scheduleHourRange.EndTime)
				{
					if (A_2)
					{
						return A_3.a(scheduleHourRange.AlternatingFormatStyle);
					}
					return A_3.a(scheduleHourRange.FormatStyle);
				}
			}
			return null;
		}

		// Token: 0x06000766 RID: 1894 RVA: 0x00041050 File Offset: 0x0003F250
		internal ScheduleHourRangeCollection a(ScheduleDayOfWeek A_1)
		{
			ScheduleHourRangeCollection scheduleHourRangeCollection = new ScheduleHourRangeCollection(this.a);
			foreach (object obj in base.List)
			{
				ScheduleHourRange scheduleHourRange = (ScheduleHourRange)obj;
				if ((scheduleHourRange.DayOfWeek & A_1) != (ScheduleDayOfWeek)0)
				{
					scheduleHourRangeCollection.Add(scheduleHourRange);
				}
			}
			return scheduleHourRangeCollection;
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x000410C0 File Offset: 0x0003F2C0
		internal void a()
		{
			if (this.a != null)
			{
				this.a.InvalidateHour();
			}
		}

		// Token: 0x0400033C RID: 828
		private JNSL a;
	}
}
