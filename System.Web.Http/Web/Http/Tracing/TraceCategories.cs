using System;

namespace System.Web.Http.Tracing
{
	/// <summary>Specifies an enumeration of tracing categories.</summary>
	// Token: 0x020000CA RID: 202
	public static class TraceCategories
	{
		/// <summary>An action category.</summary>
		// Token: 0x04000162 RID: 354
		public static readonly string ActionCategory = "System.Web.Http.Action";

		/// <summary>The controllers category.</summary>
		// Token: 0x04000163 RID: 355
		public static readonly string ControllersCategory = "System.Web.Http.Controllers";

		/// <summary>The filters category.</summary>
		// Token: 0x04000164 RID: 356
		public static readonly string FiltersCategory = "System.Web.Http.Filters";

		/// <summary>The formatting category.</summary>
		// Token: 0x04000165 RID: 357
		public static readonly string FormattingCategory = "System.Net.Http.Formatting";

		/// <summary>The message handlers category.</summary>
		// Token: 0x04000166 RID: 358
		public static readonly string MessageHandlersCategory = "System.Web.Http.MessageHandlers";

		/// <summary>The model binding category.</summary>
		// Token: 0x04000167 RID: 359
		public static readonly string ModelBindingCategory = "System.Web.Http.ModelBinding";

		/// <summary>The request category.</summary>
		// Token: 0x04000168 RID: 360
		public static readonly string RequestCategory = "System.Web.Http.Request";

		/// <summary>The routing category.</summary>
		// Token: 0x04000169 RID: 361
		public static readonly string RoutingCategory = "System.Web.Http.Routing";
	}
}
