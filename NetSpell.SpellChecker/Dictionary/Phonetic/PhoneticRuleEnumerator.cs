using System;
using System.Collections;

namespace NetSpell.SpellChecker.Dictionary.Phonetic
{
	// Token: 0x02000015 RID: 21
	public class PhoneticRuleEnumerator : IEnumerator
	{
		// Token: 0x06000105 RID: 261 RVA: 0x0000691C File Offset: 0x0000591C
		public PhoneticRuleEnumerator(PhoneticRuleCollection mappings)
		{
			this.Local = mappings;
			this.Base = this.Local.GetEnumerator();
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00006948 File Offset: 0x00005948
		public PhoneticRule Current
		{
			get
			{
				return (PhoneticRule)this.Base.Current;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00006968 File Offset: 0x00005968
		object IEnumerator.Current
		{
			get
			{
				return this.Base.Current;
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00006980 File Offset: 0x00005980
		public bool MoveNext()
		{
			return this.Base.MoveNext();
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00006998 File Offset: 0x00005998
		bool IEnumerator.MoveNext()
		{
			return this.Base.MoveNext();
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000069B0 File Offset: 0x000059B0
		public void Reset()
		{
			this.Base.Reset();
		}

		// Token: 0x0600010B RID: 267 RVA: 0x000069C8 File Offset: 0x000059C8
		void IEnumerator.Reset()
		{
			this.Base.Reset();
		}

		// Token: 0x04000050 RID: 80
		private IEnumerator Base;

		// Token: 0x04000051 RID: 81
		private IEnumerable Local;
	}
}
