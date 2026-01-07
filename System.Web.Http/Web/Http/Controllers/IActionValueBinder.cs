using System;

namespace System.Web.Http.Controllers
{
	/// <summary>No content here will be updated; please do not add material here.</summary>
	// Token: 0x0200005A RID: 90
	public interface IActionValueBinder
	{
		/// <summary>Gets the <see cref="T:System.Web.Http.Controllers.HttpActionBinding" /></summary>
		/// <returns>A <see cref="T:System.Web.Http.Controllers.HttpActionBinding" /> object.</returns>
		/// <param name="actionDescriptor">The action descriptor.</param>
		// Token: 0x06000217 RID: 535
		HttpActionBinding GetBinding(HttpActionDescriptor actionDescriptor);
	}
}
