using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000074 RID: 116
	[DataObject]
	public class DmucNhomcanlamsangChitietController
	{
		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000B6A RID: 2922 RVA: 0x00025DF4 File Offset: 0x00023FF4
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

		// Token: 0x06000B6B RID: 2923 RVA: 0x00025E64 File Offset: 0x00024064
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucNhomcanlamsangChitietCollection FetchAll()
		{
			DmucNhomcanlamsangChitietCollection dmucNhomcanlamsangChitietCollection = new DmucNhomcanlamsangChitietCollection();
			Query query = new Query(DmucNhomcanlamsangChitiet.Schema);
			dmucNhomcanlamsangChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucNhomcanlamsangChitietCollection;
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x00025E98 File Offset: 0x00024098
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNhomcanlamsangChitietCollection FetchByID(object IdChitiet)
		{
			return new DmucNhomcanlamsangChitietCollection().Where("id_chitiet", IdChitiet).Load();
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x00025EC4 File Offset: 0x000240C4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucNhomcanlamsangChitietCollection FetchByQuery(Query qry)
		{
			DmucNhomcanlamsangChitietCollection dmucNhomcanlamsangChitietCollection = new DmucNhomcanlamsangChitietCollection();
			dmucNhomcanlamsangChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucNhomcanlamsangChitietCollection;
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x00025EEC File Offset: 0x000240EC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitiet)
		{
			return ActiveRecord<DmucNhomcanlamsangChitiet>.Delete(IdChitiet) == 1;
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x00025F08 File Offset: 0x00024108
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitiet)
		{
			return ActiveRecord<DmucNhomcanlamsangChitiet>.Destroy(IdChitiet) == 1;
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x00025F24 File Offset: 0x00024124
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

		// Token: 0x06000B71 RID: 2929 RVA: 0x00025F78 File Offset: 0x00024178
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

		// Token: 0x04000268 RID: 616
		private DmucNhomcanlamsangChitiet thisSchemaLoad = new DmucNhomcanlamsangChitiet();

		// Token: 0x04000269 RID: 617
		private string userName = string.Empty;
	}
}
