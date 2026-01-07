using System;
using System.Reflection;
using Castle.Core;
using Castle.MicroKernel.SubSystems.Conversion;

namespace Castle.MicroKernel.ModelBuilder.Inspectors
{
	// Token: 0x0200004D RID: 77
	[Serializable]
	public class ConstructorDependenciesModelInspector : IContributeComponentModelConstruction
	{
		// Token: 0x06000163 RID: 355 RVA: 0x000065D0 File Offset: 0x000055D0
		public virtual void ProcessModel(IKernel kernel, ComponentModel model)
		{
			if (this.converter == null)
			{
				this.converter = (IConversionManager)kernel.GetSubSystem(SubSystemConstants.ConversionManagerKey);
			}
			Type implementation = model.Implementation;
			ConstructorInfo[] constructors = implementation.GetConstructors(BindingFlags.Instance | BindingFlags.Public);
			foreach (ConstructorInfo constructor in constructors)
			{
				model.Constructors.Add(this.CreateConstructorCandidate(constructor));
			}
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00006638 File Offset: 0x00005638
		protected virtual ConstructorCandidate CreateConstructorCandidate(ConstructorInfo constructor)
		{
			ParameterInfo[] parameters = constructor.GetParameters();
			DependencyModel[] array = new DependencyModel[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				ParameterInfo parameterInfo = parameters[i];
				Type parameterType = parameterInfo.ParameterType;
				if (this.converter.IsSupportedAndPrimitiveType(parameterType))
				{
					array[i] = new DependencyModel(DependencyType.Parameter, parameterInfo.Name, parameterType, false);
				}
				else
				{
					array[i] = new DependencyModel(DependencyType.Service, parameterInfo.Name, parameterType, false);
				}
			}
			return new ConstructorCandidate(constructor, array);
		}

		// Token: 0x0400005F RID: 95
		[NonSerialized]
		private IConversionManager converter;
	}
}
