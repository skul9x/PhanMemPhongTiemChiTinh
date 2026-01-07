using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000C9 RID: 201
	[DataObject]
	public class KcbDangkySokhamController
	{
		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06001AA9 RID: 6825 RVA: 0x000657E0 File Offset: 0x000639E0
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

		// Token: 0x06001AAA RID: 6826 RVA: 0x00065850 File Offset: 0x00063A50
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbDangkySokhamCollection FetchAll()
		{
			KcbDangkySokhamCollection kcbDangkySokhamCollection = new KcbDangkySokhamCollection();
			Query query = new Query(KcbDangkySokham.Schema);
			kcbDangkySokhamCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbDangkySokhamCollection;
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x00065884 File Offset: 0x00063A84
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDangkySokhamCollection FetchByID(object IdSokcb)
		{
			return new KcbDangkySokhamCollection().Where("id_sokcb", IdSokcb).Load();
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x000658B0 File Offset: 0x00063AB0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDangkySokhamCollection FetchByQuery(Query qry)
		{
			KcbDangkySokhamCollection kcbDangkySokhamCollection = new KcbDangkySokhamCollection();
			kcbDangkySokhamCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbDangkySokhamCollection;
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x000658D8 File Offset: 0x00063AD8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdSokcb)
		{
			return ActiveRecord<KcbDangkySokham>.Delete(IdSokcb) == 1;
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x000658F4 File Offset: 0x00063AF4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdSokcb)
		{
			return ActiveRecord<KcbDangkySokham>.Destroy(IdSokcb) == 1;
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x00065910 File Offset: 0x00063B10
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

		// Token: 0x06001AB0 RID: 6832 RVA: 0x00065A34 File Offset: 0x00063C34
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

		// Token: 0x040005EC RID: 1516
		private KcbDangkySokham thisSchemaLoad = new KcbDangkySokham();

		// Token: 0x040005ED RID: 1517
		private string userName = string.Empty;
	}
}
