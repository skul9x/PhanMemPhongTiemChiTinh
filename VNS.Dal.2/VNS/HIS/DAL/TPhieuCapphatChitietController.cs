using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200025E RID: 606
	[DataObject]
	public class TPhieuCapphatChitietController
	{
		// Token: 0x17001935 RID: 6453
		// (get) Token: 0x06004ABA RID: 19130 RVA: 0x0012AF68 File Offset: 0x00129168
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

		// Token: 0x06004ABB RID: 19131 RVA: 0x0012AFD8 File Offset: 0x001291D8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TPhieuCapphatChitietCollection FetchAll()
		{
			TPhieuCapphatChitietCollection tphieuCapphatChitietCollection = new TPhieuCapphatChitietCollection();
			Query query = new Query(TPhieuCapphatChitiet.Schema);
			tphieuCapphatChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return tphieuCapphatChitietCollection;
		}

		// Token: 0x06004ABC RID: 19132 RVA: 0x0012B00C File Offset: 0x0012920C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuCapphatChitietCollection FetchByID(object IdChitiet)
		{
			return new TPhieuCapphatChitietCollection().Where("id_chitiet", IdChitiet).Load();
		}

		// Token: 0x06004ABD RID: 19133 RVA: 0x0012B038 File Offset: 0x00129238
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TPhieuCapphatChitietCollection FetchByQuery(Query qry)
		{
			TPhieuCapphatChitietCollection tphieuCapphatChitietCollection = new TPhieuCapphatChitietCollection();
			tphieuCapphatChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tphieuCapphatChitietCollection;
		}

		// Token: 0x06004ABE RID: 19134 RVA: 0x0012B060 File Offset: 0x00129260
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitiet)
		{
			return ActiveRecord<TPhieuCapphatChitiet>.Delete(IdChitiet) == 1;
		}

		// Token: 0x06004ABF RID: 19135 RVA: 0x0012B07C File Offset: 0x0012927C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitiet)
		{
			return ActiveRecord<TPhieuCapphatChitiet>.Destroy(IdChitiet) == 1;
		}

		// Token: 0x06004AC0 RID: 19136 RVA: 0x0012B098 File Offset: 0x00129298
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdCapphat, int IdDonthuoc, int IdChitietdonthuoc, DateTime? NgayKedon, long? IdBenhnhan, string MaLuotkham, short? DaLinh, decimal SoLuong, decimal? ThucLinh, decimal? SoLuongtralai, int IdThuoc, int IdKho, long? IdThuockho, long? IdPhieuxuatthuocBenhnhan, string NguoiSua, DateTime? NgaySua, long? IdPhieutralai, byte? TrangthaiTralai)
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

		// Token: 0x06004AC1 RID: 19137 RVA: 0x0012B158 File Offset: 0x00129358
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdChitiet, int IdCapphat, int IdDonthuoc, int IdChitietdonthuoc, DateTime? NgayKedon, long? IdBenhnhan, string MaLuotkham, short? DaLinh, decimal SoLuong, decimal? ThucLinh, decimal? SoLuongtralai, int IdThuoc, int IdKho, long? IdThuockho, long? IdPhieuxuatthuocBenhnhan, string NguoiSua, DateTime? NgaySua, long? IdPhieutralai, byte? TrangthaiTralai)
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

		// Token: 0x04000DAB RID: 3499
		private TPhieuCapphatChitiet thisSchemaLoad = new TPhieuCapphatChitiet();

		// Token: 0x04000DAC RID: 3500
		private string userName = string.Empty;
	}
}
