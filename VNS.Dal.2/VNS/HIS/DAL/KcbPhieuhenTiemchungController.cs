using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000105 RID: 261
	[DataObject]
	public class KcbPhieuhenTiemchungController
	{
		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x0600237A RID: 9082 RVA: 0x00087E2C File Offset: 0x0008602C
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

		// Token: 0x0600237B RID: 9083 RVA: 0x00087E9C File Offset: 0x0008609C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbPhieuhenTiemchungCollection FetchAll()
		{
			KcbPhieuhenTiemchungCollection kcbPhieuhenTiemchungCollection = new KcbPhieuhenTiemchungCollection();
			Query query = new Query(KcbPhieuhenTiemchung.Schema);
			kcbPhieuhenTiemchungCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbPhieuhenTiemchungCollection;
		}

		// Token: 0x0600237C RID: 9084 RVA: 0x00087ED0 File Offset: 0x000860D0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuhenTiemchungCollection FetchByID(object Id)
		{
			return new KcbPhieuhenTiemchungCollection().Where("id", Id).Load();
		}

		// Token: 0x0600237D RID: 9085 RVA: 0x00087EFC File Offset: 0x000860FC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuhenTiemchungCollection FetchByQuery(Query qry)
		{
			KcbPhieuhenTiemchungCollection kcbPhieuhenTiemchungCollection = new KcbPhieuhenTiemchungCollection();
			kcbPhieuhenTiemchungCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbPhieuhenTiemchungCollection;
		}

		// Token: 0x0600237E RID: 9086 RVA: 0x00087F24 File Offset: 0x00086124
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbPhieuhenTiemchung>.Delete(Id) == 1;
		}

		// Token: 0x0600237F RID: 9087 RVA: 0x00087F40 File Offset: 0x00086140
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbPhieuhenTiemchung>.Destroy(Id) == 1;
		}

		// Token: 0x06002380 RID: 9088 RVA: 0x00087F5C File Offset: 0x0008615C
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

		// Token: 0x06002381 RID: 9089 RVA: 0x00087FA8 File Offset: 0x000861A8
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

		// Token: 0x040007BD RID: 1981
		private KcbPhieuhenTiemchung thisSchemaLoad = new KcbPhieuhenTiemchung();

		// Token: 0x040007BE RID: 1982
		private string userName = string.Empty;
	}
}
