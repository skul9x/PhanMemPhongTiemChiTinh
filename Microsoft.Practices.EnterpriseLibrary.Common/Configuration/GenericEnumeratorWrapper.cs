using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x0200002D RID: 45
	internal class GenericEnumeratorWrapper<T> : IEnumerator<T>, IDisposable, IEnumerator
	{
		// Token: 0x06000115 RID: 277 RVA: 0x00004640 File Offset: 0x00003640
		internal GenericEnumeratorWrapper(IEnumerator wrappedEnumerator)
		{
			this.wrappedEnumerator = wrappedEnumerator;
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000116 RID: 278 RVA: 0x0000464F File Offset: 0x0000364F
		T IEnumerator<!0>.Current
		{
			get
			{
				return (T)((object)this.wrappedEnumerator.Current);
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00004661 File Offset: 0x00003661
		void IDisposable.Dispose()
		{
			this.wrappedEnumerator = null;
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000118 RID: 280 RVA: 0x0000466A File Offset: 0x0000366A
		object IEnumerator.Current
		{
			get
			{
				return this.wrappedEnumerator.Current;
			}
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00004677 File Offset: 0x00003677
		bool IEnumerator.MoveNext()
		{
			return this.wrappedEnumerator.MoveNext();
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00004684 File Offset: 0x00003684
		void IEnumerator.Reset()
		{
			this.wrappedEnumerator.Reset();
		}

		// Token: 0x0400003D RID: 61
		private IEnumerator wrappedEnumerator;
	}
}
