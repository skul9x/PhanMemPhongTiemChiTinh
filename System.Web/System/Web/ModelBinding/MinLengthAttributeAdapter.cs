using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	// Token: 0x02000627 RID: 1575
	public sealed class MinLengthAttributeAdapter : DataAnnotationsModelValidator<MinLengthAttribute>
	{
		// Token: 0x06004EC9 RID: 20169 RVA: 0x00112045 File Offset: 0x00110245
		public MinLengthAttributeAdapter(ModelMetadata metadata, ModelBindingExecutionContext context, MinLengthAttribute attribute) : base(metadata, context, attribute)
		{
		}

		// Token: 0x06004ECA RID: 20170 RVA: 0x00112050 File Offset: 0x00110250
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
