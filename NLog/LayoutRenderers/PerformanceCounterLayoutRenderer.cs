using System;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The performance counter.
	/// </summary>
	// Token: 0x020000B1 RID: 177
	[LayoutRenderer("performancecounter")]
	public class PerformanceCounterLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the name of the counter category.
		/// </summary>
		/// <docgen category="Performance Counter Options" order="10" />
		// Token: 0x170000DA RID: 218
		// (get) Token: 0x0600041D RID: 1053 RVA: 0x0000C237 File Offset: 0x0000A437
		// (set) Token: 0x0600041E RID: 1054 RVA: 0x0000C23F File Offset: 0x0000A43F
		[RequiredParameter]
		public string Category { get; set; }

		/// <summary>
		/// Gets or sets the name of the performance counter.
		/// </summary>
		/// <docgen category="Performance Counter Options" order="10" />
		// Token: 0x170000DB RID: 219
		// (get) Token: 0x0600041F RID: 1055 RVA: 0x0000C248 File Offset: 0x0000A448
		// (set) Token: 0x06000420 RID: 1056 RVA: 0x0000C250 File Offset: 0x0000A450
		[RequiredParameter]
		public string Counter { get; set; }

		/// <summary>
		/// Gets or sets the name of the performance counter instance (e.g. this.Global_).
		/// </summary>
		/// <docgen category="Performance Counter Options" order="10" />
		// Token: 0x170000DC RID: 220
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x0000C259 File Offset: 0x0000A459
		// (set) Token: 0x06000422 RID: 1058 RVA: 0x0000C261 File Offset: 0x0000A461
		public string Instance { get; set; }

		/// <summary>
		/// Gets or sets the name of the machine to read the performance counter from.
		/// </summary>
		/// <docgen category="Performance Counter Options" order="10" />
		// Token: 0x170000DD RID: 221
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x0000C26A File Offset: 0x0000A46A
		// (set) Token: 0x06000424 RID: 1060 RVA: 0x0000C272 File Offset: 0x0000A472
		public string MachineName { get; set; }

		/// <summary>
		/// Initializes the layout renderer.
		/// </summary>
		// Token: 0x06000425 RID: 1061 RVA: 0x0000C27C File Offset: 0x0000A47C
		protected override void InitializeLayoutRenderer()
		{
			base.InitializeLayoutRenderer();
			if (this.MachineName != null)
			{
				this.perfCounter = new PerformanceCounter(this.Category, this.Counter, this.Instance, this.MachineName);
				return;
			}
			this.perfCounter = new PerformanceCounter(this.Category, this.Counter, this.Instance, true);
		}

		/// <summary>
		/// Closes the layout renderer.
		/// </summary>
		// Token: 0x06000426 RID: 1062 RVA: 0x0000C2D9 File Offset: 0x0000A4D9
		protected override void CloseLayoutRenderer()
		{
			base.CloseLayoutRenderer();
			if (this.perfCounter != null)
			{
				this.perfCounter.Close();
				this.perfCounter = null;
			}
		}

		/// <summary>
		/// Renders the specified environment variable and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000427 RID: 1063 RVA: 0x0000C2FC File Offset: 0x0000A4FC
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			builder.Append(this.perfCounter.NextValue().ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x04000149 RID: 329
		private PerformanceCounter perfCounter;
	}
}
