using System;
using System.Collections;
using System.Collections.Generic;

namespace SolrNet
{
	// Token: 0x02000092 RID: 146
	public class PivotFields : IEnumerable<string>, IEnumerable
	{
		// Token: 0x0600032E RID: 814 RVA: 0x00009B27 File Offset: 0x00007D27
		public PivotFields(string first, string second, params string[] rest)
		{
			this.First = first;
			this.Second = second;
			this.Rest = rest;
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00009D20 File Offset: 0x00007F20
		public IEnumerator<string> GetEnumerator()
		{
			yield return this.First;
			yield return this.Second;
			foreach (string i in this.Rest)
			{
				yield return i;
			}
			yield break;
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00009F18 File Offset: 0x00008118
		IEnumerator IEnumerable.GetEnumerator()
		{
			yield return this.First;
			yield return this.Second;
			foreach (string i in this.Rest)
			{
				yield return i;
			}
			yield break;
		}

		// Token: 0x0400014B RID: 331
		public readonly string First;

		// Token: 0x0400014C RID: 332
		public readonly string Second;

		// Token: 0x0400014D RID: 333
		public readonly IEnumerable<string> Rest;
	}
}
