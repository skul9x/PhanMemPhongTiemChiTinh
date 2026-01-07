using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000145 RID: 325
	[DataObject]
	public class QheNhomnhanvienQuyensudungController
	{
		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06002836 RID: 10294 RVA: 0x00094408 File Offset: 0x00092608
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

		// Token: 0x06002837 RID: 10295 RVA: 0x00094478 File Offset: 0x00092678
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheNhomnhanvienQuyensudungCollection FetchAll()
		{
			QheNhomnhanvienQuyensudungCollection qheNhomnhanvienQuyensudungCollection = new QheNhomnhanvienQuyensudungCollection();
			Query query = new Query(QheNhomnhanvienQuyensudung.Schema);
			qheNhomnhanvienQuyensudungCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheNhomnhanvienQuyensudungCollection;
		}

		// Token: 0x06002838 RID: 10296 RVA: 0x000944AC File Offset: 0x000926AC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhomnhanvienQuyensudungCollection FetchByID(object MaNhom)
		{
			return new QheNhomnhanvienQuyensudungCollection().Where("ma_nhom", MaNhom).Load();
		}

		// Token: 0x06002839 RID: 10297 RVA: 0x000944D8 File Offset: 0x000926D8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhomnhanvienQuyensudungCollection FetchByQuery(Query qry)
		{
			QheNhomnhanvienQuyensudungCollection qheNhomnhanvienQuyensudungCollection = new QheNhomnhanvienQuyensudungCollection();
			qheNhomnhanvienQuyensudungCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheNhomnhanvienQuyensudungCollection;
		}

		// Token: 0x0600283A RID: 10298 RVA: 0x00094500 File Offset: 0x00092700
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaNhom)
		{
			return ActiveRecord<QheNhomnhanvienQuyensudung>.Delete(MaNhom) == 1;
		}

		// Token: 0x0600283B RID: 10299 RVA: 0x0009451C File Offset: 0x0009271C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaNhom)
		{
			return ActiveRecord<QheNhomnhanvienQuyensudung>.Destroy(MaNhom) == 1;
		}

		// Token: 0x0600283C RID: 10300 RVA: 0x00094538 File Offset: 0x00092738
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string MaNhom, string MaQuyen)
		{
			Query query = new Query(QheNhomnhanvienQuyensudung.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("MaNhom", MaNhom).AND("MaQuyen", MaQuyen);
			query.Execute();
			return true;
		}

		// Token: 0x0600283D RID: 10301 RVA: 0x00094580 File Offset: 0x00092780
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaNhom, string MaQuyen)
		{
			new QheNhomnhanvienQuyensudung
			{
				MaNhom = MaNhom,
				MaQuyen = MaQuyen
			}.Save(this.UserName);
		}

		// Token: 0x0600283E RID: 10302 RVA: 0x000945B4 File Offset: 0x000927B4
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

		// Token: 0x040007FA RID: 2042
		private QheNhomnhanvienQuyensudung thisSchemaLoad = new QheNhomnhanvienQuyensudung();

		// Token: 0x040007FB RID: 2043
		private string userName = string.Empty;
	}
}
