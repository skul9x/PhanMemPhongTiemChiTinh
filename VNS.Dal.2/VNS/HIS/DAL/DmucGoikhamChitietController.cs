using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200004C RID: 76
	[DataObject]
	public class DmucGoikhamChitietController
	{
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x0001AB88 File Offset: 0x00018D88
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

		// Token: 0x060007BD RID: 1981 RVA: 0x0001ABF8 File Offset: 0x00018DF8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucGoikhamChitietCollection FetchAll()
		{
			DmucGoikhamChitietCollection dmucGoikhamChitietCollection = new DmucGoikhamChitietCollection();
			Query query = new Query(DmucGoikhamChitiet.Schema);
			dmucGoikhamChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucGoikhamChitietCollection;
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x0001AC2C File Offset: 0x00018E2C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucGoikhamChitietCollection FetchByID(object IdChitiet)
		{
			return new DmucGoikhamChitietCollection().Where("id_chitiet", IdChitiet).Load();
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x0001AC58 File Offset: 0x00018E58
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucGoikhamChitietCollection FetchByQuery(Query qry)
		{
			DmucGoikhamChitietCollection dmucGoikhamChitietCollection = new DmucGoikhamChitietCollection();
			dmucGoikhamChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucGoikhamChitietCollection;
		}

		// Token: 0x060007C0 RID: 1984 RVA: 0x0001AC80 File Offset: 0x00018E80
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitiet)
		{
			return ActiveRecord<DmucGoikhamChitiet>.Delete(IdChitiet) == 1;
		}

		// Token: 0x060007C1 RID: 1985 RVA: 0x0001AC9C File Offset: 0x00018E9C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitiet)
		{
			return ActiveRecord<DmucGoikhamChitiet>.Destroy(IdChitiet) == 1;
		}

		// Token: 0x060007C2 RID: 1986 RVA: 0x0001ACB8 File Offset: 0x00018EB8
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdGoi, int IdDichvu, int IdChitietdichvu, int SoLuong, byte KieuChitiet, byte TuTuc, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new DmucGoikhamChitiet
			{
				IdGoi = IdGoi,
				IdDichvu = IdDichvu,
				IdChitietdichvu = IdChitietdichvu,
				SoLuong = SoLuong,
				KieuChitiet = KieuChitiet,
				TuTuc = TuTuc,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x060007C3 RID: 1987 RVA: 0x0001AD30 File Offset: 0x00018F30
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdChitiet, int IdGoi, int IdDichvu, int IdChitietdichvu, int SoLuong, byte KieuChitiet, byte TuTuc, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			DmucGoikhamChitiet dmucGoikhamChitiet = new DmucGoikhamChitiet();
			dmucGoikhamChitiet.MarkOld();
			dmucGoikhamChitiet.IsLoaded = true;
			dmucGoikhamChitiet.IdChitiet = IdChitiet;
			dmucGoikhamChitiet.IdGoi = IdGoi;
			dmucGoikhamChitiet.IdDichvu = IdDichvu;
			dmucGoikhamChitiet.IdChitietdichvu = IdChitietdichvu;
			dmucGoikhamChitiet.SoLuong = SoLuong;
			dmucGoikhamChitiet.KieuChitiet = KieuChitiet;
			dmucGoikhamChitiet.TuTuc = TuTuc;
			dmucGoikhamChitiet.NguoiTao = NguoiTao;
			dmucGoikhamChitiet.NgayTao = NgayTao;
			dmucGoikhamChitiet.NguoiSua = NguoiSua;
			dmucGoikhamChitiet.NgaySua = NgaySua;
			dmucGoikhamChitiet.Save(this.UserName);
		}

		// Token: 0x040001EC RID: 492
		private DmucGoikhamChitiet thisSchemaLoad = new DmucGoikhamChitiet();

		// Token: 0x040001ED RID: 493
		private string userName = string.Empty;
	}
}
