using System;
using Janus.Data;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200010F RID: 271
	public class GridEXSortKeyCollection : JanusSortFieldCollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06001880 RID: 6272 RVA: 0x00098270 File Offset: 0x00096470
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06001881 RID: 6273 RVA: 0x00098273 File Offset: 0x00096473
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06001882 RID: 6274 RVA: 0x00098276 File Offset: 0x00096476
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒼᓘᓛᓝᒴᓎᓢ");
			}
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x00098284 File Offset: 0x00096484
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒼᓘᓛᓝᒴᓎᓢ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒼᓘᓛᓝᒴᓎᓢ") + num])
			{
				GridEXSortKey gridEXSortKey = new GridEXSortKey();
				gridEXSortKey.a = this.a();
				propertyValue.DeserializeObject(gridEXSortKey);
				gridEXSortKey.a = null;
				base.BaseAdd(gridEXSortKey);
				num++;
			}
		}

		// Token: 0x06001884 RID: 6276 RVA: 0x000982FC File Offset: 0x000964FC
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				GridEXSortKey value = (GridEXSortKey)obj;
				info.AddValue(global::a.a("ᒼᓘᓛᓝᒴᓎᓢ") + num, value);
				num++;
			}
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x0009836C File Offset: 0x0009656C
		internal GridEXSortKeyCollection(GridEXTable table) : base(table)
		{
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x00098375 File Offset: 0x00096575
		internal GridEXTable a()
		{
			return (GridEXTable)base.BaseTable;
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x00098382 File Offset: 0x00096582
		internal GridEX a()
		{
			if (this.a() != null)
			{
				return this.a().GridEX;
			}
			return null;
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x00098399 File Offset: 0x00096599
		public int Add(GridEXSortKey sortKey)
		{
			return base.BaseAdd(sortKey);
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x000983A2 File Offset: 0x000965A2
		public GridEXSortKey Add(GridEXColumn column)
		{
			return this.Add(column, SortOrder.Ascending);
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x000983AC File Offset: 0x000965AC
		public GridEXSortKey Add(GridEXColumn column, SortOrder sortOrder)
		{
			GridEXSortKey gridEXSortKey = new GridEXSortKey(column, sortOrder);
			this.Add(gridEXSortKey);
			return gridEXSortKey;
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x000983CA File Offset: 0x000965CA
		public GridEXSortKey Add(string columnKey)
		{
			return this.Add(columnKey, SortOrder.Ascending);
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x000983D4 File Offset: 0x000965D4
		public GridEXSortKey Add(string columnKey, SortOrder sortOrder)
		{
			GridEXColumn gridEXColumn = this.a().Columns[columnKey];
			if (gridEXColumn == null)
			{
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓌᓘᓕᓞᓖᓗᒉᓠᓒᓝᓑᒉᒴᓎᓢᒉᒐ") + columnKey + global::a.a("ᒐᒉᓒᓗᒉᓝᓑᓎᒉᓝᓊᓋᓕᓎᒗ"));
			}
			return this.Add(gridEXColumn, sortOrder);
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x00098420 File Offset: 0x00096620
		public void AddRange(GridEXSortKey[] sortKeys)
		{
			foreach (GridEXSortKey sortField in sortKeys)
			{
				base.BaseAdd(sortField);
			}
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x00098449 File Offset: 0x00096649
		public void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x00098458 File Offset: 0x00096658
		public void Remove(GridEXSortKey sortKey)
		{
			base.BaseRemove(sortKey);
		}

		// Token: 0x17000493 RID: 1171
		public GridEXSortKey this[int index]
		{
			get
			{
				return (GridEXSortKey)base.BaseGet(index);
			}
		}

		// Token: 0x17000494 RID: 1172
		public GridEXSortKey this[GridEXColumn column]
		{
			get
			{
				foreach (object obj in this)
				{
					GridEXSortKey gridEXSortKey = (GridEXSortKey)obj;
					if (gridEXSortKey.Column == column)
					{
						return gridEXSortKey;
					}
				}
				return null;
			}
		}

		// Token: 0x17000495 RID: 1173
		public GridEXSortKey this[string columnKey]
		{
			get
			{
				foreach (object obj in this)
				{
					GridEXSortKey gridEXSortKey = (GridEXSortKey)obj;
					if (gridEXSortKey.Column != null && string.Compare(gridEXSortKey.Column.Key, columnKey, true) == 0)
					{
						return gridEXSortKey;
					}
				}
				return null;
			}
		}
	}
}
