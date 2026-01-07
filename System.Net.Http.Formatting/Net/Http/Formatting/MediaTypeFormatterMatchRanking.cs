using System;

namespace System.Net.Http.Formatting
{
	/// <summary> Contains information about the degree to which a <see cref="T:System.Net.Http.Formatting.MediaTypeFormatter" /> matches the   explicit or implicit preferences found in an incoming request. </summary>
	// Token: 0x02000042 RID: 66
	public enum MediaTypeFormatterMatchRanking
	{
		/// <summary> No match was found </summary>
		// Token: 0x040000A7 RID: 167
		None,
		/// <summary> Matched on a type, meaning that the formatter is able to serialize the type.</summary>
		// Token: 0x040000A8 RID: 168
		MatchOnCanWriteType,
		/// <summary>Matched on an explicit literal accept header, such as “application/json”.</summary>
		// Token: 0x040000A9 RID: 169
		MatchOnRequestAcceptHeaderLiteral,
		/// <summary>Matched on an explicit subtype range in an Accept header, such as “application/*”.</summary>
		// Token: 0x040000AA RID: 170
		MatchOnRequestAcceptHeaderSubtypeMediaRange,
		/// <summary>Matched on an explicit “*/*” range in the Accept header.</summary>
		// Token: 0x040000AB RID: 171
		MatchOnRequestAcceptHeaderAllMediaRange,
		/// <summary> Matched on <see cref="T:System.Net.Http.HttpRequestMessage" /> after having applied the various <see cref="T:System.Net.Http.Formatting.MediaTypeMapping" />s. </summary>
		// Token: 0x040000AC RID: 172
		MatchOnRequestWithMediaTypeMapping,
		/// <summary> Matched on the media type of the entity body in the HTTP request message.</summary>
		// Token: 0x040000AD RID: 173
		MatchOnRequestMediaType
	}
}
