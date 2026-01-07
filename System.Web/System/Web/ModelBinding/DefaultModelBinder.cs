using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000687 RID: 1671
	public class DefaultModelBinder : IModelBinder
	{
		// Token: 0x060050F8 RID: 20728 RVA: 0x00116F76 File Offset: 0x00115176
		public DefaultModelBinder()
		{
			this.Providers = ModelBinderProviders.Providers;
		}

		// Token: 0x17001740 RID: 5952
		// (get) Token: 0x060050F9 RID: 20729 RVA: 0x00116F89 File Offset: 0x00115189
		// (set) Token: 0x060050FA RID: 20730 RVA: 0x00116F91 File Offset: 0x00115191
		public ModelBinderProviderCollection Providers { get; private set; }

		// Token: 0x060050FB RID: 20731 RVA: 0x00116F9C File Offset: 0x0011519C
		public bool BindModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBindingContext modelBindingContext = bindingContext;
			IModelBinder binder = this.Providers.GetBinder(modelBindingExecutionContext, bindingContext);
			if (binder == null && !string.IsNullOrEmpty(bindingContext.ModelName) && bindingContext.ModelMetadata.IsComplexType)
			{
				modelBindingContext = new ModelBindingContext(bindingContext)
				{
					ModelName = string.Empty,
					ModelMetadata = bindingContext.ModelMetadata
				};
				binder = this.Providers.GetBinder(modelBindingExecutionContext, modelBindingContext);
			}
			if (binder != null)
			{
				bool flag = binder.BindModel(modelBindingExecutionContext, modelBindingContext);
				if (flag)
				{
					modelBindingContext.ValidationNode.Validate(modelBindingExecutionContext, null);
					return true;
				}
			}
			return false;
		}
	}
}
