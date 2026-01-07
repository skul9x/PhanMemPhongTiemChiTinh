using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;
using NLog.Config;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// ASP Application variable.
	/// </summary>
	// Token: 0x02000093 RID: 147
	[LayoutRenderer("asp-application")]
	public class AspApplicationValueLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets the ASP Application variable name.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x1700009E RID: 158
		// (get) Token: 0x0600035A RID: 858 RVA: 0x0000A8FB File Offset: 0x00008AFB
		// (set) Token: 0x0600035B RID: 859 RVA: 0x0000A903 File Offset: 0x00008B03
		[RequiredParameter]
		[DefaultParameter]
		public string Variable { get; set; }

		/// <summary>
		/// Renders the specified ASP Application variable and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x0600035C RID: 860 RVA: 0x0000A90C File Offset: 0x00008B0C
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			AspHelper.IApplicationObject applicationObject = AspHelper.GetApplicationObject();
			if (applicationObject != null)
			{
				if (this.Variable != null)
				{
					object value = applicationObject.GetValue(this.Variable);
					builder.Append(Convert.ToString(value, CultureInfo.InvariantCulture));
				}
				Marshal.ReleaseComObject(applicationObject);
			}
		}
	}
}
