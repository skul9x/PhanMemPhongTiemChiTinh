using System;
using System.IO;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The current application domain's base directory.
	/// </summary>
	// Token: 0x02000096 RID: 150
	[AppDomainFixedOutput]
	[LayoutRenderer("basedir")]
	public class BaseDirLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.BaseDirLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x0600036F RID: 879 RVA: 0x0000AB70 File Offset: 0x00008D70
		public BaseDirLayoutRenderer()
		{
			this.baseDir = AppDomain.CurrentDomain.BaseDirectory;
		}

		/// <summary>
		/// Gets or sets the name of the file to be Path.Combine()'d with with the base directory.
		/// </summary>
		/// <docgen category="Advanced Options" order="10" />
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0000AB88 File Offset: 0x00008D88
		// (set) Token: 0x06000371 RID: 881 RVA: 0x0000AB90 File Offset: 0x00008D90
		public string File { get; set; }

		/// <summary>
		/// Gets or sets the name of the directory to be Path.Combine()'d with with the base directory.
		/// </summary>
		/// <docgen category="Advanced Options" order="10" />
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0000AB99 File Offset: 0x00008D99
		// (set) Token: 0x06000373 RID: 883 RVA: 0x0000ABA1 File Offset: 0x00008DA1
		public string Dir { get; set; }

		/// <summary>
		/// Renders the application base directory and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000374 RID: 884 RVA: 0x0000ABAC File Offset: 0x00008DAC
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			if (this.File != null)
			{
				builder.Append(Path.Combine(this.baseDir, this.File));
				return;
			}
			if (this.Dir != null)
			{
				builder.Append(Path.Combine(this.baseDir, this.Dir));
				return;
			}
			builder.Append(this.baseDir);
		}

		// Token: 0x04000106 RID: 262
		private string baseDir;
	}
}
