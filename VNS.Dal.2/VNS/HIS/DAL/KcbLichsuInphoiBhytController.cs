using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000ED RID: 237
	[DataObject]
	public class KcbLichsuInphoiBhytController
	{
		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x0600201A RID: 8218 RVA: 0x0007AF00 File Offset: 0x00079100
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

		// Token: 0x0600201B RID: 8219 RVA: 0x0007AF70 File Offset: 0x00079170
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbLichsuInphoiBhytCollection FetchAll()
		{
			KcbLichsuInphoiBhytCollection kcbLichsuInphoiBhytCollection = new KcbLichsuInphoiBhytCollection();
			Query query = new Query(KcbLichsuInphoiBhyt.Schema);
			kcbLichsuInphoiBhytCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbLichsuInphoiBhytCollection;
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x0007AFA4 File Offset: 0x000791A4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLichsuInphoiBhytCollection FetchByID(object Id)
		{
			return new KcbLichsuInphoiBhytCollection().Where("id", Id).Load();
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x0007AFD0 File Offset: 0x000791D0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLichsuInphoiBhytCollection FetchByQuery(Query qry)
		{
			KcbLichsuInphoiBhytCollection kcbLichsuInphoiBhytCollection = new KcbLichsuInphoiBhytCollection();
			kcbLichsuInphoiBhytCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbLichsuInphoiBhytCollection;
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x0007AFF8 File Offset: 0x000791F8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbLichsuInphoiBhyt>.Delete(Id) == 1;
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x0007B014 File Offset: 0x00079214
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbLichsuInphoiBhyt>.Destroy(Id) == 1;
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x0007B030 File Offset: 0x00079230
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdBenhnhan, string MaLuotkham, long IdPhieuDct, string HanhDong, int? NguoiTao, DateTime? NgayTao, string NoiDung)
		{
			new KcbLichsuInphoiBhyt
			{
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				IdPhieuDct = IdPhieuDct,
				HanhDong = HanhDong,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NoiDung = NoiDung
			}.Save(this.UserName);
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x0007B090 File Offset: 0x00079290
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, long IdBenhnhan, string MaLuotkham, long IdPhieuDct, string HanhDong, int? NguoiTao, DateTime? NgayTao, string NoiDung)
		{
			KcbLichsuInphoiBhyt kcbLichsuInphoiBhyt = new KcbLichsuInphoiBhyt();
			kcbLichsuInphoiBhyt.MarkOld();
			kcbLichsuInphoiBhyt.IsLoaded = true;
			kcbLichsuInphoiBhyt.Id = Id;
			kcbLichsuInphoiBhyt.IdBenhnhan = IdBenhnhan;
			kcbLichsuInphoiBhyt.MaLuotkham = MaLuotkham;
			kcbLichsuInphoiBhyt.IdPhieuDct = IdPhieuDct;
			kcbLichsuInphoiBhyt.HanhDong = HanhDong;
			kcbLichsuInphoiBhyt.NguoiTao = NguoiTao;
			kcbLichsuInphoiBhyt.NgayTao = NgayTao;
			kcbLichsuInphoiBhyt.NoiDung = NoiDung;
			kcbLichsuInphoiBhyt.Save(this.UserName);
		}

		// Token: 0x0400070F RID: 1807
		private KcbLichsuInphoiBhyt thisSchemaLoad = new KcbLichsuInphoiBhyt();

		// Token: 0x04000710 RID: 1808
		private string userName = string.Empty;
	}
}
