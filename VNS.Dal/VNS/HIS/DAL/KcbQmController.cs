using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000D9 RID: 217
	[DataObject]
	public class KcbQmController
	{
		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06001C7E RID: 7294 RVA: 0x0006C884 File Offset: 0x0006AA84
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

		// Token: 0x06001C7F RID: 7295 RVA: 0x0006C8F4 File Offset: 0x0006AAF4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbQmCollection FetchAll()
		{
			KcbQmCollection kcbQmCollection = new KcbQmCollection();
			Query query = new Query(KcbQm.Schema);
			kcbQmCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbQmCollection;
		}

		// Token: 0x06001C80 RID: 7296 RVA: 0x0006C928 File Offset: 0x0006AB28
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbQmCollection FetchByID(object Id)
		{
			return new KcbQmCollection().Where("id", Id).Load();
		}

		// Token: 0x06001C81 RID: 7297 RVA: 0x0006C954 File Offset: 0x0006AB54
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbQmCollection FetchByQuery(Query qry)
		{
			KcbQmCollection kcbQmCollection = new KcbQmCollection();
			kcbQmCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbQmCollection;
		}

		// Token: 0x06001C82 RID: 7298 RVA: 0x0006C97C File Offset: 0x0006AB7C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbQm>.Delete(Id) == 1;
		}

		// Token: 0x06001C83 RID: 7299 RVA: 0x0006C998 File Offset: 0x0006AB98
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbQm>.Destroy(Id) == 1;
		}

		// Token: 0x06001C84 RID: 7300 RVA: 0x0006C9B4 File Offset: 0x0006ABB4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int? SoQms, byte? LoaiQms, byte? UuTien, int? IdBenhnhan, string MaLankham, string MaKhoakcb, string MaQuay, byte? TrangThai, DateTime? NgayTao, bool? TrangthaiIn, string MaDoituongKcb, int? IdKhoakcb, int? IdPhongkham, int? IdKieukham, int? SttKham, int? IdDichvukcb)
		{
			new KcbQm
			{
				SoQms = SoQms,
				LoaiQms = LoaiQms,
				UuTien = UuTien,
				IdBenhnhan = IdBenhnhan,
				MaLankham = MaLankham,
				MaKhoakcb = MaKhoakcb,
				MaQuay = MaQuay,
				TrangThai = TrangThai,
				NgayTao = NgayTao,
				TrangthaiIn = TrangthaiIn,
				MaDoituongKcb = MaDoituongKcb,
				IdKhoakcb = IdKhoakcb,
				IdPhongkham = IdPhongkham,
				IdKieukham = IdKieukham,
				SttKham = SttKham,
				IdDichvukcb = IdDichvukcb
			}.Save(this.UserName);
		}

		// Token: 0x06001C85 RID: 7301 RVA: 0x0006CA64 File Offset: 0x0006AC64
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, int? SoQms, byte? LoaiQms, byte? UuTien, int? IdBenhnhan, string MaLankham, string MaKhoakcb, string MaQuay, byte? TrangThai, DateTime? NgayTao, bool? TrangthaiIn, string MaDoituongKcb, int? IdKhoakcb, int? IdPhongkham, int? IdKieukham, int? SttKham, int? IdDichvukcb)
		{
			KcbQm kcbQm = new KcbQm();
			kcbQm.MarkOld();
			kcbQm.IsLoaded = true;
			kcbQm.Id = Id;
			kcbQm.SoQms = SoQms;
			kcbQm.LoaiQms = LoaiQms;
			kcbQm.UuTien = UuTien;
			kcbQm.IdBenhnhan = IdBenhnhan;
			kcbQm.MaLankham = MaLankham;
			kcbQm.MaKhoakcb = MaKhoakcb;
			kcbQm.MaQuay = MaQuay;
			kcbQm.TrangThai = TrangThai;
			kcbQm.NgayTao = NgayTao;
			kcbQm.TrangthaiIn = TrangthaiIn;
			kcbQm.MaDoituongKcb = MaDoituongKcb;
			kcbQm.IdKhoakcb = IdKhoakcb;
			kcbQm.IdPhongkham = IdPhongkham;
			kcbQm.IdKieukham = IdKieukham;
			kcbQm.SttKham = SttKham;
			kcbQm.IdDichvukcb = IdDichvukcb;
			kcbQm.Save(this.UserName);
		}

		// Token: 0x04000616 RID: 1558
		private KcbQm thisSchemaLoad = new KcbQm();

		// Token: 0x04000617 RID: 1559
		private string userName = string.Empty;
	}
}
