using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000145 RID: 325
	[DataObject]
	public class KskKhachhangDangkyController
	{
		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x06002BB9 RID: 11193 RVA: 0x000A6450 File Offset: 0x000A4650
		protected string UserName
		{
			get
			{
				if (this.userName.Length == 0)
				{
					if (HttpContext.Current != null)
					{
						this.userName = HttpContext.Current.User.Identity.Name;
					}
					else
					{
						this.userName = Thread.CurrentPrincipal.Identity.Name;
					}
				}
				return this.userName;
			}
		}

		// Token: 0x06002BBA RID: 11194 RVA: 0x000A64C0 File Offset: 0x000A46C0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KskKhachhangDangkyCollection FetchAll()
		{
			KskKhachhangDangkyCollection kskKhachhangDangkyCollection = new KskKhachhangDangkyCollection();
			Query query = new Query(KskKhachhangDangky.Schema);
			kskKhachhangDangkyCollection.LoadAndCloseReader(query.ExecuteReader());
			return kskKhachhangDangkyCollection;
		}

		// Token: 0x06002BBB RID: 11195 RVA: 0x000A64F4 File Offset: 0x000A46F4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KskKhachhangDangkyCollection FetchByID(object MaDangKy)
		{
			return new KskKhachhangDangkyCollection().Where("MaDangKy", MaDangKy).Load();
		}

		// Token: 0x06002BBC RID: 11196 RVA: 0x000A6520 File Offset: 0x000A4720
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KskKhachhangDangkyCollection FetchByQuery(Query qry)
		{
			KskKhachhangDangkyCollection kskKhachhangDangkyCollection = new KskKhachhangDangkyCollection();
			kskKhachhangDangkyCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kskKhachhangDangkyCollection;
		}

		// Token: 0x06002BBD RID: 11197 RVA: 0x000A6548 File Offset: 0x000A4748
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaDangKy)
		{
			return ActiveRecord<KskKhachhangDangky>.Delete(MaDangKy) == 1;
		}

		// Token: 0x06002BBE RID: 11198 RVA: 0x000A6564 File Offset: 0x000A4764
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaDangKy)
		{
			return ActiveRecord<KskKhachhangDangky>.Destroy(MaDangKy) == 1;
		}

		// Token: 0x06002BBF RID: 11199 RVA: 0x000A6580 File Offset: 0x000A4780
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDangKy, long IdKhachHang, string SoLo, string NgayDangKy, string NguoiDangKy, string SoHopDong, int? SoLuongMau, byte? TrangThai, DateTime? NgayThanhToan, decimal? TongTien, decimal? TongGiamGia, decimal? SoTienTamUng, decimal? SoTienConLai, string NguoiTiepDon, DateTime? NgayHenTraKQ, DateTime? NgayKetThucHD, byte? Locked, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new KskKhachhangDangky
			{
				MaDangKy = MaDangKy,
				IdKhachHang = IdKhachHang,
				SoLo = SoLo,
				NgayDangKy = NgayDangKy,
				NguoiDangKy = NguoiDangKy,
				SoHopDong = SoHopDong,
				SoLuongMau = SoLuongMau,
				TrangThai = TrangThai,
				NgayThanhToan = NgayThanhToan,
				TongTien = TongTien,
				TongGiamGia = TongGiamGia,
				SoTienTamUng = SoTienTamUng,
				SoTienConLai = SoTienConLai,
				NguoiTiepDon = NguoiTiepDon,
				NgayHenTraKQ = NgayHenTraKQ,
				NgayKetThucHD = NgayKetThucHD,
				Locked = Locked,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x06002BC0 RID: 11200 RVA: 0x000A665C File Offset: 0x000A485C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaDangKy, long IdKhachHang, string SoLo, string NgayDangKy, string NguoiDangKy, string SoHopDong, int? SoLuongMau, byte? TrangThai, DateTime? NgayThanhToan, decimal? TongTien, decimal? TongGiamGia, decimal? SoTienTamUng, decimal? SoTienConLai, string NguoiTiepDon, DateTime? NgayHenTraKQ, DateTime? NgayKetThucHD, byte? Locked, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			KskKhachhangDangky kskKhachhangDangky = new KskKhachhangDangky();
			kskKhachhangDangky.MarkOld();
			kskKhachhangDangky.IsLoaded = true;
			kskKhachhangDangky.MaDangKy = MaDangKy;
			kskKhachhangDangky.IdKhachHang = IdKhachHang;
			kskKhachhangDangky.SoLo = SoLo;
			kskKhachhangDangky.NgayDangKy = NgayDangKy;
			kskKhachhangDangky.NguoiDangKy = NguoiDangKy;
			kskKhachhangDangky.SoHopDong = SoHopDong;
			kskKhachhangDangky.SoLuongMau = SoLuongMau;
			kskKhachhangDangky.TrangThai = TrangThai;
			kskKhachhangDangky.NgayThanhToan = NgayThanhToan;
			kskKhachhangDangky.TongTien = TongTien;
			kskKhachhangDangky.TongGiamGia = TongGiamGia;
			kskKhachhangDangky.SoTienTamUng = SoTienTamUng;
			kskKhachhangDangky.SoTienConLai = SoTienConLai;
			kskKhachhangDangky.NguoiTiepDon = NguoiTiepDon;
			kskKhachhangDangky.NgayHenTraKQ = NgayHenTraKQ;
			kskKhachhangDangky.NgayKetThucHD = NgayKetThucHD;
			kskKhachhangDangky.Locked = Locked;
			kskKhachhangDangky.NguoiTao = NguoiTao;
			kskKhachhangDangky.NgayTao = NgayTao;
			kskKhachhangDangky.NguoiSua = NguoiSua;
			kskKhachhangDangky.NgaySua = NgaySua;
			kskKhachhangDangky.Save(this.UserName);
		}

		// Token: 0x0400094C RID: 2380
		private KskKhachhangDangky thisSchemaLoad = new KskKhachhangDangky();

		// Token: 0x0400094D RID: 2381
		private string userName = string.Empty;
	}
}
