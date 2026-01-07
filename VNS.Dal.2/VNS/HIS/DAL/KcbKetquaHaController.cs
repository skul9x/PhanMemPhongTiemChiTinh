using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000E1 RID: 225
	[DataObject]
	public class KcbKetquaHaController
	{
		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06001EC4 RID: 7876 RVA: 0x000765B0 File Offset: 0x000747B0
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

		// Token: 0x06001EC5 RID: 7877 RVA: 0x00076620 File Offset: 0x00074820
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbKetquaHaCollection FetchAll()
		{
			KcbKetquaHaCollection kcbKetquaHaCollection = new KcbKetquaHaCollection();
			Query query = new Query(KcbKetquaHa.Schema);
			kcbKetquaHaCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbKetquaHaCollection;
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x00076654 File Offset: 0x00074854
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbKetquaHaCollection FetchByID(object Id)
		{
			return new KcbKetquaHaCollection().Where("Id", Id).Load();
		}

		// Token: 0x06001EC7 RID: 7879 RVA: 0x00076680 File Offset: 0x00074880
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbKetquaHaCollection FetchByQuery(Query qry)
		{
			KcbKetquaHaCollection kcbKetquaHaCollection = new KcbKetquaHaCollection();
			kcbKetquaHaCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbKetquaHaCollection;
		}

		// Token: 0x06001EC8 RID: 7880 RVA: 0x000766A8 File Offset: 0x000748A8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbKetquaHa>.Delete(Id) == 1;
		}

		// Token: 0x06001EC9 RID: 7881 RVA: 0x000766C4 File Offset: 0x000748C4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbKetquaHa>.Destroy(Id) == 1;
		}

		// Token: 0x06001ECA RID: 7882 RVA: 0x000766E0 File Offset: 0x000748E0
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string NameFile, string DisplayName, byte[] FileData, long? FileSize, DateTime? UploadDate, string MaLanKham, long? IdChiTietChiDinh)
		{
			new KcbKetquaHa
			{
				NameFile = NameFile,
				DisplayName = DisplayName,
				FileData = FileData,
				FileSize = FileSize,
				UploadDate = UploadDate,
				MaLanKham = MaLanKham,
				IdChiTietChiDinh = IdChiTietChiDinh
			}.Save(this.UserName);
		}

		// Token: 0x06001ECB RID: 7883 RVA: 0x00076740 File Offset: 0x00074940
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, string NameFile, string DisplayName, byte[] FileData, long? FileSize, DateTime? UploadDate, string MaLanKham, long? IdChiTietChiDinh)
		{
			KcbKetquaHa kcbKetquaHa = new KcbKetquaHa();
			kcbKetquaHa.MarkOld();
			kcbKetquaHa.IsLoaded = true;
			kcbKetquaHa.Id = Id;
			kcbKetquaHa.NameFile = NameFile;
			kcbKetquaHa.DisplayName = DisplayName;
			kcbKetquaHa.FileData = FileData;
			kcbKetquaHa.FileSize = FileSize;
			kcbKetquaHa.UploadDate = UploadDate;
			kcbKetquaHa.MaLanKham = MaLanKham;
			kcbKetquaHa.IdChiTietChiDinh = IdChiTietChiDinh;
			kcbKetquaHa.Save(this.UserName);
		}

		// Token: 0x040006D6 RID: 1750
		private KcbKetquaHa thisSchemaLoad = new KcbKetquaHa();

		// Token: 0x040006D7 RID: 1751
		private string userName = string.Empty;
	}
}
