using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Windows.Common.Layouts;
using Janus.Windows.Schedule.Design;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000032 RID: 50
	[TypeConverter(typeof(ScheduleFilterConditionConverter))]
	public class ScheduleFilterCondition : ICloneable, IJanusXmlLayoutsSupport, IFilterCondition
	{
		// Token: 0x1700016B RID: 363
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x00042657 File Offset: 0x00040857
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x0004265F File Offset: 0x0004085F
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x00042662 File Offset: 0x00040862
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x00042668 File Offset: 0x00040868
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒷᓎᓐᓊᓝᓒᓘᓗ"), typeof(bool), false);
			this.a = (ConditionOperator)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᒸᓙᓎᓛᓊᓝᓘᓛ"), typeof(ConditionOperator), ConditionOperator.Equal);
			this.a = (LogicalOperator)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒵᓘᓐᓒᓌᓊᓕᒸᓙᓎᓛᓊᓝᓘᓛ"), typeof(LogicalOperator), LogicalOperator.None);
			if (this.a != null && this.a.Schedule != null)
			{
				int num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡ"), typeof(int), -1);
				if (num != -1)
				{
					this.a = this.a.Schedule.Fields[num];
				}
				num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡᒚ"), typeof(int), -1);
				if (num != -1)
				{
					this.b = this.a.Schedule.Fields[num];
				}
				num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡᒛ"), typeof(int), -1);
				if (num != -1)
				{
					this.c = this.a.Schedule.Fields[num];
				}
			}
			string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒚ"), typeof(string), null);
			string text2 = global::a.a("");
			if (text != null)
			{
				text2 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒿᓊᓕᓞᓎᒚ"), typeof(string), null);
				if (text2 == null)
				{
					this.a = text;
				}
				else
				{
					try
					{
						this.a = PropertyValue.ConvertValue(text, Type.GetType(text2));
					}
					catch
					{
						this.a = text;
					}
				}
			}
			text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒛ"), typeof(string), null);
			if (text != null)
			{
				text2 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒿᓊᓕᓞᓎᒛ"), typeof(string), null);
				if (text2 == null)
				{
					this.b = text;
				}
				else
				{
					try
					{
						this.b = PropertyValue.ConvertValue(text, Type.GetType(text2));
					}
					catch
					{
						this.b = text;
					}
				}
			}
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			info.DeserializeObject(global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜ"), this.b);
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x00042930 File Offset: 0x00040B30
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a)
			{
				info.AddValue(global::a.a("ᒷᓎᓐᓊᓝᓒᓘᓗ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡ"), this.a.Index);
			}
			if (this.a != ConditionOperator.Equal)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᒸᓙᓎᓛᓊᓝᓘᓛ"), this.a);
			}
			if (this.a != LogicalOperator.None)
			{
				info.AddValue(global::a.a("ᒵᓘᓐᓒᓌᓊᓕᒸᓙᓎᓛᓊᓝᓘᓛ"), this.a);
			}
			if (this.a != null)
			{
				if (!(this.a is string))
				{
					info.AddValue(global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒿᓊᓕᓞᓎᒚ"), this.a.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒚ"), this.a);
			}
			if (this.b != null)
			{
				if (!(this.b is string))
				{
					info.AddValue(global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒿᓊᓕᓞᓎᒛ"), this.b.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒛ"), this.b);
			}
			if (this.b != null)
			{
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡᒚ"), this.b.a);
			}
			if (this.c != null)
			{
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡᒛ"), this.c.a);
			}
			if (this.b.Count > 0)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜ"), this.b);
			}
			if (this.b != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.b);
			}
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x00042B05 File Offset: 0x00040D05
		public ScheduleFilterCondition() : this(null, ConditionOperator.Equal, null, null)
		{
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x00042B11 File Offset: 0x00040D11
		public ScheduleFilterCondition(ScheduleField field, ConditionOperator conditionOperator, object value1) : this(field, conditionOperator, value1, null)
		{
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x00042B20 File Offset: 0x00040D20
		public ScheduleFilterCondition(ScheduleField field, ConditionOperator conditionOperator, object value1, object value2)
		{
			this.a = field;
			this.a = conditionOperator;
			if (value1 is ScheduleField)
			{
				this.b = (ScheduleField)value1;
			}
			else
			{
				this.a = value1;
			}
			if (value2 is ScheduleField)
			{
				this.c = (ScheduleField)value2;
			}
			else
			{
				this.b = value2;
			}
			this.b = new ScheduleFilterConditionCollection(this);
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x00042B9C File Offset: 0x00040D9C
		internal bool a(ScheduleField A_1)
		{
			if (this.a == A_1)
			{
				return true;
			}
			foreach (object obj in ((IEnumerable)this.Conditions))
			{
				ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)obj;
				if (scheduleFilterCondition.a(A_1))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x00042C0C File Offset: 0x00040E0C
		public Schedule Schedule
		{
			get
			{
				Schedule schedule;
				if (this.a != null)
				{
					schedule = this.a.a().Schedule;
				}
				else if (this.a == null)
				{
					schedule = null;
				}
				else
				{
					schedule = this.a.Schedule;
				}
				if (schedule == null && this.a != null)
				{
					return this.a.Schedule;
				}
				return schedule;
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x00042C64 File Offset: 0x00040E64
		// (set) Token: 0x060007E1 RID: 2017 RVA: 0x00042C6C File Offset: 0x00040E6C
		[Description("Indicates the operator used for comparison.")]
		[DefaultValue(ConditionOperator.Equal)]
		public ConditionOperator ConditionOperator
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != null)
				{
					throw new InvalidOperationException(ScheduleFilterCondition.a);
				}
				if (value != this.a)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x00042C91 File Offset: 0x00040E91
		// (set) Token: 0x060007E3 RID: 2019 RVA: 0x00042C99 File Offset: 0x00040E99
		[Description("The ScheduleField to compare the value(s).")]
		[DefaultValue(null)]
		[Editor(typeof(FieldEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(FieldConverter))]
		public ScheduleField Field
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != null)
				{
					throw new InvalidOperationException(ScheduleFilterCondition.a);
				}
				if (value != this.a)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x00042CBE File Offset: 0x00040EBE
		// (set) Token: 0x060007E5 RID: 2021 RVA: 0x00042CC6 File Offset: 0x00040EC6
		[Description("The object value to compare")]
		[TypeConverter(typeof(StringConverter))]
		[DefaultValue(null)]
		public object Value1
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != null)
				{
					throw new InvalidOperationException(ScheduleFilterCondition.a);
				}
				if (value != this.a)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x00042CEB File Offset: 0x00040EEB
		// (set) Token: 0x060007E7 RID: 2023 RVA: 0x00042CF3 File Offset: 0x00040EF3
		[DefaultValue(null)]
		[Description("The object value to compare when the condition operator requires two values.")]
		[TypeConverter(typeof(StringConverter))]
		public object Value2
		{
			get
			{
				return this.b;
			}
			set
			{
				if (this.a != null)
				{
					throw new InvalidOperationException(ScheduleFilterCondition.a);
				}
				if (value != this.b)
				{
					this.b = value;
				}
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x00042D18 File Offset: 0x00040F18
		// (set) Token: 0x060007E9 RID: 2025 RVA: 0x00042D20 File Offset: 0x00040F20
		[Description("The ScheduleField object that has the value to compare.")]
		[DefaultValue(null)]
		public ScheduleField ValueField1
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060007EA RID: 2026 RVA: 0x00042D29 File Offset: 0x00040F29
		// (set) Token: 0x060007EB RID: 2027 RVA: 0x00042D31 File Offset: 0x00040F31
		[Description("The ScheduleField object that has the value to compare when the condition operator requires two values.")]
		[DefaultValue(null)]
		public ScheduleField ValueField2
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00042D3A File Offset: 0x00040F3A
		internal bool a(ScheduleAppointment A_1)
		{
			return this.c(A_1);
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x00042D43 File Offset: 0x00040F43
		public override string ToString()
		{
			return this.a();
		}

		// Token: 0x060007EE RID: 2030 RVA: 0x00042D4C File Offset: 0x00040F4C
		private string a()
		{
			if (this.IsComposite)
			{
				string text = global::a.a("ᒑ");
				if (!this.a())
				{
					text += this.b();
				}
				foreach (object obj in ((IEnumerable)this.b))
				{
					ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)obj;
					if (this.b.IndexOf(scheduleFilterCondition) != 0 || !this.a())
					{
						if (scheduleFilterCondition.a == LogicalOperator.And)
						{
							text += global::a.a("ᒉᒪᓗᓍᒉ");
						}
						else if (scheduleFilterCondition.a == LogicalOperator.Xor)
						{
							text += global::a.a("ᒉᓁᓘᓛᒉ");
						}
						else if (scheduleFilterCondition.a == LogicalOperator.Or)
						{
							text += global::a.a("ᒉᒸᓛᒉ");
						}
					}
					text += scheduleFilterCondition.a();
				}
				text += global::a.a("ᒒ");
				return text;
			}
			return this.b();
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060007EF RID: 2031 RVA: 0x00042E60 File Offset: 0x00041060
		// (set) Token: 0x060007F0 RID: 2032 RVA: 0x00042E68 File Offset: 0x00041068
		[DefaultValue(false)]
		public bool Negation
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != null)
				{
					throw new InvalidOperationException(ScheduleFilterCondition.a);
				}
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060007F1 RID: 2033 RVA: 0x00042E8D File Offset: 0x0004108D
		// (set) Token: 0x060007F2 RID: 2034 RVA: 0x00042E95 File Offset: 0x00041095
		[DefaultValue("")]
		[Description("The key used to identify this object in a colletion.")]
		public string Key
		{
			get
			{
				return this.b;
			}
			set
			{
				this.b = value;
			}
		}

		// Token: 0x060007F3 RID: 2035 RVA: 0x00042EA0 File Offset: 0x000410A0
		private string b()
		{
			if (!this.a())
			{
				string text;
				if (this.a == null)
				{
					text = global::a.a("ᒑᓗᓞᓕᓕᒒ");
				}
				else if (this.a.Key == global::a.a(""))
				{
					text = this.a.a.ToString();
				}
				else
				{
					text = this.a.Key;
				}
				string text2 = string.Concat(new string[]
				{
					global::a.a("ᒑᓄ"),
					text,
					global::a.a("ᓆᒉ"),
					this.a(this.a),
					global::a.a("ᒉ")
				});
				if (this.b == null)
				{
					text2 += PropertyValue.ConvertObjectToString(this.a);
				}
				else
				{
					if (this.b.Key == global::a.a(""))
					{
						text = this.b.a.ToString();
					}
					else
					{
						text = this.b.Key;
					}
					text2 = text2 + global::a.a("ᓄ") + text + global::a.a("ᓆ");
				}
				if (this.a == ConditionOperator.Between || this.a == ConditionOperator.NotBetween)
				{
					if (this.c != null)
					{
						if (this.c.Key == global::a.a(""))
						{
							text = this.c.a.ToString();
						}
						else
						{
							text = this.c.Key;
						}
						text2 = text2 + global::a.a("ᒉᒪᓗᓍᒉᓄ") + text + global::a.a("ᓆ");
					}
					else
					{
						text2 = text2 + global::a.a("ᒉᒪᓗᓍᒉ") + PropertyValue.ConvertObjectToString(this.b);
					}
				}
				text2 += global::a.a("ᒒ");
				if (this.a)
				{
					text2 = global::a.a("ᒑᒷᓘᓝᒉ") + text2 + global::a.a("ᒒ");
				}
				return text2;
			}
			if (this.a)
			{
				return global::a.a("ᒑᒯᓊᓕᓜᓎᒒ");
			}
			return global::a.a("ᒑᒮᓖᓙᓝᓢᒒ");
		}

		// Token: 0x060007F4 RID: 2036 RVA: 0x000430A4 File Offset: 0x000412A4
		internal string a(ScheduleFilterCondition A_1, ref bool A_2)
		{
			if (A_2 || this == A_1)
			{
				A_2 = true;
				return global::a.a("");
			}
			A_2 = false;
			if (!this.IsComposite)
			{
				return this.b();
			}
			string text = global::a.a("ᒑ");
			if (!this.a())
			{
				text += this.b();
			}
			foreach (object obj in ((IEnumerable)this.b))
			{
				ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)obj;
				if (this.b.IndexOf(scheduleFilterCondition) != 0 || !this.a())
				{
					if (scheduleFilterCondition.a == LogicalOperator.And)
					{
						text += global::a.a("ᒉᒪᓗᓍᒉ");
					}
					else if (scheduleFilterCondition.a == LogicalOperator.Xor)
					{
						text += global::a.a("ᒉᓁᓘᓛᒉ");
					}
					else if (scheduleFilterCondition.a == LogicalOperator.Or)
					{
						text += global::a.a("ᒉᒸᓛᒉ");
					}
				}
				text += scheduleFilterCondition.a(A_1, ref A_2);
				if (A_2)
				{
					break;
				}
			}
			if (!A_2)
			{
				text += global::a.a("ᒒ");
			}
			return text;
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060007F5 RID: 2037 RVA: 0x000431D8 File Offset: 0x000413D8
		public bool IsComposite
		{
			get
			{
				return this.b.Count > 0;
			}
		}

		// Token: 0x060007F6 RID: 2038 RVA: 0x000431E8 File Offset: 0x000413E8
		internal bool a()
		{
			if (this.a != null)
			{
				return false;
			}
			if (this.a != null)
			{
				return false;
			}
			if (this.b != null)
			{
				return false;
			}
			if (this.a != ConditionOperator.Equal)
			{
				return false;
			}
			if (this.a == ConditionOperator.Between || this.a == ConditionOperator.NotBetween)
			{
				if (this.b != null)
				{
					return false;
				}
				if (this.c != null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060007F7 RID: 2039 RVA: 0x00043244 File Offset: 0x00041444
		private string a(ConditionOperator A_1)
		{
			switch (this.a)
			{
			case ConditionOperator.Equal:
				return global::a.a("ᒦ");
			case ConditionOperator.NotEqual:
				return global::a.a("ᒥᒧ");
			case ConditionOperator.GreaterThan:
				return global::a.a("ᒧ");
			case ConditionOperator.LessThan:
				return global::a.a("ᒥ");
			case ConditionOperator.GreaterThanOrEqualTo:
				return global::a.a("ᒧᒦ");
			case ConditionOperator.LessThanOrEqualTo:
				return global::a.a("ᒥᒦ");
			case ConditionOperator.Between:
				return global::a.a("ᒫᓎᓝᓠᓎᓎᓗ");
			case ConditionOperator.NotBetween:
				return global::a.a("ᒷᓘᓝᒫᓎᓝᓠᓎᓎᓗ");
			case ConditionOperator.Contains:
				return global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓜ");
			case ConditionOperator.NotContains:
				return global::a.a("ᒭᓘᓎᓜᓗᔝᓝᒉᓌᓘᓗᓝᓊᓒᓗ");
			case ConditionOperator.BeginsWith:
				return global::a.a("ᒫᓎᓐᓒᓗᓜᓀᓒᓝᓑ");
			case ConditionOperator.EndsWith:
				return global::a.a("ᒮᓗᓍᓜᓀᓒᓝᓑ");
			case ConditionOperator.IsNull:
				return global::a.a("ᒲᓜᒉᒷᓞᓕᓕ");
			case ConditionOperator.NotIsNull:
				return global::a.a("ᒲᓜᓗᒐᓝᒉᒷᓞᓕᓕ");
			case ConditionOperator.IsEmpty:
				return global::a.a("ᒲᓜᒉᓎᓖᓙᓝᓢ");
			case ConditionOperator.NotIsEmpty:
				return global::a.a("ᒲᓜᓗᒐᓝᒉᓎᓖᓙᓝᓢ");
			default:
				return global::a.a("");
			}
		}

		// Token: 0x060007F8 RID: 2040 RVA: 0x00043360 File Offset: 0x00041560
		private bool b(ScheduleAppointment A_1)
		{
			object dataRow = A_1.DataRow;
			if (this.Schedule == null || this.a == null)
			{
				return true;
			}
			object obj;
			if (A_1.d())
			{
				obj = A_1.GetValue(this.a);
			}
			else
			{
				if (dataRow == null)
				{
					return false;
				}
				obj = this.Schedule.a(A_1, this.a);
			}
			object a_ = this.a;
			object a_2 = this.b;
			if (this.b != null)
			{
				a_ = this.a.a(A_1, this.b);
			}
			if (this.c != null)
			{
				a_2 = this.a.a(A_1, this.c);
			}
			switch (this.a)
			{
			case ConditionOperator.Equal:
				return JNSW.a(obj, a_, null, this.a.CompareIgnoreCase) == 0;
			case ConditionOperator.NotEqual:
				return JNSW.a(obj, a_, null) != 0;
			case ConditionOperator.GreaterThan:
				return JNSW.a(obj, a_, null) > 0;
			case ConditionOperator.LessThan:
				return JNSW.a(obj, a_, null) < 0;
			case ConditionOperator.GreaterThanOrEqualTo:
				return JNSW.a(obj, a_, null) >= 0;
			case ConditionOperator.LessThanOrEqualTo:
				return JNSW.a(obj, a_, null) <= 0;
			case ConditionOperator.Between:
				return JNSW.a(obj, a_, null) >= 0 && JNSW.a(obj, a_2, null) <= 0;
			case ConditionOperator.NotBetween:
				return JNSW.a(obj, a_, null) < 0 || JNSW.a(obj, a_2, null) > 0;
			case ConditionOperator.Contains:
				return JNSW.a(obj, a_);
			case ConditionOperator.NotContains:
				return !JNSW.a(obj, a_);
			case ConditionOperator.BeginsWith:
				return JNSW.c(obj, a_);
			case ConditionOperator.EndsWith:
				return JNSW.b(obj, a_);
			case ConditionOperator.IsNull:
				return obj == null || Convert.IsDBNull(obj);
			case ConditionOperator.NotIsNull:
				return obj != null && !Convert.IsDBNull(obj);
			case ConditionOperator.IsEmpty:
			{
				bool flag = obj == null || Convert.IsDBNull(obj);
				return flag || (obj is string && (string)obj == global::a.a(""));
			}
			case ConditionOperator.NotIsEmpty:
			{
				bool flag = obj == null || Convert.IsDBNull(obj);
				return !flag && (!(obj is string) || !((string)obj == global::a.a("")));
			}
			default:
				return false;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0004358B File Offset: 0x0004178B
		// (set) Token: 0x060007FA RID: 2042 RVA: 0x00043594 File Offset: 0x00041794
		[DefaultValue(LogicalOperator.None)]
		[Description("The logical operator used when the filter condition is composed by two or more conditions.")]
		public LogicalOperator LogicalOperator
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != null)
				{
					throw new InvalidOperationException(ScheduleFilterCondition.a);
				}
				if (!Enum.IsDefined(typeof(LogicalOperator), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value != this.a)
				{
					if (this.a != null && value == LogicalOperator.None)
					{
						throw new ArgumentException(global::a.a("ᒵᓘᓐᓒᓌᓊᓕᒸᓙᓎᓛᓊᓝᓘᓛᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓘᓗᓎᒉᓒᓗᒉᓊᒉᓌᓑᓒᓕᓍᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗᒗ"));
					}
					this.a = value;
				}
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x000435FC File Offset: 0x000417FC
		ScheduleFilterCondition IFilterCondition.FilterCondition
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x000435FF File Offset: 0x000417FF
		public ScheduleFilterConditionCollection Conditions
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x060007FD RID: 2045 RVA: 0x00043607 File Offset: 0x00041807
		private bool b()
		{
			return this.Schedule == null || this.a == null;
		}

		// Token: 0x060007FE RID: 2046 RVA: 0x00043620 File Offset: 0x00041820
		internal bool c(ScheduleAppointment A_1)
		{
			bool flag = this.b(A_1);
			if (this.b.Count == 0)
			{
				return flag;
			}
			bool flag2 = this.b();
			foreach (object obj in ((IEnumerable)this.b))
			{
				ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)obj;
				switch (scheduleFilterCondition.LogicalOperator)
				{
				case LogicalOperator.Or:
					if (flag2)
					{
						flag = scheduleFilterCondition.a(A_1);
					}
					else
					{
						flag = (flag || scheduleFilterCondition.a(A_1));
					}
					break;
				case LogicalOperator.Xor:
					if (flag2)
					{
						flag = scheduleFilterCondition.a(A_1);
					}
					else
					{
						flag ^= scheduleFilterCondition.a(A_1);
					}
					break;
				default:
					if (flag2)
					{
						flag = scheduleFilterCondition.a(A_1);
					}
					else
					{
						flag = (flag && scheduleFilterCondition.a(A_1));
					}
					break;
				}
				flag2 = false;
			}
			if (this.a)
			{
				return !flag;
			}
			return flag;
		}

		// Token: 0x060007FF RID: 2047 RVA: 0x00043714 File Offset: 0x00041914
		internal void a()
		{
			if (this.a != null && this.a.a() != null)
			{
				if (this.a != null)
				{
					this.a = PropertyValue.ConvertValue((string)this.a, this.a.a().PropertyType);
				}
				if (this.b != null)
				{
					this.b = PropertyValue.ConvertValue((string)this.b, this.a.a().PropertyType);
				}
			}
			if (this.b != null)
			{
				foreach (object obj in ((IEnumerable)this.b))
				{
					ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)obj;
					scheduleFilterCondition.a();
				}
			}
		}

		// Token: 0x06000800 RID: 2048 RVA: 0x000437E8 File Offset: 0x000419E8
		public object Clone()
		{
			ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)base.MemberwiseClone();
			scheduleFilterCondition.a = null;
			scheduleFilterCondition.a = null;
			if (this.b != null)
			{
				scheduleFilterCondition.b = (ScheduleFilterConditionCollection)((ICloneable)this.b).Clone();
				scheduleFilterCondition.b.a(scheduleFilterCondition);
			}
			return scheduleFilterCondition;
		}

		// Token: 0x06000801 RID: 2049 RVA: 0x0004383C File Offset: 0x00041A3C
		public ScheduleFilterCondition AddCondition()
		{
			ScheduleFilterCondition scheduleFilterCondition = new ScheduleFilterCondition();
			this.AddCondition(scheduleFilterCondition);
			return scheduleFilterCondition;
		}

		// Token: 0x06000802 RID: 2050 RVA: 0x00043857 File Offset: 0x00041A57
		public void AddCondition(ScheduleFilterCondition condition)
		{
			this.AddCondition(LogicalOperator.None, condition);
		}

		// Token: 0x06000803 RID: 2051 RVA: 0x00043861 File Offset: 0x00041A61
		public void AddCondition(LogicalOperator logicalOperator, ScheduleFilterCondition condition)
		{
			this.b.a(logicalOperator, condition);
		}

		// Token: 0x06000804 RID: 2052 RVA: 0x00043870 File Offset: 0x00041A70
		public void RemoveCondition(ScheduleFilterCondition condition)
		{
			this.b.Remove(condition);
		}

		// Token: 0x06000805 RID: 2053 RVA: 0x0004387E File Offset: 0x00041A7E
		public void RemoveConditionAt(int index)
		{
			this.RemoveCondition(this.b[index]);
		}

		// Token: 0x06000806 RID: 2054 RVA: 0x00043892 File Offset: 0x00041A92
		public void Clear()
		{
			this.a = null;
			this.a = ConditionOperator.Equal;
			this.a = null;
			this.b = null;
			this.b = null;
			this.c = null;
			this.a = false;
			this.b.b();
		}

		// Token: 0x06000807 RID: 2055 RVA: 0x000438D0 File Offset: 0x00041AD0
		internal bool a(Schedule A_1)
		{
			if (A_1 == null)
			{
				return true;
			}
			if (!this.a())
			{
				if (this.a != null && A_1 != this.a.Schedule)
				{
					return false;
				}
				if (this.b != null && this.b.Schedule != A_1)
				{
					return false;
				}
				if ((this.a == ConditionOperator.BeginsWith || this.a == ConditionOperator.NotBetween) && this.c != null && this.c.Schedule != A_1)
				{
					return false;
				}
			}
			if (this.b != null)
			{
				foreach (object obj in ((IEnumerable)this.b))
				{
					ScheduleFilterCondition scheduleFilterCondition = (ScheduleFilterCondition)obj;
					if (!scheduleFilterCondition.a(A_1))
					{
						return false;
					}
				}
				return true;
			}
			return true;
		}

		// Token: 0x04000368 RID: 872
		internal Schedule a;

		// Token: 0x04000369 RID: 873
		internal static string a = global::a.a("ᒯᓒᓕᓝᓎᓛᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗᒉᓙᓛᓘᓙᓎᓛᓝᓒᓎᓜᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓌᓑᓊᓗᓐᓎᓍᒉᓘᓗᓌᓎᒉᓒᓝᒉᓒᓜᒉᓊᓙᓙᓕᓒᓎᓍᒉᓝᓘᒉᓊᒉᒼᓌᓑᓎᓍᓞᓕᓎᒉᓌᓘᓗᓝᓛᓘᓕᒗ");

		// Token: 0x0400036A RID: 874
		internal ScheduleFilterConditionCollection a;

		// Token: 0x0400036B RID: 875
		internal JNSP a;

		// Token: 0x0400036C RID: 876
		private ConditionOperator a;

		// Token: 0x0400036D RID: 877
		private ScheduleField a;

		// Token: 0x0400036E RID: 878
		private object a;

		// Token: 0x0400036F RID: 879
		private object b;

		// Token: 0x04000370 RID: 880
		private ScheduleField b;

		// Token: 0x04000371 RID: 881
		private ScheduleField c;

		// Token: 0x04000372 RID: 882
		private bool a;

		// Token: 0x04000373 RID: 883
		private string b = global::a.a("");

		// Token: 0x04000374 RID: 884
		private LogicalOperator a;

		// Token: 0x04000375 RID: 885
		private ScheduleFilterConditionCollection b;
	}
}
