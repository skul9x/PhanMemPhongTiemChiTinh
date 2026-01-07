using System;
using System.Collections.Generic;

namespace SolrNet.Commands.Parameters
{
	// Token: 0x020000F5 RID: 245
	public class HighlightingParameters
	{
		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x000125E0 File Offset: 0x000107E0
		// (set) Token: 0x060004EB RID: 1259 RVA: 0x000125F7 File Offset: 0x000107F7
		public ICollection<string> Fields { get; set; }

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x00012600 File Offset: 0x00010800
		// (set) Token: 0x060004ED RID: 1261 RVA: 0x00012617 File Offset: 0x00010817
		public int? Snippets { get; set; }

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00012620 File Offset: 0x00010820
		// (set) Token: 0x060004EF RID: 1263 RVA: 0x00012637 File Offset: 0x00010837
		public int? Fragsize { get; set; }

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00012640 File Offset: 0x00010840
		// (set) Token: 0x060004F1 RID: 1265 RVA: 0x00012657 File Offset: 0x00010857
		public bool? RequireFieldMatch { get; set; }

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00012660 File Offset: 0x00010860
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x00012677 File Offset: 0x00010877
		public string AlternateField { get; set; }

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00012680 File Offset: 0x00010880
		// (set) Token: 0x060004F5 RID: 1269 RVA: 0x00012697 File Offset: 0x00010897
		public string BeforeTerm { get; set; }

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x000126A0 File Offset: 0x000108A0
		// (set) Token: 0x060004F7 RID: 1271 RVA: 0x000126B7 File Offset: 0x000108B7
		public string AfterTerm { get; set; }

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x060004F8 RID: 1272 RVA: 0x000126C0 File Offset: 0x000108C0
		// (set) Token: 0x060004F9 RID: 1273 RVA: 0x000126D7 File Offset: 0x000108D7
		public ISolrQuery Query { get; set; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x060004FA RID: 1274 RVA: 0x000126E0 File Offset: 0x000108E0
		// (set) Token: 0x060004FB RID: 1275 RVA: 0x000126F7 File Offset: 0x000108F7
		public double? RegexSlop { get; set; }

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x060004FC RID: 1276 RVA: 0x00012700 File Offset: 0x00010900
		// (set) Token: 0x060004FD RID: 1277 RVA: 0x00012717 File Offset: 0x00010917
		public string RegexPattern { get; set; }

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x00012720 File Offset: 0x00010920
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x00012737 File Offset: 0x00010937
		public int? RegexMaxAnalyzedChars { get; set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x00012740 File Offset: 0x00010940
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x00012757 File Offset: 0x00010957
		public bool? MergeContiguous { get; set; }

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x00012760 File Offset: 0x00010960
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x00012777 File Offset: 0x00010977
		public bool? UsePhraseHighlighter { get; set; }

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x00012780 File Offset: 0x00010980
		// (set) Token: 0x06000505 RID: 1285 RVA: 0x00012797 File Offset: 0x00010997
		public bool? UseFastVectorHighlighter { get; set; }

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x000127A0 File Offset: 0x000109A0
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x000127B7 File Offset: 0x000109B7
		public bool? HighlightMultiTerm { get; set; }

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x000127C0 File Offset: 0x000109C0
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x000127D7 File Offset: 0x000109D7
		public int? MaxAnalyzedChars { get; set; }

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x000127E0 File Offset: 0x000109E0
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x000127F7 File Offset: 0x000109F7
		public int? MaxAlternateFieldLength { get; set; }

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x00012800 File Offset: 0x00010A00
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x00012817 File Offset: 0x00010A17
		public SolrHighlightFragmenter? Fragmenter { get; set; }
	}
}
