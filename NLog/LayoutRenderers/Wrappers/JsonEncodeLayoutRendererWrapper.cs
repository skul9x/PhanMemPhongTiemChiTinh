using System;
using System.ComponentModel;
using System.Text;
using NLog.Config;

namespace NLog.LayoutRenderers.Wrappers
{
	/// <summary>
	/// Escapes output of another layout using JSON rules.
	/// </summary>
	// Token: 0x020000C6 RID: 198
	[AmbientProperty("JsonEncode")]
	[LayoutRenderer("json-encode")]
	[ThreadAgnostic]
	public sealed class JsonEncodeLayoutRendererWrapper : WrapperLayoutRendererBase
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.Wrappers.JsonEncodeLayoutRendererWrapper" /> class.
		/// </summary>
		// Token: 0x0600048C RID: 1164 RVA: 0x0000CFBF File Offset: 0x0000B1BF
		public JsonEncodeLayoutRendererWrapper()
		{
			this.JsonEncode = true;
		}

		/// <summary>
		/// Gets or sets a value indicating whether to apply JSON encoding.
		/// </summary>
		/// <docgen category="Transformation Options" order="10" />
		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x0000CFCE File Offset: 0x0000B1CE
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x0000CFD6 File Offset: 0x0000B1D6
		[DefaultValue(true)]
		public bool JsonEncode { get; set; }

		/// <summary>
		/// Post-processes the rendered message. 
		/// </summary>
		/// <param name="text">The text to be post-processed.</param>
		/// <returns>JSON-encoded string.</returns>
		// Token: 0x0600048F RID: 1167 RVA: 0x0000CFDF File Offset: 0x0000B1DF
		protected override string Transform(string text)
		{
			if (!this.JsonEncode)
			{
				return text;
			}
			return JsonEncodeLayoutRendererWrapper.DoJsonEscape(text);
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0000CFF4 File Offset: 0x0000B1F4
		private static string DoJsonEscape(string text)
		{
			StringBuilder stringBuilder = new StringBuilder(text.Length);
			int i = 0;
			while (i < text.Length)
			{
				char c = text[i];
				if (c <= '"')
				{
					switch (c)
					{
					case '\b':
						stringBuilder.Append("\\b");
						break;
					case '\t':
						stringBuilder.Append("\\t");
						break;
					case '\n':
						stringBuilder.Append("\\n");
						break;
					case '\v':
						goto IL_CF;
					case '\f':
						stringBuilder.Append("\\f");
						break;
					case '\r':
						stringBuilder.Append("\\r");
						break;
					default:
						if (c != '"')
						{
							goto IL_CF;
						}
						stringBuilder.Append("\\\"");
						break;
					}
				}
				else if (c != '/')
				{
					if (c != '\\')
					{
						goto IL_CF;
					}
					stringBuilder.Append("\\\\");
				}
				else
				{
					stringBuilder.Append("\\/");
				}
				IL_116:
				i++;
				continue;
				IL_CF:
				if (JsonEncodeLayoutRendererWrapper.NeedsEscaping(text[i]))
				{
					stringBuilder.Append("\\u");
					stringBuilder.Append(Convert.ToString((int)text[i], 16).PadLeft(4, '0'));
					goto IL_116;
				}
				stringBuilder.Append(text[i]);
				goto IL_116;
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0000D12D File Offset: 0x0000B32D
		private static bool NeedsEscaping(char ch)
		{
			return ch < ' ' || ch > '\u007f';
		}
	}
}
