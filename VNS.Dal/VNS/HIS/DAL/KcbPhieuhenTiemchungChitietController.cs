using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000D0 RID: 208
	[DataObject]
	public class KcbPhieuhenTiemchungChitietController
	{
		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06001B76 RID: 7030 RVA: 0x00068D2C File Offset: 0x00066F2C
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

		// Token: 0x06001B77 RID: 7031 RVA: 0x00068D9C File Offset: 0x00066F9C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbPhieuhenTiemchungChitietCollection FetchAll()
		{
			KcbPhieuhenTiemchungChitietCollection kcbPhieuhenTiemchungChitietCollection = new KcbPhieuhenTiemchungChitietCollection();
			Query query = new Query(KcbPhieuhenTiemchungChitiet.Schema);
			kcbPhieuhenTiemchungChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbPhieuhenTiemchungChitietCollection;
		}

		// Token: 0x06001B78 RID: 7032 RVA: 0x00068DD0 File Offset: 0x00066FD0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuhenTiemchungChitietCollection FetchByID(object IdChitiet)
		{
			return new KcbPhieuhenTiemchungChitietCollection().Where("id_chitiet", IdChitiet).Load();
		}

		// Token: 0x06001B79 RID: 7033 RVA: 0x00068DFC File Offset: 0x00066FFC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuhenTiemchungChitietCollection FetchByQuery(Query qry)
		{
			KcbPhieuhenTiemchungChitietCollection kcbPhieuhenTiemchungChitietCollection = new KcbPhieuhenTiemchungChitietCollection();
			kcbPhieuhenTiemchungChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbPhieuhenTiemchungChitietCollection;
		}

		// Token: 0x06001B7A RID: 7034 RVA: 0x00068E24 File Offset: 0x00067024
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitiet)
		{
			return ActiveRecord<KcbPhieuhenTiemchungChitiet>.Delete(IdChitiet) == 1;
		}

		// Token: 0x06001B7B RID: 7035 RVA: 0x00068E40 File Offset: 0x00067040
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitiet)
		{
			return ActiveRecord<KcbPhieuhenTiemchungChitiet>.Destroy(IdChitiet) == 1;
		}

		// Token: 0x06001B7C RID: 7036 RVA: 0x00068E5C File Offset: 0x0006705C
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

		// Token: 0x06001B7D RID: 7037 RVA: 0x00068EBC File Offset: 0x000670BC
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

		// Token: 0x040005E5 RID: 1509
		private KcbPhieuhenTiemchungChitiet thisSchemaLoad = new KcbPhieuhenTiemchungChitiet();

		// Token: 0x040005E6 RID: 1510
		private string userName = string.Empty;
	}
}
