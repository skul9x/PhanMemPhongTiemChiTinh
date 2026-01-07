using System;
using Castle.Core;
using Castle.Core.Configuration;
using Castle.MicroKernel.Util;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x02000072 RID: 114
	[Serializable]
	public class ComponentConverter : AbstractTypeConverter, IKernelDependentConverter
	{
		// Token: 0x06000216 RID: 534 RVA: 0x000083DC File Offset: 0x000073DC
		public override bool CanHandleType(Type type, IConfiguration configuration)
		{
			if (configuration.Value != null)
			{
				return ReferenceExpressionUtil.IsReference(configuration.Value.Trim());
			}
			return this.CanHandleType(type);
		}

		// Token: 0x06000217 RID: 535 RVA: 0x000083FE File Offset: 0x000073FE
		public override bool CanHandleType(Type type)
		{
			return base.Context.Kernel != null && base.Context.Kernel.HasComponent(type);
		}

		// Token: 0x06000218 RID: 536 RVA: 0x00008420 File Offset: 0x00007420
		public override object PerformConversion(string value, Type targetType)
		{
			if (!ReferenceExpressionUtil.IsReference(value))
			{
				string message = string.Format("Could not convert expression {0} to type {1}. Expecting a reference override like ${some key}", value, targetType.FullName);
				throw new ConverterException(message);
			}
			string dependencyKey = ReferenceExpressionUtil.ExtractComponentKey(value);
			DependencyModel dependency = new DependencyModel(DependencyType.ServiceOverride, dependencyKey, targetType, false);
			return base.Context.Kernel.Resolver.Resolve(CreationContext.Empty, null, base.Context.CurrentModel, dependency);
		}

		// Token: 0x06000219 RID: 537 RVA: 0x00008486 File Offset: 0x00007486
		public override object PerformConversion(IConfiguration configuration, Type targetType)
		{
			return this.PerformConversion(configuration.Value, targetType);
		}
	}
}
