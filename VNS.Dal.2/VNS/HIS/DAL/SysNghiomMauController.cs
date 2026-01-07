using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000206 RID: 518
	[DataObject]
	public class SysNghiomMauController
	{
		// Token: 0x17001745 RID: 5957
		// (get) Token: 0x060042A3 RID: 17059 RVA: 0x00112880 File Offset: 0x00110A80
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

		// Token: 0x060042A4 RID: 17060 RVA: 0x001128F0 File Offset: 0x00110AF0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysNghiomMauCollection FetchAll()
		{
			SysNghiomMauCollection sysNghiomMauCollection = new SysNghiomMauCollection();
			Query query = new Query(SysNghiomMau.Schema);
			sysNghiomMauCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysNghiomMauCollection;
		}

		// Token: 0x060042A5 RID: 17061 RVA: 0x00112924 File Offset: 0x00110B24
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysNghiomMauCollection FetchByID(object Id)
		{
			return new SysNghiomMauCollection().Where("id", Id).Load();
		}

		// Token: 0x060042A6 RID: 17062 RVA: 0x00112950 File Offset: 0x00110B50
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysNghiomMauCollection FetchByQuery(Query qry)
		{
			SysNghiomMauCollection sysNghiomMauCollection = new SysNghiomMauCollection();
			sysNghiomMauCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysNghiomMauCollection;
		}

		// Token: 0x060042A7 RID: 17063 RVA: 0x00112978 File Offset: 0x00110B78
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<SysNghiomMau>.Delete(Id) == 1;
		}

		// Token: 0x060042A8 RID: 17064 RVA: 0x00112994 File Offset: 0x00110B94
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<SysNghiomMau>.Destroy(Id) == 1;
		}

		// Token: 0x060042A9 RID: 17065 RVA: 0x001129B0 File Offset: 0x00110BB0
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MauNghiom, string KiHieu, string MaQuyen, string SerieHientai, string MaCoso, bool? KhoaLai, long? IdMau)
		{
			new SysNghiomMau
			{
				MauNghiom = MauNghiom,
				KiHieu = KiHieu,
				MaQuyen = MaQuyen,
				SerieHientai = SerieHientai,
				MaCoso = MaCoso,
				KhoaLai = KhoaLai,
				IdMau = IdMau
			}.Save(this.UserName);
		}

		// Token: 0x060042AA RID: 17066 RVA: 0x00112A10 File Offset: 0x00110C10
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, string MauNghiom, string KiHieu, string MaQuyen, string SerieHientai, string MaCoso, bool? KhoaLai, long? IdMau)
		{
			SysNghiomMau sysNghiomMau = new SysNghiomMau();
			sysNghiomMau.MarkOld();
			sysNghiomMau.IsLoaded = true;
			sysNghiomMau.Id = Id;
			sysNghiomMau.MauNghiom = MauNghiom;
			sysNghiomMau.KiHieu = KiHieu;
			sysNghiomMau.MaQuyen = MaQuyen;
			sysNghiomMau.SerieHientai = SerieHientai;
			sysNghiomMau.MaCoso = MaCoso;
			sysNghiomMau.KhoaLai = KhoaLai;
			sysNghiomMau.IdMau = IdMau;
			sysNghiomMau.Save(this.UserName);
		}

		// Token: 0x04000C9D RID: 3229
		private SysNghiomMau thisSchemaLoad = new SysNghiomMau();

		// Token: 0x04000C9E RID: 3230
		private string userName = string.Empty;
	}
}
