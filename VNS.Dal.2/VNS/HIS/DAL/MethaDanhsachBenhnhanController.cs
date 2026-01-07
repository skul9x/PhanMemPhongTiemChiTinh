using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000151 RID: 337
	[DataObject]
	public class MethaDanhsachBenhnhanController
	{
		// Token: 0x170011DB RID: 4571
		// (get) Token: 0x06002DB1 RID: 11697 RVA: 0x000AE1C8 File Offset: 0x000AC3C8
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

		// Token: 0x06002DB2 RID: 11698 RVA: 0x000AE238 File Offset: 0x000AC438
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public MethaDanhsachBenhnhanCollection FetchAll()
		{
			MethaDanhsachBenhnhanCollection methaDanhsachBenhnhanCollection = new MethaDanhsachBenhnhanCollection();
			Query query = new Query(MethaDanhsachBenhnhan.Schema);
			methaDanhsachBenhnhanCollection.LoadAndCloseReader(query.ExecuteReader());
			return methaDanhsachBenhnhanCollection;
		}

		// Token: 0x06002DB3 RID: 11699 RVA: 0x000AE26C File Offset: 0x000AC46C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public MethaDanhsachBenhnhanCollection FetchByID(object IdBenhnhan)
		{
			return new MethaDanhsachBenhnhanCollection().Where("id_benhnhan", IdBenhnhan).Load();
		}

		// Token: 0x06002DB4 RID: 11700 RVA: 0x000AE298 File Offset: 0x000AC498
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public MethaDanhsachBenhnhanCollection FetchByQuery(Query qry)
		{
			MethaDanhsachBenhnhanCollection methaDanhsachBenhnhanCollection = new MethaDanhsachBenhnhanCollection();
			methaDanhsachBenhnhanCollection.LoadAndCloseReader(qry.ExecuteReader());
			return methaDanhsachBenhnhanCollection;
		}

		// Token: 0x06002DB5 RID: 11701 RVA: 0x000AE2C0 File Offset: 0x000AC4C0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdBenhnhan)
		{
			return ActiveRecord<MethaDanhsachBenhnhan>.Delete(IdBenhnhan) == 1;
		}

		// Token: 0x06002DB6 RID: 11702 RVA: 0x000AE2DC File Offset: 0x000AC4DC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdBenhnhan)
		{
			return ActiveRecord<MethaDanhsachBenhnhan>.Destroy(IdBenhnhan) == 1;
		}

		// Token: 0x06002DB7 RID: 11703 RVA: 0x000AE2F8 File Offset: 0x000AC4F8
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLienket, string MaBenhnhan, string TenBenhnhan, string TtMatinh, string TtMaquan, string TtMaxa, string TtThonap, string DiachiThuongtru, string TamtruMatinh, string TamtruMaquan, string TamtruMaxa, string TamtruThonap, string DiachiTamtru, DateTime? NgaySinh, int? NamSinh, string GioiTinh, string IdGioitinh, string SoDienthoai, string NgheNghiep, string DanToc, string TonGiao, string Email, byte[] ImageBenhnhan, string TtHonnhan, string TtHocvan, string TtTaichinh, string TtDieutri, string NoiGioithieu, int? CosoDtri, byte? LacosoGiamgiu, string LoaiGiayto, string SoGiayto, DateTime? Ngaycap, string Noicap, string NguoithanHovaten, string NguoithanMoiquanhe, string NguoithanDiachi, string NguoithanSdt, DateTime? NgayBatdaudtri, string NguoiTiepdon, DateTime? NgayTiepdon, string MotaThem, string Nguoitao, DateTime? Ngaytao, string Nguoisua, DateTime? Ngaysua, string Ipmaytao, string Ipmaysua, string LastAction)
		{
			new MethaDanhsachBenhnhan
			{
				MaLienket = MaLienket,
				MaBenhnhan = MaBenhnhan,
				TenBenhnhan = TenBenhnhan,
				TtMatinh = TtMatinh,
				TtMaquan = TtMaquan,
				TtMaxa = TtMaxa,
				TtThonap = TtThonap,
				DiachiThuongtru = DiachiThuongtru,
				TamtruMatinh = TamtruMatinh,
				TamtruMaquan = TamtruMaquan,
				TamtruMaxa = TamtruMaxa,
				TamtruThonap = TamtruThonap,
				DiachiTamtru = DiachiTamtru,
				NgaySinh = NgaySinh,
				NamSinh = NamSinh,
				GioiTinh = GioiTinh,
				IdGioitinh = IdGioitinh,
				SoDienthoai = SoDienthoai,
				NgheNghiep = NgheNghiep,
				DanToc = DanToc,
				TonGiao = TonGiao,
				Email = Email,
				ImageBenhnhan = ImageBenhnhan,
				TtHonnhan = TtHonnhan,
				TtHocvan = TtHocvan,
				TtTaichinh = TtTaichinh,
				TtDieutri = TtDieutri,
				NoiGioithieu = NoiGioithieu,
				CosoDtri = CosoDtri,
				LacosoGiamgiu = LacosoGiamgiu,
				LoaiGiayto = LoaiGiayto,
				SoGiayto = SoGiayto,
				Ngaycap = Ngaycap,
				Noicap = Noicap,
				NguoithanHovaten = NguoithanHovaten,
				NguoithanMoiquanhe = NguoithanMoiquanhe,
				NguoithanDiachi = NguoithanDiachi,
				NguoithanSdt = NguoithanSdt,
				NgayBatdaudtri = NgayBatdaudtri,
				NguoiTiepdon = NguoiTiepdon,
				NgayTiepdon = NgayTiepdon,
				MotaThem = MotaThem,
				Nguoitao = Nguoitao,
				Ngaytao = Ngaytao,
				Nguoisua = Nguoisua,
				Ngaysua = Ngaysua,
				Ipmaytao = Ipmaytao,
				Ipmaysua = Ipmaysua,
				LastAction = LastAction
			}.Save(this.UserName);
		}

		// Token: 0x06002DB8 RID: 11704 RVA: 0x000AE4D0 File Offset: 0x000AC6D0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdBenhnhan, string MaLienket, string MaBenhnhan, string TenBenhnhan, string TtMatinh, string TtMaquan, string TtMaxa, string TtThonap, string DiachiThuongtru, string TamtruMatinh, string TamtruMaquan, string TamtruMaxa, string TamtruThonap, string DiachiTamtru, DateTime? NgaySinh, int? NamSinh, string GioiTinh, string IdGioitinh, string SoDienthoai, string NgheNghiep, string DanToc, string TonGiao, string Email, byte[] ImageBenhnhan, string TtHonnhan, string TtHocvan, string TtTaichinh, string TtDieutri, string NoiGioithieu, int? CosoDtri, byte? LacosoGiamgiu, string LoaiGiayto, string SoGiayto, DateTime? Ngaycap, string Noicap, string NguoithanHovaten, string NguoithanMoiquanhe, string NguoithanDiachi, string NguoithanSdt, DateTime? NgayBatdaudtri, string NguoiTiepdon, DateTime? NgayTiepdon, string MotaThem, string Nguoitao, DateTime? Ngaytao, string Nguoisua, DateTime? Ngaysua, string Ipmaytao, string Ipmaysua, string LastAction)
		{
			MethaDanhsachBenhnhan methaDanhsachBenhnhan = new MethaDanhsachBenhnhan();
			methaDanhsachBenhnhan.MarkOld();
			methaDanhsachBenhnhan.IsLoaded = true;
			methaDanhsachBenhnhan.IdBenhnhan = IdBenhnhan;
			methaDanhsachBenhnhan.MaLienket = MaLienket;
			methaDanhsachBenhnhan.MaBenhnhan = MaBenhnhan;
			methaDanhsachBenhnhan.TenBenhnhan = TenBenhnhan;
			methaDanhsachBenhnhan.TtMatinh = TtMatinh;
			methaDanhsachBenhnhan.TtMaquan = TtMaquan;
			methaDanhsachBenhnhan.TtMaxa = TtMaxa;
			methaDanhsachBenhnhan.TtThonap = TtThonap;
			methaDanhsachBenhnhan.DiachiThuongtru = DiachiThuongtru;
			methaDanhsachBenhnhan.TamtruMatinh = TamtruMatinh;
			methaDanhsachBenhnhan.TamtruMaquan = TamtruMaquan;
			methaDanhsachBenhnhan.TamtruMaxa = TamtruMaxa;
			methaDanhsachBenhnhan.TamtruThonap = TamtruThonap;
			methaDanhsachBenhnhan.DiachiTamtru = DiachiTamtru;
			methaDanhsachBenhnhan.NgaySinh = NgaySinh;
			methaDanhsachBenhnhan.NamSinh = NamSinh;
			methaDanhsachBenhnhan.GioiTinh = GioiTinh;
			methaDanhsachBenhnhan.IdGioitinh = IdGioitinh;
			methaDanhsachBenhnhan.SoDienthoai = SoDienthoai;
			methaDanhsachBenhnhan.NgheNghiep = NgheNghiep;
			methaDanhsachBenhnhan.DanToc = DanToc;
			methaDanhsachBenhnhan.TonGiao = TonGiao;
			methaDanhsachBenhnhan.Email = Email;
			methaDanhsachBenhnhan.ImageBenhnhan = ImageBenhnhan;
			methaDanhsachBenhnhan.TtHonnhan = TtHonnhan;
			methaDanhsachBenhnhan.TtHocvan = TtHocvan;
			methaDanhsachBenhnhan.TtTaichinh = TtTaichinh;
			methaDanhsachBenhnhan.TtDieutri = TtDieutri;
			methaDanhsachBenhnhan.NoiGioithieu = NoiGioithieu;
			methaDanhsachBenhnhan.CosoDtri = CosoDtri;
			methaDanhsachBenhnhan.LacosoGiamgiu = LacosoGiamgiu;
			methaDanhsachBenhnhan.LoaiGiayto = LoaiGiayto;
			methaDanhsachBenhnhan.SoGiayto = SoGiayto;
			methaDanhsachBenhnhan.Ngaycap = Ngaycap;
			methaDanhsachBenhnhan.Noicap = Noicap;
			methaDanhsachBenhnhan.NguoithanHovaten = NguoithanHovaten;
			methaDanhsachBenhnhan.NguoithanMoiquanhe = NguoithanMoiquanhe;
			methaDanhsachBenhnhan.NguoithanDiachi = NguoithanDiachi;
			methaDanhsachBenhnhan.NguoithanSdt = NguoithanSdt;
			methaDanhsachBenhnhan.NgayBatdaudtri = NgayBatdaudtri;
			methaDanhsachBenhnhan.NguoiTiepdon = NguoiTiepdon;
			methaDanhsachBenhnhan.NgayTiepdon = NgayTiepdon;
			methaDanhsachBenhnhan.MotaThem = MotaThem;
			methaDanhsachBenhnhan.Nguoitao = Nguoitao;
			methaDanhsachBenhnhan.Ngaytao = Ngaytao;
			methaDanhsachBenhnhan.Nguoisua = Nguoisua;
			methaDanhsachBenhnhan.Ngaysua = Ngaysua;
			methaDanhsachBenhnhan.Ipmaytao = Ipmaytao;
			methaDanhsachBenhnhan.Ipmaysua = Ipmaysua;
			methaDanhsachBenhnhan.LastAction = LastAction;
			methaDanhsachBenhnhan.Save(this.UserName);
		}

		// Token: 0x040009BB RID: 2491
		private MethaDanhsachBenhnhan thisSchemaLoad = new MethaDanhsachBenhnhan();

		// Token: 0x040009BC RID: 2492
		private string userName = string.Empty;
	}
}
