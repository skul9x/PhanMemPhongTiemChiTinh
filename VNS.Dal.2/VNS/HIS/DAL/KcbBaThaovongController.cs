using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000AD RID: 173
	[DataObject]
	public class KcbBaThaovongController
	{
		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x06001374 RID: 4980 RVA: 0x00044AD8 File Offset: 0x00042CD8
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

		// Token: 0x06001375 RID: 4981 RVA: 0x00044B48 File Offset: 0x00042D48
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbBaThaovongCollection FetchAll()
		{
			KcbBaThaovongCollection kcbBaThaovongCollection = new KcbBaThaovongCollection();
			Query query = new Query(KcbBaThaovong.Schema);
			kcbBaThaovongCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbBaThaovongCollection;
		}

		// Token: 0x06001376 RID: 4982 RVA: 0x00044B7C File Offset: 0x00042D7C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbBaThaovongCollection FetchByID(object Id)
		{
			return new KcbBaThaovongCollection().Where("Id", Id).Load();
		}

		// Token: 0x06001377 RID: 4983 RVA: 0x00044BA8 File Offset: 0x00042DA8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbBaThaovongCollection FetchByQuery(Query qry)
		{
			KcbBaThaovongCollection kcbBaThaovongCollection = new KcbBaThaovongCollection();
			kcbBaThaovongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbBaThaovongCollection;
		}

		// Token: 0x06001378 RID: 4984 RVA: 0x00044BD0 File Offset: 0x00042DD0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbBaThaovong>.Delete(Id) == 1;
		}

		// Token: 0x06001379 RID: 4985 RVA: 0x00044BEC File Offset: 0x00042DEC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbBaThaovong>.Destroy(Id) == 1;
		}

		// Token: 0x0600137A RID: 4986 RVA: 0x00044C08 File Offset: 0x00042E08
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdBenhnhan, string MaLuotkham, string TenBenhnhan, string SoBenhAn, string LoaiBenhAn, int? IdBacsykham, DateTime? NgayThuchien, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string IpMactao, string IpMacsua, DateTime? NgayKham, string VanHoa, string NgheNghiep, string DienThoai, string DiaChi, DateTime? NgayVao, DateTime? NgayRa, string ChandoanVao, string ChandoanRa, string ChongHovaten, string ChongDiachi, string ChongVanhoa, string ChongNghenghiep, string TsPhukhoa, string TsSankhoa, string TsSolande, string TsSoconsong, string TsTuoiconbenhat, string TsLandetruoc, string TsSolansaythai, string TsNgaynaohuthoacde, string TsNoikhoa, string TkToanthan, string TkCangnang, string TkMach, string TkNhietdo, string TkHuyetap, string TkTim, string TkPhoi, string TkKhamphusan, string TtThuoctruocpt, string TtDienbien, string TtThuoccapsautt, string TtNhanxettoantrang, int? SolanIn, string NguoiIn, DateTime? NgayIn)
		{
			new KcbBaThaovong
			{
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				TenBenhnhan = TenBenhnhan,
				SoBenhAn = SoBenhAn,
				LoaiBenhAn = LoaiBenhAn,
				IdBacsykham = IdBacsykham,
				NgayThuchien = NgayThuchien,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				IpMactao = IpMactao,
				IpMacsua = IpMacsua,
				NgayKham = NgayKham,
				VanHoa = VanHoa,
				NgheNghiep = NgheNghiep,
				DienThoai = DienThoai,
				DiaChi = DiaChi,
				NgayVao = NgayVao,
				NgayRa = NgayRa,
				ChandoanVao = ChandoanVao,
				ChandoanRa = ChandoanRa,
				ChongHovaten = ChongHovaten,
				ChongDiachi = ChongDiachi,
				ChongVanhoa = ChongVanhoa,
				ChongNghenghiep = ChongNghenghiep,
				TsPhukhoa = TsPhukhoa,
				TsSankhoa = TsSankhoa,
				TsSolande = TsSolande,
				TsSoconsong = TsSoconsong,
				TsTuoiconbenhat = TsTuoiconbenhat,
				TsLandetruoc = TsLandetruoc,
				TsSolansaythai = TsSolansaythai,
				TsNgaynaohuthoacde = TsNgaynaohuthoacde,
				TsNoikhoa = TsNoikhoa,
				TkToanthan = TkToanthan,
				TkCangnang = TkCangnang,
				TkMach = TkMach,
				TkNhietdo = TkNhietdo,
				TkHuyetap = TkHuyetap,
				TkTim = TkTim,
				TkPhoi = TkPhoi,
				TkKhamphusan = TkKhamphusan,
				TtThuoctruocpt = TtThuoctruocpt,
				TtDienbien = TtDienbien,
				TtThuoccapsautt = TtThuoccapsautt,
				TtNhanxettoantrang = TtNhanxettoantrang,
				SolanIn = SolanIn,
				NguoiIn = NguoiIn,
				NgayIn = NgayIn
			}.Save(this.UserName);
		}

		// Token: 0x0600137B RID: 4987 RVA: 0x00044DE8 File Offset: 0x00042FE8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, long IdBenhnhan, string MaLuotkham, string TenBenhnhan, string SoBenhAn, string LoaiBenhAn, int? IdBacsykham, DateTime? NgayThuchien, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string IpMactao, string IpMacsua, DateTime? NgayKham, string VanHoa, string NgheNghiep, string DienThoai, string DiaChi, DateTime? NgayVao, DateTime? NgayRa, string ChandoanVao, string ChandoanRa, string ChongHovaten, string ChongDiachi, string ChongVanhoa, string ChongNghenghiep, string TsPhukhoa, string TsSankhoa, string TsSolande, string TsSoconsong, string TsTuoiconbenhat, string TsLandetruoc, string TsSolansaythai, string TsNgaynaohuthoacde, string TsNoikhoa, string TkToanthan, string TkCangnang, string TkMach, string TkNhietdo, string TkHuyetap, string TkTim, string TkPhoi, string TkKhamphusan, string TtThuoctruocpt, string TtDienbien, string TtThuoccapsautt, string TtNhanxettoantrang, int? SolanIn, string NguoiIn, DateTime? NgayIn)
		{
			KcbBaThaovong kcbBaThaovong = new KcbBaThaovong();
			kcbBaThaovong.MarkOld();
			kcbBaThaovong.IsLoaded = true;
			kcbBaThaovong.Id = Id;
			kcbBaThaovong.IdBenhnhan = IdBenhnhan;
			kcbBaThaovong.MaLuotkham = MaLuotkham;
			kcbBaThaovong.TenBenhnhan = TenBenhnhan;
			kcbBaThaovong.SoBenhAn = SoBenhAn;
			kcbBaThaovong.LoaiBenhAn = LoaiBenhAn;
			kcbBaThaovong.IdBacsykham = IdBacsykham;
			kcbBaThaovong.NgayThuchien = NgayThuchien;
			kcbBaThaovong.NgayTao = NgayTao;
			kcbBaThaovong.NguoiTao = NguoiTao;
			kcbBaThaovong.NgaySua = NgaySua;
			kcbBaThaovong.NguoiSua = NguoiSua;
			kcbBaThaovong.IpMactao = IpMactao;
			kcbBaThaovong.IpMacsua = IpMacsua;
			kcbBaThaovong.NgayKham = NgayKham;
			kcbBaThaovong.VanHoa = VanHoa;
			kcbBaThaovong.NgheNghiep = NgheNghiep;
			kcbBaThaovong.DienThoai = DienThoai;
			kcbBaThaovong.DiaChi = DiaChi;
			kcbBaThaovong.NgayVao = NgayVao;
			kcbBaThaovong.NgayRa = NgayRa;
			kcbBaThaovong.ChandoanVao = ChandoanVao;
			kcbBaThaovong.ChandoanRa = ChandoanRa;
			kcbBaThaovong.ChongHovaten = ChongHovaten;
			kcbBaThaovong.ChongDiachi = ChongDiachi;
			kcbBaThaovong.ChongVanhoa = ChongVanhoa;
			kcbBaThaovong.ChongNghenghiep = ChongNghenghiep;
			kcbBaThaovong.TsPhukhoa = TsPhukhoa;
			kcbBaThaovong.TsSankhoa = TsSankhoa;
			kcbBaThaovong.TsSolande = TsSolande;
			kcbBaThaovong.TsSoconsong = TsSoconsong;
			kcbBaThaovong.TsTuoiconbenhat = TsTuoiconbenhat;
			kcbBaThaovong.TsLandetruoc = TsLandetruoc;
			kcbBaThaovong.TsSolansaythai = TsSolansaythai;
			kcbBaThaovong.TsNgaynaohuthoacde = TsNgaynaohuthoacde;
			kcbBaThaovong.TsNoikhoa = TsNoikhoa;
			kcbBaThaovong.TkToanthan = TkToanthan;
			kcbBaThaovong.TkCangnang = TkCangnang;
			kcbBaThaovong.TkMach = TkMach;
			kcbBaThaovong.TkNhietdo = TkNhietdo;
			kcbBaThaovong.TkHuyetap = TkHuyetap;
			kcbBaThaovong.TkTim = TkTim;
			kcbBaThaovong.TkPhoi = TkPhoi;
			kcbBaThaovong.TkKhamphusan = TkKhamphusan;
			kcbBaThaovong.TtThuoctruocpt = TtThuoctruocpt;
			kcbBaThaovong.TtDienbien = TtDienbien;
			kcbBaThaovong.TtThuoccapsautt = TtThuoccapsautt;
			kcbBaThaovong.TtNhanxettoantrang = TtNhanxettoantrang;
			kcbBaThaovong.SolanIn = SolanIn;
			kcbBaThaovong.NguoiIn = NguoiIn;
			kcbBaThaovong.NgayIn = NgayIn;
			kcbBaThaovong.Save(this.UserName);
		}

		// Token: 0x0400040A RID: 1034
		private KcbBaThaovong thisSchemaLoad = new KcbBaThaovong();

		// Token: 0x0400040B RID: 1035
		private string userName = string.Empty;
	}
}
