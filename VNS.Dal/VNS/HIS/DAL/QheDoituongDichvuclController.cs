using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000129 RID: 297
	[DataObject]
	public class QheDoituongDichvuclController
	{
		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x060025EF RID: 9711 RVA: 0x0008DFDC File Offset: 0x0008C1DC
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

		// Token: 0x060025F0 RID: 9712 RVA: 0x0008E04C File Offset: 0x0008C24C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheDoituongDichvuclCollection FetchAll()
		{
			QheDoituongDichvuclCollection qheDoituongDichvuclCollection = new QheDoituongDichvuclCollection();
			Query query = new Query(QheDoituongDichvucl.Schema);
			qheDoituongDichvuclCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheDoituongDichvuclCollection;
		}

		// Token: 0x060025F1 RID: 9713 RVA: 0x0008E080 File Offset: 0x0008C280
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongDichvuclCollection FetchByID(object IdQuanhe)
		{
			return new QheDoituongDichvuclCollection().Where("id_quanhe", IdQuanhe).Load();
		}

		// Token: 0x060025F2 RID: 9714 RVA: 0x0008E0AC File Offset: 0x0008C2AC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongDichvuclCollection FetchByQuery(Query qry)
		{
			QheDoituongDichvuclCollection qheDoituongDichvuclCollection = new QheDoituongDichvuclCollection();
			qheDoituongDichvuclCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheDoituongDichvuclCollection;
		}

		// Token: 0x060025F3 RID: 9715 RVA: 0x0008E0D4 File Offset: 0x0008C2D4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdQuanhe)
		{
			return ActiveRecord<QheDoituongDichvucl>.Delete(IdQuanhe) == 1;
		}

		// Token: 0x060025F4 RID: 9716 RVA: 0x0008E0F0 File Offset: 0x0008C2F0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdQuanhe)
		{
			return ActiveRecord<QheDoituongDichvucl>.Destroy(IdQuanhe) == 1;
		}

		// Token: 0x060025F5 RID: 9717 RVA: 0x0008E10C File Offset: 0x0008C30C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(short IdDoituongKcb, short IdDichvu, int? IdChitietdichvu, decimal? TyleGiam, byte KieuGiamgia, string MotaThem, decimal? DonGia, decimal? PhuthuDungtuyen, int? IdLoaidoituongKcb, decimal? PhuthuTraituyen, string MaDoituongKcb, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string MaKhoaThuchien)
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
				MaKhoaThuchien = MaKhoaThuchien
			}.Save(this.UserName);
		}

		// Token: 0x060025F6 RID: 9718 RVA: 0x0008E1BC File Offset: 0x0008C3BC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdQuanhe, short IdDoituongKcb, short IdDichvu, int? IdChitietdichvu, decimal? TyleGiam, byte KieuGiamgia, string MotaThem, decimal? DonGia, decimal? PhuthuDungtuyen, int? IdLoaidoituongKcb, decimal? PhuthuTraituyen, string MaDoituongKcb, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string MaKhoaThuchien)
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
			qheDoituongDichvucl.Save(this.UserName);
		}

		// Token: 0x040007BE RID: 1982
		private QheDoituongDichvucl thisSchemaLoad = new QheDoituongDichvucl();

		// Token: 0x040007BF RID: 1983
		private string userName = string.Empty;
	}
}
