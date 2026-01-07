using System;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000031 RID: 49
	public class ResolvedParameter<TParameter> : ResolvedParameter
	{
		// Token: 0x060000F3 RID: 243 RVA: 0x00003E18 File Offset: 0x00002E18
		public ResolvedParameter() : base(typeof(TParameter))
		{
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00003E2A File Offset: 0x00002E2A
		public ResolvedParameter(string name) : base(typeof(TParameter), name)
		{
		}
	}
}
