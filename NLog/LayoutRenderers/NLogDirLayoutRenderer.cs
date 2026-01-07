using System;
using System.IO;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The directory where NLog.dll is located.
	/// </summary>
	// Token: 0x020000B0 RID: 176
	[ThreadAgnostic]
	[AppDomainFixedOutput]
	[LayoutRenderer("nlogdir")]
	public class NLogDirLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the name of the file to be Path.Combine()'d with the directory name.
		/// </summary>
		/// <docgen category="Advanced Options" order="10" />
		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000415 RID: 1045 RVA: 0x0000C1A8 File Offset: 0x0000A3A8
		// (set) Token: 0x06000416 RID: 1046 RVA: 0x0000C1B0 File Offset: 0x0000A3B0
		public string File { get; set; }

		/// <summary>
		/// Gets or sets the name of the directory to be Path.Combine()'d with the directory name.
		/// </summary>
		/// <docgen category="Advanced Options" order="10" />
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x0000C1B9 File Offset: 0x0000A3B9
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x0000C1C1 File Offset: 0x0000A3C1
		public string Dir { get; set; }

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x0000C1CA File Offset: 0x0000A3CA
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x0000C1D1 File Offset: 0x0000A3D1
		private static string NLogDir { get; set; } = Path.GetDirectoryName(typeof(LogManager).Assembly.Location);

		/// <summary>
		/// Renders the directory where NLog is located and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x0600041B RID: 1051 RVA: 0x0000C1DC File Offset: 0x0000A3DC
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			string nlogDir = NLogDirLayoutRenderer.NLogDir;
			if (this.File != null)
			{
				builder.Append(Path.Combine(nlogDir, this.File));
				return;
			}
			if (this.Dir != null)
			{
				builder.Append(Path.Combine(nlogDir, this.Dir));
				return;
			}
			builder.Append(nlogDir);
		}
	}
}
