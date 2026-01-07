using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000653 RID: 1619
	public interface IValueProvider
	{
		// Token: 0x06004F9C RID: 20380
		bool ContainsPrefix(string prefix);

		// Token: 0x06004F9D RID: 20381
		ValueProviderResult GetValue(string key);
	}
}
