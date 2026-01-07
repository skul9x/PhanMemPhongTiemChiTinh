using System;
using NLog.Config;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// Represents a parameter to a NLogViewer target.
	/// </summary>
	// Token: 0x02000118 RID: 280
	[NLogConfigurationItem]
	public class NLogViewerParameterInfo
	{
		/// <summary>
		/// Gets or sets viewer parameter name.
		/// </summary>
		/// <docgen category="Parameter Options" order="10" />
		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x00019339 File Offset: 0x00017539
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x00019341 File Offset: 0x00017541
		[RequiredParameter]
		public string Name { get; set; }

		/// <summary>
		/// Gets or sets the layout that should be use to calcuate the value for the parameter.
		/// </summary>
		/// <docgen category="Parameter Options" order="10" />
		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0001934A File Offset: 0x0001754A
		// (set) Token: 0x06000929 RID: 2345 RVA: 0x00019352 File Offset: 0x00017552
		[RequiredParameter]
		public Layout Layout { get; set; }
	}
}
