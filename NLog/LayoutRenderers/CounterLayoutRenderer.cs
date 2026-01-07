using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// A counter value (increases on each layout rendering).
	/// </summary>
	// Token: 0x02000098 RID: 152
	[LayoutRenderer("counter")]
	public class CounterLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.CounterLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x06000380 RID: 896 RVA: 0x0000AD6D File Offset: 0x00008F6D
		public CounterLayoutRenderer()
		{
			this.Increment = 1;
			this.Value = 1;
		}

		/// <summary>
		/// Gets or sets the initial value of the counter.
		/// </summary>
		/// <docgen category="Counter Options" order="10" />
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000381 RID: 897 RVA: 0x0000AD83 File Offset: 0x00008F83
		// (set) Token: 0x06000382 RID: 898 RVA: 0x0000AD8B File Offset: 0x00008F8B
		[DefaultValue(1)]
		public int Value { get; set; }

		/// <summary>
		/// Gets or sets the value to be added to the counter after each layout rendering.
		/// </summary>
		/// <docgen category="Counter Options" order="10" />
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000383 RID: 899 RVA: 0x0000AD94 File Offset: 0x00008F94
		// (set) Token: 0x06000384 RID: 900 RVA: 0x0000AD9C File Offset: 0x00008F9C
		[DefaultValue(1)]
		public int Increment { get; set; }

		/// <summary>
		/// Gets or sets the name of the sequence. Different named sequences can have individual values.
		/// </summary>
		/// <docgen category="Counter Options" order="10" />
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000385 RID: 901 RVA: 0x0000ADA5 File Offset: 0x00008FA5
		// (set) Token: 0x06000386 RID: 902 RVA: 0x0000ADAD File Offset: 0x00008FAD
		public string Sequence { get; set; }

		/// <summary>
		/// Renders the specified counter value and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000387 RID: 903 RVA: 0x0000ADB8 File Offset: 0x00008FB8
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			int num;
			if (this.Sequence != null)
			{
				num = CounterLayoutRenderer.GetNextSequenceValue(this.Sequence, this.Value, this.Increment);
			}
			else
			{
				num = this.Value;
				this.Value += this.Increment;
			}
			builder.Append(num.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000AE14 File Offset: 0x00009014
		private static int GetNextSequenceValue(string sequenceName, int defaultValue, int increment)
		{
			int result;
			lock (CounterLayoutRenderer.sequences)
			{
				int num;
				if (!CounterLayoutRenderer.sequences.TryGetValue(sequenceName, out num))
				{
					num = defaultValue;
				}
				int num2 = num;
				num += increment;
				CounterLayoutRenderer.sequences[sequenceName] = num;
				result = num2;
			}
			return result;
		}

		// Token: 0x0400010D RID: 269
		private static Dictionary<string, int> sequences = new Dictionary<string, int>();
	}
}
