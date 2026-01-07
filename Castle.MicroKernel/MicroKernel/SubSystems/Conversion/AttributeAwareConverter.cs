using System;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x02000070 RID: 112
	public class AttributeAwareConverter : AbstractTypeConverter
	{
		// Token: 0x06000210 RID: 528 RVA: 0x000082F4 File Offset: 0x000072F4
		public override bool CanHandleType(Type type)
		{
			ITypeConverter typeConverter = this.TryGetConverterInstance(type);
			return typeConverter != null && typeConverter.CanHandleType(type);
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00008318 File Offset: 0x00007318
		public override object PerformConversion(string value, Type targetType)
		{
			ITypeConverter converterInstance = this.GetConverterInstance(targetType);
			return converterInstance.PerformConversion(value, targetType);
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00008338 File Offset: 0x00007338
		public override object PerformConversion(IConfiguration configuration, Type targetType)
		{
			ITypeConverter converterInstance = this.GetConverterInstance(targetType);
			return converterInstance.PerformConversion(configuration, targetType);
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00008358 File Offset: 0x00007358
		private ITypeConverter TryGetConverterInstance(Type type)
		{
			ITypeConverter typeConverter = null;
			ConvertibleAttribute convertibleAttribute = (ConvertibleAttribute)Attribute.GetCustomAttribute(type, typeof(ConvertibleAttribute));
			if (convertibleAttribute != null)
			{
				typeConverter = (ITypeConverter)Activator.CreateInstance(convertibleAttribute.ConverterType);
				typeConverter.Context = base.Context;
			}
			return typeConverter;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x000083A0 File Offset: 0x000073A0
		private ITypeConverter GetConverterInstance(Type type)
		{
			ITypeConverter typeConverter = this.TryGetConverterInstance(type);
			if (typeConverter == null)
			{
				throw new InvalidOperationException("Type " + type.Name + " does not have a Convertible attribute.");
			}
			return typeConverter;
		}
	}
}
