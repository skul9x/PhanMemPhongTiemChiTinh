using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000F1 RID: 241
	[DataObject]
	public class NoitruDmucBuongController
	{
		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x06001F91 RID: 8081 RVA: 0x00077E68 File Offset: 0x00076068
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

		// Token: 0x06001F92 RID: 8082 RVA: 0x00077ED8 File Offset: 0x000760D8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruDmucBuongCollection FetchAll()
		{
			NoitruDmucBuongCollection noitruDmucBuongCollection = new NoitruDmucBuongCollection();
			Query query = new Query(NoitruDmucBuong.Schema);
			noitruDmucBuongCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruDmucBuongCollection;
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x00077F0C File Offset: 0x0007610C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruDmucBuongCollection FetchByID(object IdBuong)
		{
			return new NoitruDmucBuongCollection().Where("id_buong", IdBuong).Load();
		}

		// Token: 0x06001F94 RID: 8084 RVA: 0x00077F38 File Offset: 0x00076138
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruDmucBuongCollection FetchByQuery(Query qry)
		{
			NoitruDmucBuongCollection noitruDmucBuongCollection = new NoitruDmucBuongCollection();
			noitruDmucBuongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruDmucBuongCollection;
		}

		// Token: 0x06001F95 RID: 8085 RVA: 0x00077F60 File Offset: 0x00076160
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdBuong)
		{
			return ActiveRecord<NoitruDmucBuong>.Delete(IdBuong) == 1;
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x00077F7C File Offset: 0x0007617C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdBuong)
		{
			return ActiveRecord<NoitruDmucBuong>.Destroy(IdBuong) == 1;
		}

		// Token: 0x06001F97 RID: 8087 RVA: 0x00077F98 File Offset: 0x00076198
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaBuong, string TenBuong, short IdKhoanoitru, int DonGia, string MotaThem, byte? TrangThai, short? SttHthi)
		{
			new NoitruDmucBuong
			{
				MaBuong = MaBuong,
				TenBuong = TenBuong,
				IdKhoanoitru = IdKhoanoitru,
				DonGia = DonGia,
				MotaThem = MotaThem,
				TrangThai = TrangThai,
				SttHthi = SttHthi
			}.Save(this.UserName);
		}

		// Token: 0x06001F98 RID: 8088 RVA: 0x00077FF8 File Offset: 0x000761F8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdBuong, string MaBuong, string TenBuong, short IdKhoanoitru, int DonGia, string MotaThem, byte? TrangThai, short? SttHthi)
		{
			NoitruDmucBuong noitruDmucBuong = new NoitruDmucBuong();
			noitruDmucBuong.MarkOld();
			noitruDmucBuong.IsLoaded = true;
			noitruDmucBuong.IdBuong = IdBuong;
			noitruDmucBuong.MaBuong = MaBuong;
			noitruDmucBuong.TenBuong = TenBuong;
			noitruDmucBuong.IdKhoanoitru = IdKhoanoitru;
			noitruDmucBuong.DonGia = DonGia;
			noitruDmucBuong.MotaThem = MotaThem;
			noitruDmucBuong.TrangThai = TrangThai;
			noitruDmucBuong.SttHthi = SttHthi;
			noitruDmucBuong.Save(this.UserName);
		}

		// Token: 0x040006AA RID: 1706
		private NoitruDmucBuong thisSchemaLoad = new NoitruDmucBuong();

		// Token: 0x040006AB RID: 1707
		private string userName = string.Empty;
	}
}
