using System;
using System.Collections.ObjectModel;

namespace System.Web.Http.Description
{
	/// <summary> Defines the interface for getting a collection of <see cref="T:System.Web.Http.Description.ApiDescription" />. </summary>
	// Token: 0x02000029 RID: 41
	public interface IApiExplorer
	{
		/// <summary> Gets the API descriptions. </summary>
		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000D1 RID: 209
		Collection<ApiDescription> ApiDescriptions { get; }
	}
}
