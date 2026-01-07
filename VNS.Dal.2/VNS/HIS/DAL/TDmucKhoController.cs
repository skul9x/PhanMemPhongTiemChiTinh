using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000246 RID: 582
	[DataObject]
	public class TDmucKhoController
	{
		// Token: 0x170018CB RID: 6347
		// (get) Token: 0x060048B1 RID: 18609 RVA: 0x00125310 File Offset: 0x00123510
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

		// Token: 0x060048B2 RID: 18610 RVA: 0x00125380 File Offset: 0x00123580
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TDmucKhoCollection FetchAll()
		{
			TDmucKhoCollection tdmucKhoCollection = new TDmucKhoCollection();
			Query query = new Query(TDmucKho.Schema);
			tdmucKhoCollection.LoadAndCloseReader(query.ExecuteReader());
			return tdmucKhoCollection;
		}

		// Token: 0x060048B3 RID: 18611 RVA: 0x001253B4 File Offset: 0x001235B4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TDmucKhoCollection FetchByID(object IdKho)
		{
			return new TDmucKhoCollection().Where("id_kho", IdKho).Load();
		}

		// Token: 0x060048B4 RID: 18612 RVA: 0x001253E0 File Offset: 0x001235E0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TDmucKhoCollection FetchByQuery(Query qry)
		{
			TDmucKhoCollection tdmucKhoCollection = new TDmucKhoCollection();
			tdmucKhoCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tdmucKhoCollection;
		}

		// Token: 0x060048B5 RID: 18613 RVA: 0x00125408 File Offset: 0x00123608
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKho)
		{
			return ActiveRecord<TDmucKho>.Delete(IdKho) == 1;
		}

		// Token: 0x060048B6 RID: 18614 RVA: 0x00125424 File Offset: 0x00123624
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKho)
		{
			return ActiveRecord<TDmucKho>.Destroy(IdKho) == 1;
		}

		// Token: 0x060048B7 RID: 18615 RVA: 0x00125440 File Offset: 0x00123640
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaKho, string TenKho, int? SttHthi, string KieuKho, string KhoThuocVt, short IdKhoaphong, string MotaThem, byte? LaQuaythuoc, byte? KtraTon, DateTime? NgaySua, DateTime? NgayTao, string NguoiSua, string NguoiTao, byte? LaTuthuoc, string LoaiBnhan, byte? TrangThai, byte? TuTuc, byte? ChophepChongia, string KieuBiendong, byte? LoaiKho, byte? ChophepKedon)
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
				LoaiKho = LoaiKho,
				ChophepKedon = ChophepKedon
			}.Save(this.UserName);
		}

		// Token: 0x060048B8 RID: 18616 RVA: 0x0012551C File Offset: 0x0012371C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdKho, string MaKho, string TenKho, int? SttHthi, string KieuKho, string KhoThuocVt, short IdKhoaphong, string MotaThem, byte? LaQuaythuoc, byte? KtraTon, DateTime? NgaySua, DateTime? NgayTao, string NguoiSua, string NguoiTao, byte? LaTuthuoc, string LoaiBnhan, byte? TrangThai, byte? TuTuc, byte? ChophepChongia, string KieuBiendong, byte? LoaiKho, byte? ChophepKedon)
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
			tdmucKho.ChophepKedon = ChophepKedon;
			tdmucKho.Save(this.UserName);
		}

		// Token: 0x04000D70 RID: 3440
		private TDmucKho thisSchemaLoad = new TDmucKho();

		// Token: 0x04000D71 RID: 3441
		private string userName = string.Empty;
	}
}
