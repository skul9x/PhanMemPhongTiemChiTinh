using System;
using System.Net;
using System.Net.Http;

namespace System.Web.Http.Controllers
{
	/// <summary>Represents a converter for creating a response from actions that do not return a value.</summary>
	// Token: 0x0200001E RID: 30
	public class VoidResultConverter : IActionResultConverter
	{
		/// <summary>Converts the created response from actions that do not return a value.</summary>
		/// <returns>The converted response.</returns>
		/// <param name="controllerContext">The context of the controller.</param>
		/// <param name="actionResult">The result of the action.</param>
		// Token: 0x060000A8 RID: 168 RVA: 0x00004A41 File Offset: 0x00002C41
		public HttpResponseMessage Convert(HttpControllerContext controllerContext, object actionResult)
		{
			if (controllerContext == null)
			{
				throw Error.ArgumentNull("controllerContext");
			}
			return controllerContext.Request.CreateResponse(HttpStatusCode.NoContent);
		}
	}
}
