using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x0200008D RID: 141
	public class ScheduleAppointmentOwnerCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000CD4 RID: 3284 RVA: 0x0005F624 File Offset: 0x0005D824
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000CD5 RID: 3285 RVA: 0x0005F627 File Offset: 0x0005D827
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000CD6 RID: 3286 RVA: 0x0005F62A File Offset: 0x0005D82A
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒸᓠᓗᓎᓛ");
			}
		}

		// Token: 0x06000CD7 RID: 3287 RVA: 0x0005F638 File Offset: 0x0005D838
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒸᓠᓗᓎᓛ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒸᓠᓗᓎᓛ") + num])
			{
				ScheduleAppointmentOwner scheduleAppointmentOwner = new ScheduleAppointmentOwner();
				base.InnerList.Add(scheduleAppointmentOwner);
				scheduleAppointmentOwner.a = this;
				scheduleAppointmentOwner.b = num;
				num++;
			}
			num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒸᓠᓗᓎᓛ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒸᓠᓗᓎᓛ") + num])
			{
				propertyValue.DeserializeObject(this[num]);
				num++;
			}
		}

		// Token: 0x06000CD8 RID: 3288 RVA: 0x0005F700 File Offset: 0x0005D900
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				ScheduleAppointmentOwner value = (ScheduleAppointmentOwner)obj;
				info.AddValue(global::a.a("ᒸᓠᓗᓎᓛ") + num, value);
				num++;
			}
		}

		// Token: 0x06000CD9 RID: 3289 RVA: 0x0005F770 File Offset: 0x0005D970
		internal ScheduleAppointmentOwnerCollection(Schedule schedule)
		{
			this.a = schedule;
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000CDA RID: 3290 RVA: 0x0005F77F File Offset: 0x0005D97F
		public Schedule Schedule
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000CDB RID: 3291 RVA: 0x0005F788 File Offset: 0x0005D988
		public void Add(object Value, string text)
		{
			ScheduleAppointmentOwner owner = new ScheduleAppointmentOwner(Value, text);
			this.Add(owner);
		}

		// Token: 0x06000CDC RID: 3292 RVA: 0x0005F7A4 File Offset: 0x0005D9A4
		public void Add(object Value, string text, int imageIndex)
		{
			ScheduleAppointmentOwner owner = new ScheduleAppointmentOwner(Value, text, imageIndex);
			this.Add(owner);
		}

		// Token: 0x06000CDD RID: 3293 RVA: 0x0005F7C4 File Offset: 0x0005D9C4
		public void Add(ScheduleAppointmentOwner owner)
		{
			if (owner.a != null)
			{
				string message = global::a.a("");
				if (owner.a == this)
				{
					message = global::a.a("ᒽᓑᓒᓜᒉᓞᓜᓎᓛᒉᓊᓕᓛᓎᓊᓍᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
				}
				else
				{
					message = global::a.a("ᒲᓗᒉᓘᓛᓍᓎᓛᒉᓝᓘᒉᓊᓍᓍᒉᓊᒉᓞᓜᓎᓛᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒕᒉᓢᓘᓞᒉᓖᓞᓜᓝᒉᓏᓒᓛᓜᓝᒉᓛᓎᓖᓘᓟᓎᒉᓒᓝᒉᓏᓛᓘᓖᒉᓒᓝᔝᓜᒉᓌᓞᓛᓛᓎᓗᓝᒉᓙᓊᓛᓎᓗᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
				}
				throw new InvalidOperationException(message);
			}
			this.a(owner.Value);
			owner.a = this;
			owner.b = base.List.Count;
			base.InnerList.Add(owner);
			this.a();
		}

		// Token: 0x06000CDE RID: 3294 RVA: 0x0005F844 File Offset: 0x0005DA44
		public void Insert(int index, ScheduleAppointmentOwner owner)
		{
			if (index > base.List.Count)
			{
				index = base.List.Count;
			}
			if (owner.a != null)
			{
				string message = global::a.a("");
				if (owner.a == this)
				{
					message = global::a.a("ᒽᓑᓒᓜᒉᓞᓜᓎᓛᒉᓊᓕᓛᓎᓊᓍᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
				}
				else
				{
					message = global::a.a("ᒲᓗᒉᓘᓛᓍᓎᓛᒉᓝᓘᒉᓊᓍᓍᒉᓊᒉᓞᓜᓎᓛᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒕᒉᓢᓘᓞᒉᓖᓞᓜᓝᒉᓏᓒᓛᓜᓝᒉᓛᓎᓖᓘᓟᓎᒉᓒᓝᒉᓏᓛᓘᓖᒉᓒᓝᔝᓜᒉᓌᓞᓛᓛᓎᓗᓝᒉᓙᓊᓛᓎᓗᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
				}
				throw new InvalidOperationException(message);
			}
			this.a(owner.Value);
			owner.a = this;
			owner.b = index;
			base.List.Insert(index, owner);
		}

		// Token: 0x06000CDF RID: 3295 RVA: 0x0005F8D0 File Offset: 0x0005DAD0
		public void AddRange(ScheduleAppointmentOwner[] owners)
		{
			foreach (ScheduleAppointmentOwner scheduleAppointmentOwner in owners)
			{
				if (scheduleAppointmentOwner.a != null)
				{
					string message = global::a.a("");
					if (scheduleAppointmentOwner.a == this)
					{
						message = global::a.a("ᒽᓑᓒᓜᒉᓞᓜᓎᓛᒉᓊᓕᓛᓎᓊᓍᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
					}
					else
					{
						message = global::a.a("ᒲᓗᒉᓘᓛᓍᓎᓛᒉᓝᓘᒉᓊᓍᓍᒉᓊᒉᓞᓜᓎᓛᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒕᒉᓢᓘᓞᒉᓖᓞᓜᓝᒉᓏᓒᓛᓜᓝᒉᓛᓎᓖᓘᓟᓎᒉᓒᓝᒉᓏᓛᓘᓖᒉᓒᓝᔝᓜᒉᓌᓞᓛᓛᓎᓗᓝᒉᓙᓊᓛᓎᓗᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
					}
					throw new InvalidOperationException(message);
				}
				this.a(scheduleAppointmentOwner.Value);
				scheduleAppointmentOwner.a = this;
				scheduleAppointmentOwner.b = base.List.Count;
				base.InnerList.Add(scheduleAppointmentOwner);
			}
			this.a();
		}

		// Token: 0x06000CE0 RID: 3296 RVA: 0x0005F961 File Offset: 0x0005DB61
		private void a()
		{
			this.a.h(true);
		}

		// Token: 0x1700026C RID: 620
		public ScheduleAppointmentOwner this[int index]
		{
			get
			{
				return (ScheduleAppointmentOwner)base.List[index];
			}
		}

		// Token: 0x06000CE2 RID: 3298 RVA: 0x0005F982 File Offset: 0x0005DB82
		public bool Contains(ScheduleAppointmentOwner owner)
		{
			return base.List.Contains(owner);
		}

		// Token: 0x06000CE3 RID: 3299 RVA: 0x0005F990 File Offset: 0x0005DB90
		public int IndexOf(ScheduleAppointmentOwner owner)
		{
			return base.List.IndexOf(owner);
		}

		// Token: 0x06000CE4 RID: 3300 RVA: 0x0005F9A0 File Offset: 0x0005DBA0
		public bool Contains(string ownerKey)
		{
			foreach (object obj in this)
			{
				ScheduleAppointmentOwner scheduleAppointmentOwner = (ScheduleAppointmentOwner)obj;
				if (string.Compare(scheduleAppointmentOwner.Key, ownerKey, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x1700026D RID: 621
		public ScheduleAppointmentOwner this[string key]
		{
			get
			{
				foreach (object obj in base.List)
				{
					ScheduleAppointmentOwner scheduleAppointmentOwner = (ScheduleAppointmentOwner)obj;
					if (scheduleAppointmentOwner.Key == key)
					{
						return scheduleAppointmentOwner;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x1700026E RID: 622
		public ScheduleAppointmentOwner this[object value]
		{
			get
			{
				foreach (object obj in base.List)
				{
					ScheduleAppointmentOwner scheduleAppointmentOwner = (ScheduleAppointmentOwner)obj;
					if (scheduleAppointmentOwner.a(value))
					{
						return scheduleAppointmentOwner;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᓝᓑᓊᓝᒉᓟᓊᓕᓞᓎᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗ"));
			}
		}

		// Token: 0x06000CE7 RID: 3303 RVA: 0x0005FAFC File Offset: 0x0005DCFC
		internal ScheduleAppointmentOwner a(object A_1)
		{
			foreach (object obj in base.List)
			{
				ScheduleAppointmentOwner scheduleAppointmentOwner = (ScheduleAppointmentOwner)obj;
				if (scheduleAppointmentOwner.a(A_1))
				{
					return scheduleAppointmentOwner;
				}
			}
			return null;
		}

		// Token: 0x06000CE8 RID: 3304 RVA: 0x0005FB60 File Offset: 0x0005DD60
		protected override void OnInsertComplete(int index, object value)
		{
			this.a();
		}

		// Token: 0x06000CE9 RID: 3305 RVA: 0x0005FB68 File Offset: 0x0005DD68
		protected override void OnRemoveComplete(int index, object value)
		{
			ScheduleAppointmentOwner scheduleAppointmentOwner = (ScheduleAppointmentOwner)value;
			scheduleAppointmentOwner.a = null;
			scheduleAppointmentOwner.b = -1;
			this.a();
			this.b();
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0005FB96 File Offset: 0x0005DD96
		protected override void OnClearComplete()
		{
			this.a();
		}

		// Token: 0x06000CEB RID: 3307 RVA: 0x0005FBA0 File Offset: 0x0005DDA0
		protected override void OnClear()
		{
			foreach (object obj in base.List)
			{
				ScheduleAppointmentOwner scheduleAppointmentOwner = (ScheduleAppointmentOwner)obj;
				scheduleAppointmentOwner.a = null;
				scheduleAppointmentOwner.b = -1;
			}
			base.OnClear();
		}

		// Token: 0x06000CEC RID: 3308 RVA: 0x0005FC08 File Offset: 0x0005DE08
		public void Remove(ScheduleAppointmentOwner owner)
		{
			owner.a = null;
			owner.b = -1;
			base.List.Remove(owner);
		}

		// Token: 0x06000CED RID: 3309 RVA: 0x0005FC24 File Offset: 0x0005DE24
		private void b()
		{
			for (int i = 0; i < base.Count; i++)
			{
				this[i].b = i;
			}
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x0005FC50 File Offset: 0x0005DE50
		internal void a(object A_1)
		{
			foreach (object obj in base.List)
			{
				ScheduleAppointmentOwner scheduleAppointmentOwner = (ScheduleAppointmentOwner)obj;
				if (scheduleAppointmentOwner.Value != null && A_1 != null && scheduleAppointmentOwner.Value.Equals(A_1))
				{
					string message = global::a.a("ᒽᓑᓎᒉᒼᓌᓑᓎᓍᓞᓕᓎᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒸᓠᓗᓎᓛᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓌᓊᓗᒉᓗᓘᓝᒉᓌᓘᓗᓝᓊᓒᓗᒉᓝᓠᓘᒉᓖᓎᓖᓋᓎᓛᓜᒉᓠᓒᓝᓑᒉᓝᓑᓎᒉᓜᓊᓖᓎᒉᓟᓊᓕᓞᓎ");
					try
					{
						message = string.Format(global::a.a("ᒽᓑᓎᒉᓟᓊᓕᓞᓎᒉᓤᒙᓦᒕᒉᓒᓜᒉᓋᓎᓒᓗᓐᒉᓍᓎᓌᓕᓊᓛᓎᓍᒉᓊᓕᓛᓎᓊᓍᓢᒗᒉᒽᓑᓎᒉᒼᓌᓑᓎᓍᓞᓕᓎᒪᓙᓙᓘᓒᓗᓝᓖᓎᓗᓝᒸᓠᓗᓎᓛᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓌᓊᓗᒉᓗᓘᓝᒉᓌᓘᓗᓝᓊᓒᓗᒉᓝᓠᓘᒉᓖᓎᓖᓋᓎᓛᓜᒉᓠᓒᓝᓑᒉᓝᓑᓎᒉᓜᓊᓖᓎᒉᓟᓊᓕᓞᓎ"), A_1.ToString());
					}
					catch
					{
					}
					throw new InvalidOperationException(message);
				}
			}
		}

		// Token: 0x040005FA RID: 1530
		internal Schedule a;
	}
}
