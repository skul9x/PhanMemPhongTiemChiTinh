using System;

namespace NetSpell.SpellChecker.Dictionary.Affix
{
	// Token: 0x02000003 RID: 3
	public class AffixEntry
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000032B8 File Offset: 0x000022B8
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000032CC File Offset: 0x000022CC
		public string AddCharacters
		{
			get
			{
				return this._AddCharacters;
			}
			set
			{
				this._AddCharacters = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000032E0 File Offset: 0x000022E0
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000032F4 File Offset: 0x000022F4
		public int[] Condition
		{
			get
			{
				return this._Condition;
			}
			set
			{
				this._Condition = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00003308 File Offset: 0x00002308
		// (set) Token: 0x06000029 RID: 41 RVA: 0x0000331C File Offset: 0x0000231C
		public string StripCharacters
		{
			get
			{
				return this._StripCharacters;
			}
			set
			{
				this._StripCharacters = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00003330 File Offset: 0x00002330
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00003344 File Offset: 0x00002344
		public int ConditionCount
		{
			get
			{
				return this._ConditionCount;
			}
			set
			{
				this._ConditionCount = value;
			}
		}

		// Token: 0x04000010 RID: 16
		private int _ConditionCount;

		// Token: 0x04000011 RID: 17
		private string _AddCharacters = "";

		// Token: 0x04000012 RID: 18
		private int[] _Condition = new int[256];

		// Token: 0x04000013 RID: 19
		private string _StripCharacters = "";
	}
}
