using System;
using System.Collections.Generic;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Maps a browser request to a key/value pair data object.</summary>
	/// <typeparam name="TKey">The type of the key.</typeparam>
	/// <typeparam name="TValue">The type of the value.</typeparam>
	// Token: 0x020000BC RID: 188
	public sealed class KeyValuePairModelBinder<TKey, TValue> : IModelBinder
	{
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x0001048D File Offset: 0x0000E68D
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x00010495 File Offset: 0x0000E695
		internal ModelMetadataProvider MetadataProvider { private get; set; }

		/// <summary>Binds the model by using the specified execution context and binding context.</summary>
		/// <returns>true if model binding is successful; otherwise, false.</returns>
		/// <param name="actionContext">The action context.</param>
		/// <param name="bindingContext">The binding context.</param>
		// Token: 0x06000447 RID: 1095 RVA: 0x000104A0 File Offset: 0x0000E6A0
		public bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			ModelMetadataProvider metadataProvider = this.MetadataProvider ?? actionContext.GetMetadataProvider();
			ModelBindingHelper.ValidateBindingContext(bindingContext, typeof(KeyValuePair<TKey, TValue>), true);
			TKey key;
			bool flag = actionContext.TryBindStrongModel(bindingContext, "key", metadataProvider, out key);
			TValue value;
			bool flag2 = actionContext.TryBindStrongModel(bindingContext, "value", metadataProvider, out value);
			if (flag && flag2)
			{
				bindingContext.Model = new KeyValuePair<TKey, TValue>(key, value);
			}
			return flag || flag2;
		}
	}
}
