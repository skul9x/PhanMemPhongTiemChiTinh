using System;
using System.Reflection;
using Castle.Core;
using Castle.Core.Configuration;
using Castle.MicroKernel.SubSystems.Conversion;

namespace Castle.MicroKernel.ModelBuilder.Inspectors
{
	// Token: 0x02000054 RID: 84
	[Serializable]
	public class PropertiesDependenciesModelInspector : IContributeComponentModelConstruction
	{
		// Token: 0x06000183 RID: 387 RVA: 0x00006E44 File Offset: 0x00005E44
		public virtual void ProcessModel(IKernel kernel, ComponentModel model)
		{
			if (this.converter == null)
			{
				this.converter = (IConversionManager)kernel.GetSubSystem(SubSystemConstants.ConversionManagerKey);
			}
			this.InspectProperties(model);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00006E6C File Offset: 0x00005E6C
		protected virtual void InspectProperties(ComponentModel model)
		{
			if (model.InspectionBehavior == PropertiesInspectionBehavior.Undefined)
			{
				model.InspectionBehavior = this.GetInspectionBehaviorFromTheConfiguration(model.Configuration);
			}
			if (model.InspectionBehavior == PropertiesInspectionBehavior.None)
			{
				return;
			}
			BindingFlags bindingAttr;
			if (model.InspectionBehavior == PropertiesInspectionBehavior.DeclaredOnly)
			{
				bindingAttr = (BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
			}
			else
			{
				bindingAttr = (BindingFlags.Instance | BindingFlags.Public);
			}
			Type implementation = model.Implementation;
			PropertyInfo[] properties = implementation.GetProperties(bindingAttr);
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.CanWrite)
				{
					ParameterInfo[] indexParameters = propertyInfo.GetIndexParameters();
					if ((indexParameters == null || indexParameters.Length == 0) && !propertyInfo.IsDefined(typeof(DoNotWireAttribute), true))
					{
						Type propertyType = propertyInfo.PropertyType;
						DependencyModel dependency;
						if (this.converter.IsSupportedAndPrimitiveType(propertyType))
						{
							dependency = new DependencyModel(DependencyType.Parameter, propertyInfo.Name, propertyType, true);
						}
						else
						{
							if (!propertyType.IsInterface && !propertyType.IsClass)
							{
								goto IL_E5;
							}
							dependency = new DependencyModel(DependencyType.Service, propertyInfo.Name, propertyType, true);
						}
						model.Properties.Add(new PropertySet(propertyInfo, dependency));
					}
				}
				IL_E5:;
			}
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00006F70 File Offset: 0x00005F70
		private PropertiesInspectionBehavior GetInspectionBehaviorFromTheConfiguration(IConfiguration config)
		{
			if (config == null || config.Attributes["inspectionBehavior"] == null)
			{
				return PropertiesInspectionBehavior.All;
			}
			string text = config.Attributes["inspectionBehavior"];
			PropertiesInspectionBehavior result;
			try
			{
				result = (PropertiesInspectionBehavior)Enum.Parse(typeof(PropertiesInspectionBehavior), text, true);
			}
			catch (Exception)
			{
				string[] names = Enum.GetNames(typeof(PropertiesInspectionBehavior));
				string message = string.Format("Error on properties inspection. Could not convert the inspectionBehavior attribute value into an expected enum value. Value found is '{0}' while possible values are '{1}'", text, string.Join(",", names));
				throw new KernelException(message);
			}
			return result;
		}

		// Token: 0x04000066 RID: 102
		[NonSerialized]
		private IConversionManager converter;
	}
}
