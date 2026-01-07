using System;
using System.Collections;

namespace NetSpell.SpellChecker.Dictionary.Affix
{
	// Token: 0x02000014 RID: 20
	[Serializable]
	public class AffixEntryCollection : CollectionBase
	{
		// Token: 0x060000F7 RID: 247 RVA: 0x00006784 File Offset: 0x00005784
		public AffixEntryCollection()
		{
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00006798 File Offset: 0x00005798
		public AffixEntryCollection(AffixEntryCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000067B4 File Offset: 0x000057B4
		public AffixEntryCollection(AffixEntry[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x17000036 RID: 54
		public AffixEntry this[int index]
		{
			get
			{
				return (AffixEntry)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x0000680C File Offset: 0x0000580C
		public int Add(AffixEntry value)
		{
			return base.List.Add(value);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00006828 File Offset: 0x00005828
		public void AddRange(AffixEntry[] value)
		{
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00006850 File Offset: 0x00005850
		public void AddRange(AffixEntryCollection value)
		{
			for (int i = 0; i < value.Count; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x060000FF RID: 255 RVA: 0x0000687C File Offset: 0x0000587C
		public bool Contains(AffixEntry value)
		{
			return base.List.Contains(value);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00006898 File Offset: 0x00005898
		public void CopyTo(AffixEntry[] array, int index)
		{
			base.List.CopyTo(array, index);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000068B4 File Offset: 0x000058B4
		public int IndexOf(AffixEntry value)
		{
			return base.List.IndexOf(value);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x000068D0 File Offset: 0x000058D0
		public void Insert(int index, AffixEntry value)
		{
			base.List.Insert(index, value);
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000068EC File Offset: 0x000058EC
		public new AffixEntryEnumerator GetEnumerator()
		{
			return new AffixEntryEnumerator(this);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00006900 File Offset: 0x00005900
		public void Remove(AffixEntry value)
		{
			base.List.Remove(value);
		}
	}
}
