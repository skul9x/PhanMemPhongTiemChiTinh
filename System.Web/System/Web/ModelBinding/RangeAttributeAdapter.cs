using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	// Token: 0x02000666 RID: 1638
	public sealed class RangeAttributeAdapter : DataAnnotationsModelValidator<RangeAttribute>
	{
		// Token: 0x06005040 RID: 20544 RVA: 0x001150AE File Offset: 0x001132AE
		public RangeAttributeAdapter(ModelMetadata metadata, ModelBindingExecutionContext context, RangeAttribute attribute) : base(metadata, context, attribute)
		{
		}

		// Token: 0x06005041 RID: 20545 RVA: 0x001150B9 File Offset: 0x001132B9
		protected override string GetLocalizedErrorMessage(string errorMessage)
		{
			return base.GetLocalizedString(errorMessage, new object[]
			{
				base.Metadata.GetDisplayName(),
				base.Attribute.Minimum,
				base.Attribute.Maximum
			});
		}
	}
}
