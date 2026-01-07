using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000121 RID: 289
	[DataObject]
	public class KnChidinhChitietController
	{
		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06002786 RID: 10118 RVA: 0x000977B8 File Offset: 0x000959B8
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

		// Token: 0x06002787 RID: 10119 RVA: 0x00097828 File Offset: 0x00095A28
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KnChidinhChitietCollection FetchAll()
		{
			KnChidinhChitietCollection knChidinhChitietCollection = new KnChidinhChitietCollection();
			Query query = new Query(KnChidinhChitiet.Schema);
			knChidinhChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return knChidinhChitietCollection;
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x0009785C File Offset: 0x00095A5C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KnChidinhChitietCollection FetchByID(object IdChidinhChitiet)
		{
			return new KnChidinhChitietCollection().Where("id_chidinh_chitiet", IdChidinhChitiet).Load();
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x00097888 File Offset: 0x00095A88
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KnChidinhChitietCollection FetchByQuery(Query qry)
		{
			KnChidinhChitietCollection knChidinhChitietCollection = new KnChidinhChitietCollection();
			knChidinhChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return knChidinhChitietCollection;
		}

		// Token: 0x0600278A RID: 10122 RVA: 0x000978B0 File Offset: 0x00095AB0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChidinhChitiet)
		{
			return ActiveRecord<KnChidinhChitiet>.Delete(IdChidinhChitiet) == 1;
		}

		// Token: 0x0600278B RID: 10123 RVA: 0x000978CC File Offset: 0x00095ACC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChidinhChitiet)
		{
			return ActiveRecord<KnChidinhChitiet>.Destroy(IdChidinhChitiet) == 1;
		}

		// Token: 0x0600278C RID: 10124 RVA: 0x000978E8 File Offset: 0x00095AE8
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdChidinh, string MaChidinh, short IdDichvu, int IdChitietdichvu, decimal? DonGia, decimal? PhuThu, decimal? SoLuong, string Donvi, string PpKiemnghiem, string Qcvn, decimal? ThanhTien, DateTime? NgayNhapmau, string Ketqua, DateTime? NgaynhapKetqua, string NguoinhapKq, byte? TrangthaiThanhtoan, short? TrangThai, string ChitieuPhantich, string MahoaMau, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string IpMaytao, string IpMaysua)
		{
			new KnChidinhChitiet
			{
				IdChidinh = IdChidinh,
				MaChidinh = MaChidinh,
				IdDichvu = IdDichvu,
				IdChitietdichvu = IdChitietdichvu,
				DonGia = DonGia,
				PhuThu = PhuThu,
				SoLuong = SoLuong,
				Donvi = Donvi,
				PpKiemnghiem = PpKiemnghiem,
				Qcvn = Qcvn,
				ThanhTien = ThanhTien,
				NgayNhapmau = NgayNhapmau,
				Ketqua = Ketqua,
				NgaynhapKetqua = NgaynhapKetqua,
				NguoinhapKq = NguoinhapKq,
				TrangthaiThanhtoan = TrangthaiThanhtoan,
				TrangThai = TrangThai,
				ChitieuPhantich = ChitieuPhantich,
				MahoaMau = MahoaMau,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua
			}.Save(this.UserName);
		}

		// Token: 0x0600278D RID: 10125 RVA: 0x000979E8 File Offset: 0x00095BE8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdChidinhChitiet, long IdChidinh, string MaChidinh, short IdDichvu, int IdChitietdichvu, decimal? DonGia, decimal? PhuThu, decimal? SoLuong, string Donvi, string PpKiemnghiem, string Qcvn, decimal? ThanhTien, DateTime? NgayNhapmau, string Ketqua, DateTime? NgaynhapKetqua, string NguoinhapKq, byte? TrangthaiThanhtoan, short? TrangThai, string ChitieuPhantich, string MahoaMau, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string IpMaytao, string IpMaysua)
		{
			KnChidinhChitiet knChidinhChitiet = new KnChidinhChitiet();
			knChidinhChitiet.MarkOld();
			knChidinhChitiet.IsLoaded = true;
			knChidinhChitiet.IdChidinhChitiet = IdChidinhChitiet;
			knChidinhChitiet.IdChidinh = IdChidinh;
			knChidinhChitiet.MaChidinh = MaChidinh;
			knChidinhChitiet.IdDichvu = IdDichvu;
			knChidinhChitiet.IdChitietdichvu = IdChitietdichvu;
			knChidinhChitiet.DonGia = DonGia;
			knChidinhChitiet.PhuThu = PhuThu;
			knChidinhChitiet.SoLuong = SoLuong;
			knChidinhChitiet.Donvi = Donvi;
			knChidinhChitiet.PpKiemnghiem = PpKiemnghiem;
			knChidinhChitiet.Qcvn = Qcvn;
			knChidinhChitiet.ThanhTien = ThanhTien;
			knChidinhChitiet.NgayNhapmau = NgayNhapmau;
			knChidinhChitiet.Ketqua = Ketqua;
			knChidinhChitiet.NgaynhapKetqua = NgaynhapKetqua;
			knChidinhChitiet.NguoinhapKq = NguoinhapKq;
			knChidinhChitiet.TrangthaiThanhtoan = TrangthaiThanhtoan;
			knChidinhChitiet.TrangThai = TrangThai;
			knChidinhChitiet.ChitieuPhantich = ChitieuPhantich;
			knChidinhChitiet.MahoaMau = MahoaMau;
			knChidinhChitiet.NguoiTao = NguoiTao;
			knChidinhChitiet.NgayTao = NgayTao;
			knChidinhChitiet.NguoiSua = NguoiSua;
			knChidinhChitiet.NgaySua = NgaySua;
			knChidinhChitiet.IpMaytao = IpMaytao;
			knChidinhChitiet.IpMaysua = IpMaysua;
			knChidinhChitiet.Save(this.UserName);
		}

		// Token: 0x04000891 RID: 2193
		private KnChidinhChitiet thisSchemaLoad = new KnChidinhChitiet();

		// Token: 0x04000892 RID: 2194
		private string userName = string.Empty;
	}
}
