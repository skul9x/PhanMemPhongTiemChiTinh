using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000019 RID: 25
	[DataObject]
	public class DmucCanhbaoController
	{
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x00007218 File Offset: 0x00005418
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

		// Token: 0x060001E6 RID: 486 RVA: 0x00007288 File Offset: 0x00005488
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucCanhbaoCollection FetchAll()
		{
			DmucCanhbaoCollection dmucCanhbaoCollection = new DmucCanhbaoCollection();
			Query query = new Query(DmucCanhbao.Schema);
			dmucCanhbaoCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucCanhbaoCollection;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x000072BC File Offset: 0x000054BC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucCanhbaoCollection FetchByID(object MaBn)
		{
			return new DmucCanhbaoCollection().Where("MA_BN", MaBn).Load();
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x000072E8 File Offset: 0x000054E8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucCanhbaoCollection FetchByQuery(Query qry)
		{
			DmucCanhbaoCollection dmucCanhbaoCollection = new DmucCanhbaoCollection();
			dmucCanhbaoCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucCanhbaoCollection;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00007310 File Offset: 0x00005510
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaBn)
		{
			return ActiveRecord<DmucCanhbao>.Delete(MaBn) == 1;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000732C File Offset: 0x0000552C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaBn)
		{
			return ActiveRecord<DmucCanhbao>.Destroy(MaBn) == 1;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00007348 File Offset: 0x00005548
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

		// Token: 0x060001EC RID: 492 RVA: 0x0000739C File Offset: 0x0000559C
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

		// Token: 0x040000CA RID: 202
		private DmucCanhbao thisSchemaLoad = new DmucCanhbao();

		// Token: 0x040000CB RID: 203
		private string userName = string.Empty;
	}
}
