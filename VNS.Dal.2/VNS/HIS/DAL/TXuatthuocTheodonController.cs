using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200029E RID: 670
	[DataObject]
	public class TXuatthuocTheodonController
	{
		// Token: 0x17001C11 RID: 7185
		// (get) Token: 0x060052C6 RID: 21190 RVA: 0x00148668 File Offset: 0x00146868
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

		// Token: 0x060052C7 RID: 21191 RVA: 0x001486D8 File Offset: 0x001468D8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TXuatthuocTheodonCollection FetchAll()
		{
			TXuatthuocTheodonCollection txuatthuocTheodonCollection = new TXuatthuocTheodonCollection();
			Query query = new Query(TXuatthuocTheodon.Schema);
			txuatthuocTheodonCollection.LoadAndCloseReader(query.ExecuteReader());
			return txuatthuocTheodonCollection;
		}

		// Token: 0x060052C8 RID: 21192 RVA: 0x0014870C File Offset: 0x0014690C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TXuatthuocTheodonCollection FetchByID(object IdPhieu)
		{
			return new TXuatthuocTheodonCollection().Where("id_phieu", IdPhieu).Load();
		}

		// Token: 0x060052C9 RID: 21193 RVA: 0x00148738 File Offset: 0x00146938
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TXuatthuocTheodonCollection FetchByQuery(Query qry)
		{
			TXuatthuocTheodonCollection txuatthuocTheodonCollection = new TXuatthuocTheodonCollection();
			txuatthuocTheodonCollection.LoadAndCloseReader(qry.ExecuteReader());
			return txuatthuocTheodonCollection;
		}

		// Token: 0x060052CA RID: 21194 RVA: 0x00148760 File Offset: 0x00146960
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieu)
		{
			return ActiveRecord<TXuatthuocTheodon>.Delete(IdPhieu) == 1;
		}

		// Token: 0x060052CB RID: 21195 RVA: 0x0014877C File Offset: 0x0014697C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieu)
		{
			return ActiveRecord<TXuatthuocTheodon>.Destroy(IdPhieu) == 1;
		}

		// Token: 0x060052CC RID: 21196 RVA: 0x00148798 File Offset: 0x00146998
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdPhieuXuat, int IdThuoc, decimal SoLuong, decimal DonGia, decimal PhuThu, decimal BnhanChitra, decimal BhytChitra, int? PtramBhyt, string ChiDan, string CachDung, string ChidanThem, string SolanDung, string SoluongDung, DateTime? NgayTao, string NguoiTao, int? IdChitietdonthuoc, int? IdDonthuoc)
		{
			new TXuatthuocTheodon
			{
				IdPhieuXuat = IdPhieuXuat,
				IdThuoc = IdThuoc,
				SoLuong = SoLuong,
				DonGia = DonGia,
				PhuThu = PhuThu,
				BnhanChitra = BnhanChitra,
				BhytChitra = BhytChitra,
				PtramBhyt = PtramBhyt,
				ChiDan = ChiDan,
				CachDung = CachDung,
				ChidanThem = ChidanThem,
				SolanDung = SolanDung,
				SoluongDung = SoluongDung,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				IdChitietdonthuoc = IdChitietdonthuoc,
				IdDonthuoc = IdDonthuoc
			}.Save(this.UserName);
		}

		// Token: 0x060052CD RID: 21197 RVA: 0x00148850 File Offset: 0x00146A50
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdPhieu, int IdPhieuXuat, int IdThuoc, decimal SoLuong, decimal DonGia, decimal PhuThu, decimal BnhanChitra, decimal BhytChitra, int? PtramBhyt, string ChiDan, string CachDung, string ChidanThem, string SolanDung, string SoluongDung, DateTime? NgayTao, string NguoiTao, int? IdChitietdonthuoc, int? IdDonthuoc)
		{
			TXuatthuocTheodon txuatthuocTheodon = new TXuatthuocTheodon();
			txuatthuocTheodon.MarkOld();
			txuatthuocTheodon.IsLoaded = true;
			txuatthuocTheodon.IdPhieu = IdPhieu;
			txuatthuocTheodon.IdPhieuXuat = IdPhieuXuat;
			txuatthuocTheodon.IdThuoc = IdThuoc;
			txuatthuocTheodon.SoLuong = SoLuong;
			txuatthuocTheodon.DonGia = DonGia;
			txuatthuocTheodon.PhuThu = PhuThu;
			txuatthuocTheodon.BnhanChitra = BnhanChitra;
			txuatthuocTheodon.BhytChitra = BhytChitra;
			txuatthuocTheodon.PtramBhyt = PtramBhyt;
			txuatthuocTheodon.ChiDan = ChiDan;
			txuatthuocTheodon.CachDung = CachDung;
			txuatthuocTheodon.ChidanThem = ChidanThem;
			txuatthuocTheodon.SolanDung = SolanDung;
			txuatthuocTheodon.SoluongDung = SoluongDung;
			txuatthuocTheodon.NgayTao = NgayTao;
			txuatthuocTheodon.NguoiTao = NguoiTao;
			txuatthuocTheodon.IdChitietdonthuoc = IdChitietdonthuoc;
			txuatthuocTheodon.IdDonthuoc = IdDonthuoc;
			txuatthuocTheodon.Save(this.UserName);
		}

		// Token: 0x04000F29 RID: 3881
		private TXuatthuocTheodon thisSchemaLoad = new TXuatthuocTheodon();

		// Token: 0x04000F2A RID: 3882
		private string userName = string.Empty;
	}
}
