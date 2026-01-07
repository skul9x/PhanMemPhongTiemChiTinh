using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000B9 RID: 185
	[DataObject]
	public class KcbLichsuInphoiBhytController
	{
		// Token: 0x17000957 RID: 2391
		// (get) Token: 0x06001819 RID: 6169 RVA: 0x0005BE14 File Offset: 0x0005A014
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

		// Token: 0x0600181A RID: 6170 RVA: 0x0005BE84 File Offset: 0x0005A084
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbLichsuInphoiBhytCollection FetchAll()
		{
			KcbLichsuInphoiBhytCollection kcbLichsuInphoiBhytCollection = new KcbLichsuInphoiBhytCollection();
			Query query = new Query(KcbLichsuInphoiBhyt.Schema);
			kcbLichsuInphoiBhytCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbLichsuInphoiBhytCollection;
		}

		// Token: 0x0600181B RID: 6171 RVA: 0x0005BEB8 File Offset: 0x0005A0B8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLichsuInphoiBhytCollection FetchByID(object Id)
		{
			return new KcbLichsuInphoiBhytCollection().Where("id", Id).Load();
		}

		// Token: 0x0600181C RID: 6172 RVA: 0x0005BEE4 File Offset: 0x0005A0E4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLichsuInphoiBhytCollection FetchByQuery(Query qry)
		{
			KcbLichsuInphoiBhytCollection kcbLichsuInphoiBhytCollection = new KcbLichsuInphoiBhytCollection();
			kcbLichsuInphoiBhytCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbLichsuInphoiBhytCollection;
		}

		// Token: 0x0600181D RID: 6173 RVA: 0x0005BF0C File Offset: 0x0005A10C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbLichsuInphoiBhyt>.Delete(Id) == 1;
		}

		// Token: 0x0600181E RID: 6174 RVA: 0x0005BF28 File Offset: 0x0005A128
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbLichsuInphoiBhyt>.Destroy(Id) == 1;
		}

		// Token: 0x0600181F RID: 6175 RVA: 0x0005BF44 File Offset: 0x0005A144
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

		// Token: 0x06001820 RID: 6176 RVA: 0x0005BFA4 File Offset: 0x0005A1A4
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

		// Token: 0x04000537 RID: 1335
		private KcbLichsuInphoiBhyt thisSchemaLoad = new KcbLichsuInphoiBhyt();

		// Token: 0x04000538 RID: 1336
		private string userName = string.Empty;
	}
}
