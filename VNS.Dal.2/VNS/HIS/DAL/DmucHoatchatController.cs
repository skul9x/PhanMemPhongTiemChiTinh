using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000051 RID: 81
	[DataObject]
	public class DmucHoatchatController
	{
		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x0001C070 File Offset: 0x0001A270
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

		// Token: 0x06000826 RID: 2086 RVA: 0x0001C0E0 File Offset: 0x0001A2E0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucHoatchatCollection FetchAll()
		{
			DmucHoatchatCollection dmucHoatchatCollection = new DmucHoatchatCollection();
			Query query = new Query(DmucHoatchat.Schema);
			dmucHoatchatCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucHoatchatCollection;
		}

		// Token: 0x06000827 RID: 2087 RVA: 0x0001C114 File Offset: 0x0001A314
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucHoatchatCollection FetchByID(object IdHoatchat)
		{
			return new DmucHoatchatCollection().Where("id_hoatchat", IdHoatchat).Load();
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x0001C140 File Offset: 0x0001A340
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucHoatchatCollection FetchByQuery(Query qry)
		{
			DmucHoatchatCollection dmucHoatchatCollection = new DmucHoatchatCollection();
			dmucHoatchatCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucHoatchatCollection;
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x0001C168 File Offset: 0x0001A368
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdHoatchat)
		{
			return ActiveRecord<DmucHoatchat>.Delete(IdHoatchat) == 1;
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x0001C184 File Offset: 0x0001A384
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdHoatchat)
		{
			return ActiveRecord<DmucHoatchat>.Destroy(IdHoatchat) == 1;
		}

		// Token: 0x0600082B RID: 2091 RVA: 0x0001C1A0 File Offset: 0x0001A3A0
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaHoatchat, string TenHoatchat, int? SoHoatchat, string GhiChu, int? SttHienthi, byte? TrangThai, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua)
		{
			new DmucHoatchat
			{
				MaHoatchat = MaHoatchat,
				TenHoatchat = TenHoatchat,
				SoHoatchat = SoHoatchat,
				GhiChu = GhiChu,
				SttHienthi = SttHienthi,
				TrangThai = TrangThai,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua
			}.Save(this.UserName);
		}

		// Token: 0x0600082C RID: 2092 RVA: 0x0001C218 File Offset: 0x0001A418
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdHoatchat, string MaHoatchat, string TenHoatchat, int? SoHoatchat, string GhiChu, int? SttHienthi, byte? TrangThai, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua)
		{
			DmucHoatchat dmucHoatchat = new DmucHoatchat();
			dmucHoatchat.MarkOld();
			dmucHoatchat.IsLoaded = true;
			dmucHoatchat.IdHoatchat = IdHoatchat;
			dmucHoatchat.MaHoatchat = MaHoatchat;
			dmucHoatchat.TenHoatchat = TenHoatchat;
			dmucHoatchat.SoHoatchat = SoHoatchat;
			dmucHoatchat.GhiChu = GhiChu;
			dmucHoatchat.SttHienthi = SttHienthi;
			dmucHoatchat.TrangThai = TrangThai;
			dmucHoatchat.NgayTao = NgayTao;
			dmucHoatchat.NguoiTao = NguoiTao;
			dmucHoatchat.NgaySua = NgaySua;
			dmucHoatchat.NguoiSua = NguoiSua;
			dmucHoatchat.Save(this.UserName);
		}

		// Token: 0x040001FB RID: 507
		private DmucHoatchat thisSchemaLoad = new DmucHoatchat();

		// Token: 0x040001FC RID: 508
		private string userName = string.Empty;
	}
}
