using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.TimeLine.Data;
using Janus.Windows.TimeLine.Design;

namespace Janus.Windows.TimeLine
{
	// Token: 0x02000044 RID: 68
	public class TimeLineFilterCondition : JanusConditionBase, ICloneable, IJanusXmlLayoutsSupport, IFilterCondition
	{
		// Token: 0x1700018E RID: 398
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x0002F23F File Offset: 0x0002D43F
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.Key;
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x0002F247 File Offset: 0x0002D447
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x0002F24A File Offset: 0x0002D44A
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x0002F250 File Offset: 0x0002D450
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.DisableValidation = true;
			this.Negation = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒷᓎᓐᓊᓝᓒᓘᓗ"), typeof(bool), false);
			this.ConditionOperator = (ConditionOperator)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᒸᓙᓎᓛᓊᓝᓘᓛ"), typeof(ConditionOperator), ConditionOperator.Equal);
			this.LogicalOperator = (LogicalOperator)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒵᓘᓐᓒᓌᓊᓕᒸᓙᓎᓛᓊᓝᓘᓛ"), typeof(LogicalOperator), LogicalOperator.None);
			this.Enabled = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), typeof(bool), true);
			if (this.a() != null)
			{
				int num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡ"), typeof(int), -1);
				if (num != -1)
				{
					this.Field = this.a().Fields[num];
				}
				num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡᒚ"), typeof(int), -1);
				if (num != -1)
				{
					this.ValueField1 = this.a().Fields[num];
				}
				num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡᒛ"), typeof(int), -1);
				if (num != -1)
				{
					this.ValueField1 = this.a().Fields[num];
				}
			}
			string text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒚ"), typeof(string), null);
			string text2 = global::a.a("");
			if (text != null)
			{
				text2 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒿᓊᓕᓞᓎᒚ"), typeof(string), null);
				if (text2 == null)
				{
					this.Value1 = text;
				}
				else
				{
					try
					{
						this.Value1 = PropertyValue.ConvertValue(text, Type.GetType(text2));
					}
					catch
					{
						this.Value1 = text;
					}
				}
			}
			text = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒛ"), typeof(string), null);
			if (text != null)
			{
				text2 = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒿᓊᓕᓞᓎᒛ"), typeof(string), null);
				if (text2 == null)
				{
					this.Value2 = text;
				}
				else
				{
					try
					{
						this.Value2 = PropertyValue.ConvertValue(text, Type.GetType(text2));
					}
					catch
					{
						this.Value2 = text;
					}
				}
			}
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), global::a.a(""));
			info.DeserializeObject(global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜ"), this.Conditions);
			base.DisableValidation = false;
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x0002F534 File Offset: 0x0002D734
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.Negation)
			{
				info.AddValue(global::a.a("ᒷᓎᓐᓊᓝᓒᓘᓗ"), this.Negation);
			}
			if (this.Field != null)
			{
				info.AddValue(global::a.a("ᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡ"), this.Field.Index);
			}
			if (this.ConditionOperator != ConditionOperator.Equal)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᒸᓙᓎᓛᓊᓝᓘᓛ"), this.ConditionOperator);
			}
			if (this.LogicalOperator != LogicalOperator.None)
			{
				info.AddValue(global::a.a("ᒵᓘᓐᓒᓌᓊᓕᒸᓙᓎᓛᓊᓝᓘᓛ"), this.LogicalOperator);
			}
			if (this.Value1 != null)
			{
				if (!(this.Value1 is string))
				{
					info.AddValue(global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒿᓊᓕᓞᓎᒚ"), this.Value1.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒚ"), this.Value1);
			}
			if (this.Value2 != null)
			{
				if (!(this.Value2 is string))
				{
					info.AddValue(global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎᒿᓊᓕᓞᓎᒛ"), this.Value2.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒛ"), this.Value2);
			}
			if (!this.Enabled)
			{
				info.AddValue(global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), this.Enabled);
			}
			if (this.ValueField1 != null)
			{
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡᒚ"), this.ValueField1.Index);
			}
			if (this.ValueField2 != null)
			{
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒯᓒᓎᓕᓍᒲᓗᓍᓎᓡᒛ"), this.ValueField2.Index);
			}
			if (this.Conditions.Count > 0)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜ"), this.Conditions);
			}
			if (this.b != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.b);
			}
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x0002F72C File Offset: 0x0002D92C
		internal bool a(TimeLineField A_1)
		{
			if (this.Field == A_1)
			{
				return true;
			}
			foreach (object obj in this.Conditions)
			{
				TimeLineFilterCondition timeLineFilterCondition = (TimeLineFilterCondition)obj;
				if (timeLineFilterCondition.a(A_1))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x0002F79C File Offset: 0x0002D99C
		// (set) Token: 0x060007BF RID: 1983 RVA: 0x0002F7A4 File Offset: 0x0002D9A4
		[Description("The key used to identify this object in a colletion.")]
		[DefaultValue("")]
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

		// Token: 0x060007C0 RID: 1984 RVA: 0x0002F7AD File Offset: 0x0002D9AD
		public TimeLineFilterCondition() : this(null, ConditionOperator.Equal, null, null)
		{
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0002F7B9 File Offset: 0x0002D9B9
		public TimeLineFilterCondition(TimeLineField field, ConditionOperator conditionOperator, object value1) : this(field, conditionOperator, value1, null)
		{
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x0002F7C5 File Offset: 0x0002D9C5
		public TimeLineFilterCondition(TimeLineField field, ConditionOperator conditionOperator, object value1, object value2) : base(field, JNSAI.a(conditionOperator), value1, value2)
		{
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0002F7E7 File Offset: 0x0002D9E7
		protected override JanusConditionCollectionBase CreateConditions()
		{
			return new TimeLineFilterConditionCollection(this);
		}

		// Token: 0x060007C4 RID: 1988 RVA: 0x0002F7EF File Offset: 0x0002D9EF
		protected override JanusConditionBase CreateCondition()
		{
			return new TimeLineFilterCondition();
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x0002F7F6 File Offset: 0x0002D9F6
		// (set) Token: 0x060007C6 RID: 1990 RVA: 0x0002F803 File Offset: 0x0002DA03
		[TypeConverter(typeof(FieldConverter))]
		[DefaultValue(null)]
		[Description("The TimeLineField to compare the value(s).")]
		[Editor(typeof(FieldEditor), typeof(UITypeEditor))]
		public TimeLineField Field
		{
			get
			{
				return (TimeLineField)base.BaseField;
			}
			set
			{
				base.BaseField = value;
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x060007C7 RID: 1991 RVA: 0x0002F80C File Offset: 0x0002DA0C
		// (set) Token: 0x060007C8 RID: 1992 RVA: 0x0002F814 File Offset: 0x0002DA14
		[DefaultValue(true)]
		public bool Enabled
		{
			get
			{
				return base.BaseEnabled;
			}
			set
			{
				base.BaseEnabled = value;
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x060007C9 RID: 1993 RVA: 0x0002F81D File Offset: 0x0002DA1D
		// (set) Token: 0x060007CA RID: 1994 RVA: 0x0002F82A File Offset: 0x0002DA2A
		[DefaultValue(null)]
		[Description("The TimeLineField object that has the value to compare.")]
		public TimeLineField ValueField1
		{
			get
			{
				return (TimeLineField)base.BaseValueField1;
			}
			set
			{
				base.BaseValueField1 = value;
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x060007CB RID: 1995 RVA: 0x0002F833 File Offset: 0x0002DA33
		// (set) Token: 0x060007CC RID: 1996 RVA: 0x0002F83B File Offset: 0x0002DA3B
		[Description("Determines whether to apply a negation logical operator to the result of the filter condition.")]
		[DefaultValue(false)]
		public bool Negation
		{
			get
			{
				return base.BaseNegation;
			}
			set
			{
				base.BaseNegation = value;
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060007CD RID: 1997 RVA: 0x0002F844 File Offset: 0x0002DA44
		// (set) Token: 0x060007CE RID: 1998 RVA: 0x0002F851 File Offset: 0x0002DA51
		[DefaultValue(null)]
		[Description("The TimeLineField object that has the value to compare when the condition operator requires two values.")]
		public TimeLineField ValueField2
		{
			get
			{
				return (TimeLineField)base.BaseValueField2;
			}
			set
			{
				base.BaseValueField2 = value;
			}
		}

		// Token: 0x060007CF RID: 1999 RVA: 0x0002F85C File Offset: 0x0002DA5C
		internal TimeLine a()
		{
			JNSK jnsk = base.BaseTable as JNSK;
			if (jnsk != null)
			{
				return jnsk.a();
			}
			return null;
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x0002F880 File Offset: 0x0002DA80
		// (set) Token: 0x060007D1 RID: 2001 RVA: 0x0002F88D File Offset: 0x0002DA8D
		[Description("Indicates the operator used for comparison.")]
		[DefaultValue(ConditionOperator.Equal)]
		public ConditionOperator ConditionOperator
		{
			get
			{
				return JNSAI.a(base.BaseConditionOperator);
			}
			set
			{
				base.BaseConditionOperator = JNSAI.a(value);
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x0002F89B File Offset: 0x0002DA9B
		// (set) Token: 0x060007D3 RID: 2003 RVA: 0x0002F8A8 File Offset: 0x0002DAA8
		[Description("The logical operator used when the filter condition is composed by two or more conditions.")]
		[DefaultValue(LogicalOperator.None)]
		public LogicalOperator LogicalOperator
		{
			get
			{
				return JNSAI.a(base.BaseLogicalOperator);
			}
			set
			{
				base.BaseLogicalOperator = JNSAI.a(value);
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x0002F8B6 File Offset: 0x0002DAB6
		// (set) Token: 0x060007D5 RID: 2005 RVA: 0x0002F8BE File Offset: 0x0002DABE
		[DefaultValue(null)]
		[Description("The object value to compare")]
		[TypeConverter(typeof(StringConverter))]
		public object Value1
		{
			get
			{
				return base.BaseValue1;
			}
			set
			{
				base.BaseValue1 = value;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x0002F8C7 File Offset: 0x0002DAC7
		// (set) Token: 0x060007D7 RID: 2007 RVA: 0x0002F8CF File Offset: 0x0002DACF
		[DefaultValue(null)]
		[TypeConverter(typeof(StringConverter))]
		[Description("The object value to compare when the condition operator requires two values.")]
		public object Value2
		{
			get
			{
				return base.BaseValue2;
			}
			set
			{
				base.BaseValue2 = value;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x0002F8D8 File Offset: 0x0002DAD8
		public TimeLineFilterConditionCollection Conditions
		{
			get
			{
				return (TimeLineFilterConditionCollection)base.BaseConditions;
			}
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0002F8E8 File Offset: 0x0002DAE8
		internal bool a(TimeLine A_1)
		{
			bool result;
			try
			{
				base.BaseValidate((JanusTableBase)A_1.ai().RootTable);
				result = true;
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0002F928 File Offset: 0x0002DB28
		public object Clone()
		{
			return base.BaseClone();
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x0002F930 File Offset: 0x0002DB30
		private string a()
		{
			if (this.IsComposite)
			{
				string text = global::a.a("ᒑ");
				if (!this.a())
				{
					text += this.b();
				}
				foreach (object obj in this.Conditions)
				{
					TimeLineFilterCondition timeLineFilterCondition = (TimeLineFilterCondition)obj;
					if (this.Conditions.IndexOf(timeLineFilterCondition) != 0 || !this.a())
					{
						if (timeLineFilterCondition.LogicalOperator == LogicalOperator.And)
						{
							text += global::a.a("ᒉᒪᓗᓍᒉ");
						}
						else if (timeLineFilterCondition.LogicalOperator == LogicalOperator.Xor)
						{
							text += global::a.a("ᒉᓁᓘᓛᒉ");
						}
						else if (timeLineFilterCondition.LogicalOperator == LogicalOperator.Or)
						{
							text += global::a.a("ᒉᒸᓛᒉ");
						}
					}
					text += timeLineFilterCondition.a();
				}
				text += global::a.a("ᒒ");
				return text;
			}
			return this.b();
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0002FA44 File Offset: 0x0002DC44
		public bool EvaluateItem(TimeLineItem item)
		{
			JanusRow janusRow = item.a;
			return janusRow != null && base.BaseEvaluateRow(janusRow);
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0002FA64 File Offset: 0x0002DC64
		private string b()
		{
			if (!this.a())
			{
				string text;
				if (this.Field == null)
				{
					text = global::a.a("ᒑᓗᓞᓕᓕᒒ");
				}
				else if (this.Field.Key == global::a.a(""))
				{
					text = this.Field.Index.ToString();
				}
				else
				{
					text = this.Field.Key;
				}
				string text2 = string.Concat(new string[]
				{
					global::a.a("ᒑᓄ"),
					text,
					global::a.a("ᓆᒉ"),
					this.a(this.ConditionOperator),
					global::a.a("ᒉ")
				});
				if (this.ValueField1 == null)
				{
					text2 += PropertyValue.ConvertObjectToString(this.Value1);
				}
				else
				{
					if (this.ValueField1.Key == global::a.a(""))
					{
						text = this.ValueField1.Index.ToString();
					}
					else
					{
						text = this.ValueField1.Key;
					}
					text2 = text2 + global::a.a("ᓄ") + text + global::a.a("ᓆ");
				}
				if (this.ConditionOperator == ConditionOperator.Between || this.ConditionOperator == ConditionOperator.NotBetween)
				{
					if (this.ValueField2 != null)
					{
						if (this.ValueField2.Key == global::a.a(""))
						{
							text = this.ValueField2.Index.ToString();
						}
						else
						{
							text = this.ValueField2.Key;
						}
						text2 = text2 + global::a.a("ᒉᒪᓗᓍᒉᓄ") + text + global::a.a("ᓆ");
					}
					else
					{
						text2 = text2 + global::a.a("ᒉᒪᓗᓍᒉ") + PropertyValue.ConvertObjectToString(this.Value2);
					}
				}
				text2 += global::a.a("ᒒ");
				if (this.Negation)
				{
					text2 = global::a.a("ᒑᒷᓘᓝᒉ") + text2 + global::a.a("ᒒ");
				}
				return text2;
			}
			if (this.Negation)
			{
				return global::a.a("ᒑᒯᓊᓕᓜᓎᒒ");
			}
			return global::a.a("ᒑᒮᓖᓙᓝᓢᒒ");
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x0002FC74 File Offset: 0x0002DE74
		internal string a(TimeLineFilterCondition A_1, ref bool A_2)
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
			foreach (object obj in this.Conditions)
			{
				TimeLineFilterCondition timeLineFilterCondition = (TimeLineFilterCondition)obj;
				if (this.Conditions.IndexOf(timeLineFilterCondition) != 0 || !this.a())
				{
					if (timeLineFilterCondition.LogicalOperator == LogicalOperator.And)
					{
						text += global::a.a("ᒉᒪᓗᓍᒉ");
					}
					else if (timeLineFilterCondition.LogicalOperator == LogicalOperator.Xor)
					{
						text += global::a.a("ᒉᓁᓘᓛᒉ");
					}
					else if (timeLineFilterCondition.LogicalOperator == LogicalOperator.Or)
					{
						text += global::a.a("ᒉᒸᓛᒉ");
					}
				}
				text += timeLineFilterCondition.a(A_1, ref A_2);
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

		// Token: 0x060007DF RID: 2015 RVA: 0x0002FDA8 File Offset: 0x0002DFA8
		private string a(ConditionOperator A_1)
		{
			switch (this.ConditionOperator)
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

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x0002FEC1 File Offset: 0x0002E0C1
		TimeLineFilterCondition IFilterCondition.FilterCondition
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060007E1 RID: 2017 RVA: 0x0002FEC4 File Offset: 0x0002E0C4
		public override string ToString()
		{
			return this.a();
		}

		// Token: 0x060007E2 RID: 2018 RVA: 0x0002FECC File Offset: 0x0002E0CC
		public TimeLineFilterCondition AddCondition()
		{
			TimeLineFilterCondition timeLineFilterCondition = new TimeLineFilterCondition();
			this.AddCondition(timeLineFilterCondition);
			return timeLineFilterCondition;
		}

		// Token: 0x060007E3 RID: 2019 RVA: 0x0002FEE7 File Offset: 0x0002E0E7
		public void AddCondition(TimeLineFilterCondition condition)
		{
			this.AddCondition(LogicalOperator.None, condition);
		}

		// Token: 0x060007E4 RID: 2020 RVA: 0x0002FEF1 File Offset: 0x0002E0F1
		public void AddCondition(LogicalOperator logicalOperator, TimeLineFilterCondition condition)
		{
			base.BaseAddCondition(JNSAI.a(logicalOperator), condition);
		}

		// Token: 0x060007E5 RID: 2021 RVA: 0x0002FF00 File Offset: 0x0002E100
		public void RemoveCondition(TimeLineFilterCondition condition)
		{
			base.BaseRemoveCondition(condition);
		}

		// Token: 0x060007E6 RID: 2022 RVA: 0x0002FF09 File Offset: 0x0002E109
		public void RemoveConditionAt(int index)
		{
			base.BaseRemoveConditionAt(index);
		}

		// Token: 0x060007E7 RID: 2023 RVA: 0x0002FF12 File Offset: 0x0002E112
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x060007E8 RID: 2024 RVA: 0x0002FF1A File Offset: 0x0002E11A
		public bool IsComposite
		{
			get
			{
				return base.BaseIsComposite;
			}
		}

		// Token: 0x060007E9 RID: 2025 RVA: 0x0002FF24 File Offset: 0x0002E124
		internal bool a()
		{
			if (this.Field != null)
			{
				return false;
			}
			if (this.Value1 != null)
			{
				return false;
			}
			if (this.ValueField1 != null)
			{
				return false;
			}
			if (this.ConditionOperator != ConditionOperator.Equal)
			{
				return false;
			}
			if (this.ConditionOperator == ConditionOperator.Between || this.ConditionOperator == ConditionOperator.NotBetween)
			{
				if (this.Value2 != null)
				{
					return false;
				}
				if (this.ValueField2 != null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x060007EA RID: 2026 RVA: 0x0002FF80 File Offset: 0x0002E180
		internal void a()
		{
			if (this.Field != null && this.Field.Type != null && this.Field.CompareTarget != FieldCompareTarget.Text)
			{
				if (this.Value1 != null)
				{
					this.Value1 = PropertyValue.ConvertValue((string)this.Value1, this.Field.Type);
				}
				if (this.Value2 != null)
				{
					this.Value2 = PropertyValue.ConvertValue((string)this.Value2, this.Field.Type);
				}
			}
			if (this.Conditions != null)
			{
				foreach (object obj in this.Conditions)
				{
					TimeLineFilterCondition timeLineFilterCondition = (TimeLineFilterCondition)obj;
					timeLineFilterCondition.a();
				}
			}
		}

		// Token: 0x060007EB RID: 2027 RVA: 0x00030058 File Offset: 0x0002E258
		internal TimeLineFilterCondition a()
		{
			if (base.BaseParentCollection != null)
			{
				return ((TimeLineFilterConditionCollection)base.BaseParentCollection).a();
			}
			return null;
		}

		// Token: 0x060007EC RID: 2028 RVA: 0x00030074 File Offset: 0x0002E274
		internal IConditionOwner a()
		{
			return base.BaseOwner;
		}

		// Token: 0x060007ED RID: 2029 RVA: 0x0003007C File Offset: 0x0002E27C
		internal void a(IConditionOwner A_1)
		{
			base.BaseOwner = A_1;
		}

		// Token: 0x0400033B RID: 827
		internal static string a = global::a.a("ᒯᓒᓕᓝᓎᓛᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗᒉᓙᓛᓘᓙᓎᓛᓝᓒᓎᓜᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓌᓑᓊᓗᓐᓎᓍᒉᓘᓗᓌᓎᒉᓒᓝᒉᓒᓜᒉᓊᓙᓙᓕᓒᓎᓍᒉᓝᓘᒉᓊᓗᒉᓘᓋᓓᓎᓌᓝᒗ");

		// Token: 0x0400033C RID: 828
		private string b = global::a.a("");
	}
}
