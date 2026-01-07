using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001CD RID: 461
	[DataObject]
	public class QheNhomnhanvienQuyensudungController
	{
		// Token: 0x17001661 RID: 5729
		// (get) Token: 0x06003BC7 RID: 15303 RVA: 0x000DF3CC File Offset: 0x000DD5CC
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

		// Token: 0x06003BC8 RID: 15304 RVA: 0x000DF43C File Offset: 0x000DD63C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheNhomnhanvienQuyensudungCollection FetchAll()
		{
			QheNhomnhanvienQuyensudungCollection qheNhomnhanvienQuyensudungCollection = new QheNhomnhanvienQuyensudungCollection();
			Query query = new Query(QheNhomnhanvienQuyensudung.Schema);
			qheNhomnhanvienQuyensudungCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheNhomnhanvienQuyensudungCollection;
		}

		// Token: 0x06003BC9 RID: 15305 RVA: 0x000DF470 File Offset: 0x000DD670
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhomnhanvienQuyensudungCollection FetchByID(object MaNhom)
		{
			return new QheNhomnhanvienQuyensudungCollection().Where("ma_nhom", MaNhom).Load();
		}

		// Token: 0x06003BCA RID: 15306 RVA: 0x000DF49C File Offset: 0x000DD69C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhomnhanvienQuyensudungCollection FetchByQuery(Query qry)
		{
			QheNhomnhanvienQuyensudungCollection qheNhomnhanvienQuyensudungCollection = new QheNhomnhanvienQuyensudungCollection();
			qheNhomnhanvienQuyensudungCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheNhomnhanvienQuyensudungCollection;
		}

		// Token: 0x06003BCB RID: 15307 RVA: 0x000DF4C4 File Offset: 0x000DD6C4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaNhom)
		{
			return ActiveRecord<QheNhomnhanvienQuyensudung>.Delete(MaNhom) == 1;
		}

		// Token: 0x06003BCC RID: 15308 RVA: 0x000DF4E0 File Offset: 0x000DD6E0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaNhom)
		{
			return ActiveRecord<QheNhomnhanvienQuyensudung>.Destroy(MaNhom) == 1;
		}

		// Token: 0x06003BCD RID: 15309 RVA: 0x000DF4FC File Offset: 0x000DD6FC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string MaNhom, string MaQuyen)
		{
			Query query = new Query(QheNhomnhanvienQuyensudung.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("MaNhom", MaNhom).AND("MaQuyen", MaQuyen);
			query.Execute();
			return true;
		}

		// Token: 0x06003BCE RID: 15310 RVA: 0x000DF544 File Offset: 0x000DD744
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaNhom, string MaQuyen)
		{
			new QheNhomnhanvienQuyensudung
			{
				MaNhom = MaNhom,
				MaQuyen = MaQuyen
			}.Save(this.UserName);
		}

		// Token: 0x06003BCF RID: 15311 RVA: 0x000DF578 File Offset: 0x000DD778
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaNhom, string MaQuyen)
		{
			QheNhomnhanvienQuyensudung qheNhomnhanvienQuyensudung = new QheNhomnhanvienQuyensudung();
			qheNhomnhanvienQuyensudung.MarkOld();
			qheNhomnhanvienQuyensudung.IsLoaded = true;
			qheNhomnhanvienQuyensudung.MaNhom = MaNhom;
			qheNhomnhanvienQuyensudung.MaQuyen = MaQuyen;
			qheNhomnhanvienQuyensudung.Save(this.UserName);
		}

		// Token: 0x04000C1D RID: 3101
		private QheNhomnhanvienQuyensudung thisSchemaLoad = new QheNhomnhanvienQuyensudung();

		// Token: 0x04000C1E RID: 3102
		private string userName = string.Empty;
	}
}
