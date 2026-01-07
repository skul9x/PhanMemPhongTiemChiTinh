using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000105 RID: 261
	[DataObject]
	public class NoitruPhieudieutriController
	{
		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x06002288 RID: 8840 RVA: 0x00083700 File Offset: 0x00081900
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

		// Token: 0x06002289 RID: 8841 RVA: 0x00083770 File Offset: 0x00081970
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruPhieudieutriCollection FetchAll()
		{
			NoitruPhieudieutriCollection noitruPhieudieutriCollection = new NoitruPhieudieutriCollection();
			Query query = new Query(NoitruPhieudieutri.Schema);
			noitruPhieudieutriCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruPhieudieutriCollection;
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x000837A4 File Offset: 0x000819A4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhieudieutriCollection FetchByID(object IdPhieudieutri)
		{
			return new NoitruPhieudieutriCollection().Where("id_phieudieutri", IdPhieudieutri).Load();
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x000837D0 File Offset: 0x000819D0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruPhieudieutriCollection FetchByQuery(Query qry)
		{
			NoitruPhieudieutriCollection noitruPhieudieutriCollection = new NoitruPhieudieutriCollection();
			noitruPhieudieutriCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruPhieudieutriCollection;
		}

		// Token: 0x0600228C RID: 8844 RVA: 0x000837F8 File Offset: 0x000819F8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieudieutri)
		{
			return ActiveRecord<NoitruPhieudieutri>.Delete(IdPhieudieutri) == 1;
		}

		// Token: 0x0600228D RID: 8845 RVA: 0x00083814 File Offset: 0x00081A14
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieudieutri)
		{
			return ActiveRecord<NoitruPhieudieutri>.Destroy(IdPhieudieutri) == 1;
		}

		// Token: 0x0600228E RID: 8846 RVA: 0x00083830 File Offset: 0x00081A30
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

		// Token: 0x0600228F RID: 8847 RVA: 0x00083930 File Offset: 0x00081B30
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

		// Token: 0x04000748 RID: 1864
		private NoitruPhieudieutri thisSchemaLoad = new NoitruPhieudieutri();

		// Token: 0x04000749 RID: 1865
		private string userName = string.Empty;
	}
}
