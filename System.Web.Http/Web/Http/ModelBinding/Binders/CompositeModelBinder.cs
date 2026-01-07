using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Validation;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Represents an <see cref="T:System.Web.Http.ModelBinding.IModelBinder" /> that delegates to one of a collection of <see cref="T:System.Web.Http.ModelBinding.ModelBinderProvider" /> instances.</summary>
	// Token: 0x0200006B RID: 107
	public class CompositeModelBinder : IModelBinder
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ModelBinding.Binders.CompositeModelBinder" /> class.</summary>
		/// <param name="binders">An enumeration of binders.</param>
		// Token: 0x06000246 RID: 582 RVA: 0x00009BDC File Offset: 0x00007DDC
		public CompositeModelBinder(IEnumerable<IModelBinder> binders) : this(binders.ToArray<IModelBinder>())
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ModelBinding.Binders.CompositeModelBinder" /> class.</summary>
		/// <param name="binders">An array of binders.</param>
		// Token: 0x06000247 RID: 583 RVA: 0x00009BEA File Offset: 0x00007DEA
		public CompositeModelBinder(params IModelBinder[] binders)
		{
			this.Binders = binders;
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00009BF9 File Offset: 0x00007DF9
		// (set) Token: 0x06000249 RID: 585 RVA: 0x00009C01 File Offset: 0x00007E01
		private IModelBinder[] Binders { get; set; }

		/// <summary>Indicates whether the specified model is binded.</summary>
		/// <returns>true if the model is binded; otherwise, false.</returns>
		/// <param name="actionContext">The action context.</param>
		/// <param name="bindingContext">The binding context.</param>
		// Token: 0x0600024A RID: 586 RVA: 0x00009C0C File Offset: 0x00007E0C
		public virtual bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			ModelBindingContext modelBindingContext = CompositeModelBinder.CreateNewBindingContext(bindingContext, bindingContext.ModelName);
			bool flag = this.TryBind(actionContext, modelBindingContext);
			if (!flag && !string.IsNullOrEmpty(bindingContext.ModelName) && bindingContext.FallbackToEmptyPrefix)
			{
				string empty = string.Empty;
				modelBindingContext = CompositeModelBinder.CreateNewBindingContext(bindingContext, empty);
				flag = this.TryBind(actionContext, modelBindingContext);
			}
			if (!flag)
			{
				return false;
			}
			if (!modelBindingContext.ModelMetadata.IsComplexType && string.IsNullOrEmpty(modelBindingContext.ModelName))
			{
				modelBindingContext.ValidationNode = new ModelValidationNode(modelBindingContext.ModelMetadata, bindingContext.ModelName);
			}
			modelBindingContext.ValidationNode.Validate(actionContext, null);
			bindingContext.Model = modelBindingContext.Model;
			return true;
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00009CAE File Offset: 0x00007EAE
		private bool TryBind(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			return actionContext.Bind(bindingContext, this.Binders);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00009CC0 File Offset: 0x00007EC0
		private static ModelBindingContext CreateNewBindingContext(ModelBindingContext oldBindingContext, string modelName)
		{
			ModelBindingContext modelBindingContext = new ModelBindingContext
			{
				ModelMetadata = oldBindingContext.ModelMetadata,
				ModelName = modelName,
				ModelState = oldBindingContext.ModelState,
				ValueProvider = oldBindingContext.ValueProvider
			};
			if (object.ReferenceEquals(modelName, oldBindingContext.ModelName))
			{
				modelBindingContext.ValidationNode = oldBindingContext.ValidationNode;
			}
			return modelBindingContext;
		}
	}
}
