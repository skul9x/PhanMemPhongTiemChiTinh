using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000169 RID: 361
	[DataObject]
	public class NghiomLogController
	{
		// Token: 0x1700136B RID: 4971
		// (get) Token: 0x06003172 RID: 12658 RVA: 0x000BD2D0 File Offset: 0x000BB4D0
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

		// Token: 0x06003173 RID: 12659 RVA: 0x000BD340 File Offset: 0x000BB540
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NghiomLogCollection FetchAll()
		{
			NghiomLogCollection nghiomLogCollection = new NghiomLogCollection();
			Query query = new Query(NghiomLog.Schema);
			nghiomLogCollection.LoadAndCloseReader(query.ExecuteReader());
			return nghiomLogCollection;
		}

		// Token: 0x06003174 RID: 12660 RVA: 0x000BD374 File Offset: 0x000BB574
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NghiomLogCollection FetchByID(object IdNghiomLog)
		{
			return new NghiomLogCollection().Where("id_nghiom_log", IdNghiomLog).Load();
		}

		// Token: 0x06003175 RID: 12661 RVA: 0x000BD3A0 File Offset: 0x000BB5A0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NghiomLogCollection FetchByQuery(Query qry)
		{
			NghiomLogCollection nghiomLogCollection = new NghiomLogCollection();
			nghiomLogCollection.LoadAndCloseReader(qry.ExecuteReader());
			return nghiomLogCollection;
		}

		// Token: 0x06003176 RID: 12662 RVA: 0x000BD3C8 File Offset: 0x000BB5C8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdNghiomLog)
		{
			return ActiveRecord<NghiomLog>.Delete(IdNghiomLog) == 1;
		}

		// Token: 0x06003177 RID: 12663 RVA: 0x000BD3E4 File Offset: 0x000BB5E4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdNghiomLog)
		{
			return ActiveRecord<NghiomLog>.Destroy(IdNghiomLog) == 1;
		}

		// Token: 0x06003178 RID: 12664 RVA: 0x000BD400 File Offset: 0x000BB600
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdCapphat, string MauNghiom, string KiHieu, string MaQuyen, string Serie, long IdBenhnhan, string MaLuotkham, string DonviLamviec, string ChandoanPpdt, DateTime NghiTungay, DateTime NghiDenngay, decimal NghiSongay, string HotenCha, string HotenMe, short? IdNhanvien, short? BacsyKhambenh, short? TrangThai, string MaLydo, string NguoiHuy, string GhiChu, DateTime NgayCapphat, DateTime? NgayTao, string NguoiTao, string NguoiSua, DateTime? NgaySua, DateTime? NgayIn, string IpMaytao, string IpMaysua, int? LanIn, string NguoiIn)
		{
			new NghiomLog
			{
				IdCapphat = IdCapphat,
				MauNghiom = MauNghiom,
				KiHieu = KiHieu,
				MaQuyen = MaQuyen,
				Serie = Serie,
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				DonviLamviec = DonviLamviec,
				ChandoanPpdt = ChandoanPpdt,
				NghiTungay = NghiTungay,
				NghiDenngay = NghiDenngay,
				NghiSongay = NghiSongay,
				HotenCha = HotenCha,
				HotenMe = HotenMe,
				IdNhanvien = IdNhanvien,
				BacsyKhambenh = BacsyKhambenh,
				TrangThai = TrangThai,
				MaLydo = MaLydo,
				NguoiHuy = NguoiHuy,
				GhiChu = GhiChu,
				NgayCapphat = NgayCapphat,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				NgayIn = NgayIn,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua,
				LanIn = LanIn,
				NguoiIn = NguoiIn
			}.Save(this.UserName);
		}

		// Token: 0x06003179 RID: 12665 RVA: 0x000BD52C File Offset: 0x000BB72C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdNghiomLog, long IdCapphat, string MauNghiom, string KiHieu, string MaQuyen, string Serie, long IdBenhnhan, string MaLuotkham, string DonviLamviec, string ChandoanPpdt, DateTime NghiTungay, DateTime NghiDenngay, decimal NghiSongay, string HotenCha, string HotenMe, short? IdNhanvien, short? BacsyKhambenh, short? TrangThai, string MaLydo, string NguoiHuy, string GhiChu, DateTime NgayCapphat, DateTime? NgayTao, string NguoiTao, string NguoiSua, DateTime? NgaySua, DateTime? NgayIn, string IpMaytao, string IpMaysua, int? LanIn, string NguoiIn)
		{
			NghiomLog nghiomLog = new NghiomLog();
			nghiomLog.MarkOld();
			nghiomLog.IsLoaded = true;
			nghiomLog.IdNghiomLog = IdNghiomLog;
			nghiomLog.IdCapphat = IdCapphat;
			nghiomLog.MauNghiom = MauNghiom;
			nghiomLog.KiHieu = KiHieu;
			nghiomLog.MaQuyen = MaQuyen;
			nghiomLog.Serie = Serie;
			nghiomLog.IdBenhnhan = IdBenhnhan;
			nghiomLog.MaLuotkham = MaLuotkham;
			nghiomLog.DonviLamviec = DonviLamviec;
			nghiomLog.ChandoanPpdt = ChandoanPpdt;
			nghiomLog.NghiTungay = NghiTungay;
			nghiomLog.NghiDenngay = NghiDenngay;
			nghiomLog.NghiSongay = NghiSongay;
			nghiomLog.HotenCha = HotenCha;
			nghiomLog.HotenMe = HotenMe;
			nghiomLog.IdNhanvien = IdNhanvien;
			nghiomLog.BacsyKhambenh = BacsyKhambenh;
			nghiomLog.TrangThai = TrangThai;
			nghiomLog.MaLydo = MaLydo;
			nghiomLog.NguoiHuy = NguoiHuy;
			nghiomLog.GhiChu = GhiChu;
			nghiomLog.NgayCapphat = NgayCapphat;
			nghiomLog.NgayTao = NgayTao;
			nghiomLog.NguoiTao = NguoiTao;
			nghiomLog.NguoiSua = NguoiSua;
			nghiomLog.NgaySua = NgaySua;
			nghiomLog.NgayIn = NgayIn;
			nghiomLog.IpMaytao = IpMaytao;
			nghiomLog.IpMaysua = IpMaysua;
			nghiomLog.LanIn = LanIn;
			nghiomLog.NguoiIn = NguoiIn;
			nghiomLog.Save(this.UserName);
		}

		// Token: 0x04000A89 RID: 2697
		private NghiomLog thisSchemaLoad = new NghiomLog();

		// Token: 0x04000A8A RID: 2698
		private string userName = string.Empty;
	}
}
