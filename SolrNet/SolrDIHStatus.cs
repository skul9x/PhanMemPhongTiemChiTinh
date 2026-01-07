using System;

namespace SolrNet
{
	// Token: 0x0200009F RID: 159
	public class SolrDIHStatus
	{
		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000367 RID: 871 RVA: 0x0000B2C0 File Offset: 0x000094C0
		// (set) Token: 0x06000368 RID: 872 RVA: 0x0000B2D7 File Offset: 0x000094D7
		public DIHStatus Status { get; set; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000369 RID: 873 RVA: 0x0000B2E0 File Offset: 0x000094E0
		// (set) Token: 0x0600036A RID: 874 RVA: 0x0000B2F7 File Offset: 0x000094F7
		public string ImportResponse { get; set; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x0600036B RID: 875 RVA: 0x0000B300 File Offset: 0x00009500
		// (set) Token: 0x0600036C RID: 876 RVA: 0x0000B317 File Offset: 0x00009517
		public TimeSpan TimeElapsed { get; set; }

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x0600036D RID: 877 RVA: 0x0000B320 File Offset: 0x00009520
		// (set) Token: 0x0600036E RID: 878 RVA: 0x0000B337 File Offset: 0x00009537
		public int TotalRequestToDataSource { get; set; }

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600036F RID: 879 RVA: 0x0000B340 File Offset: 0x00009540
		// (set) Token: 0x06000370 RID: 880 RVA: 0x0000B357 File Offset: 0x00009557
		public int TotalRowsFetched { get; set; }

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0000B360 File Offset: 0x00009560
		// (set) Token: 0x06000372 RID: 882 RVA: 0x0000B377 File Offset: 0x00009577
		public int TotalDocumentsProcessed { get; set; }

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0000B380 File Offset: 0x00009580
		// (set) Token: 0x06000374 RID: 884 RVA: 0x0000B397 File Offset: 0x00009597
		public int TotalDocumentsSkipped { get; set; }

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000375 RID: 885 RVA: 0x0000B3A0 File Offset: 0x000095A0
		// (set) Token: 0x06000376 RID: 886 RVA: 0x0000B3B7 File Offset: 0x000095B7
		public int TotalDocumentsFailed { get; set; }

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000377 RID: 887 RVA: 0x0000B3C0 File Offset: 0x000095C0
		// (set) Token: 0x06000378 RID: 888 RVA: 0x0000B3D7 File Offset: 0x000095D7
		public DateTime FullDumpStarted { get; set; }

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000379 RID: 889 RVA: 0x0000B3E0 File Offset: 0x000095E0
		// (set) Token: 0x0600037A RID: 890 RVA: 0x0000B3F7 File Offset: 0x000095F7
		public string Summary { get; set; }

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600037B RID: 891 RVA: 0x0000B400 File Offset: 0x00009600
		// (set) Token: 0x0600037C RID: 892 RVA: 0x0000B417 File Offset: 0x00009617
		public DateTime Committed { get; set; }

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600037D RID: 893 RVA: 0x0000B420 File Offset: 0x00009620
		// (set) Token: 0x0600037E RID: 894 RVA: 0x0000B437 File Offset: 0x00009637
		public DateTime Optimized { get; set; }

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600037F RID: 895 RVA: 0x0000B440 File Offset: 0x00009640
		// (set) Token: 0x06000380 RID: 896 RVA: 0x0000B457 File Offset: 0x00009657
		public TimeSpan TimeTaken { get; set; }
	}
}
