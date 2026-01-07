using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000033 RID: 51
	public class ScheduleFilterConditionCollection : ICollection, IEnumerable, ICloneable, IJanusXmlLayoutsSupport
	{
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x000439B5 File Offset: 0x00041BB5
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x000439B8 File Offset: 0x00041BB8
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x000439BB File Offset: 0x00041BBB
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ");
			}
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x000439C8 File Offset: 0x00041BC8
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num])
			{
				ScheduleFilterCondition scheduleFilterCondition = new ScheduleFilterCondition();
				scheduleFilterCondition.a = this.a.a;
				propertyValue.DeserializeObject(scheduleFilterCondition);
				scheduleFilterCondition.a = null;
				this.a.Add(scheduleFilterCondition);
				scheduleFilterCondition.a = this;
				num++;
			}
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00043A54 File Offset: 0x00041C54
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in ((IEnumerable)this))
			{
				ScheduleFilterCondition value = (ScheduleFilterCondition)obj;
				info.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ") + num, value);
				num++;
			}
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x00043AC4 File Offset: 0x00041CC4
		internal ScheduleFilterConditionCollection(ScheduleFilterCondition condition)
		{
			this.a(condition);
			this.a = new ArrayList();
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x00043ADE File Offset: 0x00041CDE
		public void Remove(ScheduleFilterCondition condition)
		{
			this.a(condition);
			this.a.Remove(condition);
			this.b(condition);
		}

		// Token: 0x1700017E RID: 382
		public ScheduleFilterCondition this[int index]
		{
			get
			{
				return (ScheduleFilterCondition)this.a[index];
			}
			set
			{
				this.a(this.a[index], value);
				this.a[index] = value;
			}
		}

		// Token: 0x1700017F RID: 383
		public ScheduleFilterCondition this[string key]
		{
			get
			{
				foreach (object obj in ((IEnumerable)this))
				{
					ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)obj;
					if (string.Compare(scheduleFilterCondition.Key, key, true) == 0)
					{
						return scheduleFilterCondition;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓒᓗᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x06000813 RID: 2067 RVA: 0x00043BB4 File Offset: 0x00041DB4
		private void a(object A_1, object A_2)
		{
			if (A_2 == null)
			{
				throw new ArgumentNullException();
			}
			if (A_1 != A_2)
			{
				ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)A_2;
				if (scheduleFilterCondition.a != null || scheduleFilterCondition.a != null)
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᓊᓕᓛᓎᓊᓍᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓊᓗᓘᓝᓑᓎᓛᒉᓘᓋᓓᓎᓌᓝᒗ"));
				}
			}
		}

		// Token: 0x06000814 RID: 2068 RVA: 0x00043BF5 File Offset: 0x00041DF5
		internal void a(LogicalOperator A_1, ScheduleFilterCondition A_2)
		{
			A_2.LogicalOperator = A_1;
			this.Add(A_2);
		}

		// Token: 0x06000815 RID: 2069 RVA: 0x00043C05 File Offset: 0x00041E05
		public void Add(ScheduleFilterCondition condition)
		{
			if (condition == null)
			{
				throw new ArgumentNullException();
			}
			if (condition.LogicalOperator == LogicalOperator.None)
			{
				condition.LogicalOperator = LogicalOperator.And;
			}
			this.a(-1, condition);
			this.a.Add(condition);
			this.b(this.Count - 1, condition);
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x00043C43 File Offset: 0x00041E43
		public int IndexOf(ScheduleFilterCondition condition)
		{
			return this.a.IndexOf(condition);
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00043C51 File Offset: 0x00041E51
		internal ScheduleFilterCondition a()
		{
			return this.a;
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x00043C59 File Offset: 0x00041E59
		internal void a(ScheduleFilterCondition A_1)
		{
			this.a = A_1;
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00043C64 File Offset: 0x00041E64
		object ICloneable.Clone()
		{
			ScheduleFilterConditionCollection scheduleFilterConditionCollection = new ScheduleFilterConditionCollection(null);
			foreach (object obj in ((IEnumerable)this))
			{
				ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)obj;
				scheduleFilterConditionCollection.Add((ScheduleFilterCondition)scheduleFilterCondition.Clone());
			}
			return scheduleFilterConditionCollection;
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x00043CCC File Offset: 0x00041ECC
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x0600081B RID: 2075 RVA: 0x00043CDC File Offset: 0x00041EDC
		private void a()
		{
			if (this.a != null && this.a.a != null)
			{
				throw new InvalidOperationException(ScheduleFilterCondition.a);
			}
			foreach (object obj in ((IEnumerable)this))
			{
				ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)obj;
				scheduleFilterCondition.a = null;
			}
		}

		// Token: 0x0600081C RID: 2076 RVA: 0x00043D50 File Offset: 0x00041F50
		internal void b()
		{
			this.a();
			this.a.Clear();
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x00043D64 File Offset: 0x00041F64
		private void a(int A_1, object A_2)
		{
			if (this.a != null && this.a.a != null && this.a.a is Schedule && this.a.Schedule != null && !this.a.Schedule.H)
			{
				throw new InvalidOperationException(ScheduleFilterCondition.a);
			}
			ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)A_2;
			if (scheduleFilterCondition == this.a)
			{
				throw new InvalidOperationException(global::a.a("ᒪᒉᒯᓒᓕᓝᓎᓛᒉᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᓌᓊᓗᒉᓋᓎᒉᓒᓝᓜᒉᓘᓠᓗᒉᓙᓊᓛᓎᓗᓝᒗ"));
			}
			if (scheduleFilterCondition.a != null || scheduleFilterCondition.a != null)
			{
				throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗᒉᓊᓕᓛᓎᓊᓍᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓊᓗᓘᓝᓑᓎᓛᒉᓘᓋᓓᓎᓌᓝᒗ"));
			}
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x00043E02 File Offset: 0x00042002
		private void b(int A_1, object A_2)
		{
			((ScheduleFilterCondition)A_2).a = this;
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x00043E10 File Offset: 0x00042010
		private void a(object A_1)
		{
			if (this.a != null && this.a.a != null)
			{
				throw new InvalidOperationException(ScheduleFilterCondition.a);
			}
		}

		// Token: 0x06000820 RID: 2080 RVA: 0x00043E32 File Offset: 0x00042032
		private void b(object A_1)
		{
			((ScheduleFilterCondition)A_1).a = null;
		}

		// Token: 0x06000821 RID: 2081 RVA: 0x00043E40 File Offset: 0x00042040
		void ICollection.CopyTo(Array array, int arrayIndex)
		{
			this.a.CopyTo(array, arrayIndex);
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x00043E4F File Offset: 0x0004204F
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x00043E5C File Offset: 0x0004205C
		object ICollection.SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x06000824 RID: 2084 RVA: 0x00043E69 File Offset: 0x00042069
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x04000376 RID: 886
		private ArrayList a;

		// Token: 0x04000377 RID: 887
		internal Schedule a;

		// Token: 0x04000378 RID: 888
		private ScheduleFilterCondition a;
	}
}
