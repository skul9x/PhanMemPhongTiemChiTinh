using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000131 RID: 305
	[DataObject]
	public class QheDoituongKhoController
	{
		// Token: 0x17000E57 RID: 3671
		// (get) Token: 0x060026A6 RID: 9894 RVA: 0x000902A0 File Offset: 0x0008E4A0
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

		// Token: 0x060026A7 RID: 9895 RVA: 0x00090310 File Offset: 0x0008E510
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheDoituongKhoCollection FetchAll()
		{
			QheDoituongKhoCollection qheDoituongKhoCollection = new QheDoituongKhoCollection();
			Query query = new Query(QheDoituongKho.Schema);
			qheDoituongKhoCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheDoituongKhoCollection;
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x00090344 File Offset: 0x0008E544
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongKhoCollection FetchByID(object MaDoituongKcb)
		{
			return new QheDoituongKhoCollection().Where("ma_doituong_kcb", MaDoituongKcb).Load();
		}

		// Token: 0x060026A9 RID: 9897 RVA: 0x00090370 File Offset: 0x0008E570
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongKhoCollection FetchByQuery(Query qry)
		{
			QheDoituongKhoCollection qheDoituongKhoCollection = new QheDoituongKhoCollection();
			qheDoituongKhoCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheDoituongKhoCollection;
		}

		// Token: 0x060026AA RID: 9898 RVA: 0x00090398 File Offset: 0x0008E598
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaDoituongKcb)
		{
			return ActiveRecord<QheDoituongKho>.Delete(MaDoituongKcb) == 1;
		}

		// Token: 0x060026AB RID: 9899 RVA: 0x000903B4 File Offset: 0x0008E5B4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaDoituongKcb)
		{
			return ActiveRecord<QheDoituongKho>.Destroy(MaDoituongKcb) == 1;
		}

		// Token: 0x060026AC RID: 9900 RVA: 0x000903D0 File Offset: 0x0008E5D0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string MaDoituongKcb, int IdKho)
		{
			Query query = new Query(QheDoituongKho.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("MaDoituongKcb", MaDoituongKcb).AND("IdKho", IdKho);
			query.Execute();
			return true;
		}

		// Token: 0x060026AD RID: 9901 RVA: 0x0009041C File Offset: 0x0008E61C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDoituongKcb, int IdKho, int? SttHthi)
		{
			new QheDoituongKho
			{
				MaDoituongKcb = MaDoituongKcb,
				IdKho = IdKho,
				SttHthi = SttHthi
			}.Save(this.UserName);
		}

		// Token: 0x060026AE RID: 9902 RVA: 0x00090458 File Offset: 0x0008E658
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaDoituongKcb, int IdKho, int? SttHthi)
		{
			QheDoituongKho qheDoituongKho = new QheDoituongKho();
			qheDoituongKho.MarkOld();
			qheDoituongKho.IsLoaded = true;
			qheDoituongKho.MaDoituongKcb = MaDoituongKcb;
			qheDoituongKho.IdKho = IdKho;
			qheDoituongKho.SttHthi = SttHthi;
			qheDoituongKho.Save(this.UserName);
		}

		// Token: 0x040007D5 RID: 2005
		private QheDoituongKho thisSchemaLoad = new QheDoituongKho();

		// Token: 0x040007D6 RID: 2006
		private string userName = string.Empty;
	}
}
