using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000059 RID: 89
	[DataObject]
	public class DmucKieudmucController
	{
		// Token: 0x17000318 RID: 792
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x0001EC58 File Offset: 0x0001CE58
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

		// Token: 0x060008FB RID: 2299 RVA: 0x0001ECC8 File Offset: 0x0001CEC8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucKieudmucCollection FetchAll()
		{
			DmucKieudmucCollection dmucKieudmucCollection = new DmucKieudmucCollection();
			Query query = new Query(DmucKieudmuc.Schema);
			dmucKieudmucCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucKieudmucCollection;
		}

		// Token: 0x060008FC RID: 2300 RVA: 0x0001ECFC File Offset: 0x0001CEFC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucKieudmucCollection FetchByID(object Id)
		{
			return new DmucKieudmucCollection().Where("ID", Id).Load();
		}

		// Token: 0x060008FD RID: 2301 RVA: 0x0001ED28 File Offset: 0x0001CF28
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucKieudmucCollection FetchByQuery(Query qry)
		{
			DmucKieudmucCollection dmucKieudmucCollection = new DmucKieudmucCollection();
			dmucKieudmucCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucKieudmucCollection;
		}

		// Token: 0x060008FE RID: 2302 RVA: 0x0001ED50 File Offset: 0x0001CF50
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DmucKieudmuc>.Delete(Id) == 1;
		}

		// Token: 0x060008FF RID: 2303 RVA: 0x0001ED6C File Offset: 0x0001CF6C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DmucKieudmuc>.Destroy(Id) == 1;
		}

		// Token: 0x06000900 RID: 2304 RVA: 0x0001ED88 File Offset: 0x0001CF88
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLoai, string TenLoai, byte TrangThai, string MotaThem, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua, byte? DungChung)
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
				NgaySua = NgaySua,
				DungChung = DungChung
			}.Save(this.UserName);
		}

		// Token: 0x06000901 RID: 2305 RVA: 0x0001EDF8 File Offset: 0x0001CFF8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, string MaLoai, string TenLoai, byte TrangThai, string MotaThem, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua, byte? DungChung)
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
			dmucKieudmuc.DungChung = DungChung;
			dmucKieudmuc.Save(this.UserName);
		}

		// Token: 0x0400021C RID: 540
		private DmucKieudmuc thisSchemaLoad = new DmucKieudmuc();

		// Token: 0x0400021D RID: 541
		private string userName = string.Empty;
	}
}
