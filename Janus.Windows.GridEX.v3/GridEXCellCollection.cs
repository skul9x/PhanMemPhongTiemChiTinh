using System;
using System.Collections;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000065 RID: 101
	public class GridEXCellCollection : ICollection, IEnumerable
	{
		// Token: 0x06000FEE RID: 4078 RVA: 0x00069094 File Offset: 0x00067294
		internal GridEXCellCollection(GridEXRow row)
		{
			this.a = row;
			if (row.Table != null)
			{
				this.a = new GridEXCell[row.Table.Columns.Count];
				return;
			}
			this.a = new GridEXCell[0];
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x000690D4 File Offset: 0x000672D4
		internal void a()
		{
			this.a = null;
			foreach (GridEXCell gridEXCell in this.a)
			{
				if (gridEXCell != null)
				{
					gridEXCell.a();
				}
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x0006910A File Offset: 0x0006730A
		public GridEXRow Row
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000361 RID: 865
		public GridEXCell this[int index]
		{
			get
			{
				if (this.a[index] == null)
				{
					this.a[index] = new GridEXCell(this.a, this.a.Table.Columns[index]);
				}
				return this.a[index];
			}
		}

		// Token: 0x17000362 RID: 866
		public GridEXCell this[string columnKey]
		{
			get
			{
				if (this.a != null)
				{
					GridEXColumn gridEXColumn = this.a.Table.Columns[columnKey];
					return this[gridEXColumn.Index];
				}
				throw new InvalidOperationException();
			}
		}

		// Token: 0x17000363 RID: 867
		public GridEXCell this[GridEXColumn column]
		{
			get
			{
				if (this.a.Table == column.Table)
				{
					return this[column.Index];
				}
				return null;
			}
		}

		// Token: 0x06000FF4 RID: 4084 RVA: 0x000691B1 File Offset: 0x000673B1
		void ICollection.CopyTo(Array array, int index)
		{
			this.a.CopyTo(array, index);
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x000691C0 File Offset: 0x000673C0
		public int Count
		{
			get
			{
				return this.a.Length;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x000691CA File Offset: 0x000673CA
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06000FF7 RID: 4087 RVA: 0x000691D7 File Offset: 0x000673D7
		object ICollection.SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x06000FF8 RID: 4088 RVA: 0x000691E4 File Offset: 0x000673E4
		IEnumerator IEnumerable.GetEnumerator()
		{
			if (this.a != null && this.a.Table != null)
			{
				foreach (object obj in this.a.Table.Columns)
				{
					GridEXColumn gridEXColumn = (GridEXColumn)obj;
					if (this.a[gridEXColumn.Index] == null)
					{
						this.a[gridEXColumn.Index] = new GridEXCell(this.a, gridEXColumn);
					}
				}
			}
			return this.a.GetEnumerator();
		}

		// Token: 0x04000550 RID: 1360
		private GridEXCell[] a;

		// Token: 0x04000551 RID: 1361
		private GridEXRow a;
	}
}
