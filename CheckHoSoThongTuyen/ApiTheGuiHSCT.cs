using System;
using System.Runtime.Serialization;

namespace CheckHoSoThongTuyen
{
	// Token: 0x02000011 RID: 17
	[DataContract]
	public class ApiTheGuiHSCT
	{
		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600007F RID: 127 RVA: 0x00003BF4 File Offset: 0x00001DF4
		// (set) Token: 0x06000080 RID: 128 RVA: 0x00003C0B File Offset: 0x00001E0B
		[DataMember]
		public string ma_the { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000081 RID: 129 RVA: 0x00003C14 File Offset: 0x00001E14
		// (set) Token: 0x06000082 RID: 130 RVA: 0x00003C2B File Offset: 0x00001E2B
		[DataMember]
		public string ho_ten { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000083 RID: 131 RVA: 0x00003C34 File Offset: 0x00001E34
		// (set) Token: 0x06000084 RID: 132 RVA: 0x00003C4B File Offset: 0x00001E4B
		[DataMember]
		public string ngay_sinh { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000085 RID: 133 RVA: 0x00003C54 File Offset: 0x00001E54
		// (set) Token: 0x06000086 RID: 134 RVA: 0x00003C6B File Offset: 0x00001E6B
		[DataMember]
		public short gioi_tinh { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000087 RID: 135 RVA: 0x00003C74 File Offset: 0x00001E74
		// (set) Token: 0x06000088 RID: 136 RVA: 0x00003C8B File Offset: 0x00001E8B
		[DataMember]
		public string cskcb_di { get; set; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00003C94 File Offset: 0x00001E94
		// (set) Token: 0x0600008A RID: 138 RVA: 0x00003CAB File Offset: 0x00001EAB
		[DataMember]
		public string cskcb_den { get; set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00003CB4 File Offset: 0x00001EB4
		// (set) Token: 0x0600008C RID: 140 RVA: 0x00003CCB File Offset: 0x00001ECB
		[DataMember]
		public byte[] fileHS { get; set; }
	}
}
