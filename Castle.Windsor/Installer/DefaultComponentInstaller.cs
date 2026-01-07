using System;
using System.Configuration;
using Castle.Core.Configuration;
using Castle.Core.Resource;
using Castle.MicroKernel;
using Castle.Windsor.Configuration.Interpreters;

namespace Castle.Windsor.Installer
{
	// Token: 0x02000026 RID: 38
	public class DefaultComponentInstaller : IComponentsInstaller
	{
		// Token: 0x060000FF RID: 255 RVA: 0x0000491D File Offset: 0x0000391D
		public void SetUp(IWindsorContainer container, IConfigurationStore store)
		{
			this.SetUpComponents(store.GetBootstrapComponents(), container);
			this.SetUpFacilities(store.GetFacilities(), container);
			this.SetUpComponents(store.GetComponents(), container);
			this.SetUpChildContainers(store.GetConfigurationForChildContainers(), container);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00004954 File Offset: 0x00003954
		protected virtual void SetUpFacilities(IConfiguration[] configurations, IWindsorContainer container)
		{
			foreach (IConfiguration configuration in configurations)
			{
				string key = configuration.Attributes["id"];
				string text = configuration.Attributes["type"];
				if (text != null && text.Length != 0)
				{
					Type facilityType = this.ObtainType(text);
					IFacility facility = this.InstantiateFacility(facilityType);
					container.AddFacility(key, facility);
				}
			}
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000049C4 File Offset: 0x000039C4
		protected virtual void SetUpComponents(IConfiguration[] configurations, IWindsorContainer container)
		{
			foreach (IConfiguration configuration in configurations)
			{
				string key = configuration.Attributes["id"];
				string text = configuration.Attributes["type"];
				string text2 = configuration.Attributes["service"];
				if (text != null && text.Length != 0)
				{
					Type type = this.ObtainType(text);
					Type serviceType = type;
					if (text2 != null && text2.Length != 0)
					{
						serviceType = this.ObtainType(text2);
					}
					container.AddComponent(key, serviceType, type);
				}
			}
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00004A58 File Offset: 0x00003A58
		private void SetUpChildContainers(IConfiguration[] configurations, IWindsorContainer parentContainer)
		{
			foreach (IConfiguration configuration in configurations)
			{
				string name = configuration.Attributes["name"];
				new WindsorContainer(name, parentContainer, new XmlInterpreter(new StaticContentResource(configuration.Value)));
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00004AA4 File Offset: 0x00003AA4
		private Type ObtainType(string typeName)
		{
			Type type = Type.GetType(typeName, false, false);
			if (type == null)
			{
				string message = string.Format("The type name {0} could not be located", typeName);
				throw new ConfigurationErrorsException(message);
			}
			return type;
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00004AD4 File Offset: 0x00003AD4
		private IFacility InstantiateFacility(Type facilityType)
		{
			if (!typeof(IFacility).IsAssignableFrom(facilityType))
			{
				string message = string.Format("Type {0} does not implement the interface IFacility", facilityType.FullName);
				throw new ConfigurationErrorsException(message);
			}
			IFacility result;
			try
			{
				result = (IFacility)Activator.CreateInstance(facilityType);
			}
			catch (Exception)
			{
				string message2 = string.Format("Could not instantiate {0}. Does it have a public default constructor?", facilityType.FullName);
				throw new ConfigurationErrorsException(message2);
			}
			return result;
		}
	}
}
