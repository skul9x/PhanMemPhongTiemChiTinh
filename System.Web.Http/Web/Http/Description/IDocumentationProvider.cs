using System;
using System.Web.Http.Controllers;

namespace System.Web.Http.Description
{
	/// <summary> Defines the provider responsible for documenting the service. </summary>
	// Token: 0x0200002E RID: 46
	public interface IDocumentationProvider
	{
		/// <summary> Gets the documentation based on <see cref="T:System.Web.Http.Controllers.HttpActionDescriptor" />. </summary>
		/// <returns>The documentation for the controller.</returns>
		/// <param name="actionDescriptor">The action descriptor.</param>
		// Token: 0x060000F6 RID: 246
		string GetDocumentation(HttpActionDescriptor actionDescriptor);

		/// <summary> Gets the documentation based on <see cref="T:System.Web.Http.Controllers.HttpParameterDescriptor" />. </summary>
		/// <returns>The documentation for the controller.</returns>
		/// <param name="parameterDescriptor">The parameter descriptor.</param>
		// Token: 0x060000F7 RID: 247
		string GetDocumentation(HttpParameterDescriptor parameterDescriptor);
	}
}
