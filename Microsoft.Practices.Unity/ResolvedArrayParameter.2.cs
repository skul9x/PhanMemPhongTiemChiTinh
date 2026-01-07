using System;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000019 RID: 25
	public class ResolvedArrayParameter<TElement> : ResolvedArrayParameter
	{
		// Token: 0x06000078 RID: 120 RVA: 0x00003113 File Offset: 0x00002113
		public ResolvedArrayParameter(params object[] elementValues) : base(typeof(TElement[]), typeof(TElement), elementValues)
		{
		}
	}
}
