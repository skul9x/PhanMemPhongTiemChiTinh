using System;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Data;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200005A RID: 90
	public class TimeLineStoredFilterCollection : JanusStoredFilterCollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x000321AB File Offset: 0x000303AB
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060008A2 RID: 2210 RVA: 0x000321AE File Offset: 0x000303AE
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x000321B1 File Offset: 0x000303B1
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛ");
			}
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x000321C0 File Offset: 0x000303C0
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛ") + num])
			{
				TimeLineStoredFilter timeLineStoredFilter = new TimeLineStoredFilter();
				base.List.Add(timeLineStoredFilter);
				num++;
				propertyValue.DeserializeObject(timeLineStoredFilter);
			}
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x0003222C File Offset: 0x0003042C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				TimeLineStoredFilter value = (TimeLineStoredFilter)obj;
				info.AddValue(global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛ") + num, value);
				num++;
			}
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x0003229C File Offset: 0x0003049C
		internal TimeLineStoredFilterCollection(JNSK table) : base(table)
		{
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x000322A5 File Offset: 0x000304A5
		private JNSK a()
		{
			return base.BaseTable as JNSK;
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x000322B4 File Offset: 0x000304B4
		internal TimeLine a()
		{
			JNSK jnsk = this.a();
			if (jnsk != null)
			{
				return jnsk.a();
			}
			return null;
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x000322D3 File Offset: 0x000304D3
		public int IndexOf(TimeLineStoredFilter storedFilter)
		{
			return base.BaseIndexOf(storedFilter);
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x000322DC File Offset: 0x000304DC
		public void Add(TimeLineStoredFilter storedFilter)
		{
			base.BaseAdd(storedFilter);
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x000322E8 File Offset: 0x000304E8
		public void AddRange(TimeLineStoredFilter[] storedFilters)
		{
			foreach (TimeLineStoredFilter storedFilter in storedFilters)
			{
				base.BaseAdd(storedFilter);
			}
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00032311 File Offset: 0x00030511
		public void Remove(TimeLineStoredFilter storedFilter)
		{
			base.BaseRemove(storedFilter);
		}

		// Token: 0x170001CD RID: 461
		public TimeLineStoredFilter this[int index]
		{
			get
			{
				return (TimeLineStoredFilter)base.BaseGet(index);
			}
		}

		// Token: 0x170001CE RID: 462
		public TimeLineStoredFilter this[string key]
		{
			get
			{
				TimeLineStoredFilter timeLineStoredFilter = (TimeLineStoredFilter)base.BaseGet(key);
				if (timeLineStoredFilter == null)
				{
					throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
				}
				return timeLineStoredFilter;
			}
		}
	}
}
