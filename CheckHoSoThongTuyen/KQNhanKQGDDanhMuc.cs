using System;
using System.Runtime.Serialization;

namespace CheckHoSoThongTuyen
{
	// Token: 0x0200001E RID: 30
	[DataContract]
	public class KQNhanKQGDDanhMuc
	{
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000585C File Offset: 0x00003A5C
		// (set) Token: 0x0600024D RID: 589 RVA: 0x00005873 File Offset: 0x00003A73
		[DataMember]
		public string maKetQua { get; set; }

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000587C File Offset: 0x00003A7C
		// (set) Token: 0x0600024F RID: 591 RVA: 0x00005893 File Offset: 0x00003A93
		[DataMember]
		public string fileKQ { get; set; }
	}
}
