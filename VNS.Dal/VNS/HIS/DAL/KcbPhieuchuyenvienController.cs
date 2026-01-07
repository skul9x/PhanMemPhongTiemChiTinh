using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000C5 RID: 197
	[DataObject]
	public class KcbPhieuchuyenvienController
	{
		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x06001A59 RID: 6745 RVA: 0x000654B4 File Offset: 0x000636B4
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

		// Token: 0x06001A5A RID: 6746 RVA: 0x00065524 File Offset: 0x00063724
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbPhieuchuyenvienCollection FetchAll()
		{
			KcbPhieuchuyenvienCollection kcbPhieuchuyenvienCollection = new KcbPhieuchuyenvienCollection();
			Query query = new Query(KcbPhieuchuyenvien.Schema);
			kcbPhieuchuyenvienCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbPhieuchuyenvienCollection;
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x00065558 File Offset: 0x00063758
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuchuyenvienCollection FetchByID(object IdPhieu)
		{
			return new KcbPhieuchuyenvienCollection().Where("id_phieu", IdPhieu).Load();
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x00065584 File Offset: 0x00063784
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuchuyenvienCollection FetchByQuery(Query qry)
		{
			KcbPhieuchuyenvienCollection kcbPhieuchuyenvienCollection = new KcbPhieuchuyenvienCollection();
			kcbPhieuchuyenvienCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbPhieuchuyenvienCollection;
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x000655AC File Offset: 0x000637AC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieu)
		{
			return ActiveRecord<KcbPhieuchuyenvien>.Delete(IdPhieu) == 1;
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x000655C8 File Offset: 0x000637C8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieu)
		{
			return ActiveRecord<KcbPhieuchuyenvien>.Destroy(IdPhieu) == 1;
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x000655E4 File Offset: 0x000637E4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long SoChuyentuyen, long IdBenhnhan, string MaLuotkham, DateTime NgayChuyenvien, short IdBenhvienChuyenden, string DauhieuCls, string KetquaXnCls, string Mabenh, string ChanDoan, string ThuocSudung, string TrangthaiBenhnhan, string LydoChuyen, string HuongDieutri, string PhuongtienChuyen, string TenNguoichuyen, int? IdKhoanoitru, int? IdBuong, int? IdGiuong, int? IdRavien, byte NoiTru, short? IdBacsiChuyenvien, DateTime NgayTao, string NguoiTao, string IpMaytao, string NguoiSua, DateTime? NgaySua)
		{
			new KcbPhieuchuyenvien
			{
				SoChuyentuyen = SoChuyentuyen,
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				NgayChuyenvien = NgayChuyenvien,
				IdBenhvienChuyenden = IdBenhvienChuyenden,
				DauhieuCls = DauhieuCls,
				KetquaXnCls = KetquaXnCls,
				Mabenh = Mabenh,
				ChanDoan = ChanDoan,
				ThuocSudung = ThuocSudung,
				TrangthaiBenhnhan = TrangthaiBenhnhan,
				LydoChuyen = LydoChuyen,
				HuongDieutri = HuongDieutri,
				PhuongtienChuyen = PhuongtienChuyen,
				TenNguoichuyen = TenNguoichuyen,
				IdKhoanoitru = IdKhoanoitru,
				IdBuong = IdBuong,
				IdGiuong = IdGiuong,
				IdRavien = IdRavien,
				NoiTru = NoiTru,
				IdBacsiChuyenvien = IdBacsiChuyenvien,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				IpMaytao = IpMaytao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x000656EC File Offset: 0x000638EC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdPhieu, long SoChuyentuyen, long IdBenhnhan, string MaLuotkham, DateTime NgayChuyenvien, short IdBenhvienChuyenden, string DauhieuCls, string KetquaXnCls, string Mabenh, string ChanDoan, string ThuocSudung, string TrangthaiBenhnhan, string LydoChuyen, string HuongDieutri, string PhuongtienChuyen, string TenNguoichuyen, int? IdKhoanoitru, int? IdBuong, int? IdGiuong, int? IdRavien, byte NoiTru, short? IdBacsiChuyenvien, DateTime NgayTao, string NguoiTao, string IpMaytao, string NguoiSua, DateTime? NgaySua)
		{
			KcbPhieuchuyenvien kcbPhieuchuyenvien = new KcbPhieuchuyenvien();
			kcbPhieuchuyenvien.MarkOld();
			kcbPhieuchuyenvien.IsLoaded = true;
			kcbPhieuchuyenvien.IdPhieu = IdPhieu;
			kcbPhieuchuyenvien.SoChuyentuyen = SoChuyentuyen;
			kcbPhieuchuyenvien.IdBenhnhan = IdBenhnhan;
			kcbPhieuchuyenvien.MaLuotkham = MaLuotkham;
			kcbPhieuchuyenvien.NgayChuyenvien = NgayChuyenvien;
			kcbPhieuchuyenvien.IdBenhvienChuyenden = IdBenhvienChuyenden;
			kcbPhieuchuyenvien.DauhieuCls = DauhieuCls;
			kcbPhieuchuyenvien.KetquaXnCls = KetquaXnCls;
			kcbPhieuchuyenvien.Mabenh = Mabenh;
			kcbPhieuchuyenvien.ChanDoan = ChanDoan;
			kcbPhieuchuyenvien.ThuocSudung = ThuocSudung;
			kcbPhieuchuyenvien.TrangthaiBenhnhan = TrangthaiBenhnhan;
			kcbPhieuchuyenvien.LydoChuyen = LydoChuyen;
			kcbPhieuchuyenvien.HuongDieutri = HuongDieutri;
			kcbPhieuchuyenvien.PhuongtienChuyen = PhuongtienChuyen;
			kcbPhieuchuyenvien.TenNguoichuyen = TenNguoichuyen;
			kcbPhieuchuyenvien.IdKhoanoitru = IdKhoanoitru;
			kcbPhieuchuyenvien.IdBuong = IdBuong;
			kcbPhieuchuyenvien.IdGiuong = IdGiuong;
			kcbPhieuchuyenvien.IdRavien = IdRavien;
			kcbPhieuchuyenvien.NoiTru = NoiTru;
			kcbPhieuchuyenvien.IdBacsiChuyenvien = IdBacsiChuyenvien;
			kcbPhieuchuyenvien.NgayTao = NgayTao;
			kcbPhieuchuyenvien.NguoiTao = NguoiTao;
			kcbPhieuchuyenvien.IpMaytao = IpMaytao;
			kcbPhieuchuyenvien.NguoiSua = NguoiSua;
			kcbPhieuchuyenvien.NgaySua = NgaySua;
			kcbPhieuchuyenvien.Save(this.UserName);
		}

		// Token: 0x040005BE RID: 1470
		private KcbPhieuchuyenvien thisSchemaLoad = new KcbPhieuchuyenvien();

		// Token: 0x040005BF RID: 1471
		private string userName = string.Empty;
	}
}
