using System;
using System.Text;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The formatted log message.
	/// </summary>
	// Token: 0x020000AD RID: 173
	[ThreadAgnostic]
	[LayoutRenderer("message")]
	public class MessageLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.MessageLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x06000404 RID: 1028 RVA: 0x0000BFDD File Offset: 0x0000A1DD
		public MessageLayoutRenderer()
		{
			this.ExceptionSeparator = EnvironmentHelper.NewLine;
		}

		/// <summary>
		/// Gets or sets a value indicating whether to log exception along with message.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x0000BFF0 File Offset: 0x0000A1F0
		// (set) Token: 0x06000406 RID: 1030 RVA: 0x0000BFF8 File Offset: 0x0000A1F8
		public bool WithException { get; set; }

		/// <summary>
		/// Gets or sets the string that separates message from the exception.
		/// </summary>
		/// <docgen category="Layout Options" order="10" />
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x0000C001 File Offset: 0x0000A201
		// (set) Token: 0x06000408 RID: 1032 RVA: 0x0000C009 File Offset: 0x0000A209
		public string ExceptionSeparator { get; set; }

		/// <summary>
		/// Renders the log message including any positional parameters and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000409 RID: 1033 RVA: 0x0000C012 File Offset: 0x0000A212
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			builder.Append(logEvent.FormattedMessage);
			if (this.WithException && logEvent.Exception != null)
			{
				builder.Append(this.ExceptionSeparator);
				builder.Append(logEvent.Exception.ToString());
			}
		}
	}
}
