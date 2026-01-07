using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000276 RID: 630
	[DataObject]
	public class TPhieutrathuocthuaController
	{
		// Token: 0x17001A6B RID: 6763
		// (get) Token: 0x06004DF3 RID: 19955 RVA: 0x001371B4 File Offset: 0x001353B4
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

		// Token: 0x06004DF4 RID: 19956 RVA: 0x00137224 File Offset: 0x00135424
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieutrathuocthuaCollection FetchAll()
		{
			TPhieutrathuocthuaCollection tphieutrathuocthuaCollection = new TPhieutrathuocthuaCollection();
			Query query = new Query(TPhieutrathuocthua.Schema);
			tphieutrathuocthuaCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieutrathuocthuaCollection;
		}

		// Token: 0x06004DF5 RID: 19957 RVA: 0x00137258 File Offset: 0x00135458
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieutrathuocthuaCollection FetchByID(object Id)
		{
			return new TPhieutrathuocthuaCollection().Where("Id", Id).Load();
		}

		// Token: 0x06004DF6 RID: 19958 RVA: 0x00137284 File Offset: 0x00135484
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieutrathuocthuaCollection FetchByQuery(Query qry)
		{
			TPhieutrathuocthuaCollection tphieutrathuocthuaCollection = new TPhieutrathuocthuaCollection();
			tphieutrathuocthuaCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieutrathuocthuaCollection;
		}

		// Token: 0x06004DF7 RID: 19959 RVA: 0x001372AC File Offset: 0x001354AC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<TPhieutrathuocthua>.Delete(Id) == 1;
		}

		// Token: 0x06004DF8 RID: 19960 RVA: 0x001372C8 File Offset: 0x001354C8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<TPhieutrathuocthua>.Destroy(Id) == 1;
		}

		// Token: 0x06004DF9 RID: 19961 RVA: 0x001372E4 File Offset: 0x001354E4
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

		// Token: 0x06004DFA RID: 19962 RVA: 0x00137380 File Offset: 0x00135580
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

		// Token: 0x04000E4C RID: 3660
		private TPhieutrathuocthua thisSchemaLoad = new TPhieutrathuocthua();

		// Token: 0x04000E4D RID: 3661
		private string userName = string.Empty;
	}
}
