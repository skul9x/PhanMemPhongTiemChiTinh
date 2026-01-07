using System;
using System.Collections;
using System.Web;

namespace Castle.MicroKernel.Lifestyle
{
	// Token: 0x02000045 RID: 69
	public class PerWebRequestLifestyleModule : IHttpModule
	{
		// Token: 0x06000141 RID: 321 RVA: 0x00005EDE File Offset: 0x00004EDE
		public void Init(HttpApplication context)
		{
			PerWebRequestLifestyleModule.initialized = true;
			context.EndRequest += this.Application_EndRequest;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x00005EF8 File Offset: 0x00004EF8
		public void Dispose()
		{
		}

		// Token: 0x06000143 RID: 323 RVA: 0x00005EFC File Offset: 0x00004EFC
		internal static void RegisterForEviction(PerWebRequestLifestyleManager manager, object instance)
		{
			HttpContext httpContext = HttpContext.Current;
			IDictionary dictionary = (IDictionary)httpContext.Items["PerRequestLifestyleManager_Evict"];
			if (dictionary == null)
			{
				dictionary = new Hashtable();
				httpContext.Items["PerRequestLifestyleManager_Evict"] = dictionary;
			}
			dictionary.Add(manager, instance);
		}

		// Token: 0x06000144 RID: 324 RVA: 0x00005F48 File Offset: 0x00004F48
		protected void Application_EndRequest(object sender, EventArgs e)
		{
			HttpApplication httpApplication = (HttpApplication)sender;
			IDictionary dictionary = (IDictionary)httpApplication.Context.Items["PerRequestLifestyleManager_Evict"];
			if (dictionary != null)
			{
				foreach (object obj in dictionary)
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					PerWebRequestLifestyleManager perWebRequestLifestyleManager = (PerWebRequestLifestyleManager)dictionaryEntry.Key;
					perWebRequestLifestyleManager.Evict(dictionaryEntry.Value);
				}
				httpApplication.Context.Items.Remove("PerRequestLifestyleManager_Evict");
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00005FF0 File Offset: 0x00004FF0
		internal static bool Initialized
		{
			get
			{
				return PerWebRequestLifestyleModule.initialized;
			}
		}

		// Token: 0x04000059 RID: 89
		private const string PerRequestEvict = "PerRequestLifestyleManager_Evict";

		// Token: 0x0400005A RID: 90
		private static bool initialized;
	}
}
