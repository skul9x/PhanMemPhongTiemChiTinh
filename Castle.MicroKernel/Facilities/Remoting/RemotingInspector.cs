using System;
using System.Runtime.Remoting;
using Castle.Core;
using Castle.MicroKernel;
using Castle.MicroKernel.Facilities;
using Castle.MicroKernel.ModelBuilder;
using Castle.MicroKernel.SubSystems.Conversion;

namespace Castle.Facilities.Remoting
{
	// Token: 0x02000024 RID: 36
	public class RemotingInspector : IContributeComponentModelConstruction
	{
		// Token: 0x06000092 RID: 146 RVA: 0x00003DE3 File Offset: 0x00002DE3
		public RemotingInspector(ITypeConverter converter, bool isServer, bool isClient, string baseUri, RemotingRegistry remoteRegistry, RemotingRegistry localRegistry)
		{
			this.converter = converter;
			this.isServer = isServer;
			this.isClient = isClient;
			this.baseUri = baseUri;
			this.remoteRegistry = remoteRegistry;
			this.localRegistry = localRegistry;
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00003E18 File Offset: 0x00002E18
		public void ProcessModel(IKernel kernel, ComponentModel model)
		{
			if (model.Configuration == null)
			{
				return;
			}
			string text = model.Configuration.Attributes["remoteserver"];
			string text2 = model.Configuration.Attributes["remoteclient"];
			RemotingStrategy server = RemotingStrategy.None;
			RemotingStrategy client = RemotingStrategy.None;
			if (text == null && text2 == null)
			{
				return;
			}
			if (text != null)
			{
				server = (RemotingStrategy)this.converter.PerformConversion(text, typeof(RemotingStrategy));
			}
			if (text2 != null)
			{
				client = (RemotingStrategy)this.converter.PerformConversion(text2, typeof(RemotingStrategy));
			}
			this.DoSemanticCheck(server, model, client);
			this.ConfigureServerComponent(server, model.Implementation, model);
			this.ConfigureClientComponent(client, model.Service, model);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00003EC8 File Offset: 0x00002EC8
		private void ConfigureServerComponent(RemotingStrategy server, Type type, ComponentModel model)
		{
			if (server == RemotingStrategy.None)
			{
				return;
			}
			string text = this.ConstructServerURI(server, model.Name, model);
			switch (server)
			{
			case RemotingStrategy.Singleton:
				this.CheckURIIsNotNull(text, model.Name);
				RemotingConfiguration.RegisterWellKnownServiceType(type, text, WellKnownObjectMode.Singleton);
				return;
			case RemotingStrategy.SingleCall:
				this.CheckURIIsNotNull(text, model.Name);
				RemotingConfiguration.RegisterWellKnownServiceType(type, text, WellKnownObjectMode.SingleCall);
				return;
			case RemotingStrategy.ClientActivated:
				RemotingConfiguration.RegisterActivatedServiceType(type);
				return;
			case RemotingStrategy.Component:
				this.localRegistry.AddComponentEntry(model);
				return;
			case RemotingStrategy.RecoverableComponent:
				this.CheckURIIsNotNull(text, model.Name);
				RemotingInspector.ValidateLifeStyle(model);
				this.localRegistry.AddComponentEntry(model);
				model.ExtendedProperties.Add("remoting.uri", text);
				model.ExtendedProperties.Add("remoting.afinity", true);
				model.CustomComponentActivator = typeof(RemoteMarshallerActivator);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00003F9D File Offset: 0x00002F9D
		private static void ValidateLifeStyle(ComponentModel model)
		{
			if (model.LifestyleType != LifestyleType.Singleton && model.LifestyleType != LifestyleType.Undefined)
			{
				throw new FacilityException(string.Format("Component {0} is marked as a 'RecoverableComponent' but is using a lifestyle different than Singleton. Unfortunatelly Singleton is the only lifestyle supported for this of remoting component configuration", model.Name));
			}
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00003FC8 File Offset: 0x00002FC8
		private void ConfigureClientComponent(RemotingStrategy client, Type type, ComponentModel model)
		{
			if (client == RemotingStrategy.None)
			{
				return;
			}
			this.ResetDependencies(model);
			string text = this.ConstructClientURI(client, model.Name, model);
			bool flag = Convert.ToBoolean(model.Configuration.Attributes["skipRemotingRegistration"]);
			switch (client)
			{
			case RemotingStrategy.Singleton:
			case RemotingStrategy.SingleCall:
				if (!flag)
				{
					RemotingConfiguration.RegisterWellKnownClientType(type, text);
				}
				model.ExtendedProperties.Add("remoting.uri", text);
				model.CustomComponentActivator = typeof(RemoteActivator);
				return;
			case RemotingStrategy.ClientActivated:
				this.CheckHasBaseURI();
				if (!flag)
				{
					RemotingConfiguration.RegisterActivatedClientType(type, this.baseUri);
				}
				model.ExtendedProperties.Add("remoting.appuri", this.baseUri);
				model.CustomComponentActivator = typeof(RemoteClientActivatedActivator);
				return;
			case RemotingStrategy.Component:
				model.ExtendedProperties.Add("remoting.remoteregistry", this.remoteRegistry);
				model.CustomComponentActivator = typeof(RemoteActivatorThroughRegistry);
				return;
			case RemotingStrategy.RecoverableComponent:
			{
				this.CheckHasBaseURI();
				string value = RemotingInspector.SetUriExtensionIfNeeded(text);
				model.ExtendedProperties.Add("remoting.uri", value);
				model.ExtendedProperties.Add("remoting.remoteregistry", this.remoteRegistry);
				model.CustomComponentActivator = typeof(RemoteActivatorThroughConnector);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000040FC File Offset: 0x000030FC
		private void DoSemanticCheck(RemotingStrategy server, ComponentModel model, RemotingStrategy client)
		{
			if (server != RemotingStrategy.None && client != RemotingStrategy.None)
			{
				string message = string.Format("Component {0} cannot be a remote server and a client at the same time", model.Name);
				throw new FacilityException(message);
			}
			if (server == RemotingStrategy.Component && !this.isServer)
			{
				string message2 = string.Format("Component {0} was marked with remoteserver='component', but you must enable the remoting facility with isServer='true' to serve components this way", model.Name);
				throw new FacilityException(message2);
			}
			if (client == RemotingStrategy.Component && !this.isClient)
			{
				string message3 = string.Format("Component {0} was marked with remoteserver='component', but you must enable the remoting facility with isServer='true' to serve components this way", model.Name);
				throw new FacilityException(message3);
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004170 File Offset: 0x00003170
		private string ConstructClientURI(RemotingStrategy client, string componentId, ComponentModel model)
		{
			if (client == RemotingStrategy.ClientActivated)
			{
				return null;
			}
			string text = model.Configuration.Attributes["uri"];
			string result;
			if (client != RemotingStrategy.None && this.baseUri != null && text == null)
			{
				result = this.BuildUri(componentId);
			}
			else
			{
				result = text;
			}
			return result;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x000041B4 File Offset: 0x000031B4
		private string BuildUri(string cpntUri)
		{
			string result;
			if (this.baseUri.EndsWith("/"))
			{
				result = RemotingInspector.SetUriExtensionIfNeeded(string.Format("{0}{1}", this.baseUri, cpntUri));
			}
			else
			{
				result = RemotingInspector.SetUriExtensionIfNeeded(string.Format("{0}/{1}", this.baseUri, cpntUri));
			}
			return result;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004204 File Offset: 0x00003204
		private static string SetUriExtensionIfNeeded(string uri)
		{
			if (!uri.EndsWith(".rem"))
			{
				return uri + ".rem";
			}
			return uri;
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004220 File Offset: 0x00003220
		private string ConstructServerURI(RemotingStrategy server, string componentId, ComponentModel model)
		{
			if (server == RemotingStrategy.ClientActivated)
			{
				return null;
			}
			string text = model.Configuration.Attributes["uri"];
			string result;
			if (text == null)
			{
				result = RemotingInspector.SetUriExtensionIfNeeded(componentId);
			}
			else
			{
				result = RemotingInspector.SetUriExtensionIfNeeded(text);
			}
			return result;
		}

		// Token: 0x0600009C RID: 156 RVA: 0x0000425D File Offset: 0x0000325D
		private void ResetDependencies(ComponentModel model)
		{
			model.Dependencies.Clear();
			model.Constructors.Clear();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004278 File Offset: 0x00003278
		private void CheckHasBaseURI()
		{
			if (this.baseUri == null)
			{
				string message = "baseUri must be defined in order to use client activated objects";
				throw new FacilityException(message);
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x0000429C File Offset: 0x0000329C
		private void CheckURIIsNotNull(string uri, string componentId)
		{
			if (uri == null)
			{
				string message = string.Format("Could not obtain (or infer) URI for remote component {0}", componentId);
				throw new FacilityException(message);
			}
		}

		// Token: 0x04000026 RID: 38
		private const string UriExtension = ".rem";

		// Token: 0x04000027 RID: 39
		private readonly RemotingRegistry remoteRegistry;

		// Token: 0x04000028 RID: 40
		private readonly RemotingRegistry localRegistry;

		// Token: 0x04000029 RID: 41
		private readonly ITypeConverter converter;

		// Token: 0x0400002A RID: 42
		private readonly string baseUri;

		// Token: 0x0400002B RID: 43
		private readonly bool isServer;

		// Token: 0x0400002C RID: 44
		private readonly bool isClient;
	}
}
