using System;
using System.Configuration;
using System.Web;

namespace Castle.MicroKernel.Lifestyle
{
	// Token: 0x02000044 RID: 68
	[Serializable]
	public class PerWebRequestLifestyleManager : AbstractLifestyleManager
	{
		// Token: 0x0600013C RID: 316 RVA: 0x00005E08 File Offset: 0x00004E08
		public override object Resolve(CreationContext context)
		{
			HttpContext httpContext = HttpContext.Current;
			if (httpContext == null)
			{
				throw new InvalidOperationException("HttpContext.Current is null.  PerWebRequestLifestyle can only be used in ASP.Net");
			}
			if (httpContext.Items[this.PerRequestObjectID] == null)
			{
				if (!PerWebRequestLifestyleModule.Initialized)
				{
					string message = "Looks like you forgot to register the http module " + typeof(PerWebRequestLifestyleModule).FullName + "\r\nAdd '<add name=\"PerRequestLifestyle\" type=\"Castle.MicroKernel.Lifestyle.PerWebRequestLifestyleModule, Castle.MicroKernel\" />' to the <httpModules> section on your web.config";
					throw new ConfigurationErrorsException(message);
				}
				object obj = base.Resolve(context);
				httpContext.Items[this.PerRequestObjectID] = obj;
				PerWebRequestLifestyleModule.RegisterForEviction(this, obj);
			}
			return httpContext.Items[this.PerRequestObjectID];
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00005E9B File Offset: 0x00004E9B
		public override void Release(object instance)
		{
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00005E9D File Offset: 0x00004E9D
		internal void Evict(object instance)
		{
			base.Release(instance);
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00005EA6 File Offset: 0x00004EA6
		public override void Dispose()
		{
		}

		// Token: 0x04000058 RID: 88
		private string PerRequestObjectID = "PerRequestLifestyleManager_" + Guid.NewGuid().ToString();
	}
}
