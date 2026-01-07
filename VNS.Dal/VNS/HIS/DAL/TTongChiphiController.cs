using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000202 RID: 514
	[DataObject]
	public class TTongChiphiController
	{
		// Token: 0x170013E7 RID: 5095
		// (get) Token: 0x06003CF1 RID: 15601 RVA: 0x000EB948 File Offset: 0x000E9B48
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

		// Token: 0x06003CF2 RID: 15602 RVA: 0x000EB9B8 File Offset: 0x000E9BB8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TTongChiphiCollection FetchAll()
		{
			TTongChiphiCollection ttongChiphiCollection = new TTongChiphiCollection();
			Query query = new Query(TTongChiphi.Schema);
			ttongChiphiCollection.LoadAndCloseReader(query.ExecuteReader());
			return ttongChiphiCollection;
		}

		// Token: 0x06003CF3 RID: 15603 RVA: 0x000EB9EC File Offset: 0x000E9BEC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TTongChiphiCollection FetchByID(object Id)
		{
			return new TTongChiphiCollection().Where("Id", Id).Load();
		}

		// Token: 0x06003CF4 RID: 15604 RVA: 0x000EBA18 File Offset: 0x000E9C18
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TTongChiphiCollection FetchByQuery(Query qry)
		{
			TTongChiphiCollection ttongChiphiCollection = new TTongChiphiCollection();
			ttongChiphiCollection.LoadAndCloseReader(qry.ExecuteReader());
			return ttongChiphiCollection;
		}

		// Token: 0x06003CF5 RID: 15605 RVA: 0x000EBA40 File Offset: 0x000E9C40
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<TTongChiphi>.Delete(Id) == 1;
		}

		// Token: 0x06003CF6 RID: 15606 RVA: 0x000EBA5C File Offset: 0x000E9C5C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<TTongChiphi>.Destroy(Id) == 1;
		}

		// Token: 0x06003CF7 RID: 15607 RVA: 0x000EBA78 File Offset: 0x000E9C78
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int? PatientId, string PatientCode, int? PaymentTypeId, int? IdDvu, string TenDvu, string Dvt, int? SoLuong, decimal? DonGia, decimal? PhuThu, decimal? Bhct, decimal? Bnct, int? IdPhieu, int? IdPhieuCt, int? IsPayment, int PaymentStatus, string NguoiTao, DateTime? NgayTao, DateTime? NgayDky, int? IdKhoa, int? XacNhan, int? NoiTru, string MaKieuDvu, int? IdGoiDvu, string MaKieuTtoan, DateTime? PaymentDate, int? TrongGoi, int? IdLoaiDvu, int? SoPhieuRavien, int? PaymentId, int? DaThien, string TenHienThi, byte? HienThi, short? IdBsyCdinh, short? IdKhoaCdinh, decimal? TienBnTra)
		{
			new TTongChiphi
			{
				PatientId = PatientId,
				PatientCode = PatientCode,
				PaymentTypeId = PaymentTypeId,
				IdDvu = IdDvu,
				TenDvu = TenDvu,
				Dvt = Dvt,
				SoLuong = SoLuong,
				DonGia = DonGia,
				PhuThu = PhuThu,
				Bhct = Bhct,
				Bnct = Bnct,
				IdPhieu = IdPhieu,
				IdPhieuCt = IdPhieuCt,
				IsPayment = IsPayment,
				PaymentStatus = PaymentStatus,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NgayDky = NgayDky,
				IdKhoa = IdKhoa,
				XacNhan = XacNhan,
				NoiTru = NoiTru,
				MaKieuDvu = MaKieuDvu,
				IdGoiDvu = IdGoiDvu,
				MaKieuTtoan = MaKieuTtoan,
				PaymentDate = PaymentDate,
				TrongGoi = TrongGoi,
				IdLoaiDvu = IdLoaiDvu,
				SoPhieuRavien = SoPhieuRavien,
				PaymentId = PaymentId,
				DaThien = DaThien,
				TenHienThi = TenHienThi,
				HienThi = HienThi,
				IdBsyCdinh = IdBsyCdinh,
				IdKhoaCdinh = IdKhoaCdinh,
				TienBnTra = TienBnTra
			}.Save(this.UserName);
		}

		// Token: 0x06003CF8 RID: 15608 RVA: 0x000EBBD4 File Offset: 0x000E9DD4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, int? PatientId, string PatientCode, int? PaymentTypeId, int? IdDvu, string TenDvu, string Dvt, int? SoLuong, decimal? DonGia, decimal? PhuThu, decimal? Bhct, decimal? Bnct, int? IdPhieu, int? IdPhieuCt, int? IsPayment, int PaymentStatus, string NguoiTao, DateTime? NgayTao, DateTime? NgayDky, int? IdKhoa, int? XacNhan, int? NoiTru, string MaKieuDvu, int? IdGoiDvu, string MaKieuTtoan, DateTime? PaymentDate, int? TrongGoi, int? IdLoaiDvu, int? SoPhieuRavien, int? PaymentId, int? DaThien, string TenHienThi, byte? HienThi, short? IdBsyCdinh, short? IdKhoaCdinh, decimal? TienBnTra)
		{
			TTongChiphi ttongChiphi = new TTongChiphi();
			ttongChiphi.MarkOld();
			ttongChiphi.IsLoaded = true;
			ttongChiphi.Id = Id;
			ttongChiphi.PatientId = PatientId;
			ttongChiphi.PatientCode = PatientCode;
			ttongChiphi.PaymentTypeId = PaymentTypeId;
			ttongChiphi.IdDvu = IdDvu;
			ttongChiphi.TenDvu = TenDvu;
			ttongChiphi.Dvt = Dvt;
			ttongChiphi.SoLuong = SoLuong;
			ttongChiphi.DonGia = DonGia;
			ttongChiphi.PhuThu = PhuThu;
			ttongChiphi.Bhct = Bhct;
			ttongChiphi.Bnct = Bnct;
			ttongChiphi.IdPhieu = IdPhieu;
			ttongChiphi.IdPhieuCt = IdPhieuCt;
			ttongChiphi.IsPayment = IsPayment;
			ttongChiphi.PaymentStatus = PaymentStatus;
			ttongChiphi.NguoiTao = NguoiTao;
			ttongChiphi.NgayTao = NgayTao;
			ttongChiphi.NgayDky = NgayDky;
			ttongChiphi.IdKhoa = IdKhoa;
			ttongChiphi.XacNhan = XacNhan;
			ttongChiphi.NoiTru = NoiTru;
			ttongChiphi.MaKieuDvu = MaKieuDvu;
			ttongChiphi.IdGoiDvu = IdGoiDvu;
			ttongChiphi.MaKieuTtoan = MaKieuTtoan;
			ttongChiphi.PaymentDate = PaymentDate;
			ttongChiphi.TrongGoi = TrongGoi;
			ttongChiphi.IdLoaiDvu = IdLoaiDvu;
			ttongChiphi.SoPhieuRavien = SoPhieuRavien;
			ttongChiphi.PaymentId = PaymentId;
			ttongChiphi.DaThien = DaThien;
			ttongChiphi.TenHienThi = TenHienThi;
			ttongChiphi.HienThi = HienThi;
			ttongChiphi.IdBsyCdinh = IdBsyCdinh;
			ttongChiphi.IdKhoaCdinh = IdKhoaCdinh;
			ttongChiphi.TienBnTra = TienBnTra;
			ttongChiphi.Save(this.UserName);
		}

		// Token: 0x04000AD1 RID: 2769
		private TTongChiphi thisSchemaLoad = new TTongChiphi();

		// Token: 0x04000AD2 RID: 2770
		private string userName = string.Empty;
	}
}
