using System;
using System.Collections;
using System.Configuration;
using Castle.Core.Configuration;
using Castle.Core.Resource;
using Castle.MicroKernel;

namespace Castle.Windsor.Configuration.Interpreters
{
	// Token: 0x02000023 RID: 35
	public abstract class AbstractInterpreter : IConfigurationInterpreter
	{
		// Token: 0x060000D4 RID: 212 RVA: 0x000040B7 File Offset: 0x000030B7
		public AbstractInterpreter(IResource source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source", "IResource is null");
			}
			this.source = source;
			this.PushResource(source);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000040EB File Offset: 0x000030EB
		public AbstractInterpreter(string filename) : this(new FileResource(filename))
		{
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000040F9 File Offset: 0x000030F9
		public AbstractInterpreter() : this(new ConfigResource())
		{
		}

		// Token: 0x060000D7 RID: 215
		public abstract void ProcessResource(IResource resource, IConfigurationStore store);

		// Token: 0x060000D8 RID: 216 RVA: 0x00004106 File Offset: 0x00003106
		protected void PushResource(IResource resource)
		{
			this.resourceStack.Push(resource);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00004114 File Offset: 0x00003114
		protected void PopResource()
		{
			this.resourceStack.Pop();
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00004122 File Offset: 0x00003122
		protected IResource CurrentResource
		{
			get
			{
				if (this.resourceStack.Count == 0)
				{
					return null;
				}
				return this.resourceStack.Peek() as IResource;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00004143 File Offset: 0x00003143
		public IResource Source
		{
			get
			{
				return this.source;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000DC RID: 220 RVA: 0x0000414B File Offset: 0x0000314B
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00004153 File Offset: 0x00003153
		public string EnvironmentName
		{
			get
			{
				return this.environmentName;
			}
			set
			{
				this.environmentName = value;
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x0000415C File Offset: 0x0000315C
		protected void AddFacilityConfig(IConfiguration facility, IConfigurationStore store)
		{
			this.AddFacilityConfig(facility.Attributes["id"], facility, store);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00004176 File Offset: 0x00003176
		protected void AddComponentConfig(IConfiguration component, IConfigurationStore store)
		{
			this.AddComponentConfig(component.Attributes["id"], component, store);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00004190 File Offset: 0x00003190
		protected void AddChildContainerConfig(string name, IConfiguration childContainer, IConfigurationStore store)
		{
			this.AssertValidId(name);
			store.AddChildContainerConfiguration(name, childContainer);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x000041A1 File Offset: 0x000031A1
		protected void AddFacilityConfig(string id, IConfiguration facility, IConfigurationStore store)
		{
			this.AssertValidId(id);
			store.AddFacilityConfiguration(id, facility);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x000041B2 File Offset: 0x000031B2
		protected void AddComponentConfig(string id, IConfiguration component, IConfigurationStore store)
		{
			this.AssertValidId(id);
			store.AddComponentConfiguration(id, component);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000041C3 File Offset: 0x000031C3
		protected void AddBootstrapComponentConfig(string id, IConfiguration component, IConfigurationStore store)
		{
			this.AssertValidId(id);
			store.AddBootstrapComponentConfiguration(id, component);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000041D4 File Offset: 0x000031D4
		private void AssertValidId(string id)
		{
			if (id == null || id.Length == 0)
			{
				string message = "Component or Facility was declared without a proper 'id' attribute";
				throw new ConfigurationErrorsException(message);
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000041FC File Offset: 0x000031FC
		protected void ProcessInclude(string uri, IConfigurationStore store)
		{
			IResource resource = store.GetResource(uri, this.CurrentResource);
			this.PushResource(resource);
			this.ProcessResource(resource, store);
			this.PopResource();
		}

		// Token: 0x0400002D RID: 45
		protected static readonly string ContainersNodeName = "containers";

		// Token: 0x0400002E RID: 46
		protected static readonly string ContainerNodeName = "container";

		// Token: 0x0400002F RID: 47
		protected static readonly string FacilitiesNodeName = "facilities";

		// Token: 0x04000030 RID: 48
		protected static readonly string FacilityNodeName = "facility";

		// Token: 0x04000031 RID: 49
		protected static readonly string ComponentsNodeName = "components";

		// Token: 0x04000032 RID: 50
		protected static readonly string BootstrapNodeName = "bootstrap";

		// Token: 0x04000033 RID: 51
		protected static readonly string ComponentNodeName = "component";

		// Token: 0x04000034 RID: 52
		protected static readonly string IncludeNodeName = "include";

		// Token: 0x04000035 RID: 53
		protected static readonly string PropertiesNodeName = "properties";

		// Token: 0x04000036 RID: 54
		private IResource source;

		// Token: 0x04000037 RID: 55
		private Stack resourceStack = new Stack();

		// Token: 0x04000038 RID: 56
		private string environmentName;
	}
}
