using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000141 RID: 321
	[DataObject]
	public class QheNhanvienQuyensudungController
	{
		// Token: 0x17000E91 RID: 3729
		// (get) Token: 0x060027F0 RID: 10224 RVA: 0x00093A34 File Offset: 0x00091C34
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

		// Token: 0x060027F1 RID: 10225 RVA: 0x00093AA4 File Offset: 0x00091CA4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheNhanvienQuyensudungCollection FetchAll()
		{
			QheNhanvienQuyensudungCollection qheNhanvienQuyensudungCollection = new QheNhanvienQuyensudungCollection();
			Query query = new Query(QheNhanvienQuyensudung.Schema);
			qheNhanvienQuyensudungCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheNhanvienQuyensudungCollection;
		}

		// Token: 0x060027F2 RID: 10226 RVA: 0x00093AD8 File Offset: 0x00091CD8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhanvienQuyensudungCollection FetchByID(object IdNhanvien)
		{
			return new QheNhanvienQuyensudungCollection().Where("id_nhanvien", IdNhanvien).Load();
		}

		// Token: 0x060027F3 RID: 10227 RVA: 0x00093B04 File Offset: 0x00091D04
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhanvienQuyensudungCollection FetchByQuery(Query qry)
		{
			QheNhanvienQuyensudungCollection qheNhanvienQuyensudungCollection = new QheNhanvienQuyensudungCollection();
			qheNhanvienQuyensudungCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheNhanvienQuyensudungCollection;
		}

		// Token: 0x060027F4 RID: 10228 RVA: 0x00093B2C File Offset: 0x00091D2C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdNhanvien)
		{
			return ActiveRecord<QheNhanvienQuyensudung>.Delete(IdNhanvien) == 1;
		}

		// Token: 0x060027F5 RID: 10229 RVA: 0x00093B48 File Offset: 0x00091D48
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdNhanvien)
		{
			return ActiveRecord<QheNhanvienQuyensudung>.Destroy(IdNhanvien) == 1;
		}

		// Token: 0x060027F6 RID: 10230 RVA: 0x00093B64 File Offset: 0x00091D64
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(short IdNhanvien, string Ma, string Loai)
		{
			Query query = new Query(QheNhanvienQuyensudung.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdNhanvien", IdNhanvien).AND("Ma", Ma).AND("Loai", Loai);
			query.Execute();
			return true;
		}

		// Token: 0x060027F7 RID: 10231 RVA: 0x00093BBC File Offset: 0x00091DBC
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

		// Token: 0x060027F8 RID: 10232 RVA: 0x00093BF8 File Offset: 0x00091DF8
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

		// Token: 0x040007F6 RID: 2038
		private QheNhanvienQuyensudung thisSchemaLoad = new QheNhanvienQuyensudung();

		// Token: 0x040007F7 RID: 2039
		private string userName = string.Empty;
	}
}
