using System;
using System.Collections;
using Janus.Data;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000047 RID: 71
	public class TimeLineFilterConditionCollection : JanusConditionCollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x00030096 File Offset: 0x0002E296
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x060007F0 RID: 2032 RVA: 0x00030099 File Offset: 0x0002E299
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x0003009C File Offset: 0x0002E29C
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ");
			}
		}

		// Token: 0x060007F2 RID: 2034 RVA: 0x000300A8 File Offset: 0x0002E2A8
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num])
			{
				TimeLineFilterCondition timeLineFilterCondition = new TimeLineFilterCondition();
				if (this.owner != null)
				{
					timeLineFilterCondition.a(this.a().a());
				}
				propertyValue.DeserializeObject(timeLineFilterCondition);
				base.BaseAdd(timeLineFilterCondition);
				num++;
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00030128 File Offset: 0x0002E328
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				TimeLineFilterCondition value = (TimeLineFilterCondition)obj;
				info.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num, value);
				num++;
			}
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x00030198 File Offset: 0x0002E398
		internal TimeLineFilterConditionCollection(TimeLineFilterCondition owner) : base(owner)
		{
		}

		// Token: 0x060007F5 RID: 2037 RVA: 0x000301A1 File Offset: 0x0002E3A1
		internal TimeLineFilterCondition a()
		{
			return (TimeLineFilterCondition)this.owner;
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x000301AE File Offset: 0x0002E3AE
		internal void a(TimeLineFilterCondition A_1)
		{
			this.owner = A_1;
		}

		// Token: 0x170001A1 RID: 417
		public TimeLineFilterCondition this[int index]
		{
			get
			{
				return (TimeLineFilterCondition)base.BaseGet(index);
			}
		}

		// Token: 0x170001A2 RID: 418
		public TimeLineFilterCondition this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					TimeLineFilterCondition timeLineFilterCondition = (TimeLineFilterCondition)obj;
					if (string.Compare(timeLineFilterCondition.Key, key, true) == 0)
					{
						return timeLineFilterCondition;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓒᓗᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x060007F9 RID: 2041 RVA: 0x0003024C File Offset: 0x0002E44C
		public int IndexOf(TimeLineFilterCondition condition)
		{
			return ((IList)this).IndexOf(condition);
		}
	}
}
