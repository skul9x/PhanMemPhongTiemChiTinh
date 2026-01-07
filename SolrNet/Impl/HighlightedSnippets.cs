using System;
using System.Collections;
using System.Collections.Generic;

namespace SolrNet.Impl
{
	// Token: 0x02000075 RID: 117
	public class HighlightedSnippets : IDictionary<string, ICollection<string>>, ICollection<KeyValuePair<string, ICollection<string>>>, IEnumerable<KeyValuePair<string, ICollection<string>>>, IEnumerable
	{
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x06000281 RID: 641 RVA: 0x00006F3C File Offset: 0x0000513C
		public IDictionary<string, ICollection<string>> Snippets
		{
			get
			{
				return this.fields;
			}
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00006F54 File Offset: 0x00005154
		public IEnumerator<KeyValuePair<string, ICollection<string>>> GetEnumerator()
		{
			return this.fields.GetEnumerator();
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00006F74 File Offset: 0x00005174
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00006F8C File Offset: 0x0000518C
		public void Add(KeyValuePair<string, ICollection<string>> item)
		{
			this.fields.Add(item);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00006F9C File Offset: 0x0000519C
		public void Clear()
		{
			this.fields.Clear();
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00006FAC File Offset: 0x000051AC
		public bool Contains(KeyValuePair<string, ICollection<string>> item)
		{
			return this.fields.Contains(item);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00006FCA File Offset: 0x000051CA
		public void CopyTo(KeyValuePair<string, ICollection<string>>[] array, int arrayIndex)
		{
			this.fields.CopyTo(array, arrayIndex);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00006FDC File Offset: 0x000051DC
		public bool Remove(KeyValuePair<string, ICollection<string>> item)
		{
			return this.fields.Remove(item);
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x06000289 RID: 649 RVA: 0x00006FFC File Offset: 0x000051FC
		public int Count
		{
			get
			{
				return this.fields.Count;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0000701C File Offset: 0x0000521C
		public bool IsReadOnly
		{
			get
			{
				return this.fields.IsReadOnly;
			}
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000703C File Offset: 0x0000523C
		public bool ContainsKey(string key)
		{
			return this.fields.ContainsKey(key);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000705A File Offset: 0x0000525A
		public void Add(string key, ICollection<string> value)
		{
			this.fields.Add(key, value);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000706C File Offset: 0x0000526C
		public bool Remove(string key)
		{
			return this.fields.Remove(key);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000708C File Offset: 0x0000528C
		public bool TryGetValue(string key, out ICollection<string> value)
		{
			return this.fields.TryGetValue(key, out value);
		}

		// Token: 0x170000C9 RID: 201
		public ICollection<string> this[string key]
		{
			get
			{
				return this.fields[key];
			}
			set
			{
				this.fields[key] = value;
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000291 RID: 657 RVA: 0x000070DC File Offset: 0x000052DC
		public ICollection<string> Keys
		{
			get
			{
				return this.fields.Keys;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000292 RID: 658 RVA: 0x000070FC File Offset: 0x000052FC
		public ICollection<ICollection<string>> Values
		{
			get
			{
				return this.fields.Values;
			}
		}

		// Token: 0x04000110 RID: 272
		private readonly IDictionary<string, ICollection<string>> fields = new Dictionary<string, ICollection<string>>();
	}
}
