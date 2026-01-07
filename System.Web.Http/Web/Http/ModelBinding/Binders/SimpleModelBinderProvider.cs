using System;
using System.Web.Http.Controllers;

namespace System.Web.Http.ModelBinding.Binders
{
	/// <summary>No content here will be updated; please do not add material here.</summary>
	// Token: 0x020000F5 RID: 245
	public sealed class SimpleModelBinderProvider : ModelBinderProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ModelBinding.Binders.SimpleModelBinderProvider" /> class by using the specified model type and the model binder.</summary>
		/// <param name="modelType">The model type.</param>
		/// <param name="modelBinder">The model binder.</param>
		// Token: 0x06000649 RID: 1609 RVA: 0x00016CE8 File Offset: 0x00014EE8
		public SimpleModelBinderProvider(Type modelType, IModelBinder modelBinder)
		{
			if (modelType == null)
			{
				throw Error.ArgumentNull("modelType");
			}
			if (modelBinder == null)
			{
				throw Error.ArgumentNull("modelBinder");
			}
			this._modelType = modelType;
			this._modelBinderFactory = (() => modelBinder);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.ModelBinding.Binders.SimpleModelBinderProvider" /> class.</summary>
		/// <param name="modelType">The model type.</param>
		/// <param name="modelBinderFactory">The model binder factory.</param>
		// Token: 0x0600064A RID: 1610 RVA: 0x00016D4F File Offset: 0x00014F4F
		public SimpleModelBinderProvider(Type modelType, Func<IModelBinder> modelBinderFactory)
		{
			if (modelType == null)
			{
				throw Error.ArgumentNull("modelType");
			}
			if (modelBinderFactory == null)
			{
				throw Error.ArgumentNull("modelBinderFactory");
			}
			this._modelType = modelType;
			this._modelBinderFactory = modelBinderFactory;
		}

		/// <summary>Gets the type of the model.</summary>
		/// <returns>The type of the model.</returns>
		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600064B RID: 1611 RVA: 0x00016D87 File Offset: 0x00014F87
		public Type ModelType
		{
			get
			{
				return this._modelType;
			}
		}

		/// <summary>Gets or sets a value that specifies whether the prefix check should be suppressed.</summary>
		/// <returns>true if the prefix check should be suppressed; otherwise, false.</returns>
		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x00016D8F File Offset: 0x00014F8F
		// (set) Token: 0x0600064D RID: 1613 RVA: 0x00016D97 File Offset: 0x00014F97
		public bool SuppressPrefixCheck { get; set; }

		/// <summary>Returns a model binder by using the specified execution context and binding context.</summary>
		/// <returns>The model binder, or null if the attempt to get a model binder is unsuccessful.</returns>
		/// <param name="configuration">The configuration.</param>
		/// <param name="modelType">The model type.</param>
		// Token: 0x0600064E RID: 1614 RVA: 0x00016DA0 File Offset: 0x00014FA0
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			if (modelType == null)
			{
				throw Error.ArgumentNull("modelType");
			}
			if (!(modelType == this.ModelType))
			{
				return null;
			}
			if (this.SuppressPrefixCheck)
			{
				return this._modelBinderFactory();
			}
			return new SimpleModelBinderProvider.SimpleModelBinder(this);
		}

		// Token: 0x040001EE RID: 494
		private readonly Func<IModelBinder> _modelBinderFactory;

		// Token: 0x040001EF RID: 495
		private readonly Type _modelType;

		// Token: 0x020000F6 RID: 246
		private class SimpleModelBinder : IModelBinder
		{
			// Token: 0x0600064F RID: 1615 RVA: 0x00016DE0 File Offset: 0x00014FE0
			public SimpleModelBinder(SimpleModelBinderProvider parent)
			{
				this._parent = parent;
			}

			// Token: 0x06000650 RID: 1616 RVA: 0x00016DF0 File Offset: 0x00014FF0
			public bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
			{
				if (bindingContext.ValueProvider.ContainsPrefix(bindingContext.ModelName))
				{
					IModelBinder modelBinder = this._parent._modelBinderFactory();
					return modelBinder.BindModel(actionContext, bindingContext);
				}
				return false;
			}

			// Token: 0x040001F1 RID: 497
			private readonly SimpleModelBinderProvider _parent;
		}
	}
}
