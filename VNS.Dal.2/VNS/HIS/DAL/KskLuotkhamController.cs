using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000149 RID: 329
	[DataObject]
	public class KskLuotkhamController
	{
		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x06002C7C RID: 11388 RVA: 0x000A9644 File Offset: 0x000A7844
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

		// Token: 0x06002C7D RID: 11389 RVA: 0x000A96B4 File Offset: 0x000A78B4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KskLuotkhamCollection FetchAll()
		{
			KskLuotkhamCollection kskLuotkhamCollection = new KskLuotkhamCollection();
			Query query = new Query(KskLuotkham.Schema);
			kskLuotkhamCollection.LoadAndCloseReader(query.ExecuteReader());
			return kskLuotkhamCollection;
		}

		// Token: 0x06002C7E RID: 11390 RVA: 0x000A96E8 File Offset: 0x000A78E8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KskLuotkhamCollection FetchByID(object MaLuotkham)
		{
			return new KskLuotkhamCollection().Where("MaLuotkham", MaLuotkham).Load();
		}

		// Token: 0x06002C7F RID: 11391 RVA: 0x000A9714 File Offset: 0x000A7914
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KskLuotkhamCollection FetchByQuery(Query qry)
		{
			KskLuotkhamCollection kskLuotkhamCollection = new KskLuotkhamCollection();
			kskLuotkhamCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kskLuotkhamCollection;
		}

		// Token: 0x06002C80 RID: 11392 RVA: 0x000A973C File Offset: 0x000A793C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaLuotkham)
		{
			return ActiveRecord<KskLuotkham>.Delete(MaLuotkham) == 1;
		}

		// Token: 0x06002C81 RID: 11393 RVA: 0x000A9758 File Offset: 0x000A7958
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaLuotkham)
		{
			return ActiveRecord<KskLuotkham>.Destroy(MaLuotkham) == 1;
		}

		// Token: 0x06002C82 RID: 11394 RVA: 0x000A9774 File Offset: 0x000A7974
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLuotkham, long IdNhanVien, string MaDangKy, string SoLo, DateTime NgayNhap, DateTime? NgayKham, string NguoiKham, string BarCode, string ChanDoan, string ChieuCao, string CanNang, string Bmi, string Mach, string HuyetAp, string NoiKhoa, string TaiMuiHong, string Mat, string DaLieu, string KetLuan, int? SoKham, string BacSyThucHien, byte? TrangThai, DateTime? NgayNhanCls, string LoaiSk, string ChucVu, byte? IsBenhManTinh, byte? IsBenhHiemNgheo, string NguoiKetThuc, DateTime? NgayKetThuc, DateTime? NgayThanhToan, string NguoiThanhToan, decimal? TongTien, decimal? GiamGia, string MoTaThem, string GhiChu, string NhanXet, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string IpMayTao, string MacMayTao, string IpMaySua, string MacMaySua)
		{
			new KskLuotkham
			{
				MaLuotkham = MaLuotkham,
				IdNhanVien = IdNhanVien,
				MaDangKy = MaDangKy,
				SoLo = SoLo,
				NgayNhap = NgayNhap,
				NgayKham = NgayKham,
				NguoiKham = NguoiKham,
				BarCode = BarCode,
				ChanDoan = ChanDoan,
				ChieuCao = ChieuCao,
				CanNang = CanNang,
				Bmi = Bmi,
				Mach = Mach,
				HuyetAp = HuyetAp,
				NoiKhoa = NoiKhoa,
				TaiMuiHong = TaiMuiHong,
				Mat = Mat,
				DaLieu = DaLieu,
				KetLuan = KetLuan,
				SoKham = SoKham,
				BacSyThucHien = BacSyThucHien,
				TrangThai = TrangThai,
				NgayNhanCls = NgayNhanCls,
				LoaiSk = LoaiSk,
				ChucVu = ChucVu,
				IsBenhManTinh = IsBenhManTinh,
				IsBenhHiemNgheo = IsBenhHiemNgheo,
				NguoiKetThuc = NguoiKetThuc,
				NgayKetThuc = NgayKetThuc,
				NgayThanhToan = NgayThanhToan,
				NguoiThanhToan = NguoiThanhToan,
				TongTien = TongTien,
				GiamGia = GiamGia,
				MoTaThem = MoTaThem,
				GhiChu = GhiChu,
				NhanXet = NhanXet,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				IpMayTao = IpMayTao,
				MacMayTao = MacMayTao,
				IpMaySua = IpMaySua,
				MacMaySua = MacMaySua
			}.Save(this.UserName);
		}

		// Token: 0x06002C83 RID: 11395 RVA: 0x000A9920 File Offset: 0x000A7B20
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaLuotkham, long IdNhanVien, string MaDangKy, string SoLo, DateTime NgayNhap, DateTime? NgayKham, string NguoiKham, string BarCode, string ChanDoan, string ChieuCao, string CanNang, string Bmi, string Mach, string HuyetAp, string NoiKhoa, string TaiMuiHong, string Mat, string DaLieu, string KetLuan, int? SoKham, string BacSyThucHien, byte? TrangThai, DateTime? NgayNhanCls, string LoaiSk, string ChucVu, byte? IsBenhManTinh, byte? IsBenhHiemNgheo, string NguoiKetThuc, DateTime? NgayKetThuc, DateTime? NgayThanhToan, string NguoiThanhToan, decimal? TongTien, decimal? GiamGia, string MoTaThem, string GhiChu, string NhanXet, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string IpMayTao, string MacMayTao, string IpMaySua, string MacMaySua)
		{
			KskLuotkham kskLuotkham = new KskLuotkham();
			kskLuotkham.MarkOld();
			kskLuotkham.IsLoaded = true;
			kskLuotkham.MaLuotkham = MaLuotkham;
			kskLuotkham.IdNhanVien = IdNhanVien;
			kskLuotkham.MaDangKy = MaDangKy;
			kskLuotkham.SoLo = SoLo;
			kskLuotkham.NgayNhap = NgayNhap;
			kskLuotkham.NgayKham = NgayKham;
			kskLuotkham.NguoiKham = NguoiKham;
			kskLuotkham.BarCode = BarCode;
			kskLuotkham.ChanDoan = ChanDoan;
			kskLuotkham.ChieuCao = ChieuCao;
			kskLuotkham.CanNang = CanNang;
			kskLuotkham.Bmi = Bmi;
			kskLuotkham.Mach = Mach;
			kskLuotkham.HuyetAp = HuyetAp;
			kskLuotkham.NoiKhoa = NoiKhoa;
			kskLuotkham.TaiMuiHong = TaiMuiHong;
			kskLuotkham.Mat = Mat;
			kskLuotkham.DaLieu = DaLieu;
			kskLuotkham.KetLuan = KetLuan;
			kskLuotkham.SoKham = SoKham;
			kskLuotkham.BacSyThucHien = BacSyThucHien;
			kskLuotkham.TrangThai = TrangThai;
			kskLuotkham.NgayNhanCls = NgayNhanCls;
			kskLuotkham.LoaiSk = LoaiSk;
			kskLuotkham.ChucVu = ChucVu;
			kskLuotkham.IsBenhManTinh = IsBenhManTinh;
			kskLuotkham.IsBenhHiemNgheo = IsBenhHiemNgheo;
			kskLuotkham.NguoiKetThuc = NguoiKetThuc;
			kskLuotkham.NgayKetThuc = NgayKetThuc;
			kskLuotkham.NgayThanhToan = NgayThanhToan;
			kskLuotkham.NguoiThanhToan = NguoiThanhToan;
			kskLuotkham.TongTien = TongTien;
			kskLuotkham.GiamGia = GiamGia;
			kskLuotkham.MoTaThem = MoTaThem;
			kskLuotkham.GhiChu = GhiChu;
			kskLuotkham.NhanXet = NhanXet;
			kskLuotkham.NguoiTao = NguoiTao;
			kskLuotkham.NgayTao = NgayTao;
			kskLuotkham.NguoiSua = NguoiSua;
			kskLuotkham.NgaySua = NgaySua;
			kskLuotkham.IpMayTao = IpMayTao;
			kskLuotkham.MacMayTao = MacMayTao;
			kskLuotkham.IpMaySua = IpMaySua;
			kskLuotkham.MacMaySua = MacMaySua;
			kskLuotkham.Save(this.UserName);
		}

		// Token: 0x0400097A RID: 2426
		private KskLuotkham thisSchemaLoad = new KskLuotkham();

		// Token: 0x0400097B RID: 2427
		private string userName = string.Empty;
	}
}
