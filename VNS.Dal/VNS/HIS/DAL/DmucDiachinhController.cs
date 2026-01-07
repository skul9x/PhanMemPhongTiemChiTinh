using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000025 RID: 37
	[DataObject]
	public class DmucDiachinhController
	{
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x0000A2A4 File Offset: 0x000084A4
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

		// Token: 0x060002F2 RID: 754 RVA: 0x0000A314 File Offset: 0x00008514
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucDiachinhCollection FetchAll()
		{
			DmucDiachinhCollection dmucDiachinhCollection = new DmucDiachinhCollection();
			Query query = new Query(DmucDiachinh.Schema);
			dmucDiachinhCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucDiachinhCollection;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000A348 File Offset: 0x00008548
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDiachinhCollection FetchByID(object MaDiachinh)
		{
			return new DmucDiachinhCollection().Where("ma_diachinh", MaDiachinh).Load();
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000A374 File Offset: 0x00008574
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDiachinhCollection FetchByQuery(Query qry)
		{
			DmucDiachinhCollection dmucDiachinhCollection = new DmucDiachinhCollection();
			dmucDiachinhCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucDiachinhCollection;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000A39C File Offset: 0x0000859C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaDiachinh)
		{
			return ActiveRecord<DmucDiachinh>.Delete(MaDiachinh) == 1;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000A3B8 File Offset: 0x000085B8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaDiachinh)
		{
			return ActiveRecord<DmucDiachinh>.Destroy(MaDiachinh) == 1;
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0000A3D4 File Offset: 0x000085D4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDiachinh, string TenDiachinh, string MaCha, short? SttHthi, byte? LoaiDiachinh, string MotaThem)
		{
			new DmucDiachinh
			{
				MaDiachinh = MaDiachinh,
				TenDiachinh = TenDiachinh,
				MaCha = MaCha,
				SttHthi = SttHthi,
				LoaiDiachinh = LoaiDiachinh,
				MotaThem = MotaThem
			}.Save(this.UserName);
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0000A428 File Offset: 0x00008628
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaDiachinh, string TenDiachinh, string MaCha, short? SttHthi, byte? LoaiDiachinh, string MotaThem)
		{
			DmucDiachinh dmucDiachinh = new DmucDiachinh();
			dmucDiachinh.MarkOld();
			dmucDiachinh.IsLoaded = true;
			dmucDiachinh.MaDiachinh = MaDiachinh;
			dmucDiachinh.TenDiachinh = TenDiachinh;
			dmucDiachinh.MaCha = MaCha;
			dmucDiachinh.SttHthi = SttHthi;
			dmucDiachinh.LoaiDiachinh = LoaiDiachinh;
			dmucDiachinh.MotaThem = MotaThem;
			dmucDiachinh.Save(this.UserName);
		}

		// Token: 0x040000EA RID: 234
		private DmucDiachinh thisSchemaLoad = new DmucDiachinh();

		// Token: 0x040000EB RID: 235
		private string userName = string.Empty;
	}
}
