using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000055 RID: 85
	[DataObject]
	public class DmucNhanvienController
	{
		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x0001C46C File Offset: 0x0001A66C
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

		// Token: 0x06000841 RID: 2113 RVA: 0x0001C4DC File Offset: 0x0001A6DC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucNhanvienCollection FetchAll()
		{
			DmucNhanvienCollection dmucNhanvienCollection = new DmucNhanvienCollection();
			Query query = new Query(DmucNhanvien.Schema);
			dmucNhanvienCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucNhanvienCollection;
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x0001C510 File Offset: 0x0001A710
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNhanvienCollection FetchByID(object IdNhanvien)
		{
			return new DmucNhanvienCollection().Where("id_nhanvien", IdNhanvien).Load();
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x0001C53C File Offset: 0x0001A73C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNhanvienCollection FetchByQuery(Query qry)
		{
			DmucNhanvienCollection dmucNhanvienCollection = new DmucNhanvienCollection();
			dmucNhanvienCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucNhanvienCollection;
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0001C564 File Offset: 0x0001A764
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdNhanvien)
		{
			return ActiveRecord<DmucNhanvien>.Delete(IdNhanvien) == 1;
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x0001C580 File Offset: 0x0001A780
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdNhanvien)
		{
			return ActiveRecord<DmucNhanvien>.Destroy(IdNhanvien) == 1;
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x0001C59C File Offset: 0x0001A79C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaNhanvien, string TenNhanvien, short IdPhong, int? IdKhoa, string MaLoainhanvien, string UserName, byte? TrangThai, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, int? SttHthi)
		{
			new DmucNhanvien
			{
				MaNhanvien = MaNhanvien,
				TenNhanvien = TenNhanvien,
				IdPhong = IdPhong,
				IdKhoa = IdKhoa,
				MaLoainhanvien = MaLoainhanvien,
				UserName = UserName,
				TrangThai = TrangThai,
				MotaThem = MotaThem,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				SttHthi = SttHthi
			}.Save(UserName);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x0001C62C File Offset: 0x0001A82C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdNhanvien, string MaNhanvien, string TenNhanvien, short IdPhong, int? IdKhoa, string MaLoainhanvien, string UserName, byte? TrangThai, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, int? SttHthi)
		{
			DmucNhanvien dmucNhanvien = new DmucNhanvien();
			dmucNhanvien.MarkOld();
			dmucNhanvien.IsLoaded = true;
			dmucNhanvien.IdNhanvien = IdNhanvien;
			dmucNhanvien.MaNhanvien = MaNhanvien;
			dmucNhanvien.TenNhanvien = TenNhanvien;
			dmucNhanvien.IdPhong = IdPhong;
			dmucNhanvien.IdKhoa = IdKhoa;
			dmucNhanvien.MaLoainhanvien = MaLoainhanvien;
			dmucNhanvien.UserName = UserName;
			dmucNhanvien.TrangThai = TrangThai;
			dmucNhanvien.MotaThem = MotaThem;
			dmucNhanvien.NguoiTao = NguoiTao;
			dmucNhanvien.NgayTao = NgayTao;
			dmucNhanvien.NguoiSua = NguoiSua;
			dmucNhanvien.NgaySua = NgaySua;
			dmucNhanvien.SttHthi = SttHthi;
			dmucNhanvien.Save(UserName);
		}

		// Token: 0x040001CB RID: 459
		private DmucNhanvien thisSchemaLoad = new DmucNhanvien();

		// Token: 0x040001CC RID: 460
		private string userName = string.Empty;
	}
}
