using System;
using System.Collections;

namespace NetSpell.SpellChecker.Dictionary.Phonetic
{
	// Token: 0x0200000F RID: 15
	[Serializable]
	public class PhoneticRuleCollection : CollectionBase
	{
		// Token: 0x060000A8 RID: 168 RVA: 0x000051C0 File Offset: 0x000041C0
		public PhoneticRuleCollection()
		{
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000051D4 File Offset: 0x000041D4
		public PhoneticRuleCollection(PhoneticRuleCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000051F0 File Offset: 0x000041F0
		public PhoneticRuleCollection(PhoneticRule[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000027 RID: 39
		public PhoneticRule this[int index]
		{
			get
			{
				return (PhoneticRule)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00005248 File Offset: 0x00004248
		public int Add(PhoneticRule value)
		{
			return base.List.Add(value);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00005264 File Offset: 0x00004264
		public void AddRange(PhoneticRule[] value)
		{
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x060000AF RID: 175 RVA: 0x0000528C File Offset: 0x0000428C
		public void AddRange(PhoneticRuleCollection value)
		{
			for (int i = 0; i < value.Count; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000052B8 File Offset: 0x000042B8
		public bool Contains(PhoneticRule value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000052D4 File Offset: 0x000042D4
		public void CopyTo(PhoneticRule[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000052F0 File Offset: 0x000042F0
		public int IndexOf(PhoneticRule value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x0000530C File Offset: 0x0000430C
		public void Insert(int index, PhoneticRule value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00005328 File Offset: 0x00004328
		public new PhoneticRuleEnumerator GetEnumerator()
		{
			return new PhoneticRuleEnumerator(this);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000533C File Offset: 0x0000433C
		public void Remove(PhoneticRule value)
		{
			base.List.Remove(value);
		}
	}
}
