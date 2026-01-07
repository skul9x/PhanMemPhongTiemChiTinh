using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001B5 RID: 437
	[DataObject]
	public class QheDoituongGoidichvuController
	{
		// Token: 0x17001619 RID: 5657
		// (get) Token: 0x060039EF RID: 14831 RVA: 0x000DA720 File Offset: 0x000D8920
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

		// Token: 0x060039F0 RID: 14832 RVA: 0x000DA790 File Offset: 0x000D8990
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheDoituongGoidichvuCollection FetchAll()
		{
			QheDoituongGoidichvuCollection qheDoituongGoidichvuCollection = new QheDoituongGoidichvuCollection();
			Query query = new Query(QheDoituongGoidichvu.Schema);
			qheDoituongGoidichvuCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheDoituongGoidichvuCollection;
		}

		// Token: 0x060039F1 RID: 14833 RVA: 0x000DA7C4 File Offset: 0x000D89C4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongGoidichvuCollection FetchByID(object IdQuanhe)
		{
			return new QheDoituongGoidichvuCollection().Where("id_quanhe", IdQuanhe).Load();
		}

		// Token: 0x060039F2 RID: 14834 RVA: 0x000DA7F0 File Offset: 0x000D89F0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongGoidichvuCollection FetchByQuery(Query qry)
		{
			QheDoituongGoidichvuCollection qheDoituongGoidichvuCollection = new QheDoituongGoidichvuCollection();
			qheDoituongGoidichvuCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheDoituongGoidichvuCollection;
		}

		// Token: 0x060039F3 RID: 14835 RVA: 0x000DA818 File Offset: 0x000D8A18
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdQuanhe)
		{
			return ActiveRecord<QheDoituongGoidichvu>.Delete(IdQuanhe) == 1;
		}

		// Token: 0x060039F4 RID: 14836 RVA: 0x000DA834 File Offset: 0x000D8A34
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdQuanhe)
		{
			return ActiveRecord<QheDoituongGoidichvu>.Destroy(IdQuanhe) == 1;
		}

		// Token: 0x060039F5 RID: 14837 RVA: 0x000DA850 File Offset: 0x000D8A50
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

		// Token: 0x060039F6 RID: 14838 RVA: 0x000DA8F8 File Offset: 0x000D8AF8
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

		// Token: 0x04000BF3 RID: 3059
		private QheDoituongGoidichvu thisSchemaLoad = new QheDoituongGoidichvu();

		// Token: 0x04000BF4 RID: 3060
		private string userName = string.Empty;
	}
}
