using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001CE RID: 462
	[DataObject]
	public class TPhieuCapphatNoitruController
	{
		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x06003632 RID: 13874 RVA: 0x000D2968 File Offset: 0x000D0B68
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

		// Token: 0x06003633 RID: 13875 RVA: 0x000D29D8 File Offset: 0x000D0BD8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieuCapphatNoitruCollection FetchAll()
		{
			TPhieuCapphatNoitruCollection tphieuCapphatNoitruCollection = new TPhieuCapphatNoitruCollection();
			Query query = new Query(TPhieuCapphatNoitru.Schema);
			tphieuCapphatNoitruCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieuCapphatNoitruCollection;
		}

		// Token: 0x06003634 RID: 13876 RVA: 0x000D2A0C File Offset: 0x000D0C0C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuCapphatNoitruCollection FetchByID(object IdCapphat)
		{
			return new TPhieuCapphatNoitruCollection().Where("id_capphat", IdCapphat).Load();
		}

		// Token: 0x06003635 RID: 13877 RVA: 0x000D2A38 File Offset: 0x000D0C38
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuCapphatNoitruCollection FetchByQuery(Query qry)
		{
			TPhieuCapphatNoitruCollection tphieuCapphatNoitruCollection = new TPhieuCapphatNoitruCollection();
			tphieuCapphatNoitruCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieuCapphatNoitruCollection;
		}

		// Token: 0x06003636 RID: 13878 RVA: 0x000D2A60 File Offset: 0x000D0C60
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdCapphat)
		{
			return ActiveRecord<TPhieuCapphatNoitru>.Delete(IdCapphat) == 1;
		}

		// Token: 0x06003637 RID: 13879 RVA: 0x000D2A7C File Offset: 0x000D0C7C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdCapphat)
		{
			return ActiveRecord<TPhieuCapphatNoitru>.Destroy(IdCapphat) == 1;
		}

		// Token: 0x06003638 RID: 13880 RVA: 0x000D2A98 File Offset: 0x000D0C98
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

		// Token: 0x06003639 RID: 13881 RVA: 0x000D2B98 File Offset: 0x000D0D98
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

		// Token: 0x04000989 RID: 2441
		private TPhieuCapphatNoitru thisSchemaLoad = new TPhieuCapphatNoitru();

		// Token: 0x0400098A RID: 2442
		private string userName = string.Empty;
	}
}
