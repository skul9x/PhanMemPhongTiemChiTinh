using System;

namespace SubSonic
{
	// Token: 0x02000059 RID: 89
	public interface ISubSonicRepository
	{
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000482 RID: 1154
		// (set) Token: 0x06000483 RID: 1155
		DataProvider Provider { get; set; }

		// Token: 0x06000484 RID: 1156
		void Delete<T>(string columnName, object columnValue) where T : RepositoryRecord<T>, new();

		// Token: 0x06000485 RID: 1157
		Delete Delete();

		// Token: 0x06000486 RID: 1158
		void Delete<T>(RepositoryRecord<T> item) where T : RepositoryRecord<T>, new();

		// Token: 0x06000487 RID: 1159
		void DeleteByKey<T>(object itemId) where T : RepositoryRecord<T>, new();

		// Token: 0x06000488 RID: 1160
		void Destroy<T>(string columnName, object value) where T : RepositoryRecord<T>, new();

		// Token: 0x06000489 RID: 1161
		void Destroy<T>(RepositoryRecord<T> item) where T : RepositoryRecord<T>, new();

		// Token: 0x0600048A RID: 1162
		void DestroyByKey<T>(object itemId) where T : RepositoryRecord<T>, new();

		// Token: 0x0600048B RID: 1163
		T Get<T>(object primaryKeyValue) where T : RepositoryRecord<T>, new();

		// Token: 0x0600048C RID: 1164
		T Get<T>(string columnName, object columnValue) where T : RepositoryRecord<T>, new();

		// Token: 0x0600048D RID: 1165
		int Insert<T>(RepositoryRecord<T> item) where T : RepositoryRecord<T>, new();

		// Token: 0x0600048E RID: 1166
		int Insert<T>(RepositoryRecord<T> item, string userName) where T : RepositoryRecord<T>, new();

		// Token: 0x0600048F RID: 1167
		Insert Insert();

		// Token: 0x06000490 RID: 1168
		InlineQuery Query();

		// Token: 0x06000491 RID: 1169
		int Save<T>(RepositoryRecord<T> item) where T : RepositoryRecord<T>, new();

		// Token: 0x06000492 RID: 1170
		int Save<T>(RepositoryRecord<T> item, string userName) where T : RepositoryRecord<T>, new();

		// Token: 0x06000493 RID: 1171
		Select Select();

		// Token: 0x06000494 RID: 1172
		Select Select(params Aggregate[] aggregates);

		// Token: 0x06000495 RID: 1173
		Select Select(params string[] columns);

		// Token: 0x06000496 RID: 1174
		Select SelectAllColumnsFrom<T>() where T : RecordBase<T>, new();

		// Token: 0x06000497 RID: 1175
		Update Update<T>() where T : RecordBase<T>, new();

		// Token: 0x06000498 RID: 1176
		int Update<T>(RepositoryRecord<T> item) where T : RepositoryRecord<T>, new();

		// Token: 0x06000499 RID: 1177
		int Update<T>(RepositoryRecord<T> item, string userName) where T : RepositoryRecord<T>, new();

		// Token: 0x0600049A RID: 1178
		bool IsOnline(string connectionString);

		// Token: 0x0600049B RID: 1179
		bool IsOnline();

		// Token: 0x0600049C RID: 1180
		int SaveAll<ItemType, ListType>(RepositoryList<ItemType, ListType> itemList) where ItemType : RepositoryRecord<ItemType>, new() where ListType : RepositoryList<ItemType, ListType>, new();

		// Token: 0x0600049D RID: 1181
		int SaveAll<ItemType, ListType>(RepositoryList<ItemType, ListType> itemList, string userName) where ItemType : RepositoryRecord<ItemType>, new() where ListType : RepositoryList<ItemType, ListType>, new();
	}
}
