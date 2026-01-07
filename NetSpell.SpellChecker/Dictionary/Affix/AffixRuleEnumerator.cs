using System;
using System.Collections;

namespace NetSpell.SpellChecker.Dictionary.Affix
{
	// Token: 0x02000016 RID: 22
	public class AffixRuleEnumerator : IDictionaryEnumerator, IEnumerator
	{
		// Token: 0x0600010C RID: 268 RVA: 0x000069E0 File Offset: 0x000059E0
		internal AffixRuleEnumerator(AffixRuleCollection enumerable)
		{
			this.innerEnumerator = enumerable.InnerHash.GetEnumerator();
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00006A04 File Offset: 0x00005A04
		public string Key
		{
			get
			{
				return (string)this.innerEnumerator.Key;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600010E RID: 270 RVA: 0x00006A24 File Offset: 0x00005A24
		object IDictionaryEnumerator.Key
		{
			get
			{
				return this.Key;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00006A38 File Offset: 0x00005A38
		public AffixRule Value
		{
			get
			{
				return (AffixRule)this.innerEnumerator.Value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00006A58 File Offset: 0x00005A58
		object IDictionaryEnumerator.Value
		{
			get
			{
				return this.Value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00006A6C File Offset: 0x00005A6C
		public DictionaryEntry Entry
		{
			get
			{
				return this.innerEnumerator.Entry;
			}
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00006A84 File Offset: 0x00005A84
		public void Reset()
		{
			this.innerEnumerator.Reset();
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00006A9C File Offset: 0x00005A9C
		public bool MoveNext()
		{
			return this.innerEnumerator.MoveNext();
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00006AB4 File Offset: 0x00005AB4
		public object Current
		{
			get
			{
				return this.innerEnumerator.Current;
			}
		}

		// Token: 0x04000052 RID: 82
		private IDictionaryEnumerator innerEnumerator;
	}
}
