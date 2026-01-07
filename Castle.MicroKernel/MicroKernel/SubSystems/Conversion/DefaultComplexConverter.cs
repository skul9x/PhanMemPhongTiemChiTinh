using System;
using System.Reflection;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x02000073 RID: 115
	[Serializable]
	public class DefaultComplexConverter : AbstractTypeConverter
	{
		// Token: 0x0600021B RID: 539 RVA: 0x0000849D File Offset: 0x0000749D
		public override bool CanHandleType(Type type)
		{
			return !type.IsPrimitive;
		}

		// Token: 0x0600021C RID: 540 RVA: 0x000084A8 File Offset: 0x000074A8
		public override object PerformConversion(IConfiguration configuration, Type targetType)
		{
			object obj = this.CreateInstance(targetType, configuration);
			this.ConvertPropertyValues(obj, targetType, configuration);
			return obj;
		}

		// Token: 0x0600021D RID: 541 RVA: 0x000084C8 File Offset: 0x000074C8
		public override object PerformConversion(string value, Type targetType)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600021E RID: 542 RVA: 0x000084D0 File Offset: 0x000074D0
		private object CreateInstance(Type type, IConfiguration configuration)
		{
			ConstructorInfo constructorInfo = this.ChooseConstructor(type);
			object[] args = null;
			if (constructorInfo != null)
			{
				args = this.ConvertConstructorParameters(constructorInfo, configuration);
			}
			return Activator.CreateInstance(type, args);
		}

		// Token: 0x0600021F RID: 543 RVA: 0x000084FC File Offset: 0x000074FC
		private ConstructorInfo ChooseConstructor(Type type)
		{
			ConstructorInfo constructorInfo = null;
			ConstructorInfo[] constructors = type.GetConstructors();
			foreach (ConstructorInfo constructorInfo2 in constructors)
			{
				if (constructorInfo2.GetParameters().Length != 0)
				{
					if (constructorInfo != null)
					{
						throw new ConverterException("Classes with more than one non-default constructor are not supported.");
					}
					constructorInfo = constructorInfo2;
				}
			}
			return constructorInfo;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00008548 File Offset: 0x00007548
		private object[] ConvertConstructorParameters(ConstructorInfo constructor, IConfiguration configuration)
		{
			IConversionManager conversionManager = this.ConversionManager;
			ParameterInfo[] parameters = constructor.GetParameters();
			object[] array = new object[parameters.Length];
			int i = 0;
			int num = parameters.Length;
			while (i < num)
			{
				ParameterInfo parameterInfo = parameters[i];
				IConfiguration configuration2 = this.FindChildIgnoreCase(configuration, parameterInfo.Name);
				if (configuration2 == null)
				{
					throw new ConverterException(string.Concat(new string[]
					{
						"Child '",
						parameterInfo.Name,
						"' missing in ",
						configuration.Name,
						" element."
					}));
				}
				Type parameterType = parameterInfo.ParameterType;
				if (!this.ConversionManager.CanHandleType(parameterType))
				{
					throw new ConverterException(string.Concat(new string[]
					{
						"No converter found for child '",
						parameterInfo.Name,
						"' in ",
						configuration.Name,
						" element (type: ",
						parameterType.Name,
						")."
					}));
				}
				array[i] = this.ConvertChildParameter(configuration2, parameterType);
				i++;
			}
			return array;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00008660 File Offset: 0x00007660
		private void ConvertPropertyValues(object instance, Type type, IConfiguration configuration)
		{
			IConversionManager conversionManager = this.ConversionManager;
			foreach (object obj in configuration.Children)
			{
				IConfiguration configuration2 = (IConfiguration)obj;
				PropertyInfo property = type.GetProperty(configuration2.Name, BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Public);
				if (property != null && property.CanWrite)
				{
					Type propertyType = property.PropertyType;
					if (!this.ConversionManager.CanHandleType(propertyType))
					{
						throw new ConverterException(string.Concat(new string[]
						{
							"No converter found for child '",
							property.Name,
							"' in ",
							configuration.Name,
							" element (type: ",
							propertyType.Name,
							")."
						}));
					}
					object value = this.ConvertChildParameter(configuration2, propertyType);
					property.SetValue(instance, value, null);
				}
			}
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00008764 File Offset: 0x00007764
		private object ConvertChildParameter(IConfiguration config, Type type)
		{
			if (config.Value == null && config.Children.Count != 0)
			{
				return base.Context.Composition.PerformConversion(config, type);
			}
			return base.Context.Composition.PerformConversion(config.Value, type);
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000223 RID: 547 RVA: 0x000087B0 File Offset: 0x000077B0
		private IConversionManager ConversionManager
		{
			get
			{
				if (this._conversionManager == null)
				{
					this._conversionManager = (IConversionManager)base.Context.Kernel.GetSubSystem(SubSystemConstants.ConversionManagerKey);
				}
				return this._conversionManager;
			}
		}

		// Token: 0x06000224 RID: 548 RVA: 0x000087E0 File Offset: 0x000077E0
		private IConfiguration FindChildIgnoreCase(IConfiguration config, string name)
		{
			foreach (object obj in config.Children)
			{
				IConfiguration configuration = (IConfiguration)obj;
				if (string.Compare(configuration.Name, name, true) == 0)
				{
					return configuration;
				}
			}
			return null;
		}

		// Token: 0x04000080 RID: 128
		private IConversionManager _conversionManager;
	}
}
