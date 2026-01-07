using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200006D RID: 109
	[DataObject]
	public class DmucNhanvienController
	{
		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x00023FE8 File Offset: 0x000221E8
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

		// Token: 0x06000AC3 RID: 2755 RVA: 0x00024058 File Offset: 0x00022258
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucNhanvienCollection FetchAll()
		{
			DmucNhanvienCollection dmucNhanvienCollection = new DmucNhanvienCollection();
			Query query = new Query(DmucNhanvien.Schema);
			dmucNhanvienCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucNhanvienCollection;
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0002408C File Offset: 0x0002228C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNhanvienCollection FetchByID(object IdNhanvien)
		{
			return new DmucNhanvienCollection().Where("id_nhanvien", IdNhanvien).Load();
		}

		// Token: 0x06000AC5 RID: 2757 RVA: 0x000240B8 File Offset: 0x000222B8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNhanvienCollection FetchByQuery(Query qry)
		{
			DmucNhanvienCollection dmucNhanvienCollection = new DmucNhanvienCollection();
			dmucNhanvienCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucNhanvienCollection;
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x000240E0 File Offset: 0x000222E0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdNhanvien)
		{
			return ActiveRecord<DmucNhanvien>.Delete(IdNhanvien) == 1;
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x000240FC File Offset: 0x000222FC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdNhanvien)
		{
			return ActiveRecord<DmucNhanvien>.Destroy(IdNhanvien) == 1;
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x00024118 File Offset: 0x00022318
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaNhanvien, string TenNhanvien, short IdPhong, int? IdKhoa, string MaLoainhanvien, string UserName, byte? TrangThai, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, int? SttHthi, string MaChungchi)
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
				SttHthi = SttHthi,
				MaChungchi = MaChungchi
			}.Save(UserName);
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x000241B0 File Offset: 0x000223B0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdNhanvien, string MaNhanvien, string TenNhanvien, short IdPhong, int? IdKhoa, string MaLoainhanvien, string UserName, byte? TrangThai, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, int? SttHthi, string MaChungchi)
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
			dmucNhanvien.MaChungchi = MaChungchi;
			dmucNhanvien.Save(UserName);
		}

		// Token: 0x04000255 RID: 597
		private DmucNhanvien thisSchemaLoad = new DmucNhanvien();

		// Token: 0x04000256 RID: 598
		private string userName = string.Empty;
	}
}
