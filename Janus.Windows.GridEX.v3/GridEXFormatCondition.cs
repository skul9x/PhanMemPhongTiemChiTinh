using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Data;
using Janus.Windows.GridEX.Design;
using Janus.Windows.GridEX.Internal;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200010B RID: 267
	[TypeConverter(typeof(ExpandableObjectConverter))]
	public class GridEXFormatCondition : JanusConditionBase, IJanusXmlLayoutsSupport, IFormatStyleOwner, IConditionOwner
	{
		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06001850 RID: 6224 RVA: 0x0009765B File Offset: 0x0009585B
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06001851 RID: 6225 RVA: 0x00097663 File Offset: 0x00095863
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001852 RID: 6226 RVA: 0x00097666 File Offset: 0x00095866
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001853 RID: 6227 RVA: 0x0009766C File Offset: 0x0009586C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			GridEXTable table = this.Table;
			GridEX gridEX = this.a();
			if (table != null)
			{
				int num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᒲᓗᓍᓎᓡ"), typeof(int), -1);
				if (num >= 0 && num < table.Columns.Count)
				{
					this.Column = table.Columns[num];
				}
				num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓛᓐᓎᓝᒬᓘᓕᒲᓗᓍᓎᓡ"), typeof(int), -1);
				if (num >= 0 && num < table.Columns.Count)
				{
					this.a = table.Columns[num];
				}
			}
			this.ConditionOperator = (ConditionOperator)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᒸᓙᓎᓛᓊᓝᓘᓛ"), typeof(ConditionOperator), ConditionOperator.Equal);
			if (this.a != null && this.a.a == this)
			{
				this.a.a = null;
				this.a = null;
			}
			this.a = (GridEXFormatStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(GridEXFormatStyle), null);
			if (this.a == null)
			{
				int num2 = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
				if (gridEX != null && num2 >= 0 && num2 < gridEX.FormatStyles.Count)
				{
					this.a = gridEX.FormatStyles[num2];
				}
			}
			else
			{
				this.a.a = this;
			}
			if (this.b != null && this.b.a == this)
			{
				this.b.a = null;
				this.b = null;
			}
			this.b = (GridEXFormatStyle)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), typeof(GridEXFormatStyle), null);
			if (this.b == null)
			{
				int num3 = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), typeof(int), -1);
				if (gridEX != null && num3 >= 0 && num3 < gridEX.FormatStyles.Count)
				{
					this.b = gridEX.FormatStyles[num3];
				}
			}
			else
			{
				this.b.a = this;
			}
			this.c = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), typeof(bool), true);
			this.Value1 = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒚ"), typeof(string), null);
			this.Value2 = JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒿᓊᓕᓞᓎᒛ"), typeof(string), null);
			PropertyValue propertyValue = info[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ")];
			if (propertyValue != null)
			{
				GridEXFilterCondition gridEXFilterCondition = new GridEXFilterCondition();
				gridEXFilterCondition.a = table;
				propertyValue.DeserializeObject(gridEXFilterCondition);
				gridEXFilterCondition.a = null;
				this.FilterCondition = gridEXFilterCondition;
			}
			else
			{
				this.FilterCondition = null;
			}
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
			this.a = false;
			this.a();
		}

		// Token: 0x06001854 RID: 6228 RVA: 0x000979A0 File Offset: 0x00095BA0
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.Column != null)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᒲᓗᓍᓎᓡ"), this.Column.Index);
			}
			if (this.ConditionOperator != ConditionOperator.Equal)
			{
				info.AddValue(global::a.a("ᒬᓘᓗᓍᓒᓝᓒᓘᓗᒸᓙᓎᓛᓊᓝᓘᓛ"), this.ConditionOperator);
			}
			if (this.a != null)
			{
				if (this.a.a == this)
				{
					if (!this.a.b())
					{
						info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
					}
				}
				else if (this.a() != null)
				{
					int num = this.a().FormatStyles.IndexOf(this.a);
					info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num);
				}
			}
			if (this.b != null)
			{
				if (this.b.a == this)
				{
					if (!this.b.b())
					{
						info.AddValue(global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.b);
					}
				}
				else if (this.a() != null)
				{
					int num2 = this.a().FormatStyles.IndexOf(this.b);
					info.AddValue(global::a.a("ᒹᓛᓎᓟᓒᓎᓠᒻᓘᓠᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎᒲᓗᓍᓎᓡ"), num2);
				}
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒽᓊᓛᓐᓎᓝᒬᓘᓕᒲᓗᓍᓎᓡ"), this.a.Index);
			}
			if (!this.c)
			{
				info.AddValue(global::a.a("ᒮᓗᓊᓋᓕᓎᓍ"), this.c);
			}
			if (this.Value1 != null)
			{
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒚ"), this.Value1);
			}
			if (this.Value2 != null)
			{
				info.AddValue(global::a.a("ᒿᓊᓕᓞᓎᒛ"), this.Value2);
			}
			if (this.a != string.Empty)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.a);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), this.a);
			}
		}

		// Token: 0x06001855 RID: 6229 RVA: 0x00097BA8 File Offset: 0x00095DA8
		internal void a()
		{
			if (!this.a && this.Column != null)
			{
				if (this.Column.CompareTarget == ColumnCompareTarget.Value)
				{
					object obj = this.Value1;
					object obj2 = this.Value2;
					if (this.Column.DataTypeCode == TypeCode.String)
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
					try
					{
						if (obj != null && obj.GetType() != this.Column.Type)
						{
							this.Value1 = PropertyValue.ConvertValue(obj.ToString(), this.Column.Type);
						}
						if (obj2 != null && obj2.GetType() != this.Column.Type)
						{
							this.Value2 = PropertyValue.ConvertValue(obj2.ToString(), this.Column.Type);
						}
					}
					catch
					{
					}
				}
				this.a = true;
			}
			if (this.a != null)
			{
				this.a.a();
			}
		}

		// Token: 0x06001856 RID: 6230 RVA: 0x00097CBC File Offset: 0x00095EBC
		public GridEXFormatCondition() : this(null, ConditionOperator.Equal, null, null)
		{
		}

		// Token: 0x06001857 RID: 6231 RVA: 0x00097CC8 File Offset: 0x00095EC8
		public GridEXFormatCondition(GridEXColumn column, ConditionOperator conditionOperator, object value) : this(column, conditionOperator, value, null)
		{
		}

		// Token: 0x06001858 RID: 6232 RVA: 0x00097CD4 File Offset: 0x00095ED4
		public GridEXFormatCondition(GridEXColumn column, ConditionOperator conditionOperator, object value1, object value2)
		{
			this.Column = column;
			this.ConditionOperator = conditionOperator;
			this.Value1 = value1;
			this.Value2 = value2;
			this.b = false;
			this.a = -1;
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001859 RID: 6233 RVA: 0x00097D37 File Offset: 0x00095F37
		// (set) Token: 0x0600185A RID: 6234 RVA: 0x00097D3F File Offset: 0x00095F3F
		[Description("The key used to identify an object in a colletion.")]
		[DefaultValue("")]
		public string Key
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x00097D48 File Offset: 0x00095F48
		public GridEXFormatCondition Clone()
		{
			GridEXFormatCondition gridEXFormatCondition = new GridEXFormatCondition();
			gridEXFormatCondition.d = this.d;
			gridEXFormatCondition.a = this.a;
			gridEXFormatCondition.Column = this.Column;
			gridEXFormatCondition.ConditionOperator = this.ConditionOperator;
			gridEXFormatCondition.c = this.c;
			if (this.a != null)
			{
				gridEXFormatCondition.a = this.a.Clone();
			}
			if (this.FormatStyle.a == this)
			{
				gridEXFormatCondition.a = new GridEXFormatStyle(this.a);
				gridEXFormatCondition.a.a = gridEXFormatCondition;
			}
			gridEXFormatCondition.a = this.a;
			gridEXFormatCondition.a = this.a;
			gridEXFormatCondition.Value1 = this.Value1;
			gridEXFormatCondition.Value2 = this.Value2;
			return gridEXFormatCondition;
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x00097E0C File Offset: 0x0009600C
		internal GridEXFormatConditionCollection a()
		{
			return this.a;
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x00097E14 File Offset: 0x00096014
		internal void a(GridEXFormatConditionCollection A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				if (this.a == null)
				{
					this.a = -1;
				}
			}
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x00097E35 File Offset: 0x00096035
		internal GridEX a()
		{
			if (this.a != null)
			{
				return this.a.GridEX;
			}
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x0600185F RID: 6239 RVA: 0x00097E60 File Offset: 0x00096060
		[Browsable(false)]
		public override int Index
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001860 RID: 6240 RVA: 0x00097E68 File Offset: 0x00096068
		// (set) Token: 0x06001861 RID: 6241 RVA: 0x00097E70 File Offset: 0x00096070
		[Description("The filter condition that rows need to meet in order to apply the FormatStyle associated to this instance in them.")]
		[Editor(typeof(FilterConditionEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[TypeConverter(typeof(FilterConditionConverter))]
		public GridEXFilterCondition FilterCondition
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					if (this.a != null)
					{
						this.a.a(null);
					}
					this.a = value;
					if (this.a != null)
					{
						this.a.a(this);
					}
				}
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001862 RID: 6242 RVA: 0x00097EAA File Offset: 0x000960AA
		// (set) Token: 0x06001863 RID: 6243 RVA: 0x00097EB7 File Offset: 0x000960B7
		[DefaultValue(null)]
		[Editor(typeof(ColumnEditor), typeof(UITypeEditor))]
		[TypeConverter(typeof(ColumnConverter))]
		[Description("The GridEXColumn to compare the value(s).")]
		public GridEXColumn Column
		{
			get
			{
				return (GridEXColumn)base.BaseField;
			}
			set
			{
				base.BaseField = value;
				this.b();
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001864 RID: 6244 RVA: 0x00097EC6 File Offset: 0x000960C6
		[Browsable(false)]
		public GridEXTable Table
		{
			get
			{
				if (this.a == null)
				{
					return this.a;
				}
				return this.a.a;
			}
		}

		// Token: 0x06001865 RID: 6245 RVA: 0x00097EE4 File Offset: 0x000960E4
		internal bool a(GridEXTable A_1)
		{
			if (A_1 == null)
			{
				return true;
			}
			if (this.a != null && this.a.Table != A_1)
			{
				return false;
			}
			if (this.a != null)
			{
				try
				{
					this.a.a(A_1);
				}
				catch
				{
					return false;
				}
				return true;
			}
			return this.Column != null && this.Column.Table == A_1;
		}

		// Token: 0x06001866 RID: 6246 RVA: 0x00097F58 File Offset: 0x00096158
		private void b()
		{
			GridEX gridEX = this.a();
			if (gridEX != null)
			{
				if (this.b)
				{
					gridEX.k(this.Table);
					return;
				}
				this.c();
			}
		}

		// Token: 0x06001867 RID: 6247 RVA: 0x00097F8A File Offset: 0x0009618A
		internal void c()
		{
			if (this.a != null)
			{
				this.a.c();
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06001868 RID: 6248 RVA: 0x00097F9F File Offset: 0x0009619F
		// (set) Token: 0x06001869 RID: 6249 RVA: 0x00097FA7 File Offset: 0x000961A7
		[Description("The object value to compare.")]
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
				this.a = true;
				this.b();
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x0600186A RID: 6250 RVA: 0x00097FBD File Offset: 0x000961BD
		// (set) Token: 0x0600186B RID: 6251 RVA: 0x00097FC5 File Offset: 0x000961C5
		[TypeConverter(typeof(StringConverter))]
		[Description("The object value to compare when the condition operator requires two values.")]
		[DefaultValue(null)]
		public object Value2
		{
			get
			{
				return base.BaseValue2;
			}
			set
			{
				base.BaseValue2 = value;
				this.a = true;
				this.b();
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x0600186C RID: 6252 RVA: 0x00097FDB File Offset: 0x000961DB
		// (set) Token: 0x0600186D RID: 6253 RVA: 0x00097FF8 File Offset: 0x000961F8
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		[Description("The format settings that will be applied to the rows that match the condition.")]
		public GridEXFormatStyle FormatStyle
		{
			get
			{
				if (this.a == null)
				{
					this.a = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.a;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (value != this.a)
				{
					if (value.a())
					{
						if (this.a() == null || this.a() != value.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.a != null && this.a.a == this)
					{
						this.a.a = null;
					}
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x0600186E RID: 6254 RVA: 0x00098080 File Offset: 0x00096280
		// (set) Token: 0x0600186F RID: 6255 RVA: 0x000980A0 File Offset: 0x000962A0
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		[Description("The format settings that will be applied to the preview row in rows that match the condition.")]
		public GridEXFormatStyle PreviewRowFormatStyle
		{
			get
			{
				if (this.b == null)
				{
					this.b = new GridEXFormatStyle(this, PredefinedStyle.None);
				}
				return this.b;
			}
			set
			{
				if (value == null)
				{
					value = new GridEXFormatStyle();
				}
				if (value != this.b)
				{
					if (value.a())
					{
						if (this.a() == null || this.a() != value.GridEX)
						{
							throw new InvalidOperationException();
						}
					}
					else
					{
						if (value.a != null)
						{
							throw new InvalidOperationException();
						}
						value.a = this;
					}
					if (this.b != null && this.b.a == this)
					{
						this.b.a = null;
					}
					this.b = value;
					this.b();
				}
			}
		}

		// Token: 0x06001870 RID: 6256 RVA: 0x00098128 File Offset: 0x00096328
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetFormatStyle()
		{
			this.FormatStyle.Reset();
		}

		// Token: 0x06001871 RID: 6257 RVA: 0x00098135 File Offset: 0x00096335
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeFormatStyle()
		{
			return this.a != null && (this.a.a != this || !this.a.b());
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06001872 RID: 6258 RVA: 0x0009815F File Offset: 0x0009635F
		// (set) Token: 0x06001873 RID: 6259 RVA: 0x0009816C File Offset: 0x0009636C
		[Description("The condition operator used for comparison.")]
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
				this.b();
			}
		}

		// Token: 0x06001874 RID: 6260 RVA: 0x00098180 File Offset: 0x00096380
		public bool EvaluateRow(GridEXRow row)
		{
			return row.RowType == RowType.Record && this.a(row.a());
		}

		// Token: 0x06001875 RID: 6261 RVA: 0x00098198 File Offset: 0x00096398
		internal bool a(JanusRow A_1)
		{
			if (this.a != null)
			{
				return this.a.a(A_1);
			}
			return base.BaseEvaluateRow(A_1);
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06001876 RID: 6262 RVA: 0x000981B6 File Offset: 0x000963B6
		// (set) Token: 0x06001877 RID: 6263 RVA: 0x000981BE File Offset: 0x000963BE
		[Editor(typeof(ColumnEditor), typeof(UITypeEditor))]
		[Description("The GridEXColumn object where the FormatStyle will be applied.")]
		[TypeConverter(typeof(ColumnConverter))]
		[DefaultValue(null)]
		public GridEXColumn TargetColumn
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.Table != null && value != null && value.Table != this.Table)
				{
					throw new InvalidOperationException();
				}
				if (value != this.a)
				{
					this.a = value;
					this.b();
				}
			}
		}

		// Token: 0x06001878 RID: 6264 RVA: 0x000981F5 File Offset: 0x000963F5
		internal void d()
		{
			if (!JNSDI.a(this.a))
			{
				this.a = null;
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06001879 RID: 6265 RVA: 0x0009820B File Offset: 0x0009640B
		// (set) Token: 0x0600187A RID: 6266 RVA: 0x00098213 File Offset: 0x00096413
		[DefaultValue(true)]
		[Description("Determines whether to apply the format condition in the records of the parent table.")]
		public bool Enabled
		{
			get
			{
				return this.c;
			}
			set
			{
				if (this.c != value)
				{
					this.c = value;
					this.b();
				}
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x0600187B RID: 6267 RVA: 0x0009822B File Offset: 0x0009642B
		// (set) Token: 0x0600187C RID: 6268 RVA: 0x00098233 File Offset: 0x00096433
		[DefaultValue(true)]
		[Description("Determines whether the format style associated to this format condition should be merged with the format style of other format condition instances.")]
		public bool AllowMerge
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value != this.d)
				{
					this.d = value;
					this.c();
				}
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x0600187D RID: 6269 RVA: 0x0009824B File Offset: 0x0009644B
		IJanusTable IConditionOwner.Table
		{
			get
			{
				return this.Table;
			}
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x00098253 File Offset: 0x00096453
		void IFormatStyleOwner.InvalidateFormatStyleLayout()
		{
			if (this.a() != null)
			{
				this.a().n();
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x0600187F RID: 6271 RVA: 0x00098268 File Offset: 0x00096468
		GridEX IFormatStyleOwner.GridEX
		{
			get
			{
				return this.a();
			}
		}

		// Token: 0x0400096C RID: 2412
		private bool a = true;

		// Token: 0x0400096D RID: 2413
		private string a = global::a.a("");

		// Token: 0x0400096E RID: 2414
		internal GridEXTable a;

		// Token: 0x0400096F RID: 2415
		private GridEXFormatConditionCollection a;

		// Token: 0x04000970 RID: 2416
		internal int a;

		// Token: 0x04000971 RID: 2417
		private GridEXFilterCondition a;

		// Token: 0x04000972 RID: 2418
		internal bool b;

		// Token: 0x04000973 RID: 2419
		private GridEXFormatStyle a;

		// Token: 0x04000974 RID: 2420
		private GridEXFormatStyle b;

		// Token: 0x04000975 RID: 2421
		private GridEXColumn a;

		// Token: 0x04000976 RID: 2422
		private bool c = true;

		// Token: 0x04000977 RID: 2423
		private bool d = true;
	}
}
