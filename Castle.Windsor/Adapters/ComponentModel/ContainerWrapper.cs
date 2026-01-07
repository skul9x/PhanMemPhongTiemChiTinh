using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Threading;
using Castle.Core;
using Castle.MicroKernel;

namespace Castle.Windsor.Adapters.ComponentModel
{
	// Token: 0x02000004 RID: 4
	public class ContainerWrapper : IContainerAdapter, IComponent, IContainer, IDisposable, IServiceContainer, IServiceProvider, IContainerAccessor
	{
		// Token: 0x06000002 RID: 2 RVA: 0x000020D0 File Offset: 0x000010D0
		public ContainerWrapper(IWindsorContainer container) : this(container, null)
		{
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020DC File Offset: 0x000010DC
		public ContainerWrapper(IWindsorContainer container, IServiceProvider parentProvider)
		{
			if (container == null)
			{
				container = this.CreateDefaultWindsorContainer();
			}
			if (container == null)
			{
				throw new ArgumentNullException("container");
			}
			this.container = container;
			this.parentProvider = parentProvider;
			this.rwlock = new ReaderWriterLock();
			this.RegisterAdapterWithKernel();
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002132 File Offset: 0x00001132
		// (set) Token: 0x06000005 RID: 5 RVA: 0x0000213A File Offset: 0x0000113A
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ISite Site
		{
			get
			{
				return this.site;
			}
			set
			{
				this.site = value;
			}
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000006 RID: 6 RVA: 0x00002143 File Offset: 0x00001143
		// (remove) Token: 0x06000007 RID: 7 RVA: 0x0000215C File Offset: 0x0000115C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public event EventHandler Disposed;

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000008 RID: 8 RVA: 0x00002178 File Offset: 0x00001178
		public virtual ComponentCollection Components
		{
			get
			{
				this.rwlock.AcquireReaderLock(-1);
				ComponentCollection result;
				try
				{
					IComponent[] array = new IComponent[this.sites.Count];
					for (int i = 0; i < this.sites.Count; i++)
					{
						array[i] = ((ISite)this.sites[i]).Component;
					}
					result = new ComponentCollection(array);
				}
				finally
				{
					this.rwlock.ReleaseReaderLock();
				}
				return result;
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021F8 File Offset: 0x000011F8
		public virtual void Add(IComponent component)
		{
			this.Add(component, null);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002204 File Offset: 0x00001204
		public virtual void Add(IComponent component, string name)
		{
			if (component != null)
			{
				this.rwlock.AcquireWriterLock(-1);
				try
				{
					ISite site = component.Site;
					if (site == null || site.Container != this)
					{
						IContainerAdapterSite containerAdapterSite = this.CreateSite(component, name);
						try
						{
							this.Kernel.AddComponentInstance(containerAdapterSite.EffectiveName, typeof(IComponent), component);
						}
						catch (ComponentRegistrationException ex)
						{
							throw new ArgumentException(ex.Message);
						}
						if (site != null)
						{
							site.Container.Remove(component);
						}
						component.Site = containerAdapterSite;
						this.sites.Add(containerAdapterSite);
					}
				}
				finally
				{
					this.rwlock.ReleaseWriterLock();
				}
			}
		}

		// Token: 0x0600000B RID: 11 RVA: 0x000022B8 File Offset: 0x000012B8
		public virtual void Remove(IComponent component)
		{
			this.Remove(component, true);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000022C4 File Offset: 0x000012C4
		private void Remove(IComponent component, bool fromKernel)
		{
			if (component != null)
			{
				this.rwlock.AcquireWriterLock(-1);
				try
				{
					IContainerAdapterSite containerAdapterSite = component.Site as ContainerAdapterSite;
					if (containerAdapterSite != null && containerAdapterSite.Container == this)
					{
						if (fromKernel && !this.Kernel.RemoveComponent(containerAdapterSite.EffectiveName))
						{
							throw new ArgumentException("Unable to remove the requested component");
						}
						component.Site = null;
						this.sites.Remove(containerAdapterSite);
					}
				}
				finally
				{
					this.rwlock.ReleaseWriterLock();
				}
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000234C File Offset: 0x0000134C
		protected virtual IWindsorContainer CreateDefaultWindsorContainer()
		{
			return null;
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000234F File Offset: 0x0000134F
		protected virtual IContainerAdapterSite CreateSite(IComponent component, string name)
		{
			return new ContainerAdapterSite(component, this, name);
		}

		// Token: 0x0600000F RID: 15 RVA: 0x0000235C File Offset: 0x0000135C
		public virtual object GetService(Type serviceType)
		{
			object obj = null;
			if (serviceType == typeof(IWindsorContainer) || serviceType == typeof(IServiceContainer) || serviceType == typeof(IContainer))
			{
				obj = this;
			}
			else if (serviceType == typeof(IKernel))
			{
				obj = this.Kernel;
			}
			else
			{
				try
				{
					obj = this.container[serviceType];
				}
				catch (ComponentNotFoundException)
				{
				}
				if (obj == null && this.parentProvider != null)
				{
					obj = this.parentProvider.GetService(serviceType);
				}
				if (obj == null && this.site != null)
				{
					obj = this.site.GetService(serviceType);
				}
			}
			return obj;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002400 File Offset: 0x00001400
		public virtual void AddService(Type serviceType, object serviceInstance)
		{
			this.AddService(serviceType, serviceInstance, false);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x0000240B File Offset: 0x0000140B
		public virtual void AddService(Type serviceType, ServiceCreatorCallback callback)
		{
			this.AddService(serviceType, callback, false);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002418 File Offset: 0x00001418
		public virtual void AddService(Type serviceType, object serviceInstance, bool promote)
		{
			if (serviceInstance is ServiceCreatorCallback)
			{
				this.AddService(serviceType, (ServiceCreatorCallback)serviceInstance, promote);
				return;
			}
			if (promote)
			{
				IServiceContainer parentServices = this.ParentServices;
				if (parentServices != null)
				{
					parentServices.AddService(serviceType, serviceInstance, promote);
					return;
				}
			}
			if (serviceType == null)
			{
				throw new ArgumentNullException("serviceType");
			}
			if (serviceInstance == null)
			{
				throw new ArgumentNullException("serviceInstance");
			}
			if (!serviceInstance.GetType().IsCOMObject && !serviceType.IsAssignableFrom(serviceInstance.GetType()))
			{
				throw new ArgumentException(string.Format("Invalid service '{0}' for type '{1}'", serviceInstance.GetType().FullName, serviceType.FullName));
			}
			if (this.HasService(serviceType))
			{
				throw new ArgumentException(string.Format("A service for type '{0}' already exists", serviceType.FullName));
			}
			string serviceName = this.GetServiceName(serviceType);
			this.Kernel.AddComponentInstance(serviceName, serviceType, serviceInstance);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000024E0 File Offset: 0x000014E0
		public virtual void AddService(Type serviceType, ServiceCreatorCallback callback, bool promote)
		{
			if (promote)
			{
				IServiceContainer parentServices = this.ParentServices;
				if (parentServices != null)
				{
					parentServices.AddService(serviceType, callback, promote);
					return;
				}
			}
			if (serviceType == null)
			{
				throw new ArgumentNullException("serviceType");
			}
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			if (this.HasService(serviceType))
			{
				throw new ArgumentException(string.Format("A service for type '{0}' already exists", serviceType.FullName), "serviceType");
			}
			string serviceName = this.GetServiceName(serviceType);
			ComponentModel componentModel = new ComponentModel(serviceName, serviceType, null);
			componentModel.ExtendedProperties.Add(ServiceCreatorCallbackActivator.ServiceContainerKey, this.GetService(typeof(IServiceContainer)));
			componentModel.ExtendedProperties.Add(ServiceCreatorCallbackActivator.ServiceCreatorCallbackKey, callback);
			componentModel.LifestyleType = LifestyleType.Singleton;
			componentModel.CustomComponentActivator = typeof(ServiceCreatorCallbackActivator);
			this.Kernel.AddCustomComponent(componentModel);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000025A9 File Offset: 0x000015A9
		public virtual void RemoveService(Type serviceType)
		{
			this.RemoveService(serviceType, false);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000025B4 File Offset: 0x000015B4
		public virtual void RemoveService(Type serviceType, bool promote)
		{
			if (promote)
			{
				IServiceContainer parentServices = this.ParentServices;
				if (parentServices != null)
				{
					parentServices.RemoveService(serviceType, promote);
					return;
				}
			}
			if (serviceType == null)
			{
				throw new ArgumentNullException("serviceType");
			}
			if (this.IsIntrinsicService(serviceType))
			{
				throw new ArgumentException("Cannot remove an instrinsic service");
			}
			string serviceName = this.GetServiceName(serviceType);
			if (!this.Kernel.RemoveComponent(serviceName))
			{
				throw new ArgumentException("Unable to remove the requested service");
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x0000261A File Offset: 0x0000161A
		private bool IsIntrinsicService(Type serviceType)
		{
			return serviceType == typeof(IWindsorContainer) || serviceType == typeof(IServiceContainer) || serviceType == typeof(IContainer) || serviceType == typeof(IKernel);
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002652 File Offset: 0x00001652
		private bool HasService(Type serviceType)
		{
			return this.IsIntrinsicService(serviceType) || this.Kernel.HasComponent(serviceType);
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000266B File Offset: 0x0000166B
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IWindsorContainer Container
		{
			get
			{
				return this.container;
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002673 File Offset: 0x00001673
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002684 File Offset: 0x00001684
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.rwlock.AcquireWriterLock(-1);
				try
				{
					this.DisposeContainer();
					this.DisposeComponent();
					this.RaiseDisposed();
				}
				finally
				{
					this.rwlock.ReleaseWriterLock();
				}
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000026D0 File Offset: 0x000016D0
		private void DisposeComponent()
		{
			if (this.site != null && this.site.Container != null)
			{
				this.site.Container.Remove(this);
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000026F8 File Offset: 0x000016F8
		private void DisposeContainer()
		{
			this.Kernel.ComponentUnregistered -= this.OnComponentUnregistered;
			for (int i = 0; i < this.sites.Count; i++)
			{
				ISite site = (ISite)this.sites[i];
				site.Component.Site = null;
				site.Component.Dispose();
			}
			this.sites.Clear();
			this.InternalDisposeContainer();
		}

		// Token: 0x0600001D RID: 29 RVA: 0x0000276C File Offset: 0x0000176C
		protected virtual void InternalDisposeContainer()
		{
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002770 File Offset: 0x00001770
		private void OnComponentUnregistered(string key, IHandler handler)
		{
			IComponent component = handler.Resolve(CreationContext.Empty) as IComponent;
			if (component == this)
			{
				this.Dispose();
				return;
			}
			if (component != null)
			{
				this.Remove(component, false);
			}
		}

		// Token: 0x0600001F RID: 31 RVA: 0x000027A4 File Offset: 0x000017A4
		private void RaiseDisposed()
		{
			if (this.Disposed != null)
			{
				this.Disposed(this, EventArgs.Empty);
				this.Disposed = null;
			}
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000027C8 File Offset: 0x000017C8
		~ContainerWrapper()
		{
			this.Dispose(false);
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000021 RID: 33 RVA: 0x000027F8 File Offset: 0x000017F8
		private IKernel Kernel
		{
			get
			{
				return this.container.Kernel;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002808 File Offset: 0x00001808
		private IServiceContainer ParentServices
		{
			get
			{
				IServiceContainer result = null;
				if (this.parentProvider != null)
				{
					result = (IServiceContainer)this.parentProvider.GetService(typeof(IServiceContainer));
				}
				if (this.site != null)
				{
					result = (IServiceContainer)this.site.GetService(typeof(IServiceContainer));
				}
				return result;
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002860 File Offset: 0x00001860
		private void RegisterAdapterWithKernel()
		{
			string key = string.Format("#ContainerAdapter:{0}#", Guid.NewGuid());
			this.Kernel.AddComponentInstance(key, this);
			this.Kernel.ComponentUnregistered += this.OnComponentUnregistered;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x000028A6 File Offset: 0x000018A6
		private string GetServiceName(Type serviceType)
		{
			return string.Format("#ContainerAdapterService:{0}#", serviceType.FullName);
		}

		// Token: 0x04000001 RID: 1
		private ISite site;

		// Token: 0x04000002 RID: 2
		private IWindsorContainer container;

		// Token: 0x04000003 RID: 3
		private IServiceProvider parentProvider;

		// Token: 0x04000004 RID: 4
		private IList sites = new ArrayList();

		// Token: 0x04000005 RID: 5
		private readonly ReaderWriterLock rwlock;
	}
}
