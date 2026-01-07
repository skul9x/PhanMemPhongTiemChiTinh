using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001C5 RID: 453
	[DataObject]
	public class QheNhanvienKhoController
	{
		// Token: 0x17001653 RID: 5715
		// (get) Token: 0x06003B38 RID: 15160 RVA: 0x000DDF48 File Offset: 0x000DC148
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

		// Token: 0x06003B39 RID: 15161 RVA: 0x000DDFB8 File Offset: 0x000DC1B8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheNhanvienKhoCollection FetchAll()
		{
			QheNhanvienKhoCollection qheNhanvienKhoCollection = new QheNhanvienKhoCollection();
			Query query = new Query(QheNhanvienKho.Schema);
			qheNhanvienKhoCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheNhanvienKhoCollection;
		}

		// Token: 0x06003B3A RID: 15162 RVA: 0x000DDFEC File Offset: 0x000DC1EC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhanvienKhoCollection FetchByID(object IdNhanvien)
		{
			return new QheNhanvienKhoCollection().Where("id_nhanvien", IdNhanvien).Load();
		}

		// Token: 0x06003B3B RID: 15163 RVA: 0x000DE018 File Offset: 0x000DC218
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhanvienKhoCollection FetchByQuery(Query qry)
		{
			QheNhanvienKhoCollection qheNhanvienKhoCollection = new QheNhanvienKhoCollection();
			qheNhanvienKhoCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheNhanvienKhoCollection;
		}

		// Token: 0x06003B3C RID: 15164 RVA: 0x000DE040 File Offset: 0x000DC240
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdNhanvien)
		{
			return ActiveRecord<QheNhanvienKho>.Delete(IdNhanvien) == 1;
		}

		// Token: 0x06003B3D RID: 15165 RVA: 0x000DE05C File Offset: 0x000DC25C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdNhanvien)
		{
			return ActiveRecord<QheNhanvienKho>.Destroy(IdNhanvien) == 1;
		}

		// Token: 0x06003B3E RID: 15166 RVA: 0x000DE078 File Offset: 0x000DC278
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(short IdNhanvien, short IdKho)
		{
			Query query = new Query(QheNhanvienKho.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdNhanvien", IdNhanvien).AND("IdKho", IdKho);
			query.Execute();
			return true;
		}

		// Token: 0x06003B3F RID: 15167 RVA: 0x000DE0C8 File Offset: 0x000DC2C8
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

		// Token: 0x06003B40 RID: 15168 RVA: 0x000DE104 File Offset: 0x000DC304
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

		// Token: 0x04000C14 RID: 3092
		private QheNhanvienKho thisSchemaLoad = new QheNhanvienKho();

		// Token: 0x04000C15 RID: 3093
		private string userName = string.Empty;
	}
}
