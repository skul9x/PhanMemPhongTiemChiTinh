using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200002E RID: 46
	public class ScheduleFormatConditionCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x000422DB File Offset: 0x000404DB
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x000422DE File Offset: 0x000404DE
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x000422E4 File Offset: 0x000404E4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num])
			{
				ScheduleFormatCondition scheduleFormatCondition = new ScheduleFormatCondition();
				base.InnerList.Add(scheduleFormatCondition);
				scheduleFormatCondition.a = this;
				scheduleFormatCondition.a = num;
				num++;
				propertyValue.DeserializeObject(scheduleFormatCondition);
			}
			this.a();
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x00042364 File Offset: 0x00040564
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				ScheduleFormatCondition value = (ScheduleFormatCondition)obj;
				info.AddValue(global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num, value);
				num++;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x000423D4 File Offset: 0x000405D4
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗ");
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060007C6 RID: 1990 RVA: 0x000423E0 File Offset: 0x000405E0
		public Schedule Schedule
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x060007C7 RID: 1991 RVA: 0x000423E8 File Offset: 0x000405E8
		internal ScheduleFormatConditionCollection(Schedule schedule)
		{
			this.a = schedule;
		}

		// Token: 0x060007C8 RID: 1992 RVA: 0x000423F7 File Offset: 0x000405F7
		public void Add(ScheduleFormatCondition formatCondition)
		{
			formatCondition.a = this;
			formatCondition.a = base.List.Count;
			base.List.Add(formatCondition);
			this.a();
		}

		// Token: 0x060007C9 RID: 1993 RVA: 0x00042424 File Offset: 0x00040624
		public bool Contains(ScheduleFormatCondition condition)
		{
			return base.List.Contains(condition);
		}

		// Token: 0x060007CA RID: 1994 RVA: 0x00042434 File Offset: 0x00040634
		public bool Contains(string conditionKey)
		{
			foreach (object obj in this)
			{
				ScheduleFormatCondition scheduleFormatCondition = (ScheduleFormatCondition)obj;
				if (string.Compare(scheduleFormatCondition.Key, conditionKey, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060007CB RID: 1995 RVA: 0x00042498 File Offset: 0x00040698
		public int IndexOf(ScheduleFormatCondition condition)
		{
			return base.List.IndexOf(condition);
		}

		// Token: 0x060007CC RID: 1996 RVA: 0x000424A6 File Offset: 0x000406A6
		public void Remove(ScheduleFormatCondition condition)
		{
			base.List.Remove(condition);
		}

		// Token: 0x060007CD RID: 1997 RVA: 0x000424B4 File Offset: 0x000406B4
		public void AddRange(ScheduleFormatCondition[] conditions)
		{
			for (int i = 0; i < conditions.Length; i++)
			{
				if (conditions[i] != null)
				{
					conditions[i].a = base.List.Count;
					conditions[i].a = this;
					base.List.Add(conditions[i]);
				}
			}
			this.a();
		}

		// Token: 0x17000168 RID: 360
		public ScheduleFormatCondition this[int index]
		{
			get
			{
				return (ScheduleFormatCondition)base.List[index];
			}
		}

		// Token: 0x17000169 RID: 361
		public ScheduleFormatCondition this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					ScheduleFormatCondition scheduleFormatCondition = (ScheduleFormatCondition)obj;
					if (string.Compare(scheduleFormatCondition.Key, key, true) == 0)
					{
						return scheduleFormatCondition;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x060007D0 RID: 2000 RVA: 0x0004259C File Offset: 0x0004079C
		internal void a()
		{
			this.a.Invalidate();
		}

		// Token: 0x060007D1 RID: 2001 RVA: 0x000425AC File Offset: 0x000407AC
		protected override void OnClearComplete()
		{
			foreach (object obj in base.List)
			{
				ScheduleFormatCondition scheduleFormatCondition = (ScheduleFormatCondition)obj;
				scheduleFormatCondition.a = -1;
				scheduleFormatCondition.a = null;
			}
			this.a();
		}

		// Token: 0x060007D2 RID: 2002 RVA: 0x00042614 File Offset: 0x00040814
		protected override void OnRemoveComplete(int index, object value)
		{
			this.b();
			this.a();
		}

		// Token: 0x060007D3 RID: 2003 RVA: 0x00042624 File Offset: 0x00040824
		private void b()
		{
			for (int i = 0; i < base.Count; i++)
			{
				this[i].a = i;
			}
		}

		// Token: 0x060007D4 RID: 2004 RVA: 0x0004264F File Offset: 0x0004084F
		protected override void OnInsertComplete(int index, object value)
		{
			this.a();
		}

		// Token: 0x04000360 RID: 864
		internal Schedule a;
	}
}
