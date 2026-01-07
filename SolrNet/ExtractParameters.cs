using System;
using System.Collections.Generic;
using System.IO;

namespace SolrNet
{
	// Token: 0x0200005E RID: 94
	public class ExtractParameters
	{
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00005864 File Offset: 0x00003A64
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x0000587B File Offset: 0x00003A7B
		public string Id { get; private set; }

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00005884 File Offset: 0x00003A84
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x0000589B File Offset: 0x00003A9B
		public string ResourceName { get; private set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x000058A4 File Offset: 0x00003AA4
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x000058BB File Offset: 0x00003ABB
		public bool AutoCommit { get; set; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x000058C4 File Offset: 0x00003AC4
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x000058DB File Offset: 0x00003ADB
		public bool ExtractOnly { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001AA RID: 426 RVA: 0x000058E4 File Offset: 0x00003AE4
		// (set) Token: 0x060001AB RID: 427 RVA: 0x000058FB File Offset: 0x00003AFB
		public ExtractFormat ExtractFormat { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00005904 File Offset: 0x00003B04
		// (set) Token: 0x060001AD RID: 429 RVA: 0x0000591B File Offset: 0x00003B1B
		public bool CaptureAttributes { get; set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00005924 File Offset: 0x00003B24
		// (set) Token: 0x060001AF RID: 431 RVA: 0x0000593B File Offset: 0x00003B3B
		public string Capture { get; set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00005944 File Offset: 0x00003B44
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x0000595B File Offset: 0x00003B5B
		public string Prefix { get; set; }

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00005964 File Offset: 0x00003B64
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x0000597B File Offset: 0x00003B7B
		public string DefaultField { get; set; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00005984 File Offset: 0x00003B84
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x0000599B File Offset: 0x00003B9B
		public IEnumerable<ExtractField> Fields { get; set; }

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x000059A4 File Offset: 0x00003BA4
		// (set) Token: 0x060001B7 RID: 439 RVA: 0x000059BB File Offset: 0x00003BBB
		public string XPath { get; set; }

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x000059C4 File Offset: 0x00003BC4
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x000059DB File Offset: 0x00003BDB
		public bool LowerNames { get; set; }

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001BA RID: 442 RVA: 0x000059E4 File Offset: 0x00003BE4
		// (set) Token: 0x060001BB RID: 443 RVA: 0x000059FB File Offset: 0x00003BFB
		public string StreamType { get; set; }

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001BC RID: 444 RVA: 0x00005A04 File Offset: 0x00003C04
		// (set) Token: 0x060001BD RID: 445 RVA: 0x00005A1B File Offset: 0x00003C1B
		public Stream Content { get; private set; }

		// Token: 0x060001BE RID: 446 RVA: 0x00005A24 File Offset: 0x00003C24
		public ExtractParameters(Stream content, string id, string resourceName)
		{
			this.Id = id;
			this.ResourceName = resourceName;
			this.Content = content;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00005A47 File Offset: 0x00003C47
		public ExtractParameters(FileStream content, string id)
		{
			this.Id = id;
			this.ResourceName = content.Name;
			this.Content = content;
		}
	}
}
