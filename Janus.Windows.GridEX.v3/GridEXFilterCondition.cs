using System;
using System.Collections;
using System.ComponentModel;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Data;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000D7 RID: 215
	public class GridEXFilterCondition : JanusConditionBase, IJanusXmlLayoutsSupport, IFilterCondition
	{
		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x060015CA RID: 5578 RVA: 0x00087262 File Offset: 0x00085462
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x060015CB RID: 5579 RVA: 0x00087265 File Offset: 0x00085465
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x060015CC RID: 5580 RVA: 0x00087268 File Offset: 0x00085468
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060015CD RID: 5581 RVA: 0x0008726C File Offset: 0x0008546C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.DisableValidation = true;
			this.Negation = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒷᓎᓐᓊᓝᓒᓘᓗ"), typeof(bool), false);
			this.ConditionOperator = (ConditionOperator)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᒸᓙᓎᓛᓊᓝᓘᓛ"), typeof(ConditionOperator), ConditionOperator.Equal);
			this.LogicalOperator = (LogicalOperator)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒵᓘᓐᓒᓌᓊᓕᒸᓙᓎᓛᓊᓝᓘᓛ"), typeof(LogicalOperator), LogicalOperator.None);
			this.Column = this.a(info, global::a.a("ᒬᓘᓕᓞᓖᓗ"));
			GridEXTable gridEXTable = this.a();
			if (gridEXTable != null)
			{
				int num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒬᓘᓕᓞᓖᓗᒲᓗᓍᓎᓡᒚ"), typeof(int), -1);
				if (num != -1)
				{
					this.ValueColumn1 = gridEXTable.Columns[num];
				}
				num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒬᓘᓕᓞᓖᓗᒲᓗᓍᓎᓡᒛ"), typeof(int), -1);
				if (num != -1)
				{
					this.ValueColumn2 = gridEXTable.Columns[num];
				}
			}
			this.Value1 = this.a(info, global::a.a("ᒿᓊᓕᓞᓎᒚ"));
			this.Value2 = this.a(info, global::a.a("ᒿᓊᓕᓞᓎᒛ"));
			base.BaseEnabled = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), typeof(bool), true);
			info.DeserializeObject(global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜ"), this.Conditions);
			this.a();
			base.DisableValidation = false;
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x0008741C File Offset: 0x0008561C
		private object a(JanusLayoutReader A_1, string A_2)
		{
			string text = global::a.a("");
			int num = (int)JanusLayoutReader.GetPropertyValue(A_1, A_2 + global::a.a("ᓈᒬᓘᓞᓗᓝ"), typeof(int), -1);
			if (num > -1)
			{
				object[] array = new object[num];
				int i = 0;
				while (i < array.Length)
				{
					object propertyValue = JanusLayoutReader.GetPropertyValue(A_1, A_2 + global::a.a("ᓈ") + i, typeof(object), null);
					string text2 = null;
					if (propertyValue != null && !(propertyValue is string))
					{
						goto IL_12F;
					}
					text2 = (string)JanusLayoutReader.GetPropertyValue(A_1, A_2 + global::a.a("ᓈ") + i, typeof(string), null);
					if (text2 != null)
					{
						text = (string)JanusLayoutReader.GetPropertyValue(A_1, string.Concat(new object[]
						{
							global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎ"),
							A_2,
							global::a.a("ᓈ"),
							i
						}), typeof(string), null);
						if (text != null)
						{
							try
							{
								array[i] = PropertyValue.ConvertValue(text2, Type.GetType(text));
								goto IL_134;
							}
							catch
							{
								array[i] = text2;
								goto IL_134;
							}
							goto IL_12F;
						}
						array[i] = text2;
					}
					IL_134:
					i++;
					continue;
					IL_12F:
					array[i] = propertyValue;
					goto IL_134;
				}
				return array;
			}
			object propertyValue2 = JanusLayoutReader.GetPropertyValue(A_1, A_2, typeof(object), null);
			string text3 = null;
			if (propertyValue2 == null || propertyValue2 is string)
			{
				text3 = (string)JanusLayoutReader.GetPropertyValue(A_1, A_2, typeof(string), null);
				if (text3 != null)
				{
					text = (string)JanusLayoutReader.GetPropertyValue(A_1, global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎ") + A_2, typeof(string), null);
					if (text == null)
					{
						return text3;
					}
					try
					{
						return PropertyValue.ConvertValue(text3, Type.GetType(text));
					}
					catch
					{
						return text3;
					}
					return propertyValue2;
				}
			}
			return propertyValue2;
		}

		// Token: 0x060015CF RID: 5583 RVA: 0x00087614 File Offset: 0x00085814
		private GridEXColumn a(JanusLayoutReader A_1, string A_2)
		{
			GridEXTable gridEXTable = this.a();
			if (gridEXTable != null)
			{
				int num = (int)JanusLayoutReader.GetPropertyValue(A_1, A_2 + global::a.a("ᓈᒽᓊᓋᓕᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
				if (num != -1)
				{
					GridEXTableCollection gridEXTableCollection = GridEX.n(gridEXTable);
					gridEXTable = gridEXTableCollection[num];
				}
				int num2 = (int)JanusLayoutReader.GetPropertyValue(A_1, A_2 + global::a.a("ᒲᓗᓍᓎᓡ"), typeof(int), -1);
				if (num2 != -1)
				{
					return gridEXTable.Columns[num2];
				}
			}
			return null;
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x000876A8 File Offset: 0x000858A8
		private void a(JanusLayoutWriter A_1, string A_2, GridEXColumn A_3)
		{
			if (A_3 != null)
			{
				if (this.a() != null && this.a().Table != null && this.a().Table != A_3.Table)
				{
					GridEXTable a_ = this.a();
					GridEXTableCollection gridEXTableCollection = GridEX.n(a_);
					int num = gridEXTableCollection.a(A_3.Table);
					A_1.AddValue(A_2 + global::a.a("ᓈᒽᓊᓋᓕᓎᒲᓗᓍᓎᓡ"), num);
				}
				A_1.AddValue(A_2 + global::a.a("ᒲᓗᓍᓎᓡ"), A_3.Index);
			}
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x0008773C File Offset: 0x0008593C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.Negation)
			{
				info.AddValue(global::a.a("ᒷᓎᓐᓊᓝᓒᓘᓗ"), this.Negation);
			}
			this.a(info, global::a.a("ᒬᓘᓕᓞᓖᓗ"), this.Column);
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
				this.a(info, global::a.a("ᒿᓊᓕᓞᓎᒚ"), this.Value1);
			}
			if (this.Value2 != null)
			{
				this.a(info, global::a.a("ᒿᓊᓕᓞᓎᒛ"), this.Value2);
			}
			if (this.ValueColumn1 != null)
			{
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒬᓘᓕᓞᓖᓗᒲᓗᓍᓎᓡᒚ"), this.ValueColumn1.Index);
			}
			if (this.ValueColumn2 != null)
			{
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒬᓘᓕᓞᓖᓗᒲᓗᓍᓎᓡᒛ"), this.ValueColumn2.Index);
			}
			if (this.Conditions.Count > 0)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᓜ"), this.Conditions);
			}
			if (!this.Enabled)
			{
				info.AddValue(global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), this.Enabled);
			}
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x000878A0 File Offset: 0x00085AA0
		private void a(JanusLayoutWriter A_1, string A_2, object A_3)
		{
			if (A_3 is IList)
			{
				IList list = this.Value1 as IList;
				A_1.AddValue(A_2 + global::a.a("ᓈᒬᓘᓞᓗᓝ"), list.Count);
				for (int i = 0; i < list.Count; i++)
				{
					object obj = list[i];
					if (obj != null)
					{
						if (!(obj is string))
						{
							A_1.AddValue(string.Concat(new object[]
							{
								global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎ"),
								A_2,
								global::a.a("ᓈ"),
								i
							}), obj.GetType().FullName);
						}
						A_1.AddValue(A_2 + global::a.a("ᓈ") + i, obj);
					}
				}
				return;
			}
			if (!(A_3 is string))
			{
				A_1.AddValue(global::a.a("ᒽᓢᓙᓎᒷᓊᓖᓎ") + A_2, this.Value1.GetType().FullName);
			}
			A_1.AddValue(A_2, A_3);
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x000879A5 File Offset: 0x00085BA5
		public GridEXFilterCondition() : this(null, ConditionOperator.Equal, null, null)
		{
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x000879B1 File Offset: 0x00085BB1
		public GridEXFilterCondition(GridEXColumn column, ConditionOperator conditionOperator, object value1) : this(column, conditionOperator, value1, null)
		{
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x000879BD File Offset: 0x00085BBD
		public GridEXFilterCondition(GridEXColumn column, ConditionOperator conditionOperator, object value1, object value2) : base(column, JNSDA.a(conditionOperator), value1, value2)
		{
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x000879CF File Offset: 0x00085BCF
		public GridEXFilterCondition Clone()
		{
			return (GridEXFilterCondition)base.BaseClone();
		}

		// Token: 0x060015D7 RID: 5591 RVA: 0x000879DC File Offset: 0x00085BDC
		internal GridEXFilterCondition a()
		{
			if (this.a() != null)
			{
				return this.a().b();
			}
			return null;
		}

		// Token: 0x060015D8 RID: 5592 RVA: 0x000879F3 File Offset: 0x00085BF3
		internal GridEXTable a()
		{
			if (this.a != null)
			{
				return this.a;
			}
			return base.BaseTable as GridEXTable;
		}

		// Token: 0x060015D9 RID: 5593 RVA: 0x00087A0F File Offset: 0x00085C0F
		internal IConditionOwner a()
		{
			return base.BaseOwner;
		}

		// Token: 0x060015DA RID: 5594 RVA: 0x00087A17 File Offset: 0x00085C17
		internal void a(IConditionOwner A_1)
		{
			base.BaseOwner = A_1;
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x060015DB RID: 5595 RVA: 0x00087A20 File Offset: 0x00085C20
		// (set) Token: 0x060015DC RID: 5596 RVA: 0x00087A2D File Offset: 0x00085C2D
		[DefaultValue(ConditionOperator.Equal)]
		public ConditionOperator ConditionOperator
		{
			get
			{
				return JNSDA.a(base.BaseConditionOperator);
			}
			set
			{
				base.BaseConditionOperator = JNSDA.a(value);
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x060015DD RID: 5597 RVA: 0x00087A3B File Offset: 0x00085C3B
		// (set) Token: 0x060015DE RID: 5598 RVA: 0x00087A43 File Offset: 0x00085C43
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

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x060015DF RID: 5599 RVA: 0x00087A4C File Offset: 0x00085C4C
		// (set) Token: 0x060015E0 RID: 5600 RVA: 0x00087A59 File Offset: 0x00085C59
		public GridEXColumn Column
		{
			get
			{
				return (GridEXColumn)base.BaseField;
			}
			set
			{
				base.BaseField = value;
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x060015E1 RID: 5601 RVA: 0x00087A62 File Offset: 0x00085C62
		// (set) Token: 0x060015E2 RID: 5602 RVA: 0x00087A6A File Offset: 0x00085C6A
		[TypeConverter(typeof(StringConverter))]
		[DefaultValue(null)]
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

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x060015E3 RID: 5603 RVA: 0x00087A73 File Offset: 0x00085C73
		// (set) Token: 0x060015E4 RID: 5604 RVA: 0x00087A80 File Offset: 0x00085C80
		[DefaultValue(null)]
		public GridEXColumn ValueColumn1
		{
			get
			{
				return (GridEXColumn)base.BaseValueField1;
			}
			set
			{
				base.BaseValueField1 = value;
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x060015E5 RID: 5605 RVA: 0x00087A89 File Offset: 0x00085C89
		// (set) Token: 0x060015E6 RID: 5606 RVA: 0x00087A96 File Offset: 0x00085C96
		[DefaultValue(null)]
		public GridEXColumn ValueColumn2
		{
			get
			{
				return (GridEXColumn)base.BaseValueField2;
			}
			set
			{
				base.BaseValueField2 = value;
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x060015E7 RID: 5607 RVA: 0x00087A9F File Offset: 0x00085C9F
		// (set) Token: 0x060015E8 RID: 5608 RVA: 0x00087AA7 File Offset: 0x00085CA7
		[DefaultValue(null)]
		[TypeConverter(typeof(StringConverter))]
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

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x060015E9 RID: 5609 RVA: 0x00087AB0 File Offset: 0x00085CB0
		// (set) Token: 0x060015EA RID: 5610 RVA: 0x00087AB8 File Offset: 0x00085CB8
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

		// Token: 0x060015EB RID: 5611 RVA: 0x00087AC1 File Offset: 0x00085CC1
		internal bool a(JanusRow A_1)
		{
			return base.BaseEvaluateRow(A_1);
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x00087ACA File Offset: 0x00085CCA
		public bool EvaluateRow(GridEXRow row)
		{
			return row.RowType == RowType.Record && this.a(row.a());
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x00087AE2 File Offset: 0x00085CE2
		// (set) Token: 0x060015EE RID: 5614 RVA: 0x00087AEF File Offset: 0x00085CEF
		[DefaultValue(LogicalOperator.None)]
		public LogicalOperator LogicalOperator
		{
			get
			{
				return JNSDA.a(base.BaseLogicalOperator);
			}
			set
			{
				base.BaseLogicalOperator = JNSDA.a(value);
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x060015EF RID: 5615 RVA: 0x00087AFD File Offset: 0x00085CFD
		public GridEXFilterConditionCollection Conditions
		{
			get
			{
				return (GridEXFilterConditionCollection)base.BaseConditions;
			}
		}

		// Token: 0x060015F0 RID: 5616 RVA: 0x00087B0A File Offset: 0x00085D0A
		internal void a(GridEXTable A_1)
		{
			base.BaseValidate(A_1);
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x00087B14 File Offset: 0x00085D14
		internal void a()
		{
			if (this.Column != null && this.Column.CompareTarget != ColumnCompareTarget.Text && this.Column.Type != typeof(object))
			{
				object obj = this.Value1;
				object obj2 = this.Value2;
				if (!(obj is Array))
				{
					if (this.Column.Type != typeof(string))
					{
						if (obj is string && ((string)obj).Length == 0)
						{
							obj = null;
						}
						if (obj2 is string && ((string)obj2).Length == 0)
						{
							obj2 = null;
						}
					}
					if (obj != null && obj.GetType() != this.Column.Type)
					{
						try
						{
							this.Value1 = PropertyValue.ConvertValue(obj.ToString(), this.Column.Type);
						}
						catch
						{
						}
					}
					if (obj2 != null && obj2.GetType() != this.Column.Type)
					{
						try
						{
							this.Value2 = PropertyValue.ConvertValue(obj2.ToString(), this.Column.Type);
						}
						catch
						{
						}
					}
				}
			}
			if (this.Conditions != null)
			{
				foreach (object obj3 in this.Conditions)
				{
					GridEXFilterCondition gridEXFilterCondition = (GridEXFilterCondition)obj3;
					gridEXFilterCondition.a();
				}
			}
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x00087C94 File Offset: 0x00085E94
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
					GridEXFilterCondition gridEXFilterCondition = (GridEXFilterCondition)obj;
					if (this.Conditions.IndexOf(gridEXFilterCondition) != 0 || !this.a())
					{
						if (gridEXFilterCondition.LogicalOperator == LogicalOperator.And)
						{
							text += global::a.a("ᒉᒪᓗᓍᒉ");
						}
						else if (gridEXFilterCondition.LogicalOperator == LogicalOperator.Xor)
						{
							text += global::a.a("ᒉᓁᓘᓛᒉ");
						}
						else if (gridEXFilterCondition.LogicalOperator == LogicalOperator.Or)
						{
							text += global::a.a("ᒉᒸᓛᒉ");
						}
					}
					text += gridEXFilterCondition.a();
				}
				text += global::a.a("ᒒ");
				return text;
			}
			return this.b();
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x00087DA8 File Offset: 0x00085FA8
		private string b()
		{
			if (!this.a())
			{
				string text;
				if (this.Column == null)
				{
					text = global::a.a("ᒑᓗᓞᓕᓕᒒ");
				}
				else if (this.Column.Key == global::a.a(""))
				{
					text = this.Column.Index.ToString(JNSDI.a());
				}
				else
				{
					text = this.Column.Key;
				}
				string text2 = string.Concat(new string[]
				{
					global::a.a("ᒑᓄ"),
					text,
					global::a.a("ᓆᒉ"),
					this.a(this.ConditionOperator),
					global::a.a("ᒉ")
				});
				if (this.ValueColumn1 == null)
				{
					text2 += PropertyValue.ConvertObjectToString(this.Value1);
				}
				else
				{
					if (this.ValueColumn1.Key == global::a.a(""))
					{
						text = this.ValueColumn1.Index.ToString(JNSDI.a());
					}
					else
					{
						text = this.ValueColumn1.Key;
					}
					text2 = text2 + global::a.a("ᓄ") + text + global::a.a("ᓆ");
				}
				if (this.ConditionOperator == ConditionOperator.Between || this.ConditionOperator == ConditionOperator.NotBetween)
				{
					if (this.ValueColumn2 != null)
					{
						if (this.ValueColumn2.Key == global::a.a(""))
						{
							text = this.ValueColumn2.Index.ToString(JNSDI.a());
						}
						else
						{
							text = this.ValueColumn2.Key;
						}
						text2 = text2 + global::a.a("ᒉᒪᓗᓍᒉᓄ") + text + global::a.a("ᓆ");
					}
					else
					{
						text2 = text2 + global::a.a("ᒉᒪᓗᓍᒉ") + PropertyValue.ConvertObjectToString(this.Value2);
					}
				}
				else if (this.ConditionOperator == ConditionOperator.In || this.ConditionOperator == ConditionOperator.NotIn)
				{
					text2 += global::a.a("ᒉᓦ");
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

		// Token: 0x060015F4 RID: 5620 RVA: 0x00087FF0 File Offset: 0x000861F0
		internal string a(GridEXFilterCondition A_1, ref bool A_2)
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
				GridEXFilterCondition gridEXFilterCondition = (GridEXFilterCondition)obj;
				if (this.Conditions.IndexOf(gridEXFilterCondition) != 0 || !this.a())
				{
					if (gridEXFilterCondition.LogicalOperator == LogicalOperator.And)
					{
						text += global::a.a("ᒉᒪᓗᓍᒉ");
					}
					else if (gridEXFilterCondition.LogicalOperator == LogicalOperator.Xor)
					{
						text += global::a.a("ᒉᓁᓘᓛᒉ");
					}
					else if (gridEXFilterCondition.LogicalOperator == LogicalOperator.Or)
					{
						text += global::a.a("ᒉᒸᓛᒉ");
					}
				}
				text += gridEXFilterCondition.a(A_1, ref A_2);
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

		// Token: 0x060015F5 RID: 5621 RVA: 0x00088124 File Offset: 0x00086324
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
				return global::a.a("ᒷᓘᓝᒉᓋᓎᓝᓠᓎᓎᓗ");
			case ConditionOperator.Contains:
				return global::a.a("ᒬᓘᓗᓝᓊᓒᓗᓜ");
			case ConditionOperator.NotContains:
				return global::a.a("ᒭᓘᓎᓜᓗᒐᓝᒉᓌᓘᓗᓝᓊᓒᓗ");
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
			case ConditionOperator.In:
				return global::a.a("ᒪᓗᓢᒉᓘᓏᒣᒉᓤ");
			case ConditionOperator.NotIn:
				return global::a.a("ᒷᓘᓗᓎᒉᓘᓏᒣᒉᓤ");
			default:
				return global::a.a("");
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x060015F6 RID: 5622 RVA: 0x0008825B File Offset: 0x0008645B
		GridEXFilterCondition IFilterCondition.FilterCondition
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x0008825E File Offset: 0x0008645E
		public override string ToString()
		{
			return this.a();
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x00088268 File Offset: 0x00086468
		public GridEXFilterCondition AddCondition()
		{
			GridEXFilterCondition gridEXFilterCondition = new GridEXFilterCondition();
			this.AddCondition(gridEXFilterCondition);
			return gridEXFilterCondition;
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x00088283 File Offset: 0x00086483
		public void AddCondition(GridEXFilterCondition condition)
		{
			this.AddCondition(LogicalOperator.None, condition);
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x0008828D File Offset: 0x0008648D
		public void AddCondition(LogicalOperator logicalOperator, GridEXFilterCondition condition)
		{
			base.BaseAddCondition(JNSDA.a(logicalOperator), condition);
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x0008829C File Offset: 0x0008649C
		public void RemoveCondition(GridEXFilterCondition condition)
		{
			base.BaseRemoveCondition(condition);
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x000882A5 File Offset: 0x000864A5
		public void RemoveConditionAt(int index)
		{
			base.BaseRemoveConditionAt(index);
		}

		// Token: 0x060015FD RID: 5629 RVA: 0x000882AE File Offset: 0x000864AE
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x060015FE RID: 5630 RVA: 0x000882B6 File Offset: 0x000864B6
		public bool IsComposite
		{
			get
			{
				return base.BaseIsComposite;
			}
		}

		// Token: 0x060015FF RID: 5631 RVA: 0x000882C0 File Offset: 0x000864C0
		internal bool a()
		{
			if (this.Column != null)
			{
				return false;
			}
			if (this.Value1 != null)
			{
				return false;
			}
			if (this.ValueColumn1 != null)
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
				if (this.ValueColumn2 != null)
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x0008831C File Offset: 0x0008651C
		protected override JanusConditionCollectionBase CreateConditions()
		{
			return new GridEXFilterConditionCollection(this);
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x00088324 File Offset: 0x00086524
		protected override JanusConditionBase CreateCondition()
		{
			return new GridEXFilterCondition();
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x0008832B File Offset: 0x0008652B
		internal GridEXFilterConditionCollection a()
		{
			return (GridEXFilterConditionCollection)base.BaseParentCollection;
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x00088338 File Offset: 0x00086538
		internal void b()
		{
			base.DisableValidation = true;
			if (this.Column != null && this.Column.a() == null)
			{
				this.Column = null;
			}
			if (this.ValueColumn1 != null && this.ValueColumn1.a() == null)
			{
				this.ValueColumn1 = null;
			}
			if (this.ValueColumn2 != null && this.ValueColumn2.a() == null)
			{
				this.ValueColumn2 = null;
			}
			foreach (object obj in this.Conditions)
			{
				GridEXFilterCondition gridEXFilterCondition = (GridEXFilterCondition)obj;
				gridEXFilterCondition.b();
			}
			base.DisableValidation = false;
		}

		// Token: 0x0400081B RID: 2075
		internal static string a = global::a.a("ᒯᓒᓕᓝᓎᓛᒉᓌᓘᓗᓍᓒᓝᓒᓘᓗᒉᓙᓛᓘᓙᓎᓛᓝᓒᓎᓜᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓌᓑᓊᓗᓐᓎᓍᒉᓘᓗᓌᓎᒉᓒᓝᒉᓒᓜᒉᓊᓙᓙᓕᓒᓎᓍᒉᓝᓘᒉᓊᓗᒉᓘᓋᓓᓎᓌᓝᒗ");

		// Token: 0x0400081C RID: 2076
		internal GridEXTable a;
	}
}
