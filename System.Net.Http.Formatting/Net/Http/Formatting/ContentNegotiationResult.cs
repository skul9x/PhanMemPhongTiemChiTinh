using System;
using System.Net.Http.Headers;
using System.Web.Http;

namespace System.Net.Http.Formatting
{
	/// <summary> Represents the result of content negotiation performed using &lt;see cref="M:System.Net.Http.Formatting.IContentNegotiator.Negotiate(System.Type,System.Net.Http.HttpRequestMessage,System.Collections.Generic.IEnumerable{System.Net.Http.Formatting.MediaTypeFormatter})" /&gt;</summary>
	// Token: 0x02000024 RID: 36
	public class ContentNegotiationResult
	{
		/// <summary> Create the content negotiation result object. </summary>
		/// <param name="formatter">The formatter.</param>
		/// <param name="mediaType">The preferred media type. Can be null.</param>
		// Token: 0x060000E2 RID: 226 RVA: 0x00005576 File Offset: 0x00003776
		public ContentNegotiationResult(MediaTypeFormatter formatter, MediaTypeHeaderValue mediaType)
		{
			if (formatter == null)
			{
				throw Error.ArgumentNull("formatter");
			}
			this._formatter = formatter;
			this.MediaType = mediaType;
		}

		/// <summary> The formatter chosen for serialization. </summary>
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x0000559A File Offset: 0x0000379A
		// (set) Token: 0x060000E4 RID: 228 RVA: 0x000055A2 File Offset: 0x000037A2
		public MediaTypeFormatter Formatter
		{
			get
			{
				return this._formatter;
			}
			set
			{
				if (value == null)
				{
					throw Error.ArgumentNull("value");
				}
				this._formatter = value;
			}
		}

		/// <summary> The media type that is associated with the formatter chosen for serialization. Can be null. </summary>
		// Token: 0x17000019 RID: 25
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x000055B9 File Offset: 0x000037B9
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x000055C1 File Offset: 0x000037C1
		public MediaTypeHeaderValue MediaType { get; set; }

		// Token: 0x0400003E RID: 62
		private MediaTypeFormatter _formatter;
	}
}
