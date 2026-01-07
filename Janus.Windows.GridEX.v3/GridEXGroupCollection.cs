using System;
using Janus.Data;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000A7 RID: 167
	public class GridEXGroupCollection : JanusGroupCollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06001302 RID: 4866 RVA: 0x00079C27 File Offset: 0x00077E27
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06001303 RID: 4867 RVA: 0x00079C2A File Offset: 0x00077E2A
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06001304 RID: 4868 RVA: 0x00079C2D File Offset: 0x00077E2D
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒰᓛᓘᓞᓙ");
			}
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x00079C3C File Offset: 0x00077E3C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒰᓛᓘᓞᓙ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒰᓛᓘᓞᓙ") + num])
			{
				GridEXGroup gridEXGroup = new GridEXGroup();
				gridEXGroup.a = this.a();
				propertyValue.DeserializeObject(gridEXGroup);
				gridEXGroup.a = null;
				base.BaseAdd(gridEXGroup);
				num++;
			}
		}

		// Token: 0x06001306 RID: 4870 RVA: 0x00079CB4 File Offset: 0x00077EB4
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				GridEXGroup value = (GridEXGroup)obj;
				info.AddValue(global::a.a("ᒰᓛᓘᓞᓙ") + num, value);
				num++;
			}
		}

		// Token: 0x06001307 RID: 4871 RVA: 0x00079D24 File Offset: 0x00077F24
		internal GridEXGroupCollection(GridEXTable table) : base(table)
		{
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x00079D2D File Offset: 0x00077F2D
		internal GridEXTable a()
		{
			return (GridEXTable)base.BaseTable;
		}

		// Token: 0x06001309 RID: 4873 RVA: 0x00079D3A File Offset: 0x00077F3A
		internal GridEX a()
		{
			if (this.a() != null)
			{
				return this.a().GridEX;
			}
			return null;
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x00079D51 File Offset: 0x00077F51
		public int Add(GridEXGroup group)
		{
			return base.BaseAdd(group);
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x00079D5A File Offset: 0x00077F5A
		public GridEXGroup Add(GridEXColumn column)
		{
			return this.Add(column, SortOrder.Ascending);
		}

		// Token: 0x0600130C RID: 4876 RVA: 0x00079D64 File Offset: 0x00077F64
		public GridEXGroup Add(GridEXColumn column, SortOrder order)
		{
			GridEXGroup gridEXGroup = new GridEXGroup(column, order);
			base.BaseAdd(gridEXGroup);
			return gridEXGroup;
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x00079D82 File Offset: 0x00077F82
		public GridEXGroup Add(string columnKey)
		{
			return this.Add(columnKey, SortOrder.Ascending);
		}

		// Token: 0x0600130E RID: 4878 RVA: 0x00079D8C File Offset: 0x00077F8C
		public GridEXGroup Add(string columnKey, SortOrder sortOrder)
		{
			GridEXColumn gridEXColumn = this.a().Columns[columnKey];
			if (gridEXColumn == null)
			{
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓌᓘᓕᓞᓖᓗᒉᓠᓒᓝᓑᒉᒴᓎᓢᒉᒐ") + columnKey + global::a.a("ᒐᒉᓒᓗᒉᓝᓑᓎᒉᒽᓊᓋᓕᓎᒗ"));
			}
			return this.Add(gridEXColumn, sortOrder);
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x00079DD8 File Offset: 0x00077FD8
		protected override bool OnInsert(int index, object value)
		{
			GridEXGroup gridEXGroup = (GridEXGroup)value;
			if (this.a() != null && this.a().View != View.TableView)
			{
				throw new InvalidOperationException(global::a.a("ᒰᓛᓘᓞᓙᓜᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓒᓗᒉᓌᓊᓛᓍᒉᓟᓒᓎᓠ"));
			}
			return (this.a() == null || this.a().UpdateData()) && base.OnInsert(index, value);
		}

		// Token: 0x06001310 RID: 4880 RVA: 0x00079E30 File Offset: 0x00078030
		public void AddRange(GridEXGroup[] groups)
		{
			if (groups.Length > 0 && this.a() != null && this.a().View != View.TableView)
			{
				throw new InvalidOperationException(global::a.a("ᒰᓛᓘᓞᓙᓜᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓊᓍᓍᓎᓍᒉᓒᓗᒉᓌᓊᓛᓍᒉᓟᓒᓎᓠ"));
			}
			if (this.a() != null && !this.a().UpdateData())
			{
				return;
			}
			foreach (GridEXGroup gridEXGroup in groups)
			{
				if (gridEXGroup == null)
				{
					throw new ArgumentNullException();
				}
				base.BaseAdd(gridEXGroup);
			}
		}

		// Token: 0x06001311 RID: 4881 RVA: 0x00079EA1 File Offset: 0x000780A1
		public void Insert(int index, GridEXGroup group)
		{
			if (index > base.Count)
			{
				index = base.Count;
			}
			base.BaseInsert(index, group);
		}

		// Token: 0x06001312 RID: 4882 RVA: 0x00079EBC File Offset: 0x000780BC
		internal void a(int A_1, GridEXGroup A_2)
		{
			if (A_1 == A_2.Index || A_1 == A_2.Index + 1)
			{
				return;
			}
			if (A_1 > A_2.Index)
			{
				A_1--;
			}
			base.BaseRemove(A_2);
			base.BaseInsert(A_1, A_2);
		}

		// Token: 0x06001313 RID: 4883 RVA: 0x00079EF0 File Offset: 0x000780F0
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06001314 RID: 4884 RVA: 0x00079EF9 File Offset: 0x000780F9
		public void Remove(GridEXGroup group)
		{
			base.BaseRemove(group);
		}

		// Token: 0x170003D3 RID: 979
		public GridEXGroup this[int index]
		{
			get
			{
				return (GridEXGroup)base.BaseGet(index);
			}
		}

		// Token: 0x170003D4 RID: 980
		public GridEXGroup this[GridEXColumn column]
		{
			get
			{
				foreach (object obj in this)
				{
					GridEXGroup gridEXGroup = (GridEXGroup)obj;
					if (gridEXGroup.Column == column)
					{
						return gridEXGroup;
					}
				}
				return null;
			}
		}

		// Token: 0x170003D5 RID: 981
		public GridEXGroup this[string columnKey]
		{
			get
			{
				return (GridEXGroup)base.BaseGet(columnKey);
			}
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x00079F7E File Offset: 0x0007817E
		private void a()
		{
			if (this.a() != null)
			{
				this.a().n();
				this.a().V();
			}
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x00079F9E File Offset: 0x0007819E
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			this.a();
		}

		// Token: 0x0600131A RID: 4890 RVA: 0x00079FAC File Offset: 0x000781AC
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			this.a();
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x00079FBC File Offset: 0x000781BC
		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			this.a();
		}
	}
}
