using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200000D RID: 13
	[DataObject]
	public class DmucBenhController
	{
		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00004878 File Offset: 0x00002A78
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

		// Token: 0x060000EF RID: 239 RVA: 0x000048E8 File Offset: 0x00002AE8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucBenhCollection FetchAll()
		{
			DmucBenhCollection dmucBenhCollection = new DmucBenhCollection();
			Query query = new Query(DmucBenh.Schema);
			dmucBenhCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucBenhCollection;
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x0000491C File Offset: 0x00002B1C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucBenhCollection FetchByID(object IdBenh)
		{
			return new DmucBenhCollection().Where("id_benh", IdBenh).Load();
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00004948 File Offset: 0x00002B48
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucBenhCollection FetchByQuery(Query qry)
		{
			DmucBenhCollection dmucBenhCollection = new DmucBenhCollection();
			dmucBenhCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucBenhCollection;
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00004970 File Offset: 0x00002B70
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdBenh)
		{
			return ActiveRecord<DmucBenh>.Delete(IdBenh) == 1;
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x0000498C File Offset: 0x00002B8C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdBenh)
		{
			return ActiveRecord<DmucBenh>.Destroy(IdBenh) == 1;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x000049A8 File Offset: 0x00002BA8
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

		// Token: 0x060000F5 RID: 245 RVA: 0x000049F4 File Offset: 0x00002BF4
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

		// Token: 0x040000B1 RID: 177
		private DmucBenh thisSchemaLoad = new DmucBenh();

		// Token: 0x040000B2 RID: 178
		private string userName = string.Empty;
	}
}
