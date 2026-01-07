using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000065 RID: 101
	[DataObject]
	public class DmucLoaithuocController
	{
		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000A0B RID: 2571 RVA: 0x00021EA8 File Offset: 0x000200A8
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

		// Token: 0x06000A0C RID: 2572 RVA: 0x00021F18 File Offset: 0x00020118
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucLoaithuocCollection FetchAll()
		{
			DmucLoaithuocCollection dmucLoaithuocCollection = new DmucLoaithuocCollection();
			Query query = new Query(DmucLoaithuoc.Schema);
			dmucLoaithuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucLoaithuocCollection;
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x00021F4C File Offset: 0x0002014C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucLoaithuocCollection FetchByID(object IdLoaithuoc)
		{
			return new DmucLoaithuocCollection().Where("id_loaithuoc", IdLoaithuoc).Load();
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x00021F78 File Offset: 0x00020178
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucLoaithuocCollection FetchByQuery(Query qry)
		{
			DmucLoaithuocCollection dmucLoaithuocCollection = new DmucLoaithuocCollection();
			dmucLoaithuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucLoaithuocCollection;
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x00021FA0 File Offset: 0x000201A0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdLoaithuoc)
		{
			return ActiveRecord<DmucLoaithuoc>.Delete(IdLoaithuoc) == 1;
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x00021FBC File Offset: 0x000201BC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdLoaithuoc)
		{
			return ActiveRecord<DmucLoaithuoc>.Destroy(IdLoaithuoc) == 1;
		}

		// Token: 0x06000A11 RID: 2577 RVA: 0x00021FD8 File Offset: 0x000201D8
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

		// Token: 0x06000A12 RID: 2578 RVA: 0x00022038 File Offset: 0x00020238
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

		// Token: 0x0400023E RID: 574
		private DmucLoaithuoc thisSchemaLoad = new DmucLoaithuoc();

		// Token: 0x0400023F RID: 575
		private string userName = string.Empty;
	}
}
