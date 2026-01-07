using System;
using System.Collections.Generic;

namespace System.Web.Http.Validation.Providers
{
	/// <summary>Provides a factory for validators that are based on <see cref="T:System.ComponentModel.DataAnnotations.IValidatableObject" />.</summary>
	// Token: 0x02000102 RID: 258
	// (Invoke) Token: 0x0600067A RID: 1658
	public delegate ModelValidator DataAnnotationsValidatableObjectAdapterFactory(IEnumerable<ModelValidatorProvider> validatorProviders);
}
