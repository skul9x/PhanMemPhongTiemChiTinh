using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001A1 RID: 417
	[DataObject]
	public class QheBacsiKhoaphongController
	{
		// Token: 0x170015B9 RID: 5561
		// (get) Token: 0x0600382F RID: 14383 RVA: 0x000D5678 File Offset: 0x000D3878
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

		// Token: 0x06003830 RID: 14384 RVA: 0x000D56E8 File Offset: 0x000D38E8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheBacsiKhoaphongCollection FetchAll()
		{
			QheBacsiKhoaphongCollection qheBacsiKhoaphongCollection = new QheBacsiKhoaphongCollection();
			Query query = new Query(QheBacsiKhoaphong.Schema);
			qheBacsiKhoaphongCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheBacsiKhoaphongCollection;
		}

		// Token: 0x06003831 RID: 14385 RVA: 0x000D571C File Offset: 0x000D391C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheBacsiKhoaphongCollection FetchByID(object IdBacsi)
		{
			return new QheBacsiKhoaphongCollection().Where("id_bacsi", IdBacsi).Load();
		}

		// Token: 0x06003832 RID: 14386 RVA: 0x000D5748 File Offset: 0x000D3948
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheBacsiKhoaphongCollection FetchByQuery(Query qry)
		{
			QheBacsiKhoaphongCollection qheBacsiKhoaphongCollection = new QheBacsiKhoaphongCollection();
			qheBacsiKhoaphongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheBacsiKhoaphongCollection;
		}

		// Token: 0x06003833 RID: 14387 RVA: 0x000D5770 File Offset: 0x000D3970
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdBacsi)
		{
			return ActiveRecord<QheBacsiKhoaphong>.Delete(IdBacsi) == 1;
		}

		// Token: 0x06003834 RID: 14388 RVA: 0x000D578C File Offset: 0x000D398C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdBacsi)
		{
			return ActiveRecord<QheBacsiKhoaphong>.Destroy(IdBacsi) == 1;
		}

		// Token: 0x06003835 RID: 14389 RVA: 0x000D57A8 File Offset: 0x000D39A8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(int IdBacsi, int IdKhoa, int IdPhong, byte Noitru)
		{
			Query query = new Query(QheBacsiKhoaphong.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdBacsi", IdBacsi).AND("IdKhoa", IdKhoa).AND("IdPhong", IdPhong).AND("Noitru", Noitru);
			query.Execute();
			return true;
		}

		// Token: 0x06003836 RID: 14390 RVA: 0x000D5818 File Offset: 0x000D3A18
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

		// Token: 0x06003837 RID: 14391 RVA: 0x000D585C File Offset: 0x000D3A5C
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

		// Token: 0x04000BBE RID: 3006
		private QheBacsiKhoaphong thisSchemaLoad = new QheBacsiKhoaphong();

		// Token: 0x04000BBF RID: 3007
		private string userName = string.Empty;
	}
}
