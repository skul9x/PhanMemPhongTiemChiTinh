using System;

namespace System.Web.Http.ValueProviders
{
	/// <summary>Defines the methods that are required for a value provider in ASP.NET MVC.</summary>
	// Token: 0x0200010E RID: 270
	public interface IValueProvider
	{
		/// <summary>Determines whether the collection contains the specified prefix.</summary>
		/// <returns>true if the collection contains the specified prefix; otherwise, false.</returns>
		/// <param name="prefix">The prefix to search for.</param>
		// Token: 0x060006AC RID: 1708
		bool ContainsPrefix(string prefix);

		/// <summary>Retrieves a value object using the specified key.</summary>
		/// <returns>The value object for the specified key.</returns>
		/// <param name="key">The key of the value object to retrieve.</param>
		// Token: 0x060006AD RID: 1709
		ValueProviderResult GetValue(string key);
	}
}
