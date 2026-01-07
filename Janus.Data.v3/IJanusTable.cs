using System;

namespace Janus.Data
{
	// Token: 0x0200000F RID: 15
	public interface IJanusTable
	{
		// Token: 0x060000D7 RID: 215
		void Initialize(string dataMember);

		// Token: 0x060000D8 RID: 216
		void Initialize();

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000D9 RID: 217
		// (set) Token: 0x060000DA RID: 218
		IFilterCondition FilterCondition { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000DB RID: 219
		// (set) Token: 0x060000DC RID: 220
		GroupMode GroupMode { get; set; }

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000DD RID: 221
		// (set) Token: 0x060000DE RID: 222
		bool FilterParentRows { get; set; }

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000DF RID: 223
		// (set) Token: 0x060000E0 RID: 224
		string Key { get; set; }

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000E1 RID: 225
		// (set) Token: 0x060000E2 RID: 226
		string DataMember { get; set; }

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000E3 RID: 227
		// (set) Token: 0x060000E4 RID: 228
		string TableCaption { get; set; }

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000E5 RID: 229
		IJanusTable ParentTable { get; }

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000E6 RID: 230
		IJanusSelfReferencingSettings SelfReferencingSettings { get; }

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000E7 RID: 231
		bool IsAuxiliaryTable { get; }

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000E8 RID: 232
		// (set) Token: 0x060000E9 RID: 233
		HierarchicalMode HierarchicalMode { get; set; }

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000EA RID: 234
		bool IsFiltered { get; }

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000EB RID: 235
		bool HasChildTables { get; }

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000EC RID: 236
		// (set) Token: 0x060000ED RID: 237
		DataSourceManager DataSourceManager { get; set; }

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000EE RID: 238
		// (set) Token: 0x060000EF RID: 239
		InheritableBoolean DynamicFiltering { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000F0 RID: 240
		// (set) Token: 0x060000F1 RID: 241
		InheritableBoolean AllowChildTableGroups { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000F2 RID: 242
		// (set) Token: 0x060000F3 RID: 243
		GroupTotals GroupTotalRows { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000F4 RID: 244
		// (set) Token: 0x060000F5 RID: 245
		InheritableBoolean TotalRow { get; set; }

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000F6 RID: 246
		IJanusGroupCollection Groups { get; }

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000F7 RID: 247
		IJanusGroupTotalCollection GroupTotals { get; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000F8 RID: 248
		IJanusSortFieldCollection SortFields { get; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000F9 RID: 249
		IJanusChildTableCollection ChildTables { get; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000FA RID: 250
		IJanusFieldCollection Fields { get; }

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000FB RID: 251
		IJanusStoredFilterCollection StoredFilters { get; }

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000FC RID: 252
		// (set) Token: 0x060000FD RID: 253
		NewRowPosition NewRowPosition { get; set; }

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000FE RID: 254
		// (set) Token: 0x060000FF RID: 255
		InheritableBoolean AllowAddNew { get; set; }

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000100 RID: 256
		// (set) Token: 0x06000101 RID: 257
		string[] DataKeyMembers { get; set; }

		// Token: 0x06000102 RID: 258
		IJanusCondition CreateCondition();

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000103 RID: 259
		// (remove) Token: 0x06000104 RID: 260
		event EventHandler ColumnsChanged;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000105 RID: 261
		// (remove) Token: 0x06000106 RID: 262
		event EventHandler FilterConditionChanged;
	}
}
