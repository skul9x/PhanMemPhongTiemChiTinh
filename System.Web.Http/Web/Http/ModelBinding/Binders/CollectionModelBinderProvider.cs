using System;
using System.Collections.Generic;
using System.Web.Http.Internal;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Provides a model binder for a collection.</summary>
	// Token: 0x020000B1 RID: 177
	public sealed class CollectionModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Retrieves a model binder for a collection.</summary>
		/// <returns>The model binder.</returns>
		/// <param name="configuration">The configuration of the model.</param>
		/// <param name="modelType">The type of the model.</param>
		// Token: 0x06000406 RID: 1030 RVA: 0x0000FE51 File Offset: 0x0000E051
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			return CollectionModelBinderUtil.GetGenericBinder(typeof(ICollection<>), typeof(List<>), typeof(CollectionModelBinder<>), modelType);
		}
	}
}
