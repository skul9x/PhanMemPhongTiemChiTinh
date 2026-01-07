using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Controllers;
using System.Web.Http.Dependencies;
using System.Web.Http.ModelBinding.Binders;
using System.Web.Http.Properties;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.ModelBinding
{
	/// <summary> Specify this parameter uses a model binder. This can optionally specify the specific model binder and  value providers that drive that model binder.  Derived attributes may provide convenience settings for the model binder or value provider.  </summary>
	// Token: 0x020000B8 RID: 184
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Parameter, Inherited = true, AllowMultiple = false)]
	public class ModelBinderAttribute : ParameterBindingAttribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ModelBinding.ModelBinderAttribute" /> class.</summary>
		// Token: 0x0600041F RID: 1055 RVA: 0x000100C0 File Offset: 0x0000E2C0
		public ModelBinderAttribute() : this(null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ModelBinding.ModelBinderAttribute" /> class.</summary>
		/// <param name="binderType">The type of model binder.</param>
		// Token: 0x06000420 RID: 1056 RVA: 0x000100C9 File Offset: 0x0000E2C9
		public ModelBinderAttribute(Type binderType)
		{
			this.BinderType = binderType;
		}

		/// <summary>Gets or sets the type of model binder.</summary>
		/// <returns>The type of model binder. </returns>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x000100D8 File Offset: 0x0000E2D8
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x000100E0 File Offset: 0x0000E2E0
		public Type BinderType { get; set; }

		/// <summary>Gets or sets the name to consider as the parameter name during model binding.</summary>
		/// <returns>The parameter name to consider.</returns>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x000100E9 File Offset: 0x0000E2E9
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x000100F1 File Offset: 0x0000E2F1
		public string Name { get; set; }

		/// <summary>Gets or sets a value that specifies whether the prefix check should be suppressed.</summary>
		/// <returns>true if the prefix check should be suppressed; otherwise, false.</returns>
		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x000100FA File Offset: 0x0000E2FA
		// (set) Token: 0x06000426 RID: 1062 RVA: 0x00010102 File Offset: 0x0000E302
		public bool SuppressPrefixCheck { get; set; }

		/// <summary>Gets the binding for a parameter.</summary>
		/// <returns>The <see cref="T:System.Web.Http.Controllers.HttpParameterBinding" />that contains the binding.</returns>
		/// <param name="parameter">The parameter to bind.</param>
		// Token: 0x06000427 RID: 1063 RVA: 0x0001010C File Offset: 0x0000E30C
		public override HttpParameterBinding GetBinding(HttpParameterDescriptor parameter)
		{
			HttpConfiguration configuration = parameter.Configuration;
			IModelBinder modelBinder = this.GetModelBinder(configuration, parameter.ParameterType);
			IEnumerable<ValueProviderFactory> valueProviderFactories = this.GetValueProviderFactories(configuration);
			return new ModelBinderParameterBinding(parameter, modelBinder, valueProviderFactories);
		}

		/// <summary>Gets the model binder provider.</summary>
		/// <returns>The <see cref="T:System.Web.Http.ModelBinding.ModelBinderProvider" /> instance.</returns>
		/// <param name="configuration">The <see cref="T:System.Web.Http.HttpConfiguration" /> configuration object.</param>
		// Token: 0x06000428 RID: 1064 RVA: 0x00010140 File Offset: 0x0000E340
		public ModelBinderProvider GetModelBinderProvider(HttpConfiguration configuration)
		{
			if (this.BinderType != null)
			{
				object orInstantiate = ModelBinderAttribute.GetOrInstantiate(configuration, this.BinderType);
				if (orInstantiate != null)
				{
					ModelBinderAttribute.VerifyBinderType(orInstantiate.GetType());
					return (ModelBinderProvider)orInstantiate;
				}
			}
			IEnumerable<ModelBinderProvider> modelBinderProviders = configuration.Services.GetModelBinderProviders();
			if (modelBinderProviders.Count<ModelBinderProvider>() == 1)
			{
				return modelBinderProviders.First<ModelBinderProvider>();
			}
			return new CompositeModelBinderProvider(modelBinderProviders);
		}

		/// <summary> Get the IModelBinder for this type. </summary>
		/// <returns> a non-null model binder.</returns>
		/// <param name="configuration">The configuration.</param>
		/// <param name="modelType">model type that the binder is expected to bind.</param>
		// Token: 0x06000429 RID: 1065 RVA: 0x000101A4 File Offset: 0x0000E3A4
		public IModelBinder GetModelBinder(HttpConfiguration configuration, Type modelType)
		{
			if (this.BinderType == null)
			{
				ModelBinderProvider modelBinderProvider = this.GetModelBinderProvider(configuration);
				return modelBinderProvider.GetBinder(configuration, modelType);
			}
			object orInstantiate = ModelBinderAttribute.GetOrInstantiate(configuration, this.BinderType);
			IModelBinder modelBinder = orInstantiate as IModelBinder;
			if (modelBinder != null)
			{
				return modelBinder;
			}
			ModelBinderProvider modelBinderProvider2 = orInstantiate as ModelBinderProvider;
			if (modelBinderProvider2 != null)
			{
				return modelBinderProvider2.GetBinder(configuration, modelType);
			}
			Type typeFromHandle = typeof(IModelBinder);
			throw Error.InvalidOperation(SRResources.ValueProviderFactory_Cannot_Create, new object[]
			{
				typeFromHandle.Name,
				orInstantiate.GetType().Name,
				typeFromHandle.Name
			});
		}

		/// <summary> Gets the value providers that will be fed to the model binder. </summary>
		/// <returns>A collection of <see cref="T:System.Web.Http.ValueProviders.ValueProviderFactory" /> instances.</returns>
		/// <param name="configuration">The <see cref="T:System.Web.Http.HttpConfiguration" /> configuration object.</param>
		// Token: 0x0600042A RID: 1066 RVA: 0x00010241 File Offset: 0x0000E441
		public virtual IEnumerable<ValueProviderFactory> GetValueProviderFactories(HttpConfiguration configuration)
		{
			return configuration.Services.GetValueProviderFactories();
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x00010250 File Offset: 0x0000E450
		private static void VerifyBinderType(Type attemptedType)
		{
			Type typeFromHandle = typeof(ModelBinderProvider);
			if (!typeFromHandle.IsAssignableFrom(attemptedType))
			{
				throw Error.InvalidOperation(SRResources.ValueProviderFactory_Cannot_Create, new object[]
				{
					typeFromHandle.Name,
					attemptedType.Name,
					typeFromHandle.Name
				});
			}
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x000102A0 File Offset: 0x0000E4A0
		private static object GetOrInstantiate(HttpConfiguration configuration, Type type)
		{
			IDependencyResolver dependencyResolver = configuration.DependencyResolver;
			object service = dependencyResolver.GetService(type);
			if (service != null)
			{
				return service;
			}
			return Activator.CreateInstance(type);
		}
	}
}
