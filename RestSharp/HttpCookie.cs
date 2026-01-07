using System;

namespace RestSharp
{
	// Token: 0x02000036 RID: 54
	public class HttpCookie
	{
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000A366 File Offset: 0x00008566
		// (set) Token: 0x0600026F RID: 623 RVA: 0x0000A36E File Offset: 0x0000856E
		public string Comment { get; set; }

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x06000270 RID: 624 RVA: 0x0000A377 File Offset: 0x00008577
		// (set) Token: 0x06000271 RID: 625 RVA: 0x0000A37F File Offset: 0x0000857F
		public Uri CommentUri { get; set; }

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x06000272 RID: 626 RVA: 0x0000A388 File Offset: 0x00008588
		// (set) Token: 0x06000273 RID: 627 RVA: 0x0000A390 File Offset: 0x00008590
		public bool Discard { get; set; }

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000A399 File Offset: 0x00008599
		// (set) Token: 0x06000275 RID: 629 RVA: 0x0000A3A1 File Offset: 0x000085A1
		public string Domain { get; set; }

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x06000276 RID: 630 RVA: 0x0000A3AA File Offset: 0x000085AA
		// (set) Token: 0x06000277 RID: 631 RVA: 0x0000A3B2 File Offset: 0x000085B2
		public bool Expired { get; set; }

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x06000278 RID: 632 RVA: 0x0000A3BB File Offset: 0x000085BB
		// (set) Token: 0x06000279 RID: 633 RVA: 0x0000A3C3 File Offset: 0x000085C3
		public DateTime Expires { get; set; }

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x0600027A RID: 634 RVA: 0x0000A3CC File Offset: 0x000085CC
		// (set) Token: 0x0600027B RID: 635 RVA: 0x0000A3D4 File Offset: 0x000085D4
		public bool HttpOnly { get; set; }

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600027C RID: 636 RVA: 0x0000A3DD File Offset: 0x000085DD
		// (set) Token: 0x0600027D RID: 637 RVA: 0x0000A3E5 File Offset: 0x000085E5
		public string Name { get; set; }

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000A3EE File Offset: 0x000085EE
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000A3F6 File Offset: 0x000085F6
		public string Path { get; set; }

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000A3FF File Offset: 0x000085FF
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000A407 File Offset: 0x00008607
		public string Port { get; set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000A410 File Offset: 0x00008610
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000A418 File Offset: 0x00008618
		public bool Secure { get; set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000A421 File Offset: 0x00008621
		// (set) Token: 0x06000285 RID: 645 RVA: 0x0000A429 File Offset: 0x00008629
		public DateTime TimeStamp { get; set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000A432 File Offset: 0x00008632
		// (set) Token: 0x06000287 RID: 647 RVA: 0x0000A43A File Offset: 0x0000863A
		public string Value { get; set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000288 RID: 648 RVA: 0x0000A443 File Offset: 0x00008643
		// (set) Token: 0x06000289 RID: 649 RVA: 0x0000A44B File Offset: 0x0000864B
		public int Version { get; set; }
	}
}
