using System;
using System.Collections;

namespace GemBox.Spreadsheet
{
	// Token: 0x0200018A RID: 394
	public abstract class PageBreakCollection : IEnumerable
	{
		// Token: 0x06000CC7 RID: 3271 RVA: 0x00048CC9 File Offset: 0x00047CC9
		internal PageBreakCollection()
		{
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000CC8 RID: 3272
		protected abstract IList ItemsCore { get; }

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000CC9 RID: 3273 RVA: 0x00048CD1 File Offset: 0x00047CD1
		public int Count
		{
			get
			{
				return this.ItemsCore.Count;
			}
		}

		// Token: 0x06000CCA RID: 3274 RVA: 0x00048CDE File Offset: 0x00047CDE
		public void Clear()
		{
			this.ItemsCore.Clear();
		}

		// Token: 0x06000CCB RID: 3275 RVA: 0x00048CEB File Offset: 0x00047CEB
		public void RemoveAt(int index)
		{
			this.ItemsCore.RemoveAt(index);
		}

		// Token: 0x06000CCC RID: 3276 RVA: 0x00048CF9 File Offset: 0x00047CF9
		public IEnumerator GetEnumerator()
		{
			return this.ItemsCore.GetEnumerator();
		}
	}
}
