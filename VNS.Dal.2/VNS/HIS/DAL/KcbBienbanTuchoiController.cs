using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000B5 RID: 181
	[DataObject]
	public class KcbBienbanTuchoiController
	{
		// Token: 0x1700086E RID: 2158
		// (get) Token: 0x06001662 RID: 5730 RVA: 0x00052E64 File Offset: 0x00051064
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

		// Token: 0x06001663 RID: 5731 RVA: 0x00052ED4 File Offset: 0x000510D4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbBienbanTuchoiCollection FetchAll()
		{
			KcbBienbanTuchoiCollection kcbBienbanTuchoiCollection = new KcbBienbanTuchoiCollection();
			Query query = new Query(KcbBienbanTuchoi.Schema);
			kcbBienbanTuchoiCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbBienbanTuchoiCollection;
		}

		// Token: 0x06001664 RID: 5732 RVA: 0x00052F08 File Offset: 0x00051108
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbBienbanTuchoiCollection FetchByID(object Id)
		{
			return new KcbBienbanTuchoiCollection().Where("id", Id).Load();
		}

		// Token: 0x06001665 RID: 5733 RVA: 0x00052F34 File Offset: 0x00051134
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbBienbanTuchoiCollection FetchByQuery(Query qry)
		{
			KcbBienbanTuchoiCollection kcbBienbanTuchoiCollection = new KcbBienbanTuchoiCollection();
			kcbBienbanTuchoiCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbBienbanTuchoiCollection;
		}

		// Token: 0x06001666 RID: 5734 RVA: 0x00052F5C File Offset: 0x0005115C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbBienbanTuchoi>.Delete(Id) == 1;
		}

		// Token: 0x06001667 RID: 5735 RVA: 0x00052F78 File Offset: 0x00051178
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbBienbanTuchoi>.Destroy(Id) == 1;
		}

		// Token: 0x06001668 RID: 5736 RVA: 0x00052F94 File Offset: 0x00051194
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLuotkham, long IdBenhnhan, string LydoTuchoi, DateTime? NgayTuchoi, string NguoiGiao, string NguoiNhan, int? IdNhanvien, string NguoiTao, string NguoiSua, string IpMaytao, string MacMaytao, string IpMaysua, string MacMaysua, DateTime? NgayTao, DateTime? NgaySua, bool? DaIn, string NguoiIn)
		{
			new KcbBienbanTuchoi
			{
				MaLuotkham = MaLuotkham,
				IdBenhnhan = IdBenhnhan,
				LydoTuchoi = LydoTuchoi,
				NgayTuchoi = NgayTuchoi,
				NguoiGiao = NguoiGiao,
				NguoiNhan = NguoiNhan,
				IdNhanvien = IdNhanvien,
				NguoiTao = NguoiTao,
				NguoiSua = NguoiSua,
				IpMaytao = IpMaytao,
				MacMaytao = MacMaytao,
				IpMaysua = IpMaysua,
				MacMaysua = MacMaysua,
				NgayTao = NgayTao,
				NgaySua = NgaySua,
				DaIn = DaIn,
				NguoiIn = NguoiIn
			}.Save(this.UserName);
		}

		// Token: 0x06001669 RID: 5737 RVA: 0x0005304C File Offset: 0x0005124C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, string MaLuotkham, long IdBenhnhan, string LydoTuchoi, DateTime? NgayTuchoi, string NguoiGiao, string NguoiNhan, int? IdNhanvien, string NguoiTao, string NguoiSua, string IpMaytao, string MacMaytao, string IpMaysua, string MacMaysua, DateTime? NgayTao, DateTime? NgaySua, bool? DaIn, string NguoiIn)
		{
			KcbBienbanTuchoi kcbBienbanTuchoi = new KcbBienbanTuchoi();
			kcbBienbanTuchoi.MarkOld();
			kcbBienbanTuchoi.IsLoaded = true;
			kcbBienbanTuchoi.Id = Id;
			kcbBienbanTuchoi.MaLuotkham = MaLuotkham;
			kcbBienbanTuchoi.IdBenhnhan = IdBenhnhan;
			kcbBienbanTuchoi.LydoTuchoi = LydoTuchoi;
			kcbBienbanTuchoi.NgayTuchoi = NgayTuchoi;
			kcbBienbanTuchoi.NguoiGiao = NguoiGiao;
			kcbBienbanTuchoi.NguoiNhan = NguoiNhan;
			kcbBienbanTuchoi.IdNhanvien = IdNhanvien;
			kcbBienbanTuchoi.NguoiTao = NguoiTao;
			kcbBienbanTuchoi.NguoiSua = NguoiSua;
			kcbBienbanTuchoi.IpMaytao = IpMaytao;
			kcbBienbanTuchoi.MacMaytao = MacMaytao;
			kcbBienbanTuchoi.IpMaysua = IpMaysua;
			kcbBienbanTuchoi.MacMaysua = MacMaysua;
			kcbBienbanTuchoi.NgayTao = NgayTao;
			kcbBienbanTuchoi.NgaySua = NgaySua;
			kcbBienbanTuchoi.DaIn = DaIn;
			kcbBienbanTuchoi.NguoiIn = NguoiIn;
			kcbBienbanTuchoi.Save(this.UserName);
		}

		// Token: 0x040004DE RID: 1246
		private KcbBienbanTuchoi thisSchemaLoad = new KcbBienbanTuchoi();

		// Token: 0x040004DF RID: 1247
		private string userName = string.Empty;
	}
}
