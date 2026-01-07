using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200010D RID: 269
	[DataObject]
	public class KcbPhieuthuController
	{
		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06002494 RID: 9364 RVA: 0x0008BFCC File Offset: 0x0008A1CC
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

		// Token: 0x06002495 RID: 9365 RVA: 0x0008C03C File Offset: 0x0008A23C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbPhieuthuCollection FetchAll()
		{
			KcbPhieuthuCollection kcbPhieuthuCollection = new KcbPhieuthuCollection();
			Query query = new Query(KcbPhieuthu.Schema);
			kcbPhieuthuCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbPhieuthuCollection;
		}

		// Token: 0x06002496 RID: 9366 RVA: 0x0008C070 File Offset: 0x0008A270
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuthuCollection FetchByID(object IdPhieuthu)
		{
			return new KcbPhieuthuCollection().Where("id_phieuthu", IdPhieuthu).Load();
		}

		// Token: 0x06002497 RID: 9367 RVA: 0x0008C09C File Offset: 0x0008A29C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuthuCollection FetchByQuery(Query qry)
		{
			KcbPhieuthuCollection kcbPhieuthuCollection = new KcbPhieuthuCollection();
			kcbPhieuthuCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbPhieuthuCollection;
		}

		// Token: 0x06002498 RID: 9368 RVA: 0x0008C0C4 File Offset: 0x0008A2C4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieuthu)
		{
			return ActiveRecord<KcbPhieuthu>.Delete(IdPhieuthu) == 1;
		}

		// Token: 0x06002499 RID: 9369 RVA: 0x0008C0E0 File Offset: 0x0008A2E0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieuthu)
		{
			return ActiveRecord<KcbPhieuthu>.Destroy(IdPhieuthu) == 1;
		}

		// Token: 0x0600249A RID: 9370 RVA: 0x0008C0FC File Offset: 0x0008A2FC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaPhieuthu, long IdThanhtoan, long? IdBenhnhan, string MaLuotkham, DateTime NgayThuchien, string NguoiNop, string LydoNop, decimal SoTien, decimal? SotienGoc, string MaLydoChietkhau, decimal? TienChietkhauchitiet, decimal? TienChietkhau, decimal? TienChietkhauhoadon, short? SoluongChungtugoc, string TaikhoanNo, string TaikhoanCo, byte? LoaiPhieuthu, short? IdNhanvien, short? IdKhoaThuchien, byte? NoiTru, string NoiDung, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new KcbPhieuthu
			{
				MaPhieuthu = MaPhieuthu,
				IdThanhtoan = IdThanhtoan,
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				NgayThuchien = NgayThuchien,
				NguoiNop = NguoiNop,
				LydoNop = LydoNop,
				SoTien = SoTien,
				SotienGoc = SotienGoc,
				MaLydoChietkhau = MaLydoChietkhau,
				TienChietkhauchitiet = TienChietkhauchitiet,
				TienChietkhau = TienChietkhau,
				TienChietkhauhoadon = TienChietkhauhoadon,
				SoluongChungtugoc = SoluongChungtugoc,
				TaikhoanNo = TaikhoanNo,
				TaikhoanCo = TaikhoanCo,
				LoaiPhieuthu = LoaiPhieuthu,
				IdNhanvien = IdNhanvien,
				IdKhoaThuchien = IdKhoaThuchien,
				NoiTru = NoiTru,
				NoiDung = NoiDung,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x0600249B RID: 9371 RVA: 0x0008C1FC File Offset: 0x0008A3FC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdPhieuthu, string MaPhieuthu, long IdThanhtoan, long? IdBenhnhan, string MaLuotkham, DateTime NgayThuchien, string NguoiNop, string LydoNop, decimal SoTien, decimal? SotienGoc, string MaLydoChietkhau, decimal? TienChietkhauchitiet, decimal? TienChietkhau, decimal? TienChietkhauhoadon, short? SoluongChungtugoc, string TaikhoanNo, string TaikhoanCo, byte? LoaiPhieuthu, short? IdNhanvien, short? IdKhoaThuchien, byte? NoiTru, string NoiDung, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			KcbPhieuthu kcbPhieuthu = new KcbPhieuthu();
			kcbPhieuthu.MarkOld();
			kcbPhieuthu.IsLoaded = true;
			kcbPhieuthu.IdPhieuthu = IdPhieuthu;
			kcbPhieuthu.MaPhieuthu = MaPhieuthu;
			kcbPhieuthu.IdThanhtoan = IdThanhtoan;
			kcbPhieuthu.IdBenhnhan = IdBenhnhan;
			kcbPhieuthu.MaLuotkham = MaLuotkham;
			kcbPhieuthu.NgayThuchien = NgayThuchien;
			kcbPhieuthu.NguoiNop = NguoiNop;
			kcbPhieuthu.LydoNop = LydoNop;
			kcbPhieuthu.SoTien = SoTien;
			kcbPhieuthu.SotienGoc = SotienGoc;
			kcbPhieuthu.MaLydoChietkhau = MaLydoChietkhau;
			kcbPhieuthu.TienChietkhauchitiet = TienChietkhauchitiet;
			kcbPhieuthu.TienChietkhau = TienChietkhau;
			kcbPhieuthu.TienChietkhauhoadon = TienChietkhauhoadon;
			kcbPhieuthu.SoluongChungtugoc = SoluongChungtugoc;
			kcbPhieuthu.TaikhoanNo = TaikhoanNo;
			kcbPhieuthu.TaikhoanCo = TaikhoanCo;
			kcbPhieuthu.LoaiPhieuthu = LoaiPhieuthu;
			kcbPhieuthu.IdNhanvien = IdNhanvien;
			kcbPhieuthu.IdKhoaThuchien = IdKhoaThuchien;
			kcbPhieuthu.NoiTru = NoiTru;
			kcbPhieuthu.NoiDung = NoiDung;
			kcbPhieuthu.NguoiTao = NguoiTao;
			kcbPhieuthu.NgayTao = NgayTao;
			kcbPhieuthu.NguoiSua = NguoiSua;
			kcbPhieuthu.NgaySua = NgaySua;
			kcbPhieuthu.Save(this.UserName);
		}

		// Token: 0x040007F5 RID: 2037
		private KcbPhieuthu thisSchemaLoad = new KcbPhieuthu();

		// Token: 0x040007F6 RID: 2038
		private string userName = string.Empty;
	}
}
