using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000029 RID: 41
	[DataObject]
	public class DmucDiachinhController
	{
		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000384 RID: 900 RVA: 0x0000BD48 File Offset: 0x00009F48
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

		// Token: 0x06000385 RID: 901 RVA: 0x0000BDB8 File Offset: 0x00009FB8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucDiachinhCollection FetchAll()
		{
			DmucDiachinhCollection dmucDiachinhCollection = new DmucDiachinhCollection();
			Query query = new Query(DmucDiachinh.Schema);
			dmucDiachinhCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucDiachinhCollection;
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0000BDEC File Offset: 0x00009FEC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDiachinhCollection FetchByID(object MaDiachinh)
		{
			return new DmucDiachinhCollection().Where("ma_diachinh", MaDiachinh).Load();
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0000BE18 File Offset: 0x0000A018
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDiachinhCollection FetchByQuery(Query qry)
		{
			DmucDiachinhCollection dmucDiachinhCollection = new DmucDiachinhCollection();
			dmucDiachinhCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucDiachinhCollection;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x0000BE40 File Offset: 0x0000A040
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaDiachinh)
		{
			return ActiveRecord<DmucDiachinh>.Delete(MaDiachinh) == 1;
		}

		// Token: 0x06000389 RID: 905 RVA: 0x0000BE5C File Offset: 0x0000A05C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaDiachinh)
		{
			return ActiveRecord<DmucDiachinh>.Destroy(MaDiachinh) == 1;
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0000BE78 File Offset: 0x0000A078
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

		// Token: 0x0600038B RID: 907 RVA: 0x0000BECC File Offset: 0x0000A0CC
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

		// Token: 0x0400012E RID: 302
		private DmucDiachinh thisSchemaLoad = new DmucDiachinh();

		// Token: 0x0400012F RID: 303
		private string userName = string.Empty;
	}
}
