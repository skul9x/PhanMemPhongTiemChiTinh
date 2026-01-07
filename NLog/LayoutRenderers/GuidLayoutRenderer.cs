using System;
using System.ComponentModel;
using System.Text;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Globally-unique identifier (GUID).
	/// </summary>
	// Token: 0x020000A2 RID: 162
	[LayoutRenderer("guid")]
	public class GuidLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.GuidLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x060003C0 RID: 960 RVA: 0x0000B54D File Offset: 0x0000974D
		public GuidLayoutRenderer()
		{
			this.Format = "N";
		}

		/// <summary>
		/// Gets or sets the GUID format as accepted by Guid.ToString() method.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x0000B560 File Offset: 0x00009760
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x0000B568 File Offset: 0x00009768
		[DefaultValue("N")]
		public string Format { get; set; }

		/// <summary>
		/// Renders a newly generated GUID string and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060003C3 RID: 963 RVA: 0x0000B574 File Offset: 0x00009774
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			builder.Append(Guid.NewGuid().ToString(this.Format));
		}
	}
}
