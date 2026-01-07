using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001BD RID: 445
	[DataObject]
	public class QheDoituongThuocController
	{
		// Token: 0x17001643 RID: 5699
		// (get) Token: 0x06003AA7 RID: 15015 RVA: 0x000DC944 File Offset: 0x000DAB44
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

		// Token: 0x06003AA8 RID: 15016 RVA: 0x000DC9B4 File Offset: 0x000DABB4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheDoituongThuocCollection FetchAll()
		{
			QheDoituongThuocCollection qheDoituongThuocCollection = new QheDoituongThuocCollection();
			Query query = new Query(QheDoituongThuoc.Schema);
			qheDoituongThuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheDoituongThuocCollection;
		}

		// Token: 0x06003AA9 RID: 15017 RVA: 0x000DC9E8 File Offset: 0x000DABE8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongThuocCollection FetchByID(object IdQuanhe)
		{
			return new QheDoituongThuocCollection().Where("id_quanhe", IdQuanhe).Load();
		}

		// Token: 0x06003AAA RID: 15018 RVA: 0x000DCA14 File Offset: 0x000DAC14
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongThuocCollection FetchByQuery(Query qry)
		{
			QheDoituongThuocCollection qheDoituongThuocCollection = new QheDoituongThuocCollection();
			qheDoituongThuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheDoituongThuocCollection;
		}

		// Token: 0x06003AAB RID: 15019 RVA: 0x000DCA3C File Offset: 0x000DAC3C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdQuanhe)
		{
			return ActiveRecord<QheDoituongThuoc>.Delete(IdQuanhe) == 1;
		}

		// Token: 0x06003AAC RID: 15020 RVA: 0x000DCA58 File Offset: 0x000DAC58
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdQuanhe)
		{
			return ActiveRecord<QheDoituongThuoc>.Destroy(IdQuanhe) == 1;
		}

		// Token: 0x06003AAD RID: 15021 RVA: 0x000DCA74 File Offset: 0x000DAC74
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

		// Token: 0x06003AAE RID: 15022 RVA: 0x000DCB1C File Offset: 0x000DAD1C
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

		// Token: 0x04000C0A RID: 3082
		private QheDoituongThuoc thisSchemaLoad = new QheDoituongThuoc();

		// Token: 0x04000C0B RID: 3083
		private string userName = string.Empty;
	}
}
