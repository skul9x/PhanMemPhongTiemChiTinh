using System;
using System.Collections;

namespace NetSpell.SpellChecker.Dictionary.Affix
{
	// Token: 0x02000004 RID: 4
	public class AffixEntryEnumerator : IEnumerator
	{
		// Token: 0x0600002C RID: 44 RVA: 0x00003358 File Offset: 0x00002358
		public AffixEntryEnumerator(AffixEntryCollection mappings)
		{
			this.Local = mappings;
			this.Base = this.Local.GetEnumerator();
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00003384 File Offset: 0x00002384
		public AffixEntry Current
		{
			get
			{
				return (AffixEntry)this.Base.Current;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000033A4 File Offset: 0x000023A4
		object IEnumerator.Current
		{
			get
			{
				return this.Base.Current;
			}
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000033BC File Offset: 0x000023BC
		public bool MoveNext()
		{
			return this.Base.MoveNext();
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000033D4 File Offset: 0x000023D4
		bool IEnumerator.MoveNext()
		{
			return this.Base.MoveNext();
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000033EC File Offset: 0x000023EC
		public void Reset()
		{
			this.Base.Reset();
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00003404 File Offset: 0x00002404
		void IEnumerator.Reset()
		{
			this.Base.Reset();
		}

		// Token: 0x04000014 RID: 20
		private IEnumerator Base;

		// Token: 0x04000015 RID: 21
		private IEnumerable Local;
	}
}
