using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using NLog.Internal;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// High precision timer, based on the value returned from QueryPerformanceCounter() optionally converted to seconds.
	/// </summary>
	// Token: 0x020000B7 RID: 183
	[LayoutRenderer("qpc")]
	public class QueryPerformanceCounterLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.QueryPerformanceCounterLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x06000437 RID: 1079 RVA: 0x0000C57C File Offset: 0x0000A77C
		public QueryPerformanceCounterLayoutRenderer()
		{
			this.Normalize = true;
			this.Difference = false;
			this.Precision = 4;
			this.AlignDecimalPoint = true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether to normalize the result by subtracting 
		/// it from the result of the first call (so that it's effectively zero-based).
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x0000C5AF File Offset: 0x0000A7AF
		// (set) Token: 0x06000439 RID: 1081 RVA: 0x0000C5B7 File Offset: 0x0000A7B7
		[DefaultValue(true)]
		public bool Normalize { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to output the difference between the result 
		/// of QueryPerformanceCounter and the previous one.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x0000C5C0 File Offset: 0x0000A7C0
		// (set) Token: 0x0600043B RID: 1083 RVA: 0x0000C5C8 File Offset: 0x0000A7C8
		[DefaultValue(false)]
		public bool Difference { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to convert the result to seconds by dividing 
		/// by the result of QueryPerformanceFrequency().
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x0000C5D1 File Offset: 0x0000A7D1
		// (set) Token: 0x0600043D RID: 1085 RVA: 0x0000C5DC File Offset: 0x0000A7DC
		[DefaultValue(true)]
		public bool Seconds
		{
			get
			{
				return !this.raw;
			}
			set
			{
				this.raw = !value;
			}
		}

		/// <summary>
		/// Gets or sets the number of decimal digits to be included in output.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x0000C5E8 File Offset: 0x0000A7E8
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x0000C5F0 File Offset: 0x0000A7F0
		[DefaultValue(4)]
		public int Precision { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to align decimal point (emit non-significant zeros).
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x0000C5F9 File Offset: 0x0000A7F9
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x0000C601 File Offset: 0x0000A801
		[DefaultValue(true)]
		public bool AlignDecimalPoint { get; set; }

		/// <summary>
		/// Initializes the layout renderer.
		/// </summary>
		// Token: 0x06000442 RID: 1090 RVA: 0x0000C60C File Offset: 0x0000A80C
		protected override void InitializeLayoutRenderer()
		{
			base.InitializeLayoutRenderer();
			ulong num;
			if (!NativeMethods.QueryPerformanceFrequency(out num))
			{
				throw new InvalidOperationException("Cannot determine high-performance counter frequency.");
			}
			ulong num2;
			if (!NativeMethods.QueryPerformanceCounter(out num2))
			{
				throw new InvalidOperationException("Cannot determine high-performance counter value.");
			}
			this.frequency = num;
			this.firstQpcValue = num2;
			this.lastQpcValue = num2;
		}

		/// <summary>
		/// Renders the ticks value of current time and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000443 RID: 1091 RVA: 0x0000C660 File Offset: 0x0000A860
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			ulong num;
			if (!NativeMethods.QueryPerformanceCounter(out num))
			{
				return;
			}
			ulong num2 = num;
			if (this.Difference)
			{
				num -= this.lastQpcValue;
			}
			else if (this.Normalize)
			{
				num -= this.firstQpcValue;
			}
			this.lastQpcValue = num2;
			string text;
			if (this.Seconds)
			{
				double value = Math.Round(num / this.frequency, this.Precision);
				text = Convert.ToString(value, CultureInfo.InvariantCulture);
				if (this.AlignDecimalPoint)
				{
					int num3 = text.IndexOf('.');
					if (num3 == -1)
					{
						text = text + "." + new string('0', this.Precision);
					}
					else
					{
						text += new string('0', this.Precision - (text.Length - 1 - num3));
					}
				}
			}
			else
			{
				text = Convert.ToString(num, CultureInfo.InvariantCulture);
			}
			builder.Append(text);
		}

		// Token: 0x0400017A RID: 378
		private bool raw;

		// Token: 0x0400017B RID: 379
		private ulong firstQpcValue;

		// Token: 0x0400017C RID: 380
		private ulong lastQpcValue;

		// Token: 0x0400017D RID: 381
		private double frequency = 1.0;
	}
}
