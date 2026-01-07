using System;
using System.Collections.Generic;
using System.Linq;

namespace SolrNet.Impl
{
	// Token: 0x0200003C RID: 60
	public abstract class DebugResults
	{
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00003AA0 File Offset: 0x00001CA0
		public TimingResults Timing
		{
			get
			{
				return this.timing;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00003AB8 File Offset: 0x00001CB8
		public IDictionary<string, string> Explanation
		{
			get
			{
				return this.explanation;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00003AD0 File Offset: 0x00001CD0
		public string ParsedQuery
		{
			get
			{
				return this.parsedQuery;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000FD RID: 253 RVA: 0x00003AE8 File Offset: 0x00001CE8
		public string ParsedQueryString
		{
			get
			{
				return this.parsedQueryString;
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00003B00 File Offset: 0x00001D00
		private DebugResults(TimingResults timing, string parsedQuery, string parsedQueryString, IDictionary<string, string> explanation)
		{
			this.timing = timing;
			this.parsedQuery = parsedQuery;
			this.parsedQueryString = parsedQueryString;
			this.explanation = explanation;
		}

		// Token: 0x04000079 RID: 121
		private readonly TimingResults timing;

		// Token: 0x0400007A RID: 122
		private readonly string parsedQuery;

		// Token: 0x0400007B RID: 123
		private readonly string parsedQueryString;

		// Token: 0x0400007C RID: 124
		private readonly IDictionary<string, string> explanation;

		// Token: 0x0200003D RID: 61
		public sealed class PlainDebugResults : DebugResults
		{
			// Token: 0x060000FF RID: 255 RVA: 0x00003B28 File Offset: 0x00001D28
			public PlainDebugResults(TimingResults timing, string parsedQuery, string parsedQueryString, IDictionary<string, string> explanation) : base(timing, parsedQuery, parsedQueryString, explanation)
			{
			}
		}

		// Token: 0x0200003E RID: 62
		public sealed class StructuredDebugResults : DebugResults
		{
			// Token: 0x17000050 RID: 80
			// (get) Token: 0x06000100 RID: 256 RVA: 0x00003B38 File Offset: 0x00001D38
			public IDictionary<string, ExplanationModel> ExplanationStructured
			{
				get
				{
					return this.structuredExplanation;
				}
			}

			// Token: 0x06000101 RID: 257 RVA: 0x00003B88 File Offset: 0x00001D88
			public StructuredDebugResults(TimingResults timing, string parsedQuery, string parsedQueryString, IDictionary<string, ExplanationModel> structuredExplanation) : base(timing, parsedQuery, parsedQueryString, structuredExplanation.ToDictionary((KeyValuePair<string, ExplanationModel> x) => x.Key, (KeyValuePair<string, ExplanationModel> y) => y.Value.ToString()))
			{
				this.structuredExplanation = structuredExplanation;
			}

			// Token: 0x0400007D RID: 125
			private readonly IDictionary<string, ExplanationModel> structuredExplanation;
		}
	}
}
