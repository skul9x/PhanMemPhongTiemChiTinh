using System;

namespace System.Windows.Forms.PropertyGridInternal
{
	// Token: 0x02000504 RID: 1284
	internal class GridEntryCollection : GridItemCollection
	{
		// Token: 0x0600547A RID: 21626 RVA: 0x00161864 File Offset: 0x0015FA64
		public GridEntryCollection(GridEntry owner, GridEntry[] entries) : base(entries)
		{
			this.owner = owner;
		}

		// Token: 0x0600547B RID: 21627 RVA: 0x00161884 File Offset: 0x0015FA84
		public void AddRange(GridEntry[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			GridItem[] entries;
			if (this.entries != null)
			{
				GridEntry[] array = new GridEntry[this.entries.Length + value.Length];
				this.entries.CopyTo(array, 0);
				value.CopyTo(array, this.entries.Length);
				entries = array;
				this.entries = entries;
				return;
			}
			entries = (GridEntry[])value.Clone();
			this.entries = entries;
		}

		// Token: 0x0600547C RID: 21628 RVA: 0x001618F4 File Offset: 0x0015FAF4
		public void Clear()
		{
			GridItem[] entries = new GridEntry[0];
			this.entries = entries;
		}

		// Token: 0x0600547D RID: 21629 RVA: 0x0016190F File Offset: 0x0015FB0F
		public void CopyTo(Array dest, int index)
		{
			this.entries.CopyTo(dest, index);
		}

		// Token: 0x0600547E RID: 21630 RVA: 0x0016191E File Offset: 0x0015FB1E
		internal GridEntry GetEntry(int index)
		{
			return (GridEntry)this.entries[index];
		}

		// Token: 0x0600547F RID: 21631 RVA: 0x0016192D File Offset: 0x0015FB2D
		internal int GetEntry(GridEntry child)
		{
			return Array.IndexOf<GridItem>(this.entries, child);
		}

		// Token: 0x06005480 RID: 21632 RVA: 0x0016193B File Offset: 0x0015FB3B
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06005481 RID: 21633 RVA: 0x0016194C File Offset: 0x0015FB4C
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.owner != null && this.entries != null)
			{
				for (int i = 0; i < this.entries.Length; i++)
				{
					if (this.entries[i] != null)
					{
						((GridEntry)this.entries[i]).Dispose();
						this.entries[i] = null;
					}
				}
				GridItem[] entries = new GridEntry[0];
				this.entries = entries;
			}
		}

		// Token: 0x06005482 RID: 21634 RVA: 0x001619B4 File Offset: 0x0015FBB4
		~GridEntryCollection()
		{
			this.Dispose(false);
		}

		// Token: 0x040036FE RID: 14078
		private GridEntry owner;
	}
}
