using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Data;
using Janus.Windows.GridEX.Design;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000FD RID: 253
	public class GridEXSelfReferencingSettings : JanusSelfReferencingSettingsBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x06001795 RID: 6037 RVA: 0x000910A3 File Offset: 0x0008F2A3
		internal GridEXSelfReferencingSettings(GridEXTable table) : base(table)
		{
		}

		// Token: 0x06001796 RID: 6038 RVA: 0x000910AC File Offset: 0x0008F2AC
		internal GridEXTable a()
		{
			return (GridEXTable)base.BaseTable;
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06001797 RID: 6039 RVA: 0x000910B9 File Offset: 0x0008F2B9
		// (set) Token: 0x06001798 RID: 6040 RVA: 0x000910C1 File Offset: 0x0008F2C1
		[Editor(typeof(ColumnEditor), typeof(UITypeEditor))]
		[DefaultValue(null)]
		[TypeConverter(typeof(ColumnConverter))]
		[Description("The column that contains the expand glyph. If this property is not set, the first visible column in the table is used.")]
		public GridEXColumn ExpandColumn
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

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06001799 RID: 6041 RVA: 0x000910CA File Offset: 0x0008F2CA
		// (set) Token: 0x0600179A RID: 6042 RVA: 0x000910D7 File Offset: 0x0008F2D7
		[Description("Determines how self referencing rows are grouped.")]
		[DefaultValue(HierarchicalGroupMode.ParentRows)]
		public HierarchicalGroupMode HierarchicalGroupMode
		{
			get
			{
				return JNSDA.a(base.BaseHierarchicalGroupMode);
			}
			set
			{
				base.BaseHierarchicalGroupMode = JNSDA.a(value);
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x0600179B RID: 6043 RVA: 0x000910E5 File Offset: 0x0008F2E5
		// (set) Token: 0x0600179C RID: 6044 RVA: 0x000910ED File Offset: 0x0008F2ED
		[DefaultValue("")]
		[Editor(typeof(DataMemberEditor), typeof(UITypeEditor))]
		[Description("The property in the datasource that returns the list of child rows when HierarchicalMode is SelfReferencingChildList.")]
		public string ChildListMember
		{
			get
			{
				return base.BaseChildListMember;
			}
			set
			{
				base.BaseChildListMember = value;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600179D RID: 6045 RVA: 0x000910F6 File Offset: 0x0008F2F6
		// (set) Token: 0x0600179E RID: 6046 RVA: 0x000910FE File Offset: 0x0008F2FE
		[Description("The property of the datasource that acts as child column in the self referencing relation.")]
		[DefaultValue("")]
		[Editor(typeof(DataMemberEditor), typeof(UITypeEditor))]
		public string ChildDataMember
		{
			get
			{
				return base.BaseChildMember;
			}
			set
			{
				base.BaseChildMember = value;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600179F RID: 6047 RVA: 0x00091107 File Offset: 0x0008F307
		// (set) Token: 0x060017A0 RID: 6048 RVA: 0x0009110F File Offset: 0x0008F30F
		[Editor(typeof(DataMemberEditor), typeof(UITypeEditor))]
		[DefaultValue("")]
		[Description("The property of the datasource that acts as parent column in the self referencing relation.")]
		public string ParentDataMember
		{
			get
			{
				return base.BaseParentMember;
			}
			set
			{
				base.BaseParentMember = value;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x060017A1 RID: 6049 RVA: 0x00091118 File Offset: 0x0008F318
		// (set) Token: 0x060017A2 RID: 6050 RVA: 0x00091120 File Offset: 0x0008F320
		[TypeConverter(typeof(ObjectTypeConverter))]
		[Description("The value that determines which rows are treated as first level rows.")]
		[DefaultValue(null)]
		[Editor(typeof(ObjectTypeEditor), typeof(UITypeEditor))]
		public object ParentRootValue
		{
			get
			{
				return base.BaseParentRootValue;
			}
			set
			{
				base.BaseParentRootValue = value;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x060017A3 RID: 6051 RVA: 0x00091129 File Offset: 0x0008F329
		// (set) Token: 0x060017A4 RID: 6052 RVA: 0x00091136 File Offset: 0x0008F336
		[DefaultValue(ParentRootMode.NullValue)]
		[Description("Determines how first level rows are calculated.")]
		public ParentRootMode ParentRootMode
		{
			get
			{
				return JNSDA.a(base.BaseParentRootMode);
			}
			set
			{
				base.BaseParentRootMode = JNSDA.a(value);
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x060017A5 RID: 6053 RVA: 0x00091144 File Offset: 0x0008F344
		// (set) Token: 0x060017A6 RID: 6054 RVA: 0x0009114C File Offset: 0x0008F34C
		[DefaultValue(false)]
		[Description("Specifies whether rows without parent should be treated as root rows.")]
		public bool TreatOrphanRowsAsRoot
		{
			get
			{
				return base.BaseTreatOrphanRowsAsRoot;
			}
			set
			{
				base.BaseTreatOrphanRowsAsRoot = value;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x060017A7 RID: 6055 RVA: 0x00091155 File Offset: 0x0008F355
		// (set) Token: 0x060017A8 RID: 6056 RVA: 0x0009115D File Offset: 0x0008F35D
		[DefaultValue(false)]
		public bool AutoSizeColumnOnExpand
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

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x060017A9 RID: 6057 RVA: 0x00091166 File Offset: 0x0008F366
		// (set) Token: 0x060017AA RID: 6058 RVA: 0x00091173 File Offset: 0x0008F373
		[DefaultValue(SelfReferencingAggregationMode.AllRows)]
		public SelfReferencingAggregationMode AggregationMode
		{
			get
			{
				return JNSDA.a(base.BaseAggregationMode);
			}
			set
			{
				if (!Enum.IsDefined(typeof(SelfReferencingAggregationMode), value))
				{
					throw new InvalidEnumArgumentException();
				}
				base.BaseAggregationMode = JNSDA.a(value);
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x060017AB RID: 6059 RVA: 0x0009119E File Offset: 0x0008F39E
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return global::a.a("ᒼᓎᓕᓏᒻᓎᓏᓎᓛᓎᓗᓌᓒᓗᓐᒼᓎᓝᓝᓒᓗᓐᓜ");
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x060017AC RID: 6060 RVA: 0x000911AA File Offset: 0x0008F3AA
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x060017AD RID: 6061 RVA: 0x000911AD File Offset: 0x0008F3AD
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x000911B0 File Offset: 0x0008F3B0
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			this.ChildDataMember = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓑᓒᓕᓍᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), typeof(string), global::a.a(""));
			this.ChildListMember = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒬᓑᓒᓕᓍᒵᓒᓜᓝᒶᓎᓖᓋᓎᓛ"), typeof(string), global::a.a(""));
			int num = (int)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒮᓡᓙᓊᓗᓍᒬᓘᓕᓞᓖᓗ"), typeof(int), -1);
			if (num >= 0 && num < this.a.Columns.Count)
			{
				this.ExpandColumn = this.a.Columns[num];
			}
			this.HierarchicalGroupMode = (HierarchicalGroupMode)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒱᓒᓎᓛᓊᓛᓌᓑᓒᓌᓊᓕᒰᓛᓘᓞᓙᒶᓘᓍᓎ"), typeof(HierarchicalGroupMode), HierarchicalGroupMode.ParentRows);
			this.AggregationMode = (SelfReferencingAggregationMode)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓐᓐᓛᓎᓐᓊᓝᓒᓘᓗᒶᓘᓍᓎ"), typeof(SelfReferencingAggregationMode), SelfReferencingAggregationMode.AllRows);
			this.ParentDataMember = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒹᓊᓛᓎᓗᓝᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), typeof(string), global::a.a(""));
			this.ParentRootMode = (ParentRootMode)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒹᓊᓛᓎᓗᓝᒻᓘᓘᓝᒶᓘᓍᓎ"), typeof(ParentRootMode), ParentRootMode.NullValue);
			string typeName = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒹᓊᓛᓎᓗᓝᒻᓘᓘᓝᒿᓊᓕᓞᓎᒽᓢᓙᓎ"), typeof(string), global::a.a(""));
			if (typeName == global::a.a(""))
			{
				this.ParentRootValue = null;
			}
			else
			{
				string value = (string)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒹᓊᓛᓎᓗᓝᒻᓘᓘᓝᒿᓊᓕᓞᓎ"), typeof(string), null);
				try
				{
					this.ParentRootValue = PropertyValue.ConvertValue(value, Type.GetType(typeName));
				}
				catch
				{
				}
			}
			this.TreatOrphanRowsAsRoot = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒽᓛᓎᓊᓝᒸᓛᓙᓑᓊᓗᒻᓘᓠᓜᒪᓜᒻᓘᓘᓝ"), typeof(bool), false);
			this.a = (bool)JanusLayoutReader.GetPropertyValue(reader, global::a.a("ᒪᓞᓝᓘᒼᓒᓣᓎᒬᓘᓕᓞᓖᓗᒸᓗᒮᓡᓙᓊᓗᓍ"), typeof(bool), false);
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x00091404 File Offset: 0x0008F604
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.a)
			{
				info.AddValue(global::a.a("ᒪᓞᓝᓘᒼᓒᓣᓎᒬᓘᓕᓞᓖᓗᒸᓗᒮᓡᓙᓊᓗᓍ"), this.a);
			}
			if (this.ChildDataMember.Length > 0)
			{
				info.AddValue(global::a.a("ᒬᓑᓒᓕᓍᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), this.ChildDataMember);
			}
			if (this.ChildListMember.Length > 0)
			{
				info.AddValue(global::a.a("ᒬᓑᓒᓕᓍᒵᓒᓜᓝᒶᓎᓖᓋᓎᓛ"), this.ChildListMember);
			}
			if (this.ExpandColumn != null)
			{
				info.AddValue(global::a.a("ᒮᓡᓙᓊᓗᓍᒬᓘᓕᓞᓖᓗ"), this.ExpandColumn.Index);
			}
			if (this.HierarchicalGroupMode != HierarchicalGroupMode.ParentRows)
			{
				info.AddValue(global::a.a("ᒱᓒᓎᓛᓊᓛᓌᓑᓒᓌᓊᓕᒰᓛᓘᓞᓙᒶᓘᓍᓎ"), this.HierarchicalGroupMode);
			}
			if (this.ParentDataMember.Length > 0)
			{
				info.AddValue(global::a.a("ᒹᓊᓛᓎᓗᓝᒭᓊᓝᓊᒶᓎᓖᓋᓎᓛ"), this.ParentDataMember);
			}
			if (this.ParentRootMode != ParentRootMode.NullValue)
			{
				info.AddValue(global::a.a("ᒹᓊᓛᓎᓗᓝᒻᓘᓘᓝᒶᓘᓍᓎ"), this.ParentRootMode);
			}
			if (this.AggregationMode != SelfReferencingAggregationMode.AllRows)
			{
				info.AddValue(global::a.a("ᒪᓐᓐᓛᓎᓐᓊᓝᓒᓘᓗᒶᓘᓍᓎ"), this.AggregationMode);
			}
			if (this.ParentRootValue != null)
			{
				if (!(this.ParentRootValue is string))
				{
					info.AddValue(global::a.a("ᒹᓊᓛᓎᓗᓝᒻᓘᓘᓝᒿᓊᓕᓞᓎᒽᓢᓙᓎ"), this.ParentRootValue.GetType().FullName);
				}
				info.AddValue(global::a.a("ᒹᓊᓛᓎᓗᓝᒻᓘᓘᓝᒿᓊᓕᓞᓎ"), this.ParentRootValue);
			}
			if (this.TreatOrphanRowsAsRoot)
			{
				info.AddValue(global::a.a("ᒽᓛᓎᓊᓝᒸᓛᓙᓑᓊᓗᒻᓘᓠᓜᒪᓜᒻᓘᓘᓝ"), this.TreatOrphanRowsAsRoot);
			}
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x000915A0 File Offset: 0x0008F7A0
		internal bool a()
		{
			return this.ChildDataMember.Length > 0 || this.ChildListMember.Length > 0 || this.ExpandColumn != null || this.HierarchicalGroupMode != HierarchicalGroupMode.ParentRows || this.ParentDataMember.Length > 0 || this.ParentRootMode != ParentRootMode.NullValue || this.ParentRootValue != null || this.TreatOrphanRowsAsRoot;
		}

		// Token: 0x040008FE RID: 2302
		private GridEXColumn a;

		// Token: 0x040008FF RID: 2303
		private bool a;

		// Token: 0x04000900 RID: 2304
		internal GridEXTable a;
	}
}
