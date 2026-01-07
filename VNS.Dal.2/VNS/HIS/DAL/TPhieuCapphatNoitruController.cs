using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000262 RID: 610
	[DataObject]
	public class TPhieuCapphatNoitruController
	{
		// Token: 0x1700196B RID: 6507
		// (get) Token: 0x06004B47 RID: 19271 RVA: 0x0012D074 File Offset: 0x0012B274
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

		// Token: 0x06004B48 RID: 19272 RVA: 0x0012D0E4 File Offset: 0x0012B2E4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieuCapphatNoitruCollection FetchAll()
		{
			TPhieuCapphatNoitruCollection tphieuCapphatNoitruCollection = new TPhieuCapphatNoitruCollection();
			Query query = new Query(TPhieuCapphatNoitru.Schema);
			tphieuCapphatNoitruCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieuCapphatNoitruCollection;
		}

		// Token: 0x06004B49 RID: 19273 RVA: 0x0012D118 File Offset: 0x0012B318
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuCapphatNoitruCollection FetchByID(object IdCapphat)
		{
			return new TPhieuCapphatNoitruCollection().Where("id_capphat", IdCapphat).Load();
		}

		// Token: 0x06004B4A RID: 19274 RVA: 0x0012D144 File Offset: 0x0012B344
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuCapphatNoitruCollection FetchByQuery(Query qry)
		{
			TPhieuCapphatNoitruCollection tphieuCapphatNoitruCollection = new TPhieuCapphatNoitruCollection();
			tphieuCapphatNoitruCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieuCapphatNoitruCollection;
		}

		// Token: 0x06004B4B RID: 19275 RVA: 0x0012D16C File Offset: 0x0012B36C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdCapphat)
		{
			return ActiveRecord<TPhieuCapphatNoitru>.Delete(IdCapphat) == 1;
		}

		// Token: 0x06004B4C RID: 19276 RVA: 0x0012D188 File Offset: 0x0012B388
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdCapphat)
		{
			return ActiveRecord<TPhieuCapphatNoitru>.Destroy(IdCapphat) == 1;
		}

		// Token: 0x06004B4D RID: 19277 RVA: 0x0012D1A4 File Offset: 0x0012B3A4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(DateTime TuNgay, DateTime DenNgay, int IdKhoaLinh, int IdKhoXuat, int IdNhanvien, int? IdNhanviencapphat, DateTime NgayNhap, byte? LoaiPhieu, string KieuThuocVt, string SoPhieu, DateTime? NgayXacnhan, string NguoiXacnhan, DateTime NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, short TrangThai, string MotaThem, int? IdChot, DateTime? NgayChot, int? NguoiChot, byte? TrangthaiChot, int? NguoiHuychot, DateTime? NgayHuychot, string LydoHuychot)
		{
			new TPhieuCapphatNoitru
			{
				TuNgay = TuNgay,
				DenNgay = DenNgay,
				IdKhoaLinh = IdKhoaLinh,
				IdKhoXuat = IdKhoXuat,
				IdNhanvien = IdNhanvien,
				IdNhanviencapphat = IdNhanviencapphat,
				NgayNhap = NgayNhap,
				LoaiPhieu = LoaiPhieu,
				KieuThuocVt = KieuThuocVt,
				SoPhieu = SoPhieu,
				NgayXacnhan = NgayXacnhan,
				NguoiXacnhan = NguoiXacnhan,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				TrangThai = TrangThai,
				MotaThem = MotaThem,
				IdChot = IdChot,
				NgayChot = NgayChot,
				NguoiChot = NguoiChot,
				TrangthaiChot = TrangthaiChot,
				NguoiHuychot = NguoiHuychot,
				NgayHuychot = NgayHuychot,
				LydoHuychot = LydoHuychot
			}.Save(this.UserName);
		}

		// Token: 0x06004B4E RID: 19278 RVA: 0x0012D2A4 File Offset: 0x0012B4A4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdCapphat, DateTime TuNgay, DateTime DenNgay, int IdKhoaLinh, int IdKhoXuat, int IdNhanvien, int? IdNhanviencapphat, DateTime NgayNhap, byte? LoaiPhieu, string KieuThuocVt, string SoPhieu, DateTime? NgayXacnhan, string NguoiXacnhan, DateTime NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, short TrangThai, string MotaThem, int? IdChot, DateTime? NgayChot, int? NguoiChot, byte? TrangthaiChot, int? NguoiHuychot, DateTime? NgayHuychot, string LydoHuychot)
		{
			TPhieuCapphatNoitru tphieuCapphatNoitru = new TPhieuCapphatNoitru();
			tphieuCapphatNoitru.MarkOld();
			tphieuCapphatNoitru.IsLoaded = true;
			tphieuCapphatNoitru.IdCapphat = IdCapphat;
			tphieuCapphatNoitru.TuNgay = TuNgay;
			tphieuCapphatNoitru.DenNgay = DenNgay;
			tphieuCapphatNoitru.IdKhoaLinh = IdKhoaLinh;
			tphieuCapphatNoitru.IdKhoXuat = IdKhoXuat;
			tphieuCapphatNoitru.IdNhanvien = IdNhanvien;
			tphieuCapphatNoitru.IdNhanviencapphat = IdNhanviencapphat;
			tphieuCapphatNoitru.NgayNhap = NgayNhap;
			tphieuCapphatNoitru.LoaiPhieu = LoaiPhieu;
			tphieuCapphatNoitru.KieuThuocVt = KieuThuocVt;
			tphieuCapphatNoitru.SoPhieu = SoPhieu;
			tphieuCapphatNoitru.NgayXacnhan = NgayXacnhan;
			tphieuCapphatNoitru.NguoiXacnhan = NguoiXacnhan;
			tphieuCapphatNoitru.NgayTao = NgayTao;
			tphieuCapphatNoitru.NguoiTao = NguoiTao;
			tphieuCapphatNoitru.NgaySua = NgaySua;
			tphieuCapphatNoitru.NguoiSua = NguoiSua;
			tphieuCapphatNoitru.TrangThai = TrangThai;
			tphieuCapphatNoitru.MotaThem = MotaThem;
			tphieuCapphatNoitru.IdChot = IdChot;
			tphieuCapphatNoitru.NgayChot = NgayChot;
			tphieuCapphatNoitru.NguoiChot = NguoiChot;
			tphieuCapphatNoitru.TrangthaiChot = TrangthaiChot;
			tphieuCapphatNoitru.NguoiHuychot = NguoiHuychot;
			tphieuCapphatNoitru.NgayHuychot = NgayHuychot;
			tphieuCapphatNoitru.LydoHuychot = LydoHuychot;
			tphieuCapphatNoitru.Save(this.UserName);
		}

		// Token: 0x04000DC7 RID: 3527
		private TPhieuCapphatNoitru thisSchemaLoad = new TPhieuCapphatNoitru();

		// Token: 0x04000DC8 RID: 3528
		private string userName = string.Empty;
	}
}
