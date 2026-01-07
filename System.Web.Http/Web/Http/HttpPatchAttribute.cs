using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	/// <summary>Represents a HTTP patch attribute.</summary>
	// Token: 0x02000027 RID: 39
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class HttpPatchAttribute : Attribute, IActionHttpMethodProvider
	{
		/// <summary>Gets a collection of HTTP methods.</summary>
		/// <returns>A collection of HTTP methods.</returns>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000BC RID: 188 RVA: 0x00004D27 File Offset: 0x00002F27
		public Collection<HttpMethod> HttpMethods
		{
			get
			{
				return HttpPatchAttribute._supportedMethods;
			}
		}

		// Token: 0x04000027 RID: 39
		private static readonly Collection<HttpMethod> _supportedMethods = new Collection<HttpMethod>(new HttpMethod[]
		{
			new HttpMethod("PATCH")
		});
	}
}
