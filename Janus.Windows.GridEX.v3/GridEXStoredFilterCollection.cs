using System;
using Janus.Data;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200000E RID: 14
	public class GridEXStoredFilterCollection : JanusStoredFilterCollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x00030818 File Offset: 0x0002EA18
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x0003081B File Offset: 0x0002EA1B
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0003081E File Offset: 0x0002EA1E
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛ");
			}
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0003082C File Offset: 0x0002EA2C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛ") + num])
			{
				GridEXStoredFilter gridEXStoredFilter = new GridEXStoredFilter();
				base.List.Add(gridEXStoredFilter);
				num++;
				propertyValue.DeserializeObject(gridEXStoredFilter);
			}
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00030898 File Offset: 0x0002EA98
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				GridEXStoredFilter value = (GridEXStoredFilter)obj;
				info.AddValue(global::a.a("ᒼᓝᓘᓛᓎᓍᒯᓒᓕᓝᓎᓛ") + num, value);
				num++;
			}
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00030908 File Offset: 0x0002EB08
		internal GridEXStoredFilterCollection(GridEXTable table) : base(table)
		{
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x00030911 File Offset: 0x0002EB11
		internal GridEXTable a()
		{
			return (GridEXTable)base.BaseTable;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0003091E File Offset: 0x0002EB1E
		public int IndexOf(GridEXStoredFilter storedFilter)
		{
			return base.BaseIndexOf(storedFilter);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x00030927 File Offset: 0x0002EB27
		public int IndexOf(string key)
		{
			return base.BaseIndexOf(key);
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00030930 File Offset: 0x0002EB30
		public void Remove(string key)
		{
			base.BaseRemove(key);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x00030939 File Offset: 0x0002EB39
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x00030942 File Offset: 0x0002EB42
		public void Add(GridEXStoredFilter storedFilter)
		{
			base.BaseAdd(storedFilter);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0003094C File Offset: 0x0002EB4C
		public void AddRange(GridEXStoredFilter[] storedFilters)
		{
			foreach (GridEXStoredFilter storedFilter in storedFilters)
			{
				base.BaseAdd(storedFilter);
			}
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x00030975 File Offset: 0x0002EB75
		public void Remove(GridEXStoredFilter storedFilter)
		{
			base.BaseRemove(storedFilter);
		}

		// Token: 0x170000E4 RID: 228
		public GridEXStoredFilter this[int index]
		{
			get
			{
				return (GridEXStoredFilter)base.BaseGet(index);
			}
		}

		// Token: 0x170000E5 RID: 229
		public GridEXStoredFilter this[string key]
		{
			get
			{
				return (GridEXStoredFilter)base.BaseGet(key);
			}
		}
	}
}
