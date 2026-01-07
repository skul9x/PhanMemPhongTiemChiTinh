using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001E2 RID: 482
	[DataObject]
	public class TPhieutrathuocthuaController
	{
		// Token: 0x17001271 RID: 4721
		// (get) Token: 0x060038DE RID: 14558 RVA: 0x000DCAAC File Offset: 0x000DACAC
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

		// Token: 0x060038DF RID: 14559 RVA: 0x000DCB1C File Offset: 0x000DAD1C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieutrathuocthuaCollection FetchAll()
		{
			TPhieutrathuocthuaCollection tphieutrathuocthuaCollection = new TPhieutrathuocthuaCollection();
			Query query = new Query(TPhieutrathuocthua.Schema);
			tphieutrathuocthuaCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieutrathuocthuaCollection;
		}

		// Token: 0x060038E0 RID: 14560 RVA: 0x000DCB50 File Offset: 0x000DAD50
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieutrathuocthuaCollection FetchByID(object Id)
		{
			return new TPhieutrathuocthuaCollection().Where("Id", Id).Load();
		}

		// Token: 0x060038E1 RID: 14561 RVA: 0x000DCB7C File Offset: 0x000DAD7C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieutrathuocthuaCollection FetchByQuery(Query qry)
		{
			TPhieutrathuocthuaCollection tphieutrathuocthuaCollection = new TPhieutrathuocthuaCollection();
			tphieutrathuocthuaCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieutrathuocthuaCollection;
		}

		// Token: 0x060038E2 RID: 14562 RVA: 0x000DCBA4 File Offset: 0x000DADA4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<TPhieutrathuocthua>.Delete(Id) == 1;
		}

		// Token: 0x060038E3 RID: 14563 RVA: 0x000DCBC0 File Offset: 0x000DADC0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<TPhieutrathuocthua>.Destroy(Id) == 1;
		}

		// Token: 0x060038E4 RID: 14564 RVA: 0x000DCBDC File Offset: 0x000DADDC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaPhieu, DateTime NgayLapphieu, short NguoiLapphieu, DateTime? NgayTra, short? NguoiTra, short? NguoiNhan, short IdKhoatra, short IdKhonhan, string KieuThuocVt, byte TrangThai, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new TPhieutrathuocthua
			{
				MaPhieu = MaPhieu,
				NgayLapphieu = NgayLapphieu,
				NguoiLapphieu = NguoiLapphieu,
				NgayTra = NgayTra,
				NguoiTra = NguoiTra,
				NguoiNhan = NguoiNhan,
				IdKhoatra = IdKhoatra,
				IdKhonhan = IdKhonhan,
				KieuThuocVt = KieuThuocVt,
				TrangThai = TrangThai,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x060038E5 RID: 14565 RVA: 0x000DCC78 File Offset: 0x000DAE78
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, string MaPhieu, DateTime NgayLapphieu, short NguoiLapphieu, DateTime? NgayTra, short? NguoiTra, short? NguoiNhan, short IdKhoatra, short IdKhonhan, string KieuThuocVt, byte TrangThai, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			TPhieutrathuocthua tphieutrathuocthua = new TPhieutrathuocthua();
			tphieutrathuocthua.MarkOld();
			tphieutrathuocthua.IsLoaded = true;
			tphieutrathuocthua.Id = Id;
			tphieutrathuocthua.MaPhieu = MaPhieu;
			tphieutrathuocthua.NgayLapphieu = NgayLapphieu;
			tphieutrathuocthua.NguoiLapphieu = NguoiLapphieu;
			tphieutrathuocthua.NgayTra = NgayTra;
			tphieutrathuocthua.NguoiTra = NguoiTra;
			tphieutrathuocthua.NguoiNhan = NguoiNhan;
			tphieutrathuocthua.IdKhoatra = IdKhoatra;
			tphieutrathuocthua.IdKhonhan = IdKhonhan;
			tphieutrathuocthua.KieuThuocVt = KieuThuocVt;
			tphieutrathuocthua.TrangThai = TrangThai;
			tphieutrathuocthua.NguoiTao = NguoiTao;
			tphieutrathuocthua.NgayTao = NgayTao;
			tphieutrathuocthua.NguoiSua = NguoiSua;
			tphieutrathuocthua.NgaySua = NgaySua;
			tphieutrathuocthua.Save(this.UserName);
		}

		// Token: 0x04000A0E RID: 2574
		private TPhieutrathuocthua thisSchemaLoad = new TPhieutrathuocthua();

		// Token: 0x04000A0F RID: 2575
		private string userName = string.Empty;
	}
}
