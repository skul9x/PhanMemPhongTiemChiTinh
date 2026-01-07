using System;
using System.Runtime.Serialization;

namespace VMS.Viettel.Pharmacy.Model
{
	// Token: 0x02000003 RID: 3
	[DataContract]
	public class DangNhap
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000021C4 File Offset: 0x000003C4
		// (set) Token: 0x06000006 RID: 6 RVA: 0x000021DB File Offset: 0x000003DB
		public string username { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000021E4 File Offset: 0x000003E4
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000021FB File Offset: 0x000003FB
		public string password { get; set; }
	}
}
