using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000131 RID: 305
	[DataObject]
	public class KnDmucMadangkyController
	{
		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x06002990 RID: 10640 RVA: 0x0009F0AC File Offset: 0x0009D2AC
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

		// Token: 0x06002991 RID: 10641 RVA: 0x0009F11C File Offset: 0x0009D31C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KnDmucMadangkyCollection FetchAll()
		{
			KnDmucMadangkyCollection knDmucMadangkyCollection = new KnDmucMadangkyCollection();
			Query query = new Query(KnDmucMadangky.Schema);
			knDmucMadangkyCollection.LoadAndCloseReader(query.ExecuteReader());
			return knDmucMadangkyCollection;
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x0009F150 File Offset: 0x0009D350
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KnDmucMadangkyCollection FetchByID(object MaDangky)
		{
			return new KnDmucMadangkyCollection().Where("ma_dangky", MaDangky).Load();
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x0009F17C File Offset: 0x0009D37C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KnDmucMadangkyCollection FetchByQuery(Query qry)
		{
			KnDmucMadangkyCollection knDmucMadangkyCollection = new KnDmucMadangkyCollection();
			knDmucMadangkyCollection.LoadAndCloseReader(qry.ExecuteReader());
			return knDmucMadangkyCollection;
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x0009F1A4 File Offset: 0x0009D3A4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaDangky)
		{
			return ActiveRecord<KnDmucMadangky>.Delete(MaDangky) == 1;
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x0009F1C0 File Offset: 0x0009D3C0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaDangky)
		{
			return ActiveRecord<KnDmucMadangky>.Destroy(MaDangky) == 1;
		}

		// Token: 0x06002996 RID: 10646 RVA: 0x0009F1DC File Offset: 0x0009D3DC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string MaDangky, short Nam, byte Loai)
		{
			Query query = new Query(KnDmucMadangky.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("MaDangky", MaDangky).AND("Nam", Nam).AND("Loai", Loai);
			query.Execute();
			return true;
		}

		// Token: 0x06002997 RID: 10647 RVA: 0x0009F238 File Offset: 0x0009D438
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int Stt, string MaDangky, short Nam, byte TrangThai, byte Loai, string UsedBy, DateTime? StartTime, DateTime? EndTime, string UnlockBy, DateTime? UnlockTime)
		{
			new KnDmucMadangky
			{
				Stt = Stt,
				MaDangky = MaDangky,
				Nam = Nam,
				TrangThai = TrangThai,
				Loai = Loai,
				UsedBy = UsedBy,
				StartTime = StartTime,
				EndTime = EndTime,
				UnlockBy = UnlockBy,
				UnlockTime = UnlockTime
			}.Save(this.UserName);
		}

		// Token: 0x06002998 RID: 10648 RVA: 0x0009F2B0 File Offset: 0x0009D4B0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Stt, string MaDangky, short Nam, byte TrangThai, byte Loai, string UsedBy, DateTime? StartTime, DateTime? EndTime, string UnlockBy, DateTime? UnlockTime)
		{
			KnDmucMadangky knDmucMadangky = new KnDmucMadangky();
			knDmucMadangky.MarkOld();
			knDmucMadangky.IsLoaded = true;
			knDmucMadangky.Stt = Stt;
			knDmucMadangky.MaDangky = MaDangky;
			knDmucMadangky.Nam = Nam;
			knDmucMadangky.TrangThai = TrangThai;
			knDmucMadangky.Loai = Loai;
			knDmucMadangky.UsedBy = UsedBy;
			knDmucMadangky.StartTime = StartTime;
			knDmucMadangky.EndTime = EndTime;
			knDmucMadangky.UnlockBy = UnlockBy;
			knDmucMadangky.UnlockTime = UnlockTime;
			knDmucMadangky.Save(this.UserName);
		}

		// Token: 0x040008F3 RID: 2291
		private KnDmucMadangky thisSchemaLoad = new KnDmucMadangky();

		// Token: 0x040008F4 RID: 2292
		private string userName = string.Empty;
	}
}
