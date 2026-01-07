using System;
using System.Web;
using System.Web.UI;
using Castle.Core;

namespace Castle.MicroKernel.ComponentActivator
{
	// Token: 0x02000009 RID: 9
	[Serializable]
	public class WebUserControlComponentActivator : DefaultComponentActivator
	{
		// Token: 0x06000026 RID: 38 RVA: 0x000027F6 File Offset: 0x000017F6
		public WebUserControlComponentActivator(ComponentModel model, IKernel kernel, ComponentInstanceDelegate onCreation, ComponentInstanceDelegate onDestruction) : base(model, kernel, onCreation, onDestruction)
		{
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002804 File Offset: 0x00001804
		protected override object CreateInstance(CreationContext context, object[] arguments, Type[] signature)
		{
			object obj = null;
			Type implementation = base.Model.Implementation;
			bool hasInterceptors = base.Model.Interceptors.HasInterceptors;
			bool flag = true;
			if (hasInterceptors)
			{
				flag = base.Kernel.ProxyFactory.RequiresTargetInstance(base.Kernel, base.Model);
			}
			if (flag)
			{
				try
				{
					HttpContext httpContext = HttpContext.Current;
					if (httpContext == null)
					{
						throw new InvalidOperationException("System.Web.HttpContext.Current is null.  WebUserControlComponentActivator can only be used in an ASP.Net environment.");
					}
					Page page = httpContext.Handler as Page;
					if (page == null)
					{
						throw new InvalidOperationException("System.Web.HttpContext.Current.Handler is not of type System.Web.UI.Page");
					}
					string text = base.Model.Configuration.Attributes["VirtualPath"];
					if (!string.IsNullOrEmpty(text))
					{
						obj = page.LoadControl(text);
					}
					else
					{
						obj = page.LoadControl(implementation, arguments);
					}
				}
				catch (Exception innerException)
				{
					throw new ComponentActivatorException("WebUserControlComponentActivator: could not instantiate " + base.Model.Implementation.FullName, innerException);
				}
			}
			if (hasInterceptors)
			{
				try
				{
					obj = base.Kernel.ProxyFactory.Create(base.Kernel, obj, base.Model, arguments);
				}
				catch (Exception innerException2)
				{
					throw new ComponentActivatorException("ComponentActivator: could not proxy " + base.Model.Implementation.FullName, innerException2);
				}
			}
			return obj;
		}
	}
}
