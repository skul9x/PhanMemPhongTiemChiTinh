using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000095 RID: 149
	[DataObject]
	public class KcbChidinhclsChitietController
	{
		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x060011E5 RID: 4581 RVA: 0x000421EC File Offset: 0x000403EC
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

		// Token: 0x060011E6 RID: 4582 RVA: 0x0004225C File Offset: 0x0004045C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbChidinhclsChitietCollection FetchAll()
		{
			KcbChidinhclsChitietCollection kcbChidinhclsChitietCollection = new KcbChidinhclsChitietCollection();
			Query query = new Query(KcbChidinhclsChitiet.Schema);
			kcbChidinhclsChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbChidinhclsChitietCollection;
		}

		// Token: 0x060011E7 RID: 4583 RVA: 0x00042290 File Offset: 0x00040490
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbChidinhclsChitietCollection FetchByID(object IdChitietchidinh)
		{
			return new KcbChidinhclsChitietCollection().Where("id_chitietchidinh", IdChitietchidinh).Load();
		}

		// Token: 0x060011E8 RID: 4584 RVA: 0x000422BC File Offset: 0x000404BC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbChidinhclsChitietCollection FetchByQuery(Query qry)
		{
			KcbChidinhclsChitietCollection kcbChidinhclsChitietCollection = new KcbChidinhclsChitietCollection();
			kcbChidinhclsChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbChidinhclsChitietCollection;
		}

		// Token: 0x060011E9 RID: 4585 RVA: 0x000422E4 File Offset: 0x000404E4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitietchidinh)
		{
			return ActiveRecord<KcbChidinhclsChitiet>.Delete(IdChitietchidinh) == 1;
		}

		// Token: 0x060011EA RID: 4586 RVA: 0x00042300 File Offset: 0x00040500
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitietchidinh)
		{
			return ActiveRecord<KcbChidinhclsChitiet>.Destroy(IdChitietchidinh) == 1;
		}

		// Token: 0x060011EB RID: 4587 RVA: 0x0004231C File Offset: 0x0004051C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long? IdKham, long IdChidinh, long? IdChidinhChuyengoi, short? IdDichvu, int IdChitietdichvu, decimal? PtramBhytGoc, decimal? PtramBhyt, decimal GiaDanhmuc, string MadoituongGia, decimal? DonGia, decimal? PhuThu, string NguoiTao, byte? IdLoaichidinh, DateTime? NgayTao, DateTime? NgaySua, string NguoiSua, byte? TrangthaiThanhtoan, DateTime? NgayThanhtoan, byte? TrangthaiHuy, byte? TuTuc, byte? LoaiChietkhau, short? IdDoituongKcb, long? IdBenhnhan, string MaLuotkham, int? SoLuong, byte? TrangThai, byte? TrangthaiBhyt, byte HienthiBaocao, decimal? BhytChitra, decimal? BnhanChitra, long? IdThanhtoan, short? IdKhoaThuchien, short? IdPhongThuchien, decimal? TileChietkhau, decimal? TienChietkhau, string KieuChietkhau, int? IdGoi, byte? TrongGoi, short? IdBacsiThuchien, string NguoiThuchien, DateTime? NgayThuchien, string ImgPath1, string ImgPath2, string ImgPath3, string ImgPath4, byte? FTPImage, string KetQua, byte? ChidinhGoidichvu, byte? NguonThanhtoan, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, short? ChitieuPhantich, string MahoaMau, byte? MauUutien, DateTime? NgayhenTrakq, short? ThetichkhoiluongMau, string TinhtrangMau)
		{
			new KcbChidinhclsChitiet
			{
				IdKham = IdKham,
				IdChidinh = IdChidinh,
				IdChidinhChuyengoi = IdChidinhChuyengoi,
				IdDichvu = IdDichvu,
				IdChitietdichvu = IdChitietdichvu,
				PtramBhytGoc = PtramBhytGoc,
				PtramBhyt = PtramBhyt,
				GiaDanhmuc = GiaDanhmuc,
				MadoituongGia = MadoituongGia,
				DonGia = DonGia,
				PhuThu = PhuThu,
				NguoiTao = NguoiTao,
				IdLoaichidinh = IdLoaichidinh,
				NgayTao = NgayTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				TrangthaiThanhtoan = TrangthaiThanhtoan,
				NgayThanhtoan = NgayThanhtoan,
				TrangthaiHuy = TrangthaiHuy,
				TuTuc = TuTuc,
				LoaiChietkhau = LoaiChietkhau,
				IdDoituongKcb = IdDoituongKcb,
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				SoLuong = SoLuong,
				TrangThai = TrangThai,
				TrangthaiBhyt = TrangthaiBhyt,
				HienthiBaocao = HienthiBaocao,
				BhytChitra = BhytChitra,
				BnhanChitra = BnhanChitra,
				IdThanhtoan = IdThanhtoan,
				IdKhoaThuchien = IdKhoaThuchien,
				IdPhongThuchien = IdPhongThuchien,
				TileChietkhau = TileChietkhau,
				TienChietkhau = TienChietkhau,
				KieuChietkhau = KieuChietkhau,
				IdGoi = IdGoi,
				TrongGoi = TrongGoi,
				IdBacsiThuchien = IdBacsiThuchien,
				NguoiThuchien = NguoiThuchien,
				NgayThuchien = NgayThuchien,
				ImgPath1 = ImgPath1,
				ImgPath2 = ImgPath2,
				ImgPath3 = ImgPath3,
				ImgPath4 = ImgPath4,
				FTPImage = FTPImage,
				KetQua = KetQua,
				ChidinhGoidichvu = ChidinhGoidichvu,
				NguonThanhtoan = NguonThanhtoan,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua,
				TenMaytao = TenMaytao,
				TenMaysua = TenMaysua,
				ChitieuPhantich = ChitieuPhantich,
				MahoaMau = MahoaMau,
				MauUutien = MauUutien,
				NgayhenTrakq = NgayhenTrakq,
				ThetichkhoiluongMau = ThetichkhoiluongMau,
				TinhtrangMau = TinhtrangMau
			}.Save(this.UserName);
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x00042550 File Offset: 0x00040750
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdChitietchidinh, long? IdKham, long IdChidinh, long? IdChidinhChuyengoi, short? IdDichvu, int IdChitietdichvu, decimal? PtramBhytGoc, decimal? PtramBhyt, decimal GiaDanhmuc, string MadoituongGia, decimal? DonGia, decimal? PhuThu, string NguoiTao, byte? IdLoaichidinh, DateTime? NgayTao, DateTime? NgaySua, string NguoiSua, byte? TrangthaiThanhtoan, DateTime? NgayThanhtoan, byte? TrangthaiHuy, byte? TuTuc, byte? LoaiChietkhau, short? IdDoituongKcb, long? IdBenhnhan, string MaLuotkham, int? SoLuong, byte? TrangThai, byte? TrangthaiBhyt, byte HienthiBaocao, decimal? BhytChitra, decimal? BnhanChitra, long? IdThanhtoan, short? IdKhoaThuchien, short? IdPhongThuchien, decimal? TileChietkhau, decimal? TienChietkhau, string KieuChietkhau, int? IdGoi, byte? TrongGoi, short? IdBacsiThuchien, string NguoiThuchien, DateTime? NgayThuchien, string ImgPath1, string ImgPath2, string ImgPath3, string ImgPath4, byte? FTPImage, string KetQua, byte? ChidinhGoidichvu, byte? NguonThanhtoan, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, short? ChitieuPhantich, string MahoaMau, byte? MauUutien, DateTime? NgayhenTrakq, short? ThetichkhoiluongMau, string TinhtrangMau)
		{
			KcbChidinhclsChitiet kcbChidinhclsChitiet = new KcbChidinhclsChitiet();
			kcbChidinhclsChitiet.MarkOld();
			kcbChidinhclsChitiet.IsLoaded = true;
			kcbChidinhclsChitiet.IdChitietchidinh = IdChitietchidinh;
			kcbChidinhclsChitiet.IdKham = IdKham;
			kcbChidinhclsChitiet.IdChidinh = IdChidinh;
			kcbChidinhclsChitiet.IdChidinhChuyengoi = IdChidinhChuyengoi;
			kcbChidinhclsChitiet.IdDichvu = IdDichvu;
			kcbChidinhclsChitiet.IdChitietdichvu = IdChitietdichvu;
			kcbChidinhclsChitiet.PtramBhytGoc = PtramBhytGoc;
			kcbChidinhclsChitiet.PtramBhyt = PtramBhyt;
			kcbChidinhclsChitiet.GiaDanhmuc = GiaDanhmuc;
			kcbChidinhclsChitiet.MadoituongGia = MadoituongGia;
			kcbChidinhclsChitiet.DonGia = DonGia;
			kcbChidinhclsChitiet.PhuThu = PhuThu;
			kcbChidinhclsChitiet.NguoiTao = NguoiTao;
			kcbChidinhclsChitiet.IdLoaichidinh = IdLoaichidinh;
			kcbChidinhclsChitiet.NgayTao = NgayTao;
			kcbChidinhclsChitiet.NgaySua = NgaySua;
			kcbChidinhclsChitiet.NguoiSua = NguoiSua;
			kcbChidinhclsChitiet.TrangthaiThanhtoan = TrangthaiThanhtoan;
			kcbChidinhclsChitiet.NgayThanhtoan = NgayThanhtoan;
			kcbChidinhclsChitiet.TrangthaiHuy = TrangthaiHuy;
			kcbChidinhclsChitiet.TuTuc = TuTuc;
			kcbChidinhclsChitiet.LoaiChietkhau = LoaiChietkhau;
			kcbChidinhclsChitiet.IdDoituongKcb = IdDoituongKcb;
			kcbChidinhclsChitiet.IdBenhnhan = IdBenhnhan;
			kcbChidinhclsChitiet.MaLuotkham = MaLuotkham;
			kcbChidinhclsChitiet.SoLuong = SoLuong;
			kcbChidinhclsChitiet.TrangThai = TrangThai;
			kcbChidinhclsChitiet.TrangthaiBhyt = TrangthaiBhyt;
			kcbChidinhclsChitiet.HienthiBaocao = HienthiBaocao;
			kcbChidinhclsChitiet.BhytChitra = BhytChitra;
			kcbChidinhclsChitiet.BnhanChitra = BnhanChitra;
			kcbChidinhclsChitiet.IdThanhtoan = IdThanhtoan;
			kcbChidinhclsChitiet.IdKhoaThuchien = IdKhoaThuchien;
			kcbChidinhclsChitiet.IdPhongThuchien = IdPhongThuchien;
			kcbChidinhclsChitiet.TileChietkhau = TileChietkhau;
			kcbChidinhclsChitiet.TienChietkhau = TienChietkhau;
			kcbChidinhclsChitiet.KieuChietkhau = KieuChietkhau;
			kcbChidinhclsChitiet.IdGoi = IdGoi;
			kcbChidinhclsChitiet.TrongGoi = TrongGoi;
			kcbChidinhclsChitiet.IdBacsiThuchien = IdBacsiThuchien;
			kcbChidinhclsChitiet.NguoiThuchien = NguoiThuchien;
			kcbChidinhclsChitiet.NgayThuchien = NgayThuchien;
			kcbChidinhclsChitiet.ImgPath1 = ImgPath1;
			kcbChidinhclsChitiet.ImgPath2 = ImgPath2;
			kcbChidinhclsChitiet.ImgPath3 = ImgPath3;
			kcbChidinhclsChitiet.ImgPath4 = ImgPath4;
			kcbChidinhclsChitiet.FTPImage = FTPImage;
			kcbChidinhclsChitiet.KetQua = KetQua;
			kcbChidinhclsChitiet.ChidinhGoidichvu = ChidinhGoidichvu;
			kcbChidinhclsChitiet.NguonThanhtoan = NguonThanhtoan;
			kcbChidinhclsChitiet.IpMaytao = IpMaytao;
			kcbChidinhclsChitiet.IpMaysua = IpMaysua;
			kcbChidinhclsChitiet.TenMaytao = TenMaytao;
			kcbChidinhclsChitiet.TenMaysua = TenMaysua;
			kcbChidinhclsChitiet.ChitieuPhantich = ChitieuPhantich;
			kcbChidinhclsChitiet.MahoaMau = MahoaMau;
			kcbChidinhclsChitiet.MauUutien = MauUutien;
			kcbChidinhclsChitiet.NgayhenTrakq = NgayhenTrakq;
			kcbChidinhclsChitiet.ThetichkhoiluongMau = ThetichkhoiluongMau;
			kcbChidinhclsChitiet.TinhtrangMau = TinhtrangMau;
			kcbChidinhclsChitiet.Save(this.UserName);
		}

		// Token: 0x040003D1 RID: 977
		private KcbChidinhclsChitiet thisSchemaLoad = new KcbChidinhclsChitiet();

		// Token: 0x040003D2 RID: 978
		private string userName = string.Empty;
	}
}
