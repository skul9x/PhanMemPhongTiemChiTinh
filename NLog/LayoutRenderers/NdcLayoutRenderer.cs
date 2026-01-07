using System;
using System.Text;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// Nested Diagnostic Context item. Provided for compatibility with log4net.
	/// </summary>
	// Token: 0x020000AE RID: 174
	[LayoutRenderer("ndc")]
	public class NdcLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.NdcLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x0600040A RID: 1034 RVA: 0x0000C050 File Offset: 0x0000A250
		public NdcLayoutRenderer()
		{
			this.Separator = " ";
			this.BottomFrames = -1;
			this.TopFrames = -1;
		}

		/// <summary>
		/// Gets or sets the number of top stack frames to be rendered.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x0000C071 File Offset: 0x0000A271
		// (set) Token: 0x0600040C RID: 1036 RVA: 0x0000C079 File Offset: 0x0000A279
		public int TopFrames { get; set; }

		/// <summary>
		/// Gets or sets the number of bottom stack frames to be rendered.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x0000C082 File Offset: 0x0000A282
		// (set) Token: 0x0600040E RID: 1038 RVA: 0x0000C08A File Offset: 0x0000A28A
		public int BottomFrames { get; set; }

		/// <summary>
		/// Gets or sets the separator to be used for concatenating nested diagnostics context output.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x0000C093 File Offset: 0x0000A293
		// (set) Token: 0x06000410 RID: 1040 RVA: 0x0000C09B File Offset: 0x0000A29B
		public string Separator { get; set; }

		/// <summary>
		/// Renders the specified Nested Diagnostics Context item and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x06000411 RID: 1041 RVA: 0x0000C0A4 File Offset: 0x0000A2A4
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			string[] allMessages = NestedDiagnosticsContext.GetAllMessages();
			int num = 0;
			int num2 = allMessages.Length;
			if (this.TopFrames != -1)
			{
				num2 = Math.Min(this.TopFrames, allMessages.Length);
			}
			else if (this.BottomFrames != -1)
			{
				num = allMessages.Length - Math.Min(this.BottomFrames, allMessages.Length);
			}
			int num3 = 0;
			int num4 = 0;
			for (int i = num2 - 1; i >= num; i--)
			{
				num3 += num4 + allMessages[i].Length;
				num4 = this.Separator.Length;
			}
			string value = string.Empty;
			StringBuilder stringBuilder = new StringBuilder();
			for (int j = num2 - 1; j >= num; j--)
			{
				stringBuilder.Append(value);
				stringBuilder.Append(allMessages[j]);
				value = this.Separator;
			}
			builder.Append(stringBuilder.ToString());
		}
	}
}
