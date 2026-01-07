using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x02000660 RID: 1632
	public abstract class ModelValidatorProvider
	{
		// Token: 0x06005028 RID: 20520
		public abstract IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, ModelBindingExecutionContext context);
	}
}
