using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000686 RID: 1670
	public sealed class SimpleModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x060050F2 RID: 20722 RVA: 0x00116E74 File Offset: 0x00115074
		public SimpleModelBinderProvider(Type modelType, IModelBinder modelBinder)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			if (modelBinder == null)
			{
				throw new ArgumentNullException("modelBinder");
			}
			this._modelType = modelType;
			this._modelBinderFactory = (() => modelBinder);
		}

		// Token: 0x060050F3 RID: 20723 RVA: 0x00116ED4 File Offset: 0x001150D4
		public SimpleModelBinderProvider(Type modelType, Func<IModelBinder> modelBinderFactory)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			if (modelBinderFactory == null)
			{
				throw new ArgumentNullException("modelBinderFactory");
			}
			this._modelType = modelType;
			this._modelBinderFactory = modelBinderFactory;
		}

		// Token: 0x1700173E RID: 5950
		// (get) Token: 0x060050F4 RID: 20724 RVA: 0x00116F0C File Offset: 0x0011510C
		public Type ModelType
		{
			get
			{
				return this._modelType;
			}
		}

		// Token: 0x1700173F RID: 5951
		// (get) Token: 0x060050F5 RID: 20725 RVA: 0x00116F14 File Offset: 0x00115114
		// (set) Token: 0x060050F6 RID: 20726 RVA: 0x00116F1C File Offset: 0x0011511C
		public bool SuppressPrefixCheck { get; set; }

		// Token: 0x060050F7 RID: 20727 RVA: 0x00116F28 File Offset: 0x00115128
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (bindingContext.ModelType == this.ModelType && (this.SuppressPrefixCheck || bindingContext.UnvalidatedValueProvider.ContainsPrefix(bindingContext.ModelName)))
			{
				return this._modelBinderFactory();
			}
			return null;
		}

		// Token: 0x04002AD6 RID: 10966
		private readonly Func<IModelBinder> _modelBinderFactory;

		// Token: 0x04002AD7 RID: 10967
		private readonly Type _modelType;
	}
}
