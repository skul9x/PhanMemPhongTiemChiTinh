using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000206 RID: 518
	[DataObject]
	public class TXuatthuocTheodonController
	{
		// Token: 0x1700140D RID: 5133
		// (get) Token: 0x06003D66 RID: 15718 RVA: 0x000ED40C File Offset: 0x000EB60C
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

		// Token: 0x06003D67 RID: 15719 RVA: 0x000ED47C File Offset: 0x000EB67C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TXuatthuocTheodonCollection FetchAll()
		{
			TXuatthuocTheodonCollection txuatthuocTheodonCollection = new TXuatthuocTheodonCollection();
			Query query = new Query(TXuatthuocTheodon.Schema);
			txuatthuocTheodonCollection.LoadAndCloseReader(query.ExecuteReader());
			return txuatthuocTheodonCollection;
		}

		// Token: 0x06003D68 RID: 15720 RVA: 0x000ED4B0 File Offset: 0x000EB6B0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TXuatthuocTheodonCollection FetchByID(object IdPhieu)
		{
			return new TXuatthuocTheodonCollection().Where("id_phieu", IdPhieu).Load();
		}

		// Token: 0x06003D69 RID: 15721 RVA: 0x000ED4DC File Offset: 0x000EB6DC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TXuatthuocTheodonCollection FetchByQuery(Query qry)
		{
			TXuatthuocTheodonCollection txuatthuocTheodonCollection = new TXuatthuocTheodonCollection();
			txuatthuocTheodonCollection.LoadAndCloseReader(qry.ExecuteReader());
			return txuatthuocTheodonCollection;
		}

		// Token: 0x06003D6A RID: 15722 RVA: 0x000ED504 File Offset: 0x000EB704
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieu)
		{
			return ActiveRecord<TXuatthuocTheodon>.Delete(IdPhieu) == 1;
		}

		// Token: 0x06003D6B RID: 15723 RVA: 0x000ED520 File Offset: 0x000EB720
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieu)
		{
			return ActiveRecord<TXuatthuocTheodon>.Destroy(IdPhieu) == 1;
		}

		// Token: 0x06003D6C RID: 15724 RVA: 0x000ED53C File Offset: 0x000EB73C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdPhieuXuat, int IdThuoc, int SoLuong, decimal DonGia, decimal PhuThu, decimal BnhanChitra, decimal BhytChitra, int? PtramBhyt, string ChiDan, string CachDung, string ChidanThem, string SolanDung, string SoluongDung, DateTime? NgayTao, string NguoiTao, int? IdChitietdonthuoc, int? IdDonthuoc)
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

		// Token: 0x06003D6D RID: 15725 RVA: 0x000ED5F4 File Offset: 0x000EB7F4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdPhieu, int IdPhieuXuat, int IdThuoc, int SoLuong, decimal DonGia, decimal PhuThu, decimal BnhanChitra, decimal BhytChitra, int? PtramBhyt, string ChiDan, string CachDung, string ChidanThem, string SolanDung, string SoluongDung, DateTime? NgayTao, string NguoiTao, int? IdChitietdonthuoc, int? IdDonthuoc)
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

		// Token: 0x04000AE5 RID: 2789
		private TXuatthuocTheodon thisSchemaLoad = new TXuatthuocTheodon();

		// Token: 0x04000AE6 RID: 2790
		private string userName = string.Empty;
	}
}
