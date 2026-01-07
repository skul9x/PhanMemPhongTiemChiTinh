using System;
using System.IO;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// A temporary directory.
	/// </summary>
	// Token: 0x020000BD RID: 189
	[AppDomainFixedOutput]
	[LayoutRenderer("tempdir")]
	public class TempDirLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the name of the file to be Path.Combine()'d with the directory name.
		/// </summary>
		/// <docgen category="Advanced Options" order="10" />
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0000CB77 File Offset: 0x0000AD77
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x0000CB7F File Offset: 0x0000AD7F
		public string File { get; set; }

		/// <summary>
		/// Gets or sets the name of the directory to be Path.Combine()'d with the directory name.
		/// </summary>
		/// <docgen category="Advanced Options" order="10" />
		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0000CB88 File Offset: 0x0000AD88
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x0000CB90 File Offset: 0x0000AD90
		public string Dir { get; set; }

		/// <summary>
		/// Renders the directory where NLog is located and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000465 RID: 1125 RVA: 0x0000CB9C File Offset: 0x0000AD9C
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			string text = TempDirLayoutRenderer.tempDir;
			if (this.File != null)
			{
				builder.Append(Path.Combine(text, this.File));
				return;
			}
			if (this.Dir != null)
			{
				builder.Append(Path.Combine(text, this.Dir));
				return;
			}
			builder.Append(text);
		}

		// Token: 0x04000192 RID: 402
		private static string tempDir = Path.GetTempPath();
	}
}
