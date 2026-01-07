using System;

namespace NetSpell.SpellChecker
{
	// Token: 0x02000013 RID: 19
	public class ReplaceWordEventArgs : SpellingEventArgs
	{
		// Token: 0x060000F5 RID: 245 RVA: 0x00006750 File Offset: 0x00005750
		public ReplaceWordEventArgs(string replacementWord, string word, int wordIndex, int textIndex) : base(word, wordIndex, textIndex)
		{
			this._ReplacementWord = replacementWord;
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00006770 File Offset: 0x00005770
		public string ReplacementWord
		{
			get
			{
				return this._ReplacementWord;
			}
		}

		// Token: 0x0400004F RID: 79
		private string _ReplacementWord;
	}
}
