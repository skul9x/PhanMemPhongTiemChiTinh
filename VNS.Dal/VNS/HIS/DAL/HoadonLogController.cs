using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200007D RID: 125
	[DataObject]
	public class HoadonLogController
	{
		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06000C1A RID: 3098 RVA: 0x00028544 File Offset: 0x00026744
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

		// Token: 0x06000C1B RID: 3099 RVA: 0x000285B4 File Offset: 0x000267B4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public HoadonLogCollection FetchAll()
		{
			HoadonLogCollection hoadonLogCollection = new HoadonLogCollection();
			Query query = new Query(HoadonLog.Schema);
			hoadonLogCollection.LoadAndCloseReader(query.ExecuteReader());
			return hoadonLogCollection;
		}

		// Token: 0x06000C1C RID: 3100 RVA: 0x000285E8 File Offset: 0x000267E8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonLogCollection FetchByID(object IdHdonLog)
		{
			return new HoadonLogCollection().Where("id_hdon_log", IdHdonLog).Load();
		}

		// Token: 0x06000C1D RID: 3101 RVA: 0x00028614 File Offset: 0x00026814
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonLogCollection FetchByQuery(Query qry)
		{
			HoadonLogCollection hoadonLogCollection = new HoadonLogCollection();
			hoadonLogCollection.LoadAndCloseReader(qry.ExecuteReader());
			return hoadonLogCollection;
		}

		// Token: 0x06000C1E RID: 3102 RVA: 0x0002863C File Offset: 0x0002683C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdHdonLog)
		{
			return ActiveRecord<HoadonLog>.Delete(IdHdonLog) == 1;
		}

		// Token: 0x06000C1F RID: 3103 RVA: 0x00028658 File Offset: 0x00026858
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdHdonLog)
		{
			return ActiveRecord<HoadonLog>.Destroy(IdHdonLog) == 1;
		}

		// Token: 0x06000C20 RID: 3104 RVA: 0x00028674 File Offset: 0x00026874
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdCapphat, long IdThanhtoan, decimal TongTien, long IdBenhnhan, string MaLuotkham, string MauHoadon, string KiHieu, string MaQuyen, string Serie, string MaNhanvien, string MaLydo, DateTime NgayIn, short TrangThai)
		{
			new HoadonLog
			{
				IdCapphat = IdCapphat,
				IdThanhtoan = IdThanhtoan,
				TongTien = TongTien,
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				MauHoadon = MauHoadon,
				KiHieu = KiHieu,
				MaQuyen = MaQuyen,
				Serie = Serie,
				MaNhanvien = MaNhanvien,
				MaLydo = MaLydo,
				NgayIn = NgayIn,
				TrangThai = TrangThai
			}.Save(this.UserName);
		}

		// Token: 0x06000C21 RID: 3105 RVA: 0x00028708 File Offset: 0x00026908
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdHdonLog, int IdCapphat, long IdThanhtoan, decimal TongTien, long IdBenhnhan, string MaLuotkham, string MauHoadon, string KiHieu, string MaQuyen, string Serie, string MaNhanvien, string MaLydo, DateTime NgayIn, short TrangThai)
		{
			HoadonLog hoadonLog = new HoadonLog();
			hoadonLog.MarkOld();
			hoadonLog.IsLoaded = true;
			hoadonLog.IdHdonLog = IdHdonLog;
			hoadonLog.IdCapphat = IdCapphat;
			hoadonLog.IdThanhtoan = IdThanhtoan;
			hoadonLog.TongTien = TongTien;
			hoadonLog.IdBenhnhan = IdBenhnhan;
			hoadonLog.MaLuotkham = MaLuotkham;
			hoadonLog.MauHoadon = MauHoadon;
			hoadonLog.KiHieu = KiHieu;
			hoadonLog.MaQuyen = MaQuyen;
			hoadonLog.Serie = Serie;
			hoadonLog.MaNhanvien = MaNhanvien;
			hoadonLog.MaLydo = MaLydo;
			hoadonLog.NgayIn = NgayIn;
			hoadonLog.TrangThai = TrangThai;
			hoadonLog.Save(this.UserName);
		}

		// Token: 0x04000255 RID: 597
		private HoadonLog thisSchemaLoad = new HoadonLog();

		// Token: 0x04000256 RID: 598
		private string userName = string.Empty;
	}
}
