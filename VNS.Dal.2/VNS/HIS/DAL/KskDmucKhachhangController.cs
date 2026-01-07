using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000141 RID: 321
	[DataObject]
	public class KskDmucKhachhangController
	{
		// Token: 0x170010D7 RID: 4311
		// (get) Token: 0x06002B3B RID: 11067 RVA: 0x000A4848 File Offset: 0x000A2A48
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

		// Token: 0x06002B3C RID: 11068 RVA: 0x000A48B8 File Offset: 0x000A2AB8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KskDmucKhachhangCollection FetchAll()
		{
			KskDmucKhachhangCollection kskDmucKhachhangCollection = new KskDmucKhachhangCollection();
			Query query = new Query(KskDmucKhachhang.Schema);
			kskDmucKhachhangCollection.LoadAndCloseReader(query.ExecuteReader());
			return kskDmucKhachhangCollection;
		}

		// Token: 0x06002B3D RID: 11069 RVA: 0x000A48EC File Offset: 0x000A2AEC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KskDmucKhachhangCollection FetchByID(object IdKhachHang)
		{
			return new KskDmucKhachhangCollection().Where("IdKhachHang", IdKhachHang).Load();
		}

		// Token: 0x06002B3E RID: 11070 RVA: 0x000A4918 File Offset: 0x000A2B18
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KskDmucKhachhangCollection FetchByQuery(Query qry)
		{
			KskDmucKhachhangCollection kskDmucKhachhangCollection = new KskDmucKhachhangCollection();
			kskDmucKhachhangCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kskDmucKhachhangCollection;
		}

		// Token: 0x06002B3F RID: 11071 RVA: 0x000A4940 File Offset: 0x000A2B40
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKhachHang)
		{
			return ActiveRecord<KskDmucKhachhang>.Delete(IdKhachHang) == 1;
		}

		// Token: 0x06002B40 RID: 11072 RVA: 0x000A495C File Offset: 0x000A2B5C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKhachHang)
		{
			return ActiveRecord<KskDmucKhachhang>.Destroy(IdKhachHang) == 1;
		}

		// Token: 0x06002B41 RID: 11073 RVA: 0x000A4978 File Offset: 0x000A2B78
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaKhachHang, string TenKhachHang, string SoDienThoai, string NguoiDaiDien, string DiaChi, string MaSoThue, byte? TrangThai, int? SttHienThi, string SoHopDong, DateTime? NgayHopDong, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua)
		{
			new KskDmucKhachhang
			{
				MaKhachHang = MaKhachHang,
				TenKhachHang = TenKhachHang,
				SoDienThoai = SoDienThoai,
				NguoiDaiDien = NguoiDaiDien,
				DiaChi = DiaChi,
				MaSoThue = MaSoThue,
				TrangThai = TrangThai,
				SttHienThi = SttHienThi,
				SoHopDong = SoHopDong,
				NgayHopDong = NgayHopDong,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua
			}.Save(this.UserName);
		}

		// Token: 0x06002B42 RID: 11074 RVA: 0x000A4A14 File Offset: 0x000A2C14
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdKhachHang, string MaKhachHang, string TenKhachHang, string SoDienThoai, string NguoiDaiDien, string DiaChi, string MaSoThue, byte? TrangThai, int? SttHienThi, string SoHopDong, DateTime? NgayHopDong, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua)
		{
			KskDmucKhachhang kskDmucKhachhang = new KskDmucKhachhang();
			kskDmucKhachhang.MarkOld();
			kskDmucKhachhang.IsLoaded = true;
			kskDmucKhachhang.IdKhachHang = IdKhachHang;
			kskDmucKhachhang.MaKhachHang = MaKhachHang;
			kskDmucKhachhang.TenKhachHang = TenKhachHang;
			kskDmucKhachhang.SoDienThoai = SoDienThoai;
			kskDmucKhachhang.NguoiDaiDien = NguoiDaiDien;
			kskDmucKhachhang.DiaChi = DiaChi;
			kskDmucKhachhang.MaSoThue = MaSoThue;
			kskDmucKhachhang.TrangThai = TrangThai;
			kskDmucKhachhang.SttHienThi = SttHienThi;
			kskDmucKhachhang.SoHopDong = SoHopDong;
			kskDmucKhachhang.NgayHopDong = NgayHopDong;
			kskDmucKhachhang.NgayTao = NgayTao;
			kskDmucKhachhang.NguoiTao = NguoiTao;
			kskDmucKhachhang.NgaySua = NgaySua;
			kskDmucKhachhang.NguoiSua = NguoiSua;
			kskDmucKhachhang.Save(this.UserName);
		}

		// Token: 0x04000935 RID: 2357
		private KskDmucKhachhang thisSchemaLoad = new KskDmucKhachhang();

		// Token: 0x04000936 RID: 2358
		private string userName = string.Empty;
	}
}
