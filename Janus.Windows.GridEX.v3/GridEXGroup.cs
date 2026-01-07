using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Data;
using Janus.Windows.GridEX.Design;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000074 RID: 116
	public class GridEXGroup : JanusGroupBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x1700037C RID: 892
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x0006AEC8 File Offset: 0x000690C8
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return global::a.a("ᒰᓛᓘᓞᓙ") + this.Index;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x0006AEE4 File Offset: 0x000690E4
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x0006AEE7 File Offset: 0x000690E7
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600106D RID: 4205 RVA: 0x0006AEEC File Offset: 0x000690EC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			GridEXTable gridEXTable = this.a();
			if (gridEXTable != null)
			{
				int num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᒲᓗᓍᓎᓡ"), typeof(int), -1);
				int num2 = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒽᓊᓋᓕᓎᒬᓘᓕᓞᓖᓗᒲᓗᓍᓎᓡ"), typeof(int), -1);
				GridEXTable gridEXTable2 = gridEXTable;
				while (gridEXTable2.ParentTable != null)
				{
					gridEXTable2 = gridEXTable2.ParentTable;
				}
				GridEXTable gridEXTable3;
				if (num2 != -1)
				{
					GridEXTableCollection gridEXTableCollection = GridEX.n(gridEXTable2);
					if (num2 >= 0 && num2 < gridEXTableCollection.Count)
					{
						gridEXTable3 = gridEXTableCollection[num2];
					}
					else
					{
						gridEXTable3 = this.Table;
					}
				}
				else
				{
					gridEXTable3 = gridEXTable;
				}
				int num3 = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᓞᓖᓗᒬᓘᓞᓗᓝ"), typeof(int), 1);
				GridEXColumn gridEXColumn = null;
				if (num >= 0 && num < gridEXTable3.Columns.Count)
				{
					gridEXColumn = gridEXTable3.Columns[num];
				}
				if (num3 > 1)
				{
					GridEXColumn[] array = new GridEXColumn[num3];
					array[0] = gridEXColumn;
					for (int i = 1; i < num3; i++)
					{
						if (num >= 0 && num < gridEXTable3.Columns.Count)
						{
							array[i] = gridEXTable3.Columns[num];
						}
					}
				}
				else
				{
					this.Column = gridEXColumn;
				}
				int num4 = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙᒲᓗᓍᓎᓡ"), typeof(int), -1);
				if (num4 >= 0 && num4 < gridEXTable.CustomGroups.Count)
				{
					this.CustomGroup = gridEXTable.CustomGroups[num4];
				}
				else
				{
					PropertyValue propertyValue = info[global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙ")];
					if (propertyValue != null)
					{
						GridEXCustomGroup gridEXCustomGroup = new GridEXCustomGroup();
						gridEXCustomGroup.a = gridEXTable;
						propertyValue.DeserializeObject(gridEXCustomGroup);
						gridEXCustomGroup.a = null;
						this.CustomGroup = gridEXCustomGroup;
					}
				}
			}
			this.GroupFormatString = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), typeof(string), null);
			this.a = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒹᓛᓎᓏᓒᓡ"), typeof(string), null);
			this.b = (string)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒱᓎᓊᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗ"), typeof(string), null);
			this.GroupInterval = (GroupInterval)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒲᓗᓝᓎᓛᓟᓊᓕ"), typeof(GroupInterval), GroupInterval.Default);
			this.SortOrder = (SortOrder)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓘᓛᓝᒸᓛᓍᓎᓛ"), typeof(SortOrder), SortOrder.Ascending);
			this.GroupFormatMode = (FormatMode)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), typeof(FormatMode), FormatMode.UseDefault);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓖᓘᓟᓎ"), typeof(bool), true);
		}

		// Token: 0x0600106E RID: 4206 RVA: 0x0006B1E4 File Offset: 0x000693E4
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.Column != null && this.Column.Index != -1)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᒲᓗᓍᓎᓡ"), this.Column.Index);
				if (this.Column.Table != this.Table && this.a() != null)
				{
					int num = this.a().Tables.a(this.Column.Table);
					if (num != -1)
					{
						info.AddValue(global::a.a("ᒽᓊᓋᓕᓎᒬᓘᓕᓞᓖᓗᒲᓗᓍᓎᓡ"), num);
					}
				}
			}
			JanusFieldBase[] baseFields = base.BaseFields;
			if (baseFields != null && baseFields.Length > 1)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒬᓘᓞᓗᓝ"), baseFields.Length);
				for (int i = 1; i < baseFields.Length; i++)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)baseFields[i];
					info.AddValue(global::a.a("ᒬᓘᓕᒲᓗᓍᓎᓡ") + i, gridEXColumn.Index);
				}
			}
			if (this.ShouldSerializeGroupFormatString())
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒼᓝᓛᓒᓗᓐ"), this.GroupFormatString);
			}
			if (this.a != null)
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒹᓛᓎᓏᓒᓡ"), this.a);
			}
			if (this.b != null)
			{
				info.AddValue(global::a.a("ᒱᓎᓊᓍᓎᓛᒬᓊᓙᓝᓒᓘᓗ"), this.b);
			}
			if (base.ShouldSerializeBaseGroupInterval())
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒲᓗᓝᓎᓛᓟᓊᓕ"), this.GroupInterval);
			}
			if (this.SortOrder != SortOrder.Ascending)
			{
				info.AddValue(global::a.a("ᒼᓘᓛᓝᒸᓛᓍᓎᓛ"), this.SortOrder);
			}
			if (this.ShouldSerializeGroupFormatMode())
			{
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙᒯᓘᓛᓖᓊᓝᒶᓘᓍᓎ"), this.GroupFormatMode);
			}
			if (this.CustomGroup != null)
			{
				if (this.CustomGroup.Index == -1)
				{
					info.AddValue(global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙ"), this.CustomGroup);
				}
				else
				{
					info.AddValue(global::a.a("ᒬᓞᓜᓝᓘᓖᒰᓛᓘᓞᓙᒲᓗᓍᓎᓡ"), this.CustomGroup.Index);
				}
			}
			if (!this.a)
			{
				info.AddValue(global::a.a("ᒪᓕᓕᓘᓠᒻᓎᓖᓘᓟᓎ"), this.a);
			}
		}

		// Token: 0x0600106F RID: 4207 RVA: 0x0006B412 File Offset: 0x00069612
		public GridEXGroup() : this(null, GridEXGroup.a)
		{
		}

		// Token: 0x06001070 RID: 4208 RVA: 0x0006B420 File Offset: 0x00069620
		public GridEXGroup(GridEXColumn column) : this(column, GridEXGroup.a)
		{
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x0006B42E File Offset: 0x0006962E
		public GridEXGroup(GridEXColumn column, SortOrder sortOrder)
		{
			this.a = true;
			base..ctor(column, JNSDA.a(sortOrder));
		}

		// Token: 0x06001072 RID: 4210 RVA: 0x0006B444 File Offset: 0x00069644
		public GridEXGroup(GridEXColumn column, SortOrder sortOrder, GroupInterval interval)
		{
			this.a = true;
			base..ctor(column, JNSDA.a(sortOrder));
			this.GroupInterval = interval;
		}

		// Token: 0x06001073 RID: 4211 RVA: 0x0006B461 File Offset: 0x00069661
		public GridEXGroup(GridEXCustomGroup customGroup)
		{
			this.a = true;
			base..ctor();
			this.CustomGroup = customGroup;
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x0006B477 File Offset: 0x00069677
		// (set) Token: 0x06001075 RID: 4213 RVA: 0x0006B4A6 File Offset: 0x000696A6
		[Description("The text displayed in a group header row before the group row value.")]
		public string GroupPrefix
		{
			get
			{
				if (this.a != null)
				{
					return this.a;
				}
				if (this.Column != null)
				{
					return this.Column.DefaultGroupPrefix;
				}
				return global::a.a("");
			}
			set
			{
				if (value != this.a)
				{
					this.a = value;
					if (this.a() != null)
					{
						this.a().l(true);
					}
				}
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06001076 RID: 4214 RVA: 0x0006B4D1 File Offset: 0x000696D1
		// (set) Token: 0x06001077 RID: 4215 RVA: 0x0006B4D9 File Offset: 0x000696D9
		[DefaultValue(true)]
		public bool AllowRemove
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

		// Token: 0x06001078 RID: 4216 RVA: 0x0006B4E2 File Offset: 0x000696E2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGroupPrefix()
		{
			return this.a != null;
		}

		// Token: 0x06001079 RID: 4217 RVA: 0x0006B4F0 File Offset: 0x000696F0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetGroupPrefix()
		{
			this.a = null;
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x0600107A RID: 4218 RVA: 0x0006B4FC File Offset: 0x000696FC
		// (set) Token: 0x0600107B RID: 4219 RVA: 0x0006B54A File Offset: 0x0006974A
		[Description("The text displayed in the group by box header.")]
		public string HeaderCaption
		{
			get
			{
				if (this.b != null)
				{
					return this.b;
				}
				if (this.CustomGroup != null)
				{
					return this.CustomGroup.HeaderCaption;
				}
				if (this.Column != null)
				{
					return this.Column.Caption;
				}
				return global::a.a("");
			}
			set
			{
				if (this.b != value)
				{
					this.b = value;
					if (this.a() != null)
					{
						this.a().n();
					}
				}
			}
		}

		// Token: 0x0600107C RID: 4220 RVA: 0x0006B574 File Offset: 0x00069774
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeHeaderCaption()
		{
			return this.b != null;
		}

		// Token: 0x0600107D RID: 4221 RVA: 0x0006B582 File Offset: 0x00069782
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetHeaderCaption()
		{
			this.b = null;
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x0006B58B File Offset: 0x0006978B
		// (set) Token: 0x0600107F RID: 4223 RVA: 0x0006B593 File Offset: 0x00069793
		[Description("Represents the format to use when rendering group row values.")]
		public string GroupFormatString
		{
			get
			{
				return base.BaseGroupFormatString;
			}
			set
			{
				base.BaseGroupFormatString = value;
			}
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x0006B59C File Offset: 0x0006979C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGroupFormatString()
		{
			return base.BaseShouldSerializeGroupFormatString();
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x0006B5A4 File Offset: 0x000697A4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetGroupFormatString()
		{
			base.BaseResetGroupFormatString();
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06001082 RID: 4226 RVA: 0x0006B5AC File Offset: 0x000697AC
		// (set) Token: 0x06001083 RID: 4227 RVA: 0x0006B5B9 File Offset: 0x000697B9
		[Description("Determines how values will be formatted in group header rows.")]
		public FormatMode GroupFormatMode
		{
			get
			{
				return JNSDA.a(base.BaseGroupFormatMode);
			}
			set
			{
				base.BaseGroupFormatMode = JNSDA.a(value);
			}
		}

		// Token: 0x06001084 RID: 4228 RVA: 0x0006B5C7 File Offset: 0x000697C7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGroupFormatMode()
		{
			return base.BaseShouldSerializeGroupFormatMode();
		}

		// Token: 0x06001085 RID: 4229 RVA: 0x0006B5CF File Offset: 0x000697CF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetGroupFormatMode()
		{
			base.BaseResetGroupFormatMode();
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x0006B5D7 File Offset: 0x000697D7
		// (set) Token: 0x06001087 RID: 4231 RVA: 0x0006B5E4 File Offset: 0x000697E4
		[Description("Determines how groups should be calculated.")]
		public GroupInterval GroupInterval
		{
			get
			{
				return JNSDA.a(base.BaseGroupInterval);
			}
			set
			{
				base.BaseGroupInterval = JNSDA.a(value);
			}
		}

		// Token: 0x06001088 RID: 4232 RVA: 0x0006B5F2 File Offset: 0x000697F2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool ShouldSerializeGroupInterval()
		{
			return base.ShouldSerializeBaseGroupInterval();
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x0006B5FA File Offset: 0x000697FA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ResetGroupInterval()
		{
			this.GroupInterval = GroupInterval.Default;
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x0006B603 File Offset: 0x00069803
		// (set) Token: 0x0600108B RID: 4235 RVA: 0x0006B610 File Offset: 0x00069810
		[DefaultValue(null)]
		[TypeConverter(typeof(CustomGroupConverter))]
		[Description("The CustomGroup used to create the group rows.")]
		[Editor(typeof(CustomGroupEditor), typeof(UITypeEditor))]
		public GridEXCustomGroup CustomGroup
		{
			get
			{
				return (GridEXCustomGroup)base.BaseCustomGroup;
			}
			set
			{
				base.BaseCustomGroup = value;
			}
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x0006B619 File Offset: 0x00069819
		internal GridEXGroupCollection a()
		{
			return (GridEXGroupCollection)base.BaseParentCollection;
		}

		// Token: 0x0600108D RID: 4237 RVA: 0x0006B626 File Offset: 0x00069826
		internal GridEXFormatStyle a()
		{
			if (this.Column != null)
			{
				return this.Column.GroupRowStyle;
			}
			return null;
		}

		// Token: 0x0600108E RID: 4238 RVA: 0x0006B63D File Offset: 0x0006983D
		internal GridEXTable a()
		{
			if (this.a != null)
			{
				return this.a;
			}
			return this.Table;
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x0006B654 File Offset: 0x00069854
		internal GridEX a()
		{
			GridEXTable gridEXTable = this.a();
			if (gridEXTable != null)
			{
				return gridEXTable.GridEX;
			}
			return null;
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x0006B673 File Offset: 0x00069873
		// (set) Token: 0x06001091 RID: 4241 RVA: 0x0006B680 File Offset: 0x00069880
		[TypeConverter(typeof(ColumnConverter))]
		[DefaultValue(null)]
		[Description("Represents the GridEXColumn in which the grouping occurs.")]
		[Editor(typeof(ColumnEditor), typeof(UITypeEditor))]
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

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x0006B689 File Offset: 0x00069889
		// (set) Token: 0x06001093 RID: 4243 RVA: 0x0006B696 File Offset: 0x00069896
		[Description("Represents the order in which groups will be sorted.")]
		[DefaultValue(SortOrder.Ascending)]
		public SortOrder SortOrder
		{
			get
			{
				return JNSDA.a(base.BaseSortOrder);
			}
			set
			{
				if (value == SortOrder.Unsorted)
				{
					throw new InvalidOperationException();
				}
				base.BaseSortOrder = JNSDA.a(value);
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06001094 RID: 4244 RVA: 0x0006B6AD File Offset: 0x000698AD
		[Browsable(false)]
		public GridEXTable Table
		{
			get
			{
				return (GridEXTable)base.CollectionOwner;
			}
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x0006B6BA File Offset: 0x000698BA
		internal bool a(GridEXTable A_1)
		{
			return A_1 == null || this.CustomGroup != null || (this.Column != null && (A_1 == this.Column.Table || A_1.CanGroupBy(this.Column)));
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x0006B6F1 File Offset: 0x000698F1
		public void Expand()
		{
			if (this.a() != null)
			{
				this.a().b(this);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06001097 RID: 4247 RVA: 0x0006B70D File Offset: 0x0006990D
		public void Collapse()
		{
			if (this.a() != null)
			{
				this.a().c(this);
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x0006B72C File Offset: 0x0006992C
		public GridEXGroup Clone()
		{
			return new GridEXGroup
			{
				AllowRemove = this.AllowRemove,
				Column = this.Column,
				CustomGroup = this.CustomGroup,
				GroupFormatMode = this.GroupFormatMode,
				GroupFormatString = this.GroupFormatString,
				GroupInterval = this.GroupInterval,
				GroupPrefix = this.GroupPrefix,
				HeaderCaption = this.HeaderCaption,
				SortOrder = this.SortOrder
			};
		}

		// Token: 0x0400059D RID: 1437
		private bool a;

		// Token: 0x0400059E RID: 1438
		private string a;

		// Token: 0x0400059F RID: 1439
		private string b;

		// Token: 0x040005A0 RID: 1440
		internal GridEXTable a;

		// Token: 0x040005A1 RID: 1441
		private static readonly SortOrder a = SortOrder.Ascending;
	}
}
