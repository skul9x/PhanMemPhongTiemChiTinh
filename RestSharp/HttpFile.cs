using System;
using System.IO;

namespace RestSharp
{
	// Token: 0x02000037 RID: 55
	public class HttpFile
	{
		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000A45C File Offset: 0x0000865C
		// (set) Token: 0x0600028C RID: 652 RVA: 0x0000A464 File Offset: 0x00008664
		public long ContentLength { get; set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0000A46D File Offset: 0x0000866D
		// (set) Token: 0x0600028E RID: 654 RVA: 0x0000A475 File Offset: 0x00008675
		public Action<Stream> Writer { get; set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600028F RID: 655 RVA: 0x0000A47E File Offset: 0x0000867E
		// (set) Token: 0x06000290 RID: 656 RVA: 0x0000A486 File Offset: 0x00008686
		public string FileName { get; set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000291 RID: 657 RVA: 0x0000A48F File Offset: 0x0000868F
		// (set) Token: 0x06000292 RID: 658 RVA: 0x0000A497 File Offset: 0x00008697
		public string ContentType { get; set; }

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000293 RID: 659 RVA: 0x0000A4A0 File Offset: 0x000086A0
		// (set) Token: 0x06000294 RID: 660 RVA: 0x0000A4A8 File Offset: 0x000086A8
		public string Name { get; set; }
	}
}
