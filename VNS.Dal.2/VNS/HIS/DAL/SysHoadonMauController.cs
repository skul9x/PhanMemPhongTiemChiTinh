using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001F2 RID: 498
	[DataObject]
	public class SysHoadonMauController
	{
		// Token: 0x170016CD RID: 5837
		// (get) Token: 0x060040C3 RID: 16579 RVA: 0x0010CC7C File Offset: 0x0010AE7C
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

		// Token: 0x060040C4 RID: 16580 RVA: 0x0010CCEC File Offset: 0x0010AEEC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysHoadonMauCollection FetchAll()
		{
			SysHoadonMauCollection sysHoadonMauCollection = new SysHoadonMauCollection();
			Query query = new Query(SysHoadonMau.Schema);
			sysHoadonMauCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysHoadonMauCollection;
		}

		// Token: 0x060040C5 RID: 16581 RVA: 0x0010CD20 File Offset: 0x0010AF20
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysHoadonMauCollection FetchByID(object Id)
		{
			return new SysHoadonMauCollection().Where("id", Id).Load();
		}

		// Token: 0x060040C6 RID: 16582 RVA: 0x0010CD4C File Offset: 0x0010AF4C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysHoadonMauCollection FetchByQuery(Query qry)
		{
			SysHoadonMauCollection sysHoadonMauCollection = new SysHoadonMauCollection();
			sysHoadonMauCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysHoadonMauCollection;
		}

		// Token: 0x060040C7 RID: 16583 RVA: 0x0010CD74 File Offset: 0x0010AF74
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<SysHoadonMau>.Delete(Id) == 1;
		}

		// Token: 0x060040C8 RID: 16584 RVA: 0x0010CD90 File Offset: 0x0010AF90
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<SysHoadonMau>.Destroy(Id) == 1;
		}

		// Token: 0x060040C9 RID: 16585 RVA: 0x0010CDAC File Offset: 0x0010AFAC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MauHoadon, string KiHieu, string MaQuyen, string SerieHientai, string MaCoso, bool? KhoaLai, long? IdHoadonMau)
		{
			new SysHoadonMau
			{
				MauHoadon = MauHoadon,
				KiHieu = KiHieu,
				MaQuyen = MaQuyen,
				SerieHientai = SerieHientai,
				MaCoso = MaCoso,
				KhoaLai = KhoaLai,
				IdHoadonMau = IdHoadonMau
			}.Save(this.UserName);
		}

		// Token: 0x060040CA RID: 16586 RVA: 0x0010CE0C File Offset: 0x0010B00C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, string MauHoadon, string KiHieu, string MaQuyen, string SerieHientai, string MaCoso, bool? KhoaLai, long? IdHoadonMau)
		{
			SysHoadonMau sysHoadonMau = new SysHoadonMau();
			sysHoadonMau.MarkOld();
			sysHoadonMau.IsLoaded = true;
			sysHoadonMau.Id = Id;
			sysHoadonMau.MauHoadon = MauHoadon;
			sysHoadonMau.KiHieu = KiHieu;
			sysHoadonMau.MaQuyen = MaQuyen;
			sysHoadonMau.SerieHientai = SerieHientai;
			sysHoadonMau.MaCoso = MaCoso;
			sysHoadonMau.KhoaLai = KhoaLai;
			sysHoadonMau.IdHoadonMau = IdHoadonMau;
			sysHoadonMau.Save(this.UserName);
		}

		// Token: 0x04000C5C RID: 3164
		private SysHoadonMau thisSchemaLoad = new SysHoadonMau();

		// Token: 0x04000C5D RID: 3165
		private string userName = string.Empty;
	}
}
