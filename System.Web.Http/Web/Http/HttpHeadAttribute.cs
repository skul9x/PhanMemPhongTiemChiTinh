using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	/// <summary>Represents an HTTP head attribute.</summary>
	// Token: 0x02000026 RID: 38
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class HttpHeadAttribute : Attribute, IActionHttpMethodProvider
	{
		/// <summary>Gets the collection of HTTP methods.</summary>
		/// <returns>A collection of HTTP methods.</returns>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00004CEF File Offset: 0x00002EEF
		public Collection<HttpMethod> HttpMethods
		{
			get
			{
				return HttpHeadAttribute._supportedMethods;
			}
		}

		// Token: 0x04000026 RID: 38
		private static readonly Collection<HttpMethod> _supportedMethods = new Collection<HttpMethod>(new HttpMethod[]
		{
			HttpMethod.Head
		});
	}
}
