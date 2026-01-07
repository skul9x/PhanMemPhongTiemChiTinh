using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000CD RID: 205
	[DataObject]
	public class KcbDanhsachBenhnhanController
	{
		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06001B66 RID: 7014 RVA: 0x00068728 File Offset: 0x00066928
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

		// Token: 0x06001B67 RID: 7015 RVA: 0x00068798 File Offset: 0x00066998
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbDanhsachBenhnhanCollection FetchAll()
		{
			KcbDanhsachBenhnhanCollection kcbDanhsachBenhnhanCollection = new KcbDanhsachBenhnhanCollection();
			Query query = new Query(KcbDanhsachBenhnhan.Schema);
			kcbDanhsachBenhnhanCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbDanhsachBenhnhanCollection;
		}

		// Token: 0x06001B68 RID: 7016 RVA: 0x000687CC File Offset: 0x000669CC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDanhsachBenhnhanCollection FetchByID(object IdBenhnhan)
		{
			return new KcbDanhsachBenhnhanCollection().Where("id_benhnhan", IdBenhnhan).Load();
		}

		// Token: 0x06001B69 RID: 7017 RVA: 0x000687F8 File Offset: 0x000669F8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDanhsachBenhnhanCollection FetchByQuery(Query qry)
		{
			KcbDanhsachBenhnhanCollection kcbDanhsachBenhnhanCollection = new KcbDanhsachBenhnhanCollection();
			kcbDanhsachBenhnhanCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbDanhsachBenhnhanCollection;
		}

		// Token: 0x06001B6A RID: 7018 RVA: 0x00068820 File Offset: 0x00066A20
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdBenhnhan)
		{
			return ActiveRecord<KcbDanhsachBenhnhan>.Delete(IdBenhnhan) == 1;
		}

		// Token: 0x06001B6B RID: 7019 RVA: 0x0006883C File Offset: 0x00066A3C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdBenhnhan)
		{
			return ActiveRecord<KcbDanhsachBenhnhan>.Destroy(IdBenhnhan) == 1;
		}

		// Token: 0x06001B6C RID: 7020 RVA: 0x00068858 File Offset: 0x00066A58
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string TenBenhnhan, string DiaChi, string MaTinhThanhpho, string MaQuanhuyen, DateTime? NgaySinh, short? NamSinh, byte? IdGioitinh, string GioiTinh, string NgheNghiep, string CoQuan, string Cmt, short? MaQuocgia, string DienThoai, string Email, DateTime NgayTiepdon, string NguoiTiepdon, string DanToc, string TonGiao, DateTime? NgaySua, DateTime? NgayTao, string NguoiSua, string NguoiTao, string DiachiBhyt, string NguonGoc, byte? KieuBenhnhan, byte? MacDinh, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, string DiachiLienhe, string DienthoaiLienhe, string Fax, string NguoiLienhe, string SoTiemchungQg, string LastActionName, string ChucVu, string MaBenhnhan, string SoLo)
		{
			new KcbDanhsachBenhnhan
			{
				TenBenhnhan = TenBenhnhan,
				DiaChi = DiaChi,
				MaTinhThanhpho = MaTinhThanhpho,
				MaQuanhuyen = MaQuanhuyen,
				NgaySinh = NgaySinh,
				NamSinh = NamSinh,
				IdGioitinh = IdGioitinh,
				GioiTinh = GioiTinh,
				NgheNghiep = NgheNghiep,
				CoQuan = CoQuan,
				Cmt = Cmt,
				MaQuocgia = MaQuocgia,
				DienThoai = DienThoai,
				Email = Email,
				NgayTiepdon = NgayTiepdon,
				NguoiTiepdon = NguoiTiepdon,
				DanToc = DanToc,
				TonGiao = TonGiao,
				NgaySua = NgaySua,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NguoiTao = NguoiTao,
				DiachiBhyt = DiachiBhyt,
				NguonGoc = NguonGoc,
				KieuBenhnhan = KieuBenhnhan,
				MacDinh = MacDinh,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua,
				TenMaytao = TenMaytao,
				TenMaysua = TenMaysua,
				DiachiLienhe = DiachiLienhe,
				DienthoaiLienhe = DienthoaiLienhe,
				Fax = Fax,
				NguoiLienhe = NguoiLienhe,
				SoTiemchungQg = SoTiemchungQg,
				LastActionName = LastActionName,
				ChucVu = ChucVu,
				MaBenhnhan = MaBenhnhan,
				SoLo = SoLo
			}.Save(this.UserName);
		}

		// Token: 0x06001B6D RID: 7021 RVA: 0x000689D8 File Offset: 0x00066BD8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdBenhnhan, string TenBenhnhan, string DiaChi, string MaTinhThanhpho, string MaQuanhuyen, DateTime? NgaySinh, short? NamSinh, byte? IdGioitinh, string GioiTinh, string NgheNghiep, string CoQuan, string Cmt, short? MaQuocgia, string DienThoai, string Email, DateTime NgayTiepdon, string NguoiTiepdon, string DanToc, string TonGiao, DateTime? NgaySua, DateTime? NgayTao, string NguoiSua, string NguoiTao, string DiachiBhyt, string NguonGoc, byte? KieuBenhnhan, byte? MacDinh, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, string DiachiLienhe, string DienthoaiLienhe, string Fax, string NguoiLienhe, string SoTiemchungQg, string LastActionName, string ChucVu, string MaBenhnhan, string SoLo)
		{
			KcbDanhsachBenhnhan kcbDanhsachBenhnhan = new KcbDanhsachBenhnhan();
			kcbDanhsachBenhnhan.MarkOld();
			kcbDanhsachBenhnhan.IsLoaded = true;
			kcbDanhsachBenhnhan.IdBenhnhan = IdBenhnhan;
			kcbDanhsachBenhnhan.TenBenhnhan = TenBenhnhan;
			kcbDanhsachBenhnhan.DiaChi = DiaChi;
			kcbDanhsachBenhnhan.MaTinhThanhpho = MaTinhThanhpho;
			kcbDanhsachBenhnhan.MaQuanhuyen = MaQuanhuyen;
			kcbDanhsachBenhnhan.NgaySinh = NgaySinh;
			kcbDanhsachBenhnhan.NamSinh = NamSinh;
			kcbDanhsachBenhnhan.IdGioitinh = IdGioitinh;
			kcbDanhsachBenhnhan.GioiTinh = GioiTinh;
			kcbDanhsachBenhnhan.NgheNghiep = NgheNghiep;
			kcbDanhsachBenhnhan.CoQuan = CoQuan;
			kcbDanhsachBenhnhan.Cmt = Cmt;
			kcbDanhsachBenhnhan.MaQuocgia = MaQuocgia;
			kcbDanhsachBenhnhan.DienThoai = DienThoai;
			kcbDanhsachBenhnhan.Email = Email;
			kcbDanhsachBenhnhan.NgayTiepdon = NgayTiepdon;
			kcbDanhsachBenhnhan.NguoiTiepdon = NguoiTiepdon;
			kcbDanhsachBenhnhan.DanToc = DanToc;
			kcbDanhsachBenhnhan.TonGiao = TonGiao;
			kcbDanhsachBenhnhan.NgaySua = NgaySua;
			kcbDanhsachBenhnhan.NgayTao = NgayTao;
			kcbDanhsachBenhnhan.NguoiSua = NguoiSua;
			kcbDanhsachBenhnhan.NguoiTao = NguoiTao;
			kcbDanhsachBenhnhan.DiachiBhyt = DiachiBhyt;
			kcbDanhsachBenhnhan.NguonGoc = NguonGoc;
			kcbDanhsachBenhnhan.KieuBenhnhan = KieuBenhnhan;
			kcbDanhsachBenhnhan.MacDinh = MacDinh;
			kcbDanhsachBenhnhan.IpMaytao = IpMaytao;
			kcbDanhsachBenhnhan.IpMaysua = IpMaysua;
			kcbDanhsachBenhnhan.TenMaytao = TenMaytao;
			kcbDanhsachBenhnhan.TenMaysua = TenMaysua;
			kcbDanhsachBenhnhan.DiachiLienhe = DiachiLienhe;
			kcbDanhsachBenhnhan.DienthoaiLienhe = DienthoaiLienhe;
			kcbDanhsachBenhnhan.Fax = Fax;
			kcbDanhsachBenhnhan.NguoiLienhe = NguoiLienhe;
			kcbDanhsachBenhnhan.SoTiemchungQg = SoTiemchungQg;
			kcbDanhsachBenhnhan.LastActionName = LastActionName;
			kcbDanhsachBenhnhan.ChucVu = ChucVu;
			kcbDanhsachBenhnhan.MaBenhnhan = MaBenhnhan;
			kcbDanhsachBenhnhan.SoLo = SoLo;
			kcbDanhsachBenhnhan.Save(this.UserName);
		}

		// Token: 0x04000616 RID: 1558
		private KcbDanhsachBenhnhan thisSchemaLoad = new KcbDanhsachBenhnhan();

		// Token: 0x04000617 RID: 1559
		private string userName = string.Empty;
	}
}
