using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000119 RID: 281
	[DataObject]
	public class KcbThanhtoanController
	{
		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x06002698 RID: 9880 RVA: 0x000941E4 File Offset: 0x000923E4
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

		// Token: 0x06002699 RID: 9881 RVA: 0x00094254 File Offset: 0x00092454
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbThanhtoanCollection FetchAll()
		{
			KcbThanhtoanCollection kcbThanhtoanCollection = new KcbThanhtoanCollection();
			Query query = new Query(KcbThanhtoan.Schema);
			kcbThanhtoanCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbThanhtoanCollection;
		}

		// Token: 0x0600269A RID: 9882 RVA: 0x00094288 File Offset: 0x00092488
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbThanhtoanCollection FetchByID(object IdThanhtoan)
		{
			return new KcbThanhtoanCollection().Where("id_thanhtoan", IdThanhtoan).Load();
		}

		// Token: 0x0600269B RID: 9883 RVA: 0x000942B4 File Offset: 0x000924B4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbThanhtoanCollection FetchByQuery(Query qry)
		{
			KcbThanhtoanCollection kcbThanhtoanCollection = new KcbThanhtoanCollection();
			kcbThanhtoanCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbThanhtoanCollection;
		}

		// Token: 0x0600269C RID: 9884 RVA: 0x000942DC File Offset: 0x000924DC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdThanhtoan)
		{
			return ActiveRecord<KcbThanhtoan>.Delete(IdThanhtoan) == 1;
		}

		// Token: 0x0600269D RID: 9885 RVA: 0x000942F8 File Offset: 0x000924F8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdThanhtoan)
		{
			return ActiveRecord<KcbThanhtoan>.Destroy(IdThanhtoan) == 1;
		}

		// Token: 0x0600269E RID: 9886 RVA: 0x00094314 File Offset: 0x00092514
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLuotkham, long IdBenhnhan, string MaDoituongKcb, short? IdDoituongKcb, short? IdLoaidoituongKcb, DateTime NgayThanhtoan, int IdNhanvienThanhtoan, string MaThanhtoan, byte KieuThanhtoan, int? TrangthaiIn, DateTime? NgayIn, string NguoiIn, DateTime? NgayTonghop, string NguoiTonghop, string MaKhoaThuchien, DateTime? NgayChot, byte? TrangthaiChot, decimal TongTien, decimal BhytChitra, decimal BnhanChitra, short? PtramBhyt, decimal TileChietkhau, string KieuChietkhau, decimal TongtienChietkhau, decimal? TongtienChietkhauHoadon, decimal? TongtienChietkhauChitiet, string MaLydoChietkhau, string NguoiTao, DateTime NgayTao, DateTime? NguoiSua, string NgaySua, int? IdCapphat, string MauHoadon, string KiHieu, string MaQuyen, string Serie, byte? TrangthaiSeri, long? IdHdonLog, byte NoiTru, string MaPttt, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, DateTime? NgayRavien, decimal? PhuThu, decimal? TuTuc, string MaLydoHuy)
		{
			new KcbThanhtoan
			{
				MaLuotkham = MaLuotkham,
				IdBenhnhan = IdBenhnhan,
				MaDoituongKcb = MaDoituongKcb,
				IdDoituongKcb = IdDoituongKcb,
				IdLoaidoituongKcb = IdLoaidoituongKcb,
				NgayThanhtoan = NgayThanhtoan,
				IdNhanvienThanhtoan = IdNhanvienThanhtoan,
				MaThanhtoan = MaThanhtoan,
				KieuThanhtoan = KieuThanhtoan,
				TrangthaiIn = TrangthaiIn,
				NgayIn = NgayIn,
				NguoiIn = NguoiIn,
				NgayTonghop = NgayTonghop,
				NguoiTonghop = NguoiTonghop,
				MaKhoaThuchien = MaKhoaThuchien,
				NgayChot = NgayChot,
				TrangthaiChot = TrangthaiChot,
				TongTien = TongTien,
				BhytChitra = BhytChitra,
				BnhanChitra = BnhanChitra,
				PtramBhyt = PtramBhyt,
				TileChietkhau = TileChietkhau,
				KieuChietkhau = KieuChietkhau,
				TongtienChietkhau = TongtienChietkhau,
				TongtienChietkhauHoadon = TongtienChietkhauHoadon,
				TongtienChietkhauChitiet = TongtienChietkhauChitiet,
				MaLydoChietkhau = MaLydoChietkhau,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				IdCapphat = IdCapphat,
				MauHoadon = MauHoadon,
				KiHieu = KiHieu,
				MaQuyen = MaQuyen,
				Serie = Serie,
				TrangthaiSeri = TrangthaiSeri,
				IdHdonLog = IdHdonLog,
				NoiTru = NoiTru,
				MaPttt = MaPttt,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua,
				TenMaytao = TenMaytao,
				TenMaysua = TenMaysua,
				NgayRavien = NgayRavien,
				PhuThu = PhuThu,
				TuTuc = TuTuc,
				MaLydoHuy = MaLydoHuy
			}.Save(this.UserName);
		}

		// Token: 0x0600269F RID: 9887 RVA: 0x000944E4 File Offset: 0x000926E4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdThanhtoan, string MaLuotkham, long IdBenhnhan, string MaDoituongKcb, short? IdDoituongKcb, short? IdLoaidoituongKcb, DateTime NgayThanhtoan, int IdNhanvienThanhtoan, string MaThanhtoan, byte KieuThanhtoan, int? TrangthaiIn, DateTime? NgayIn, string NguoiIn, DateTime? NgayTonghop, string NguoiTonghop, string MaKhoaThuchien, DateTime? NgayChot, byte? TrangthaiChot, decimal TongTien, decimal BhytChitra, decimal BnhanChitra, short? PtramBhyt, decimal TileChietkhau, string KieuChietkhau, decimal TongtienChietkhau, decimal? TongtienChietkhauHoadon, decimal? TongtienChietkhauChitiet, string MaLydoChietkhau, string NguoiTao, DateTime NgayTao, DateTime? NguoiSua, string NgaySua, int? IdCapphat, string MauHoadon, string KiHieu, string MaQuyen, string Serie, byte? TrangthaiSeri, long? IdHdonLog, byte NoiTru, string MaPttt, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, DateTime? NgayRavien, decimal? PhuThu, decimal? TuTuc, string MaLydoHuy)
		{
			KcbThanhtoan kcbThanhtoan = new KcbThanhtoan();
			kcbThanhtoan.MarkOld();
			kcbThanhtoan.IsLoaded = true;
			kcbThanhtoan.IdThanhtoan = IdThanhtoan;
			kcbThanhtoan.MaLuotkham = MaLuotkham;
			kcbThanhtoan.IdBenhnhan = IdBenhnhan;
			kcbThanhtoan.MaDoituongKcb = MaDoituongKcb;
			kcbThanhtoan.IdDoituongKcb = IdDoituongKcb;
			kcbThanhtoan.IdLoaidoituongKcb = IdLoaidoituongKcb;
			kcbThanhtoan.NgayThanhtoan = NgayThanhtoan;
			kcbThanhtoan.IdNhanvienThanhtoan = IdNhanvienThanhtoan;
			kcbThanhtoan.MaThanhtoan = MaThanhtoan;
			kcbThanhtoan.KieuThanhtoan = KieuThanhtoan;
			kcbThanhtoan.TrangthaiIn = TrangthaiIn;
			kcbThanhtoan.NgayIn = NgayIn;
			kcbThanhtoan.NguoiIn = NguoiIn;
			kcbThanhtoan.NgayTonghop = NgayTonghop;
			kcbThanhtoan.NguoiTonghop = NguoiTonghop;
			kcbThanhtoan.MaKhoaThuchien = MaKhoaThuchien;
			kcbThanhtoan.NgayChot = NgayChot;
			kcbThanhtoan.TrangthaiChot = TrangthaiChot;
			kcbThanhtoan.TongTien = TongTien;
			kcbThanhtoan.BhytChitra = BhytChitra;
			kcbThanhtoan.BnhanChitra = BnhanChitra;
			kcbThanhtoan.PtramBhyt = PtramBhyt;
			kcbThanhtoan.TileChietkhau = TileChietkhau;
			kcbThanhtoan.KieuChietkhau = KieuChietkhau;
			kcbThanhtoan.TongtienChietkhau = TongtienChietkhau;
			kcbThanhtoan.TongtienChietkhauHoadon = TongtienChietkhauHoadon;
			kcbThanhtoan.TongtienChietkhauChitiet = TongtienChietkhauChitiet;
			kcbThanhtoan.MaLydoChietkhau = MaLydoChietkhau;
			kcbThanhtoan.NguoiTao = NguoiTao;
			kcbThanhtoan.NgayTao = NgayTao;
			kcbThanhtoan.NguoiSua = NguoiSua;
			kcbThanhtoan.NgaySua = NgaySua;
			kcbThanhtoan.IdCapphat = IdCapphat;
			kcbThanhtoan.MauHoadon = MauHoadon;
			kcbThanhtoan.KiHieu = KiHieu;
			kcbThanhtoan.MaQuyen = MaQuyen;
			kcbThanhtoan.Serie = Serie;
			kcbThanhtoan.TrangthaiSeri = TrangthaiSeri;
			kcbThanhtoan.IdHdonLog = IdHdonLog;
			kcbThanhtoan.NoiTru = NoiTru;
			kcbThanhtoan.MaPttt = MaPttt;
			kcbThanhtoan.IpMaytao = IpMaytao;
			kcbThanhtoan.IpMaysua = IpMaysua;
			kcbThanhtoan.TenMaytao = TenMaytao;
			kcbThanhtoan.TenMaysua = TenMaysua;
			kcbThanhtoan.NgayRavien = NgayRavien;
			kcbThanhtoan.PhuThu = PhuThu;
			kcbThanhtoan.TuTuc = TuTuc;
			kcbThanhtoan.MaLydoHuy = MaLydoHuy;
			kcbThanhtoan.Save(this.UserName);
		}

		// Token: 0x04000868 RID: 2152
		private KcbThanhtoan thisSchemaLoad = new KcbThanhtoan();

		// Token: 0x04000869 RID: 2153
		private string userName = string.Empty;
	}
}
