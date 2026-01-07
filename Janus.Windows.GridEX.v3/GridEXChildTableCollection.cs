using System;
using Janus.Data;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000F1 RID: 241
	public class GridEXChildTableCollection : JanusChildTableCollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06001719 RID: 5913 RVA: 0x0008D0A1 File Offset: 0x0008B2A1
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x0600171A RID: 5914 RVA: 0x0008D0A4 File Offset: 0x0008B2A4
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x0600171B RID: 5915 RVA: 0x0008D0A7 File Offset: 0x0008B2A7
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒽᓊᓋᓕᓎ");
			}
		}

		// Token: 0x0600171C RID: 5916 RVA: 0x0008D0B4 File Offset: 0x0008B2B4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒽᓊᓋᓕᓎ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒽᓊᓋᓕᓎ") + num])
			{
				GridEXTable gridEXTable = new GridEXTable();
				base.BaseAdd(gridEXTable);
				num++;
				propertyValue.DeserializeObject(gridEXTable);
			}
			this.a();
		}

		// Token: 0x0600171D RID: 5917 RVA: 0x0008D128 File Offset: 0x0008B328
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				GridEXTable value = (GridEXTable)obj;
				info.AddValue(global::a.a("ᒽᓊᓋᓕᓎ") + num, value);
				num++;
			}
		}

		// Token: 0x0600171E RID: 5918 RVA: 0x0008D198 File Offset: 0x0008B398
		internal GridEXChildTableCollection(GridEXTable table) : base(table)
		{
		}

		// Token: 0x0600171F RID: 5919 RVA: 0x0008D1A4 File Offset: 0x0008B3A4
		private void a()
		{
			GridEX gridEX = this.GridEX;
			if (gridEX != null)
			{
				gridEX.at();
				gridEX.Refetch();
			}
		}

		// Token: 0x06001720 RID: 5920 RVA: 0x0008D1C7 File Offset: 0x0008B3C7
		public void Add(GridEXTable table)
		{
			base.BaseAdd(table);
			this.a();
		}

		// Token: 0x1700045A RID: 1114
		public GridEXTable this[int index]
		{
			get
			{
				return (GridEXTable)base.BaseGet(index);
			}
		}

		// Token: 0x1700045B RID: 1115
		public GridEXTable this[string key]
		{
			get
			{
				return (GridEXTable)base.BaseGet(key);
			}
		}

		// Token: 0x06001723 RID: 5923 RVA: 0x0008D1F3 File Offset: 0x0008B3F3
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.a();
		}

		// Token: 0x06001724 RID: 5924 RVA: 0x0008D201 File Offset: 0x0008B401
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
			this.a();
		}

		// Token: 0x06001725 RID: 5925 RVA: 0x0008D210 File Offset: 0x0008B410
		public void Remove(GridEXTable table)
		{
			if (table == null)
			{
				throw new ArgumentNullException();
			}
			base.BaseRemove(table);
			this.a();
		}

		// Token: 0x06001726 RID: 5926 RVA: 0x0008D228 File Offset: 0x0008B428
		public void Remove(string key)
		{
			base.BaseRemove(key);
			this.a();
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06001727 RID: 5927 RVA: 0x0008D237 File Offset: 0x0008B437
		public GridEXTable ParentTable
		{
			get
			{
				return (GridEXTable)base.BaseTable;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06001728 RID: 5928 RVA: 0x0008D244 File Offset: 0x0008B444
		public GridEX GridEX
		{
			get
			{
				if (this.ParentTable == null)
				{
					return null;
				}
				return this.ParentTable.GridEX;
			}
		}

		// Token: 0x06001729 RID: 5929 RVA: 0x0008D25B File Offset: 0x0008B45B
		public int IndexOf(GridEXTable table)
		{
			return base.BaseIndexOf(table);
		}

		// Token: 0x0600172A RID: 5930 RVA: 0x0008D264 File Offset: 0x0008B464
		public int IndexOf(string key)
		{
			return base.BaseIndexOf(key);
		}

		// Token: 0x0600172B RID: 5931 RVA: 0x0008D26D File Offset: 0x0008B46D
		public bool Contains(GridEXTable table)
		{
			return base.BaseContains(table);
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x0008D276 File Offset: 0x0008B476
		public bool Contains(string key)
		{
			return base.BaseContains(key);
		}
	}
}
