using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001CA RID: 458
	[DataObject]
	public class TPhieuCapphatChitietController
	{
		// Token: 0x1700113B RID: 4411
		// (get) Token: 0x060035A5 RID: 13733 RVA: 0x000D085C File Offset: 0x000CEA5C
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

		// Token: 0x060035A6 RID: 13734 RVA: 0x000D08CC File Offset: 0x000CEACC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieuCapphatChitietCollection FetchAll()
		{
			TPhieuCapphatChitietCollection tphieuCapphatChitietCollection = new TPhieuCapphatChitietCollection();
			Query query = new Query(TPhieuCapphatChitiet.Schema);
			tphieuCapphatChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieuCapphatChitietCollection;
		}

		// Token: 0x060035A7 RID: 13735 RVA: 0x000D0900 File Offset: 0x000CEB00
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuCapphatChitietCollection FetchByID(object IdChitiet)
		{
			return new TPhieuCapphatChitietCollection().Where("id_chitiet", IdChitiet).Load();
		}

		// Token: 0x060035A8 RID: 13736 RVA: 0x000D092C File Offset: 0x000CEB2C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuCapphatChitietCollection FetchByQuery(Query qry)
		{
			TPhieuCapphatChitietCollection tphieuCapphatChitietCollection = new TPhieuCapphatChitietCollection();
			tphieuCapphatChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieuCapphatChitietCollection;
		}

		// Token: 0x060035A9 RID: 13737 RVA: 0x000D0954 File Offset: 0x000CEB54
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitiet)
		{
			return ActiveRecord<TPhieuCapphatChitiet>.Delete(IdChitiet) == 1;
		}

		// Token: 0x060035AA RID: 13738 RVA: 0x000D0970 File Offset: 0x000CEB70
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitiet)
		{
			return ActiveRecord<TPhieuCapphatChitiet>.Destroy(IdChitiet) == 1;
		}

		// Token: 0x060035AB RID: 13739 RVA: 0x000D098C File Offset: 0x000CEB8C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdCapphat, int IdDonthuoc, int IdChitietdonthuoc, DateTime? NgayKedon, long? IdBenhnhan, string MaLuotkham, short? DaLinh, int SoLuong, int? ThucLinh, int? SoLuongtralai, int IdThuoc, int IdKho, long? IdThuockho, long? IdPhieuxuatthuocBenhnhan, string NguoiSua, DateTime? NgaySua, long? IdPhieutralai, byte? TrangthaiTralai)
		{
			new TPhieuCapphatChitiet
			{
				IdCapphat = IdCapphat,
				IdDonthuoc = IdDonthuoc,
				IdChitietdonthuoc = IdChitietdonthuoc,
				NgayKedon = NgayKedon,
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				DaLinh = DaLinh,
				SoLuong = SoLuong,
				ThucLinh = ThucLinh,
				SoLuongtralai = SoLuongtralai,
				IdThuoc = IdThuoc,
				IdKho = IdKho,
				IdThuockho = IdThuockho,
				IdPhieuxuatthuocBenhnhan = IdPhieuxuatthuocBenhnhan,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				IdPhieutralai = IdPhieutralai,
				TrangthaiTralai = TrangthaiTralai
			}.Save(this.UserName);
		}

		// Token: 0x060035AC RID: 13740 RVA: 0x000D0A4C File Offset: 0x000CEC4C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdChitiet, int IdCapphat, int IdDonthuoc, int IdChitietdonthuoc, DateTime? NgayKedon, long? IdBenhnhan, string MaLuotkham, short? DaLinh, int SoLuong, int? ThucLinh, int? SoLuongtralai, int IdThuoc, int IdKho, long? IdThuockho, long? IdPhieuxuatthuocBenhnhan, string NguoiSua, DateTime? NgaySua, long? IdPhieutralai, byte? TrangthaiTralai)
		{
			TPhieuCapphatChitiet tphieuCapphatChitiet = new TPhieuCapphatChitiet();
			tphieuCapphatChitiet.MarkOld();
			tphieuCapphatChitiet.IsLoaded = true;
			tphieuCapphatChitiet.IdChitiet = IdChitiet;
			tphieuCapphatChitiet.IdCapphat = IdCapphat;
			tphieuCapphatChitiet.IdDonthuoc = IdDonthuoc;
			tphieuCapphatChitiet.IdChitietdonthuoc = IdChitietdonthuoc;
			tphieuCapphatChitiet.NgayKedon = NgayKedon;
			tphieuCapphatChitiet.IdBenhnhan = IdBenhnhan;
			tphieuCapphatChitiet.MaLuotkham = MaLuotkham;
			tphieuCapphatChitiet.DaLinh = DaLinh;
			tphieuCapphatChitiet.SoLuong = SoLuong;
			tphieuCapphatChitiet.ThucLinh = ThucLinh;
			tphieuCapphatChitiet.SoLuongtralai = SoLuongtralai;
			tphieuCapphatChitiet.IdThuoc = IdThuoc;
			tphieuCapphatChitiet.IdKho = IdKho;
			tphieuCapphatChitiet.IdThuockho = IdThuockho;
			tphieuCapphatChitiet.IdPhieuxuatthuocBenhnhan = IdPhieuxuatthuocBenhnhan;
			tphieuCapphatChitiet.NguoiSua = NguoiSua;
			tphieuCapphatChitiet.NgaySua = NgaySua;
			tphieuCapphatChitiet.IdPhieutralai = IdPhieutralai;
			tphieuCapphatChitiet.TrangthaiTralai = TrangthaiTralai;
			tphieuCapphatChitiet.Save(this.UserName);
		}

		// Token: 0x0400096D RID: 2413
		private TPhieuCapphatChitiet thisSchemaLoad = new TPhieuCapphatChitiet();

		// Token: 0x0400096E RID: 2414
		private string userName = string.Empty;
	}
}
