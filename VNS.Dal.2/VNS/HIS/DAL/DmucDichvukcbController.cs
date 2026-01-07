using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000035 RID: 53
	[DataObject]
	public class DmucDichvukcbController
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x00013CC4 File Offset: 0x00011EC4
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

		// Token: 0x06000580 RID: 1408 RVA: 0x00013D34 File Offset: 0x00011F34
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucDichvukcbCollection FetchAll()
		{
			DmucDichvukcbCollection dmucDichvukcbCollection = new DmucDichvukcbCollection();
			Query query = new Query(DmucDichvukcb.Schema);
			dmucDichvukcbCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucDichvukcbCollection;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00013D68 File Offset: 0x00011F68
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDichvukcbCollection FetchByID(object IdDichvukcb)
		{
			return new DmucDichvukcbCollection().Where("id_dichvukcb", IdDichvukcb).Load();
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00013D94 File Offset: 0x00011F94
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDichvukcbCollection FetchByQuery(Query qry)
		{
			DmucDichvukcbCollection dmucDichvukcbCollection = new DmucDichvukcbCollection();
			dmucDichvukcbCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucDichvukcbCollection;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00013DBC File Offset: 0x00011FBC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDichvukcb)
		{
			return ActiveRecord<DmucDichvukcb>.Delete(IdDichvukcb) == 1;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00013DD8 File Offset: 0x00011FD8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDichvukcb)
		{
			return ActiveRecord<DmucDichvukcb>.Destroy(IdDichvukcb) == 1;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00013DF4 File Offset: 0x00011FF4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDichvukcb, string TenDichvukcb, short IdKieukham, short IdKhoaphong, short IdBacsy, short IdDoituongKcb, short IdPhongkham, decimal DonGia, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, decimal? DongiaNgoaigio, decimal? PhuthuNgoaigio, string MaDoituongKcb, int? IdPhikemtheo, int? IdPhikemtheongoaigio, string NhomBaocao, byte? TuTuc, short? SttHthi, string MotaThem, string MaBhyt, bool? HoatDong, string MaGia)
		{
			new DmucDichvukcb
			{
				MaDichvukcb = MaDichvukcb,
				TenDichvukcb = TenDichvukcb,
				IdKieukham = IdKieukham,
				IdKhoaphong = IdKhoaphong,
				IdBacsy = IdBacsy,
				IdDoituongKcb = IdDoituongKcb,
				IdPhongkham = IdPhongkham,
				DonGia = DonGia,
				PhuthuDungtuyen = PhuthuDungtuyen,
				PhuthuTraituyen = PhuthuTraituyen,
				DongiaNgoaigio = DongiaNgoaigio,
				PhuthuNgoaigio = PhuthuNgoaigio,
				MaDoituongKcb = MaDoituongKcb,
				IdPhikemtheo = IdPhikemtheo,
				IdPhikemtheongoaigio = IdPhikemtheongoaigio,
				NhomBaocao = NhomBaocao,
				TuTuc = TuTuc,
				SttHthi = SttHthi,
				MotaThem = MotaThem,
				MaBhyt = MaBhyt,
				HoatDong = HoatDong,
				MaGia = MaGia
			}.Save(this.UserName);
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00013ED8 File Offset: 0x000120D8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdDichvukcb, string MaDichvukcb, string TenDichvukcb, short IdKieukham, short IdKhoaphong, short IdBacsy, short IdDoituongKcb, short IdPhongkham, decimal DonGia, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, decimal? DongiaNgoaigio, decimal? PhuthuNgoaigio, string MaDoituongKcb, int? IdPhikemtheo, int? IdPhikemtheongoaigio, string NhomBaocao, byte? TuTuc, short? SttHthi, string MotaThem, string MaBhyt, bool? HoatDong, string MaGia)
		{
			DmucDichvukcb dmucDichvukcb = new DmucDichvukcb();
			dmucDichvukcb.MarkOld();
			dmucDichvukcb.IsLoaded = true;
			dmucDichvukcb.IdDichvukcb = IdDichvukcb;
			dmucDichvukcb.MaDichvukcb = MaDichvukcb;
			dmucDichvukcb.TenDichvukcb = TenDichvukcb;
			dmucDichvukcb.IdKieukham = IdKieukham;
			dmucDichvukcb.IdKhoaphong = IdKhoaphong;
			dmucDichvukcb.IdBacsy = IdBacsy;
			dmucDichvukcb.IdDoituongKcb = IdDoituongKcb;
			dmucDichvukcb.IdPhongkham = IdPhongkham;
			dmucDichvukcb.DonGia = DonGia;
			dmucDichvukcb.PhuthuDungtuyen = PhuthuDungtuyen;
			dmucDichvukcb.PhuthuTraituyen = PhuthuTraituyen;
			dmucDichvukcb.DongiaNgoaigio = DongiaNgoaigio;
			dmucDichvukcb.PhuthuNgoaigio = PhuthuNgoaigio;
			dmucDichvukcb.MaDoituongKcb = MaDoituongKcb;
			dmucDichvukcb.IdPhikemtheo = IdPhikemtheo;
			dmucDichvukcb.IdPhikemtheongoaigio = IdPhikemtheongoaigio;
			dmucDichvukcb.NhomBaocao = NhomBaocao;
			dmucDichvukcb.TuTuc = TuTuc;
			dmucDichvukcb.SttHthi = SttHthi;
			dmucDichvukcb.MotaThem = MotaThem;
			dmucDichvukcb.MaBhyt = MaBhyt;
			dmucDichvukcb.HoatDong = HoatDong;
			dmucDichvukcb.MaGia = MaGia;
			dmucDichvukcb.Save(this.UserName);
		}

		// Token: 0x0400019E RID: 414
		private DmucDichvukcb thisSchemaLoad = new DmucDichvukcb();

		// Token: 0x0400019F RID: 415
		private string userName = string.Empty;
	}
}
