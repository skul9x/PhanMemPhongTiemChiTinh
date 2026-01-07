using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001C9 RID: 457
	[DataObject]
	public class QheNhanvienQuyensudungController
	{
		// Token: 0x1700165B RID: 5723
		// (get) Token: 0x06003B81 RID: 15233 RVA: 0x000DE9F8 File Offset: 0x000DCBF8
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

		// Token: 0x06003B82 RID: 15234 RVA: 0x000DEA68 File Offset: 0x000DCC68
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheNhanvienQuyensudungCollection FetchAll()
		{
			QheNhanvienQuyensudungCollection qheNhanvienQuyensudungCollection = new QheNhanvienQuyensudungCollection();
			Query query = new Query(QheNhanvienQuyensudung.Schema);
			qheNhanvienQuyensudungCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheNhanvienQuyensudungCollection;
		}

		// Token: 0x06003B83 RID: 15235 RVA: 0x000DEA9C File Offset: 0x000DCC9C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhanvienQuyensudungCollection FetchByID(object IdNhanvien)
		{
			return new QheNhanvienQuyensudungCollection().Where("id_nhanvien", IdNhanvien).Load();
		}

		// Token: 0x06003B84 RID: 15236 RVA: 0x000DEAC8 File Offset: 0x000DCCC8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhanvienQuyensudungCollection FetchByQuery(Query qry)
		{
			QheNhanvienQuyensudungCollection qheNhanvienQuyensudungCollection = new QheNhanvienQuyensudungCollection();
			qheNhanvienQuyensudungCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheNhanvienQuyensudungCollection;
		}

		// Token: 0x06003B85 RID: 15237 RVA: 0x000DEAF0 File Offset: 0x000DCCF0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdNhanvien)
		{
			return ActiveRecord<QheNhanvienQuyensudung>.Delete(IdNhanvien) == 1;
		}

		// Token: 0x06003B86 RID: 15238 RVA: 0x000DEB0C File Offset: 0x000DCD0C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdNhanvien)
		{
			return ActiveRecord<QheNhanvienQuyensudung>.Destroy(IdNhanvien) == 1;
		}

		// Token: 0x06003B87 RID: 15239 RVA: 0x000DEB28 File Offset: 0x000DCD28
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(short IdNhanvien, string Ma, string Loai)
		{
			Query query = new Query(QheNhanvienQuyensudung.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdNhanvien", IdNhanvien).AND("Ma", Ma).AND("Loai", Loai);
			query.Execute();
			return true;
		}

		// Token: 0x06003B88 RID: 15240 RVA: 0x000DEB80 File Offset: 0x000DCD80
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(short IdNhanvien, string Ma, string Loai)
		{
			new QheNhanvienQuyensudung
			{
				IdNhanvien = IdNhanvien,
				Ma = Ma,
				Loai = Loai
			}.Save(this.UserName);
		}

		// Token: 0x06003B89 RID: 15241 RVA: 0x000DEBBC File Offset: 0x000DCDBC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdNhanvien, string Ma, string Loai)
		{
			QheNhanvienQuyensudung qheNhanvienQuyensudung = new QheNhanvienQuyensudung();
			qheNhanvienQuyensudung.MarkOld();
			qheNhanvienQuyensudung.IsLoaded = true;
			qheNhanvienQuyensudung.IdNhanvien = IdNhanvien;
			qheNhanvienQuyensudung.Ma = Ma;
			qheNhanvienQuyensudung.Loai = Loai;
			qheNhanvienQuyensudung.Save(this.UserName);
		}

		// Token: 0x04000C19 RID: 3097
		private QheNhanvienQuyensudung thisSchemaLoad = new QheNhanvienQuyensudung();

		// Token: 0x04000C1A RID: 3098
		private string userName = string.Empty;
	}
}
