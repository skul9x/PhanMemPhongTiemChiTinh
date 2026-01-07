using System;
using System.Collections.Generic;
using System.Net.Http.Formatting;
using System.Reflection;
using System.Web.Http.Metadata;
using System.Web.Http.Validation.Validators;

namespace System.Web.Http.Validation.Providers
{
	/// <summary>Represents the provider for the required member model validator.</summary>
	// Token: 0x02000106 RID: 262
	public class RequiredMemberModelValidatorProvider : ModelValidatorProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Validation.Providers.RequiredMemberModelValidatorProvider" /> class.</summary>
		/// <param name="requiredMemberSelector">The required member selector.</param>
		// Token: 0x06000697 RID: 1687 RVA: 0x00018285 File Offset: 0x00016485
		public RequiredMemberModelValidatorProvider(IRequiredMemberSelector requiredMemberSelector)
		{
			this._requiredMemberSelector = requiredMemberSelector;
		}

		/// <summary>Gets the validator for the member model.</summary>
		/// <returns>The validator for the member model.</returns>
		/// <param name="metadata">The metadata.</param>
		/// <param name="validatorProviders">The validator providers</param>
		// Token: 0x06000698 RID: 1688 RVA: 0x00018294 File Offset: 0x00016494
		public override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, IEnumerable<ModelValidatorProvider> validatorProviders)
		{
			string propertyName = metadata.PropertyName;
			if (propertyName != null)
			{
				PropertyInfo property = metadata.ContainerType.GetProperty(propertyName);
				if (this._requiredMemberSelector.IsRequiredMember(property))
				{
					return new ModelValidator[]
					{
						new RequiredMemberModelValidator(validatorProviders)
					};
				}
			}
			return new ModelValidator[0];
		}

		// Token: 0x04000200 RID: 512
		private IRequiredMemberSelector _requiredMemberSelector;
	}
}
