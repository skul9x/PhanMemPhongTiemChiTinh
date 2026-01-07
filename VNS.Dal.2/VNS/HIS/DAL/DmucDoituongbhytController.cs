using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000039 RID: 57
	[DataObject]
	public class DmucDoituongbhytController
	{
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x00014F14 File Offset: 0x00013114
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

		// Token: 0x060005DD RID: 1501 RVA: 0x00014F84 File Offset: 0x00013184
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucDoituongbhytCollection FetchAll()
		{
			DmucDoituongbhytCollection dmucDoituongbhytCollection = new DmucDoituongbhytCollection();
			Query query = new Query(DmucDoituongbhyt.Schema);
			dmucDoituongbhytCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucDoituongbhytCollection;
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x00014FB8 File Offset: 0x000131B8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDoituongbhytCollection FetchByID(object IdDoituongbhyt)
		{
			return new DmucDoituongbhytCollection().Where("id_doituongbhyt", IdDoituongbhyt).Load();
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00014FE4 File Offset: 0x000131E4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDoituongbhytCollection FetchByQuery(Query qry)
		{
			DmucDoituongbhytCollection dmucDoituongbhytCollection = new DmucDoituongbhytCollection();
			dmucDoituongbhytCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucDoituongbhytCollection;
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001500C File Offset: 0x0001320C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDoituongbhyt)
		{
			return ActiveRecord<DmucDoituongbhyt>.Delete(IdDoituongbhyt) == 1;
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x00015028 File Offset: 0x00013228
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDoituongbhyt)
		{
			return ActiveRecord<DmucDoituongbhyt>.Destroy(IdDoituongbhyt) == 1;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x00015044 File Offset: 0x00013244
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

		// Token: 0x060005E3 RID: 1507 RVA: 0x000150B4 File Offset: 0x000132B4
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

		// Token: 0x040001AA RID: 426
		private DmucDoituongbhyt thisSchemaLoad = new DmucDoituongbhyt();

		// Token: 0x040001AB RID: 427
		private string userName = string.Empty;
	}
}
