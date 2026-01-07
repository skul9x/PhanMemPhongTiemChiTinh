using System;
using System.Text;
using System.Threading;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The name of the current thread.
	/// </summary>
	// Token: 0x020000BF RID: 191
	[LayoutRenderer("threadname")]
	public class ThreadNameLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Renders the current thread name and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x0600046A RID: 1130 RVA: 0x0000CC37 File Offset: 0x0000AE37
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			builder.Append(Thread.CurrentThread.Name);
		}
	}
}
