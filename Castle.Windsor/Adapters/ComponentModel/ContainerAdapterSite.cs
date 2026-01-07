using System;
using System.ComponentModel;
using Castle.MicroKernel;

namespace Castle.Windsor.Adapters.ComponentModel
{
	// Token: 0x02000007 RID: 7
	internal class ContainerAdapterSite : IContainerAdapterSite, ISite, IServiceProvider
	{
		// Token: 0x0600002C RID: 44 RVA: 0x000028F4 File Offset: 0x000018F4
		public ContainerAdapterSite(IComponent component, IContainerAdapter container, string name)
		{
			this.component = component;
			this.container = container;
			this.name = name;
			this.effectiveName = name;
			if (name == null)
			{
				this.effectiveName = Guid.NewGuid().ToString();
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002941 File Offset: 0x00001941
		// (set) Token: 0x0600002E RID: 46 RVA: 0x00002949 File Offset: 0x00001949
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600002F RID: 47 RVA: 0x00002952 File Offset: 0x00001952
		public bool DesignMode
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002955 File Offset: 0x00001955
		public IComponent Component
		{
			get
			{
				return this.component;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000031 RID: 49 RVA: 0x0000295D File Offset: 0x0000195D
		public IContainer Container
		{
			get
			{
				return this.container;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002965 File Offset: 0x00001965
		public string EffectiveName
		{
			get
			{
				return this.effectiveName;
			}
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002970 File Offset: 0x00001970
		public object GetService(Type service)
		{
			if (service == typeof(ISite) || service == typeof(IContainerAdapterSite))
			{
				return this;
			}
			if (service == typeof(IHandler))
			{
				return this.container.Container.Kernel.GetHandler(this.effectiveName);
			}
			return this.container.GetService(service);
		}

		// Token: 0x04000007 RID: 7
		private string name;

		// Token: 0x04000008 RID: 8
		private string effectiveName;

		// Token: 0x04000009 RID: 9
		private IComponent component;

		// Token: 0x0400000A RID: 10
		private IContainerAdapter container;
	}
}
