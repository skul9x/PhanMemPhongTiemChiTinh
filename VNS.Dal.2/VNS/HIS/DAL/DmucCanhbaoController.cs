using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200001D RID: 29
	[DataObject]
	public class DmucCanhbaoController
	{
		// Token: 0x1700011A RID: 282
		// (get) Token: 0x06000278 RID: 632 RVA: 0x00008CBC File Offset: 0x00006EBC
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

		// Token: 0x06000279 RID: 633 RVA: 0x00008D2C File Offset: 0x00006F2C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucCanhbaoCollection FetchAll()
		{
			DmucCanhbaoCollection dmucCanhbaoCollection = new DmucCanhbaoCollection();
			Query query = new Query(DmucCanhbao.Schema);
			dmucCanhbaoCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucCanhbaoCollection;
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00008D60 File Offset: 0x00006F60
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucCanhbaoCollection FetchByID(object MaBn)
		{
			return new DmucCanhbaoCollection().Where("MA_BN", MaBn).Load();
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00008D8C File Offset: 0x00006F8C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucCanhbaoCollection FetchByQuery(Query qry)
		{
			DmucCanhbaoCollection dmucCanhbaoCollection = new DmucCanhbaoCollection();
			dmucCanhbaoCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucCanhbaoCollection;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00008DB4 File Offset: 0x00006FB4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaBn)
		{
			return ActiveRecord<DmucCanhbao>.Delete(MaBn) == 1;
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00008DD0 File Offset: 0x00006FD0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaBn)
		{
			return ActiveRecord<DmucCanhbao>.Destroy(MaBn) == 1;
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00008DEC File Offset: 0x00006FEC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int MaBn, string CanhBao, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new DmucCanhbao
			{
				MaBn = MaBn,
				CanhBao = CanhBao,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00008E40 File Offset: 0x00007040
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int MaBn, string CanhBao, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			DmucCanhbao dmucCanhbao = new DmucCanhbao();
			dmucCanhbao.MarkOld();
			dmucCanhbao.IsLoaded = true;
			dmucCanhbao.MaBn = MaBn;
			dmucCanhbao.CanhBao = CanhBao;
			dmucCanhbao.NguoiTao = NguoiTao;
			dmucCanhbao.NgayTao = NgayTao;
			dmucCanhbao.NguoiSua = NguoiSua;
			dmucCanhbao.NgaySua = NgaySua;
			dmucCanhbao.Save(this.UserName);
		}

		// Token: 0x0400010E RID: 270
		private DmucCanhbao thisSchemaLoad = new DmucCanhbao();

		// Token: 0x0400010F RID: 271
		private string userName = string.Empty;
	}
}
