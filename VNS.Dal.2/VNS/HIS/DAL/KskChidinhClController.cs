using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000139 RID: 313
	[DataObject]
	public class KskChidinhClController
	{
		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x06002A54 RID: 10836 RVA: 0x000A1610 File Offset: 0x0009F810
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

		// Token: 0x06002A55 RID: 10837 RVA: 0x000A1680 File Offset: 0x0009F880
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KskChidinhClCollection FetchAll()
		{
			KskChidinhClCollection kskChidinhClCollection = new KskChidinhClCollection();
			Query query = new Query(KskChidinhCl.Schema);
			kskChidinhClCollection.LoadAndCloseReader(query.ExecuteReader());
			return kskChidinhClCollection;
		}

		// Token: 0x06002A56 RID: 10838 RVA: 0x000A16B4 File Offset: 0x0009F8B4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KskChidinhClCollection FetchByID(object IdChiDinh)
		{
			return new KskChidinhClCollection().Where("IdChiDinh", IdChiDinh).Load();
		}

		// Token: 0x06002A57 RID: 10839 RVA: 0x000A16E0 File Offset: 0x0009F8E0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KskChidinhClCollection FetchByQuery(Query qry)
		{
			KskChidinhClCollection kskChidinhClCollection = new KskChidinhClCollection();
			kskChidinhClCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kskChidinhClCollection;
		}

		// Token: 0x06002A58 RID: 10840 RVA: 0x000A1708 File Offset: 0x0009F908
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChiDinh)
		{
			return ActiveRecord<KskChidinhCl>.Delete(IdChiDinh) == 1;
		}

		// Token: 0x06002A59 RID: 10841 RVA: 0x000A1724 File Offset: 0x0009F924
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChiDinh)
		{
			return ActiveRecord<KskChidinhCl>.Destroy(IdChiDinh) == 1;
		}

		// Token: 0x06002A5A RID: 10842 RVA: 0x000A1740 File Offset: 0x0009F940
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaChiDinh, long IdNhanVien, string MaLuotkham, string SoLo, string MaDangKy, byte? TrangThai, string BarCode, DateTime? NgayChiDinh, DateTime? NgayTraKetQua, string NguoiChiDinh, string MoTaThem, string GhiChu, string NguoiTao, string NgayTao, string NguoiSua, string NgaySua, string IpMayTao, string IpMaySua, string MacMayTao, string MacMaySua)
		{
			new KskChidinhCl
			{
				MaChiDinh = MaChiDinh,
				IdNhanVien = IdNhanVien,
				MaLuotkham = MaLuotkham,
				SoLo = SoLo,
				MaDangKy = MaDangKy,
				TrangThai = TrangThai,
				BarCode = BarCode,
				NgayChiDinh = NgayChiDinh,
				NgayTraKetQua = NgayTraKetQua,
				NguoiChiDinh = NguoiChiDinh,
				MoTaThem = MoTaThem,
				GhiChu = GhiChu,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				IpMayTao = IpMayTao,
				IpMaySua = IpMaySua,
				MacMayTao = MacMayTao,
				MacMaySua = MacMaySua
			}.Save(this.UserName);
		}

		// Token: 0x06002A5B RID: 10843 RVA: 0x000A1814 File Offset: 0x0009FA14
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdChiDinh, string MaChiDinh, long IdNhanVien, string MaLuotkham, string SoLo, string MaDangKy, byte? TrangThai, string BarCode, DateTime? NgayChiDinh, DateTime? NgayTraKetQua, string NguoiChiDinh, string MoTaThem, string GhiChu, string NguoiTao, string NgayTao, string NguoiSua, string NgaySua, string IpMayTao, string IpMaySua, string MacMayTao, string MacMaySua)
		{
			KskChidinhCl kskChidinhCl = new KskChidinhCl();
			kskChidinhCl.MarkOld();
			kskChidinhCl.IsLoaded = true;
			kskChidinhCl.IdChiDinh = IdChiDinh;
			kskChidinhCl.MaChiDinh = MaChiDinh;
			kskChidinhCl.IdNhanVien = IdNhanVien;
			kskChidinhCl.MaLuotkham = MaLuotkham;
			kskChidinhCl.SoLo = SoLo;
			kskChidinhCl.MaDangKy = MaDangKy;
			kskChidinhCl.TrangThai = TrangThai;
			kskChidinhCl.BarCode = BarCode;
			kskChidinhCl.NgayChiDinh = NgayChiDinh;
			kskChidinhCl.NgayTraKetQua = NgayTraKetQua;
			kskChidinhCl.NguoiChiDinh = NguoiChiDinh;
			kskChidinhCl.MoTaThem = MoTaThem;
			kskChidinhCl.GhiChu = GhiChu;
			kskChidinhCl.NguoiTao = NguoiTao;
			kskChidinhCl.NgayTao = NgayTao;
			kskChidinhCl.NguoiSua = NguoiSua;
			kskChidinhCl.NgaySua = NgaySua;
			kskChidinhCl.IpMayTao = IpMayTao;
			kskChidinhCl.IpMaySua = IpMaySua;
			kskChidinhCl.MacMayTao = MacMayTao;
			kskChidinhCl.MacMaySua = MacMaySua;
			kskChidinhCl.Save(this.UserName);
		}

		// Token: 0x0400090E RID: 2318
		private KskChidinhCl thisSchemaLoad = new KskChidinhCl();

		// Token: 0x0400090F RID: 2319
		private string userName = string.Empty;
	}
}
