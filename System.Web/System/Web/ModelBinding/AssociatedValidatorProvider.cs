using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;

namespace System.Web.ModelBinding
{
	// Token: 0x02000642 RID: 1602
	public abstract class AssociatedValidatorProvider : ModelValidatorProvider
	{
		// Token: 0x06004F4F RID: 20303 RVA: 0x001132A9 File Offset: 0x001114A9
		protected virtual ICustomTypeDescriptor GetTypeDescriptor(Type type)
		{
			return TypeDescriptorHelper.Get(type);
		}

		// Token: 0x06004F50 RID: 20304 RVA: 0x001132BC File Offset: 0x001114BC
		public sealed override IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, ModelBindingExecutionContext context)
		{
			if (metadata == null)
			{
				throw new ArgumentNullException("metadata");
			}
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (metadata.ContainerType != null && !string.IsNullOrEmpty(metadata.PropertyName))
			{
				return this.GetValidatorsForProperty(metadata, context);
			}
			return this.GetValidatorsForType(metadata, context);
		}

		// Token: 0x06004F51 RID: 20305
		protected abstract IEnumerable<ModelValidator> GetValidators(ModelMetadata metadata, ModelBindingExecutionContext context, IEnumerable<Attribute> attributes);

		// Token: 0x06004F52 RID: 20306 RVA: 0x00113314 File Offset: 0x00111514
		private IEnumerable<ModelValidator> GetValidatorsForProperty(ModelMetadata metadata, ModelBindingExecutionContext context)
		{
			ICustomTypeDescriptor typeDescriptor = this.GetTypeDescriptor(metadata.ContainerType);
			PropertyDescriptor propertyDescriptor = typeDescriptor.GetProperties().Find(metadata.PropertyName, true);
			if (propertyDescriptor == null)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Common_PropertyNotFound"), new object[]
				{
					metadata.ContainerType.FullName,
					metadata.PropertyName
				}), "metadata");
			}
			return this.GetValidators(metadata, context, propertyDescriptor.Attributes.OfType<Attribute>());
		}

		// Token: 0x06004F53 RID: 20307 RVA: 0x00113393 File Offset: 0x00111593
		private IEnumerable<ModelValidator> GetValidatorsForType(ModelMetadata metadata, ModelBindingExecutionContext context)
		{
			return this.GetValidators(metadata, context, this.GetTypeDescriptor(metadata.ModelType).GetAttributes().Cast<Attribute>());
		}
	}
}
