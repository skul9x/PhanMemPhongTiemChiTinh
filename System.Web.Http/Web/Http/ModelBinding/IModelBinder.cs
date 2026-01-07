using System;
using System.Web.Http.Controllers;

namespace System.Web.Http.ModelBinding
{
	/// <summary>Defines the methods that are required for a model binder.</summary>
	// Token: 0x0200006A RID: 106
	public interface IModelBinder
	{
		/// <summary>Binds the model to a value by using the specified controller context and binding context.</summary>
		/// <returns>The bound value.</returns>
		/// <param name="actionContext">The action context.</param>
		/// <param name="bindingContext">The binding context.</param>
		// Token: 0x06000245 RID: 581
		bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext);
	}
}
