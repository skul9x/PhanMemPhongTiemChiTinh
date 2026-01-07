using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200013D RID: 317
	[DataObject]
	public class QheNhanvienKhoController
	{
		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x060027A7 RID: 10151 RVA: 0x00092F84 File Offset: 0x00091184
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

		// Token: 0x060027A8 RID: 10152 RVA: 0x00092FF4 File Offset: 0x000911F4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheNhanvienKhoCollection FetchAll()
		{
			QheNhanvienKhoCollection qheNhanvienKhoCollection = new QheNhanvienKhoCollection();
			Query query = new Query(QheNhanvienKho.Schema);
			qheNhanvienKhoCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheNhanvienKhoCollection;
		}

		// Token: 0x060027A9 RID: 10153 RVA: 0x00093028 File Offset: 0x00091228
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhanvienKhoCollection FetchByID(object IdNhanvien)
		{
			return new QheNhanvienKhoCollection().Where("id_nhanvien", IdNhanvien).Load();
		}

		// Token: 0x060027AA RID: 10154 RVA: 0x00093054 File Offset: 0x00091254
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhanvienKhoCollection FetchByQuery(Query qry)
		{
			QheNhanvienKhoCollection qheNhanvienKhoCollection = new QheNhanvienKhoCollection();
			qheNhanvienKhoCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheNhanvienKhoCollection;
		}

		// Token: 0x060027AB RID: 10155 RVA: 0x0009307C File Offset: 0x0009127C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdNhanvien)
		{
			return ActiveRecord<QheNhanvienKho>.Delete(IdNhanvien) == 1;
		}

		// Token: 0x060027AC RID: 10156 RVA: 0x00093098 File Offset: 0x00091298
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdNhanvien)
		{
			return ActiveRecord<QheNhanvienKho>.Destroy(IdNhanvien) == 1;
		}

		// Token: 0x060027AD RID: 10157 RVA: 0x000930B4 File Offset: 0x000912B4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(short IdNhanvien, short IdKho)
		{
			Query query = new Query(QheNhanvienKho.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdNhanvien", IdNhanvien).AND("IdKho", IdKho);
			query.Execute();
			return true;
		}

		// Token: 0x060027AE RID: 10158 RVA: 0x00093104 File Offset: 0x00091304
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(short IdNhanvien, short IdKho, string MotaThem)
		{
			new QheNhanvienKho
			{
				IdNhanvien = IdNhanvien,
				IdKho = IdKho,
				MotaThem = MotaThem
			}.Save(this.UserName);
		}

		// Token: 0x060027AF RID: 10159 RVA: 0x00093140 File Offset: 0x00091340
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdNhanvien, short IdKho, string MotaThem)
		{
			QheNhanvienKho qheNhanvienKho = new QheNhanvienKho();
			qheNhanvienKho.MarkOld();
			qheNhanvienKho.IsLoaded = true;
			qheNhanvienKho.IdNhanvien = IdNhanvien;
			qheNhanvienKho.IdKho = IdKho;
			qheNhanvienKho.MotaThem = MotaThem;
			qheNhanvienKho.Save(this.UserName);
		}

		// Token: 0x040007F1 RID: 2033
		private QheNhanvienKho thisSchemaLoad = new QheNhanvienKho();

		// Token: 0x040007F2 RID: 2034
		private string userName = string.Empty;
	}
}
