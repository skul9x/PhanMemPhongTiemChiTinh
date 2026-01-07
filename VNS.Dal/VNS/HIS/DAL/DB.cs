using System;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000008 RID: 8
	public static class DB
	{
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00003BDC File Offset: 0x00001DDC
		// (set) Token: 0x0600009B RID: 155 RVA: 0x00003C0F File Offset: 0x00001E0F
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

		// Token: 0x0600009C RID: 156 RVA: 0x00003C18 File Offset: 0x00001E18
		public static Select SelectAllColumnsFrom<T>() where T : RecordBase<T>, new()
		{
			return DB.Repository.SelectAllColumnsFrom<T>();
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00003C34 File Offset: 0x00001E34
		public static Select Select()
		{
			return DB.Repository.Select();
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00003C50 File Offset: 0x00001E50
		public static Select Select(params string[] columns)
		{
			return DB.Repository.Select(columns);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00003C70 File Offset: 0x00001E70
		public static Select Select(params Aggregate[] aggregates)
		{
			return DB.Repository.Select(aggregates);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00003C90 File Offset: 0x00001E90
		public static Update Update<T>() where T : RecordBase<T>, new()
		{
			return DB.Repository.Update<T>();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00003CAC File Offset: 0x00001EAC
		public static Insert Insert()
		{
			return DB.Repository.Insert();
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00003CC8 File Offset: 0x00001EC8
		public static Delete Delete()
		{
			return DB.Repository.Delete();
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00003CE4 File Offset: 0x00001EE4
		public static InlineQuery Query()
		{
			return DB.Repository.Query();
		}

		// Token: 0x040000A8 RID: 168
		public static DataProvider _provider = DataService.Providers["ORM"];

		// Token: 0x040000A9 RID: 169
		private static ISubSonicRepository _repository;
	}
}
