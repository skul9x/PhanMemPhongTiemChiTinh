using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Maps a browser request to an array.</summary>
	/// <typeparam name="TElement">The type of the array.</typeparam>
	// Token: 0x020000AF RID: 175
	public class ArrayModelBinder<TElement> : CollectionModelBinder<TElement>
	{
		/// <summary>Indicates whether the model is binded.</summary>
		/// <returns>true if the specified model is binded; otherwise, false.</returns>
		/// <param name="actionContext">The action context.</param>
		/// <param name="bindingContext">The binding context.</param>
		// Token: 0x06000403 RID: 1027 RVA: 0x0000FE21 File Offset: 0x0000E021
		public override bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			return !bindingContext.ModelMetadata.IsReadOnly && base.BindModel(actionContext, bindingContext);
		}

		/// <summary>Converts the collection to an array.</summary>
		/// <returns>true in all cases.</returns>
		/// <param name="actionContext">The action context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <param name="newCollection">The new collection.</param>
		// Token: 0x06000404 RID: 1028 RVA: 0x0000FE3A File Offset: 0x0000E03A
		protected override bool CreateOrReplaceCollection(HttpActionContext actionContext, ModelBindingContext bindingContext, IList<TElement> newCollection)
		{
			bindingContext.Model = newCollection.ToArray<TElement>();
			return true;
		}
	}
}
