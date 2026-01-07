using System;
using Castle.Core;
using Castle.Core.Configuration;
using Castle.MicroKernel.Util;

namespace Castle.MicroKernel.ModelBuilder.Inspectors
{
	// Token: 0x0200004C RID: 76
	[Serializable]
	public class ConfigurationParametersInspector : IContributeComponentModelConstruction
	{
		// Token: 0x06000160 RID: 352 RVA: 0x00006478 File Offset: 0x00005478
		public virtual void ProcessModel(IKernel kernel, ComponentModel model)
		{
			if (model.Configuration == null)
			{
				return;
			}
			IConfiguration configuration = model.Configuration.Children["parameters"];
			if (configuration == null)
			{
				return;
			}
			foreach (object obj in configuration.Children)
			{
				IConfiguration configuration2 = (IConfiguration)obj;
				string name = configuration2.Name;
				string value = configuration2.Value;
				if (value == null && configuration2.Children.Count != 0)
				{
					IConfiguration configNode = configuration2.Children[0];
					model.Parameters.Add(name, configNode);
				}
				else
				{
					model.Parameters.Add(name, value);
				}
			}
			foreach (object obj2 in model.Parameters)
			{
				ParameterModel parameterModel = (ParameterModel)obj2;
				if (parameterModel.Value != null && ReferenceExpressionUtil.IsReference(parameterModel.Value))
				{
					string dependencyKey = ReferenceExpressionUtil.ExtractComponentKey(parameterModel.Value);
					model.Dependencies.Add(new DependencyModel(DependencyType.ServiceOverride, dependencyKey, null, false));
				}
			}
		}
	}
}
