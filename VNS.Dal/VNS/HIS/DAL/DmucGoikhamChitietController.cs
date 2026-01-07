using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000040 RID: 64
	[DataObject]
	public class DmucGoikhamChitietController
	{
		// Token: 0x17000226 RID: 550
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x00015D1C File Offset: 0x00013F1C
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

		// Token: 0x0600063D RID: 1597 RVA: 0x00015D8C File Offset: 0x00013F8C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucGoikhamChitietCollection FetchAll()
		{
			DmucGoikhamChitietCollection dmucGoikhamChitietCollection = new DmucGoikhamChitietCollection();
			Query query = new Query(DmucGoikhamChitiet.Schema);
			dmucGoikhamChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucGoikhamChitietCollection;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00015DC0 File Offset: 0x00013FC0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucGoikhamChitietCollection FetchByID(object IdChitiet)
		{
			return new DmucGoikhamChitietCollection().Where("id_chitiet", IdChitiet).Load();
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00015DEC File Offset: 0x00013FEC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucGoikhamChitietCollection FetchByQuery(Query qry)
		{
			DmucGoikhamChitietCollection dmucGoikhamChitietCollection = new DmucGoikhamChitietCollection();
			dmucGoikhamChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucGoikhamChitietCollection;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00015E14 File Offset: 0x00014014
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitiet)
		{
			return ActiveRecord<DmucGoikhamChitiet>.Delete(IdChitiet) == 1;
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00015E30 File Offset: 0x00014030
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitiet)
		{
			return ActiveRecord<DmucGoikhamChitiet>.Destroy(IdChitiet) == 1;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x00015E4C File Offset: 0x0001404C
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

		// Token: 0x06000643 RID: 1603 RVA: 0x00015EC4 File Offset: 0x000140C4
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

		// Token: 0x0400017F RID: 383
		private DmucGoikhamChitiet thisSchemaLoad = new DmucGoikhamChitiet();

		// Token: 0x04000180 RID: 384
		private string userName = string.Empty;
	}
}
