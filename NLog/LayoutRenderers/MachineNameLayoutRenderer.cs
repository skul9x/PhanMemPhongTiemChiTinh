using System;
using System.Text;
using NLog.Common;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The machine name that the process is running on.
	/// </summary>
	// Token: 0x020000AB RID: 171
	[AppDomainFixedOutput]
	[LayoutRenderer("machinename")]
	[ThreadAgnostic]
	public class MachineNameLayoutRenderer : LayoutRenderer
	{
		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x060003FB RID: 1019 RVA: 0x0000BF1B File Offset: 0x0000A11B
		// (set) Token: 0x060003FC RID: 1020 RVA: 0x0000BF23 File Offset: 0x0000A123
		internal string MachineName { get; private set; }

		/// <summary>
		/// Initializes the layout renderer.
		/// </summary>
		// Token: 0x060003FD RID: 1021 RVA: 0x0000BF2C File Offset: 0x0000A12C
		protected override void InitializeLayoutRenderer()
		{
			base.InitializeLayoutRenderer();
			try
			{
				this.MachineName = Environment.MachineName;
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				InternalLogger.Error("Error getting machine name {0}", new object[]
				{
					ex
				});
				this.MachineName = string.Empty;
			}
		}

		/// <summary>
		/// Renders the machine name and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060003FE RID: 1022 RVA: 0x0000BF8C File Offset: 0x0000A18C
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			builder.Append(this.MachineName);
		}
	}
}
