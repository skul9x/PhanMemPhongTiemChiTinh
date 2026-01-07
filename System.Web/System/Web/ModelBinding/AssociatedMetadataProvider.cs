using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x02000641 RID: 1601
	public abstract class AssociatedMetadataProvider : ModelMetadataProvider
	{
		// Token: 0x06004F44 RID: 20292 RVA: 0x001130D4 File Offset: 0x001112D4
		private static void ApplyMetadataAwareAttributes(IEnumerable<Attribute> attributes, ModelMetadata result)
		{
			foreach (IMetadataAware metadataAware in attributes.OfType<IMetadataAware>())
			{
				metadataAware.OnMetadataCreated(result);
			}
		}

		// Token: 0x06004F45 RID: 20293
		protected abstract ModelMetadata CreateMetadata(IEnumerable<Attribute> attributes, Type containerType, Func<object> modelAccessor, Type modelType, string propertyName);

		// Token: 0x06004F46 RID: 20294 RVA: 0x00113124 File Offset: 0x00111324
		protected virtual IEnumerable<Attribute> FilterAttributes(Type containerType, PropertyDescriptor propertyDescriptor, IEnumerable<Attribute> attributes)
		{
			return attributes;
		}

		// Token: 0x06004F47 RID: 20295 RVA: 0x00113127 File Offset: 0x00111327
		public override IEnumerable<ModelMetadata> GetMetadataForProperties(object container, Type containerType)
		{
			if (containerType == null)
			{
				throw new ArgumentNullException("containerType");
			}
			return this.GetMetadataForPropertiesImpl(container, containerType);
		}

		// Token: 0x06004F48 RID: 20296 RVA: 0x00113145 File Offset: 0x00111345
		private IEnumerable<ModelMetadata> GetMetadataForPropertiesImpl(object container, Type containerType)
		{
			foreach (object obj in this.GetTypeDescriptor(containerType).GetProperties())
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				Func<object> modelAccessor = (container == null) ? null : AssociatedMetadataProvider.GetPropertyValueAccessor(container, propertyDescriptor);
				yield return this.GetMetadataForProperty(modelAccessor, containerType, propertyDescriptor);
			}
			IEnumerator enumerator = null;
			yield break;
			yield break;
		}

		// Token: 0x06004F49 RID: 20297 RVA: 0x00113164 File Offset: 0x00111364
		public override ModelMetadata GetMetadataForProperty(Func<object> modelAccessor, Type containerType, string propertyName)
		{
			if (containerType == null)
			{
				throw new ArgumentNullException("containerType");
			}
			if (string.IsNullOrEmpty(propertyName))
			{
				throw new ArgumentException(SR.GetString("Common_NullOrEmpty"), "propertyName");
			}
			ICustomTypeDescriptor typeDescriptor = this.GetTypeDescriptor(containerType);
			PropertyDescriptor propertyDescriptor = typeDescriptor.GetProperties().Find(propertyName, true);
			if (propertyDescriptor == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Common_PropertyNotFound"), new object[]
				{
					containerType.FullName,
					propertyName
				}));
			}
			return this.GetMetadataForProperty(modelAccessor, containerType, propertyDescriptor);
		}

		// Token: 0x06004F4A RID: 20298 RVA: 0x001131F4 File Offset: 0x001113F4
		protected virtual ModelMetadata GetMetadataForProperty(Func<object> modelAccessor, Type containerType, PropertyDescriptor propertyDescriptor)
		{
			IEnumerable<Attribute> attributes = this.FilterAttributes(containerType, propertyDescriptor, propertyDescriptor.Attributes.Cast<Attribute>());
			ModelMetadata result = this.CreateMetadata(attributes, containerType, modelAccessor, propertyDescriptor.PropertyType, propertyDescriptor.Name);
			AssociatedMetadataProvider.ApplyMetadataAwareAttributes(attributes, result);
			return result;
		}

		// Token: 0x06004F4B RID: 20299 RVA: 0x00113234 File Offset: 0x00111434
		public override ModelMetadata GetMetadataForType(Func<object> modelAccessor, Type modelType)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			IEnumerable<Attribute> attributes = this.GetTypeDescriptor(modelType).GetAttributes().Cast<Attribute>();
			ModelMetadata result = this.CreateMetadata(attributes, null, modelAccessor, modelType, null);
			AssociatedMetadataProvider.ApplyMetadataAwareAttributes(attributes, result);
			return result;
		}

		// Token: 0x06004F4C RID: 20300 RVA: 0x0011327C File Offset: 0x0011147C
		private static Func<object> GetPropertyValueAccessor(object container, PropertyDescriptor property)
		{
			return () => property.GetValue(container);
		}

		// Token: 0x06004F4D RID: 20301 RVA: 0x001132A9 File Offset: 0x001114A9
		protected virtual ICustomTypeDescriptor GetTypeDescriptor(Type type)
		{
			return TypeDescriptorHelper.Get(type);
		}
	}
}
