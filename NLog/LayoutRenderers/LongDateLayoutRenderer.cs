using System;
using System.ComponentModel;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The date and time in a long, sortable format yyyy-MM-dd HH:mm:ss.mmm.
	/// </summary>
	// Token: 0x020000AA RID: 170
	[LayoutRenderer("longdate")]
	[ThreadAgnostic]
	public class LongDateLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Gets or sets a value indicating whether to output UTC time instead of local time.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000CF RID: 207
		// (get) Token: 0x060003F5 RID: 1013 RVA: 0x0000BDC4 File Offset: 0x00009FC4
		// (set) Token: 0x060003F6 RID: 1014 RVA: 0x0000BDCC File Offset: 0x00009FCC
		[DefaultValue(false)]
		public bool UniversalTime { get; set; }

		/// <summary>
		/// Renders the date in the long format (yyyy-MM-dd HH:mm:ss.mmm) and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060003F7 RID: 1015 RVA: 0x0000BDD8 File Offset: 0x00009FD8
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			DateTime dateTime = logEvent.TimeStamp;
			if (this.UniversalTime)
			{
				dateTime = dateTime.ToUniversalTime();
			}
			builder.Append(dateTime.Year);
			builder.Append('-');
			LongDateLayoutRenderer.Append2DigitsZeroPadded(builder, dateTime.Month);
			builder.Append('-');
			LongDateLayoutRenderer.Append2DigitsZeroPadded(builder, dateTime.Day);
			builder.Append(' ');
			LongDateLayoutRenderer.Append2DigitsZeroPadded(builder, dateTime.Hour);
			builder.Append(':');
			LongDateLayoutRenderer.Append2DigitsZeroPadded(builder, dateTime.Minute);
			builder.Append(':');
			LongDateLayoutRenderer.Append2DigitsZeroPadded(builder, dateTime.Second);
			builder.Append('.');
			LongDateLayoutRenderer.Append4DigitsZeroPadded(builder, (int)(dateTime.Ticks % 10000000L) / 1000);
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000BE9C File Offset: 0x0000A09C
		private static void Append2DigitsZeroPadded(StringBuilder builder, int number)
		{
			builder.Append((char)(number / 10 + 48));
			builder.Append((char)(number % 10 + 48));
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000BEBC File Offset: 0x0000A0BC
		private static void Append4DigitsZeroPadded(StringBuilder builder, int number)
		{
			builder.Append((char)(number / 1000 % 10 + 48));
			builder.Append((char)(number / 100 % 10 + 48));
			builder.Append((char)(number / 10 % 10 + 48));
			builder.Append((char)(number / 1 % 10 + 48));
		}
	}
}
