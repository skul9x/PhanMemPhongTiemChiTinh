using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200028E RID: 654
	[DataObject]
	public class TThuocCapphatChitietController
	{
		// Token: 0x17001B69 RID: 7017
		// (get) Token: 0x060050D9 RID: 20697 RVA: 0x001418EC File Offset: 0x0013FAEC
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

		// Token: 0x060050DA RID: 20698 RVA: 0x0014195C File Offset: 0x0013FB5C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TThuocCapphatChitietCollection FetchAll()
		{
			TThuocCapphatChitietCollection tthuocCapphatChitietCollection = new TThuocCapphatChitietCollection();
			Query query = new Query(TThuocCapphatChitiet.Schema);
			tthuocCapphatChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return tthuocCapphatChitietCollection;
		}

		// Token: 0x060050DB RID: 20699 RVA: 0x00141990 File Offset: 0x0013FB90
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThuocCapphatChitietCollection FetchByID(object IdCtiet)
		{
			return new TThuocCapphatChitietCollection().Where("id_ctiet", IdCtiet).Load();
		}

		// Token: 0x060050DC RID: 20700 RVA: 0x001419BC File Offset: 0x0013FBBC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThuocCapphatChitietCollection FetchByQuery(Query qry)
		{
			TThuocCapphatChitietCollection tthuocCapphatChitietCollection = new TThuocCapphatChitietCollection();
			tthuocCapphatChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tthuocCapphatChitietCollection;
		}

		// Token: 0x060050DD RID: 20701 RVA: 0x001419E4 File Offset: 0x0013FBE4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdCtiet)
		{
			return ActiveRecord<TThuocCapphatChitiet>.Delete(IdCtiet) == 1;
		}

		// Token: 0x060050DE RID: 20702 RVA: 0x00141A00 File Offset: 0x0013FC00
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdCtiet)
		{
			return ActiveRecord<TThuocCapphatChitiet>.Destroy(IdCtiet) == 1;
		}

		// Token: 0x060050DF RID: 20703 RVA: 0x00141A1C File Offset: 0x0013FC1C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdCapphat, int IdThuoc, int SoLuong)
		{
			new TThuocCapphatChitiet
			{
				IdCapphat = IdCapphat,
				IdThuoc = IdThuoc,
				SoLuong = SoLuong
			}.Save(this.UserName);
		}

		// Token: 0x060050E0 RID: 20704 RVA: 0x00141A58 File Offset: 0x0013FC58
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdCtiet, long IdCapphat, int IdThuoc, int SoLuong)
		{
			TThuocCapphatChitiet tthuocCapphatChitiet = new TThuocCapphatChitiet();
			tthuocCapphatChitiet.MarkOld();
			tthuocCapphatChitiet.IsLoaded = true;
			tthuocCapphatChitiet.IdCtiet = IdCtiet;
			tthuocCapphatChitiet.IdCapphat = IdCapphat;
			tthuocCapphatChitiet.IdThuoc = IdThuoc;
			tthuocCapphatChitiet.SoLuong = SoLuong;
			tthuocCapphatChitiet.Save(this.UserName);
		}

		// Token: 0x04000ED1 RID: 3793
		private TThuocCapphatChitiet thisSchemaLoad = new TThuocCapphatChitiet();

		// Token: 0x04000ED2 RID: 3794
		private string userName = string.Empty;
	}
}
