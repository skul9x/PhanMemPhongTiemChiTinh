using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Current date and time.
	/// </summary>
	// Token: 0x02000099 RID: 153
	[ThreadAgnostic]
	[LayoutRenderer("date")]
	public class DateLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.DateLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x0600038A RID: 906 RVA: 0x0000AE78 File Offset: 0x00009078
		public DateLayoutRenderer()
		{
			this.Format = "G";
			this.Culture = CultureInfo.InvariantCulture;
		}

		/// <summary>
		/// Gets or sets the culture used for rendering. 
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600038B RID: 907 RVA: 0x0000AE96 File Offset: 0x00009096
		// (set) Token: 0x0600038C RID: 908 RVA: 0x0000AE9E File Offset: 0x0000909E
		public CultureInfo Culture { get; set; }

		/// <summary>
		/// Gets or sets the date format. Can be any argument accepted by DateTime.ToString(format).
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600038D RID: 909 RVA: 0x0000AEA7 File Offset: 0x000090A7
		// (set) Token: 0x0600038E RID: 910 RVA: 0x0000AEAF File Offset: 0x000090AF
		[DefaultParameter]
		public string Format { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to output UTC time instead of local time.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x0600038F RID: 911 RVA: 0x0000AEB8 File Offset: 0x000090B8
		// (set) Token: 0x06000390 RID: 912 RVA: 0x0000AEC0 File Offset: 0x000090C0
		[DefaultValue(false)]
		public bool UniversalTime { get; set; }

		/// <summary>
		/// Renders the current date and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000391 RID: 913 RVA: 0x0000AECC File Offset: 0x000090CC
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			DateTime dateTime = logEvent.TimeStamp;
			if (this.UniversalTime)
			{
				dateTime = dateTime.ToUniversalTime();
			}
			builder.Append(dateTime.ToString(this.Format, this.Culture));
		}
	}
}
