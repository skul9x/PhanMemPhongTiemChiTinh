using System;
using System.ComponentModel;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Converts the result of another layout output to be XML-compliant.
	/// </summary>
	// Token: 0x020000D1 RID: 209
	[LayoutRenderer("xml-encode")]
	[AmbientProperty("XmlEncode")]
	[ThreadAgnostic]
	public sealed class XmlEncodeLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.Wrappers.XmlEncodeLayoutRendererWrapper" /> class.
		/// </summary>
		// Token: 0x060004CE RID: 1230 RVA: 0x0000D53D File Offset: 0x0000B73D
		public XmlEncodeLayoutRendererWrapper()
		{
			this.XmlEncode = true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether to apply XML encoding.
		/// </summary>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x0000D54C File Offset: 0x0000B74C
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x0000D554 File Offset: 0x0000B754
		[DefaultValue(true)]
		public bool XmlEncode { get; set; }

		/// <summary>
		/// Post-processes the rendered message. 
		/// </summary>
		/// <param name="text">The text to be post-processed.</param>
		/// <returns>Padded and trimmed string.</returns>
		// Token: 0x060004D1 RID: 1233 RVA: 0x0000D55D File Offset: 0x0000B75D
		protected override string Transform(string text)
		{
			if (!this.XmlEncode)
			{
				return text;
			}
			return XmlEncodeLayoutRendererWrapper.DoXmlEscape(text);
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0000D570 File Offset: 0x0000B770
		private static string DoXmlEscape(string text)
		{
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			for (int i = 0; i < text.Length; i++)
			{
				char c = text[i];
				if (c != '"')
				{
					switch (c)
					{
					case '&':
						stringBuilder.Append("&amp;");
						break;
					case '\'':
						stringBuilder.Append("&apos;");
						break;
					default:
						switch (c)
						{
						case '<':
							stringBuilder.Append("&lt;");
							goto IL_9C;
						case '>':
							stringBuilder.Append("&gt;");
							goto IL_9C;
						}
						stringBuilder.Append(text[i]);
						break;
					}
				}
				else
				{
					stringBuilder.Append("&quot;");
				}
				IL_9C:;
			}
			return stringBuilder.ToString();
		}
	}
}
