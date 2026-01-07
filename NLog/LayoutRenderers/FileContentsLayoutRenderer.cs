using System;
using System.IO;
using System.Text;
using NLog.Common;
using NLog.Config;
using NLog.Internal;
using NLog.Layouts;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Renders contents of the specified file.
	/// </summary>
	// Token: 0x0200009E RID: 158
	[LayoutRenderer("file-contents")]
	public class FileContentsLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.FileContentsLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x060003B1 RID: 945 RVA: 0x0000B332 File Offset: 0x00009532
		public FileContentsLayoutRenderer()
		{
			this.Encoding = Encoding.Default;
			this.lastFileName = string.Empty;
		}

		/// <summary>
		/// Gets or sets the name of the file.
		/// </summary>
		/// <docgen category="File Options" order="10" />
		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x0000B350 File Offset: 0x00009550
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x0000B358 File Offset: 0x00009558
		[DefaultParameter]
		public Layout FileName { get; set; }

		/// <summary>
		/// Gets or sets the encoding used in the file.
		/// </summary>
		/// <value>The encoding.</value>
		/// <docgen category="File Options" order="10" />
		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x0000B361 File Offset: 0x00009561
		// (set) Token: 0x060003B5 RID: 949 RVA: 0x0000B369 File Offset: 0x00009569
		public Encoding Encoding { get; set; }

		/// <summary>
		/// Renders the contents of the specified file and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060003B6 RID: 950 RVA: 0x0000B374 File Offset: 0x00009574
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			lock (this)
			{
				string text = this.FileName.Render(logEvent);
				if (text != this.lastFileName)
				{
					this.currentFileContents = this.ReadFileContents(text);
					this.lastFileName = text;
				}
			}
			builder.Append(this.currentFileContents);
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0000B3E0 File Offset: 0x000095E0
		private string ReadFileContents(string fileName)
		{
			string result;
			try
			{
				using (StreamReader streamReader = new StreamReader(fileName, this.Encoding))
				{
					result = streamReader.ReadToEnd();
				}
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				InternalLogger.Error("Cannot read file contents: {0} {1}", new object[]
				{
					fileName,
					ex
				});
				result = string.Empty;
			}
			return result;
		}

		// Token: 0x0400011D RID: 285
		private string lastFileName;

		// Token: 0x0400011E RID: 286
		private string currentFileContents;
	}
}
