using System;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Data;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200005B RID: 91
	public class TimeLineGroupHeaderTotalCollection : JanusGroupTotalCollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x00032366 File Offset: 0x00030566
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x00032369 File Offset: 0x00030569
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x0003236C File Offset: 0x0003056C
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕ");
			}
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x00032378 File Offset: 0x00030578
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕ") + num])
			{
				TimeLineGroupHeaderTotal timeLineGroupHeaderTotal = new TimeLineGroupHeaderTotal();
				base.List.Add(timeLineGroupHeaderTotal);
				timeLineGroupHeaderTotal.a(this);
				propertyValue.DeserializeObject(timeLineGroupHeaderTotal);
				num++;
			}
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x000323EC File Offset: 0x000305EC
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				TimeLineGroupHeaderTotal value = (TimeLineGroupHeaderTotal)obj;
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒱᓎᓊᓍᓎᓛᒽᓘᓝᓊᓕ") + num, value);
				num++;
			}
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x0003245C File Offset: 0x0003065C
		internal TimeLineGroupHeaderTotalCollection(JNSK table) : base(table)
		{
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x00032465 File Offset: 0x00030665
		private JNSK a()
		{
			return base.BaseTable as JNSK;
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x00032474 File Offset: 0x00030674
		public TimeLine TimeLine
		{
			get
			{
				JNSK jnsk = this.a();
				if (jnsk != null)
				{
					return jnsk.a();
				}
				return null;
			}
		}

		// Token: 0x060008B7 RID: 2231 RVA: 0x00032493 File Offset: 0x00030693
		public void Add(TimeLineGroupHeaderTotal groupHeaderTotal)
		{
			base.BaseAdd(groupHeaderTotal);
		}

		// Token: 0x060008B8 RID: 2232 RVA: 0x000324A0 File Offset: 0x000306A0
		public void AddRange(TimeLineGroupHeaderTotal[] groupHeaderTotals)
		{
			for (int i = 0; i < groupHeaderTotals.Length; i++)
			{
				base.BaseAdd(groupHeaderTotals[i]);
			}
		}

		// Token: 0x060008B9 RID: 2233 RVA: 0x000324C5 File Offset: 0x000306C5
		public void Remove(TimeLineGroupHeaderTotal groupTotal)
		{
			base.BaseRemove(groupTotal);
		}

		// Token: 0x170001D3 RID: 467
		public TimeLineGroupHeaderTotal this[int index]
		{
			get
			{
				return (TimeLineGroupHeaderTotal)base.BaseGet(index);
			}
		}

		// Token: 0x170001D4 RID: 468
		public TimeLineGroupHeaderTotal this[string key]
		{
			get
			{
				TimeLineGroupHeaderTotal timeLineGroupHeaderTotal = (TimeLineGroupHeaderTotal)base.BaseGet(key);
				if (timeLineGroupHeaderTotal != null)
				{
					return timeLineGroupHeaderTotal;
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓒᓗᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x060008BC RID: 2236 RVA: 0x0003251A File Offset: 0x0003071A
		public int IndexOf(TimeLineGroupHeaderTotal groupHeaderTotal)
		{
			return base.BaseIndexOf(groupHeaderTotal);
		}
	}
}
