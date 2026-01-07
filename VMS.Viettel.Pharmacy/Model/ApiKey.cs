using System;
using System.Runtime.Serialization;

namespace VMS.Viettel.Pharmacy.Model
{
	// Token: 0x02000005 RID: 5
	public class ApiKey
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002254 File Offset: 0x00000454
		// (set) Token: 0x06000010 RID: 16 RVA: 0x0000226B File Offset: 0x0000046B
		[DataMember]
		public string token { get; set; }

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00002274 File Offset: 0x00000474
		// (set) Token: 0x06000012 RID: 18 RVA: 0x0000228B File Offset: 0x0000048B
		[DataMember]
		public string token_type { get; set; }
	}
}
