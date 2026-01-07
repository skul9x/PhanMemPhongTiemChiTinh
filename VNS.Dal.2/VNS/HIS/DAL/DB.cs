using System;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000008 RID: 8
	public static class DB
	{
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x0000461C File Offset: 0x0000281C
		// (set) Token: 0x060000D4 RID: 212 RVA: 0x0000464F File Offset: 0x0000284F
		public static ISubSonicRepository Repository
		{
			get
			{
				ISubSonicRepository result;
				if (DB._repository == null)
				{
					result = new SubSonicRepository(DB._provider);
				}
				else
				{
					result = DB._repository;
				}
				return result;
			}
			set
			{
				DB._repository = value;
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00004658 File Offset: 0x00002858
		public static Select SelectAllColumnsFrom<T>() where T : RecordBase<T>, new()
		{
			return DB.Repository.SelectAllColumnsFrom<T>();
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00004674 File Offset: 0x00002874
		public static Select Select()
		{
			return DB.Repository.Select();
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00004690 File Offset: 0x00002890
		public static Select Select(params string[] columns)
		{
			return DB.Repository.Select(columns);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x000046B0 File Offset: 0x000028B0
		public static Select Select(params Aggregate[] aggregates)
		{
			return DB.Repository.Select(aggregates);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x000046D0 File Offset: 0x000028D0
		public static Update Update<T>() where T : RecordBase<T>, new()
		{
			return DB.Repository.Update<T>();
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000046EC File Offset: 0x000028EC
		public static Insert Insert()
		{
			return DB.Repository.Insert();
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00004708 File Offset: 0x00002908
		public static Delete Delete()
		{
			return DB.Repository.Delete();
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00004724 File Offset: 0x00002924
		public static InlineQuery Query()
		{
			return DB.Repository.Query();
		}

		// Token: 0x040000E1 RID: 225
		public static DataProvider _provider = DataService.Providers["ORM"];

		// Token: 0x040000E2 RID: 226
		private static ISubSonicRepository _repository;
	}
}
