using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000035 RID: 53
	[DataObject]
	public class DmucDoituongbhytController
	{
		// Token: 0x170001DB RID: 475
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x0001266C File Offset: 0x0001086C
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

		// Token: 0x06000520 RID: 1312 RVA: 0x000126DC File Offset: 0x000108DC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucDoituongbhytCollection FetchAll()
		{
			DmucDoituongbhytCollection dmucDoituongbhytCollection = new DmucDoituongbhytCollection();
			Query query = new Query(DmucDoituongbhyt.Schema);
			dmucDoituongbhytCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucDoituongbhytCollection;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x00012710 File Offset: 0x00010910
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDoituongbhytCollection FetchByID(object IdDoituongbhyt)
		{
			return new DmucDoituongbhytCollection().Where("id_doituongbhyt", IdDoituongbhyt).Load();
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0001273C File Offset: 0x0001093C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDoituongbhytCollection FetchByQuery(Query qry)
		{
			DmucDoituongbhytCollection dmucDoituongbhytCollection = new DmucDoituongbhytCollection();
			dmucDoituongbhytCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucDoituongbhytCollection;
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x00012764 File Offset: 0x00010964
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDoituongbhyt)
		{
			return ActiveRecord<DmucDoituongbhyt>.Delete(IdDoituongbhyt) == 1;
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x00012780 File Offset: 0x00010980
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDoituongbhyt)
		{
			return ActiveRecord<DmucDoituongbhyt>.Destroy(IdDoituongbhyt) == 1;
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0001279C File Offset: 0x0001099C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDoituongbhyt, string TenDoituongbhyt, string MaNhombhyt, short? IdDoituongKcb, decimal? PhantramBhyt, byte? LaygiaChung, short SttHthi, string MotaThem, string DanhsachQuyenloi)
		{
			new DmucDoituongbhyt
			{
				MaDoituongbhyt = MaDoituongbhyt,
				TenDoituongbhyt = TenDoituongbhyt,
				MaNhombhyt = MaNhombhyt,
				IdDoituongKcb = IdDoituongKcb,
				PhantramBhyt = PhantramBhyt,
				LaygiaChung = LaygiaChung,
				SttHthi = SttHthi,
				MotaThem = MotaThem,
				DanhsachQuyenloi = DanhsachQuyenloi
			}.Save(this.UserName);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0001280C File Offset: 0x00010A0C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdDoituongbhyt, string MaDoituongbhyt, string TenDoituongbhyt, string MaNhombhyt, short? IdDoituongKcb, decimal? PhantramBhyt, byte? LaygiaChung, short SttHthi, string MotaThem, string DanhsachQuyenloi)
		{
			DmucDoituongbhyt dmucDoituongbhyt = new DmucDoituongbhyt();
			dmucDoituongbhyt.MarkOld();
			dmucDoituongbhyt.IsLoaded = true;
			dmucDoituongbhyt.IdDoituongbhyt = IdDoituongbhyt;
			dmucDoituongbhyt.MaDoituongbhyt = MaDoituongbhyt;
			dmucDoituongbhyt.TenDoituongbhyt = TenDoituongbhyt;
			dmucDoituongbhyt.MaNhombhyt = MaNhombhyt;
			dmucDoituongbhyt.IdDoituongKcb = IdDoituongKcb;
			dmucDoituongbhyt.PhantramBhyt = PhantramBhyt;
			dmucDoituongbhyt.LaygiaChung = LaygiaChung;
			dmucDoituongbhyt.SttHthi = SttHthi;
			dmucDoituongbhyt.MotaThem = MotaThem;
			dmucDoituongbhyt.DanhsachQuyenloi = DanhsachQuyenloi;
			dmucDoituongbhyt.Save(this.UserName);
		}

		// Token: 0x04000158 RID: 344
		private DmucDoituongbhyt thisSchemaLoad = new DmucDoituongbhyt();

		// Token: 0x04000159 RID: 345
		private string userName = string.Empty;
	}
}
