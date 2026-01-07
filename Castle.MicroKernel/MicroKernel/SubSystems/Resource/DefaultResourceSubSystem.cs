using System;
using System.Collections;
using Castle.Core.Resource;

namespace Castle.MicroKernel.SubSystems.Resource
{
	// Token: 0x02000087 RID: 135
	public class DefaultResourceSubSystem : AbstractSubSystem, IResourceSubSystem, ISubSystem
	{
		// Token: 0x060002C3 RID: 707 RVA: 0x0000A3FE File Offset: 0x000093FE
		public DefaultResourceSubSystem()
		{
			this.InitDefaultResourceFactories();
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000A417 File Offset: 0x00009417
		protected virtual void InitDefaultResourceFactories()
		{
			this.RegisterResourceFactory(new AssemblyResourceFactory());
			this.RegisterResourceFactory(new FileResourceFactory());
			this.RegisterResourceFactory(new UncResourceFactory());
			this.RegisterResourceFactory(new ConfigResourceFactory());
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000A445 File Offset: 0x00009445
		public void RegisterResourceFactory(IResourceFactory resourceFactory)
		{
			if (resourceFactory == null)
			{
				throw new ArgumentNullException("resourceFactory");
			}
			this.resourceFactories.Add(resourceFactory);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000A462 File Offset: 0x00009462
		public IResource CreateResource(string resource)
		{
			if (resource == null)
			{
				throw new ArgumentNullException("resource");
			}
			return this.CreateResource(new CustomUri(resource));
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000A47E File Offset: 0x0000947E
		public IResource CreateResource(string resource, string basePath)
		{
			if (resource == null)
			{
				throw new ArgumentNullException("resource");
			}
			return this.CreateResource(new CustomUri(resource), basePath);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000A49C File Offset: 0x0000949C
		public IResource CreateResource(CustomUri uri)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			foreach (object obj in this.resourceFactories)
			{
				IResourceFactory resourceFactory = (IResourceFactory)obj;
				if (resourceFactory.Accept(uri))
				{
					return resourceFactory.Create(uri);
				}
			}
			throw new KernelException("No Resource factory was able to deal with Uri " + uri.ToString());
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000A528 File Offset: 0x00009528
		public IResource CreateResource(CustomUri uri, string basePath)
		{
			if (uri == null)
			{
				throw new ArgumentNullException("uri");
			}
			if (basePath == null)
			{
				throw new ArgumentNullException("basePath");
			}
			foreach (object obj in this.resourceFactories)
			{
				IResourceFactory resourceFactory = (IResourceFactory)obj;
				if (resourceFactory.Accept(uri))
				{
					return resourceFactory.Create(uri, basePath);
				}
			}
			throw new KernelException("No Resource factory was able to deal with Uri " + uri.ToString());
		}

		// Token: 0x0400009A RID: 154
		private readonly IList resourceFactories = new ArrayList();
	}
}
