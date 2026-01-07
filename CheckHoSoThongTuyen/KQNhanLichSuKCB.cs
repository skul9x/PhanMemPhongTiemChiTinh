using System;
using System.Collections.Generic;

namespace CheckHoSoThongTuyen
{
	// Token: 0x02000013 RID: 19
	public class KQNhanLichSuKCB
	{
		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00003DA4 File Offset: 0x00001FA4
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00003DBB File Offset: 0x00001FBB
		public string maKetQua { get; set; }

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00003DC4 File Offset: 0x00001FC4
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00003DDB File Offset: 0x00001FDB
		public List<LichSuKCB> dsLichSuKCB { get; set; }
	}
}
