using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000652 RID: 1618
	public interface IUnvalidatedValueProvider : IValueProvider
	{
		// Token: 0x06004F9B RID: 20379
		ValueProviderResult GetValue(string key, bool skipValidation);
	}
}
