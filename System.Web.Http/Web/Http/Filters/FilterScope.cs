using System;

namespace System.Web.Http.Filters
{
	/// <summary>Defines values that specify the order in which filters run within the same filter type and filter order.</summary>
	// Token: 0x02000065 RID: 101
	public enum FilterScope
	{
		/// <summary>Specifies an action before Controller.</summary>
		// Token: 0x040000A0 RID: 160
		Global,
		/// <summary>Specifies an order before Action and after Global.</summary>
		// Token: 0x040000A1 RID: 161
		Controller = 10,
		/// <summary>Specifies an order after Controller. </summary>
		// Token: 0x040000A2 RID: 162
		Action = 20
	}
}
