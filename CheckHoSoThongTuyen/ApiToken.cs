using System;
using System.Runtime.Serialization;

namespace CheckHoSoThongTuyen
{
	// Token: 0x02000005 RID: 5
	[DataContract]
	public class ApiToken
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00003554 File Offset: 0x00001754
		// (set) Token: 0x06000010 RID: 16 RVA: 0x0000356B File Offset: 0x0000176B
		[DataMember]
		public string username { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000011 RID: 17 RVA: 0x00003574 File Offset: 0x00001774
		// (set) Token: 0x06000012 RID: 18 RVA: 0x0000358B File Offset: 0x0000178B
		[DataMember]
		public string password { get; set; }
	}
}
