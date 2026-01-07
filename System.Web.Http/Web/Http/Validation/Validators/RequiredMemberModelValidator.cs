using System;
using System.Collections.Generic;
using System.Web.Http.Metadata;

namespace System.Web.Http.Validation.Validators
{
	/// <summary>Represents the <see cref="T:System.Web.Http.Validation.ModelValidator" /> for required members. </summary>
	// Token: 0x02000108 RID: 264
	public class RequiredMemberModelValidator : ModelValidator
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Validation.Validators.RequiredMemberModelValidator" /> class.</summary>
		/// <param name="validatorProviders">The validator providers.</param>
		// Token: 0x0600069B RID: 1691 RVA: 0x0001830F File Offset: 0x0001650F
		public RequiredMemberModelValidator(IEnumerable<ModelValidatorProvider> validatorProviders) : base(validatorProviders)
		{
		}

		/// <summary>Gets or sets a value that instructs the serialization engine that the member must be presents when validating.</summary>
		/// <returns>true if the member is required; otherwise, false.</returns>
		// Token: 0x17000184 RID: 388
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x00018318 File Offset: 0x00016518
		public override bool IsRequired
		{
			get
			{
				return true;
			}
		}

		/// <summary>Validates the object.</summary>
		/// <returns>A list of validation results.</returns>
		/// <param name="metadata">The metadata.</param>
		/// <param name="container">The container.</param>
		// Token: 0x0600069D RID: 1693 RVA: 0x0001831B File Offset: 0x0001651B
		public override IEnumerable<ModelValidationResult> Validate(ModelMetadata metadata, object container)
		{
			return new ModelValidationResult[0];
		}
	}
}
