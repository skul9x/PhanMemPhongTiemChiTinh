using System;
using System.Web.Http.Internal;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>Provides a model binder for a model that requires type conversion.</summary>
	// Token: 0x020000F8 RID: 248
	public sealed class TypeConverterModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Retrieve a model binder for a model that requires type conversion.</summary>
		/// <returns>The model binder, or Nothing if the type cannot be converted or there is no value to convert.</returns>
		/// <param name="configuration">The configuration of the binder.</param>
		/// <param name="modelType">The type of the model.</param>
		// Token: 0x06000654 RID: 1620 RVA: 0x00016F12 File Offset: 0x00015112
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			if (modelType == null)
			{
				throw Error.ArgumentNull("modelType");
			}
			if (!TypeHelper.HasStringConverter(modelType))
			{
				return null;
			}
			return new TypeConverterModelBinder();
		}
	}
}
