using System;
using System.Collections;
using Castle.Core;

namespace Castle.MicroKernel
{
	// Token: 0x0200000B RID: 11
	[Serializable]
	public sealed class CreationContext : MarshalByRefObject, ISubDependencyResolver
	{
		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002954 File Offset: 0x00001954
		public static CreationContext Empty
		{
			get
			{
				return new CreationContext(new DependencyModel[0]);
			}
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002961 File Offset: 0x00001961
		public CreationContext(IHandler handler, IDictionary additionalArguments)
		{
			this.handler = handler;
			this.additionalArguments = additionalArguments;
			this.dependencies = new DependencyModelCollection();
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000298D File Offset: 0x0000198D
		public CreationContext(DependencyModel[] dependencies)
		{
			this.handler = null;
			this.dependencies = new DependencyModelCollection(dependencies);
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000029B3 File Offset: 0x000019B3
		public CreationContext(IHandler handler, DependencyModelCollection dependencies, IList handlersChain) : this(handler, null)
		{
			this.dependencies = new DependencyModelCollection(dependencies);
			this.handlersChain.AddRange(handlersChain);
		}

		// Token: 0x0600002E RID: 46 RVA: 0x000029D5 File Offset: 0x000019D5
		public CreationContext(IHandler handler, Type typeToExtractGenericArguments, IDictionary additionalArguments) : this(handler, additionalArguments)
		{
			this.genericArguments = CreationContext.ExtractGenericArguments(typeToExtractGenericArguments);
		}

		// Token: 0x0600002F RID: 47 RVA: 0x000029EB File Offset: 0x000019EB
		public CreationContext(IHandler handler, Type typeToExtractGenericArguments, CreationContext parentContext) : this(handler, parentContext.Dependencies, parentContext.handlersChain)
		{
			this.additionalArguments = parentContext.additionalArguments;
			this.genericArguments = CreationContext.ExtractGenericArguments(typeToExtractGenericArguments);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002A18 File Offset: 0x00001A18
		public object Resolve(CreationContext context, ISubDependencyResolver parentResolver, ComponentModel model, DependencyModel dependency)
		{
			if (this.additionalArguments != null)
			{
				return this.additionalArguments[dependency.DependencyKey];
			}
			return null;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002A36 File Offset: 0x00001A36
		public bool CanResolve(CreationContext context, ISubDependencyResolver parentResolver, ComponentModel model, DependencyModel dependency)
		{
			return dependency.DependencyKey != null && this.additionalArguments != null && this.additionalArguments.Contains(dependency.DependencyKey);
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002A5F File Offset: 0x00001A5F
		public bool HasAdditionalParameters
		{
			get
			{
				return this.additionalArguments != null && this.additionalArguments.Count != 0;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002A7C File Offset: 0x00001A7C
		public IHandler Handler
		{
			get
			{
				return this.handler;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002A84 File Offset: 0x00001A84
		public DependencyModelCollection Dependencies
		{
			get
			{
				return this.dependencies;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002A8C File Offset: 0x00001A8C
		public Type[] GenericArguments
		{
			get
			{
				return this.genericArguments;
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002A94 File Offset: 0x00001A94
		private static Type[] ExtractGenericArguments(Type typeToExtractGenericArguments)
		{
			return typeToExtractGenericArguments.GetGenericArguments();
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002A9C File Offset: 0x00001A9C
		public bool HandlerIsCurrentlyBeingResolved(IHandler handlerToTest)
		{
			return this.handlersChain.Contains(handlerToTest);
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002AAA File Offset: 0x00001AAA
		public IDisposable ResolvingHandler(IHandler handlerBeingResolved)
		{
			this.handlersChain.Add(handlerBeingResolved);
			return new CreationContext.RemoveHandlerFromCurrentlyResolving(this, handlerBeingResolved);
		}

		// Token: 0x04000008 RID: 8
		private readonly IHandler handler;

		// Token: 0x04000009 RID: 9
		private readonly ArrayList handlersChain = new ArrayList();

		// Token: 0x0400000A RID: 10
		private readonly IDictionary additionalArguments;

		// Token: 0x0400000B RID: 11
		private readonly DependencyModelCollection dependencies;

		// Token: 0x0400000C RID: 12
		private readonly Type[] genericArguments;

		// Token: 0x0200000C RID: 12
		private class RemoveHandlerFromCurrentlyResolving : IDisposable
		{
			// Token: 0x06000039 RID: 57 RVA: 0x00002AC0 File Offset: 0x00001AC0
			public RemoveHandlerFromCurrentlyResolving(CreationContext parent, IHandler handler)
			{
				this.parent = parent;
				this.handler = handler;
			}

			// Token: 0x0600003A RID: 58 RVA: 0x00002AD6 File Offset: 0x00001AD6
			public void Dispose()
			{
				this.parent.handlersChain.Remove(this.handler);
			}

			// Token: 0x0400000D RID: 13
			private readonly CreationContext parent;

			// Token: 0x0400000E RID: 14
			private readonly IHandler handler;
		}
	}
}
