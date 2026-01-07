using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200018D RID: 397
	[DataObject]
	public class NoitruPhieudieutriController
	{
		// Token: 0x17001519 RID: 5401
		// (get) Token: 0x06003613 RID: 13843 RVA: 0x000CE4B4 File Offset: 0x000CC6B4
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

		// Token: 0x06003614 RID: 13844 RVA: 0x000CE524 File Offset: 0x000CC724
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruPhieudieutriCollection FetchAll()
		{
			NoitruPhieudieutriCollection noitruPhieudieutriCollection = new NoitruPhieudieutriCollection();
			Query query = new Query(NoitruPhieudieutri.Schema);
			noitruPhieudieutriCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruPhieudieutriCollection;
		}

		// Token: 0x06003615 RID: 13845 RVA: 0x000CE558 File Offset: 0x000CC758
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhieudieutriCollection FetchByID(object IdPhieudieutri)
		{
			return new NoitruPhieudieutriCollection().Where("id_phieudieutri", IdPhieudieutri).Load();
		}

		// Token: 0x06003616 RID: 13846 RVA: 0x000CE584 File Offset: 0x000CC784
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhieudieutriCollection FetchByQuery(Query qry)
		{
			NoitruPhieudieutriCollection noitruPhieudieutriCollection = new NoitruPhieudieutriCollection();
			noitruPhieudieutriCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruPhieudieutriCollection;
		}

		// Token: 0x06003617 RID: 13847 RVA: 0x000CE5AC File Offset: 0x000CC7AC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieudieutri)
		{
			return ActiveRecord<NoitruPhieudieutri>.Delete(IdPhieudieutri) == 1;
		}

		// Token: 0x06003618 RID: 13848 RVA: 0x000CE5C8 File Offset: 0x000CC7C8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieudieutri)
		{
			return ActiveRecord<NoitruPhieudieutri>.Destroy(IdPhieudieutri) == 1;
		}

		// Token: 0x06003619 RID: 13849 RVA: 0x000CE5E4 File Offset: 0x000CC7E4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLuotkham, long? IdBenhnhan, short? IdBacsi, long? IdBuongGiuong, int? IdBuong, int? IdGiuong, short? IdKhoanoitru, string Thu, string ThongtinTheodoi, string ThongtinDieutri, DateTime? NgayDieutri, string GioDieutri, byte? TthaiBosung, byte? TthaiIn, byte? TrangThai, int? IdGoi, byte? TrongGoi, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua)
		{
			new NoitruPhieudieutri
			{
				MaLuotkham = MaLuotkham,
				IdBenhnhan = IdBenhnhan,
				IdBacsi = IdBacsi,
				IdBuongGiuong = IdBuongGiuong,
				IdBuong = IdBuong,
				IdGiuong = IdGiuong,
				IdKhoanoitru = IdKhoanoitru,
				Thu = Thu,
				ThongtinTheodoi = ThongtinTheodoi,
				ThongtinDieutri = ThongtinDieutri,
				NgayDieutri = NgayDieutri,
				GioDieutri = GioDieutri,
				TthaiBosung = TthaiBosung,
				TthaiIn = TthaiIn,
				TrangThai = TrangThai,
				IdGoi = IdGoi,
				TrongGoi = TrongGoi,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua,
				TenMaytao = TenMaytao,
				TenMaysua = TenMaysua
			}.Save(this.UserName);
		}

		// Token: 0x0600361A RID: 13850 RVA: 0x000CE6E4 File Offset: 0x000CC8E4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdPhieudieutri, string MaLuotkham, long? IdBenhnhan, short? IdBacsi, long? IdBuongGiuong, int? IdBuong, int? IdGiuong, short? IdKhoanoitru, string Thu, string ThongtinTheodoi, string ThongtinDieutri, DateTime? NgayDieutri, string GioDieutri, byte? TthaiBosung, byte? TthaiIn, byte? TrangThai, int? IdGoi, byte? TrongGoi, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua)
		{
			NoitruPhieudieutri noitruPhieudieutri = new NoitruPhieudieutri();
			noitruPhieudieutri.MarkOld();
			noitruPhieudieutri.IsLoaded = true;
			noitruPhieudieutri.IdPhieudieutri = IdPhieudieutri;
			noitruPhieudieutri.MaLuotkham = MaLuotkham;
			noitruPhieudieutri.IdBenhnhan = IdBenhnhan;
			noitruPhieudieutri.IdBacsi = IdBacsi;
			noitruPhieudieutri.IdBuongGiuong = IdBuongGiuong;
			noitruPhieudieutri.IdBuong = IdBuong;
			noitruPhieudieutri.IdGiuong = IdGiuong;
			noitruPhieudieutri.IdKhoanoitru = IdKhoanoitru;
			noitruPhieudieutri.Thu = Thu;
			noitruPhieudieutri.ThongtinTheodoi = ThongtinTheodoi;
			noitruPhieudieutri.ThongtinDieutri = ThongtinDieutri;
			noitruPhieudieutri.NgayDieutri = NgayDieutri;
			noitruPhieudieutri.GioDieutri = GioDieutri;
			noitruPhieudieutri.TthaiBosung = TthaiBosung;
			noitruPhieudieutri.TthaiIn = TthaiIn;
			noitruPhieudieutri.TrangThai = TrangThai;
			noitruPhieudieutri.IdGoi = IdGoi;
			noitruPhieudieutri.TrongGoi = TrongGoi;
			noitruPhieudieutri.NgayTao = NgayTao;
			noitruPhieudieutri.NguoiTao = NguoiTao;
			noitruPhieudieutri.NgaySua = NgaySua;
			noitruPhieudieutri.NguoiSua = NguoiSua;
			noitruPhieudieutri.IpMaytao = IpMaytao;
			noitruPhieudieutri.IpMaysua = IpMaysua;
			noitruPhieudieutri.TenMaytao = TenMaytao;
			noitruPhieudieutri.TenMaysua = TenMaysua;
			noitruPhieudieutri.Save(this.UserName);
		}

		// Token: 0x04000B69 RID: 2921
		private NoitruPhieudieutri thisSchemaLoad = new NoitruPhieudieutri();

		// Token: 0x04000B6A RID: 2922
		private string userName = string.Empty;
	}
}
