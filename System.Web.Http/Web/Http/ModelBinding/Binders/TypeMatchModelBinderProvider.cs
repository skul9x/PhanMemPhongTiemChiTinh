using System;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Provides a model binder for a model that does not require type conversion.</summary>
	// Token: 0x020000FA RID: 250
	public sealed class TypeMatchModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Retrieves the associated model binder.</summary>
		/// <returns>The associated model binder.</returns>
		/// <param name="configuration">The configuration.</param>
		/// <param name="modelType">The type of model.</param>
		// Token: 0x06000659 RID: 1625 RVA: 0x00016FD0 File Offset: 0x000151D0
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			return TypeMatchModelBinderProvider._binder;
		}

		// Token: 0x040001F2 RID: 498
		private static readonly TypeMatchModelBinder _binder = new TypeMatchModelBinder();
	}
}
