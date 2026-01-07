using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200012D RID: 301
	[DataObject]
	public class QheDoituongGoidichvuController
	{
		// Token: 0x17000E4F RID: 3663
		// (get) Token: 0x0600265E RID: 9822 RVA: 0x0008F75C File Offset: 0x0008D95C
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

		// Token: 0x0600265F RID: 9823 RVA: 0x0008F7CC File Offset: 0x0008D9CC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheDoituongGoidichvuCollection FetchAll()
		{
			QheDoituongGoidichvuCollection qheDoituongGoidichvuCollection = new QheDoituongGoidichvuCollection();
			Query query = new Query(QheDoituongGoidichvu.Schema);
			qheDoituongGoidichvuCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheDoituongGoidichvuCollection;
		}

		// Token: 0x06002660 RID: 9824 RVA: 0x0008F800 File Offset: 0x0008DA00
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongGoidichvuCollection FetchByID(object IdQuanhe)
		{
			return new QheDoituongGoidichvuCollection().Where("id_quanhe", IdQuanhe).Load();
		}

		// Token: 0x06002661 RID: 9825 RVA: 0x0008F82C File Offset: 0x0008DA2C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongGoidichvuCollection FetchByQuery(Query qry)
		{
			QheDoituongGoidichvuCollection qheDoituongGoidichvuCollection = new QheDoituongGoidichvuCollection();
			qheDoituongGoidichvuCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheDoituongGoidichvuCollection;
		}

		// Token: 0x06002662 RID: 9826 RVA: 0x0008F854 File Offset: 0x0008DA54
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdQuanhe)
		{
			return ActiveRecord<QheDoituongGoidichvu>.Delete(IdQuanhe) == 1;
		}

		// Token: 0x06002663 RID: 9827 RVA: 0x0008F870 File Offset: 0x0008DA70
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdQuanhe)
		{
			return ActiveRecord<QheDoituongGoidichvu>.Destroy(IdQuanhe) == 1;
		}

		// Token: 0x06002664 RID: 9828 RVA: 0x0008F88C File Offset: 0x0008DA8C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(short IdDoituongKcb, string MaDoituongKcb, int? IdLoaidoituongKcb, string MaGoidichvu, decimal? TyleGiam, byte KieuGiamgia, decimal? DonGia, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, string MotaThem, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string MaKhoaThuchien)
		{
			new QheDoituongGoidichvu
			{
				IdDoituongKcb = IdDoituongKcb,
				MaDoituongKcb = MaDoituongKcb,
				IdLoaidoituongKcb = IdLoaidoituongKcb,
				MaGoidichvu = MaGoidichvu,
				TyleGiam = TyleGiam,
				KieuGiamgia = KieuGiamgia,
				DonGia = DonGia,
				PhuthuDungtuyen = PhuthuDungtuyen,
				PhuthuTraituyen = PhuthuTraituyen,
				MotaThem = MotaThem,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				MaKhoaThuchien = MaKhoaThuchien
			}.Save(this.UserName);
		}

		// Token: 0x06002665 RID: 9829 RVA: 0x0008F934 File Offset: 0x0008DB34
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdQuanhe, short IdDoituongKcb, string MaDoituongKcb, int? IdLoaidoituongKcb, string MaGoidichvu, decimal? TyleGiam, byte KieuGiamgia, decimal? DonGia, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, string MotaThem, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string MaKhoaThuchien)
		{
			QheDoituongGoidichvu qheDoituongGoidichvu = new QheDoituongGoidichvu();
			qheDoituongGoidichvu.MarkOld();
			qheDoituongGoidichvu.IsLoaded = true;
			qheDoituongGoidichvu.IdQuanhe = IdQuanhe;
			qheDoituongGoidichvu.IdDoituongKcb = IdDoituongKcb;
			qheDoituongGoidichvu.MaDoituongKcb = MaDoituongKcb;
			qheDoituongGoidichvu.IdLoaidoituongKcb = IdLoaidoituongKcb;
			qheDoituongGoidichvu.MaGoidichvu = MaGoidichvu;
			qheDoituongGoidichvu.TyleGiam = TyleGiam;
			qheDoituongGoidichvu.KieuGiamgia = KieuGiamgia;
			qheDoituongGoidichvu.DonGia = DonGia;
			qheDoituongGoidichvu.PhuthuDungtuyen = PhuthuDungtuyen;
			qheDoituongGoidichvu.PhuthuTraituyen = PhuthuTraituyen;
			qheDoituongGoidichvu.MotaThem = MotaThem;
			qheDoituongGoidichvu.NgayTao = NgayTao;
			qheDoituongGoidichvu.NguoiTao = NguoiTao;
			qheDoituongGoidichvu.NgaySua = NgaySua;
			qheDoituongGoidichvu.NguoiSua = NguoiSua;
			qheDoituongGoidichvu.MaKhoaThuchien = MaKhoaThuchien;
			qheDoituongGoidichvu.Save(this.UserName);
		}

		// Token: 0x040007D0 RID: 2000
		private QheDoituongGoidichvu thisSchemaLoad = new QheDoituongGoidichvu();

		// Token: 0x040007D1 RID: 2001
		private string userName = string.Empty;
	}
}
