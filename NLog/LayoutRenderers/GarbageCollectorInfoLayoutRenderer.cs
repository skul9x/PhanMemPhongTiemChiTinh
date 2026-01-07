using System;
using System.ComponentModel;
using System.Globalization;
using System.Text;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// The information about the garbage collector.
	/// </summary>
	// Token: 0x0200009F RID: 159
	[LayoutRenderer("gc")]
	public class GarbageCollectorInfoLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.GarbageCollectorInfoLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x060003B8 RID: 952 RVA: 0x0000B458 File Offset: 0x00009658
		public GarbageCollectorInfoLayoutRenderer()
		{
			this.Property = GarbageCollectorProperty.TotalMemory;
		}

		/// <summary>
		/// Gets or sets the property to retrieve.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x0000B467 File Offset: 0x00009667
		// (set) Token: 0x060003BA RID: 954 RVA: 0x0000B46F File Offset: 0x0000966F
		[DefaultValue("TotalMemory")]
		public GarbageCollectorProperty Property { get; set; }

		/// <summary>
		/// Renders the selected process information.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060003BB RID: 955 RVA: 0x0000B478 File Offset: 0x00009678
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			object value = null;
			switch (this.Property)
			{
			case GarbageCollectorProperty.TotalMemory:
				value = GC.GetTotalMemory(false);
				break;
			case GarbageCollectorProperty.TotalMemoryForceCollection:
				value = GC.GetTotalMemory(true);
				break;
			case GarbageCollectorProperty.CollectionCount0:
				value = GC.CollectionCount(0);
				break;
			case GarbageCollectorProperty.CollectionCount1:
				value = GC.CollectionCount(1);
				break;
			case GarbageCollectorProperty.CollectionCount2:
				value = GC.CollectionCount(2);
				break;
			case GarbageCollectorProperty.MaxGeneration:
				value = GC.MaxGeneration;
				break;
			}
			builder.Append(Convert.ToString(value, CultureInfo.InvariantCulture));
		}
	}
}
