using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000662 RID: 1634
	public static class ModelValidatorProviders
	{
		// Token: 0x17001724 RID: 5924
		// (get) Token: 0x0600502F RID: 20527 RVA: 0x00114ECB File Offset: 0x001130CB
		public static ModelValidatorProviderCollection Providers
		{
			get
			{
				return ModelValidatorProviders._providers;
			}
		}

		// Token: 0x04002AB3 RID: 10931
		private static readonly ModelValidatorProviderCollection _providers = new ModelValidatorProviderCollection
		{
			new DataAnnotationsModelValidatorProvider()
		};
	}
}
