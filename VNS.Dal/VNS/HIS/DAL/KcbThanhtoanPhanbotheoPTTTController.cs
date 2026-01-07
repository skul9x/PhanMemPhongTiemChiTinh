using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000E5 RID: 229
	[DataObject]
	public class KcbThanhtoanPhanbotheoPTTTController
	{
		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x06001E6D RID: 7789 RVA: 0x0007459C File Offset: 0x0007279C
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

		// Token: 0x06001E6E RID: 7790 RVA: 0x0007460C File Offset: 0x0007280C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbThanhtoanPhanbotheoPTTTCollection FetchAll()
		{
			KcbThanhtoanPhanbotheoPTTTCollection kcbThanhtoanPhanbotheoPTTTCollection = new KcbThanhtoanPhanbotheoPTTTCollection();
			Query query = new Query(KcbThanhtoanPhanbotheoPTTT.Schema);
			kcbThanhtoanPhanbotheoPTTTCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbThanhtoanPhanbotheoPTTTCollection;
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x00074640 File Offset: 0x00072840
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbThanhtoanPhanbotheoPTTTCollection FetchByID(object IdThanhtoan)
		{
			return new KcbThanhtoanPhanbotheoPTTTCollection().Where("id_thanhtoan", IdThanhtoan).Load();
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x0007466C File Offset: 0x0007286C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbThanhtoanPhanbotheoPTTTCollection FetchByQuery(Query qry)
		{
			KcbThanhtoanPhanbotheoPTTTCollection kcbThanhtoanPhanbotheoPTTTCollection = new KcbThanhtoanPhanbotheoPTTTCollection();
			kcbThanhtoanPhanbotheoPTTTCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbThanhtoanPhanbotheoPTTTCollection;
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x00074694 File Offset: 0x00072894
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdThanhtoan)
		{
			return ActiveRecord<KcbThanhtoanPhanbotheoPTTT>.Delete(IdThanhtoan) == 1;
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x000746B0 File Offset: 0x000728B0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdThanhtoan)
		{
			return ActiveRecord<KcbThanhtoanPhanbotheoPTTT>.Destroy(IdThanhtoan) == 1;
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x000746CC File Offset: 0x000728CC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(long IdThanhtoan, string MaPttt)
		{
			Query query = new Query(KcbThanhtoanPhanbotheoPTTT.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdThanhtoan", IdThanhtoan).AND("MaPttt", MaPttt);
			query.Execute();
			return true;
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x00074718 File Offset: 0x00072918
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdThanhtoan, string MaPttt, long IdBenhnhan, string MaLuotkham, byte NoiTru, decimal TongTien, decimal SoTien, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new KcbThanhtoanPhanbotheoPTTT
			{
				IdThanhtoan = IdThanhtoan,
				MaPttt = MaPttt,
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				NoiTru = NoiTru,
				TongTien = TongTien,
				SoTien = SoTien,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x0007479C File Offset: 0x0007299C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdThanhtoan, string MaPttt, long IdBenhnhan, string MaLuotkham, byte NoiTru, decimal TongTien, decimal SoTien, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			KcbThanhtoanPhanbotheoPTTT kcbThanhtoanPhanbotheoPTTT = new KcbThanhtoanPhanbotheoPTTT();
			kcbThanhtoanPhanbotheoPTTT.MarkOld();
			kcbThanhtoanPhanbotheoPTTT.IsLoaded = true;
			kcbThanhtoanPhanbotheoPTTT.IdThanhtoan = IdThanhtoan;
			kcbThanhtoanPhanbotheoPTTT.MaPttt = MaPttt;
			kcbThanhtoanPhanbotheoPTTT.IdBenhnhan = IdBenhnhan;
			kcbThanhtoanPhanbotheoPTTT.MaLuotkham = MaLuotkham;
			kcbThanhtoanPhanbotheoPTTT.NoiTru = NoiTru;
			kcbThanhtoanPhanbotheoPTTT.TongTien = TongTien;
			kcbThanhtoanPhanbotheoPTTT.SoTien = SoTien;
			kcbThanhtoanPhanbotheoPTTT.NguoiTao = NguoiTao;
			kcbThanhtoanPhanbotheoPTTT.NgayTao = NgayTao;
			kcbThanhtoanPhanbotheoPTTT.NguoiSua = NguoiSua;
			kcbThanhtoanPhanbotheoPTTT.NgaySua = NgaySua;
			kcbThanhtoanPhanbotheoPTTT.Save(this.UserName);
		}

		// Token: 0x04000682 RID: 1666
		private KcbThanhtoanPhanbotheoPTTT thisSchemaLoad = new KcbThanhtoanPhanbotheoPTTT();

		// Token: 0x04000683 RID: 1667
		private string userName = string.Empty;
	}
}
