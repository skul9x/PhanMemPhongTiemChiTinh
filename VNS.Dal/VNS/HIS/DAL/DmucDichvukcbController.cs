using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000031 RID: 49
	[DataObject]
	public class DmucDichvukcbController
	{
		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x00011450 File Offset: 0x0000F650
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

		// Token: 0x060004C3 RID: 1219 RVA: 0x000114C0 File Offset: 0x0000F6C0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucDichvukcbCollection FetchAll()
		{
			DmucDichvukcbCollection dmucDichvukcbCollection = new DmucDichvukcbCollection();
			Query query = new Query(DmucDichvukcb.Schema);
			dmucDichvukcbCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucDichvukcbCollection;
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x000114F4 File Offset: 0x0000F6F4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDichvukcbCollection FetchByID(object IdDichvukcb)
		{
			return new DmucDichvukcbCollection().Where("id_dichvukcb", IdDichvukcb).Load();
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00011520 File Offset: 0x0000F720
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDichvukcbCollection FetchByQuery(Query qry)
		{
			DmucDichvukcbCollection dmucDichvukcbCollection = new DmucDichvukcbCollection();
			dmucDichvukcbCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucDichvukcbCollection;
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00011548 File Offset: 0x0000F748
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDichvukcb)
		{
			return ActiveRecord<DmucDichvukcb>.Delete(IdDichvukcb) == 1;
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00011564 File Offset: 0x0000F764
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDichvukcb)
		{
			return ActiveRecord<DmucDichvukcb>.Destroy(IdDichvukcb) == 1;
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00011580 File Offset: 0x0000F780
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDichvukcb, string TenDichvukcb, short IdKieukham, short IdKhoaphong, short IdBacsy, short IdDoituongKcb, short IdPhongkham, decimal DonGia, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, decimal? DongiaNgoaigio, decimal? PhuthuNgoaigio, string MaDoituongKcb, int? IdPhikemtheo, int? IdPhikemtheongoaigio, string NhomBaocao, byte? TuTuc, short? SttHthi, string MotaThem)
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
				MotaThem = MotaThem
			}.Save(this.UserName);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0001164C File Offset: 0x0000F84C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdDichvukcb, string MaDichvukcb, string TenDichvukcb, short IdKieukham, short IdKhoaphong, short IdBacsy, short IdDoituongKcb, short IdPhongkham, decimal DonGia, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, decimal? DongiaNgoaigio, decimal? PhuthuNgoaigio, string MaDoituongKcb, int? IdPhikemtheo, int? IdPhikemtheongoaigio, string NhomBaocao, byte? TuTuc, short? SttHthi, string MotaThem)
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
			dmucDichvukcb.Save(this.UserName);
		}

		// Token: 0x0400014C RID: 332
		private DmucDichvukcb thisSchemaLoad = new DmucDichvukcb();

		// Token: 0x0400014D RID: 333
		private string userName = string.Empty;
	}
}
