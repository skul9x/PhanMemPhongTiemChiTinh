using System;
using System.ComponentModel;
using System.Drawing.Design;
using Janus.Data;
using Janus.Windows.Common.Layouts;
using Janus.Windows.GridEX.Data;
using Janus.Windows.GridEX.Design;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000112 RID: 274
	public class GridEXSortKey : JanusSortFieldBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06001894 RID: 6292 RVA: 0x00098540 File Offset: 0x00096740
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return global::a.a("ᒼᓘᓛᓝᒴᓎᓢ") + this.Index;
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06001895 RID: 6293 RVA: 0x0009855C File Offset: 0x0009675C
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x06001896 RID: 6294 RVA: 0x0009855F File Offset: 0x0009675F
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001897 RID: 6295 RVA: 0x00098564 File Offset: 0x00096764
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			if (this.Table != null)
			{
				int num = (int)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒬᓘᓕᒲᓗᓍᓎᓡ"), typeof(int), -1);
				if (num >= 0 && num < this.Table.Columns.Count)
				{
					this.Column = this.Table.Columns[num];
				}
			}
			this.SortOrder = (SortOrder)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒼᓘᓛᓝᒸᓛᓍᓎᓛ"), typeof(SortOrder), SortOrder.Ascending);
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x000985F8 File Offset: 0x000967F8
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (this.Column != null)
			{
				info.AddValue(global::a.a("ᒬᓘᓕᒲᓗᓍᓎᓡ"), this.Column.Index);
			}
			if (this.SortOrder != SortOrder.Ascending)
			{
				info.AddValue(global::a.a("ᒼᓘᓛᓝᒸᓛᓍᓎᓛ"), this.SortOrder);
			}
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x00098651 File Offset: 0x00096851
		public GridEXSortKey() : this(null)
		{
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x0009865A File Offset: 0x0009685A
		public GridEXSortKey(GridEXColumn column) : this(column, SortOrder.Ascending)
		{
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x00098664 File Offset: 0x00096864
		public GridEXSortKey(GridEXColumn column, SortOrder sortOrder) : base(column, JNSDA.a(sortOrder))
		{
		}

		// Token: 0x0600189C RID: 6300 RVA: 0x00098673 File Offset: 0x00096873
		internal GridEXSortKeyCollection a()
		{
			return (GridEXSortKeyCollection)base.BaseParentCollection;
		}

		// Token: 0x0600189D RID: 6301 RVA: 0x00098680 File Offset: 0x00096880
		internal bool a(GridEXTable A_1)
		{
			return this.Column != null && this.Column.Table == A_1;
		}

		// Token: 0x0600189E RID: 6302 RVA: 0x0009869B File Offset: 0x0009689B
		internal GridEX a()
		{
			if (this.a() == null)
			{
				return null;
			}
			return this.a().a();
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x0600189F RID: 6303 RVA: 0x000986B2 File Offset: 0x000968B2
		// (set) Token: 0x060018A0 RID: 6304 RVA: 0x000986BF File Offset: 0x000968BF
		[DefaultValue(SortOrder.Ascending)]
		[Description("Represents the order in which values will be sorted.")]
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

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x060018A1 RID: 6305 RVA: 0x000986D6 File Offset: 0x000968D6
		// (set) Token: 0x060018A2 RID: 6306 RVA: 0x000986E3 File Offset: 0x000968E3
		[Description("Represents the GridEXColumn in which the sorting occurs.")]
		[TypeConverter(typeof(ColumnConverter))]
		[Editor(typeof(ColumnEditor), typeof(UITypeEditor))]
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

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x060018A3 RID: 6307 RVA: 0x000986EC File Offset: 0x000968EC
		[Browsable(false)]
		public GridEXTable Table
		{
			get
			{
				if (this.a != null)
				{
					return this.a;
				}
				return (GridEXTable)base.CollectionOwner;
			}
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x00098708 File Offset: 0x00096908
		internal void a(GridEXSortKeyCollection A_1)
		{
			base.BaseSetParentCollection(A_1);
		}

		// Token: 0x0400098B RID: 2443
		internal GridEXTable a;
	}
}
