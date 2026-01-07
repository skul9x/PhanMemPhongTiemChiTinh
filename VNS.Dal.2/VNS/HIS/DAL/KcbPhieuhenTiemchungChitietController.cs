using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000104 RID: 260
	[DataObject]
	public class KcbPhieuhenTiemchungChitietController
	{
		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06002371 RID: 9073 RVA: 0x00087C08 File Offset: 0x00085E08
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

		// Token: 0x06002372 RID: 9074 RVA: 0x00087C78 File Offset: 0x00085E78
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbPhieuhenTiemchungChitietCollection FetchAll()
		{
			KcbPhieuhenTiemchungChitietCollection kcbPhieuhenTiemchungChitietCollection = new KcbPhieuhenTiemchungChitietCollection();
			Query query = new Query(KcbPhieuhenTiemchungChitiet.Schema);
			kcbPhieuhenTiemchungChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbPhieuhenTiemchungChitietCollection;
		}

		// Token: 0x06002373 RID: 9075 RVA: 0x00087CAC File Offset: 0x00085EAC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuhenTiemchungChitietCollection FetchByID(object IdChitiet)
		{
			return new KcbPhieuhenTiemchungChitietCollection().Where("id_chitiet", IdChitiet).Load();
		}

		// Token: 0x06002374 RID: 9076 RVA: 0x00087CD8 File Offset: 0x00085ED8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuhenTiemchungChitietCollection FetchByQuery(Query qry)
		{
			KcbPhieuhenTiemchungChitietCollection kcbPhieuhenTiemchungChitietCollection = new KcbPhieuhenTiemchungChitietCollection();
			kcbPhieuhenTiemchungChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbPhieuhenTiemchungChitietCollection;
		}

		// Token: 0x06002375 RID: 9077 RVA: 0x00087D00 File Offset: 0x00085F00
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitiet)
		{
			return ActiveRecord<KcbPhieuhenTiemchungChitiet>.Delete(IdChitiet) == 1;
		}

		// Token: 0x06002376 RID: 9078 RVA: 0x00087D1C File Offset: 0x00085F1C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitiet)
		{
			return ActiveRecord<KcbPhieuhenTiemchungChitiet>.Destroy(IdChitiet) == 1;
		}

		// Token: 0x06002377 RID: 9079 RVA: 0x00087D38 File Offset: 0x00085F38
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long Id, byte MuiThu, DateTime NgayHen, short? NguoiTiem, DateTime? NgayTiem, byte TrangThai, string GhiChu)
		{
			new KcbPhieuhenTiemchungChitiet
			{
				Id = Id,
				MuiThu = MuiThu,
				NgayHen = NgayHen,
				NguoiTiem = NguoiTiem,
				NgayTiem = NgayTiem,
				TrangThai = TrangThai,
				GhiChu = GhiChu
			}.Save(this.UserName);
		}

		// Token: 0x06002378 RID: 9080 RVA: 0x00087D98 File Offset: 0x00085F98
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdChitiet, long Id, byte MuiThu, DateTime NgayHen, short? NguoiTiem, DateTime? NgayTiem, byte TrangThai, string GhiChu)
		{
			KcbPhieuhenTiemchungChitiet kcbPhieuhenTiemchungChitiet = new KcbPhieuhenTiemchungChitiet();
			kcbPhieuhenTiemchungChitiet.MarkOld();
			kcbPhieuhenTiemchungChitiet.IsLoaded = true;
			kcbPhieuhenTiemchungChitiet.IdChitiet = IdChitiet;
			kcbPhieuhenTiemchungChitiet.Id = Id;
			kcbPhieuhenTiemchungChitiet.MuiThu = MuiThu;
			kcbPhieuhenTiemchungChitiet.NgayHen = NgayHen;
			kcbPhieuhenTiemchungChitiet.NguoiTiem = NguoiTiem;
			kcbPhieuhenTiemchungChitiet.NgayTiem = NgayTiem;
			kcbPhieuhenTiemchungChitiet.TrangThai = TrangThai;
			kcbPhieuhenTiemchungChitiet.GhiChu = GhiChu;
			kcbPhieuhenTiemchungChitiet.Save(this.UserName);
		}

		// Token: 0x040007BB RID: 1979
		private KcbPhieuhenTiemchungChitiet thisSchemaLoad = new KcbPhieuhenTiemchungChitiet();

		// Token: 0x040007BC RID: 1980
		private string userName = string.Empty;
	}
}
