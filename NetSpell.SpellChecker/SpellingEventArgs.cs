using System;

namespace NetSpell.SpellChecker
{
	// Token: 0x02000012 RID: 18
	public class SpellingEventArgs : EventArgs
	{
		// Token: 0x060000F1 RID: 241 RVA: 0x000066EC File Offset: 0x000056EC
		public SpellingEventArgs(string word, int wordIndex, int textIndex)
		{
			this._Word = word;
			this._WordIndex = wordIndex;
			this._TextIndex = textIndex;
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00006714 File Offset: 0x00005714
		public int TextIndex
		{
			get
			{
				return this._TextIndex;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00006728 File Offset: 0x00005728
		public string Word
		{
			get
			{
				return this._Word;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x0000673C File Offset: 0x0000573C
		public int WordIndex
		{
			get
			{
				return this._WordIndex;
			}
		}

		// Token: 0x0400004C RID: 76
		private int _TextIndex;

		// Token: 0x0400004D RID: 77
		private string _Word;

		// Token: 0x0400004E RID: 78
		private int _WordIndex;
	}
}
