using System;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// A string literal.
	/// </summary>
	/// <remarks>
	/// This is used to escape '${' sequence 
	/// as ;${literal:text=${}'
	/// </remarks>
	// Token: 0x020000A7 RID: 167
	[ThreadAgnostic]
	[AppDomainFixedOutput]
	[LayoutRenderer("literal")]
	public class LiteralLayoutRenderer : LayoutRenderer
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.LiteralLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x060003D5 RID: 981 RVA: 0x0000B721 File Offset: 0x00009921
		public LiteralLayoutRenderer()
		{
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.LiteralLayoutRenderer" /> class.
		/// </summary>
		/// <param name="text">The literal text value.</param>
		/// <remarks>This is used by the layout compiler.</remarks>
		// Token: 0x060003D6 RID: 982 RVA: 0x0000B729 File Offset: 0x00009929
		public LiteralLayoutRenderer(string text)
		{
			this.Text = text;
		}

		/// <summary>
		/// Gets or sets the literal text.
		/// </summary>
		/// <docgen category="Rendering Options" order="10" />
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060003D7 RID: 983 RVA: 0x0000B738 File Offset: 0x00009938
		// (set) Token: 0x060003D8 RID: 984 RVA: 0x0000B740 File Offset: 0x00009940
		public string Text { get; set; }

		/// <summary>
		/// Renders the specified string literal and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060003D9 RID: 985 RVA: 0x0000B749 File Offset: 0x00009949
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			builder.Append(this.Text);
		}
	}
}
