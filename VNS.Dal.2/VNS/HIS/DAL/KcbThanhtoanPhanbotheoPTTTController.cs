using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200011D RID: 285
	[DataObject]
	public class KcbThanhtoanPhanbotheoPTTTController
	{
		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x060026F8 RID: 9976 RVA: 0x000956FC File Offset: 0x000938FC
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

		// Token: 0x060026F9 RID: 9977 RVA: 0x0009576C File Offset: 0x0009396C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbThanhtoanPhanbotheoPTTTCollection FetchAll()
		{
			KcbThanhtoanPhanbotheoPTTTCollection kcbThanhtoanPhanbotheoPTTTCollection = new KcbThanhtoanPhanbotheoPTTTCollection();
			Query query = new Query(KcbThanhtoanPhanbotheoPTTT.Schema);
			kcbThanhtoanPhanbotheoPTTTCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbThanhtoanPhanbotheoPTTTCollection;
		}

		// Token: 0x060026FA RID: 9978 RVA: 0x000957A0 File Offset: 0x000939A0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbThanhtoanPhanbotheoPTTTCollection FetchByID(object IdThanhtoan)
		{
			return new KcbThanhtoanPhanbotheoPTTTCollection().Where("id_thanhtoan", IdThanhtoan).Load();
		}

		// Token: 0x060026FB RID: 9979 RVA: 0x000957CC File Offset: 0x000939CC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbThanhtoanPhanbotheoPTTTCollection FetchByQuery(Query qry)
		{
			KcbThanhtoanPhanbotheoPTTTCollection kcbThanhtoanPhanbotheoPTTTCollection = new KcbThanhtoanPhanbotheoPTTTCollection();
			kcbThanhtoanPhanbotheoPTTTCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbThanhtoanPhanbotheoPTTTCollection;
		}

		// Token: 0x060026FC RID: 9980 RVA: 0x000957F4 File Offset: 0x000939F4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdThanhtoan)
		{
			return ActiveRecord<KcbThanhtoanPhanbotheoPTTT>.Delete(IdThanhtoan) == 1;
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x00095810 File Offset: 0x00093A10
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdThanhtoan)
		{
			return ActiveRecord<KcbThanhtoanPhanbotheoPTTT>.Destroy(IdThanhtoan) == 1;
		}

		// Token: 0x060026FE RID: 9982 RVA: 0x0009582C File Offset: 0x00093A2C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(long IdThanhtoan, string MaPttt)
		{
			Query query = new Query(KcbThanhtoanPhanbotheoPTTT.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdThanhtoan", IdThanhtoan).AND("MaPttt", MaPttt);
			query.Execute();
			return true;
		}

		// Token: 0x060026FF RID: 9983 RVA: 0x00095878 File Offset: 0x00093A78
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

		// Token: 0x06002700 RID: 9984 RVA: 0x000958FC File Offset: 0x00093AFC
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

		// Token: 0x04000875 RID: 2165
		private KcbThanhtoanPhanbotheoPTTT thisSchemaLoad = new KcbThanhtoanPhanbotheoPTTT();

		// Token: 0x04000876 RID: 2166
		private string userName = string.Empty;
	}
}
