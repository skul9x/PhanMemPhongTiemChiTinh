using System;
using System.Collections;
using System.Collections.Generic;

namespace SolrNet.Impl
{
	// Token: 0x020000EF RID: 239
	public class SpellCheckResults : ICollection<SpellCheckResult>, IEnumerable<SpellCheckResult>, IEnumerable
	{
		// Token: 0x17000112 RID: 274
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x00011E2C File Offset: 0x0001002C
		// (set) Token: 0x060004BD RID: 1213 RVA: 0x00011E43 File Offset: 0x00010043
		public string Collation { get; set; }

		// Token: 0x060004BE RID: 1214 RVA: 0x00011E4C File Offset: 0x0001004C
		public IEnumerator<SpellCheckResult> GetEnumerator()
		{
			return this.SpellChecks.GetEnumerator();
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x00011E69 File Offset: 0x00010069
		public void Add(SpellCheckResult item)
		{
			this.SpellChecks.Add(item);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00011E79 File Offset: 0x00010079
		public void Clear()
		{
			this.SpellChecks.Clear();
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00011E88 File Offset: 0x00010088
		public bool Contains(SpellCheckResult item)
		{
			return this.SpellChecks.Contains(item);
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00011EA6 File Offset: 0x000100A6
		public void CopyTo(SpellCheckResult[] array, int arrayIndex)
		{
			this.SpellChecks.CopyTo(array, arrayIndex);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00011EB8 File Offset: 0x000100B8
		public bool Remove(SpellCheckResult item)
		{
			return this.SpellChecks.Remove(item);
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00011ED8 File Offset: 0x000100D8
		public int Count
		{
			get
			{
				return this.SpellChecks.Count;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00011EF8 File Offset: 0x000100F8
		public bool IsReadOnly
		{
			get
			{
				return this.SpellChecks.IsReadOnly;
			}
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00011F18 File Offset: 0x00010118
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040001C0 RID: 448
		private readonly ICollection<SpellCheckResult> SpellChecks = new List<SpellCheckResult>();
	}
}
