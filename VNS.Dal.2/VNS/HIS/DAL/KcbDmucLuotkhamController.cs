using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000D1 RID: 209
	[DataObject]
	public class KcbDmucLuotkhamController
	{
		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06001BC3 RID: 7107 RVA: 0x00069AB8 File Offset: 0x00067CB8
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

		// Token: 0x06001BC4 RID: 7108 RVA: 0x00069B28 File Offset: 0x00067D28
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbDmucLuotkhamCollection FetchAll()
		{
			KcbDmucLuotkhamCollection kcbDmucLuotkhamCollection = new KcbDmucLuotkhamCollection();
			Query query = new Query(KcbDmucLuotkham.Schema);
			kcbDmucLuotkhamCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbDmucLuotkhamCollection;
		}

		// Token: 0x06001BC5 RID: 7109 RVA: 0x00069B5C File Offset: 0x00067D5C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDmucLuotkhamCollection FetchByID(object MaLuotkham)
		{
			return new KcbDmucLuotkhamCollection().Where("ma_luotkham", MaLuotkham).Load();
		}

		// Token: 0x06001BC6 RID: 7110 RVA: 0x00069B88 File Offset: 0x00067D88
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDmucLuotkhamCollection FetchByQuery(Query qry)
		{
			KcbDmucLuotkhamCollection kcbDmucLuotkhamCollection = new KcbDmucLuotkhamCollection();
			kcbDmucLuotkhamCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbDmucLuotkhamCollection;
		}

		// Token: 0x06001BC7 RID: 7111 RVA: 0x00069BB0 File Offset: 0x00067DB0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaLuotkham)
		{
			return ActiveRecord<KcbDmucLuotkham>.Delete(MaLuotkham) == 1;
		}

		// Token: 0x06001BC8 RID: 7112 RVA: 0x00069BCC File Offset: 0x00067DCC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaLuotkham)
		{
			return ActiveRecord<KcbDmucLuotkham>.Destroy(MaLuotkham) == 1;
		}

		// Token: 0x06001BC9 RID: 7113 RVA: 0x00069BE8 File Offset: 0x00067DE8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string MaLuotkham, short Nam, byte Loai)
		{
			Query query = new Query(KcbDmucLuotkham.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("MaLuotkham", MaLuotkham).AND("Nam", Nam).AND("Loai", Loai);
			query.Execute();
			return true;
		}

		// Token: 0x06001BCA RID: 7114 RVA: 0x00069C44 File Offset: 0x00067E44
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int Stt, string MaLuotkham, short Nam, byte TrangThai, byte Loai, string UsedBy, DateTime? StartTime, DateTime? EndTime, string UnlockBy, DateTime? UnlockTime)
		{
			new KcbDmucLuotkham
			{
				Stt = Stt,
				MaLuotkham = MaLuotkham,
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

		// Token: 0x06001BCB RID: 7115 RVA: 0x00069CBC File Offset: 0x00067EBC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Stt, string MaLuotkham, short Nam, byte TrangThai, byte Loai, string UsedBy, DateTime? StartTime, DateTime? EndTime, string UnlockBy, DateTime? UnlockTime)
		{
			KcbDmucLuotkham kcbDmucLuotkham = new KcbDmucLuotkham();
			kcbDmucLuotkham.MarkOld();
			kcbDmucLuotkham.IsLoaded = true;
			kcbDmucLuotkham.Stt = Stt;
			kcbDmucLuotkham.MaLuotkham = MaLuotkham;
			kcbDmucLuotkham.Nam = Nam;
			kcbDmucLuotkham.TrangThai = TrangThai;
			kcbDmucLuotkham.Loai = Loai;
			kcbDmucLuotkham.UsedBy = UsedBy;
			kcbDmucLuotkham.StartTime = StartTime;
			kcbDmucLuotkham.EndTime = EndTime;
			kcbDmucLuotkham.UnlockBy = UnlockBy;
			kcbDmucLuotkham.UnlockTime = UnlockTime;
			kcbDmucLuotkham.Save(this.UserName);
		}

		// Token: 0x04000622 RID: 1570
		private KcbDmucLuotkham thisSchemaLoad = new KcbDmucLuotkham();

		// Token: 0x04000623 RID: 1571
		private string userName = string.Empty;
	}
}
