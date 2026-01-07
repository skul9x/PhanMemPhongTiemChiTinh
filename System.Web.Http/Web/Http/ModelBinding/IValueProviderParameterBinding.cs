using System;
using System.Collections.Generic;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.ModelBinding
{
	/// <summary>Represents a value provider for parameter binding.</summary>
	// Token: 0x02000040 RID: 64
	public interface IValueProviderParameterBinding
	{
		/// <summary>Gets the <see cref="T:System.Web.Http.ValueProviders.ValueProviderFactory" /> instances used by this parameter binding.</summary>
		/// <returns>The <see cref="T:System.Web.Http.ValueProviders.ValueProviderFactory" /> instances used by this parameter binding.</returns>
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000179 RID: 377
		IEnumerable<ValueProviderFactory> ValueProviderFactories { get; }
	}
}
