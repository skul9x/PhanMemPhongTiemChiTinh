using System;
using System.Collections.Generic;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Provides a model binder for a collection of key/value pairs.</summary>
	// Token: 0x020000BB RID: 187
	public sealed class KeyValuePairModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Retrieves the associated model binder.</summary>
		/// <returns>The associated model binder.</returns>
		/// <param name="configuration">The configuration.</param>
		/// <param name="modelType">The type of model.</param>
		// Token: 0x06000443 RID: 1091 RVA: 0x00010458 File Offset: 0x0000E658
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			Type typeFromHandle = typeof(KeyValuePair<, >);
			Type typeFromHandle2 = typeof(KeyValuePairModelBinder<, >);
			return ModelBindingHelper.GetPossibleBinderInstance(modelType, typeFromHandle, typeFromHandle2);
		}
	}
}
