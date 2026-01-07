using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Leadtools.Internal
{
	// Token: 0x0200030E RID: 782
	internal interface ILEADSpellChecker : IDisposable
	{
		// Token: 0x06000D4E RID: 3406
		void GetSupportedLanguages(string[] languages, IList<string> supported, IList<string> additional, string dataPath);

		// Token: 0x06000D4F RID: 3407
		[return: MarshalAs(UnmanagedType.U1)]
		bool Start(string language, string dataPath);

		// Token: 0x06000D50 RID: 3408
		void Stop();

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x06000D51 RID: 3409
		bool IsStarted { [return: MarshalAs(UnmanagedType.U1)] get; }

		// Token: 0x06000D52 RID: 3410
		string[] Spell(string word);
	}
}
