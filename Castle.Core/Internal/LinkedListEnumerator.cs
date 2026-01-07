using System;
using System.Collections;

namespace Castle.Core.Internal
{
	// Token: 0x0200001B RID: 27
	internal class LinkedListEnumerator : IEnumerator
	{
		// Token: 0x06000068 RID: 104 RVA: 0x00002925 File Offset: 0x00001925
		public LinkedListEnumerator(LinkNode node)
		{
			this.internalhead = node;
			this.Reset();
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000293A File Offset: 0x0000193A
		public void Reset()
		{
			this._current = this.internalhead;
			this._isFirst = true;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x0600006A RID: 106 RVA: 0x0000294F File Offset: 0x0000194F
		public object Current
		{
			get
			{
				return this._current.Value;
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x0000295C File Offset: 0x0000195C
		public bool MoveNext()
		{
			if (this._current == null)
			{
				return false;
			}
			if (!this._isFirst)
			{
				this._current = this._current.Next;
			}
			else
			{
				this._isFirst = false;
			}
			return this._current != null;
		}

		// Token: 0x0400001D RID: 29
		private LinkNode internalhead;

		// Token: 0x0400001E RID: 30
		private LinkNode _current;

		// Token: 0x0400001F RID: 31
		private bool _isFirst;
	}
}
