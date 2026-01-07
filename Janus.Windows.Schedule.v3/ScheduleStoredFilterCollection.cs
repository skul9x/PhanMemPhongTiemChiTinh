using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000047 RID: 71
	public class ScheduleStoredFilterCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x00047A31 File Offset: 0x00045C31
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x00047A34 File Offset: 0x00045C34
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x00047A37 File Offset: 0x00045C37
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛ");
			}
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00047A44 File Offset: 0x00045C44
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛ") + num])
			{
				ScheduleStoredFilter scheduleStoredFilter = new ScheduleStoredFilter();
				base.List.Add(scheduleStoredFilter);
				num++;
				propertyValue.DeserializeObject(scheduleStoredFilter);
			}
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x00047AB0 File Offset: 0x00045CB0
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				ScheduleStoredFilter value = (ScheduleStoredFilter)obj;
				info.AddValue(global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛ") + num, value);
				num++;
			}
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00047B20 File Offset: 0x00045D20
		internal ScheduleStoredFilterCollection(Schedule schedule)
		{
			this.a = schedule;
		}

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x00047B2F File Offset: 0x00045D2F
		public Schedule Schedule
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00047B37 File Offset: 0x00045D37
		public int IndexOf(ScheduleStoredFilter storedFilter)
		{
			return base.List.IndexOf(storedFilter);
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x00047B45 File Offset: 0x00045D45
		public void Add(ScheduleStoredFilter storedFilter)
		{
			base.List.Add(storedFilter);
		}

		// Token: 0x06000919 RID: 2329 RVA: 0x00047B54 File Offset: 0x00045D54
		public void AddRange(ScheduleStoredFilter[] storedFilters)
		{
			foreach (ScheduleStoredFilter value in storedFilters)
			{
				base.List.Add(value);
			}
		}

		// Token: 0x0600091A RID: 2330 RVA: 0x00047B82 File Offset: 0x00045D82
		public void Remove(ScheduleStoredFilter storedFilter)
		{
			base.List.Remove(storedFilter);
		}

		// Token: 0x170001D4 RID: 468
		public ScheduleStoredFilter this[int index]
		{
			get
			{
				return (ScheduleStoredFilter)base.List[index];
			}
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x00047BA3 File Offset: 0x00045DA3
		public bool Contains(ScheduleStoredFilter storedFilter)
		{
			return base.List.Contains(storedFilter);
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x00047BB4 File Offset: 0x00045DB4
		public bool Contains(string storedFilterKey)
		{
			foreach (object obj in this)
			{
				ScheduleStoredFilter scheduleStoredFilter = (ScheduleStoredFilter)obj;
				if (string.Compare(scheduleStoredFilter.Key, storedFilterKey, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x170001D5 RID: 469
		public ScheduleStoredFilter this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					ScheduleStoredFilter scheduleStoredFilter = (ScheduleStoredFilter)obj;
					if (string.Compare(scheduleStoredFilter.Key, key, true) == 0)
					{
						return scheduleStoredFilter;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00047C9C File Offset: 0x00045E9C
		protected override void OnInsert(int index, object value)
		{
			if (!(value is ScheduleStoredFilter))
			{
				throw new ArgumentException();
			}
			if (((ScheduleStoredFilter)value).a() != null)
			{
				throw new InvalidOperationException(global::a.a("ᒯᓒᓕᓝᓎᓛᒉᓊᓕᓛᓎᓊᓍᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓊᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x00047CC9 File Offset: 0x00045EC9
		protected override void OnInsertComplete(int index, object value)
		{
			((ScheduleStoredFilter)value).a(this);
			((ScheduleStoredFilter)value).a = base.List.Count - 1;
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00047CF0 File Offset: 0x00045EF0
		protected override void OnClear()
		{
			bool flag = false;
			foreach (object obj in this)
			{
				ScheduleStoredFilter scheduleStoredFilter = (ScheduleStoredFilter)obj;
				if (scheduleStoredFilter.a() && this.Schedule.FilterCondition == scheduleStoredFilter)
				{
					flag = true;
				}
				scheduleStoredFilter.a(null);
				scheduleStoredFilter.a = -1;
			}
			if (flag)
			{
				this.Schedule.FilterCondition = null;
			}
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00047D74 File Offset: 0x00045F74
		protected override void OnRemoveComplete(int index, object value)
		{
			ScheduleStoredFilter scheduleStoredFilter = (ScheduleStoredFilter)value;
			if (scheduleStoredFilter.a() && this.Schedule.FilterCondition == scheduleStoredFilter)
			{
				this.Schedule.FilterCondition = null;
			}
			scheduleStoredFilter.a(null);
			scheduleStoredFilter.a = -1;
			this.a();
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x00047DC0 File Offset: 0x00045FC0
		private void a()
		{
			for (int i = 0; i < base.Count; i++)
			{
				this[i].a = i;
			}
		}

		// Token: 0x040003E1 RID: 993
		internal Schedule a;
	}
}
