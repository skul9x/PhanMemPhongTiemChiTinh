using System;
using System.Collections.Generic;
using Janus.Data;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000061 RID: 97
	public class GridEXColumnCollection : JanusFieldCollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000F9E RID: 3998 RVA: 0x000683C7 File Offset: 0x000665C7
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000F9F RID: 3999 RVA: 0x000683CA File Offset: 0x000665CA
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000FA0 RID: 4000 RVA: 0x000683D0 File Offset: 0x000665D0
		internal int a()
		{
			int num = 0;
			foreach (object obj in this)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				if (gridEXColumn.Visible)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000FA1 RID: 4001 RVA: 0x0006842C File Offset: 0x0006662C
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒬᓘᓕᓞᓖᓗ");
			}
		}

		// Token: 0x06000FA2 RID: 4002 RVA: 0x00068438 File Offset: 0x00066638
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.a = true;
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒬᓘᓕᓞᓖᓗ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒬᓘᓕᓞᓖᓗ") + num])
			{
				GridEXColumn gridEXColumn = new GridEXColumn();
				base.BaseAdd(gridEXColumn);
				gridEXColumn.b = num;
				num++;
			}
			num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒬᓘᓕᓞᓖᓗ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒬᓘᓕᓞᓖᓗ") + num])
			{
				propertyValue.DeserializeObject(this[num]);
				num++;
			}
			this.a = false;
			this.a();
			this.b();
			this.e();
			this.c();
		}

		// Token: 0x06000FA3 RID: 4003 RVA: 0x0006851C File Offset: 0x0006671C
		private void a()
		{
			List<GridEXColumn> list = new List<GridEXColumn>();
			GridEXColumn[] array = new GridEXColumn[base.Count];
			for (int i = 0; i < base.Count; i++)
			{
				GridEXColumn gridEXColumn = this[i];
				if (gridEXColumn.b >= 0 && gridEXColumn.b < array.Length)
				{
					if (array[gridEXColumn.b] == null)
					{
						array[gridEXColumn.b] = gridEXColumn;
					}
					else
					{
						list.Add(gridEXColumn);
					}
				}
				else
				{
					list.Add(gridEXColumn);
				}
			}
			if (list.Count > 0)
			{
				foreach (GridEXColumn gridEXColumn2 in list)
				{
					for (int j = 0; j < array.Length; j++)
					{
						if (array[j] == null)
						{
							array[j] = gridEXColumn2;
							gridEXColumn2.b = j;
							break;
						}
					}
				}
			}
		}

		// Token: 0x06000FA4 RID: 4004 RVA: 0x000685FC File Offset: 0x000667FC
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				GridEXColumn value = (GridEXColumn)obj;
				info.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗ") + num, value);
				num++;
			}
		}

		// Token: 0x06000FA5 RID: 4005 RVA: 0x0006866C File Offset: 0x0006686C
		internal GridEXColumnCollection(GridEXTable table) : base(table)
		{
		}

		// Token: 0x06000FA6 RID: 4006 RVA: 0x00068678 File Offset: 0x00066878
		public void AddRange(GridEXColumn[] columns)
		{
			foreach (GridEXColumn gridEXColumn in columns)
			{
				base.BaseAdd(gridEXColumn);
				gridEXColumn.b = gridEXColumn.Index;
			}
			this.b();
			this.c();
			this.e();
			this.d();
		}

		// Token: 0x06000FA7 RID: 4007 RVA: 0x000686C4 File Offset: 0x000668C4
		private void b()
		{
			this.a = null;
			this.b = null;
			foreach (object obj in this)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				if (gridEXColumn.CardCaption)
				{
					if (this.a == null)
					{
						this.a = gridEXColumn;
					}
					else
					{
						gridEXColumn.g();
					}
				}
				if (gridEXColumn.CardIcon)
				{
					if (this.b == null)
					{
						this.b = gridEXColumn;
					}
					else
					{
						gridEXColumn.h();
					}
				}
			}
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x00068760 File Offset: 0x00066960
		private void c()
		{
			if (!this.a && this.a() != null)
			{
				this.a().g();
			}
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x0006877D File Offset: 0x0006697D
		public void Insert(int index, GridEXColumn column)
		{
			base.BaseInsert(index, column);
		}

		// Token: 0x06000FAA RID: 4010 RVA: 0x00068787 File Offset: 0x00066987
		protected override bool OnInsert(int index, object value)
		{
			if (!(value is GridEXColumn))
			{
				return false;
			}
			if (base.OnInsert(index, value))
			{
				if (index >= 0 && index < base.Count)
				{
					this.b(index);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000FAB RID: 4011 RVA: 0x000687B4 File Offset: 0x000669B4
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			if (this.a)
			{
				return;
			}
			GridEXColumn gridEXColumn = (GridEXColumn)value;
			gridEXColumn.b = gridEXColumn.Index;
			this.b();
			this.e();
			if (this.GridEX != null)
			{
				this.GridEX.l(true);
			}
		}

		// Token: 0x06000FAC RID: 4012 RVA: 0x00068805 File Offset: 0x00066A05
		public GridEXColumn Add()
		{
			return this.Add(string.Empty);
		}

		// Token: 0x06000FAD RID: 4013 RVA: 0x00068814 File Offset: 0x00066A14
		public GridEXColumn Add(string key)
		{
			GridEXColumn gridEXColumn = new GridEXColumn(key);
			base.BaseAdd(gridEXColumn);
			return gridEXColumn;
		}

		// Token: 0x06000FAE RID: 4014 RVA: 0x00068834 File Offset: 0x00066A34
		public GridEXColumn Add(string dataMember, ColumnType columnType)
		{
			GridEXColumn gridEXColumn = new GridEXColumn(dataMember, columnType);
			base.BaseAdd(gridEXColumn);
			return gridEXColumn;
		}

		// Token: 0x06000FAF RID: 4015 RVA: 0x00068854 File Offset: 0x00066A54
		public GridEXColumn Add(string dataMember, ColumnType columnType, EditType editType)
		{
			GridEXColumn gridEXColumn = new GridEXColumn(dataMember, columnType, editType);
			base.BaseAdd(gridEXColumn);
			return gridEXColumn;
		}

		// Token: 0x06000FB0 RID: 4016 RVA: 0x00068873 File Offset: 0x00066A73
		public void Add(GridEXColumn column)
		{
			if (column == null)
			{
				throw new ArgumentNullException();
			}
			if (column.a() != null)
			{
				throw new InvalidOperationException();
			}
			base.BaseAdd(column);
		}

		// Token: 0x17000351 RID: 849
		public GridEXColumn this[int index]
		{
			get
			{
				return (GridEXColumn)base.BaseGet(index);
			}
		}

		// Token: 0x17000352 RID: 850
		public GridEXColumn this[string key]
		{
			get
			{
				return (GridEXColumn)base.BaseGet(key);
			}
		}

		// Token: 0x06000FB3 RID: 4019 RVA: 0x000688B0 File Offset: 0x00066AB0
		protected override void OnClearComplete()
		{
			base.OnClearComplete();
			if (this.a)
			{
				return;
			}
			this.a = null;
			this.b = null;
			this.c();
			this.e();
			if (this.GridEX != null)
			{
				this.GridEX.bo();
			}
		}

		// Token: 0x06000FB4 RID: 4020 RVA: 0x000688F0 File Offset: 0x00066AF0
		internal void a(GridEXColumn[] A_1)
		{
			base.BaseReplaceElements(A_1);
			for (int i = 0; i < base.Count; i++)
			{
				GridEXColumn gridEXColumn = this[i];
				gridEXColumn.b = i;
			}
			this.d();
		}

		// Token: 0x06000FB5 RID: 4021 RVA: 0x0006892A File Offset: 0x00066B2A
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}

		// Token: 0x06000FB6 RID: 4022 RVA: 0x00068933 File Offset: 0x00066B33
		public void Remove(string key)
		{
			base.BaseRemove(key);
		}

		// Token: 0x06000FB7 RID: 4023 RVA: 0x0006893C File Offset: 0x00066B3C
		public void Remove(GridEXColumn column)
		{
			base.BaseRemove(column);
		}

		// Token: 0x06000FB8 RID: 4024 RVA: 0x00068948 File Offset: 0x00066B48
		protected override bool OnRemove(int index, object value)
		{
			if (base.OnRemove(index, value))
			{
				GridEXColumn gridEXColumn = (GridEXColumn)value;
				this.a(gridEXColumn.Position);
				return true;
			}
			return false;
		}

		// Token: 0x06000FB9 RID: 4025 RVA: 0x00068978 File Offset: 0x00066B78
		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			GridEXColumn gridEXColumn = (GridEXColumn)value;
			if (this.a == gridEXColumn)
			{
				this.a = null;
			}
			if (this.b == gridEXColumn)
			{
				this.b = null;
			}
			this.c();
			this.e();
			this.GridEX.bo();
		}

		// Token: 0x06000FBA RID: 4026 RVA: 0x000689CC File Offset: 0x00066BCC
		internal void a(int A_1)
		{
			if (A_1 < 0)
			{
				return;
			}
			foreach (object obj in this)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				if (gridEXColumn.b > A_1)
				{
					gridEXColumn.b--;
				}
			}
		}

		// Token: 0x06000FBB RID: 4027 RVA: 0x00068A38 File Offset: 0x00066C38
		internal void b(int A_1)
		{
			if (A_1 < 0)
			{
				return;
			}
			foreach (object obj in this)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				if (gridEXColumn.Position >= A_1)
				{
					gridEXColumn.b++;
				}
			}
		}

		// Token: 0x06000FBC RID: 4028 RVA: 0x00068AA4 File Offset: 0x00066CA4
		internal GridEXTable a()
		{
			return (GridEXTable)base.BaseTable;
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000FBD RID: 4029 RVA: 0x00068AB4 File Offset: 0x00066CB4
		public GridEX GridEX
		{
			get
			{
				GridEXTable gridEXTable = this.a();
				if (gridEXTable == null)
				{
					return null;
				}
				return gridEXTable.GridEX;
			}
		}

		// Token: 0x06000FBE RID: 4030 RVA: 0x00068AD3 File Offset: 0x00066CD3
		internal void d()
		{
			if (this.a() != null)
			{
				this.a().d();
			}
		}

		// Token: 0x06000FBF RID: 4031 RVA: 0x00068AE8 File Offset: 0x00066CE8
		public GridEXColumn GetColumnInPosition(int position)
		{
			foreach (object obj in this)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				if (gridEXColumn.Position == position)
				{
					return gridEXColumn;
				}
			}
			return null;
		}

		// Token: 0x06000FC0 RID: 4032 RVA: 0x00068B48 File Offset: 0x00066D48
		internal GridEXColumn a()
		{
			for (int i = base.Count - 1; i >= 0; i--)
			{
				GridEXColumn columnInPosition = this.GetColumnInPosition(i);
				if (columnInPosition != null && columnInPosition.Visible)
				{
					return columnInPosition;
				}
			}
			return null;
		}

		// Token: 0x06000FC1 RID: 4033 RVA: 0x00068B7E File Offset: 0x00066D7E
		internal void a(GridEXColumn A_1)
		{
			if (this.a() != null)
			{
				this.a().h();
			}
		}

		// Token: 0x06000FC2 RID: 4034 RVA: 0x00068B93 File Offset: 0x00066D93
		private void e()
		{
			if (this.GridEX != null && this.GridEX.ColumnAutoResize)
			{
				this.a().d = true;
			}
		}

		// Token: 0x06000FC3 RID: 4035 RVA: 0x00068BB6 File Offset: 0x00066DB6
		public bool Contains(string key)
		{
			return base.BaseContains(key);
		}

		// Token: 0x06000FC4 RID: 4036 RVA: 0x00068BBF File Offset: 0x00066DBF
		public bool Contains(GridEXColumn column)
		{
			return base.BaseContains(column);
		}

		// Token: 0x0400054D RID: 1357
		private bool a;

		// Token: 0x0400054E RID: 1358
		internal GridEXColumn a;

		// Token: 0x0400054F RID: 1359
		internal GridEXColumn b;
	}
}
