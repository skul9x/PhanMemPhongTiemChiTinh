using System;
using ltspellchecker;

namespace Leadtools.Internal
{
	// Token: 0x02000312 RID: 786
	internal interface ISpellChecker
	{
		// Token: 0x06000D62 RID: 3426
		unsafe int L_SpellChecker_CreateInstance(ISpellChecker** spellChecker);

		// Token: 0x06000D63 RID: 3427
		unsafe void L_SpellChecker_DestroyInstance(void* spellChecker);
	}
}
