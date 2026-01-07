using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000119 RID: 281
	[DataObject]
	public class QheBacsiKhoaphongController
	{
		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x060024A1 RID: 9377 RVA: 0x0008A7BC File Offset: 0x000889BC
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

		// Token: 0x060024A2 RID: 9378 RVA: 0x0008A82C File Offset: 0x00088A2C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheBacsiKhoaphongCollection FetchAll()
		{
			QheBacsiKhoaphongCollection qheBacsiKhoaphongCollection = new QheBacsiKhoaphongCollection();
			Query query = new Query(QheBacsiKhoaphong.Schema);
			qheBacsiKhoaphongCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheBacsiKhoaphongCollection;
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x0008A860 File Offset: 0x00088A60
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheBacsiKhoaphongCollection FetchByID(object IdBacsi)
		{
			return new QheBacsiKhoaphongCollection().Where("id_bacsi", IdBacsi).Load();
		}

		// Token: 0x060024A4 RID: 9380 RVA: 0x0008A88C File Offset: 0x00088A8C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheBacsiKhoaphongCollection FetchByQuery(Query qry)
		{
			QheBacsiKhoaphongCollection qheBacsiKhoaphongCollection = new QheBacsiKhoaphongCollection();
			qheBacsiKhoaphongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheBacsiKhoaphongCollection;
		}

		// Token: 0x060024A5 RID: 9381 RVA: 0x0008A8B4 File Offset: 0x00088AB4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdBacsi)
		{
			return ActiveRecord<QheBacsiKhoaphong>.Delete(IdBacsi) == 1;
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x0008A8D0 File Offset: 0x00088AD0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdBacsi)
		{
			return ActiveRecord<QheBacsiKhoaphong>.Destroy(IdBacsi) == 1;
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x0008A8EC File Offset: 0x00088AEC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(int IdBacsi, int IdKhoa, int IdPhong, byte Noitru)
		{
			Query query = new Query(QheBacsiKhoaphong.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdBacsi", IdBacsi).AND("IdKhoa", IdKhoa).AND("IdPhong", IdPhong).AND("Noitru", Noitru);
			query.Execute();
			return true;
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x0008A95C File Offset: 0x00088B5C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdBacsi, int IdKhoa, int IdPhong, byte Noitru)
		{
			new QheBacsiKhoaphong
			{
				IdBacsi = IdBacsi,
				IdKhoa = IdKhoa,
				IdPhong = IdPhong,
				Noitru = Noitru
			}.Save(this.UserName);
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x0008A9A0 File Offset: 0x00088BA0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdBacsi, int IdKhoa, int IdPhong, byte Noitru)
		{
			QheBacsiKhoaphong qheBacsiKhoaphong = new QheBacsiKhoaphong();
			qheBacsiKhoaphong.MarkOld();
			qheBacsiKhoaphong.IsLoaded = true;
			qheBacsiKhoaphong.IdBacsi = IdBacsi;
			qheBacsiKhoaphong.IdKhoa = IdKhoa;
			qheBacsiKhoaphong.IdPhong = IdPhong;
			qheBacsiKhoaphong.Noitru = Noitru;
			qheBacsiKhoaphong.Save(this.UserName);
		}

		// Token: 0x0400079C RID: 1948
		private QheBacsiKhoaphong thisSchemaLoad = new QheBacsiKhoaphong();

		// Token: 0x0400079D RID: 1949
		private string userName = string.Empty;
	}
}
