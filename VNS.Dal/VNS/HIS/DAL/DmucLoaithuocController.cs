using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000051 RID: 81
	[DataObject]
	public class DmucLoaithuocController
	{
		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x0001AF6C File Offset: 0x0001916C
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

		// Token: 0x060007D8 RID: 2008 RVA: 0x0001AFDC File Offset: 0x000191DC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucLoaithuocCollection FetchAll()
		{
			DmucLoaithuocCollection dmucLoaithuocCollection = new DmucLoaithuocCollection();
			Query query = new Query(DmucLoaithuoc.Schema);
			dmucLoaithuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucLoaithuocCollection;
		}

		// Token: 0x060007D9 RID: 2009 RVA: 0x0001B010 File Offset: 0x00019210
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucLoaithuocCollection FetchByID(object IdLoaithuoc)
		{
			return new DmucLoaithuocCollection().Where("id_loaithuoc", IdLoaithuoc).Load();
		}

		// Token: 0x060007DA RID: 2010 RVA: 0x0001B03C File Offset: 0x0001923C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucLoaithuocCollection FetchByQuery(Query qry)
		{
			DmucLoaithuocCollection dmucLoaithuocCollection = new DmucLoaithuocCollection();
			dmucLoaithuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucLoaithuocCollection;
		}

		// Token: 0x060007DB RID: 2011 RVA: 0x0001B064 File Offset: 0x00019264
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdLoaithuoc)
		{
			return ActiveRecord<DmucLoaithuoc>.Delete(IdLoaithuoc) == 1;
		}

		// Token: 0x060007DC RID: 2012 RVA: 0x0001B080 File Offset: 0x00019280
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdLoaithuoc)
		{
			return ActiveRecord<DmucLoaithuoc>.Destroy(IdLoaithuoc) == 1;
		}

		// Token: 0x060007DD RID: 2013 RVA: 0x0001B09C File Offset: 0x0001929C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLoaithuoc, string TenLoaithuoc, short SttHthi, string MotaThem, string MaNhomthuoc, short? InRieng, string KieuThuocvattu)
		{
			new DmucLoaithuoc
			{
				MaLoaithuoc = MaLoaithuoc,
				TenLoaithuoc = TenLoaithuoc,
				SttHthi = SttHthi,
				MotaThem = MotaThem,
				MaNhomthuoc = MaNhomthuoc,
				InRieng = InRieng,
				KieuThuocvattu = KieuThuocvattu
			}.Save(this.UserName);
		}

		// Token: 0x060007DE RID: 2014 RVA: 0x0001B0FC File Offset: 0x000192FC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdLoaithuoc, string MaLoaithuoc, string TenLoaithuoc, short SttHthi, string MotaThem, string MaNhomthuoc, short? InRieng, string KieuThuocvattu)
		{
			DmucLoaithuoc dmucLoaithuoc = new DmucLoaithuoc();
			dmucLoaithuoc.MarkOld();
			dmucLoaithuoc.IsLoaded = true;
			dmucLoaithuoc.IdLoaithuoc = IdLoaithuoc;
			dmucLoaithuoc.MaLoaithuoc = MaLoaithuoc;
			dmucLoaithuoc.TenLoaithuoc = TenLoaithuoc;
			dmucLoaithuoc.SttHthi = SttHthi;
			dmucLoaithuoc.MotaThem = MotaThem;
			dmucLoaithuoc.MaNhomthuoc = MaNhomthuoc;
			dmucLoaithuoc.InRieng = InRieng;
			dmucLoaithuoc.KieuThuocvattu = KieuThuocvattu;
			dmucLoaithuoc.Save(this.UserName);
		}

		// Token: 0x040001BB RID: 443
		private DmucLoaithuoc thisSchemaLoad = new DmucLoaithuoc();

		// Token: 0x040001BC RID: 444
		private string userName = string.Empty;
	}
}
