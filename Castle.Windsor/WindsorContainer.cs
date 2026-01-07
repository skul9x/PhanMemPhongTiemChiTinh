using System;
using System.Collections;
using Castle.Core;
using Castle.MicroKernel;
using Castle.Windsor.Configuration;
using Castle.Windsor.Configuration.Interpreters;
using Castle.Windsor.Installer;
using Castle.Windsor.Proxy;

namespace Castle.Windsor
{
	// Token: 0x0200002D RID: 45
	[Serializable]
	public class WindsorContainer : MarshalByRefObject, IWindsorContainer, IServiceProviderEx, IServiceProvider, IDisposable
	{
		// Token: 0x06000144 RID: 324 RVA: 0x00004E98 File Offset: 0x00003E98
		public WindsorContainer() : this(new DefaultKernel(), new DefaultComponentInstaller())
		{
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00004EAA File Offset: 0x00003EAA
		public WindsorContainer(IConfigurationStore store) : this()
		{
			this.kernel.ConfigurationStore = store;
			this.RunInstaller();
		}

		// Token: 0x06000146 RID: 326 RVA: 0x00004EC4 File Offset: 0x00003EC4
		public WindsorContainer(IConfigurationInterpreter interpreter) : this()
		{
			if (interpreter == null)
			{
				throw new ArgumentNullException("interpreter");
			}
			interpreter.ProcessResource(interpreter.Source, this.kernel.ConfigurationStore);
			this.RunInstaller();
		}

		// Token: 0x06000147 RID: 327 RVA: 0x00004EF8 File Offset: 0x00003EF8
		public WindsorContainer(IConfigurationInterpreter interpreter, IEnvironmentInfo environmentInfo) : this()
		{
			if (interpreter == null)
			{
				throw new ArgumentNullException("interpreter");
			}
			if (environmentInfo == null)
			{
				throw new ArgumentNullException("environmentInfo");
			}
			interpreter.EnvironmentName = environmentInfo.GetEnvironmentName();
			interpreter.ProcessResource(interpreter.Source, this.kernel.ConfigurationStore);
			this.RunInstaller();
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00004F50 File Offset: 0x00003F50
		public WindsorContainer(string xmlFile) : this(new XmlInterpreter(xmlFile))
		{
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00004F60 File Offset: 0x00003F60
		public WindsorContainer(IKernel kernel, IComponentsInstaller installer) : this(Guid.NewGuid().ToString(), kernel, installer)
		{
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00004F88 File Offset: 0x00003F88
		public WindsorContainer(string name, IKernel kernel, IComponentsInstaller installer)
		{
			this.name = Guid.NewGuid().ToString();
			this.childContainers = Hashtable.Synchronized(new Hashtable());
			base..ctor();
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (kernel == null)
			{
				throw new ArgumentNullException("kernel");
			}
			if (installer == null)
			{
				throw new ArgumentNullException("installer");
			}
			this.name = name;
			this.kernel = kernel;
			this.kernel.ProxyFactory = new DefaultProxyFactory();
			this.installer = installer;
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00005014 File Offset: 0x00004014
		public WindsorContainer(IProxyFactory proxyFactory)
		{
			this.name = Guid.NewGuid().ToString();
			this.childContainers = Hashtable.Synchronized(new Hashtable());
			base..ctor();
			if (proxyFactory == null)
			{
				throw new ArgumentNullException("proxyFactory");
			}
			this.kernel = new DefaultKernel(proxyFactory);
			this.installer = new DefaultComponentInstaller();
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00005078 File Offset: 0x00004078
		public WindsorContainer(IWindsorContainer parent, IConfigurationInterpreter interpreter) : this()
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			if (interpreter == null)
			{
				throw new ArgumentNullException("interpreter");
			}
			parent.AddChildContainer(this);
			interpreter.ProcessResource(interpreter.Source, this.kernel.ConfigurationStore);
			this.RunInstaller();
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000050CC File Offset: 0x000040CC
		public WindsorContainer(string name, IWindsorContainer parent, IConfigurationInterpreter interpreter) : this()
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (parent == null)
			{
				throw new ArgumentNullException("parent");
			}
			if (interpreter == null)
			{
				throw new ArgumentNullException("interpreter");
			}
			this.name = name;
			parent.AddChildContainer(this);
			interpreter.ProcessResource(interpreter.Source, this.kernel.ConfigurationStore);
			this.RunInstaller();
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00005134 File Offset: 0x00004134
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600014F RID: 335 RVA: 0x0000513C File Offset: 0x0000413C
		public virtual IKernel Kernel
		{
			get
			{
				return this.kernel;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00005144 File Offset: 0x00004144
		// (set) Token: 0x06000151 RID: 337 RVA: 0x0000514C File Offset: 0x0000414C
		public virtual IWindsorContainer Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				if (value == null)
				{
					if (this.parent != null)
					{
						this.parent.RemoveChildContainer(this);
						this.parent = null;
						return;
					}
				}
				else if (value != this.parent)
				{
					this.parent = value;
					this.parent.AddChildContainer(this);
				}
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00005189 File Offset: 0x00004189
		public virtual void AddFacility(string key, IFacility facility)
		{
			this.kernel.AddFacility(key, facility);
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00005198 File Offset: 0x00004198
		public virtual void AddComponent(string key, Type classType)
		{
			this.kernel.AddComponent(key, classType);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x000051A7 File Offset: 0x000041A7
		public virtual void AddComponent(string key, Type serviceType, Type classType)
		{
			this.kernel.AddComponent(key, serviceType, classType);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x000051B7 File Offset: 0x000041B7
		public void AddComponentWithLifestyle(string key, Type classType, LifestyleType lifestyle)
		{
			this.kernel.AddComponent(key, classType, lifestyle, true);
		}

		// Token: 0x06000156 RID: 342 RVA: 0x000051C8 File Offset: 0x000041C8
		public void AddComponentWithLifestyle(string key, Type serviceType, Type classType, LifestyleType lifestyle)
		{
			this.kernel.AddComponent(key, serviceType, classType, lifestyle, true);
		}

		// Token: 0x06000157 RID: 343 RVA: 0x000051DB File Offset: 0x000041DB
		public virtual void AddComponentWithProperties(string key, Type classType, IDictionary extendedProperties)
		{
			this.kernel.AddComponentWithExtendedProperties(key, classType, extendedProperties);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x000051EB File Offset: 0x000041EB
		public virtual void AddComponentWithProperties(string key, Type serviceType, Type classType, IDictionary extendedProperties)
		{
			this.kernel.AddComponentWithExtendedProperties(key, serviceType, classType, extendedProperties);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00005200 File Offset: 0x00004200
		public void AddComponent<T>()
		{
			Type typeFromHandle = typeof(T);
			this.AddComponent(typeFromHandle.FullName, typeFromHandle);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00005225 File Offset: 0x00004225
		public void AddComponent<T>(string key)
		{
			this.AddComponent(key, typeof(T));
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00005238 File Offset: 0x00004238
		public void AddComponentWithLifestyle<T>(LifestyleType lifestyle)
		{
			Type typeFromHandle = typeof(T);
			this.AddComponentWithLifestyle(typeFromHandle.FullName, typeFromHandle, lifestyle);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000525E File Offset: 0x0000425E
		public void AddComponent<I, T>(string key) where T : class
		{
			this.AddComponent(key, typeof(I), typeof(T));
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000527C File Offset: 0x0000427C
		public void AddComponentWithLifestyle<I, T>(LifestyleType lifestyle) where T : class
		{
			Type typeFromHandle = typeof(T);
			this.AddComponentWithLifestyle(typeFromHandle.FullName, typeof(I), typeFromHandle, lifestyle);
		}

		// Token: 0x0600015E RID: 350 RVA: 0x000052AC File Offset: 0x000042AC
		public void AddComponentWithLifestyle<T>(string key, LifestyleType lifestyle)
		{
			this.AddComponentWithLifestyle(key, typeof(T), lifestyle);
		}

		// Token: 0x0600015F RID: 351 RVA: 0x000052C0 File Offset: 0x000042C0
		public void AddComponent<I, T>() where T : class
		{
			Type typeFromHandle = typeof(T);
			this.AddComponent(typeFromHandle.FullName, typeof(I), typeFromHandle);
		}

		// Token: 0x06000160 RID: 352 RVA: 0x000052EF File Offset: 0x000042EF
		public void AddComponentWithLifestyle<I, T>(string key, LifestyleType lifestyle) where T : class
		{
			this.AddComponentWithLifestyle(key, typeof(I), typeof(T), lifestyle);
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00005310 File Offset: 0x00004310
		public void AddComponentWithProperties<T>(IDictionary extendedProperties)
		{
			Type typeFromHandle = typeof(T);
			this.AddComponentWithProperties(typeFromHandle.FullName, typeFromHandle, extendedProperties);
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00005336 File Offset: 0x00004336
		public void AddComponentWithProperties<T>(string key, IDictionary extendedProperties)
		{
			this.AddComponentWithProperties(key, typeof(T), extendedProperties);
		}

		// Token: 0x06000163 RID: 355 RVA: 0x0000534C File Offset: 0x0000434C
		public void AddComponentWithLifestyle<I, T>(IDictionary extendedProperties) where T : class
		{
			Type typeFromHandle = typeof(T);
			this.AddComponentWithProperties(typeFromHandle.FullName, typeof(I), typeFromHandle, extendedProperties);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x0000537C File Offset: 0x0000437C
		public void AddComponentWithLifestyle<I, T>(string key, IDictionary extendedProperties) where T : class
		{
			this.AddComponentWithProperties(key, typeof(I), typeof(T), extendedProperties);
		}

		// Token: 0x06000165 RID: 357 RVA: 0x0000539A File Offset: 0x0000439A
		public virtual object Resolve(string key)
		{
			return this.kernel[key];
		}

		// Token: 0x06000166 RID: 358 RVA: 0x000053A8 File Offset: 0x000043A8
		public virtual object Resolve(Type service, IDictionary arguments)
		{
			return this.kernel.Resolve(service, arguments);
		}

		// Token: 0x06000167 RID: 359 RVA: 0x000053B7 File Offset: 0x000043B7
		public virtual object Resolve(string key, IDictionary arguments)
		{
			return this.kernel.Resolve(key, arguments);
		}

		// Token: 0x06000168 RID: 360 RVA: 0x000053C6 File Offset: 0x000043C6
		public virtual object Resolve(Type service)
		{
			return this.kernel[service];
		}

		// Token: 0x17000039 RID: 57
		public virtual object this[string key]
		{
			get
			{
				return this.Resolve(key);
			}
		}

		// Token: 0x1700003A RID: 58
		public virtual object this[Type service]
		{
			get
			{
				return this.Resolve(service);
			}
		}

		// Token: 0x0600016B RID: 363 RVA: 0x000053E6 File Offset: 0x000043E6
		public virtual object Resolve(string key, Type service)
		{
			return this.kernel.Resolve(key, service);
		}

		// Token: 0x0600016C RID: 364 RVA: 0x000053F5 File Offset: 0x000043F5
		public virtual object Resolve(string key, Type service, IDictionary arguments)
		{
			return this.kernel.Resolve(key, service, arguments);
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00005405 File Offset: 0x00004405
		public T Resolve<T>(IDictionary arguments)
		{
			return (T)((object)this.Resolve(typeof(T), arguments));
		}

		// Token: 0x0600016E RID: 366 RVA: 0x0000541D File Offset: 0x0000441D
		public virtual T Resolve<T>(string key, IDictionary arguments)
		{
			return (T)((object)this.Resolve(key, typeof(T), arguments));
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00005436 File Offset: 0x00004436
		public T Resolve<T>()
		{
			return (T)((object)this.Resolve(typeof(T)));
		}

		// Token: 0x06000170 RID: 368 RVA: 0x0000544D File Offset: 0x0000444D
		public virtual T Resolve<T>(string key)
		{
			return (T)((object)this.Resolve(key, typeof(T)));
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00005465 File Offset: 0x00004465
		public virtual void Release(object instance)
		{
			this.kernel.ReleaseComponent(instance);
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00005474 File Offset: 0x00004474
		public virtual void AddChildContainer(IWindsorContainer childContainer)
		{
			if (childContainer == null)
			{
				throw new ArgumentNullException("childContainer");
			}
			if (!this.childContainers.Contains(childContainer.Name))
			{
				lock (this.childContainers.SyncRoot)
				{
					if (!this.childContainers.Contains(childContainer.Name))
					{
						this.kernel.AddChildKernel(childContainer.Kernel);
						this.childContainers.Add(childContainer.Name, childContainer);
						childContainer.Parent = this;
					}
				}
			}
		}

		// Token: 0x06000173 RID: 371 RVA: 0x0000550C File Offset: 0x0000450C
		public virtual void RemoveChildContainer(IWindsorContainer childContainer)
		{
			if (childContainer == null)
			{
				throw new ArgumentNullException("childContainer");
			}
			if (this.childContainers.Contains(childContainer.Name))
			{
				lock (this.childContainers.SyncRoot)
				{
					if (this.childContainers.Contains(childContainer.Name))
					{
						this.kernel.RemoveChildKernel(childContainer.Kernel);
						this.childContainers.Remove(childContainer.Name);
						childContainer.Parent = null;
					}
				}
			}
		}

		// Token: 0x06000174 RID: 372 RVA: 0x000055A4 File Offset: 0x000045A4
		public IWindsorContainer GetChildContainer(string name)
		{
			return this.childContainers[name] as IWindsorContainer;
		}

		// Token: 0x06000175 RID: 373 RVA: 0x000055B7 File Offset: 0x000045B7
		public object GetService(Type serviceType)
		{
			return this.kernel.Resolve(serviceType);
		}

		// Token: 0x06000176 RID: 374 RVA: 0x000055C8 File Offset: 0x000045C8
		public T GetService<T>()
		{
			Type typeFromHandle = typeof(T);
			return (T)((object)this.kernel.Resolve(typeFromHandle));
		}

		// Token: 0x06000177 RID: 375 RVA: 0x000055F1 File Offset: 0x000045F1
		public virtual void Dispose()
		{
			this.Parent = null;
			this.childContainers.Clear();
			this.kernel.Dispose();
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00005610 File Offset: 0x00004610
		public IComponentsInstaller Installer
		{
			get
			{
				return this.installer;
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00005618 File Offset: 0x00004618
		protected virtual void RunInstaller()
		{
			if (this.installer != null)
			{
				this.installer.SetUp(this, this.kernel.ConfigurationStore);
			}
		}

		// Token: 0x0400003C RID: 60
		private readonly string name;

		// Token: 0x0400003D RID: 61
		private readonly IDictionary childContainers;

		// Token: 0x0400003E RID: 62
		private IKernel kernel;

		// Token: 0x0400003F RID: 63
		private IWindsorContainer parent;

		// Token: 0x04000040 RID: 64
		private IComponentsInstaller installer;
	}
}
