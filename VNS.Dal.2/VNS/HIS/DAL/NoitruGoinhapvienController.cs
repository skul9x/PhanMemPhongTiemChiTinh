using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000185 RID: 389
	[DataObject]
	public class NoitruGoinhapvienController
	{
		// Token: 0x1700146F RID: 5231
		// (get) Token: 0x0600349C RID: 13468 RVA: 0x000C81CC File Offset: 0x000C63CC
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

		// Token: 0x0600349D RID: 13469 RVA: 0x000C823C File Offset: 0x000C643C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruGoinhapvienCollection FetchAll()
		{
			NoitruGoinhapvienCollection noitruGoinhapvienCollection = new NoitruGoinhapvienCollection();
			Query query = new Query(NoitruGoinhapvien.Schema);
			noitruGoinhapvienCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruGoinhapvienCollection;
		}

		// Token: 0x0600349E RID: 13470 RVA: 0x000C8270 File Offset: 0x000C6470
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruGoinhapvienCollection FetchByID(object Id)
		{
			return new NoitruGoinhapvienCollection().Where("id", Id).Load();
		}

		// Token: 0x0600349F RID: 13471 RVA: 0x000C829C File Offset: 0x000C649C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruGoinhapvienCollection FetchByQuery(Query qry)
		{
			NoitruGoinhapvienCollection noitruGoinhapvienCollection = new NoitruGoinhapvienCollection();
			noitruGoinhapvienCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruGoinhapvienCollection;
		}

		// Token: 0x060034A0 RID: 13472 RVA: 0x000C82C4 File Offset: 0x000C64C4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<NoitruGoinhapvien>.Delete(Id) == 1;
		}

		// Token: 0x060034A1 RID: 13473 RVA: 0x000C82E0 File Offset: 0x000C64E0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<NoitruGoinhapvien>.Destroy(Id) == 1;
		}

		// Token: 0x060034A2 RID: 13474 RVA: 0x000C82FC File Offset: 0x000C64FC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLuotkham, int IdBenhnhan, string MaDoitruongKcb, int? IdGoi, int? SoNgay, decimal? SoTien, DateTime? NgayHethan, DateTime? NgayTao, string NguoiTao, int? TrangThai, byte? TrangthaiXacnhan, int? IdNhanvien, byte? TrangthaiThanhtoan, DateTime? NgayKichhoat, string NguoiKichhoat, int? IdThanhtoan, string MotaThem, int? NoiTru, int? IdKhoa, int? IdBuong, int? FromIdGoiDvu, DateTime? NgaySua, string NguoiSua, string KydoChuyen, DateTime? NgayKetthuc, string NguoiKetthuc, int? TrangthaiHuy, decimal? SotienTralai, int? TrangthaiDattruoc, string KetLuan, int? IdKham, DateTime? NgayThien, string NguoiThien)
		{
			new NoitruGoinhapvien
			{
				MaLuotkham = MaLuotkham,
				IdBenhnhan = IdBenhnhan,
				MaDoitruongKcb = MaDoitruongKcb,
				IdGoi = IdGoi,
				SoNgay = SoNgay,
				SoTien = SoTien,
				NgayHethan = NgayHethan,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				TrangThai = TrangThai,
				TrangthaiXacnhan = TrangthaiXacnhan,
				IdNhanvien = IdNhanvien,
				TrangthaiThanhtoan = TrangthaiThanhtoan,
				NgayKichhoat = NgayKichhoat,
				NguoiKichhoat = NguoiKichhoat,
				IdThanhtoan = IdThanhtoan,
				MotaThem = MotaThem,
				NoiTru = NoiTru,
				IdKhoa = IdKhoa,
				IdBuong = IdBuong,
				FromIdGoiDvu = FromIdGoiDvu,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				KydoChuyen = KydoChuyen,
				NgayKetthuc = NgayKetthuc,
				NguoiKetthuc = NguoiKetthuc,
				TrangthaiHuy = TrangthaiHuy,
				SotienTralai = SotienTralai,
				TrangthaiDattruoc = TrangthaiDattruoc,
				KetLuan = KetLuan,
				IdKham = IdKham,
				NgayThien = NgayThien,
				NguoiThien = NguoiThien
			}.Save(this.UserName);
		}

		// Token: 0x060034A3 RID: 13475 RVA: 0x000C8444 File Offset: 0x000C6644
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, string MaLuotkham, int IdBenhnhan, string MaDoitruongKcb, int? IdGoi, int? SoNgay, decimal? SoTien, DateTime? NgayHethan, DateTime? NgayTao, string NguoiTao, int? TrangThai, byte? TrangthaiXacnhan, int? IdNhanvien, byte? TrangthaiThanhtoan, DateTime? NgayKichhoat, string NguoiKichhoat, int? IdThanhtoan, string MotaThem, int? NoiTru, int? IdKhoa, int? IdBuong, int? FromIdGoiDvu, DateTime? NgaySua, string NguoiSua, string KydoChuyen, DateTime? NgayKetthuc, string NguoiKetthuc, int? TrangthaiHuy, decimal? SotienTralai, int? TrangthaiDattruoc, string KetLuan, int? IdKham, DateTime? NgayThien, string NguoiThien)
		{
			NoitruGoinhapvien noitruGoinhapvien = new NoitruGoinhapvien();
			noitruGoinhapvien.MarkOld();
			noitruGoinhapvien.IsLoaded = true;
			noitruGoinhapvien.Id = Id;
			noitruGoinhapvien.MaLuotkham = MaLuotkham;
			noitruGoinhapvien.IdBenhnhan = IdBenhnhan;
			noitruGoinhapvien.MaDoitruongKcb = MaDoitruongKcb;
			noitruGoinhapvien.IdGoi = IdGoi;
			noitruGoinhapvien.SoNgay = SoNgay;
			noitruGoinhapvien.SoTien = SoTien;
			noitruGoinhapvien.NgayHethan = NgayHethan;
			noitruGoinhapvien.NgayTao = NgayTao;
			noitruGoinhapvien.NguoiTao = NguoiTao;
			noitruGoinhapvien.TrangThai = TrangThai;
			noitruGoinhapvien.TrangthaiXacnhan = TrangthaiXacnhan;
			noitruGoinhapvien.IdNhanvien = IdNhanvien;
			noitruGoinhapvien.TrangthaiThanhtoan = TrangthaiThanhtoan;
			noitruGoinhapvien.NgayKichhoat = NgayKichhoat;
			noitruGoinhapvien.NguoiKichhoat = NguoiKichhoat;
			noitruGoinhapvien.IdThanhtoan = IdThanhtoan;
			noitruGoinhapvien.MotaThem = MotaThem;
			noitruGoinhapvien.NoiTru = NoiTru;
			noitruGoinhapvien.IdKhoa = IdKhoa;
			noitruGoinhapvien.IdBuong = IdBuong;
			noitruGoinhapvien.FromIdGoiDvu = FromIdGoiDvu;
			noitruGoinhapvien.NgaySua = NgaySua;
			noitruGoinhapvien.NguoiSua = NguoiSua;
			noitruGoinhapvien.KydoChuyen = KydoChuyen;
			noitruGoinhapvien.NgayKetthuc = NgayKetthuc;
			noitruGoinhapvien.NguoiKetthuc = NguoiKetthuc;
			noitruGoinhapvien.TrangthaiHuy = TrangthaiHuy;
			noitruGoinhapvien.SotienTralai = SotienTralai;
			noitruGoinhapvien.TrangthaiDattruoc = TrangthaiDattruoc;
			noitruGoinhapvien.KetLuan = KetLuan;
			noitruGoinhapvien.IdKham = IdKham;
			noitruGoinhapvien.NgayThien = NgayThien;
			noitruGoinhapvien.NguoiThien = NguoiThien;
			noitruGoinhapvien.Save(this.UserName);
		}

		// Token: 0x04000B12 RID: 2834
		private NoitruGoinhapvien thisSchemaLoad = new NoitruGoinhapvien();

		// Token: 0x04000B13 RID: 2835
		private string userName = string.Empty;
	}
}
