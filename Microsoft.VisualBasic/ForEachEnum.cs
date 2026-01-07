using System;
using System.Collections;
using System.ComponentModel;

namespace Microsoft.VisualBasic
{
	// Token: 0x02000079 RID: 121
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal sealed class ForEachEnum : IEnumerator, IDisposable
	{
		// Token: 0x060003C6 RID: 966 RVA: 0x00017440 File Offset: 0x00016440
		void IDisposable.Dispose()
		{
			if (!this.mDisposed)
			{
				this.mCollectionObject.RemoveIterator(this.WeakRef);
				this.mDisposed = true;
			}
			this.mCurrent = null;
			this.mNext = null;
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00017470 File Offset: 0x00016470
		public ForEachEnum(Collection coll)
		{
			this.mDisposed = false;
			this.mCollectionObject = coll;
			this.Reset();
		}

		// Token: 0x060003C8 RID: 968 RVA: 0x0001748C File Offset: 0x0001648C
		public bool MoveNext()
		{
			if (this.mDisposed)
			{
				return false;
			}
			if (this.mAtBeginning)
			{
				this.mAtBeginning = false;
				this.mNext = this.mCollectionObject.GetFirstListNode();
			}
			if (this.mNext == null)
			{
				this.Dispose();
				return false;
			}
			this.mCurrent = this.mNext;
			if (this.mCurrent != null)
			{
				this.mNext = this.mCurrent.m_Next;
				return true;
			}
			this.Dispose();
			return false;
		}

		// Token: 0x060003C9 RID: 969 RVA: 0x00017504 File Offset: 0x00016504
		public void Reset()
		{
			if (this.mDisposed)
			{
				this.mCollectionObject.AddIterator(this.WeakRef);
				this.mDisposed = false;
			}
			this.mCurrent = null;
			this.mNext = null;
			this.mAtBeginning = true;
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0001753C File Offset: 0x0001653C
		public object Current
		{
			get
			{
				if (this.mCurrent == null)
				{
					return null;
				}
				return this.mCurrent.m_Value;
			}
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00017560 File Offset: 0x00016560
		public void Adjust(Collection.Node Node, ForEachEnum.AdjustIndexType Type)
		{
			if (Node == null)
			{
				return;
			}
			if (this.mDisposed)
			{
				return;
			}
			switch (Type)
			{
			case ForEachEnum.AdjustIndexType.Insert:
				if (this.mCurrent != null && Node == this.mCurrent.m_Next)
				{
					this.mNext = Node;
				}
				break;
			case ForEachEnum.AdjustIndexType.Remove:
				if (Node != this.mCurrent)
				{
					if (Node == this.mNext)
					{
						this.mNext = this.mNext.m_Next;
					}
				}
				break;
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x000175D0 File Offset: 0x000165D0
		internal void AdjustOnListCleared()
		{
			this.mNext = null;
		}

		// Token: 0x0400034B RID: 843
		private bool mDisposed;

		// Token: 0x0400034C RID: 844
		private Collection mCollectionObject;

		// Token: 0x0400034D RID: 845
		private Collection.Node mCurrent;

		// Token: 0x0400034E RID: 846
		private Collection.Node mNext;

		// Token: 0x0400034F RID: 847
		private bool mAtBeginning;

		// Token: 0x04000350 RID: 848
		internal WeakReference WeakRef;

		// Token: 0x0200007A RID: 122
		internal enum AdjustIndexType
		{
			// Token: 0x04000352 RID: 850
			Insert,
			// Token: 0x04000353 RID: 851
			Remove
		}
	}
}
