using System;
using System.Globalization;
using NLog.Config;
using NLog.Layouts;

namespace NLog.Targets
{
	/// <summary>
	/// A parameter to MethodCall.
	/// </summary>
	// Token: 0x02000114 RID: 276
	[NLogConfigurationItem]
	public class MethodCallParameter
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.MethodCallParameter" /> class.
		/// </summary>
		// Token: 0x0600090B RID: 2315 RVA: 0x000190E5 File Offset: 0x000172E5
		public MethodCallParameter()
		{
			this.Type = typeof(string);
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.MethodCallParameter" /> class.
		/// </summary>
		/// <param name="layout">The layout to use for parameter value.</param>
		// Token: 0x0600090C RID: 2316 RVA: 0x000190FD File Offset: 0x000172FD
		public MethodCallParameter(Layout layout)
		{
			this.Type = typeof(string);
			this.Layout = layout;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.MethodCallParameter" /> class.
		/// </summary>
		/// <param name="parameterName">Name of the parameter.</param>
		/// <param name="layout">The layout.</param>
		// Token: 0x0600090D RID: 2317 RVA: 0x0001911C File Offset: 0x0001731C
		public MethodCallParameter(string parameterName, Layout layout)
		{
			this.Type = typeof(string);
			this.Name = parameterName;
			this.Layout = layout;
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.MethodCallParameter" /> class.
		/// </summary>
		/// <param name="name">The name of the parameter.</param>
		/// <param name="layout">The layout.</param>
		/// <param name="type">The type of the parameter.</param>
		// Token: 0x0600090E RID: 2318 RVA: 0x00019142 File Offset: 0x00017342
		public MethodCallParameter(string name, Layout layout, Type type)
		{
			this.Type = type;
			this.Name = name;
			this.Layout = layout;
		}

		/// <summary>
		/// Gets or sets the name of the parameter.
		/// </summary>
		/// <docgen category="Parameter Options" order="10" />
		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x0001915F File Offset: 0x0001735F
		// (set) Token: 0x06000910 RID: 2320 RVA: 0x00019167 File Offset: 0x00017367
		public string Name { get; set; }

		/// <summary>
		/// Gets or sets the type of the parameter.
		/// </summary>
		/// <docgen category="Parameter Options" order="10" />
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x00019170 File Offset: 0x00017370
		// (set) Token: 0x06000912 RID: 2322 RVA: 0x00019178 File Offset: 0x00017378
		public Type Type { get; set; }

		/// <summary>
		/// Gets or sets the layout that should be use to calcuate the value for the parameter.
		/// </summary>
		/// <docgen category="Parameter Options" order="10" />
		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x00019181 File Offset: 0x00017381
		// (set) Token: 0x06000914 RID: 2324 RVA: 0x00019189 File Offset: 0x00017389
		[RequiredParameter]
		public Layout Layout { get; set; }

		// Token: 0x06000915 RID: 2325 RVA: 0x00019192 File Offset: 0x00017392
		internal object GetValue(LogEventInfo logEvent)
		{
			return Convert.ChangeType(this.Layout.Render(logEvent), this.Type, CultureInfo.InvariantCulture);
		}
	}
}
