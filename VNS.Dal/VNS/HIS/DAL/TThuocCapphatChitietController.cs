using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001F6 RID: 502
	[DataObject]
	public class TThuocCapphatChitietController
	{
		// Token: 0x17001365 RID: 4965
		// (get) Token: 0x06003B79 RID: 15225 RVA: 0x000E6690 File Offset: 0x000E4890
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

		// Token: 0x06003B7A RID: 15226 RVA: 0x000E6700 File Offset: 0x000E4900
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TThuocCapphatChitietCollection FetchAll()
		{
			TThuocCapphatChitietCollection tthuocCapphatChitietCollection = new TThuocCapphatChitietCollection();
			Query query = new Query(TThuocCapphatChitiet.Schema);
			tthuocCapphatChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return tthuocCapphatChitietCollection;
		}

		// Token: 0x06003B7B RID: 15227 RVA: 0x000E6734 File Offset: 0x000E4934
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThuocCapphatChitietCollection FetchByID(object IdCtiet)
		{
			return new TThuocCapphatChitietCollection().Where("id_ctiet", IdCtiet).Load();
		}

		// Token: 0x06003B7C RID: 15228 RVA: 0x000E6760 File Offset: 0x000E4960
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TThuocCapphatChitietCollection FetchByQuery(Query qry)
		{
			TThuocCapphatChitietCollection tthuocCapphatChitietCollection = new TThuocCapphatChitietCollection();
			tthuocCapphatChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tthuocCapphatChitietCollection;
		}

		// Token: 0x06003B7D RID: 15229 RVA: 0x000E6788 File Offset: 0x000E4988
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdCtiet)
		{
			return ActiveRecord<TThuocCapphatChitiet>.Delete(IdCtiet) == 1;
		}

		// Token: 0x06003B7E RID: 15230 RVA: 0x000E67A4 File Offset: 0x000E49A4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdCtiet)
		{
			return ActiveRecord<TThuocCapphatChitiet>.Destroy(IdCtiet) == 1;
		}

		// Token: 0x06003B7F RID: 15231 RVA: 0x000E67C0 File Offset: 0x000E49C0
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

		// Token: 0x06003B80 RID: 15232 RVA: 0x000E67FC File Offset: 0x000E49FC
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

		// Token: 0x04000A8D RID: 2701
		private TThuocCapphatChitiet thisSchemaLoad = new TThuocCapphatChitiet();

		// Token: 0x04000A8E RID: 2702
		private string userName = string.Empty;
	}
}
