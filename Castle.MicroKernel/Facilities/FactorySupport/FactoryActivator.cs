using System;
using System.Collections;
using System.Reflection;
using Castle.Core;
using Castle.MicroKernel;
using Castle.MicroKernel.ComponentActivator;
using Castle.MicroKernel.Facilities;
using Castle.MicroKernel.SubSystems.Conversion;

namespace Castle.Facilities.FactorySupport
{
	// Token: 0x0200001A RID: 26
	public class FactoryActivator : DefaultComponentActivator
	{
		// Token: 0x06000073 RID: 115 RVA: 0x00003468 File Offset: 0x00002468
		public FactoryActivator(ComponentModel model, IKernel kernel, ComponentInstanceDelegate onCreation, ComponentInstanceDelegate onDestruction) : base(model, kernel, onCreation, onDestruction)
		{
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003478 File Offset: 0x00002478
		protected override object Instantiate(CreationContext context)
		{
			string text = (string)base.Model.ExtendedProperties["factoryId"];
			string text2 = (string)base.Model.ExtendedProperties["factoryCreate"];
			if (!base.Kernel.HasComponent(text))
			{
				string message = string.Format("You have specified a factory ('{2}') for the component '{0}' {1} but the kernel does not have this factory registered", base.Model.Name, base.Model.Implementation.FullName, text);
				throw new FacilityException(message);
			}
			IHandler handler = base.Kernel.GetHandler(text);
			Type implementation = handler.ComponentModel.Implementation;
			MethodInfo method = implementation.GetMethod(text2, BindingFlags.Static | BindingFlags.Public);
			MethodInfo method2 = implementation.GetMethod(text2, BindingFlags.Instance | BindingFlags.Public);
			if (method != null)
			{
				return this.Create(null, text, method, text2, context);
			}
			if (method2 != null)
			{
				object factoryInstance = base.Kernel[text];
				return this.Create(factoryInstance, text, method2, text2, context);
			}
			string message2 = string.Format("You have specified a factory ('{2}' - method to be called: {3}) for the component '{0}' {1} but we couldn't find the creation method(neither instance or static method with the name '{3}')", new object[]
			{
				base.Model.Name,
				base.Model.Implementation.FullName,
				text,
				text2
			});
			throw new FacilityException(message2);
		}

		// Token: 0x06000075 RID: 117 RVA: 0x000035A4 File Offset: 0x000025A4
		private object Create(object factoryInstance, string factoryId, MethodInfo instanceCreateMethod, string factoryCreate, CreationContext context)
		{
			IConversionManager conversionManager = (IConversionManager)base.Kernel.GetSubSystem(SubSystemConstants.ConversionManagerKey);
			object result;
			try
			{
				ParameterInfo[] parameters = instanceCreateMethod.GetParameters();
				ArrayList arrayList = new ArrayList();
				foreach (ParameterInfo parameterInfo in parameters)
				{
					Type parameterType = parameterInfo.ParameterType;
					DependencyModel dependency;
					if (conversionManager.IsSupportedAndPrimitiveType(parameterType))
					{
						dependency = new DependencyModel(DependencyType.Parameter, parameterInfo.Name, parameterType, false);
					}
					else
					{
						dependency = new DependencyModel(DependencyType.Service, parameterInfo.Name, parameterType, false);
					}
					if (!base.Kernel.Resolver.CanResolve(context, null, base.Model, dependency))
					{
						string message = string.Format("Factory Method {0}.{1} requires an argument '{2}' that could not be resolved", instanceCreateMethod.DeclaringType.FullName, instanceCreateMethod.Name, parameterInfo.Name);
						throw new FacilityException(message);
					}
					object value = base.Kernel.Resolver.Resolve(context, null, base.Model, dependency);
					arrayList.Add(value);
				}
				result = instanceCreateMethod.Invoke(factoryInstance, arrayList.ToArray());
			}
			catch (Exception innerException)
			{
				string message2 = string.Format("You have specified a factory ('{2}' - method to be called: {3}) for the component '{0}' {1} that failed during invoke.", new object[]
				{
					base.Model.Name,
					base.Model.Implementation.FullName,
					factoryId,
					factoryCreate
				});
				throw new FacilityException(message2, innerException);
			}
			return result;
		}
	}
}
