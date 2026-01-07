using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x02000678 RID: 1656
	public sealed class ModelBinderProviderCollection : Collection<ModelBinderProvider>
	{
		// Token: 0x06005088 RID: 20616 RVA: 0x00115AF9 File Offset: 0x00113CF9
		public ModelBinderProviderCollection()
		{
		}

		// Token: 0x06005089 RID: 20617 RVA: 0x00115B01 File Offset: 0x00113D01
		public ModelBinderProviderCollection(IList<ModelBinderProvider> list) : base(list)
		{
		}

		// Token: 0x0600508A RID: 20618 RVA: 0x00115B0C File Offset: 0x00113D0C
		public IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			if (modelBindingExecutionContext == null)
			{
				throw new ArgumentNullException("modelBindingExecutionContext");
			}
			if (bindingContext == null)
			{
				throw new ArgumentNullException("bindingContext");
			}
			ModelBinderProvider modelBinderProvider;
			if (ModelBinderProviderCollection.TryGetProviderFromAttributes(bindingContext.ModelType, out modelBinderProvider))
			{
				return modelBinderProvider.GetBinder(modelBindingExecutionContext, bindingContext);
			}
			return (from provider in this
			let binder = provider.GetBinder(modelBindingExecutionContext, bindingContext)
			where binder != null
			select binder).FirstOrDefault<IModelBinder>();
		}

		// Token: 0x0600508B RID: 20619 RVA: 0x00115BDC File Offset: 0x00113DDC
		internal IModelBinder GetRequiredBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			IModelBinder binder = this.GetBinder(modelBindingExecutionContext, bindingContext);
			if (binder == null)
			{
				throw Error.ModelBinderProviderCollection_BinderForTypeNotFound(bindingContext.ModelType);
			}
			return binder;
		}

		// Token: 0x0600508C RID: 20620 RVA: 0x00115C02 File Offset: 0x00113E02
		protected override void InsertItem(int index, ModelBinderProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.InsertItem(index, item);
		}

		// Token: 0x0600508D RID: 20621 RVA: 0x00115C1C File Offset: 0x00113E1C
		private void InsertSimpleProviderAtFront(ModelBinderProvider provider)
		{
			int num = 0;
			while (num < base.Count && ModelBinderProviderCollection.ShouldProviderGoFirst(base[num]))
			{
				num++;
			}
			base.InsertItem(num, provider);
		}

		// Token: 0x0600508E RID: 20622 RVA: 0x00115C50 File Offset: 0x00113E50
		public void RegisterBinderForGenericType(Type modelType, IModelBinder modelBinder)
		{
			this.InsertSimpleProviderAtFront(new GenericModelBinderProvider(modelType, modelBinder));
		}

		// Token: 0x0600508F RID: 20623 RVA: 0x00115C5F File Offset: 0x00113E5F
		public void RegisterBinderForGenericType(Type modelType, Func<Type[], IModelBinder> modelBinderFactory)
		{
			this.InsertSimpleProviderAtFront(new GenericModelBinderProvider(modelType, modelBinderFactory));
		}

		// Token: 0x06005090 RID: 20624 RVA: 0x00115C6E File Offset: 0x00113E6E
		public void RegisterBinderForGenericType(Type modelType, Type modelBinderType)
		{
			this.InsertSimpleProviderAtFront(new GenericModelBinderProvider(modelType, modelBinderType));
		}

		// Token: 0x06005091 RID: 20625 RVA: 0x00115C7D File Offset: 0x00113E7D
		public void RegisterBinderForType(Type modelType, IModelBinder modelBinder)
		{
			this.RegisterBinderForType(modelType, modelBinder, false);
		}

		// Token: 0x06005092 RID: 20626 RVA: 0x00115C88 File Offset: 0x00113E88
		internal void RegisterBinderForType(Type modelType, IModelBinder modelBinder, bool suppressPrefixCheck)
		{
			SimpleModelBinderProvider provider = new SimpleModelBinderProvider(modelType, modelBinder)
			{
				SuppressPrefixCheck = suppressPrefixCheck
			};
			this.InsertSimpleProviderAtFront(provider);
		}

		// Token: 0x06005093 RID: 20627 RVA: 0x00115CAB File Offset: 0x00113EAB
		public void RegisterBinderForType(Type modelType, Func<IModelBinder> modelBinderFactory)
		{
			this.InsertSimpleProviderAtFront(new SimpleModelBinderProvider(modelType, modelBinderFactory));
		}

		// Token: 0x06005094 RID: 20628 RVA: 0x00115CBA File Offset: 0x00113EBA
		protected override void SetItem(int index, ModelBinderProvider item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.SetItem(index, item);
		}

		// Token: 0x06005095 RID: 20629 RVA: 0x00115CD4 File Offset: 0x00113ED4
		private static bool ShouldProviderGoFirst(ModelBinderProvider provider)
		{
			ModelBinderProviderOptionsAttribute modelBinderProviderOptionsAttribute = provider.GetType().GetCustomAttributes(typeof(ModelBinderProviderOptionsAttribute), true).OfType<ModelBinderProviderOptionsAttribute>().FirstOrDefault<ModelBinderProviderOptionsAttribute>();
			return modelBinderProviderOptionsAttribute != null && modelBinderProviderOptionsAttribute.FrontOfList;
		}

		// Token: 0x06005096 RID: 20630 RVA: 0x00115D10 File Offset: 0x00113F10
		private static bool TryGetProviderFromAttributes(Type modelType, out ModelBinderProvider provider)
		{
			ExtensibleModelBinderAttribute extensibleModelBinderAttribute = TypeDescriptorHelper.Get(modelType).GetAttributes().OfType<ExtensibleModelBinderAttribute>().FirstOrDefault<ExtensibleModelBinderAttribute>();
			if (extensibleModelBinderAttribute == null)
			{
				provider = null;
				return false;
			}
			if (typeof(ModelBinderProvider).IsAssignableFrom(extensibleModelBinderAttribute.BinderType))
			{
				provider = (ModelBinderProvider)SecurityUtils.SecureCreateInstance(extensibleModelBinderAttribute.BinderType);
			}
			else
			{
				if (!typeof(IModelBinder).IsAssignableFrom(extensibleModelBinderAttribute.BinderType))
				{
					string message = string.Format(CultureInfo.CurrentCulture, SR.GetString("ModelBinderProviderCollection_InvalidBinderType"), new object[]
					{
						extensibleModelBinderAttribute.BinderType,
						typeof(ModelBinderProvider),
						typeof(IModelBinder)
					});
					throw new InvalidOperationException(message);
				}
				Type type = extensibleModelBinderAttribute.BinderType.IsGenericTypeDefinition ? extensibleModelBinderAttribute.BinderType.MakeGenericType(modelType.GetGenericArguments()) : extensibleModelBinderAttribute.BinderType;
				IModelBinder modelBinder = (IModelBinder)SecurityUtils.SecureCreateInstance(type);
				provider = new SimpleModelBinderProvider(modelType, modelBinder)
				{
					SuppressPrefixCheck = extensibleModelBinderAttribute.SuppressPrefixCheck
				};
			}
			return true;
		}
	}
}
