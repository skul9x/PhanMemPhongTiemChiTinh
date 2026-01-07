using System;

namespace NetSpell.SpellChecker.Dictionary.Affix
{
	// Token: 0x0200001C RID: 28
	public class AffixRule
	{
		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000150 RID: 336 RVA: 0x000086B4 File Offset: 0x000076B4
		// (set) Token: 0x06000151 RID: 337 RVA: 0x000086C8 File Offset: 0x000076C8
		public bool AllowCombine
		{
			get
			{
				return this._AllowCombine;
			}
			set
			{
				this._AllowCombine = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000152 RID: 338 RVA: 0x000086DC File Offset: 0x000076DC
		// (set) Token: 0x06000153 RID: 339 RVA: 0x000086F0 File Offset: 0x000076F0
		public AffixEntryCollection AffixEntries
		{
			get
			{
				return this._AffixEntries;
			}
			set
			{
				this._AffixEntries = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00008704 File Offset: 0x00007704
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00008718 File Offset: 0x00007718
		public string Name
		{
			get
			{
				return this._Name;
			}
			set
			{
				this._Name = value;
			}
		}

		// Token: 0x0400007C RID: 124
		private bool _AllowCombine = false;

		// Token: 0x0400007D RID: 125
		private AffixEntryCollection _AffixEntries = new AffixEntryCollection();

		// Token: 0x0400007E RID: 126
		private string _Name = "";
	}
}
