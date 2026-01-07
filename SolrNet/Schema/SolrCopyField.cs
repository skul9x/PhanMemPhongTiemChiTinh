using System;

namespace SolrNet.Schema
{
	// Token: 0x0200011E RID: 286
	public class SolrCopyField
	{
		// Token: 0x060005D3 RID: 1491 RVA: 0x00015640 File Offset: 0x00013840
		public SolrCopyField(string source, string destination)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (destination == null)
			{
				throw new ArgumentNullException("destination");
			}
			this.Source = source;
			this.Destination = destination;
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060005D4 RID: 1492 RVA: 0x00015694 File Offset: 0x00013894
		// (set) Token: 0x060005D5 RID: 1493 RVA: 0x000156AB File Offset: 0x000138AB
		public string Source { get; private set; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060005D6 RID: 1494 RVA: 0x000156B4 File Offset: 0x000138B4
		// (set) Token: 0x060005D7 RID: 1495 RVA: 0x000156CB File Offset: 0x000138CB
		public string Destination { get; private set; }
	}
}
