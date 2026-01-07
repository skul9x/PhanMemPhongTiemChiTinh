using System;
using System.Collections;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX
{
	// Token: 0x020000AA RID: 170
	public class GridEXColumnSetCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06001333 RID: 4915 RVA: 0x0007A530 File Offset: 0x00078730
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06001334 RID: 4916 RVA: 0x0007A533 File Offset: 0x00078733
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06001335 RID: 4917 RVA: 0x0007A536 File Offset: 0x00078736
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝ");
			}
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x0007A544 File Offset: 0x00078744
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				GridEXColumnSet value = (GridEXColumnSet)obj;
				info.AddValue(global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝ") + num, value);
				num++;
			}
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x0007A5B4 File Offset: 0x000787B4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.Clear();
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝ") + num])
			{
				GridEXColumnSet gridEXColumnSet = new GridEXColumnSet();
				base.InnerList.Add(gridEXColumnSet);
				gridEXColumnSet.a(this);
				gridEXColumnSet.b = num;
				gridEXColumnSet.d = num;
				num++;
			}
			num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒬᓘᓕᓞᓖᓗᒼᓎᓝ") + num])
			{
				propertyValue.DeserializeObject(this[num]);
				num++;
			}
			this.d();
			this.e();
			this.a();
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x0007A694 File Offset: 0x00078894
		internal GridEXColumnSetCollection(GridEXTable table)
		{
			this.a = table;
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x0007A6A3 File Offset: 0x000788A3
		internal GridEX a()
		{
			if (this.a == null)
			{
				return null;
			}
			return this.a.GridEX;
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x0007A6BC File Offset: 0x000788BC
		internal void a(int A_1)
		{
			if (A_1 < 0)
			{
				return;
			}
			foreach (object obj in this)
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
				if (gridEXColumnSet.d > A_1)
				{
					gridEXColumnSet.d--;
				}
			}
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x0007A728 File Offset: 0x00078928
		internal void b(int A_1)
		{
			if (A_1 < 0)
			{
				return;
			}
			foreach (object obj in this)
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
				if (gridEXColumnSet.d >= A_1)
				{
					gridEXColumnSet.d++;
				}
			}
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x0007A794 File Offset: 0x00078994
		internal void a()
		{
			if (this.a != null && this.a.CellLayoutMode == CellLayoutMode.UseColumnSets)
			{
				this.a.d();
			}
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x0007A7B8 File Offset: 0x000789B8
		public GridEXColumnSet Add()
		{
			GridEXColumnSet gridEXColumnSet = new GridEXColumnSet();
			this.Add(gridEXColumnSet);
			return gridEXColumnSet;
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x0007A7D4 File Offset: 0x000789D4
		public void Add(GridEXColumnSet columnSet)
		{
			if (columnSet == null)
			{
				throw new ArgumentNullException();
			}
			if (columnSet.a() != null)
			{
				throw new InvalidOperationException();
			}
			base.InnerList.Add(columnSet);
			columnSet.a(this);
			columnSet.b = base.Count - 1;
			columnSet.d = columnSet.b;
			this.d();
			this.e();
			this.a();
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x0007A838 File Offset: 0x00078A38
		public void AddRange(GridEXColumnSet[] columnSets)
		{
			for (int i = 0; i < columnSets.Length; i++)
			{
				if (columnSets[i].a() == null)
				{
					base.InnerList.Add(columnSets[i]);
					columnSets[i].a(this);
					columnSets[i].b = base.Count - 1;
					columnSets[i].d = base.Count - 1;
				}
			}
			this.d();
			this.e();
			this.a();
		}

		// Token: 0x170003E2 RID: 994
		public GridEXColumnSet this[int index]
		{
			get
			{
				return (GridEXColumnSet)base.InnerList[index];
			}
		}

		// Token: 0x170003E3 RID: 995
		public GridEXColumnSet this[string key]
		{
			get
			{
				foreach (object obj in this)
				{
					GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
					if (string.Compare(gridEXColumnSet.Key, key, true) == 0)
					{
						return gridEXColumnSet;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x0007A924 File Offset: 0x00078B24
		public GridEXColumnSet GetColumnSetInPosition(int position)
		{
			foreach (object obj in this)
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
				if (gridEXColumnSet.d == position)
				{
					return gridEXColumnSet;
				}
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x0007A988 File Offset: 0x00078B88
		internal void a(ArrayList A_1)
		{
			GridEXColumnSet[] array = new GridEXColumnSet[base.Count];
			base.InnerList.CopyTo(array);
			foreach (GridEXColumnSet gridEXColumnSet in array)
			{
				gridEXColumnSet.f = true;
			}
			base.InnerList.Clear();
			foreach (object obj in A_1)
			{
				GridEXColumnSet gridEXColumnSet2 = (GridEXColumnSet)obj;
				base.InnerList.Add(gridEXColumnSet2);
				gridEXColumnSet2.f = false;
				gridEXColumnSet2.a(this);
				gridEXColumnSet2.b = base.Count - 1;
				gridEXColumnSet2.d = base.Count - 1;
			}
			foreach (GridEXColumnSet gridEXColumnSet3 in array)
			{
				if (gridEXColumnSet3.f)
				{
					gridEXColumnSet3.Clear();
					gridEXColumnSet3.a(null);
				}
			}
			this.d();
			this.e();
			this.a();
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x0007AA9C File Offset: 0x00078C9C
		protected override void OnClear()
		{
			foreach (object obj in this)
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
				gridEXColumnSet.Clear();
				gridEXColumnSet.a(null);
			}
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x0007AAF8 File Offset: 0x00078CF8
		protected override void OnClearComplete()
		{
			this.d();
			this.e();
			this.a();
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x0007AB0C File Offset: 0x00078D0C
		public new void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x0007AB1B File Offset: 0x00078D1B
		public void Remove(GridEXColumnSet columnSet)
		{
			this.a(columnSet.d);
			columnSet.Clear();
			columnSet.a(null);
			base.InnerList.Remove(columnSet);
			this.c();
			this.d();
			this.e();
			this.a();
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x0007AB5C File Offset: 0x00078D5C
		internal void b()
		{
			foreach (object obj in this)
			{
				GridEXColumnSet gridEXColumnSet = (GridEXColumnSet)obj;
				gridEXColumnSet.f();
			}
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x0007ABB0 File Offset: 0x00078DB0
		private void c()
		{
			for (int i = 0; i < base.Count; i++)
			{
				this[i].b = i;
			}
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x0007ABDC File Offset: 0x00078DDC
		internal void d()
		{
			if (this.a == null)
			{
				return;
			}
			GridEXColumnSet[] array = new GridEXColumnSet[base.Count];
			for (int i = 0; i < base.Count; i++)
			{
				GridEXColumnSet gridEXColumnSet = this[i];
				array[gridEXColumnSet.d] = gridEXColumnSet;
			}
			GridEXColumnCollection columns = this.a.Columns;
			foreach (object obj in columns)
			{
				GridEXColumn gridEXColumn = (GridEXColumn)obj;
				gridEXColumn.c = -1;
			}
			int num = 0;
			this.a = 0;
			if (this.a != null && this.a() != null)
			{
				if (this.a().ColumnSetNavigation == ColumnSetNavigation.Row && this.a().View == View.TableView)
				{
					for (int j = 0; j < this.a.ColumnSetRowCount; j++)
					{
						for (int k = 0; k < base.Count; k++)
						{
							GridEXColumnSet gridEXColumnSet2 = array[k];
							if (gridEXColumnSet2 != null)
							{
								for (int l = 0; l < gridEXColumnSet2.ColumnCount; l++)
								{
									GridEXColumn gridEXColumn2 = gridEXColumnSet2[j, l];
									if (gridEXColumn2 != null && gridEXColumn2.c == -1)
									{
										gridEXColumn2.c = num;
										this.a++;
										num++;
									}
								}
							}
						}
					}
					return;
				}
				for (int m = 0; m < base.Count; m++)
				{
					GridEXColumnSet gridEXColumnSet3 = array[m];
					for (int n = 0; n < this.a.ColumnSetRowCount; n++)
					{
						for (int num2 = 0; num2 < gridEXColumnSet3.ColumnCount; num2++)
						{
							GridEXColumn gridEXColumn3 = gridEXColumnSet3[n, num2];
							if (gridEXColumn3 != null && gridEXColumn3.c == -1)
							{
								gridEXColumn3.c = num;
								this.a++;
								num++;
							}
						}
					}
				}
			}
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x0007ADCC File Offset: 0x00078FCC
		internal int a()
		{
			return this.a;
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x0007ADD4 File Offset: 0x00078FD4
		internal void a(GridEXColumnSet A_1)
		{
			if (this.a != null)
			{
				this.a.g();
			}
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x0007ADE9 File Offset: 0x00078FE9
		private void e()
		{
			if (this.a() != null && this.a().ColumnAutoResize)
			{
				this.a.d = true;
			}
		}

		// Token: 0x040006D0 RID: 1744
		internal GridEXTable a;

		// Token: 0x040006D1 RID: 1745
		private int a;
	}
}
