using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000135 RID: 309
	[DataObject]
	public class QheDoituongThuocController
	{
		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06002716 RID: 10006 RVA: 0x00091980 File Offset: 0x0008FB80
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

		// Token: 0x06002717 RID: 10007 RVA: 0x000919F0 File Offset: 0x0008FBF0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheDoituongThuocCollection FetchAll()
		{
			QheDoituongThuocCollection qheDoituongThuocCollection = new QheDoituongThuocCollection();
			Query query = new Query(QheDoituongThuoc.Schema);
			qheDoituongThuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheDoituongThuocCollection;
		}

		// Token: 0x06002718 RID: 10008 RVA: 0x00091A24 File Offset: 0x0008FC24
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongThuocCollection FetchByID(object IdQuanhe)
		{
			return new QheDoituongThuocCollection().Where("id_quanhe", IdQuanhe).Load();
		}

		// Token: 0x06002719 RID: 10009 RVA: 0x00091A50 File Offset: 0x0008FC50
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongThuocCollection FetchByQuery(Query qry)
		{
			QheDoituongThuocCollection qheDoituongThuocCollection = new QheDoituongThuocCollection();
			qheDoituongThuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheDoituongThuocCollection;
		}

		// Token: 0x0600271A RID: 10010 RVA: 0x00091A78 File Offset: 0x0008FC78
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdQuanhe)
		{
			return ActiveRecord<QheDoituongThuoc>.Delete(IdQuanhe) == 1;
		}

		// Token: 0x0600271B RID: 10011 RVA: 0x00091A94 File Offset: 0x0008FC94
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdQuanhe)
		{
			return ActiveRecord<QheDoituongThuoc>.Destroy(IdQuanhe) == 1;
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x00091AB0 File Offset: 0x0008FCB0
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int? IdDoituongKcb, short? IdLoaithuoc, int IdThuoc, decimal TyleGiamgia, string KieuGiamgia, decimal DonGia, decimal? PhuthuDungtuyen, int IdLoaidoituongKcb, decimal? PhuthuTraituyen, string MaDoituongKcb, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string MaKhoaThuchien)
		{
			new QheDoituongThuoc
			{
				IdDoituongKcb = IdDoituongKcb,
				IdLoaithuoc = IdLoaithuoc,
				IdThuoc = IdThuoc,
				TyleGiamgia = TyleGiamgia,
				KieuGiamgia = KieuGiamgia,
				DonGia = DonGia,
				PhuthuDungtuyen = PhuthuDungtuyen,
				IdLoaidoituongKcb = IdLoaidoituongKcb,
				PhuthuTraituyen = PhuthuTraituyen,
				MaDoituongKcb = MaDoituongKcb,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				MaKhoaThuchien = MaKhoaThuchien
			}.Save(this.UserName);
		}

		// Token: 0x0600271D RID: 10013 RVA: 0x00091B58 File Offset: 0x0008FD58
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdQuanhe, int? IdDoituongKcb, short? IdLoaithuoc, int IdThuoc, decimal TyleGiamgia, string KieuGiamgia, decimal DonGia, decimal? PhuthuDungtuyen, int IdLoaidoituongKcb, decimal? PhuthuTraituyen, string MaDoituongKcb, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string MaKhoaThuchien)
		{
			QheDoituongThuoc qheDoituongThuoc = new QheDoituongThuoc();
			qheDoituongThuoc.MarkOld();
			qheDoituongThuoc.IsLoaded = true;
			qheDoituongThuoc.IdQuanhe = IdQuanhe;
			qheDoituongThuoc.IdDoituongKcb = IdDoituongKcb;
			qheDoituongThuoc.IdLoaithuoc = IdLoaithuoc;
			qheDoituongThuoc.IdThuoc = IdThuoc;
			qheDoituongThuoc.TyleGiamgia = TyleGiamgia;
			qheDoituongThuoc.KieuGiamgia = KieuGiamgia;
			qheDoituongThuoc.DonGia = DonGia;
			qheDoituongThuoc.PhuthuDungtuyen = PhuthuDungtuyen;
			qheDoituongThuoc.IdLoaidoituongKcb = IdLoaidoituongKcb;
			qheDoituongThuoc.PhuthuTraituyen = PhuthuTraituyen;
			qheDoituongThuoc.MaDoituongKcb = MaDoituongKcb;
			qheDoituongThuoc.NguoiTao = NguoiTao;
			qheDoituongThuoc.NgayTao = NgayTao;
			qheDoituongThuoc.NguoiSua = NguoiSua;
			qheDoituongThuoc.NgaySua = NgaySua;
			qheDoituongThuoc.MaKhoaThuchien = MaKhoaThuchien;
			qheDoituongThuoc.Save(this.UserName);
		}

		// Token: 0x040007E7 RID: 2023
		private QheDoituongThuoc thisSchemaLoad = new QheDoituongThuoc();

		// Token: 0x040007E8 RID: 2024
		private string userName = string.Empty;
	}
}
