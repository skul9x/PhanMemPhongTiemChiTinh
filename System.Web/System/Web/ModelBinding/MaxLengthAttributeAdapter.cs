using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	// Token: 0x02000626 RID: 1574
	public sealed class MaxLengthAttributeAdapter : DataAnnotationsModelValidator<MaxLengthAttribute>
	{
		// Token: 0x06004EC7 RID: 20167 RVA: 0x0011200A File Offset: 0x0011020A
		public MaxLengthAttributeAdapter(ModelMetadata metadata, ModelBindingExecutionContext context, MaxLengthAttribute attribute) : base(metadata, context, attribute)
		{
		}

		// Token: 0x06004EC8 RID: 20168 RVA: 0x00112015 File Offset: 0x00110215
		protected override string GetLocalizedErrorMessage(string errorMessage)
		{
			return base.GetLocalizedString(errorMessage, new object[]
			{
				base.Metadata.GetDisplayName(),
				base.Attribute.Length
			});
		}
	}
}
