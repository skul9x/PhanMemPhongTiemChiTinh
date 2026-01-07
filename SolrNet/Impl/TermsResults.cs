using System;
using System.Collections;
using System.Collections.Generic;

namespace SolrNet.Impl
{
	// Token: 0x02000086 RID: 134
	public class TermsResults : ICollection<TermsResult>, IEnumerable<TermsResult>, IEnumerable
	{
		// Token: 0x060002FE RID: 766 RVA: 0x00009120 File Offset: 0x00007320
		public IEnumerator<TermsResult> GetEnumerator()
		{
			return this.Terms.GetEnumerator();
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0000913D File Offset: 0x0000733D
		public void Add(TermsResult item)
		{
			this.Terms.Add(item);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x0000914D File Offset: 0x0000734D
		public void Clear()
		{
			this.Terms.Clear();
		}

		// Token: 0x06000301 RID: 769 RVA: 0x0000915C File Offset: 0x0000735C
		public bool Contains(TermsResult item)
		{
			return this.Terms.Contains(item);
		}

		// Token: 0x06000302 RID: 770 RVA: 0x0000917A File Offset: 0x0000737A
		public void CopyTo(TermsResult[] array, int arrayIndex)
		{
			this.Terms.CopyTo(array, arrayIndex);
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000918C File Offset: 0x0000738C
		public bool Remove(TermsResult item)
		{
			return this.Terms.Remove(item);
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000304 RID: 772 RVA: 0x000091AC File Offset: 0x000073AC
		public int Count
		{
			get
			{
				return this.Terms.Count;
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000305 RID: 773 RVA: 0x000091CC File Offset: 0x000073CC
		public bool IsReadOnly
		{
			get
			{
				return this.Terms.IsReadOnly;
			}
		}

		// Token: 0x06000306 RID: 774 RVA: 0x000091EC File Offset: 0x000073EC
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000137 RID: 311
		private readonly ICollection<TermsResult> Terms = new List<TermsResult>();
	}
}
