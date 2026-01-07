using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// ASP Session variable.
	/// </summary>
	// Token: 0x02000095 RID: 149
	[LayoutRenderer("asp-session")]
	public class AspSessionValueLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the session variable name.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600036B RID: 875 RVA: 0x0000AB13 File Offset: 0x00008D13
		// (set) Token: 0x0600036C RID: 876 RVA: 0x0000AB1B File Offset: 0x00008D1B
		[RequiredParameter]
		[DefaultParameter]
		public string Variable { get; set; }

		/// <summary>
		/// Renders the specified ASP Session variable and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x0600036D RID: 877 RVA: 0x0000AB24 File Offset: 0x00008D24
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			AspHelper.ISessionObject sessionObject = AspHelper.GetSessionObject();
			if (sessionObject != null)
			{
				if (this.Variable != null)
				{
					object value = sessionObject.GetValue(this.Variable);
					builder.Append(Convert.ToString(value, CultureInfo.InvariantCulture));
				}
				Marshal.ReleaseComObject(sessionObject);
			}
		}
	}
}
