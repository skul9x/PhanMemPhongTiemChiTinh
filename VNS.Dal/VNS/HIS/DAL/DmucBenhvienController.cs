using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000011 RID: 17
	[DataObject]
	public class DmucBenhvienController
	{
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000142 RID: 322 RVA: 0x000056C8 File Offset: 0x000038C8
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

		// Token: 0x06000143 RID: 323 RVA: 0x00005738 File Offset: 0x00003938
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucBenhvienCollection FetchAll()
		{
			DmucBenhvienCollection dmucBenhvienCollection = new DmucBenhvienCollection();
			Query query = new Query(DmucBenhvien.Schema);
			dmucBenhvienCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucBenhvienCollection;
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000576C File Offset: 0x0000396C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucBenhvienCollection FetchByID(object IdBenhvien)
		{
			return new DmucBenhvienCollection().Where("id_benhvien", IdBenhvien).Load();
		}

		// Token: 0x06000145 RID: 325 RVA: 0x00005798 File Offset: 0x00003998
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucBenhvienCollection FetchByQuery(Query qry)
		{
			DmucBenhvienCollection dmucBenhvienCollection = new DmucBenhvienCollection();
			dmucBenhvienCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucBenhvienCollection;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x000057C0 File Offset: 0x000039C0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdBenhvien)
		{
			return ActiveRecord<DmucBenhvien>.Delete(IdBenhvien) == 1;
		}

		// Token: 0x06000147 RID: 327 RVA: 0x000057DC File Offset: 0x000039DC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdBenhvien)
		{
			return ActiveRecord<DmucBenhvien>.Destroy(IdBenhvien) == 1;
		}

		// Token: 0x06000148 RID: 328 RVA: 0x000057F8 File Offset: 0x000039F8
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaBenhvien, string TenBenhvien, string MaThanhpho, short? SttHthi, string Tuyen, string Ghichu)
		{
			new DmucBenhvien
			{
				MaBenhvien = MaBenhvien,
				TenBenhvien = TenBenhvien,
				MaThanhpho = MaThanhpho,
				SttHthi = SttHthi,
				Tuyen = Tuyen,
				Ghichu = Ghichu
			}.Save(this.UserName);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000584C File Offset: 0x00003A4C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdBenhvien, string MaBenhvien, string TenBenhvien, string MaThanhpho, short? SttHthi, string Tuyen, string Ghichu)
		{
			DmucBenhvien dmucBenhvien = new DmucBenhvien();
			dmucBenhvien.MarkOld();
			dmucBenhvien.IsLoaded = true;
			dmucBenhvien.IdBenhvien = IdBenhvien;
			dmucBenhvien.MaBenhvien = MaBenhvien;
			dmucBenhvien.TenBenhvien = TenBenhvien;
			dmucBenhvien.MaThanhpho = MaThanhpho;
			dmucBenhvien.SttHthi = SttHthi;
			dmucBenhvien.Tuyen = Tuyen;
			dmucBenhvien.Ghichu = Ghichu;
			dmucBenhvien.Save(this.UserName);
		}

		// Token: 0x040000BA RID: 186
		private DmucBenhvien thisSchemaLoad = new DmucBenhvien();

		// Token: 0x040000BB RID: 187
		private string userName = string.Empty;
	}
}
