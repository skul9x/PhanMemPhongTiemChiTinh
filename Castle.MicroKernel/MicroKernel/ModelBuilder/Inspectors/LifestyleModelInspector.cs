using System;
using System.Configuration;
using Castle.Core;

namespace Castle.MicroKernel.ModelBuilder.Inspectors
{
	// Token: 0x02000052 RID: 82
	[Serializable]
	public class LifestyleModelInspector : IContributeComponentModelConstruction
	{
		// Token: 0x06000171 RID: 369 RVA: 0x00006917 File Offset: 0x00005917
		public virtual void ProcessModel(IKernel kernel, ComponentModel model)
		{
			if (!this.ReadLifestyleFromConfiguration(model))
			{
				this.ReadLifestyleFromType(model);
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000692C File Offset: 0x0000592C
		protected virtual bool ReadLifestyleFromConfiguration(ComponentModel model)
		{
			if (model.Configuration != null)
			{
				string text = model.Configuration.Attributes["lifestyle"];
				if (text != null)
				{
					try
					{
						LifestyleType lifestyleType = (LifestyleType)Enum.Parse(typeof(LifestyleType), text, true);
						model.LifestyleType = lifestyleType;
					}
					catch (Exception)
					{
						string message = string.Format("Could not convert the specified attribute value {0} to a valid LifestyleType enum type", text);
						throw new ConfigurationErrorsException(message);
					}
					if (model.LifestyleType == LifestyleType.Pooled)
					{
						this.ExtractPoolConfig(model);
					}
					else if (model.LifestyleType == LifestyleType.Custom)
					{
						this.ExtractCustomConfig(model);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000173 RID: 371 RVA: 0x000069C4 File Offset: 0x000059C4
		private void ExtractPoolConfig(ComponentModel model)
		{
			string text = model.Configuration.Attributes["initialPoolSize"];
			string text2 = model.Configuration.Attributes["maxPoolSize"];
			if (text != null)
			{
				model.ExtendedProperties[ExtendedPropertiesConstants.Pool_InitialPoolSize] = Convert.ToInt32(text);
			}
			if (text2 != null)
			{
				model.ExtendedProperties[ExtendedPropertiesConstants.Pool_MaxPoolSize] = Convert.ToInt32(text2);
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00006A3C File Offset: 0x00005A3C
		private void ExtractCustomConfig(ComponentModel model)
		{
			string text = model.Configuration.Attributes["customLifestyleType"];
			if (text != null)
			{
				try
				{
					model.CustomLifestyle = Type.GetType(text, true, false);
					return;
				}
				catch (Exception)
				{
					string message = string.Format("The Type {0} specified  in the customLifestyleType attribute could not be loaded.", text);
					throw new ConfigurationErrorsException(message);
				}
			}
			string message2 = "The attribute 'customLifestyleType' must be specified in conjunction with the 'lifestyle' attribute set to \"custom\".";
			throw new ConfigurationErrorsException(message2);
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00006AA4 File Offset: 0x00005AA4
		protected virtual void ReadLifestyleFromType(ComponentModel model)
		{
			object[] customAttributes = model.Implementation.GetCustomAttributes(typeof(LifestyleAttribute), true);
			if (customAttributes.Length != 0)
			{
				LifestyleAttribute lifestyleAttribute = (LifestyleAttribute)customAttributes[0];
				model.LifestyleType = lifestyleAttribute.Lifestyle;
				if (model.LifestyleType == LifestyleType.Custom)
				{
					CustomLifestyleAttribute customLifestyleAttribute = (CustomLifestyleAttribute)lifestyleAttribute;
					model.CustomLifestyle = customLifestyleAttribute.LifestyleHandlerType;
					return;
				}
				if (model.LifestyleType == LifestyleType.Pooled)
				{
					PooledAttribute pooledAttribute = (PooledAttribute)lifestyleAttribute;
					model.ExtendedProperties[ExtendedPropertiesConstants.Pool_InitialPoolSize] = pooledAttribute.InitialPoolSize;
					model.ExtendedProperties[ExtendedPropertiesConstants.Pool_MaxPoolSize] = pooledAttribute.MaxPoolSize;
				}
			}
		}
	}
}
