using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200010D RID: 269
	[DataObject]
	public class NoitruPhieuravienController
	{
		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x0600237E RID: 9086 RVA: 0x00086D68 File Offset: 0x00084F68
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

		// Token: 0x0600237F RID: 9087 RVA: 0x00086DD8 File Offset: 0x00084FD8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruPhieuravienCollection FetchAll()
		{
			NoitruPhieuravienCollection noitruPhieuravienCollection = new NoitruPhieuravienCollection();
			Query query = new Query(NoitruPhieuravien.Schema);
			noitruPhieuravienCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruPhieuravienCollection;
		}

		// Token: 0x06002380 RID: 9088 RVA: 0x00086E0C File Offset: 0x0008500C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhieuravienCollection FetchByID(object IdRavien)
		{
			return new NoitruPhieuravienCollection().Where("id_ravien", IdRavien).Load();
		}

		// Token: 0x06002381 RID: 9089 RVA: 0x00086E38 File Offset: 0x00085038
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhieuravienCollection FetchByQuery(Query qry)
		{
			NoitruPhieuravienCollection noitruPhieuravienCollection = new NoitruPhieuravienCollection();
			noitruPhieuravienCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruPhieuravienCollection;
		}

		// Token: 0x06002382 RID: 9090 RVA: 0x00086E60 File Offset: 0x00085060
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdRavien)
		{
			return ActiveRecord<NoitruPhieuravien>.Delete(IdRavien) == 1;
		}

		// Token: 0x06002383 RID: 9091 RVA: 0x00086E7C File Offset: 0x0008507C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdRavien)
		{
			return ActiveRecord<NoitruPhieuravien>.Destroy(IdRavien) == 1;
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x00086E98 File Offset: 0x00085098
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string SophieuRavien, long? IdBenhnhan, string MaLuotkham, int? SoBenhAn, int? IdKhoaravien, int? IdKhoanoitru, byte? TrangThai, int TongsongayDieutri, string PhuongphapDieutri, string YkienDexuat, string LoidanBacsi, string MaKquaDieutri, string MaKieuchuyenvien, string MaTinhtrangravien, short? IdBenhvienDi, byte TrangthaiChuyenvien, short? IdBacsiChuyenvien, string MabenhChinh, string MabenhPhu, string MabenhBienchung, string MabenhNguyennhan, string MabenhGiaiphau, byte PhuhopChandoanlamsang, byte? TthaiIn, DateTime? NgayCapgiayravien, DateTime? NgayTronvien, string MaLydotronvien, DateTime NgayRavien, string NguoiTao, DateTime NgayTao, DateTime? NgaySua, string NguoiSua)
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
				NguoiSua = NguoiSua
			}.Save(this.UserName);
		}

		// Token: 0x06002385 RID: 9093 RVA: 0x00086FD8 File Offset: 0x000851D8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdRavien, string SophieuRavien, long? IdBenhnhan, string MaLuotkham, int? SoBenhAn, int? IdKhoaravien, int? IdKhoanoitru, byte? TrangThai, int TongsongayDieutri, string PhuongphapDieutri, string YkienDexuat, string LoidanBacsi, string MaKquaDieutri, string MaKieuchuyenvien, string MaTinhtrangravien, short? IdBenhvienDi, byte TrangthaiChuyenvien, short? IdBacsiChuyenvien, string MabenhChinh, string MabenhPhu, string MabenhBienchung, string MabenhNguyennhan, string MabenhGiaiphau, byte PhuhopChandoanlamsang, byte? TthaiIn, DateTime? NgayCapgiayravien, DateTime? NgayTronvien, string MaLydotronvien, DateTime NgayRavien, string NguoiTao, DateTime NgayTao, DateTime? NgaySua, string NguoiSua)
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
			noitruPhieuravien.Save(this.UserName);
		}

		// Token: 0x04000774 RID: 1908
		private NoitruPhieuravien thisSchemaLoad = new NoitruPhieuravien();

		// Token: 0x04000775 RID: 1909
		private string userName = string.Empty;
	}
}
