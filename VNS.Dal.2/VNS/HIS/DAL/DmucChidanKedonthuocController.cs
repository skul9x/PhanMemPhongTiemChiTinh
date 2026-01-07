using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000021 RID: 33
	[DataObject]
	public class DmucChidanKedonthuocController
	{
		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00009C08 File Offset: 0x00007E08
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

		// Token: 0x060002D0 RID: 720 RVA: 0x00009C78 File Offset: 0x00007E78
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucChidanKedonthuocCollection FetchAll()
		{
			DmucChidanKedonthuocCollection dmucChidanKedonthuocCollection = new DmucChidanKedonthuocCollection();
			Query query = new Query(DmucChidanKedonthuoc.Schema);
			dmucChidanKedonthuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucChidanKedonthuocCollection;
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x00009CAC File Offset: 0x00007EAC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucChidanKedonthuocCollection FetchByID(object Id)
		{
			return new DmucChidanKedonthuocCollection().Where("Id", Id).Load();
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00009CD8 File Offset: 0x00007ED8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucChidanKedonthuocCollection FetchByQuery(Query qry)
		{
			DmucChidanKedonthuocCollection dmucChidanKedonthuocCollection = new DmucChidanKedonthuocCollection();
			dmucChidanKedonthuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucChidanKedonthuocCollection;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x00009D00 File Offset: 0x00007F00
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DmucChidanKedonthuoc>.Delete(Id) == 1;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00009D1C File Offset: 0x00007F1C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DmucChidanKedonthuoc>.Destroy(Id) == 1;
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00009D38 File Offset: 0x00007F38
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

		// Token: 0x060002D6 RID: 726 RVA: 0x00009D98 File Offset: 0x00007F98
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

		// Token: 0x04000118 RID: 280
		private DmucChidanKedonthuoc thisSchemaLoad = new DmucChidanKedonthuoc();

		// Token: 0x04000119 RID: 281
		private string userName = string.Empty;
	}
}
