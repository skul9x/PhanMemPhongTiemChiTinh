using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000D1 RID: 209
	[DataObject]
	public class KcbPhieuhenTiemchungController
	{
		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06001B7F RID: 7039 RVA: 0x00068F50 File Offset: 0x00067150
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

		// Token: 0x06001B80 RID: 7040 RVA: 0x00068FC0 File Offset: 0x000671C0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbPhieuhenTiemchungCollection FetchAll()
		{
			KcbPhieuhenTiemchungCollection kcbPhieuhenTiemchungCollection = new KcbPhieuhenTiemchungCollection();
			Query query = new Query(KcbPhieuhenTiemchung.Schema);
			kcbPhieuhenTiemchungCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbPhieuhenTiemchungCollection;
		}

		// Token: 0x06001B81 RID: 7041 RVA: 0x00068FF4 File Offset: 0x000671F4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuhenTiemchungCollection FetchByID(object Id)
		{
			return new KcbPhieuhenTiemchungCollection().Where("id", Id).Load();
		}

		// Token: 0x06001B82 RID: 7042 RVA: 0x00069020 File Offset: 0x00067220
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuhenTiemchungCollection FetchByQuery(Query qry)
		{
			KcbPhieuhenTiemchungCollection kcbPhieuhenTiemchungCollection = new KcbPhieuhenTiemchungCollection();
			kcbPhieuhenTiemchungCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbPhieuhenTiemchungCollection;
		}

		// Token: 0x06001B83 RID: 7043 RVA: 0x00069048 File Offset: 0x00067248
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbPhieuhenTiemchung>.Delete(Id) == 1;
		}

		// Token: 0x06001B84 RID: 7044 RVA: 0x00069064 File Offset: 0x00067264
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbPhieuhenTiemchung>.Destroy(Id) == 1;
		}

		// Token: 0x06001B85 RID: 7045 RVA: 0x00069080 File Offset: 0x00067280
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdBenhnhan, string MaLuotkham, string MaLoaidvuTiemchung, DateTime NgayTao, string NguoiTao)
		{
			new KcbPhieuhenTiemchung
			{
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				MaLoaidvuTiemchung = MaLoaidvuTiemchung,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao
			}.Save(this.UserName);
		}

		// Token: 0x06001B86 RID: 7046 RVA: 0x000690CC File Offset: 0x000672CC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, long IdBenhnhan, string MaLuotkham, string MaLoaidvuTiemchung, DateTime NgayTao, string NguoiTao)
		{
			KcbPhieuhenTiemchung kcbPhieuhenTiemchung = new KcbPhieuhenTiemchung();
			kcbPhieuhenTiemchung.MarkOld();
			kcbPhieuhenTiemchung.IsLoaded = true;
			kcbPhieuhenTiemchung.Id = Id;
			kcbPhieuhenTiemchung.IdBenhnhan = IdBenhnhan;
			kcbPhieuhenTiemchung.MaLuotkham = MaLuotkham;
			kcbPhieuhenTiemchung.MaLoaidvuTiemchung = MaLoaidvuTiemchung;
			kcbPhieuhenTiemchung.NgayTao = NgayTao;
			kcbPhieuhenTiemchung.NguoiTao = NguoiTao;
			kcbPhieuhenTiemchung.Save(this.UserName);
		}

		// Token: 0x040005E7 RID: 1511
		private KcbPhieuhenTiemchung thisSchemaLoad = new KcbPhieuhenTiemchung();

		// Token: 0x040005E8 RID: 1512
		private string userName = string.Empty;
	}
}
