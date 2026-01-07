using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000049 RID: 73
	[DataObject]
	public class DmucKieudmucController
	{
		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x00018A8C File Offset: 0x00016C8C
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

		// Token: 0x06000718 RID: 1816 RVA: 0x00018AFC File Offset: 0x00016CFC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucKieudmucCollection FetchAll()
		{
			DmucKieudmucCollection dmucKieudmucCollection = new DmucKieudmucCollection();
			Query query = new Query(DmucKieudmuc.Schema);
			dmucKieudmucCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucKieudmucCollection;
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00018B30 File Offset: 0x00016D30
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucKieudmucCollection FetchByID(object Id)
		{
			return new DmucKieudmucCollection().Where("ID", Id).Load();
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00018B5C File Offset: 0x00016D5C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucKieudmucCollection FetchByQuery(Query qry)
		{
			DmucKieudmucCollection dmucKieudmucCollection = new DmucKieudmucCollection();
			dmucKieudmucCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucKieudmucCollection;
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00018B84 File Offset: 0x00016D84
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DmucKieudmuc>.Delete(Id) == 1;
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00018BA0 File Offset: 0x00016DA0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DmucKieudmuc>.Destroy(Id) == 1;
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00018BBC File Offset: 0x00016DBC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLoai, string TenLoai, byte TrangThai, string MotaThem, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new DmucKieudmuc
			{
				MaLoai = MaLoai,
				TenLoai = TenLoai,
				TrangThai = TrangThai,
				MotaThem = MotaThem,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00018C24 File Offset: 0x00016E24
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, string MaLoai, string TenLoai, byte TrangThai, string MotaThem, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			DmucKieudmuc dmucKieudmuc = new DmucKieudmuc();
			dmucKieudmuc.MarkOld();
			dmucKieudmuc.IsLoaded = true;
			dmucKieudmuc.Id = Id;
			dmucKieudmuc.MaLoai = MaLoai;
			dmucKieudmuc.TenLoai = TenLoai;
			dmucKieudmuc.TrangThai = TrangThai;
			dmucKieudmuc.MotaThem = MotaThem;
			dmucKieudmuc.NguoiTao = NguoiTao;
			dmucKieudmuc.NgayTao = NgayTao;
			dmucKieudmuc.NguoiSua = NguoiSua;
			dmucKieudmuc.NgaySua = NgaySua;
			dmucKieudmuc.Save(this.UserName);
		}

		// Token: 0x040001A1 RID: 417
		private DmucKieudmuc thisSchemaLoad = new DmucKieudmuc();

		// Token: 0x040001A2 RID: 418
		private string userName = string.Empty;
	}
}
