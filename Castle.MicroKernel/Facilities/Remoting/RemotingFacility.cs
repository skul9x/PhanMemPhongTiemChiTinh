using System;
using System.Configuration;
using System.IO;
using System.Runtime.Remoting;
using Castle.MicroKernel;
using Castle.MicroKernel.Facilities;
using Castle.MicroKernel.SubSystems.Conversion;

namespace Castle.Facilities.Remoting
{
	// Token: 0x02000021 RID: 33
	public class RemotingFacility : AbstractFacility
	{
		// Token: 0x0600008B RID: 139 RVA: 0x00003B8C File Offset: 0x00002B8C
		protected override void Init()
		{
			this.ObtainConverter();
			this.SetUpRemotingConfiguration();
			this.baseUri = base.FacilityConfig.Attributes["baseUri"];
			string value = base.FacilityConfig.Attributes["isServer"];
			string value2 = base.FacilityConfig.Attributes["isClient"];
			if ("true".Equals(value))
			{
				this.isServer = true;
				this.ConfigureServerFacility();
			}
			if ("true".Equals(value2))
			{
				this.isClient = true;
				this.ConfigureClientFacility();
			}
			base.Kernel.ComponentModelBuilder.AddContributor(new RemotingInspector(this.converter, this.isServer, this.isClient, this.baseUri, this.remoteRegistry, this.localRegistry));
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00003C5C File Offset: 0x00002C5C
		private void SetUpRemotingConfiguration()
		{
			string text = base.FacilityConfig.Attributes["remotingConfigurationFile"];
			if (text == null)
			{
				return;
			}
			if (!Path.IsPathRooted(text))
			{
				text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, text);
			}
			if (!File.Exists(text))
			{
				string message = string.Format("Remoting configuration file '{0}' does not exist", text);
				throw new ConfigurationErrorsException(message);
			}
			RemotingConfiguration.Configure(text, false);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00003CC0 File Offset: 0x00002CC0
		private void ConfigureServerFacility()
		{
			base.Kernel.AddComponent("remoting.registry", typeof(RemotingRegistry));
			this.localRegistry = (RemotingRegistry)base.Kernel[typeof(RemotingRegistry)];
			string text = base.FacilityConfig.Attributes["registryUri"];
			if (text == null || text.Length == 0)
			{
				string message = "When the remote facility is configured as server you must supply the URI for the component registry using the attribute 'registryUri'";
				throw new ConfigurationErrorsException(message);
			}
			RemotingServices.Marshal(this.localRegistry, text, typeof(RemotingRegistry));
			this.disconnectLocalRegistry = true;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00003D54 File Offset: 0x00002D54
		private void ConfigureClientFacility()
		{
			string text = base.FacilityConfig.Attributes["remoteKernelUri"];
			if (text == null || text.Length == 0)
			{
				string message = "When the remote facility is configured as client you must supply the URI for the kernel using the attribute 'remoteKernelUri'";
				throw new ConfigurationErrorsException(message);
			}
			this.remoteRegistry = (RemotingRegistry)RemotingServices.Connect(typeof(RemotingRegistry), text);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00003DAA File Offset: 0x00002DAA
		private void ObtainConverter()
		{
			this.converter = (ITypeConverter)base.Kernel.GetSubSystem(SubSystemConstants.ConversionManagerKey);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00003DC7 File Offset: 0x00002DC7
		public override void Dispose()
		{
			if (this.disconnectLocalRegistry)
			{
				RemotingServices.Disconnect(this.localRegistry);
			}
			base.Dispose();
		}

		// Token: 0x04000018 RID: 24
		private ITypeConverter converter;

		// Token: 0x04000019 RID: 25
		private bool isServer;

		// Token: 0x0400001A RID: 26
		private bool isClient;

		// Token: 0x0400001B RID: 27
		private bool disconnectLocalRegistry;

		// Token: 0x0400001C RID: 28
		private string baseUri;

		// Token: 0x0400001D RID: 29
		private RemotingRegistry localRegistry;

		// Token: 0x0400001E RID: 30
		private RemotingRegistry remoteRegistry;
	}
}
