using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000D5 RID: 213
	[DataObject]
	public class KcbPhieuthuController
	{
		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06001C0C RID: 7180 RVA: 0x0006AF6C File Offset: 0x0006916C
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

		// Token: 0x06001C0D RID: 7181 RVA: 0x0006AFDC File Offset: 0x000691DC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbPhieuthuCollection FetchAll()
		{
			KcbPhieuthuCollection kcbPhieuthuCollection = new KcbPhieuthuCollection();
			Query query = new Query(KcbPhieuthu.Schema);
			kcbPhieuthuCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbPhieuthuCollection;
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x0006B010 File Offset: 0x00069210
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuthuCollection FetchByID(object IdPhieuthu)
		{
			return new KcbPhieuthuCollection().Where("id_phieuthu", IdPhieuthu).Load();
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x0006B03C File Offset: 0x0006923C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuthuCollection FetchByQuery(Query qry)
		{
			KcbPhieuthuCollection kcbPhieuthuCollection = new KcbPhieuthuCollection();
			kcbPhieuthuCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbPhieuthuCollection;
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x0006B064 File Offset: 0x00069264
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieuthu)
		{
			return ActiveRecord<KcbPhieuthu>.Delete(IdPhieuthu) == 1;
		}

		// Token: 0x06001C11 RID: 7185 RVA: 0x0006B080 File Offset: 0x00069280
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieuthu)
		{
			return ActiveRecord<KcbPhieuthu>.Destroy(IdPhieuthu) == 1;
		}

		// Token: 0x06001C12 RID: 7186 RVA: 0x0006B09C File Offset: 0x0006929C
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

		// Token: 0x06001C13 RID: 7187 RVA: 0x0006B19C File Offset: 0x0006939C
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

		// Token: 0x04000603 RID: 1539
		private KcbPhieuthu thisSchemaLoad = new KcbPhieuthu();

		// Token: 0x04000604 RID: 1540
		private string userName = string.Empty;
	}
}
