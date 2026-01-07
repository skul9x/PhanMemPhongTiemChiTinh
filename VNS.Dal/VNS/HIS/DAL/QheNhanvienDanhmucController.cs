using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000139 RID: 313
	[DataObject]
	public class QheNhanvienDanhmucController
	{
		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x0600275E RID: 10078 RVA: 0x000924C4 File Offset: 0x000906C4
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

		// Token: 0x0600275F RID: 10079 RVA: 0x00092534 File Offset: 0x00090734
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheNhanvienDanhmucCollection FetchAll()
		{
			QheNhanvienDanhmucCollection qheNhanvienDanhmucCollection = new QheNhanvienDanhmucCollection();
			Query query = new Query(QheNhanvienDanhmuc.Schema);
			qheNhanvienDanhmucCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheNhanvienDanhmucCollection;
		}

		// Token: 0x06002760 RID: 10080 RVA: 0x00092568 File Offset: 0x00090768
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhanvienDanhmucCollection FetchByID(object IdNhanvien)
		{
			return new QheNhanvienDanhmucCollection().Where("id_nhanvien", IdNhanvien).Load();
		}

		// Token: 0x06002761 RID: 10081 RVA: 0x00092594 File Offset: 0x00090794
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheNhanvienDanhmucCollection FetchByQuery(Query qry)
		{
			QheNhanvienDanhmucCollection qheNhanvienDanhmucCollection = new QheNhanvienDanhmucCollection();
			qheNhanvienDanhmucCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheNhanvienDanhmucCollection;
		}

		// Token: 0x06002762 RID: 10082 RVA: 0x000925BC File Offset: 0x000907BC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdNhanvien)
		{
			return ActiveRecord<QheNhanvienDanhmuc>.Delete(IdNhanvien) == 1;
		}

		// Token: 0x06002763 RID: 10083 RVA: 0x000925D8 File Offset: 0x000907D8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdNhanvien)
		{
			return ActiveRecord<QheNhanvienDanhmuc>.Destroy(IdNhanvien) == 1;
		}

		// Token: 0x06002764 RID: 10084 RVA: 0x000925F4 File Offset: 0x000907F4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(short IdNhanvien, string IdDichvu, byte Loai)
		{
			Query query = new Query(QheNhanvienDanhmuc.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdNhanvien", IdNhanvien).AND("IdDichvu", IdDichvu).AND("Loai", Loai);
			query.Execute();
			return true;
		}

		// Token: 0x06002765 RID: 10085 RVA: 0x00092650 File Offset: 0x00090850
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(short IdNhanvien, string IdDichvu, byte Loai)
		{
			new QheNhanvienDanhmuc
			{
				IdNhanvien = IdNhanvien,
				IdDichvu = IdDichvu,
				Loai = Loai
			}.Save(this.UserName);
		}

		// Token: 0x06002766 RID: 10086 RVA: 0x0009268C File Offset: 0x0009088C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdNhanvien, string IdDichvu, byte Loai)
		{
			QheNhanvienDanhmuc qheNhanvienDanhmuc = new QheNhanvienDanhmuc();
			qheNhanvienDanhmuc.MarkOld();
			qheNhanvienDanhmuc.IsLoaded = true;
			qheNhanvienDanhmuc.IdNhanvien = IdNhanvien;
			qheNhanvienDanhmuc.IdDichvu = IdDichvu;
			qheNhanvienDanhmuc.Loai = Loai;
			qheNhanvienDanhmuc.Save(this.UserName);
		}

		// Token: 0x040007EC RID: 2028
		private QheNhanvienDanhmuc thisSchemaLoad = new QheNhanvienDanhmuc();

		// Token: 0x040007ED RID: 2029
		private string userName = string.Empty;
	}
}
