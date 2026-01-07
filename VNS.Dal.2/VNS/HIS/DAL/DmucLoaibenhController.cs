using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000061 RID: 97
	[DataObject]
	public class DmucLoaibenhController
	{
		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x00020F64 File Offset: 0x0001F164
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

		// Token: 0x060009B5 RID: 2485 RVA: 0x00020FD4 File Offset: 0x0001F1D4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucLoaibenhCollection FetchAll()
		{
			DmucLoaibenhCollection dmucLoaibenhCollection = new DmucLoaibenhCollection();
			Query query = new Query(DmucLoaibenh.Schema);
			dmucLoaibenhCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucLoaibenhCollection;
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00021008 File Offset: 0x0001F208
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucLoaibenhCollection FetchByID(object Id)
		{
			return new DmucLoaibenhCollection().Where("Id", Id).Load();
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00021034 File Offset: 0x0001F234
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucLoaibenhCollection FetchByQuery(Query qry)
		{
			DmucLoaibenhCollection dmucLoaibenhCollection = new DmucLoaibenhCollection();
			dmucLoaibenhCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucLoaibenhCollection;
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0002105C File Offset: 0x0001F25C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DmucLoaibenh>.Delete(Id) == 1;
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x00021078 File Offset: 0x0001F278
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DmucLoaibenh>.Destroy(Id) == 1;
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x00021094 File Offset: 0x0001F294
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLoaibenh, string TenLoaibenh, string TenTienganh, int? SttHienthi, string MotaThem)
		{
			new DmucLoaibenh
			{
				MaLoaibenh = MaLoaibenh,
				TenLoaibenh = TenLoaibenh,
				TenTienganh = TenTienganh,
				SttHienthi = SttHienthi,
				MotaThem = MotaThem
			}.Save(this.UserName);
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x000210E0 File Offset: 0x0001F2E0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, string MaLoaibenh, string TenLoaibenh, string TenTienganh, int? SttHienthi, string MotaThem)
		{
			DmucLoaibenh dmucLoaibenh = new DmucLoaibenh();
			dmucLoaibenh.MarkOld();
			dmucLoaibenh.IsLoaded = true;
			dmucLoaibenh.Id = Id;
			dmucLoaibenh.MaLoaibenh = MaLoaibenh;
			dmucLoaibenh.TenLoaibenh = TenLoaibenh;
			dmucLoaibenh.TenTienganh = TenTienganh;
			dmucLoaibenh.SttHienthi = SttHienthi;
			dmucLoaibenh.MotaThem = MotaThem;
			dmucLoaibenh.Save(this.UserName);
		}

		// Token: 0x04000234 RID: 564
		private DmucLoaibenh thisSchemaLoad = new DmucLoaibenh();

		// Token: 0x04000235 RID: 565
		private string userName = string.Empty;
	}
}
