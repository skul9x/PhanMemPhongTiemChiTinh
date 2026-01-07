using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200001D RID: 29
	[DataObject]
	public class DmucChidanKedonthuocController
	{
		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600023C RID: 572 RVA: 0x00008164 File Offset: 0x00006364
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

		// Token: 0x0600023D RID: 573 RVA: 0x000081D4 File Offset: 0x000063D4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucChidanKedonthuocCollection FetchAll()
		{
			DmucChidanKedonthuocCollection dmucChidanKedonthuocCollection = new DmucChidanKedonthuocCollection();
			Query query = new Query(DmucChidanKedonthuoc.Schema);
			dmucChidanKedonthuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucChidanKedonthuocCollection;
		}

		// Token: 0x0600023E RID: 574 RVA: 0x00008208 File Offset: 0x00006408
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucChidanKedonthuocCollection FetchByID(object Id)
		{
			return new DmucChidanKedonthuocCollection().Where("Id", Id).Load();
		}

		// Token: 0x0600023F RID: 575 RVA: 0x00008234 File Offset: 0x00006434
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucChidanKedonthuocCollection FetchByQuery(Query qry)
		{
			DmucChidanKedonthuocCollection dmucChidanKedonthuocCollection = new DmucChidanKedonthuocCollection();
			dmucChidanKedonthuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucChidanKedonthuocCollection;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000825C File Offset: 0x0000645C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DmucChidanKedonthuoc>.Delete(Id) == 1;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00008278 File Offset: 0x00006478
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DmucChidanKedonthuoc>.Destroy(Id) == 1;
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00008294 File Offset: 0x00006494
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(short IdBacsi, int IdThuoc, int SoLuong, string SoluongDung, string SolanDung, string CachDung, string ChidanThem)
		{
			new DmucChidanKedonthuoc
			{
				IdBacsi = IdBacsi,
				IdThuoc = IdThuoc,
				SoLuong = SoLuong,
				SoluongDung = SoluongDung,
				SolanDung = SolanDung,
				CachDung = CachDung,
				ChidanThem = ChidanThem
			}.Save(this.UserName);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x000082F4 File Offset: 0x000064F4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, short IdBacsi, int IdThuoc, int SoLuong, string SoluongDung, string SolanDung, string CachDung, string ChidanThem)
		{
			DmucChidanKedonthuoc dmucChidanKedonthuoc = new DmucChidanKedonthuoc();
			dmucChidanKedonthuoc.MarkOld();
			dmucChidanKedonthuoc.IsLoaded = true;
			dmucChidanKedonthuoc.Id = Id;
			dmucChidanKedonthuoc.IdBacsi = IdBacsi;
			dmucChidanKedonthuoc.IdThuoc = IdThuoc;
			dmucChidanKedonthuoc.SoLuong = SoLuong;
			dmucChidanKedonthuoc.SoluongDung = SoluongDung;
			dmucChidanKedonthuoc.SolanDung = SolanDung;
			dmucChidanKedonthuoc.CachDung = CachDung;
			dmucChidanKedonthuoc.ChidanThem = ChidanThem;
			dmucChidanKedonthuoc.Save(this.UserName);
		}

		// Token: 0x040000D4 RID: 212
		private DmucChidanKedonthuoc thisSchemaLoad = new DmucChidanKedonthuoc();

		// Token: 0x040000D5 RID: 213
		private string userName = string.Empty;
	}
}
