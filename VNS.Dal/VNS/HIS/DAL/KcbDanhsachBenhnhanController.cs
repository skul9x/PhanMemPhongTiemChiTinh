using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000A1 RID: 161
	[DataObject]
	public class KcbDanhsachBenhnhanController
	{
		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06001419 RID: 5145 RVA: 0x0004B738 File Offset: 0x00049938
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

		// Token: 0x0600141A RID: 5146 RVA: 0x0004B7A8 File Offset: 0x000499A8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbDanhsachBenhnhanCollection FetchAll()
		{
			KcbDanhsachBenhnhanCollection kcbDanhsachBenhnhanCollection = new KcbDanhsachBenhnhanCollection();
			Query query = new Query(KcbDanhsachBenhnhan.Schema);
			kcbDanhsachBenhnhanCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbDanhsachBenhnhanCollection;
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x0004B7DC File Offset: 0x000499DC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDanhsachBenhnhanCollection FetchByID(object IdBenhnhan)
		{
			return new KcbDanhsachBenhnhanCollection().Where("id_benhnhan", IdBenhnhan).Load();
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x0004B808 File Offset: 0x00049A08
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDanhsachBenhnhanCollection FetchByQuery(Query qry)
		{
			KcbDanhsachBenhnhanCollection kcbDanhsachBenhnhanCollection = new KcbDanhsachBenhnhanCollection();
			kcbDanhsachBenhnhanCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbDanhsachBenhnhanCollection;
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x0004B830 File Offset: 0x00049A30
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdBenhnhan)
		{
			return ActiveRecord<KcbDanhsachBenhnhan>.Delete(IdBenhnhan) == 1;
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x0004B84C File Offset: 0x00049A4C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdBenhnhan)
		{
			return ActiveRecord<KcbDanhsachBenhnhan>.Destroy(IdBenhnhan) == 1;
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x0004B868 File Offset: 0x00049A68
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string TenBenhnhan, string DiaChi, string MaTinhThanhpho, string MaQuanhuyen, DateTime? NgaySinh, short? NamSinh, byte? IdGioitinh, string GioiTinh, string NgheNghiep, string CoQuan, string Cmt, short? MaQuocgia, string DienThoai, string Email, DateTime NgayTiepdon, string NguoiTiepdon, string DanToc, string TonGiao, DateTime? NgaySua, DateTime? NgayTao, string NguoiSua, string NguoiTao, string DiachiBhyt, string NguonGoc, byte? KieuBenhnhan, byte? MacDinh, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, string DiachiLienhe, string DienthoaiLienhe, string Fax, string NguoiLienhe, string SoTiemchungQg, string LastActionName)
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
				LastActionName = LastActionName
			}.Save(this.UserName);
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x0004B9CC File Offset: 0x00049BCC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdBenhnhan, string TenBenhnhan, string DiaChi, string MaTinhThanhpho, string MaQuanhuyen, DateTime? NgaySinh, short? NamSinh, byte? IdGioitinh, string GioiTinh, string NgheNghiep, string CoQuan, string Cmt, short? MaQuocgia, string DienThoai, string Email, DateTime NgayTiepdon, string NguoiTiepdon, string DanToc, string TonGiao, DateTime? NgaySua, DateTime? NgayTao, string NguoiSua, string NguoiTao, string DiachiBhyt, string NguonGoc, byte? KieuBenhnhan, byte? MacDinh, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, string DiachiLienhe, string DienthoaiLienhe, string Fax, string NguoiLienhe, string SoTiemchungQg, string LastActionName)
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
			kcbDanhsachBenhnhan.Save(this.UserName);
		}

		// Token: 0x04000454 RID: 1108
		private KcbDanhsachBenhnhan thisSchemaLoad = new KcbDanhsachBenhnhan();

		// Token: 0x04000455 RID: 1109
		private string userName = string.Empty;
	}
}
