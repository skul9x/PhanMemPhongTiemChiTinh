using System;

namespace System.Web.Http.Tracing
{
	/// <summary>Represents a performance tracing class to log method entry/exit and duration.</summary>
	// Token: 0x020000C6 RID: 198
	public interface ITraceManager
	{
		/// <summary>Initializes the <see cref="T:System.Web.Http.Tracing.ITraceManager" /> class with a specified configuration.</summary>
		/// <param name="configuration">The configuration.</param>
		// Token: 0x060004F8 RID: 1272
		void Initialize(HttpConfiguration configuration);
	}
}
