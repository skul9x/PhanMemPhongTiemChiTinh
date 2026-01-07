using System;
using System.Collections;
using System.Collections.Generic;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000183 RID: 387
	public abstract class ExcelRowColumnCollectionBase<T> : ExcelRowColumnCollectionBase, IEnumerable<T> where T : ExcelColumnRowBase
	{
		// Token: 0x06000C7F RID: 3199 RVA: 0x00047E2C File Offset: 0x00046E2C
		internal ExcelRowColumnCollectionBase(ExcelWorksheet A_0) : base(A_0)
		{
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000C80 RID: 3200 RVA: 0x00047E40 File Offset: 0x00046E40
		protected List<T> Items
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x00047E48 File Offset: 0x00046E48
		protected sealed override ICollection ItemsCore
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000C82 RID: 3202
		protected abstract void AdjustArraySize(int index);

		// Token: 0x17000141 RID: 321
		public T this[int index]
		{
			get
			{
				this.AdjustArraySize(index);
				return this.Items[index];
			}
		}

		// Token: 0x06000C84 RID: 3204
		protected abstract int ParseName(string name);

		// Token: 0x17000142 RID: 322
		public T this[string name]
		{
			get
			{
				return this[this.ParseName(name)];
			}
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x00047E74 File Offset: 0x00046E74
		protected sealed override void DeleteInternalCore(int index)
		{
			this.RemoveComments(index);
			this.Items.RemoveAt(index);
			this.FixAllIndexes(index, -1);
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x00047E91 File Offset: 0x00046E91
		protected virtual void RemoveComments(int index)
		{
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x00047E94 File Offset: 0x00046E94
		private new void a(int A_0, int A_1)
		{
			for (int i = A_0; i < this.a.Count; i++)
			{
				T t = this.a[i];
				t.f += A_1;
				t.g = null;
			}
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x00047EE3 File Offset: 0x00046EE3
		protected void FixAllIndexes(int index, int offset)
		{
			this.a(index, offset);
			this.FixMergedRegionsIndexes(index, offset);
			this.FixPageBreaksIndexes(index, offset);
		}

		// Token: 0x06000C8A RID: 3210
		protected abstract void FixMergedRegionsIndexes(int index, int offset);

		// Token: 0x06000C8B RID: 3211
		protected abstract void FixPageBreaksIndexes(int index, int offset);

		// Token: 0x06000C8C RID: 3212 RVA: 0x00047EFD File Offset: 0x00046EFD
		internal sealed override ExcelColumnRowBase GetItem(int index)
		{
			return this[index];
		}

		// Token: 0x06000C8D RID: 3213 RVA: 0x00047F0B File Offset: 0x00046F0B
		public new IEnumerator<T> GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x0400084C RID: 2124
		private new readonly List<T> a = new List<T>();
	}
}
