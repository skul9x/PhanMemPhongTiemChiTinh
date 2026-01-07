using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001B2 RID: 434
	[DataObject]
	public class TDmucKhoController
	{
		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x0600339C RID: 13212 RVA: 0x000CAC18 File Offset: 0x000C8E18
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

		// Token: 0x0600339D RID: 13213 RVA: 0x000CAC88 File Offset: 0x000C8E88
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TDmucKhoCollection FetchAll()
		{
			TDmucKhoCollection tdmucKhoCollection = new TDmucKhoCollection();
			Query query = new Query(TDmucKho.Schema);
			tdmucKhoCollection.LoadAndCloseReader(query.ExecuteReader());
			return tdmucKhoCollection;
		}

		// Token: 0x0600339E RID: 13214 RVA: 0x000CACBC File Offset: 0x000C8EBC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TDmucKhoCollection FetchByID(object IdKho)
		{
			return new TDmucKhoCollection().Where("id_kho", IdKho).Load();
		}

		// Token: 0x0600339F RID: 13215 RVA: 0x000CACE8 File Offset: 0x000C8EE8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TDmucKhoCollection FetchByQuery(Query qry)
		{
			TDmucKhoCollection tdmucKhoCollection = new TDmucKhoCollection();
			tdmucKhoCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tdmucKhoCollection;
		}

		// Token: 0x060033A0 RID: 13216 RVA: 0x000CAD10 File Offset: 0x000C8F10
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKho)
		{
			return ActiveRecord<TDmucKho>.Delete(IdKho) == 1;
		}

		// Token: 0x060033A1 RID: 13217 RVA: 0x000CAD2C File Offset: 0x000C8F2C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKho)
		{
			return ActiveRecord<TDmucKho>.Destroy(IdKho) == 1;
		}

		// Token: 0x060033A2 RID: 13218 RVA: 0x000CAD48 File Offset: 0x000C8F48
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaKho, string TenKho, int? SttHthi, string KieuKho, string KhoThuocVt, short IdKhoaphong, string MotaThem, byte? LaQuaythuoc, byte? KtraTon, DateTime? NgaySua, DateTime? NgayTao, string NguoiSua, string NguoiTao, byte? LaTuthuoc, string LoaiBnhan, byte? TrangThai, byte? TuTuc, byte? ChophepChongia, string KieuBiendong, byte? LoaiKho)
		{
			new TDmucKho
			{
				MaKho = MaKho,
				TenKho = TenKho,
				SttHthi = SttHthi,
				KieuKho = KieuKho,
				KhoThuocVt = KhoThuocVt,
				IdKhoaphong = IdKhoaphong,
				MotaThem = MotaThem,
				LaQuaythuoc = LaQuaythuoc,
				KtraTon = KtraTon,
				NgaySua = NgaySua,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NguoiTao = NguoiTao,
				LaTuthuoc = LaTuthuoc,
				LoaiBnhan = LoaiBnhan,
				TrangThai = TrangThai,
				TuTuc = TuTuc,
				ChophepChongia = ChophepChongia,
				KieuBiendong = KieuBiendong,
				LoaiKho = LoaiKho
			}.Save(this.UserName);
		}

		// Token: 0x060033A3 RID: 13219 RVA: 0x000CAE1C File Offset: 0x000C901C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdKho, string MaKho, string TenKho, int? SttHthi, string KieuKho, string KhoThuocVt, short IdKhoaphong, string MotaThem, byte? LaQuaythuoc, byte? KtraTon, DateTime? NgaySua, DateTime? NgayTao, string NguoiSua, string NguoiTao, byte? LaTuthuoc, string LoaiBnhan, byte? TrangThai, byte? TuTuc, byte? ChophepChongia, string KieuBiendong, byte? LoaiKho)
		{
			TDmucKho tdmucKho = new TDmucKho();
			tdmucKho.MarkOld();
			tdmucKho.IsLoaded = true;
			tdmucKho.IdKho = IdKho;
			tdmucKho.MaKho = MaKho;
			tdmucKho.TenKho = TenKho;
			tdmucKho.SttHthi = SttHthi;
			tdmucKho.KieuKho = KieuKho;
			tdmucKho.KhoThuocVt = KhoThuocVt;
			tdmucKho.IdKhoaphong = IdKhoaphong;
			tdmucKho.MotaThem = MotaThem;
			tdmucKho.LaQuaythuoc = LaQuaythuoc;
			tdmucKho.KtraTon = KtraTon;
			tdmucKho.NgaySua = NgaySua;
			tdmucKho.NgayTao = NgayTao;
			tdmucKho.NguoiSua = NguoiSua;
			tdmucKho.NguoiTao = NguoiTao;
			tdmucKho.LaTuthuoc = LaTuthuoc;
			tdmucKho.LoaiBnhan = LoaiBnhan;
			tdmucKho.TrangThai = TrangThai;
			tdmucKho.TuTuc = TuTuc;
			tdmucKho.ChophepChongia = ChophepChongia;
			tdmucKho.KieuBiendong = KieuBiendong;
			tdmucKho.LoaiKho = LoaiKho;
			tdmucKho.Save(this.UserName);
		}

		// Token: 0x04000932 RID: 2354
		private TDmucKho thisSchemaLoad = new TDmucKho();

		// Token: 0x04000933 RID: 2355
		private string userName = string.Empty;
	}
}
