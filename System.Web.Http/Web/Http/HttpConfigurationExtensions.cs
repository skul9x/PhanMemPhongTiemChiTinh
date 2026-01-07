using System;
using System.ComponentModel;
using System.Web.Http.Controllers;
using System.Web.Http.ModelBinding;
using System.Web.Http.ModelBinding.Binders;

namespace System.Web.Http
{
	/// <summary>Contains extension methods for the <see cref="T:System.Web.Http.HttpConfiguration" /> class.</summary>
	// Token: 0x02000024 RID: 36
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpConfigurationExtensions
	{
		/// <summary> Register that the given parameter type on an Action is to be bound using the model binder. </summary>
		/// <param name="configuration">configuration to be updated.</param>
		/// <param name="type">parameter type that binder is applied to</param>
		/// <param name="binder">a model binder</param>
		// Token: 0x060000B5 RID: 181 RVA: 0x00004C2C File Offset: 0x00002E2C
		public static void BindParameter(this HttpConfiguration configuration, Type type, IModelBinder binder)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			if (type == null)
			{
				throw Error.ArgumentNull("type");
			}
			if (binder == null)
			{
				throw Error.ArgumentNull("binder");
			}
			configuration.Services.Insert(typeof(ModelBinderProvider), 0, new SimpleModelBinderProvider(type, binder));
			configuration.ParameterBindingRules.Insert(0, type, (HttpParameterDescriptor param) => param.BindWithModelBinding(binder));
		}
	}
}
