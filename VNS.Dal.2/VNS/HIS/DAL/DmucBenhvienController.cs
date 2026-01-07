using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000015 RID: 21
	[DataObject]
	public class DmucBenhvienController
	{
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x00007158 File Offset: 0x00005358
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

		// Token: 0x060001D6 RID: 470 RVA: 0x000071C8 File Offset: 0x000053C8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucBenhvienCollection FetchAll()
		{
			DmucBenhvienCollection dmucBenhvienCollection = new DmucBenhvienCollection();
			Query query = new Query(DmucBenhvien.Schema);
			dmucBenhvienCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucBenhvienCollection;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x000071FC File Offset: 0x000053FC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucBenhvienCollection FetchByID(object IdBenhvien)
		{
			return new DmucBenhvienCollection().Where("id_benhvien", IdBenhvien).Load();
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00007228 File Offset: 0x00005428
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucBenhvienCollection FetchByQuery(Query qry)
		{
			DmucBenhvienCollection dmucBenhvienCollection = new DmucBenhvienCollection();
			dmucBenhvienCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucBenhvienCollection;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00007250 File Offset: 0x00005450
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdBenhvien)
		{
			return ActiveRecord<DmucBenhvien>.Delete(IdBenhvien) == 1;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000726C File Offset: 0x0000546C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdBenhvien)
		{
			return ActiveRecord<DmucBenhvien>.Destroy(IdBenhvien) == 1;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00007288 File Offset: 0x00005488
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaBenhvien, string TenBenhvien, string MaThanhpho, short? SttHthi, string Tuyen, string Ghichu, bool? Trangthai)
		{
			new DmucBenhvien
			{
				MaBenhvien = MaBenhvien,
				TenBenhvien = TenBenhvien,
				MaThanhpho = MaThanhpho,
				SttHthi = SttHthi,
				Tuyen = Tuyen,
				Ghichu = Ghichu,
				Trangthai = Trangthai
			}.Save(this.UserName);
		}

		// Token: 0x060001DC RID: 476 RVA: 0x000072E8 File Offset: 0x000054E8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdBenhvien, string MaBenhvien, string TenBenhvien, string MaThanhpho, short? SttHthi, string Tuyen, string Ghichu, bool? Trangthai)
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
			dmucBenhvien.Trangthai = Trangthai;
			dmucBenhvien.Save(this.UserName);
		}

		// Token: 0x040000FE RID: 254
		private DmucBenhvien thisSchemaLoad = new DmucBenhvien();

		// Token: 0x040000FF RID: 255
		private string userName = string.Empty;
	}
}
