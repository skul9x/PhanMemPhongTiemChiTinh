using System;

namespace Microsoft.Practices.Unity
{
	// Token: 0x02000016 RID: 22
	public class InjectionParameter<TParameter> : InjectionParameter
	{
		// Token: 0x06000069 RID: 105 RVA: 0x00002D3C File Offset: 0x00001D3C
		public InjectionParameter(TParameter parameterValue) : base(typeof(TParameter), parameterValue)
		{
		}
	}
}
