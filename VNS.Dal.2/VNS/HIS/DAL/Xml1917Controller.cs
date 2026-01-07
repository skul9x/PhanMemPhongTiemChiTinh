using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002DE RID: 734
	[DataObject]
	public class Xml1917Controller
	{
		// Token: 0x1700209E RID: 8350
		// (get) Token: 0x06005CB9 RID: 23737 RVA: 0x00176828 File Offset: 0x00174A28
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

		// Token: 0x06005CBA RID: 23738 RVA: 0x00176898 File Offset: 0x00174A98
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public Xml1917Collection FetchAll()
		{
			Xml1917Collection xml1917Collection = new Xml1917Collection();
			Query query = new Query(Xml1917.Schema);
			xml1917Collection.LoadAndCloseReader(query.ExecuteReader());
			return xml1917Collection;
		}

		// Token: 0x06005CBB RID: 23739 RVA: 0x001768CC File Offset: 0x00174ACC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public Xml1917Collection FetchByID(object MaLk)
		{
			return new Xml1917Collection().Where("MA_LK", MaLk).Load();
		}

		// Token: 0x06005CBC RID: 23740 RVA: 0x001768F8 File Offset: 0x00174AF8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public Xml1917Collection FetchByQuery(Query qry)
		{
			Xml1917Collection xml1917Collection = new Xml1917Collection();
			xml1917Collection.LoadAndCloseReader(qry.ExecuteReader());
			return xml1917Collection;
		}

		// Token: 0x06005CBD RID: 23741 RVA: 0x00176920 File Offset: 0x00174B20
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaLk)
		{
			return ActiveRecord<Xml1917>.Delete(MaLk) == 1;
		}

		// Token: 0x06005CBE RID: 23742 RVA: 0x0017693C File Offset: 0x00174B3C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaLk)
		{
			return ActiveRecord<Xml1917>.Destroy(MaLk) == 1;
		}

		// Token: 0x06005CBF RID: 23743 RVA: 0x00176958 File Offset: 0x00174B58
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLk, int? Stt, string MaBn, string HoTen, string NgaySinh, byte? GioiTinh, string DiaChi, string MaThe, string MaDkbd, string GtTheTu, string GtTheDen, string MienCungCt, string TenBenh, string MaBenh, string MaBenhkhac, int? MaLydoVvien, string MaNoiChuyen, int? MaTaiNan, string NgayVao, string NgayRa, string SoNgayDtri, int? KetQuaDtri, int? TinhTrangRv, string NgayTtoan, int? MucHuong, decimal? TThuoc, decimal? TVtyt, decimal? TTongchi, decimal? TBntt, decimal? TBncct, decimal? TBhtt, decimal? TNguonkhac, decimal? TNgoaids, int? NamQt, int? ThangQt, int? MaLoaiKcb, string MaKhoa, string MaCskcb, string MaKhuvuc, string MaPtttQt, decimal? CanNang, DateTime? Timeprocess)
		{
			new Xml1917
			{
				MaLk = MaLk,
				Stt = Stt,
				MaBn = MaBn,
				HoTen = HoTen,
				NgaySinh = NgaySinh,
				GioiTinh = GioiTinh,
				DiaChi = DiaChi,
				MaThe = MaThe,
				MaDkbd = MaDkbd,
				GtTheTu = GtTheTu,
				GtTheDen = GtTheDen,
				MienCungCt = MienCungCt,
				TenBenh = TenBenh,
				MaBenh = MaBenh,
				MaBenhkhac = MaBenhkhac,
				MaLydoVvien = MaLydoVvien,
				MaNoiChuyen = MaNoiChuyen,
				MaTaiNan = MaTaiNan,
				NgayVao = NgayVao,
				NgayRa = NgayRa,
				SoNgayDtri = SoNgayDtri,
				KetQuaDtri = KetQuaDtri,
				TinhTrangRv = TinhTrangRv,
				NgayTtoan = NgayTtoan,
				MucHuong = MucHuong,
				TThuoc = TThuoc,
				TVtyt = TVtyt,
				TTongchi = TTongchi,
				TBntt = TBntt,
				TBncct = TBncct,
				TBhtt = TBhtt,
				TNguonkhac = TNguonkhac,
				TNgoaids = TNgoaids,
				NamQt = NamQt,
				ThangQt = ThangQt,
				MaLoaiKcb = MaLoaiKcb,
				MaKhoa = MaKhoa,
				MaCskcb = MaCskcb,
				MaKhuvuc = MaKhuvuc,
				MaPtttQt = MaPtttQt,
				CanNang = CanNang,
				Timeprocess = Timeprocess
			}.Save(this.UserName);
		}

		// Token: 0x06005CC0 RID: 23744 RVA: 0x00176AF0 File Offset: 0x00174CF0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaLk, int? Stt, string MaBn, string HoTen, string NgaySinh, byte? GioiTinh, string DiaChi, string MaThe, string MaDkbd, string GtTheTu, string GtTheDen, string MienCungCt, string TenBenh, string MaBenh, string MaBenhkhac, int? MaLydoVvien, string MaNoiChuyen, int? MaTaiNan, string NgayVao, string NgayRa, string SoNgayDtri, int? KetQuaDtri, int? TinhTrangRv, string NgayTtoan, int? MucHuong, decimal? TThuoc, decimal? TVtyt, decimal? TTongchi, decimal? TBntt, decimal? TBncct, decimal? TBhtt, decimal? TNguonkhac, decimal? TNgoaids, int? NamQt, int? ThangQt, int? MaLoaiKcb, string MaKhoa, string MaCskcb, string MaKhuvuc, string MaPtttQt, decimal? CanNang, DateTime? Timeprocess)
		{
			Xml1917 xml = new Xml1917();
			xml.MarkOld();
			xml.IsLoaded = true;
			xml.MaLk = MaLk;
			xml.Stt = Stt;
			xml.MaBn = MaBn;
			xml.HoTen = HoTen;
			xml.NgaySinh = NgaySinh;
			xml.GioiTinh = GioiTinh;
			xml.DiaChi = DiaChi;
			xml.MaThe = MaThe;
			xml.MaDkbd = MaDkbd;
			xml.GtTheTu = GtTheTu;
			xml.GtTheDen = GtTheDen;
			xml.MienCungCt = MienCungCt;
			xml.TenBenh = TenBenh;
			xml.MaBenh = MaBenh;
			xml.MaBenhkhac = MaBenhkhac;
			xml.MaLydoVvien = MaLydoVvien;
			xml.MaNoiChuyen = MaNoiChuyen;
			xml.MaTaiNan = MaTaiNan;
			xml.NgayVao = NgayVao;
			xml.NgayRa = NgayRa;
			xml.SoNgayDtri = SoNgayDtri;
			xml.KetQuaDtri = KetQuaDtri;
			xml.TinhTrangRv = TinhTrangRv;
			xml.NgayTtoan = NgayTtoan;
			xml.MucHuong = MucHuong;
			xml.TThuoc = TThuoc;
			xml.TVtyt = TVtyt;
			xml.TTongchi = TTongchi;
			xml.TBntt = TBntt;
			xml.TBncct = TBncct;
			xml.TBhtt = TBhtt;
			xml.TNguonkhac = TNguonkhac;
			xml.TNgoaids = TNgoaids;
			xml.NamQt = NamQt;
			xml.ThangQt = ThangQt;
			xml.MaLoaiKcb = MaLoaiKcb;
			xml.MaKhoa = MaKhoa;
			xml.MaCskcb = MaCskcb;
			xml.MaKhuvuc = MaKhuvuc;
			xml.MaPtttQt = MaPtttQt;
			xml.CanNang = CanNang;
			xml.Timeprocess = Timeprocess;
			xml.Save(this.UserName);
		}

		// Token: 0x04001378 RID: 4984
		private Xml1917 thisSchemaLoad = new Xml1917();

		// Token: 0x04001379 RID: 4985
		private string userName = string.Empty;
	}
}
