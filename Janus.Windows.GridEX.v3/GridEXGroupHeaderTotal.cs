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
	// Token: 0x020000D3 RID: 211
	public class GridEXGroupHeaderTotal : JanusGroupTotalBase, IJanusXmlLayoutsSupport, IConditionOwner, IFormatStyleOwner
	{
		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06001539 RID: 5433 RVA: 0x00083BBE File Offset: 0x00081DBE
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return this.d;
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x0600153A RID: 5434 RVA: 0x00083BC6 File Offset: 0x00081DC6
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x0600153B RID: 5435 RVA: 0x00083BC9 File Offset: 0x00081DC9
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x0600153C RID: 5436 RVA: 0x00083BCC File Offset: 0x00081DCC
		IJanusTable IConditionOwner.Table
		{
			get
			{
				return this.Table;
			}
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x00083BD4 File Offset: 0x00081DD4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			GridEXTable gridEXTable = this.a();
			if (gridEXTable != null)
			{
				int num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᒲᓗᓍᓎᓡ"), typeof(int), -1);
				if (num >= 0 && num < gridEXTable.Columns.Count)
				{
					this.Column = gridEXTable.Columns[num];
				}
				num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᓞᓖᓗᒪᓕᓒᓐᓗ"), typeof(int), -1);
				if (num >= 0 && num < gridEXTable.Columns.Count)
				{
					this.ColumnAlign = gridEXTable.Columns[num];
				}
			}
			this.AggregateFunction = (AggregateFunction)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓐᓐᓛᓎᓐᓊᓝᓎᒯᓞᓗᓌᓝᓒᓘᓗ"), typeof(AggregateFunction), AggregateFunction.None);
			PropertyValue propertyValue = info[global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ")];
			if (propertyValue != null)
			{
				this.a = new GridEXFilterCondition();
				this.a.a = gridEXTable;
				propertyValue.DeserializeObject(this.a);
				this.a.a = null;
			}
			this.a = (FormatMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓝᓊᓕᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), typeof(FormatMode), FormatMode.UseIFormattable);
			this.c = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓝᓊᓕᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), typeof(string), global::a.a(""));
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓝᓊᓕᒹᓛᓎᓏᓒᓡ"), typeof(string), global::a.a("ᒑ"));
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓘᓝᓊᓕᒼᓞᓏᓏᓒᓡ"), typeof(string), global::a.a("ᒒ"));
			this.d = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒴᓎᓢ"), typeof(string), string.Empty);
			PropertyValue propertyValue2 = info[global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ")];
			if (propertyValue2 != null)
			{
				propertyValue2.DeserializeObject(this.FormatStyle);
			}
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x00083DF4 File Offset: 0x00081FF4
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.Column != null && this.Column.Index != -1)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᒲᓗᓍᓎᓡ"), this.Column.Index);
			}
			if (this.AggregateFunction != AggregateFunction.None)
			{
				info.AddValue(global::a.a("ᒪᓐᓐᓛᓎᓐᓊᓝᓎᒯᓞᓗᓌᓝᓒᓘᓗ"), this.AggregateFunction);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒯᓒᓕᓝᓎᓛᒬᓘᓗᓍᓒᓝᓒᓘᓗ"), this.a);
			}
			if (this.a != FormatMode.UseIFormattable)
			{
				info.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), this.a);
			}
			if (this.c != global::a.a(""))
			{
				info.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), this.c);
			}
			if (this.b != global::a.a("ᒑ"))
			{
				info.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒹᓛᓎᓏᓒᓡ"), this.b);
			}
			if (this.a != global::a.a("ᒒ"))
			{
				info.AddValue(global::a.a("ᒽᓘᓝᓊᓕᒼᓞᓏᓏᓒᓡ"), this.a);
			}
			if (this.d.Length > 0)
			{
				info.AddValue(global::a.a("ᒴᓎᓢ"), this.d);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒪᓕᓒᓐᓗ"), this.a.Index);
			}
			if (this.a != null && !this.a.b())
			{
				info.AddValue(global::a.a("ᒯᓘᓛᓖᓊᓝᒼᓝᓢᓕᓎ"), this.a);
			}
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x00083F9A File Offset: 0x0008219A
		internal GridEXTable a()
		{
			if (this.a != null)
			{
				return this.a;
			}
			return this.Table;
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x00083FB4 File Offset: 0x000821B4
		public GridEXGroupHeaderTotal()
		{
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x0008400C File Offset: 0x0008220C
		public GridEXGroupHeaderTotal(GridEXColumn column, AggregateFunction aggregateFunction)
		{
			this.Column = column;
			this.AggregateFunction = aggregateFunction;
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x0008406F File Offset: 0x0008226F
		internal GridEX a()
		{
			if (this.Table != null)
			{
				return this.Table.GridEX;
			}
			return null;
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06001543 RID: 5443 RVA: 0x00084086 File Offset: 0x00082286
		// (set) Token: 0x06001544 RID: 5444 RVA: 0x000840A4 File Offset: 0x000822A4
		[Editor(typeof(FormatStylePropertyEditor), typeof(UITypeEditor))]
		[Description("Format settings used to draw the group header total.")]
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
				if (this.a != value)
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
					this.a();
				}
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06001545 RID: 5445 RVA: 0x0008412C File Offset: 0x0008232C
		// (set) Token: 0x06001546 RID: 5446 RVA: 0x00084134 File Offset: 0x00082334
		[Editor(typeof(ColumnEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[Description("Represents the GridEXColumn to which the total will be aligned.")]
		[TypeConverter(typeof(ColumnConverter))]
		public GridEXColumn ColumnAlign
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x06001547 RID: 5447 RVA: 0x0008414C File Offset: 0x0008234C
		internal string a(GridEXRow A_1)
		{
			GridEXColumn gridEXColumn = this.Column;
			if (gridEXColumn != null || this.AggregateFunction == AggregateFunction.Count || this.AggregateFunction == AggregateFunction.None)
			{
				if (gridEXColumn == null && A_1.Table.Columns.Count > 0)
				{
					gridEXColumn = A_1.Table.Columns[0];
				}
				object subTotal = A_1.GetSubTotal(gridEXColumn, this.AggregateFunction, this.FilterCondition);
				return this.a(subTotal);
			}
			return global::a.a("");
		}

		// Token: 0x06001548 RID: 5448 RVA: 0x000841C4 File Offset: 0x000823C4
		internal string a(object A_1)
		{
			string text = global::a.a("");
			if (!JNSDI.a(A_1))
			{
				if (this.TotalFormatMode == FormatMode.UseIFormattable)
				{
					if (A_1 is IFormattable && this.TotalFormatString.Length > 0)
					{
						text = ((IFormattable)A_1).ToString(this.TotalFormatString, JNSDI.a());
					}
					else
					{
						text = JNSDI.a(A_1);
					}
				}
				else if (this.TotalFormatString.Length > 0)
				{
					text = string.Format(this.TotalFormatString, A_1);
				}
				else
				{
					text = JNSDI.a(A_1);
				}
			}
			else
			{
				text = global::a.a("");
			}
			if (text.Length > 0)
			{
				text = this.TotalPrefix + text;
				text += this.TotalSuffix;
			}
			return text;
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06001549 RID: 5449 RVA: 0x0008427A File Offset: 0x0008247A
		[Browsable(false)]
		public GridEXTable Table
		{
			get
			{
				return (GridEXTable)base.BaseTable;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x0600154A RID: 5450 RVA: 0x00084287 File Offset: 0x00082487
		// (set) Token: 0x0600154B RID: 5451 RVA: 0x00084294 File Offset: 0x00082494
		[TypeConverter(typeof(ColumnConverter))]
		[Editor(typeof(ColumnEditor), typeof(UITypeEditor))]
		[Description("Represents the GridEXColumn object to summarize.")]
		[DefaultValue(null)]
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

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x0600154C RID: 5452 RVA: 0x0008429D File Offset: 0x0008249D
		// (set) Token: 0x0600154D RID: 5453 RVA: 0x000842AA File Offset: 0x000824AA
		[Description("Represents the aggregate function whose result will be shown in the row.")]
		[DefaultValue(AggregateFunction.None)]
		public AggregateFunction AggregateFunction
		{
			get
			{
				return JNSDA.a(base.BaseAggregateFunction);
			}
			set
			{
				base.BaseAggregateFunction = JNSDA.a(value);
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x0600154E RID: 5454 RVA: 0x000842B8 File Offset: 0x000824B8
		// (set) Token: 0x0600154F RID: 5455 RVA: 0x000842C0 File Offset: 0x000824C0
		[DefaultValue(")")]
		[Description("The text displayed after the total value.")]
		public string TotalSuffix
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException();
				}
				if (this.a != value)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06001550 RID: 5456 RVA: 0x000842E6 File Offset: 0x000824E6
		// (set) Token: 0x06001551 RID: 5457 RVA: 0x000842EE File Offset: 0x000824EE
		[Description("The text displayed before the total value.")]
		[DefaultValue("(")]
		public string TotalPrefix
		{
			get
			{
				return this.b;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentException(global::a.a("ᒽᓘᓝᓊᓕᒹᓛᓎᓏᓒᓡᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕᒗ"));
				}
				if (this.b != value)
				{
					this.b = value;
					this.a();
				}
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06001552 RID: 5458 RVA: 0x0008431E File Offset: 0x0008251E
		// (set) Token: 0x06001553 RID: 5459 RVA: 0x00084326 File Offset: 0x00082526
		[Description("Determines how values will be formatted.")]
		[DefaultValue(FormatMode.UseIFormattable)]
		public FormatMode TotalFormatMode
		{
			get
			{
				return this.a;
			}
			set
			{
				if (!Enum.IsDefined(typeof(FormatMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				if (value == FormatMode.UseDefault)
				{
					value = FormatMode.UseIFormattable;
				}
				if (value != this.a)
				{
					this.a = value;
					this.a();
				}
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06001554 RID: 5460 RVA: 0x00084361 File Offset: 0x00082561
		// (set) Token: 0x06001555 RID: 5461 RVA: 0x00084369 File Offset: 0x00082569
		[DefaultValue("")]
		[Description("Represents the format to use when rendering total values.")]
		public string TotalFormatString
		{
			get
			{
				return this.c;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentException(global::a.a("ᒽᓘᓝᓊᓕᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕᒗ"));
				}
				if (value != this.c)
				{
					this.c = value;
					this.a();
				}
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06001556 RID: 5462 RVA: 0x00084399 File Offset: 0x00082599
		// (set) Token: 0x06001557 RID: 5463 RVA: 0x000843A1 File Offset: 0x000825A1
		[Editor(typeof(FilterConditionEditor), typeof(UITypeEditor))]
		[Description("Represents the filter condition that rows need to meet in order to include them in the summary operation.")]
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
					this.a();
				}
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06001558 RID: 5464 RVA: 0x000843E1 File Offset: 0x000825E1
		// (set) Token: 0x06001559 RID: 5465 RVA: 0x000843E9 File Offset: 0x000825E9
		[DefaultValue("")]
		[Description("The key used to identify an object in a colletion.")]
		public string Key
		{
			get
			{
				return this.d;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentException(global::a.a("ᒴᓎᓢᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕᒗ"));
				}
				if (value != this.d)
				{
					this.d = value;
				}
			}
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x00084413 File Offset: 0x00082613
		private void a()
		{
			if (this.Table != null && this.Table.GridEX != null)
			{
				this.Table.GridEX.l(true);
			}
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x0008443B File Offset: 0x0008263B
		internal GridEXGroupHeaderTotalCollection a()
		{
			return (GridEXGroupHeaderTotalCollection)base.BaseParentCollection;
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x00084448 File Offset: 0x00082648
		internal void a(GridEXTable A_1)
		{
			if (this.Column == null && this.AggregateFunction != AggregateFunction.Count && this.AggregateFunction != AggregateFunction.None)
			{
				throw new InvalidOperationException(global::a.a("ᓂᓘᓞᒉᓖᓞᓜᓝᒉᓜᓙᓎᓌᓒᓏᓢᒉᓝᓑᓎᒉᒬᓘᓕᓞᓖᓗᒗ"));
			}
			if (this.a != null)
			{
				this.a.a(A_1);
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x0600155D RID: 5469 RVA: 0x00084487 File Offset: 0x00082687
		GridEX IFormatStyleOwner.GridEX
		{
			get
			{
				return this.a();
			}
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x0008448F File Offset: 0x0008268F
		void IFormatStyleOwner.InvalidateFormatStyleLayout()
		{
			if (this.a() != null)
			{
				this.a().n();
			}
		}

		// Token: 0x040007EA RID: 2026
		internal GridEXTable a;

		// Token: 0x040007EB RID: 2027
		private GridEXFormatStyle a;

		// Token: 0x040007EC RID: 2028
		private GridEXColumn a;

		// Token: 0x040007ED RID: 2029
		private string a = global::a.a("ᒒ");

		// Token: 0x040007EE RID: 2030
		private string b = global::a.a("ᒑ");

		// Token: 0x040007EF RID: 2031
		private FormatMode a = FormatMode.UseIFormattable;

		// Token: 0x040007F0 RID: 2032
		private string c = global::a.a("");

		// Token: 0x040007F1 RID: 2033
		private GridEXFilterCondition a;

		// Token: 0x040007F2 RID: 2034
		private string d = string.Empty;
	}
}
