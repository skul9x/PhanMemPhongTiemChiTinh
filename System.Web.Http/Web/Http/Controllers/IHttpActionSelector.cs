using System;
using System.Linq;

namespace System.Web.Http.Controllers
{
	/// <summary>Contains the logic for selecting an action method.</summary>
	// Token: 0x0200005C RID: 92
	public interface IHttpActionSelector
	{
		/// <summary>Selects the action for the controller.</summary>
		/// <returns>The action for the controller.</returns>
		/// <param name="controllerContext">The context of the controller.</param>
		// Token: 0x06000220 RID: 544
		HttpActionDescriptor SelectAction(HttpControllerContext controllerContext);

		/// <summary>Returns a map, keyed by action string, of all <see cref="T:System.Web.Http.Controllers.HttpActionDescriptor" /> that the selector can select.  This is primarily called by <see cref="T:System.Web.Http.Description.IApiExplorer" /> to discover all the possible actions in the controller.</summary>
		/// <returns>A map of <see cref="T:System.Web.Http.Controllers.HttpActionDescriptor" /> that the selector can select, or null if the selector does not have a well-defined mapping of <see cref="T:System.Web.Http.Controllers.HttpActionDescriptor" />.</returns>
		/// <param name="controllerDescriptor">The controller descriptor.</param>
		// Token: 0x06000221 RID: 545
		ILookup<string, HttpActionDescriptor> GetActionMapping(HttpControllerDescriptor controllerDescriptor);
	}
}
