using System;
using System.Collections.Generic;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x02000028 RID: 40
	public class MoreLikeThisParameters
	{
		// Token: 0x06000086 RID: 134 RVA: 0x00003264 File Offset: 0x00001464
		public MoreLikeThisParameters(IEnumerable<string> fields)
		{
			this.fields = fields;
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00003278 File Offset: 0x00001478
		public IEnumerable<string> Fields
		{
			get
			{
				return this.fields;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00003290 File Offset: 0x00001490
		// (set) Token: 0x06000089 RID: 137 RVA: 0x000032A7 File Offset: 0x000014A7
		public int? MinTermFreq { get; set; }

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600008A RID: 138 RVA: 0x000032B0 File Offset: 0x000014B0
		// (set) Token: 0x0600008B RID: 139 RVA: 0x000032C7 File Offset: 0x000014C7
		public int? MinDocFreq { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600008C RID: 140 RVA: 0x000032D0 File Offset: 0x000014D0
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000032E7 File Offset: 0x000014E7
		public int? MinWordLength { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600008E RID: 142 RVA: 0x000032F0 File Offset: 0x000014F0
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00003307 File Offset: 0x00001507
		public int? MaxWordLength { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00003310 File Offset: 0x00001510
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00003327 File Offset: 0x00001527
		public int? MaxQueryTerms { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00003330 File Offset: 0x00001530
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00003347 File Offset: 0x00001547
		public int? MaxTokens { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00003350 File Offset: 0x00001550
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00003367 File Offset: 0x00001567
		public bool? Boost { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00003370 File Offset: 0x00001570
		// (set) Token: 0x06000097 RID: 151 RVA: 0x00003387 File Offset: 0x00001587
		public ICollection<string> QueryFields { get; set; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00003390 File Offset: 0x00001590
		// (set) Token: 0x06000099 RID: 153 RVA: 0x000033A7 File Offset: 0x000015A7
		public int? Count { get; set; }

		// Token: 0x0400003C RID: 60
		private readonly IEnumerable<string> fields;
	}
}
