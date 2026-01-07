using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000A5 RID: 165
	[DataObject]
	public class KcbDmucLuotkhamController
	{
		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06001476 RID: 5238 RVA: 0x0004CA90 File Offset: 0x0004AC90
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

		// Token: 0x06001477 RID: 5239 RVA: 0x0004CB00 File Offset: 0x0004AD00
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbDmucLuotkhamCollection FetchAll()
		{
			KcbDmucLuotkhamCollection kcbDmucLuotkhamCollection = new KcbDmucLuotkhamCollection();
			Query query = new Query(KcbDmucLuotkham.Schema);
			kcbDmucLuotkhamCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbDmucLuotkhamCollection;
		}

		// Token: 0x06001478 RID: 5240 RVA: 0x0004CB34 File Offset: 0x0004AD34
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDmucLuotkhamCollection FetchByID(object MaLuotkham)
		{
			return new KcbDmucLuotkhamCollection().Where("ma_luotkham", MaLuotkham).Load();
		}

		// Token: 0x06001479 RID: 5241 RVA: 0x0004CB60 File Offset: 0x0004AD60
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDmucLuotkhamCollection FetchByQuery(Query qry)
		{
			KcbDmucLuotkhamCollection kcbDmucLuotkhamCollection = new KcbDmucLuotkhamCollection();
			kcbDmucLuotkhamCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbDmucLuotkhamCollection;
		}

		// Token: 0x0600147A RID: 5242 RVA: 0x0004CB88 File Offset: 0x0004AD88
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaLuotkham)
		{
			return ActiveRecord<KcbDmucLuotkham>.Delete(MaLuotkham) == 1;
		}

		// Token: 0x0600147B RID: 5243 RVA: 0x0004CBA4 File Offset: 0x0004ADA4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaLuotkham)
		{
			return ActiveRecord<KcbDmucLuotkham>.Destroy(MaLuotkham) == 1;
		}

		// Token: 0x0600147C RID: 5244 RVA: 0x0004CBC0 File Offset: 0x0004ADC0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string MaLuotkham, short Nam, byte Loai)
		{
			Query query = new Query(KcbDmucLuotkham.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("MaLuotkham", MaLuotkham).AND("Nam", Nam).AND("Loai", Loai);
			query.Execute();
			return true;
		}

		// Token: 0x0600147D RID: 5245 RVA: 0x0004CC1C File Offset: 0x0004AE1C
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

		// Token: 0x0600147E RID: 5246 RVA: 0x0004CC94 File Offset: 0x0004AE94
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

		// Token: 0x04000460 RID: 1120
		private KcbDmucLuotkham thisSchemaLoad = new KcbDmucLuotkham();

		// Token: 0x04000461 RID: 1121
		private string userName = string.Empty;
	}
}
