using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200008F RID: 143
	public class TimeLineHourRangeCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x00041CCB File Offset: 0x0003FECB
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x00041CCE File Offset: 0x0003FECE
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x00041CD1 File Offset: 0x0003FED1
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ");
			}
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x00041CE0 File Offset: 0x0003FEE0
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ") + num])
			{
				TimeLineHourRange timeLineHourRange = new TimeLineHourRange();
				base.InnerList.Add(timeLineHourRange);
				timeLineHourRange.a = this.a;
				timeLineHourRange.a = num;
				num++;
			}
			num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ") + num])
			{
				propertyValue.DeserializeObject(this[num]);
				num++;
			}
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x00041DAC File Offset: 0x0003FFAC
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				TimeLineHourRange value = (TimeLineHourRange)obj;
				info.AddValue(global::a.a("ᒱᓘᓞᓛᒻᓊᓗᓐᓎ") + num, value);
				num++;
			}
		}

		// Token: 0x06000ABB RID: 2747 RVA: 0x00041E1C File Offset: 0x0004001C
		private TimeLineHourRangeCollection()
		{
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x00041E24 File Offset: 0x00040024
		internal TimeLineHourRangeCollection(JNSN owner)
		{
			this.a = owner;
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x00041E33 File Offset: 0x00040033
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

		// Token: 0x06000ABE RID: 2750 RVA: 0x00041E4A File Offset: 0x0004004A
		public void Add(TimeLineHourRange hourRange)
		{
			hourRange.a = this.a;
			base.List.Add(hourRange);
			this.a();
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00041E6C File Offset: 0x0004006C
		public void AddRange(TimeLineHourRange[] hourRanges)
		{
			foreach (TimeLineHourRange timeLineHourRange in hourRanges)
			{
				timeLineHourRange.a = this.a;
				base.List.Add(timeLineHourRange);
			}
			this.a();
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x00041EAC File Offset: 0x000400AC
		public void Remove(TimeLineHourRange hourRange)
		{
			hourRange.a = null;
			base.List.Remove(hourRange);
			this.a();
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x00041EC7 File Offset: 0x000400C7
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.a();
		}

		// Token: 0x17000223 RID: 547
		public TimeLineHourRange this[int index]
		{
			get
			{
				return (TimeLineHourRange)base.List[index];
			}
		}

		// Token: 0x17000224 RID: 548
		public TimeLineHourRange this[string key]
		{
			get
			{
				foreach (object obj in base.List)
				{
					TimeLineHourRange timeLineHourRange = (TimeLineHourRange)obj;
					if (timeLineHourRange.Key == key)
					{
						return timeLineHourRange;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x00041F70 File Offset: 0x00040170
		internal TimeLineFormatStyle a(TimeSpan A_1, TimeLineFormatStyle A_2)
		{
			foreach (object obj in base.List)
			{
				TimeLineHourRange timeLineHourRange = (TimeLineHourRange)obj;
				if (A_1 >= timeLineHourRange.StartTime && A_1 < timeLineHourRange.EndTime)
				{
					return A_2.a(timeLineHourRange.FormatStyle);
				}
			}
			return null;
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x00041FF0 File Offset: 0x000401F0
		internal TimeLineHourRangeCollection a(DayOfWeek A_1)
		{
			TimeLineHourRangeCollection timeLineHourRangeCollection = new TimeLineHourRangeCollection(this.a);
			foreach (object obj in base.List)
			{
				TimeLineHourRange timeLineHourRange = (TimeLineHourRange)obj;
				if ((timeLineHourRange.DayOfWeek & A_1) != (DayOfWeek)0)
				{
					timeLineHourRangeCollection.Add(timeLineHourRange);
				}
			}
			return timeLineHourRangeCollection;
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00042060 File Offset: 0x00040260
		internal void a()
		{
			if (this.TimeLine != null)
			{
				this.TimeLine.Invalidate();
			}
		}

		// Token: 0x040004F8 RID: 1272
		private JNSN a;
	}
}
