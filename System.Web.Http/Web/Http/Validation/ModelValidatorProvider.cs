using System;
using System.Collections.Generic;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation
{
	/// <summary>Provides a list of validators for a model.</summary>
	// Token: 0x020000FF RID: 255
	public abstract class ModelValidatorProvider
	{
		/// <summary>Gets a list of validators associated with this <see cref="T:System.Web.Http.Validation.ModelValidatorProvider" />.</summary>
		/// <returns>The list of validators.</returns>
		/// <param name="metadata">The metadata.</param>
		/// <param name="validatorProviders">The validator providers.</param>
		// Token: 0x0600066D RID: 1645
		public abstract IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders);
	}
}
