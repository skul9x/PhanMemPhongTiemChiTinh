using System;

namespace NUnit.Framework
{
	// Token: 0x02000006 RID: 6
	public interface IAsserter
	{
		// Token: 0x0600001E RID: 30
		bool Test();

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001F RID: 31
		string Message { get; }
	}
}
