using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001AE RID: 430
	[DataObject]
	public class TblKedonthuocTemptController
	{
		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x0600331E RID: 13086 RVA: 0x000C9088 File Offset: 0x000C7288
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

		// Token: 0x0600331F RID: 13087 RVA: 0x000C90F8 File Offset: 0x000C72F8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TblKedonthuocTemptCollection FetchAll()
		{
			TblKedonthuocTemptCollection tblKedonthuocTemptCollection = new TblKedonthuocTemptCollection();
			Query query = new Query(TblKedonthuocTempt.Schema);
			tblKedonthuocTemptCollection.LoadAndCloseReader(query.ExecuteReader());
			return tblKedonthuocTemptCollection;
		}

		// Token: 0x06003320 RID: 13088 RVA: 0x000C912C File Offset: 0x000C732C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TblKedonthuocTemptCollection FetchByID(object IdChitietdonthuoc)
		{
			return new TblKedonthuocTemptCollection().Where("id_chitietdonthuoc", IdChitietdonthuoc).Load();
		}

		// Token: 0x06003321 RID: 13089 RVA: 0x000C9158 File Offset: 0x000C7358
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TblKedonthuocTemptCollection FetchByQuery(Query qry)
		{
			TblKedonthuocTemptCollection tblKedonthuocTemptCollection = new TblKedonthuocTemptCollection();
			tblKedonthuocTemptCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tblKedonthuocTemptCollection;
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x000C9180 File Offset: 0x000C7380
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitietdonthuoc)
		{
			return ActiveRecord<TblKedonthuocTempt>.Delete(IdChitietdonthuoc) == 1;
		}

		// Token: 0x06003323 RID: 13091 RVA: 0x000C919C File Offset: 0x000C739C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitietdonthuoc)
		{
			return ActiveRecord<TblKedonthuocTempt>.Destroy(IdChitietdonthuoc) == 1;
		}

		// Token: 0x06003324 RID: 13092 RVA: 0x000C91B8 File Offset: 0x000C73B8
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdChitietdonthuoc, long IdDonthuoc, int IdKho, int IdThuoc, long IdThuockho, byte TrangThai, DateTime NgayKedon, int SoLuong)
		{
			new TblKedonthuocTempt
			{
				IdChitietdonthuoc = IdChitietdonthuoc,
				IdDonthuoc = IdDonthuoc,
				IdKho = IdKho,
				IdThuoc = IdThuoc,
				IdThuockho = IdThuockho,
				TrangThai = TrangThai,
				NgayKedon = NgayKedon,
				SoLuong = SoLuong
			}.Save(this.UserName);
		}

		// Token: 0x06003325 RID: 13093 RVA: 0x000C9220 File Offset: 0x000C7420
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdChitietdonthuoc, long IdDonthuoc, int IdKho, int IdThuoc, long IdThuockho, byte TrangThai, DateTime NgayKedon, int SoLuong)
		{
			TblKedonthuocTempt tblKedonthuocTempt = new TblKedonthuocTempt();
			tblKedonthuocTempt.MarkOld();
			tblKedonthuocTempt.IsLoaded = true;
			tblKedonthuocTempt.IdChitietdonthuoc = IdChitietdonthuoc;
			tblKedonthuocTempt.IdDonthuoc = IdDonthuoc;
			tblKedonthuocTempt.IdKho = IdKho;
			tblKedonthuocTempt.IdThuoc = IdThuoc;
			tblKedonthuocTempt.IdThuockho = IdThuockho;
			tblKedonthuocTempt.TrangThai = TrangThai;
			tblKedonthuocTempt.NgayKedon = NgayKedon;
			tblKedonthuocTempt.SoLuong = SoLuong;
			tblKedonthuocTempt.Save(this.UserName);
		}

		// Token: 0x0400091B RID: 2331
		private TblKedonthuocTempt thisSchemaLoad = new TblKedonthuocTempt();

		// Token: 0x0400091C RID: 2332
		private string userName = string.Empty;
	}
}
