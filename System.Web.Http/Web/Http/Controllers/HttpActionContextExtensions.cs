using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;
using System.Web.Http.Validation;

namespace System.Web.Http.Controllers
{
	/// <summary>Contains extension methods for <see cref="T:System.Web.Http.Controllers.HttpActionContext" />.</summary>
	// Token: 0x02000097 RID: 151
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class HttpActionContextExtensions
	{
		/// <summary>Retrieves the <see cref="T:System.Web.Http.Metadata.ModelMetadataProvider" /> instance for a given <see cref="T:System.Web.Http.Controllers.HttpActionContext" />. </summary>
		/// <returns>An <see cref="T:System.Web.Http.Metadata.ModelMetadataProvider" /> instance.</returns>
		/// <param name="actionContext">The context.</param>
		// Token: 0x06000335 RID: 821 RVA: 0x0000CC3D File Offset: 0x0000AE3D
		public static ModelMetadataProvider GetMetadataProvider(this HttpActionContext actionContext)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			return actionContext.ControllerContext.Configuration.Services.GetModelMetadataProvider();
		}

		/// <summary>Retrieves the collection of registered <see cref="T:System.Web.Http.Validation.ModelValidatorProvider" /> instances.</summary>
		/// <returns>A collection of <see cref="T:System.Web.Http.Validation.ModelValidatorProvider" /> instances.</returns>
		/// <param name="actionContext">The context.</param>
		// Token: 0x06000336 RID: 822 RVA: 0x0000CC62 File Offset: 0x0000AE62
		public static IEnumerable<ModelValidatorProvider> GetValidatorProviders(this HttpActionContext actionContext)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			return actionContext.ControllerContext.Configuration.Services.GetModelValidatorProviders();
		}

		/// <summary>Retrieves the collection of registered <see cref="T:System.Web.Http.Validation.ModelValidator" /> instances. </summary>
		/// <returns>A collection of registered <see cref="T:System.Web.Http.Validation.ModelValidator" /> instances.</returns>
		/// <param name="actionContext">The context.</param>
		/// <param name="metadata">The metadata.</param>
		// Token: 0x06000337 RID: 823 RVA: 0x0000CC88 File Offset: 0x0000AE88
		public static IEnumerable<ModelValidator> GetValidators(this HttpActionContext actionContext, ModelMetadata metadata)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			IModelValidatorCache validatorCache = actionContext.GetValidatorCache();
			return actionContext.GetValidators(metadata, validatorCache);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000CCB2 File Offset: 0x0000AEB2
		internal static IEnumerable<ModelValidator> GetValidators(this HttpActionContext actionContext, ModelMetadata metadata, IModelValidatorCache validatorCache)
		{
			if (validatorCache == null)
			{
				return metadata.GetValidators(actionContext.GetValidatorProviders());
			}
			return validatorCache.GetValidators(metadata);
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000CCCC File Offset: 0x0000AECC
		internal static IModelValidatorCache GetValidatorCache(this HttpActionContext actionContext)
		{
			HttpConfiguration configuration = actionContext.ControllerContext.Configuration;
			return configuration.Services.GetModelValidatorCache();
		}

		/// <summary>Binds the model to the property by using the specified execution context and binding context.</summary>
		/// <returns>true if the bind succeeded; otherwise, false.</returns>
		/// <param name="actionContext">The execution context.</param>
		/// <param name="parentBindingContext">The parent binding context.</param>
		/// <param name="propertyName">The name of the property to bind with the model.</param>
		/// <param name="metadataProvider">The metadata provider for the model.</param>
		/// <param name="model">When this method returns, contains the bound model.</param>
		/// <typeparam name="TModel">The type of the model.</typeparam>
		// Token: 0x0600033A RID: 826 RVA: 0x0000CCF0 File Offset: 0x0000AEF0
		public static bool TryBindStrongModel<TModel>(this HttpActionContext actionContext, ModelBindingContext parentBindingContext, string propertyName, ModelMetadataProvider metadataProvider, out TModel model)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			ModelBindingContext modelBindingContext = new ModelBindingContext(parentBindingContext)
			{
				ModelMetadata = metadataProvider.GetMetadataForType(null, typeof(TModel)),
				ModelName = ModelBindingHelper.CreatePropertyModelName(parentBindingContext.ModelName, propertyName)
			};
			if (actionContext.Bind(modelBindingContext))
			{
				object model2 = modelBindingContext.Model;
				model = ModelBindingHelper.CastOrDefault<TModel>(model2);
				parentBindingContext.ValidationNode.ChildNodes.Add(modelBindingContext.ValidationNode);
				return true;
			}
			model = default(TModel);
			return false;
		}

		/// <summary>Binds the model to a value by using the specified controller context and binding context.</summary>
		/// <returns>true if the bind succeeded; otherwise, false.</returns>
		/// <param name="actionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		// Token: 0x0600033B RID: 827 RVA: 0x0000CD98 File Offset: 0x0000AF98
		public static bool Bind(this HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			Type modelType = bindingContext.ModelType;
			HttpConfiguration config = actionContext.ControllerContext.Configuration;
			IEnumerable<IModelBinder> binders = from provider in config.Services.GetModelBinderProviders()
			select provider.GetBinder(config, modelType);
			return actionContext.Bind(bindingContext, binders);
		}

		/// <summary>Binds the model to a value by using the specified controller context, binding context, and model binders.</summary>
		/// <returns>true if the bind succeeded; otherwise, false.</returns>
		/// <param name="actionContext">The execution context.</param>
		/// <param name="bindingContext">The binding context.</param>
		/// <param name="binders">The collection of model binders.</param>
		// Token: 0x0600033C RID: 828 RVA: 0x0000CDF4 File Offset: 0x0000AFF4
		public static bool Bind(this HttpActionContext actionContext, ModelBindingContext bindingContext, IEnumerable<IModelBinder> binders)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			if (bindingContext == null)
			{
				throw Error.ArgumentNull("bindingContext");
			}
			EnsureStackHelper.EnsureStack();
			Type modelType = bindingContext.ModelType;
			HttpConfiguration configuration = actionContext.ControllerContext.Configuration;
			ModelBinderProvider modelBinderProvider;
			if (ModelBindingHelper.TryGetProviderFromAttributes(modelType, out modelBinderProvider))
			{
				IModelBinder binder = modelBinderProvider.GetBinder(configuration, modelType);
				if (binder != null)
				{
					return binder.BindModel(actionContext, bindingContext);
				}
			}
			foreach (IModelBinder modelBinder in binders)
			{
				if (modelBinder != null && modelBinder.BindModel(actionContext, bindingContext))
				{
					return true;
				}
			}
			return false;
		}
	}
}
