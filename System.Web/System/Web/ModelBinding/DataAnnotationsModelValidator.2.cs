using System;
using System.ComponentModel.DataAnnotations;

namespace System.Web.ModelBinding
{
	// Token: 0x02000649 RID: 1609
	public class DataAnnotationsModelValidator<TAttribute> : DataAnnotationsModelValidator where TAttribute : ValidationAttribute
	{
		// Token: 0x06004F83 RID: 20355 RVA: 0x00114059 File Offset: 0x00112259
		public DataAnnotationsModelValidator(ModelMetadata metadata, ModelBindingExecutionContext context, TAttribute attribute) : base(metadata, context, attribute)
		{
		}

		// Token: 0x170016EE RID: 5870
		// (get) Token: 0x06004F84 RID: 20356 RVA: 0x00114069 File Offset: 0x00112269
		protected new TAttribute Attribute
		{
			get
			{
				return (TAttribute)((object)base.Attribute);
			}
		}
	}
}
