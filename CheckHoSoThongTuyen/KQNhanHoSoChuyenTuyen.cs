using System;
using System.Runtime.Serialization;

namespace CheckHoSoThongTuyen
{
	// Token: 0x02000010 RID: 16
	[DataContract]
	public class KQNhanHoSoChuyenTuyen
	{
		// Token: 0x17000031 RID: 49
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00003BAC File Offset: 0x00001DAC
		// (set) Token: 0x0600007B RID: 123 RVA: 0x00003BC3 File Offset: 0x00001DC3
		public string maKetQua { get; set; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00003BCC File Offset: 0x00001DCC
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00003BE3 File Offset: 0x00001DE3
		public string fileHoSoChuyenTuyen { get; set; }
	}
}
