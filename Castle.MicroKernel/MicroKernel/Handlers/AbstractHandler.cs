using System;
using System.Collections;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Text;
using Castle.Core;
using Castle.MicroKernel.Lifestyle;

namespace Castle.MicroKernel.Handlers
{
	// Token: 0x02000030 RID: 48
	[DebuggerDisplay("Model: {ComponentModel.Service} / {ComponentModel.Implementation} ")]
	[Serializable]
	public abstract class AbstractHandler : MarshalByRefObject, IHandler, ISubDependencyResolver, IExposeDependencyInfo, IDisposable
	{
		// Token: 0x060000D2 RID: 210 RVA: 0x00004AA8 File Offset: 0x00003AA8
		public AbstractHandler(ComponentModel model)
		{
			this.model = model;
			this.state = HandlerState.Valid;
			this.customParameters = new HybridDictionary(true);
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00004ACC File Offset: 0x00003ACC
		public virtual void Init(IKernel kernel)
		{
			this.kernel = kernel;
			this.kernel.AddedAsChildKernel += this.OnAddedAsChildKernel;
			IComponentActivator activator = kernel.CreateComponentActivator(this.ComponentModel);
			this.lifestyleManager = this.CreateLifestyleManager(activator);
			this.EnsureDependenciesCanBeSatisfied();
		}

		// Token: 0x060000D4 RID: 212
		public abstract object Resolve(CreationContext context);

		// Token: 0x060000D5 RID: 213
		public abstract void Release(object instance);

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00004B17 File Offset: 0x00003B17
		public HandlerState CurrentState
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00004B1F File Offset: 0x00003B1F
		public ComponentModel ComponentModel
		{
			get
			{
				return this.model;
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00004B27 File Offset: 0x00003B27
		public void AddCustomDependencyValue(string key, object value)
		{
			if (this.customParameters == null)
			{
				this.customParameters = new HybridDictionary(true);
			}
			this.customParameters[key] = value;
			this.RaiseHandlerStateChanged();
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00004B50 File Offset: 0x00003B50
		public bool HasCustomParameter(string key)
		{
			return key != null && this.customParameters != null && this.customParameters.Contains(key);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00004B6D File Offset: 0x00003B6D
		public void RemoveCustomDependencyValue(string key)
		{
			if (this.customParameters != null)
			{
				this.customParameters.Remove(key);
				this.RaiseHandlerStateChanged();
			}
		}

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x060000DB RID: 219 RVA: 0x00004B89 File Offset: 0x00003B89
		// (remove) Token: 0x060000DC RID: 220 RVA: 0x00004BA2 File Offset: 0x00003BA2
		public event HandlerStateDelegate OnHandlerStateChanged;

		// Token: 0x060000DD RID: 221 RVA: 0x00004BBB File Offset: 0x00003BBB
		public virtual object Resolve(CreationContext context, ISubDependencyResolver parentResolver, ComponentModel model, DependencyModel dependency)
		{
			return this.customParameters[dependency.DependencyKey];
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00004BCF File Offset: 0x00003BCF
		public virtual bool CanResolve(CreationContext context, ISubDependencyResolver parentResolver, ComponentModel model, DependencyModel dependency)
		{
			return dependency.DependencyKey != null && this.HasCustomParameter(dependency.DependencyKey);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00004BE9 File Offset: 0x00003BE9
		public virtual void Dispose()
		{
			this.lifestyleManager.Dispose();
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00004BF8 File Offset: 0x00003BF8
		public string ObtainDependencyDetails(IList dependenciesChecked)
		{
			if (this.CurrentState == HandlerState.Valid)
			{
				return string.Empty;
			}
			if (dependenciesChecked.Contains(this))
			{
				return string.Empty;
			}
			dependenciesChecked.Add(this);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("\r\n{0} is waiting for the following dependencies: \r\n", this.ComponentModel.Name);
			if (this.DependenciesByService.Count != 0)
			{
				stringBuilder.Append("\r\nServices: \r\n");
				foreach (object obj in this.DependenciesByService.Keys)
				{
					Type type = (Type)obj;
					IHandler handler = this.Kernel.GetHandler(type);
					if (handler == null)
					{
						stringBuilder.AppendFormat("- {0} which was not registered. \r\n", type.FullName);
					}
					else if (handler == this)
					{
						stringBuilder.AppendFormat("- {0}. \r\n  A dependency cannot be satisfied by itself, did you forget to add a parameter name to differentiate between the two dependencies? \r\n", type.FullName);
					}
					else
					{
						stringBuilder.AppendFormat("- {0} which was registered but is also waiting for dependencies. \r\n", type.FullName);
						IExposeDependencyInfo exposeDependencyInfo = handler as IExposeDependencyInfo;
						if (exposeDependencyInfo != null)
						{
							stringBuilder.Append(exposeDependencyInfo.ObtainDependencyDetails(dependenciesChecked));
						}
					}
				}
			}
			if (this.DependenciesByKey.Count != 0)
			{
				stringBuilder.Append("\r\nKeys (components with specific keys)\r\n");
				foreach (object obj2 in this.DependenciesByKey)
				{
					string text = ((DictionaryEntry)obj2).Key.ToString();
					IHandler handler2 = this.Kernel.GetHandler(text);
					if (handler2 == null)
					{
						stringBuilder.AppendFormat("- {0} which was not registered. \r\n", text);
					}
					else
					{
						stringBuilder.AppendFormat("- {0} which was registered but is also waiting for dependencies. \r\n", text);
						IExposeDependencyInfo exposeDependencyInfo2 = handler2 as IExposeDependencyInfo;
						if (exposeDependencyInfo2 != null)
						{
							stringBuilder.Append(exposeDependencyInfo2.ObtainDependencyDetails(dependenciesChecked));
						}
					}
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00004DE0 File Offset: 0x00003DE0
		protected virtual ILifestyleManager CreateLifestyleManager(IComponentActivator activator)
		{
			ILifestyleManager lifestyleManager = null;
			LifestyleType lifestyleType = this.ComponentModel.LifestyleType;
			if (lifestyleType == LifestyleType.Undefined || lifestyleType == LifestyleType.Singleton)
			{
				lifestyleManager = new SingletonLifestyleManager();
			}
			else if (lifestyleType == LifestyleType.Thread)
			{
				lifestyleManager = new PerThreadLifestyleManager();
			}
			else if (lifestyleType == LifestyleType.Transient)
			{
				lifestyleManager = new TransientLifestyleManager();
			}
			else if (lifestyleType == LifestyleType.PerWebRequest)
			{
				lifestyleManager = new PerWebRequestLifestyleManager();
			}
			else if (lifestyleType == LifestyleType.Custom)
			{
				lifestyleManager = (ILifestyleManager)Activator.CreateInstance(this.ComponentModel.CustomLifestyle);
			}
			else if (lifestyleType == LifestyleType.Pooled)
			{
				int initialSize = ExtendedPropertiesConstants.Pool_Default_InitialPoolSize;
				int maxSize = ExtendedPropertiesConstants.Pool_Default_MaxPoolSize;
				if (this.ComponentModel.ExtendedProperties.Contains(ExtendedPropertiesConstants.Pool_InitialPoolSize))
				{
					initialSize = (int)this.ComponentModel.ExtendedProperties[ExtendedPropertiesConstants.Pool_InitialPoolSize];
				}
				if (this.ComponentModel.ExtendedProperties.Contains(ExtendedPropertiesConstants.Pool_MaxPoolSize))
				{
					maxSize = (int)this.ComponentModel.ExtendedProperties[ExtendedPropertiesConstants.Pool_MaxPoolSize];
				}
				lifestyleManager = new PoolableLifestyleManager(initialSize, maxSize);
			}
			lifestyleManager.Init(activator, this.Kernel, this.model);
			return lifestyleManager;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00004EE8 File Offset: 0x00003EE8
		protected virtual void EnsureDependenciesCanBeSatisfied()
		{
			if (this.ComponentModel.Constructors.Count == 0)
			{
				return;
			}
			foreach (object obj in this.ComponentModel.Properties)
			{
				PropertySet propertySet = (PropertySet)obj;
				DependencyModel dependency = propertySet.Dependency;
				if (!dependency.IsOptional && (dependency.DependencyType == DependencyType.Service || dependency.DependencyType == DependencyType.ServiceOverride))
				{
					this.AddDependency(dependency);
				}
			}
			foreach (object obj2 in this.ComponentModel.Dependencies)
			{
				DependencyModel dependencyModel = (DependencyModel)obj2;
				if (!dependencyModel.IsOptional && (dependencyModel.DependencyType == DependencyType.Service || dependencyModel.DependencyType == DependencyType.ServiceOverride))
				{
					this.AddDependency(dependencyModel);
				}
			}
			ConstructorCandidate fewerArgumentsCandidate = this.ComponentModel.Constructors.FewerArgumentsCandidate;
			foreach (DependencyModel dependencyModel2 in fewerArgumentsCandidate.Dependencies)
			{
				if (dependencyModel2.DependencyType == DependencyType.Service || dependencyModel2.DependencyType == DependencyType.ServiceOverride)
				{
					this.AddDependency(dependencyModel2);
				}
			}
			if (this.state == HandlerState.Valid)
			{
				this.DisconnectEvents();
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000504C File Offset: 0x0000404C
		protected void AddDependency(DependencyModel dependency)
		{
			if (this.Kernel.Resolver.CanResolve(null, this, this.model, dependency))
			{
				if (dependency.DependencyType == DependencyType.Service && dependency.TargetType != null)
				{
					IHandler handler = this.Kernel.GetHandler(dependency.TargetType);
					if (handler != null)
					{
						this.AddGraphDependency(handler.ComponentModel);
						return;
					}
				}
				else
				{
					IHandler handler2 = this.Kernel.GetHandler(dependency.DependencyKey);
					if (handler2 != null)
					{
						this.AddGraphDependency(handler2.ComponentModel);
					}
				}
				return;
			}
			if (dependency.DependencyType == DependencyType.Service && dependency.TargetType != null)
			{
				if (this.DependenciesByService.Contains(dependency.TargetType))
				{
					return;
				}
				this.DependenciesByService.Add(dependency.TargetType, dependency);
			}
			else
			{
				this.DependenciesByKey.Add(dependency.DependencyKey, dependency);
			}
			if (this.state != HandlerState.WaitingDependency)
			{
				this.SetNewState(HandlerState.WaitingDependency);
				this.Kernel.HandlerRegistered += this.DependencySatisfied;
				this.OnHandlerStateChanged = (HandlerStateDelegate)Delegate.Combine(this.OnHandlerStateChanged, new HandlerStateDelegate(this.HandlerStateChanged));
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000515C File Offset: 0x0000415C
		protected void DependencySatisfied(IHandler handler, ref bool stateChanged)
		{
			if (this.customParameters != null && this.customParameters.Count != 0)
			{
				DependencyModel[] array = this.Union(this.DependenciesByService.Values, this.DependenciesByKey.Values);
				foreach (DependencyModel dependencyModel in array)
				{
					if (this.HasCustomParameter(dependencyModel.DependencyKey))
					{
						if (dependencyModel.DependencyType == DependencyType.Service)
						{
							this.DependenciesByService.Remove(dependencyModel.TargetType);
						}
						else
						{
							this.DependenciesByKey.Remove(dependencyModel.DependencyKey);
						}
					}
				}
			}
			Type[] array3 = new Type[this.DependenciesByService.Count];
			this.DependenciesByService.Keys.CopyTo(array3, 0);
			foreach (Type type in array3)
			{
				if (this.HasValidComponent(type))
				{
					this.DependenciesByService.Remove(type);
					this.AddGraphDependency(this.kernel.GetHandler(type).ComponentModel);
				}
			}
			string[] array5 = new string[this.DependenciesByKey.Keys.Count];
			this.DependenciesByKey.Keys.CopyTo(array5, 0);
			foreach (string key in array5)
			{
				if (this.HasValidComponent(key) || this.HasCustomParameter(key))
				{
					this.DependenciesByKey.Remove(key);
					this.AddGraphDependency(this.kernel.GetHandler(key).ComponentModel);
				}
			}
			if (this.DependenciesByService.Count == 0 && this.DependenciesByKey.Count == 0)
			{
				this.SetNewState(HandlerState.Valid);
				stateChanged = true;
				this.DisconnectEvents();
				this.dependenciesByKey = null;
				this.dependenciesByService = null;
			}
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00005318 File Offset: 0x00004318
		protected void OnAddedAsChildKernel(object sender, EventArgs e)
		{
			if (this.DependenciesByKey.Count == 0 && this.DependenciesByService.Count == 0)
			{
				return;
			}
			bool flag = false;
			Type[] array = new Type[this.DependenciesByService.Count];
			this.DependenciesByService.Keys.CopyTo(array, 0);
			foreach (Type service in array)
			{
				if (this.Kernel.Parent.HasComponent(service))
				{
					IHandler handler = this.Kernel.Parent.GetHandler(service);
					this.DependencySatisfied(handler, ref flag);
				}
			}
			string[] array3 = new string[this.DependenciesByKey.Count];
			this.DependenciesByKey.Keys.CopyTo(array, 0);
			foreach (string key in array3)
			{
				if (this.Kernel.Parent.HasComponent(key))
				{
					IHandler handler2 = this.Kernel.Parent.GetHandler(key);
					this.DependencySatisfied(handler2, ref flag);
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00005423 File Offset: 0x00004423
		protected IKernel Kernel
		{
			get
			{
				return this.kernel;
			}
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000542B File Offset: 0x0000442B
		protected void SetNewState(HandlerState newState)
		{
			this.state = newState;
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00005434 File Offset: 0x00004434
		protected IDictionary DependenciesByService
		{
			get
			{
				if (this.dependenciesByService == null)
				{
					this.dependenciesByService = new HybridDictionary();
				}
				return this.dependenciesByService;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x0000544F File Offset: 0x0000444F
		protected IDictionary DependenciesByKey
		{
			get
			{
				if (this.dependenciesByKey == null)
				{
					this.dependenciesByKey = new HybridDictionary();
				}
				return this.dependenciesByKey;
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000546C File Offset: 0x0000446C
		private bool HasValidComponent(Type service)
		{
			foreach (IHandler handler in this.kernel.GetHandlers(service))
			{
				if (this.IsValidHandlerState(handler))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060000EB RID: 235 RVA: 0x000054A8 File Offset: 0x000044A8
		private bool HasValidComponent(string key)
		{
			return this.IsValidHandlerState(this.kernel.GetHandler(key));
		}

		// Token: 0x060000EC RID: 236 RVA: 0x000054BC File Offset: 0x000044BC
		private bool IsValidHandlerState(IHandler handler)
		{
			return handler != null && handler.CurrentState == HandlerState.Valid;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000054CC File Offset: 0x000044CC
		private void AddGraphDependency(ComponentModel model)
		{
			this.ComponentModel.AddDependent(model);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000054DC File Offset: 0x000044DC
		private DependencyModel[] Union(ICollection firstset, ICollection secondset)
		{
			DependencyModel[] array = new DependencyModel[firstset.Count + secondset.Count];
			firstset.CopyTo(array, 0);
			secondset.CopyTo(array, firstset.Count);
			return array;
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00005512 File Offset: 0x00004512
		private void HandlerStateChanged(object source, EventArgs args)
		{
			this.Kernel.RaiseHandlerRegistered(this);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00005520 File Offset: 0x00004520
		private void RaiseHandlerStateChanged()
		{
			if (this.OnHandlerStateChanged != null)
			{
				this.OnHandlerStateChanged(this, EventArgs.Empty);
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000553C File Offset: 0x0000453C
		private void DisconnectEvents()
		{
			this.Kernel.HandlerRegistered -= this.DependencySatisfied;
			this.Kernel.AddedAsChildKernel -= this.OnAddedAsChildKernel;
			this.OnHandlerStateChanged = (HandlerStateDelegate)Delegate.Remove(this.OnHandlerStateChanged, new HandlerStateDelegate(this.HandlerStateChanged));
		}

		// Token: 0x0400003A RID: 58
		private readonly ComponentModel model;

		// Token: 0x0400003B RID: 59
		private IKernel kernel;

		// Token: 0x0400003C RID: 60
		private HandlerState state;

		// Token: 0x0400003D RID: 61
		private IDictionary dependenciesByService;

		// Token: 0x0400003E RID: 62
		private IDictionary dependenciesByKey;

		// Token: 0x0400003F RID: 63
		private IDictionary customParameters;

		// Token: 0x04000040 RID: 64
		protected ILifestyleManager lifestyleManager;
	}
}
