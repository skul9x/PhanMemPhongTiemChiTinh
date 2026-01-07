using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000DD RID: 221
	[DataObject]
	public class KcbKetquaClController
	{
		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x06001E6D RID: 7789 RVA: 0x0007547C File Offset: 0x0007367C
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

		// Token: 0x06001E6E RID: 7790 RVA: 0x000754EC File Offset: 0x000736EC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbKetquaClCollection FetchAll()
		{
			KcbKetquaClCollection kcbKetquaClCollection = new KcbKetquaClCollection();
			Query query = new Query(KcbKetquaCl.Schema);
			kcbKetquaClCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbKetquaClCollection;
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x00075520 File Offset: 0x00073720
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbKetquaClCollection FetchByID(object IdKq)
		{
			return new KcbKetquaClCollection().Where("id_kq", IdKq).Load();
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x0007554C File Offset: 0x0007374C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbKetquaClCollection FetchByQuery(Query qry)
		{
			KcbKetquaClCollection kcbKetquaClCollection = new KcbKetquaClCollection();
			kcbKetquaClCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbKetquaClCollection;
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x00075574 File Offset: 0x00073774
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKq)
		{
			return ActiveRecord<KcbKetquaCl>.Delete(IdKq) == 1;
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x00075590 File Offset: 0x00073790
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKq)
		{
			return ActiveRecord<KcbKetquaCl>.Destroy(IdKq) == 1;
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x000755AC File Offset: 0x000737AC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdBenhnhan, string MaLuotkham, string MaChidinh, string MaBenhpham, long IdChidinh, long IdChitietchidinh, int IdDichvu, int IdDichvuchitiet, long? IdLab, long? IdChitietLab, string Barcode, int? SttIn, string KetQua, string BtNu, string BtNam, string TenDonvitinh, string TenThongso, string TenKq, int? LoaiKq, int? ChophepHienthi, int? ChophepIn, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, byte? TrangThai, string NguoiXacnhan, DateTime? NgayXacnhan, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua)
		{
			new KcbKetquaCl
			{
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				MaChidinh = MaChidinh,
				MaBenhpham = MaBenhpham,
				IdChidinh = IdChidinh,
				IdChitietchidinh = IdChitietchidinh,
				IdDichvu = IdDichvu,
				IdDichvuchitiet = IdDichvuchitiet,
				IdLab = IdLab,
				IdChitietLab = IdChitietLab,
				Barcode = Barcode,
				SttIn = SttIn,
				KetQua = KetQua,
				BtNu = BtNu,
				BtNam = BtNam,
				TenDonvitinh = TenDonvitinh,
				TenThongso = TenThongso,
				TenKq = TenKq,
				LoaiKq = LoaiKq,
				ChophepHienthi = ChophepHienthi,
				ChophepIn = ChophepIn,
				MotaThem = MotaThem,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				TrangThai = TrangThai,
				NguoiXacnhan = NguoiXacnhan,
				NgayXacnhan = NgayXacnhan,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua,
				TenMaytao = TenMaytao,
				TenMaysua = TenMaysua
			}.Save(this.UserName);
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x000756F4 File Offset: 0x000738F4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdKq, long IdBenhnhan, string MaLuotkham, string MaChidinh, string MaBenhpham, long IdChidinh, long IdChitietchidinh, int IdDichvu, int IdDichvuchitiet, long? IdLab, long? IdChitietLab, string Barcode, int? SttIn, string KetQua, string BtNu, string BtNam, string TenDonvitinh, string TenThongso, string TenKq, int? LoaiKq, int? ChophepHienthi, int? ChophepIn, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, byte? TrangThai, string NguoiXacnhan, DateTime? NgayXacnhan, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua)
		{
			KcbKetquaCl kcbKetquaCl = new KcbKetquaCl();
			kcbKetquaCl.MarkOld();
			kcbKetquaCl.IsLoaded = true;
			kcbKetquaCl.IdKq = IdKq;
			kcbKetquaCl.IdBenhnhan = IdBenhnhan;
			kcbKetquaCl.MaLuotkham = MaLuotkham;
			kcbKetquaCl.MaChidinh = MaChidinh;
			kcbKetquaCl.MaBenhpham = MaBenhpham;
			kcbKetquaCl.IdChidinh = IdChidinh;
			kcbKetquaCl.IdChitietchidinh = IdChitietchidinh;
			kcbKetquaCl.IdDichvu = IdDichvu;
			kcbKetquaCl.IdDichvuchitiet = IdDichvuchitiet;
			kcbKetquaCl.IdLab = IdLab;
			kcbKetquaCl.IdChitietLab = IdChitietLab;
			kcbKetquaCl.Barcode = Barcode;
			kcbKetquaCl.SttIn = SttIn;
			kcbKetquaCl.KetQua = KetQua;
			kcbKetquaCl.BtNu = BtNu;
			kcbKetquaCl.BtNam = BtNam;
			kcbKetquaCl.TenDonvitinh = TenDonvitinh;
			kcbKetquaCl.TenThongso = TenThongso;
			kcbKetquaCl.TenKq = TenKq;
			kcbKetquaCl.LoaiKq = LoaiKq;
			kcbKetquaCl.ChophepHienthi = ChophepHienthi;
			kcbKetquaCl.ChophepIn = ChophepIn;
			kcbKetquaCl.MotaThem = MotaThem;
			kcbKetquaCl.NguoiTao = NguoiTao;
			kcbKetquaCl.NgayTao = NgayTao;
			kcbKetquaCl.NguoiSua = NguoiSua;
			kcbKetquaCl.NgaySua = NgaySua;
			kcbKetquaCl.TrangThai = TrangThai;
			kcbKetquaCl.NguoiXacnhan = NguoiXacnhan;
			kcbKetquaCl.NgayXacnhan = NgayXacnhan;
			kcbKetquaCl.IpMaytao = IpMaytao;
			kcbKetquaCl.IpMaysua = IpMaysua;
			kcbKetquaCl.TenMaytao = TenMaytao;
			kcbKetquaCl.TenMaysua = TenMaysua;
			kcbKetquaCl.Save(this.UserName);
		}

		// Token: 0x040006CC RID: 1740
		private KcbKetquaCl thisSchemaLoad = new KcbKetquaCl();

		// Token: 0x040006CD RID: 1741
		private string userName = string.Empty;
	}
}
