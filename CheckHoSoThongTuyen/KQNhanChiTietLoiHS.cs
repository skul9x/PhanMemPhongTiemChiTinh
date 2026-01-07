using System;
using System.Collections.Generic;

namespace CheckHoSoThongTuyen
{
	// Token: 0x02000023 RID: 35
	public class KQNhanChiTietLoiHS
	{
		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00005A44 File Offset: 0x00003C44
		// (set) Token: 0x0600026E RID: 622 RVA: 0x00005A5B File Offset: 0x00003C5B
		public string maKetQua { get; set; }

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00005A64 File Offset: 0x00003C64
		// (set) Token: 0x06000270 RID: 624 RVA: 0x00005A7B File Offset: 0x00003C7B
		public List<ChiTietLoiHS> dsLoi { get; set; }
	}
}
