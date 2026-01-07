using System;
using System.ComponentModel;

namespace VNS.Properties
{
	// Token: 0x02000081 RID: 129
	public class KetNoiTienIchProperties1
	{
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x0001EB78 File Offset: 0x0001CD78
		// (set) Token: 0x060004D1 RID: 1233 RVA: 0x0001EB8F File Offset: 0x0001CD8F
		public DateTime TuNgay { get; set; }

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x0001EB98 File Offset: 0x0001CD98
		// (set) Token: 0x060004D3 RID: 1235 RVA: 0x0001EBAF File Offset: 0x0001CDAF
		public DateTime DenNgay { get; set; }

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0001EBB8 File Offset: 0x0001CDB8
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x0001EBCF File Offset: 0x0001CDCF
		public bool IsTuNgay { get; set; }

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0001EBD8 File Offset: 0x0001CDD8
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x0001EBEF File Offset: 0x0001CDEF
		public int WithSpliper { get; set; }

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0001EBF8 File Offset: 0x0001CDF8
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x0001EC0F File Offset: 0x0001CE0F
		public bool IsNhapLienTuc { get; set; }

		// Token: 0x060004DA RID: 1242 RVA: 0x0001EC18 File Offset: 0x0001CE18
		public KetNoiTienIchProperties1()
		{
			this.TuNgay = DateTime.Now;
			this.DenNgay = DateTime.Now;
			this.IsTuNgay = false;
			this.IsNhapLienTuc = false;
			this.WithSpliper = 400;
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x0001EC58 File Offset: 0x0001CE58
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x0001EC6F File Offset: 0x0001CE6F
		[ReadOnly(false)]
		[Browsable(true)]
		[DisplayName("UserName")]
		[Category("Cấu tên đăng nhập ")]
		[Description("Tên đăng nhập của user name khi đăng nhập login")]
		public string sUserName { get; set; }

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x0001EC78 File Offset: 0x0001CE78
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x0001EC8F File Offset: 0x0001CE8F
		[Browsable(true)]
		[DisplayName("Remember me")]
		[ReadOnly(false)]
		[Category("Cấu tên đăng nhập ")]
		[Description("Nhớ khi đăng nhập")]
		public bool IsRemember { get; set; }
	}
}
