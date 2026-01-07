using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace CheckHoSoThongTuyen
{
	// Token: 0x0200001C RID: 28
	public class KQNhanDSGDDanhMucThang
	{
		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000240 RID: 576 RVA: 0x000057AC File Offset: 0x000039AC
		// (set) Token: 0x06000241 RID: 577 RVA: 0x000057C3 File Offset: 0x000039C3
		[DataMember]
		public string maKetQua { get; set; }

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000242 RID: 578 RVA: 0x000057CC File Offset: 0x000039CC
		// (set) Token: 0x06000243 RID: 579 RVA: 0x000057E3 File Offset: 0x000039E3
		[DataMember]
		public List<GDDanhMuc> dsGDDanhMuc { get; set; }
	}
}
