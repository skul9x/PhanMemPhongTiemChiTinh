using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	/// <summary>Represents an attribute that specifies which HTTP methods an action method will respond to.</summary>
	// Token: 0x02000014 RID: 20
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	[CLSCompliant(false)]
	public sealed class AcceptVerbsAttribute : Attribute, IActionHttpMethodProvider
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.AcceptVerbsAttribute" /> class by using a list of HTTP methods that the action method will respond to.</summary>
		/// <param name="methods">The HTTP methods that the action method will respond to.</param>
		// Token: 0x0600007C RID: 124 RVA: 0x00004528 File Offset: 0x00002728
		public AcceptVerbsAttribute(params string[] methods)
		{
			Collection<HttpMethod> httpMethods;
			if (methods == null)
			{
				httpMethods = new Collection<HttpMethod>(new HttpMethod[0]);
			}
			else
			{
				httpMethods = new Collection<HttpMethod>((from method in methods
				select HttpMethodHelper.GetHttpMethod(method)).ToArray<HttpMethod>());
			}
			this._httpMethods = httpMethods;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000457E File Offset: 0x0000277E
		internal AcceptVerbsAttribute(params HttpMethod[] methods)
		{
			this._httpMethods = new Collection<HttpMethod>(methods);
		}

		/// <summary>Gets or sets the list of HTTP methods that the action method will respond to.</summary>
		/// <returns>Gets or sets the list of HTTP methods that the action method will respond to.</returns>
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00004592 File Offset: 0x00002792
		public Collection<HttpMethod> HttpMethods
		{
			get
			{
				return this._httpMethods;
			}
		}

		// Token: 0x04000015 RID: 21
		private readonly Collection<HttpMethod> _httpMethods;
	}
}
