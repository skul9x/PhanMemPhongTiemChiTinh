using System;
using System.Collections.Generic;

namespace CheckHoSoThongTuyen
{
	// Token: 0x0200001F RID: 31
	public class KQNhanKQTiepNhanHS
	{
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000251 RID: 593 RVA: 0x000058A4 File Offset: 0x00003AA4
		// (set) Token: 0x06000252 RID: 594 RVA: 0x000058BB File Offset: 0x00003ABB
		public string maKetQua { get; set; }

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000253 RID: 595 RVA: 0x000058C4 File Offset: 0x00003AC4
		// (set) Token: 0x06000254 RID: 596 RVA: 0x000058DB File Offset: 0x00003ADB
		public List<KQGuiHosoNgay> dsKQGuiHosoNgay { get; set; }
	}
}
