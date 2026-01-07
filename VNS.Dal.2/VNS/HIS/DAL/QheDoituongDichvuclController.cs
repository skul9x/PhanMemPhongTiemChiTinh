using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001B1 RID: 433
	[DataObject]
	public class QheDoituongDichvuclController
	{
		// Token: 0x170015F7 RID: 5623
		// (get) Token: 0x06003980 RID: 14720 RVA: 0x000D8F8C File Offset: 0x000D718C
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

		// Token: 0x06003981 RID: 14721 RVA: 0x000D8FFC File Offset: 0x000D71FC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheDoituongDichvuclCollection FetchAll()
		{
			QheDoituongDichvuclCollection qheDoituongDichvuclCollection = new QheDoituongDichvuclCollection();
			Query query = new Query(QheDoituongDichvucl.Schema);
			qheDoituongDichvuclCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheDoituongDichvuclCollection;
		}

		// Token: 0x06003982 RID: 14722 RVA: 0x000D9030 File Offset: 0x000D7230
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongDichvuclCollection FetchByID(object IdQuanhe)
		{
			return new QheDoituongDichvuclCollection().Where("id_quanhe", IdQuanhe).Load();
		}

		// Token: 0x06003983 RID: 14723 RVA: 0x000D905C File Offset: 0x000D725C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongDichvuclCollection FetchByQuery(Query qry)
		{
			QheDoituongDichvuclCollection qheDoituongDichvuclCollection = new QheDoituongDichvuclCollection();
			qheDoituongDichvuclCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheDoituongDichvuclCollection;
		}

		// Token: 0x06003984 RID: 14724 RVA: 0x000D9084 File Offset: 0x000D7284
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdQuanhe)
		{
			return ActiveRecord<QheDoituongDichvucl>.Delete(IdQuanhe) == 1;
		}

		// Token: 0x06003985 RID: 14725 RVA: 0x000D90A0 File Offset: 0x000D72A0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdQuanhe)
		{
			return ActiveRecord<QheDoituongDichvucl>.Destroy(IdQuanhe) == 1;
		}

		// Token: 0x06003986 RID: 14726 RVA: 0x000D90BC File Offset: 0x000D72BC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(short IdDoituongKcb, short IdDichvu, int? IdChitietdichvu, decimal? TyleGiam, byte KieuGiamgia, string MotaThem, decimal? DonGia, decimal? PhuthuDungtuyen, int? IdLoaidoituongKcb, decimal? PhuthuTraituyen, string MaDoituongKcb, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string MaKhoaThuchien, decimal? TyleTt)
		{
			new QheDoituongDichvucl
			{
				IdDoituongKcb = IdDoituongKcb,
				IdDichvu = IdDichvu,
				IdChitietdichvu = IdChitietdichvu,
				TyleGiam = TyleGiam,
				KieuGiamgia = KieuGiamgia,
				MotaThem = MotaThem,
				DonGia = DonGia,
				PhuthuDungtuyen = PhuthuDungtuyen,
				IdLoaidoituongKcb = IdLoaidoituongKcb,
				PhuthuTraituyen = PhuthuTraituyen,
				MaDoituongKcb = MaDoituongKcb,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				MaKhoaThuchien = MaKhoaThuchien,
				TyleTt = TyleTt
			}.Save(this.UserName);
		}

		// Token: 0x06003987 RID: 14727 RVA: 0x000D9174 File Offset: 0x000D7374
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdQuanhe, short IdDoituongKcb, short IdDichvu, int? IdChitietdichvu, decimal? TyleGiam, byte KieuGiamgia, string MotaThem, decimal? DonGia, decimal? PhuthuDungtuyen, int? IdLoaidoituongKcb, decimal? PhuthuTraituyen, string MaDoituongKcb, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string MaKhoaThuchien, decimal? TyleTt)
		{
			QheDoituongDichvucl qheDoituongDichvucl = new QheDoituongDichvucl();
			qheDoituongDichvucl.MarkOld();
			qheDoituongDichvucl.IsLoaded = true;
			qheDoituongDichvucl.IdQuanhe = IdQuanhe;
			qheDoituongDichvucl.IdDoituongKcb = IdDoituongKcb;
			qheDoituongDichvucl.IdDichvu = IdDichvu;
			qheDoituongDichvucl.IdChitietdichvu = IdChitietdichvu;
			qheDoituongDichvucl.TyleGiam = TyleGiam;
			qheDoituongDichvucl.KieuGiamgia = KieuGiamgia;
			qheDoituongDichvucl.MotaThem = MotaThem;
			qheDoituongDichvucl.DonGia = DonGia;
			qheDoituongDichvucl.PhuthuDungtuyen = PhuthuDungtuyen;
			qheDoituongDichvucl.IdLoaidoituongKcb = IdLoaidoituongKcb;
			qheDoituongDichvucl.PhuthuTraituyen = PhuthuTraituyen;
			qheDoituongDichvucl.MaDoituongKcb = MaDoituongKcb;
			qheDoituongDichvucl.NgayTao = NgayTao;
			qheDoituongDichvucl.NguoiTao = NguoiTao;
			qheDoituongDichvucl.NgaySua = NgaySua;
			qheDoituongDichvucl.NguoiSua = NguoiSua;
			qheDoituongDichvucl.MaKhoaThuchien = MaKhoaThuchien;
			qheDoituongDichvucl.TyleTt = TyleTt;
			qheDoituongDichvucl.Save(this.UserName);
		}

		// Token: 0x04000BE1 RID: 3041
		private QheDoituongDichvucl thisSchemaLoad = new QheDoituongDichvucl();

		// Token: 0x04000BE2 RID: 3042
		private string userName = string.Empty;
	}
}
