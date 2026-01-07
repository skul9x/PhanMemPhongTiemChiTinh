using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000038 RID: 56
	public class ScheduleFieldCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x000446A1 File Offset: 0x000428A1
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x000446A4 File Offset: 0x000428A4
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x000446A7 File Offset: 0x000428A7
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒯᓒᓎᓕᓍ");
			}
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x000446B4 File Offset: 0x000428B4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒯᓒᓎᓕᓍ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒯᓒᓎᓕᓍ") + num])
			{
				ScheduleField scheduleField = new ScheduleField();
				base.InnerList.Add(scheduleField);
				scheduleField.a = this;
				scheduleField.a = num;
				num++;
			}
			num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒯᓒᓎᓕᓍ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒯᓒᓎᓕᓍ") + num])
			{
				propertyValue.DeserializeObject(this[num]);
				this.a.a(this[num], FieldEditType.Add);
				num++;
			}
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00044790 File Offset: 0x00042990
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				ScheduleField value = (ScheduleField)obj;
				info.AddValue(global::a.a("ᒯᓒᓎᓕᓍ") + num, value);
				num++;
			}
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00044800 File Offset: 0x00042A00
		internal ScheduleFieldCollection(Schedule schedule)
		{
			this.a = schedule;
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x00044816 File Offset: 0x00042A16
		public Schedule Schedule
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00044820 File Offset: 0x00042A20
		public void Add(ScheduleField field)
		{
			if (field.a != null)
			{
				string message = global::a.a("");
				if (field.a == this)
				{
					message = global::a.a("ᒽᓑᓒᓜᒉᓏᓒᓎᓕᓍᒉᓊᓕᓛᓎᓊᓍᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
				}
				else
				{
					message = global::a.a("ᒲᓗᒉᓘᓛᓍᓎᓛᒉᓝᓘᒉᓊᓍᓍᒉᓊᒉᓏᓒᓎᓕᓍᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒕᒉᓢᓘᓞᒉᓖᓞᓜᓝᒉᓏᓒᓛᓜᓝᒉᓛᓎᓖᓘᓟᓎᒉᓒᓝᒉᓏᓛᓘᓖᒉᓒᓝᔝᓜᒉᓌᓞᓛᓛᓎᓗᓝᒉᓙᓊᓛᓎᓗᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
				}
				throw new InvalidOperationException(message);
			}
			field.a = base.List.Count;
			field.a = this;
			base.List.Add(field);
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00044890 File Offset: 0x00042A90
		public void AddRange(ScheduleField[] fields)
		{
			foreach (ScheduleField scheduleField in fields)
			{
				if (scheduleField.a != null)
				{
					string message = global::a.a("");
					if (scheduleField.a == this)
					{
						message = global::a.a("ᒽᓑᓒᓜᒉᓏᓒᓎᓕᓍᒉᓊᓕᓛᓎᓊᓍᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
					}
					else
					{
						message = global::a.a("ᒲᓗᒉᓘᓛᓍᓎᓛᒉᓝᓘᒉᓊᓍᓍᒉᓊᒉᓏᓒᓎᓕᓍᒉᓝᓘᒉᓝᓑᓒᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒕᒉᓢᓘᓞᒉᓖᓞᓜᓝᒉᓏᓒᓛᓜᓝᒉᓛᓎᓖᓘᓟᓎᒉᓒᓝᒉᓏᓛᓘᓖᒉᓒᓝᔝᓜᒉᓌᓞᓛᓛᓎᓗᓝᒉᓙᓊᓛᓎᓗᓝᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
					}
					throw new InvalidOperationException(message);
				}
				scheduleField.a = base.List.Count;
				scheduleField.a = this;
				base.List.Add(scheduleField);
			}
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x0004490F File Offset: 0x00042B0F
		public void Remove(ScheduleField field)
		{
			if (base.List.Contains(field))
			{
				field.a = null;
				field.a = -1;
				base.List.Remove(field);
			}
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00044939 File Offset: 0x00042B39
		public bool Contains(ScheduleField field)
		{
			return base.List.Contains(field);
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x00044947 File Offset: 0x00042B47
		public int IndexOf(ScheduleField field)
		{
			return base.List.IndexOf(field);
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x00044958 File Offset: 0x00042B58
		public bool Contains(string fieldKey)
		{
			foreach (object obj in this)
			{
				ScheduleField scheduleField = (ScheduleField)obj;
				if (string.Compare(scheduleField.Key, fieldKey, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x000449BC File Offset: 0x00042BBC
		protected override void OnRemoveComplete(int index, object value)
		{
			if (this.a)
			{
				((ScheduleField)value).a = null;
				((ScheduleField)value).a = -1;
				this.a((ScheduleField)value, FieldEditType.Remove);
			}
			this.a();
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x000449F4 File Offset: 0x00042BF4
		private void a()
		{
			for (int i = 0; i < base.Count; i++)
			{
				((ScheduleField)base.InnerList[i]).a = i;
			}
		}

		// Token: 0x06000851 RID: 2129 RVA: 0x00044A29 File Offset: 0x00042C29
		protected override void OnClearComplete()
		{
			if (this.a)
			{
				this.a(null, FieldEditType.Clear);
			}
		}

		// Token: 0x06000852 RID: 2130 RVA: 0x00044A3C File Offset: 0x00042C3C
		protected override void OnClear()
		{
			foreach (object obj in base.List)
			{
				ScheduleField scheduleField = (ScheduleField)obj;
				scheduleField.a = null;
				scheduleField.a = -1;
			}
		}

		// Token: 0x06000853 RID: 2131 RVA: 0x00044A9C File Offset: 0x00042C9C
		protected override void OnInsertComplete(int index, object value)
		{
			if (value.GetType() != typeof(ScheduleField))
			{
				throw new InvalidCastException();
			}
			if (this.a)
			{
				this.a((ScheduleField)value, FieldEditType.Add);
			}
		}

		// Token: 0x17000194 RID: 404
		public ScheduleField this[int index]
		{
			get
			{
				return (ScheduleField)base.List[index];
			}
		}

		// Token: 0x17000195 RID: 405
		public ScheduleField this[string key]
		{
			get
			{
				foreach (object obj in base.List)
				{
					ScheduleField scheduleField = (ScheduleField)obj;
					if (scheduleField.Key == key)
					{
						return scheduleField;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x06000856 RID: 2134 RVA: 0x00044B68 File Offset: 0x00042D68
		internal void a(ScheduleField A_1, FieldEditType A_2)
		{
			if (this.a != null)
			{
				this.a.a(A_1, A_2);
			}
		}

		// Token: 0x04000398 RID: 920
		internal Schedule a;

		// Token: 0x04000399 RID: 921
		private bool a = true;
	}
}
