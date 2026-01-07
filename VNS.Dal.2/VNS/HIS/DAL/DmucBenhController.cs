using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000011 RID: 17
	[DataObject]
	public class DmucBenhController
	{
		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600017E RID: 382 RVA: 0x00006218 File Offset: 0x00004418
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

		// Token: 0x0600017F RID: 383 RVA: 0x00006288 File Offset: 0x00004488
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucBenhCollection FetchAll()
		{
			DmucBenhCollection dmucBenhCollection = new DmucBenhCollection();
			Query query = new Query(DmucBenh.Schema);
			dmucBenhCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucBenhCollection;
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000062BC File Offset: 0x000044BC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucBenhCollection FetchByID(object IdBenh)
		{
			return new DmucBenhCollection().Where("id_benh", IdBenh).Load();
		}

		// Token: 0x06000181 RID: 385 RVA: 0x000062E8 File Offset: 0x000044E8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucBenhCollection FetchByQuery(Query qry)
		{
			DmucBenhCollection dmucBenhCollection = new DmucBenhCollection();
			dmucBenhCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucBenhCollection;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00006310 File Offset: 0x00004510
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdBenh)
		{
			return ActiveRecord<DmucBenh>.Delete(IdBenh) == 1;
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000632C File Offset: 0x0000452C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdBenh)
		{
			return ActiveRecord<DmucBenh>.Destroy(IdBenh) == 1;
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00006348 File Offset: 0x00004548
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaBenh, string MaLoaibenh, string TenBenh, string MotaThem, string Viettat)
		{
			new DmucBenh
			{
				MaBenh = MaBenh,
				MaLoaibenh = MaLoaibenh,
				TenBenh = TenBenh,
				MotaThem = MotaThem,
				Viettat = Viettat
			}.Save(this.UserName);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x00006394 File Offset: 0x00004594
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdBenh, string MaBenh, string MaLoaibenh, string TenBenh, string MotaThem, string Viettat)
		{
			DmucBenh dmucBenh = new DmucBenh();
			dmucBenh.MarkOld();
			dmucBenh.IsLoaded = true;
			dmucBenh.IdBenh = IdBenh;
			dmucBenh.MaBenh = MaBenh;
			dmucBenh.MaLoaibenh = MaLoaibenh;
			dmucBenh.TenBenh = TenBenh;
			dmucBenh.MotaThem = MotaThem;
			dmucBenh.Viettat = Viettat;
			dmucBenh.Save(this.UserName);
		}

		// Token: 0x040000F4 RID: 244
		private DmucBenh thisSchemaLoad = new DmucBenh();

		// Token: 0x040000F5 RID: 245
		private string userName = string.Empty;
	}
}
