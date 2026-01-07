using System;
using System.Web.UI;

namespace SubSonic
{
	/// <summary>
	/// Summary for the WebUIHelper class
	/// </summary>
	// Token: 0x0200006A RID: 106
	public class WebUIHelper
	{
		/// <summary>
		/// Emits the client scripts.
		/// </summary>
		/// <param name="renderedPage">The rendered page.</param>
		// Token: 0x0600058F RID: 1423 RVA: 0x0001AF50 File Offset: 0x00019150
		public static void EmitClientScripts(Page renderedPage)
		{
			renderedPage.ClientScript.RegisterClientScriptInclude("SubSonicClientScripts", renderedPage.ClientScript.GetWebResourceUrl(typeof(WebUIHelper), "SubSonic.Controls.Resources.ClientScripts.js"));
		}
	}
}
