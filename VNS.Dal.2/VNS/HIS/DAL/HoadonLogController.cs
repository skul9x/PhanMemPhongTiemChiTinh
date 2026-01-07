using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000095 RID: 149
	[DataObject]
	public class HoadonLogController
	{
		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000EBA RID: 3770 RVA: 0x00030AA0 File Offset: 0x0002ECA0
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

		// Token: 0x06000EBB RID: 3771 RVA: 0x00030B10 File Offset: 0x0002ED10
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public HoadonLogCollection FetchAll()
		{
			HoadonLogCollection hoadonLogCollection = new HoadonLogCollection();
			Query query = new Query(HoadonLog.Schema);
			hoadonLogCollection.LoadAndCloseReader(query.ExecuteReader());
			return hoadonLogCollection;
		}

		// Token: 0x06000EBC RID: 3772 RVA: 0x00030B44 File Offset: 0x0002ED44
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonLogCollection FetchByID(object IdHdonLog)
		{
			return new HoadonLogCollection().Where("id_hdon_log", IdHdonLog).Load();
		}

		// Token: 0x06000EBD RID: 3773 RVA: 0x00030B70 File Offset: 0x0002ED70
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonLogCollection FetchByQuery(Query qry)
		{
			HoadonLogCollection hoadonLogCollection = new HoadonLogCollection();
			hoadonLogCollection.LoadAndCloseReader(qry.ExecuteReader());
			return hoadonLogCollection;
		}

		// Token: 0x06000EBE RID: 3774 RVA: 0x00030B98 File Offset: 0x0002ED98
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdHdonLog)
		{
			return ActiveRecord<HoadonLog>.Delete(IdHdonLog) == 1;
		}

		// Token: 0x06000EBF RID: 3775 RVA: 0x00030BB4 File Offset: 0x0002EDB4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdHdonLog)
		{
			return ActiveRecord<HoadonLog>.Destroy(IdHdonLog) == 1;
		}

		// Token: 0x06000EC0 RID: 3776 RVA: 0x00030BD0 File Offset: 0x0002EDD0
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdCapphat, long IdThanhtoan, decimal TongTien, long IdBenhnhan, string MaLuotkham, string MauHoadon, string KiHieu, string MaQuyen, string Serie, string MaNhanvien, string MaLydo, DateTime NgayIn, short TrangThai, int? LanIn, byte? InGop, byte? DaGui, string QrDatacode)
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
				TrangThai = TrangThai,
				LanIn = LanIn,
				InGop = InGop,
				DaGui = DaGui,
				QrDatacode = QrDatacode
			}.Save(this.UserName);
		}

		// Token: 0x06000EC1 RID: 3777 RVA: 0x00030C88 File Offset: 0x0002EE88
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdHdonLog, int IdCapphat, long IdThanhtoan, decimal TongTien, long IdBenhnhan, string MaLuotkham, string MauHoadon, string KiHieu, string MaQuyen, string Serie, string MaNhanvien, string MaLydo, DateTime NgayIn, short TrangThai, int? LanIn, byte? InGop, byte? DaGui, string QrDatacode)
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
			hoadonLog.LanIn = LanIn;
			hoadonLog.InGop = InGop;
			hoadonLog.DaGui = DaGui;
			hoadonLog.QrDatacode = QrDatacode;
			hoadonLog.Save(this.UserName);
		}

		// Token: 0x040002E9 RID: 745
		private HoadonLog thisSchemaLoad = new HoadonLog();

		// Token: 0x040002EA RID: 746
		private string userName = string.Empty;
	}
}
