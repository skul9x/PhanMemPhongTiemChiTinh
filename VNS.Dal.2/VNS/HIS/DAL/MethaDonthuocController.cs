using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000159 RID: 345
	[DataObject]
	public class MethaDonthuocController
	{
		// Token: 0x1700126D RID: 4717
		// (get) Token: 0x06002F04 RID: 12036 RVA: 0x000B3908 File Offset: 0x000B1B08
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

		// Token: 0x06002F05 RID: 12037 RVA: 0x000B3978 File Offset: 0x000B1B78
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public MethaDonthuocCollection FetchAll()
		{
			MethaDonthuocCollection methaDonthuocCollection = new MethaDonthuocCollection();
			Query query = new Query(MethaDonthuoc.Schema);
			methaDonthuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return methaDonthuocCollection;
		}

		// Token: 0x06002F06 RID: 12038 RVA: 0x000B39AC File Offset: 0x000B1BAC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public MethaDonthuocCollection FetchByID(object IdDonthuoc)
		{
			return new MethaDonthuocCollection().Where("id_donthuoc", IdDonthuoc).Load();
		}

		// Token: 0x06002F07 RID: 12039 RVA: 0x000B39D8 File Offset: 0x000B1BD8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public MethaDonthuocCollection FetchByQuery(Query qry)
		{
			MethaDonthuocCollection methaDonthuocCollection = new MethaDonthuocCollection();
			methaDonthuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return methaDonthuocCollection;
		}

		// Token: 0x06002F08 RID: 12040 RVA: 0x000B3A00 File Offset: 0x000B1C00
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDonthuoc)
		{
			return ActiveRecord<MethaDonthuoc>.Delete(IdDonthuoc) == 1;
		}

		// Token: 0x06002F09 RID: 12041 RVA: 0x000B3A1C File Offset: 0x000B1C1C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDonthuoc)
		{
			return ActiveRecord<MethaDonthuoc>.Destroy(IdDonthuoc) == 1;
		}

		// Token: 0x06002F0A RID: 12042 RVA: 0x000B3A38 File Offset: 0x000B1C38
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdDonthuoc, long? IdKham, string MaDieutri, long IdBenhnhan, string MaLoaikham, string MaDonthuoc, short? IdBacsyKedon, short? IdPhongkham, byte? TrangThai, DateTime? Ngaykedon, byte? DaDung, DateTime? NgayDung, DateTime? NgayCapphat, string NguoiCapphat, string NguoiChot, DateTime? NgayChot, byte? HuyDonthuoc, DateTime? NgayHuydon, string NguoiHuydon, string LydoHuydon, byte? TrangthaiTong, long? IdHoadon, int? IdGoi, byte? TrongGoi, short? IdDoituong, long? IdThe, int? CosoDtri, string LoidanBacsy, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string IpMacSua, string IpMacTao, string LastAction)
		{
			new MethaDonthuoc
			{
				IdDonthuoc = IdDonthuoc,
				IdKham = IdKham,
				MaDieutri = MaDieutri,
				IdBenhnhan = IdBenhnhan,
				MaLoaikham = MaLoaikham,
				MaDonthuoc = MaDonthuoc,
				IdBacsyKedon = IdBacsyKedon,
				IdPhongkham = IdPhongkham,
				TrangThai = TrangThai,
				Ngaykedon = Ngaykedon,
				DaDung = DaDung,
				NgayDung = NgayDung,
				NgayCapphat = NgayCapphat,
				NguoiCapphat = NguoiCapphat,
				NguoiChot = NguoiChot,
				NgayChot = NgayChot,
				HuyDonthuoc = HuyDonthuoc,
				NgayHuydon = NgayHuydon,
				NguoiHuydon = NguoiHuydon,
				LydoHuydon = LydoHuydon,
				TrangthaiTong = TrangthaiTong,
				IdHoadon = IdHoadon,
				IdGoi = IdGoi,
				TrongGoi = TrongGoi,
				IdDoituong = IdDoituong,
				IdThe = IdThe,
				CosoDtri = CosoDtri,
				LoidanBacsy = LoidanBacsy,
				MotaThem = MotaThem,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				IpMacSua = IpMacSua,
				IpMacTao = IpMacTao,
				LastAction = LastAction
			}.Save(this.UserName);
		}

		// Token: 0x06002F0B RID: 12043 RVA: 0x000B3B9C File Offset: 0x000B1D9C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdDonthuoc, long? IdKham, string MaDieutri, long IdBenhnhan, string MaLoaikham, string MaDonthuoc, short? IdBacsyKedon, short? IdPhongkham, byte? TrangThai, DateTime? Ngaykedon, byte? DaDung, DateTime? NgayDung, DateTime? NgayCapphat, string NguoiCapphat, string NguoiChot, DateTime? NgayChot, byte? HuyDonthuoc, DateTime? NgayHuydon, string NguoiHuydon, string LydoHuydon, byte? TrangthaiTong, long? IdHoadon, int? IdGoi, byte? TrongGoi, short? IdDoituong, long? IdThe, int? CosoDtri, string LoidanBacsy, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string IpMacSua, string IpMacTao, string LastAction)
		{
			MethaDonthuoc methaDonthuoc = new MethaDonthuoc();
			methaDonthuoc.MarkOld();
			methaDonthuoc.IsLoaded = true;
			methaDonthuoc.IdDonthuoc = IdDonthuoc;
			methaDonthuoc.IdKham = IdKham;
			methaDonthuoc.MaDieutri = MaDieutri;
			methaDonthuoc.IdBenhnhan = IdBenhnhan;
			methaDonthuoc.MaLoaikham = MaLoaikham;
			methaDonthuoc.MaDonthuoc = MaDonthuoc;
			methaDonthuoc.IdBacsyKedon = IdBacsyKedon;
			methaDonthuoc.IdPhongkham = IdPhongkham;
			methaDonthuoc.TrangThai = TrangThai;
			methaDonthuoc.Ngaykedon = Ngaykedon;
			methaDonthuoc.DaDung = DaDung;
			methaDonthuoc.NgayDung = NgayDung;
			methaDonthuoc.NgayCapphat = NgayCapphat;
			methaDonthuoc.NguoiCapphat = NguoiCapphat;
			methaDonthuoc.NguoiChot = NguoiChot;
			methaDonthuoc.NgayChot = NgayChot;
			methaDonthuoc.HuyDonthuoc = HuyDonthuoc;
			methaDonthuoc.NgayHuydon = NgayHuydon;
			methaDonthuoc.NguoiHuydon = NguoiHuydon;
			methaDonthuoc.LydoHuydon = LydoHuydon;
			methaDonthuoc.TrangthaiTong = TrangthaiTong;
			methaDonthuoc.IdHoadon = IdHoadon;
			methaDonthuoc.IdGoi = IdGoi;
			methaDonthuoc.TrongGoi = TrongGoi;
			methaDonthuoc.IdDoituong = IdDoituong;
			methaDonthuoc.IdThe = IdThe;
			methaDonthuoc.CosoDtri = CosoDtri;
			methaDonthuoc.LoidanBacsy = LoidanBacsy;
			methaDonthuoc.MotaThem = MotaThem;
			methaDonthuoc.NguoiTao = NguoiTao;
			methaDonthuoc.NgayTao = NgayTao;
			methaDonthuoc.NguoiSua = NguoiSua;
			methaDonthuoc.NgaySua = NgaySua;
			methaDonthuoc.IpMacSua = IpMacSua;
			methaDonthuoc.IpMacTao = IpMacTao;
			methaDonthuoc.LastAction = LastAction;
			methaDonthuoc.Save(this.UserName);
		}

		// Token: 0x04000A06 RID: 2566
		private MethaDonthuoc thisSchemaLoad = new MethaDonthuoc();

		// Token: 0x04000A07 RID: 2567
		private string userName = string.Empty;
	}
}
