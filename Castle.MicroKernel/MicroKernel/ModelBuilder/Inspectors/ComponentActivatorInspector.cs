using System;
using System.Configuration;
using Castle.Core;

namespace Castle.MicroKernel.ModelBuilder.Inspectors
{
	// Token: 0x02000049 RID: 73
	[Serializable]
	public class ComponentActivatorInspector : IContributeComponentModelConstruction
	{
		// Token: 0x06000153 RID: 339 RVA: 0x00006150 File Offset: 0x00005150
		public virtual void ProcessModel(IKernel kernel, ComponentModel model)
		{
			if (!this.ReadComponentActivatorFromConfiguration(model))
			{
				this.ReadComponentActivatorFromType(model);
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00006164 File Offset: 0x00005164
		protected virtual bool ReadComponentActivatorFromConfiguration(ComponentModel model)
		{
			if (model.Configuration != null)
			{
				string text = model.Configuration.Attributes["componentActivatorType"];
				if (text == null)
				{
					return false;
				}
				try
				{
					Type type = Type.GetType(text, true, false);
					this.ValidateComponentActivator(type);
					model.CustomComponentActivator = type;
				}
				catch (Exception inner)
				{
					string message = string.Format("The Type '{0}' specified  in the componentActivatorType attribute could not be loaded.", text);
					throw new ConfigurationErrorsException(message, inner);
				}
			}
			return false;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x000061D4 File Offset: 0x000051D4
		protected virtual void ReadComponentActivatorFromType(ComponentModel model)
		{
			object[] customAttributes = model.Implementation.GetCustomAttributes(typeof(ComponentActivatorAttribute), true);
			if (customAttributes.Length != 0)
			{
				ComponentActivatorAttribute componentActivatorAttribute = (ComponentActivatorAttribute)customAttributes[0];
				this.ValidateComponentActivator(componentActivatorAttribute.ComponentActivatorType);
				model.CustomComponentActivator = componentActivatorAttribute.ComponentActivatorType;
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00006220 File Offset: 0x00005220
		protected virtual void ValidateComponentActivator(Type customComponentActivator)
		{
			if (!typeof(IComponentActivator).IsAssignableFrom(customComponentActivator))
			{
				string message = string.Format("The Type '{0}' specified  in the componentActivatorType attribute must implement Castle.MicroKernel.IComponentActivator", customComponentActivator.FullName);
				throw new InvalidOperationException(message);
			}
		}
	}
}
