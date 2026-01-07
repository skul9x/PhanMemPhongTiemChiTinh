using System;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Data;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200000A RID: 10
	public class TimeLineGroupCollection : JanusGroupCollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600033F RID: 831 RVA: 0x0001BD89 File Offset: 0x00019F89
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0001BD8C File Offset: 0x00019F8C
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000341 RID: 833 RVA: 0x0001BD8F File Offset: 0x00019F8F
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒰᓛᓘᓞᓙ");
			}
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0001BD9C File Offset: 0x00019F9C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒰᓛᓘᓞᓙ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒰᓛᓘᓞᓙ") + num])
			{
				TimeLineGroup timeLineGroup = new TimeLineGroup();
				timeLineGroup.a = this;
				propertyValue.DeserializeObject(timeLineGroup);
				timeLineGroup.a = null;
				base.BaseAdd(timeLineGroup);
				num++;
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0001BE10 File Offset: 0x0001A010
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				TimeLineGroup value = (TimeLineGroup)obj;
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙ") + num, value);
				num++;
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0001BE80 File Offset: 0x0001A080
		internal TimeLineGroupCollection(JNSK table) : base(table)
		{
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0001BE89 File Offset: 0x0001A089
		internal TimeLine a()
		{
			return ((JNSK)base.BaseTable).a();
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0001BE9B File Offset: 0x0001A09B
		public void Add(TimeLineGroup group)
		{
			base.BaseAdd(group);
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0001BEA8 File Offset: 0x0001A0A8
		public void AddRange(TimeLineGroup[] groups)
		{
			for (int i = 0; i < groups.Length; i++)
			{
				base.BaseAdd(groups[i]);
			}
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0001BECD File Offset: 0x0001A0CD
		public void Insert(int index, TimeLineGroup group)
		{
			base.BaseInsert(index, group);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0001BED7 File Offset: 0x0001A0D7
		public void Remove(TimeLineGroup group)
		{
			base.BaseRemove(group);
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0001BEE0 File Offset: 0x0001A0E0
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0001BEE9 File Offset: 0x0001A0E9
		public bool Contains(TimeLineGroup group)
		{
			return base.BaseContains(group);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0001BEF4 File Offset: 0x0001A0F4
		public bool Contains(TimeLineField field)
		{
			foreach (object obj in this)
			{
				TimeLineGroup timeLineGroup = (TimeLineGroup)obj;
				if (timeLineGroup.Field != null && timeLineGroup.Field == field)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x170000A8 RID: 168
		public TimeLineGroup this[int index]
		{
			get
			{
				return (TimeLineGroup)base.BaseGet(index);
			}
		}

		// Token: 0x170000A9 RID: 169
		public TimeLineGroup this[string key]
		{
			get
			{
				foreach (object obj in base.List)
				{
					TimeLineGroup timeLineGroup = (TimeLineGroup)obj;
					if (timeLineGroup.Key == key)
					{
						return timeLineGroup;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓒᓗᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}
	}
}
