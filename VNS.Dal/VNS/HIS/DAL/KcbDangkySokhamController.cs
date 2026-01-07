using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200009D RID: 157
	[DataObject]
	public class KcbDangkySokhamController
	{
		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x0600136B RID: 4971 RVA: 0x00048B48 File Offset: 0x00046D48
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

		// Token: 0x0600136C RID: 4972 RVA: 0x00048BB8 File Offset: 0x00046DB8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbDangkySokhamCollection FetchAll()
		{
			KcbDangkySokhamCollection kcbDangkySokhamCollection = new KcbDangkySokhamCollection();
			Query query = new Query(KcbDangkySokham.Schema);
			kcbDangkySokhamCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbDangkySokhamCollection;
		}

		// Token: 0x0600136D RID: 4973 RVA: 0x00048BEC File Offset: 0x00046DEC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDangkySokhamCollection FetchByID(object IdSokcb)
		{
			return new KcbDangkySokhamCollection().Where("id_sokcb", IdSokcb).Load();
		}

		// Token: 0x0600136E RID: 4974 RVA: 0x00048C18 File Offset: 0x00046E18
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDangkySokhamCollection FetchByQuery(Query qry)
		{
			KcbDangkySokhamCollection kcbDangkySokhamCollection = new KcbDangkySokhamCollection();
			kcbDangkySokhamCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbDangkySokhamCollection;
		}

		// Token: 0x0600136F RID: 4975 RVA: 0x00048C40 File Offset: 0x00046E40
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdSokcb)
		{
			return ActiveRecord<KcbDangkySokham>.Delete(IdSokcb) == 1;
		}

		// Token: 0x06001370 RID: 4976 RVA: 0x00048C5C File Offset: 0x00046E5C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdSokcb)
		{
			return ActiveRecord<KcbDangkySokham>.Destroy(IdSokcb) == 1;
		}

		// Token: 0x06001371 RID: 4977 RVA: 0x00048C78 File Offset: 0x00046E78
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdBenhnhan, string MaLuotkham, string MaSokcb, decimal DonGia, decimal BhytChitra, decimal BnhanChitra, decimal PtramBhytGoc, decimal PtramBhyt, decimal PhuThu, byte TrangthaiThanhtoan, long? IdThanhtoan, DateTime? NgayThanhtoan, string NguoiThanhtoan, byte TuTuc, string MaDoituongkcb, short IdDoituongkcb, byte IdLoaidoituongkcb, short IdKhoakcb, short? IdNhanvien, int? IdGoi, byte? TrongGoi, byte? NguonThanhtoan, byte? Noitru, long? IdLichsuDoituongKcb, string MatheBhyt, DateTime NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua)
		{
			new KcbDangkySokham
			{
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				MaSokcb = MaSokcb,
				DonGia = DonGia,
				BhytChitra = BhytChitra,
				BnhanChitra = BnhanChitra,
				PtramBhytGoc = PtramBhytGoc,
				PtramBhyt = PtramBhyt,
				PhuThu = PhuThu,
				TrangthaiThanhtoan = TrangthaiThanhtoan,
				IdThanhtoan = IdThanhtoan,
				NgayThanhtoan = NgayThanhtoan,
				NguoiThanhtoan = NguoiThanhtoan,
				TuTuc = TuTuc,
				MaDoituongkcb = MaDoituongkcb,
				IdDoituongkcb = IdDoituongkcb,
				IdLoaidoituongkcb = IdLoaidoituongkcb,
				IdKhoakcb = IdKhoakcb,
				IdNhanvien = IdNhanvien,
				IdGoi = IdGoi,
				TrongGoi = TrongGoi,
				NguonThanhtoan = NguonThanhtoan,
				Noitru = Noitru,
				IdLichsuDoituongKcb = IdLichsuDoituongKcb,
				MatheBhyt = MatheBhyt,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua
			}.Save(this.UserName);
		}

		// Token: 0x06001372 RID: 4978 RVA: 0x00048D9C File Offset: 0x00046F9C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdSokcb, long IdBenhnhan, string MaLuotkham, string MaSokcb, decimal DonGia, decimal BhytChitra, decimal BnhanChitra, decimal PtramBhytGoc, decimal PtramBhyt, decimal PhuThu, byte TrangthaiThanhtoan, long? IdThanhtoan, DateTime? NgayThanhtoan, string NguoiThanhtoan, byte TuTuc, string MaDoituongkcb, short IdDoituongkcb, byte IdLoaidoituongkcb, short IdKhoakcb, short? IdNhanvien, int? IdGoi, byte? TrongGoi, byte? NguonThanhtoan, byte? Noitru, long? IdLichsuDoituongKcb, string MatheBhyt, DateTime NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua)
		{
			KcbDangkySokham kcbDangkySokham = new KcbDangkySokham();
			kcbDangkySokham.MarkOld();
			kcbDangkySokham.IsLoaded = true;
			kcbDangkySokham.IdSokcb = IdSokcb;
			kcbDangkySokham.IdBenhnhan = IdBenhnhan;
			kcbDangkySokham.MaLuotkham = MaLuotkham;
			kcbDangkySokham.MaSokcb = MaSokcb;
			kcbDangkySokham.DonGia = DonGia;
			kcbDangkySokham.BhytChitra = BhytChitra;
			kcbDangkySokham.BnhanChitra = BnhanChitra;
			kcbDangkySokham.PtramBhytGoc = PtramBhytGoc;
			kcbDangkySokham.PtramBhyt = PtramBhyt;
			kcbDangkySokham.PhuThu = PhuThu;
			kcbDangkySokham.TrangthaiThanhtoan = TrangthaiThanhtoan;
			kcbDangkySokham.IdThanhtoan = IdThanhtoan;
			kcbDangkySokham.NgayThanhtoan = NgayThanhtoan;
			kcbDangkySokham.NguoiThanhtoan = NguoiThanhtoan;
			kcbDangkySokham.TuTuc = TuTuc;
			kcbDangkySokham.MaDoituongkcb = MaDoituongkcb;
			kcbDangkySokham.IdDoituongkcb = IdDoituongkcb;
			kcbDangkySokham.IdLoaidoituongkcb = IdLoaidoituongkcb;
			kcbDangkySokham.IdKhoakcb = IdKhoakcb;
			kcbDangkySokham.IdNhanvien = IdNhanvien;
			kcbDangkySokham.IdGoi = IdGoi;
			kcbDangkySokham.TrongGoi = TrongGoi;
			kcbDangkySokham.NguonThanhtoan = NguonThanhtoan;
			kcbDangkySokham.Noitru = Noitru;
			kcbDangkySokham.IdLichsuDoituongKcb = IdLichsuDoituongKcb;
			kcbDangkySokham.MatheBhyt = MatheBhyt;
			kcbDangkySokham.NgayTao = NgayTao;
			kcbDangkySokham.NguoiTao = NguoiTao;
			kcbDangkySokham.NgaySua = NgaySua;
			kcbDangkySokham.NguoiSua = NguoiSua;
			kcbDangkySokham.Save(this.UserName);
		}

		// Token: 0x0400042D RID: 1069
		private KcbDangkySokham thisSchemaLoad = new KcbDangkySokham();

		// Token: 0x0400042E RID: 1070
		private string userName = string.Empty;
	}
}
