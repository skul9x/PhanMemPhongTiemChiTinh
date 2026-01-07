using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200005C RID: 92
	[DataObject]
	public class DmucNhomcanlamsangChitietController
	{
		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060008E8 RID: 2280 RVA: 0x0001E268 File Offset: 0x0001C468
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

		// Token: 0x060008E9 RID: 2281 RVA: 0x0001E2D8 File Offset: 0x0001C4D8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucNhomcanlamsangChitietCollection FetchAll()
		{
			DmucNhomcanlamsangChitietCollection dmucNhomcanlamsangChitietCollection = new DmucNhomcanlamsangChitietCollection();
			Query query = new Query(DmucNhomcanlamsangChitiet.Schema);
			dmucNhomcanlamsangChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucNhomcanlamsangChitietCollection;
		}

		// Token: 0x060008EA RID: 2282 RVA: 0x0001E30C File Offset: 0x0001C50C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNhomcanlamsangChitietCollection FetchByID(object IdChitiet)
		{
			return new DmucNhomcanlamsangChitietCollection().Where("id_chitiet", IdChitiet).Load();
		}

		// Token: 0x060008EB RID: 2283 RVA: 0x0001E338 File Offset: 0x0001C538
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNhomcanlamsangChitietCollection FetchByQuery(Query qry)
		{
			DmucNhomcanlamsangChitietCollection dmucNhomcanlamsangChitietCollection = new DmucNhomcanlamsangChitietCollection();
			dmucNhomcanlamsangChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucNhomcanlamsangChitietCollection;
		}

		// Token: 0x060008EC RID: 2284 RVA: 0x0001E360 File Offset: 0x0001C560
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitiet)
		{
			return ActiveRecord<DmucNhomcanlamsangChitiet>.Delete(IdChitiet) == 1;
		}

		// Token: 0x060008ED RID: 2285 RVA: 0x0001E37C File Offset: 0x0001C57C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitiet)
		{
			return ActiveRecord<DmucNhomcanlamsangChitiet>.Destroy(IdChitiet) == 1;
		}

		// Token: 0x060008EE RID: 2286 RVA: 0x0001E398 File Offset: 0x0001C598
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(short IdNhom, int IdDichvu, int IdChitietdichvu, int SoLuong, string NguoiTao, DateTime NgayTao)
		{
			new DmucNhomcanlamsangChitiet
			{
				IdNhom = IdNhom,
				IdDichvu = IdDichvu,
				IdChitietdichvu = IdChitietdichvu,
				SoLuong = SoLuong,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao
			}.Save(this.UserName);
		}

		// Token: 0x060008EF RID: 2287 RVA: 0x0001E3EC File Offset: 0x0001C5EC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdChitiet, short IdNhom, int IdDichvu, int IdChitietdichvu, int SoLuong, string NguoiTao, DateTime NgayTao)
		{
			DmucNhomcanlamsangChitiet dmucNhomcanlamsangChitiet = new DmucNhomcanlamsangChitiet();
			dmucNhomcanlamsangChitiet.MarkOld();
			dmucNhomcanlamsangChitiet.IsLoaded = true;
			dmucNhomcanlamsangChitiet.IdChitiet = IdChitiet;
			dmucNhomcanlamsangChitiet.IdNhom = IdNhom;
			dmucNhomcanlamsangChitiet.IdDichvu = IdDichvu;
			dmucNhomcanlamsangChitiet.IdChitietdichvu = IdChitietdichvu;
			dmucNhomcanlamsangChitiet.SoLuong = SoLuong;
			dmucNhomcanlamsangChitiet.NguoiTao = NguoiTao;
			dmucNhomcanlamsangChitiet.NgayTao = NgayTao;
			dmucNhomcanlamsangChitiet.Save(this.UserName);
		}

		// Token: 0x040001DE RID: 478
		private DmucNhomcanlamsangChitiet thisSchemaLoad = new DmucNhomcanlamsangChitiet();

		// Token: 0x040001DF RID: 479
		private string userName = string.Empty;
	}
}
