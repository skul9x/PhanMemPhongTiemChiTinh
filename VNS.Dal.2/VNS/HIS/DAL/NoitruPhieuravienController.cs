using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000195 RID: 405
	[DataObject]
	public class NoitruPhieuravienController
	{
		// Token: 0x1700156F RID: 5487
		// (get) Token: 0x0600370C RID: 14092 RVA: 0x000D1C10 File Offset: 0x000CFE10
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

		// Token: 0x0600370D RID: 14093 RVA: 0x000D1C80 File Offset: 0x000CFE80
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruPhieuravienCollection FetchAll()
		{
			NoitruPhieuravienCollection noitruPhieuravienCollection = new NoitruPhieuravienCollection();
			Query query = new Query(NoitruPhieuravien.Schema);
			noitruPhieuravienCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruPhieuravienCollection;
		}

		// Token: 0x0600370E RID: 14094 RVA: 0x000D1CB4 File Offset: 0x000CFEB4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhieuravienCollection FetchByID(object IdRavien)
		{
			return new NoitruPhieuravienCollection().Where("id_ravien", IdRavien).Load();
		}

		// Token: 0x0600370F RID: 14095 RVA: 0x000D1CE0 File Offset: 0x000CFEE0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhieuravienCollection FetchByQuery(Query qry)
		{
			NoitruPhieuravienCollection noitruPhieuravienCollection = new NoitruPhieuravienCollection();
			noitruPhieuravienCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruPhieuravienCollection;
		}

		// Token: 0x06003710 RID: 14096 RVA: 0x000D1D08 File Offset: 0x000CFF08
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdRavien)
		{
			return ActiveRecord<NoitruPhieuravien>.Delete(IdRavien) == 1;
		}

		// Token: 0x06003711 RID: 14097 RVA: 0x000D1D24 File Offset: 0x000CFF24
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdRavien)
		{
			return ActiveRecord<NoitruPhieuravien>.Destroy(IdRavien) == 1;
		}

		// Token: 0x06003712 RID: 14098 RVA: 0x000D1D40 File Offset: 0x000CFF40
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string SophieuRavien, long? IdBenhnhan, string MaLuotkham, int? SoBenhAn, int? IdKhoaravien, int? IdKhoanoitru, byte? TrangThai, int TongsongayDieutri, string PhuongphapDieutri, string YkienDexuat, string LoidanBacsi, string MaKquaDieutri, string MaKieuchuyenvien, string MaTinhtrangravien, short? IdBenhvienDi, byte TrangthaiChuyenvien, short? IdBacsiChuyenvien, string MabenhChinh, string MabenhPhu, string MabenhBienchung, string MabenhNguyennhan, string MabenhGiaiphau, byte PhuhopChandoanlamsang, byte? TthaiIn, DateTime? NgayCapgiayravien, DateTime? NgayTronvien, string MaLydotronvien, DateTime NgayRavien, string NguoiTao, DateTime NgayTao, DateTime? NgaySua, string NguoiSua, string MotaBenhchinh)
		{
			new NoitruPhieuravien
			{
				SophieuRavien = SophieuRavien,
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				SoBenhAn = SoBenhAn,
				IdKhoaravien = IdKhoaravien,
				IdKhoanoitru = IdKhoanoitru,
				TrangThai = TrangThai,
				TongsongayDieutri = TongsongayDieutri,
				PhuongphapDieutri = PhuongphapDieutri,
				YkienDexuat = YkienDexuat,
				LoidanBacsi = LoidanBacsi,
				MaKquaDieutri = MaKquaDieutri,
				MaKieuchuyenvien = MaKieuchuyenvien,
				MaTinhtrangravien = MaTinhtrangravien,
				IdBenhvienDi = IdBenhvienDi,
				TrangthaiChuyenvien = TrangthaiChuyenvien,
				IdBacsiChuyenvien = IdBacsiChuyenvien,
				MabenhChinh = MabenhChinh,
				MabenhPhu = MabenhPhu,
				MabenhBienchung = MabenhBienchung,
				MabenhNguyennhan = MabenhNguyennhan,
				MabenhGiaiphau = MabenhGiaiphau,
				PhuhopChandoanlamsang = PhuhopChandoanlamsang,
				TthaiIn = TthaiIn,
				NgayCapgiayravien = NgayCapgiayravien,
				NgayTronvien = NgayTronvien,
				MaLydotronvien = MaLydotronvien,
				NgayRavien = NgayRavien,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				MotaBenhchinh = MotaBenhchinh
			}.Save(this.UserName);
		}

		// Token: 0x06003713 RID: 14099 RVA: 0x000D1E88 File Offset: 0x000D0088
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdRavien, string SophieuRavien, long? IdBenhnhan, string MaLuotkham, int? SoBenhAn, int? IdKhoaravien, int? IdKhoanoitru, byte? TrangThai, int TongsongayDieutri, string PhuongphapDieutri, string YkienDexuat, string LoidanBacsi, string MaKquaDieutri, string MaKieuchuyenvien, string MaTinhtrangravien, short? IdBenhvienDi, byte TrangthaiChuyenvien, short? IdBacsiChuyenvien, string MabenhChinh, string MabenhPhu, string MabenhBienchung, string MabenhNguyennhan, string MabenhGiaiphau, byte PhuhopChandoanlamsang, byte? TthaiIn, DateTime? NgayCapgiayravien, DateTime? NgayTronvien, string MaLydotronvien, DateTime NgayRavien, string NguoiTao, DateTime NgayTao, DateTime? NgaySua, string NguoiSua, string MotaBenhchinh)
		{
			NoitruPhieuravien noitruPhieuravien = new NoitruPhieuravien();
			noitruPhieuravien.MarkOld();
			noitruPhieuravien.IsLoaded = true;
			noitruPhieuravien.IdRavien = IdRavien;
			noitruPhieuravien.SophieuRavien = SophieuRavien;
			noitruPhieuravien.IdBenhnhan = IdBenhnhan;
			noitruPhieuravien.MaLuotkham = MaLuotkham;
			noitruPhieuravien.SoBenhAn = SoBenhAn;
			noitruPhieuravien.IdKhoaravien = IdKhoaravien;
			noitruPhieuravien.IdKhoanoitru = IdKhoanoitru;
			noitruPhieuravien.TrangThai = TrangThai;
			noitruPhieuravien.TongsongayDieutri = TongsongayDieutri;
			noitruPhieuravien.PhuongphapDieutri = PhuongphapDieutri;
			noitruPhieuravien.YkienDexuat = YkienDexuat;
			noitruPhieuravien.LoidanBacsi = LoidanBacsi;
			noitruPhieuravien.MaKquaDieutri = MaKquaDieutri;
			noitruPhieuravien.MaKieuchuyenvien = MaKieuchuyenvien;
			noitruPhieuravien.MaTinhtrangravien = MaTinhtrangravien;
			noitruPhieuravien.IdBenhvienDi = IdBenhvienDi;
			noitruPhieuravien.TrangthaiChuyenvien = TrangthaiChuyenvien;
			noitruPhieuravien.IdBacsiChuyenvien = IdBacsiChuyenvien;
			noitruPhieuravien.MabenhChinh = MabenhChinh;
			noitruPhieuravien.MabenhPhu = MabenhPhu;
			noitruPhieuravien.MabenhBienchung = MabenhBienchung;
			noitruPhieuravien.MabenhNguyennhan = MabenhNguyennhan;
			noitruPhieuravien.MabenhGiaiphau = MabenhGiaiphau;
			noitruPhieuravien.PhuhopChandoanlamsang = PhuhopChandoanlamsang;
			noitruPhieuravien.TthaiIn = TthaiIn;
			noitruPhieuravien.NgayCapgiayravien = NgayCapgiayravien;
			noitruPhieuravien.NgayTronvien = NgayTronvien;
			noitruPhieuravien.MaLydotronvien = MaLydotronvien;
			noitruPhieuravien.NgayRavien = NgayRavien;
			noitruPhieuravien.NguoiTao = NguoiTao;
			noitruPhieuravien.NgayTao = NgayTao;
			noitruPhieuravien.NgaySua = NgaySua;
			noitruPhieuravien.NguoiSua = NguoiSua;
			noitruPhieuravien.MotaBenhchinh = MotaBenhchinh;
			noitruPhieuravien.Save(this.UserName);
		}

		// Token: 0x04000B96 RID: 2966
		private NoitruPhieuravien thisSchemaLoad = new NoitruPhieuravien();

		// Token: 0x04000B97 RID: 2967
		private string userName = string.Empty;
	}
}
