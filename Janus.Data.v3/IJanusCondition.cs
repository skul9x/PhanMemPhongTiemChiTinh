using System;

namespace Janus.Data
{
	// Token: 0x0200002B RID: 43
	public interface IJanusCondition
	{
		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000516 RID: 1302
		// (set) Token: 0x06000517 RID: 1303
		IJanusField Field { get; set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000518 RID: 1304
		// (set) Token: 0x06000519 RID: 1305
		ConditionOperator ConditionOperator { get; set; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600051A RID: 1306
		bool IsComposite { get; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x0600051B RID: 1307
		// (set) Token: 0x0600051C RID: 1308
		LogicalOperator LogicalOperator { get; set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600051D RID: 1309
		// (set) Token: 0x0600051E RID: 1310
		bool Negation { get; set; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600051F RID: 1311
		// (set) Token: 0x06000520 RID: 1312
		object Value1 { get; set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000521 RID: 1313
		// (set) Token: 0x06000522 RID: 1314
		object Value2 { get; set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000523 RID: 1315
		// (set) Token: 0x06000524 RID: 1316
		IJanusField ValueField1 { get; set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000525 RID: 1317
		// (set) Token: 0x06000526 RID: 1318
		IJanusField ValueField2 { get; set; }

		// Token: 0x06000527 RID: 1319
		IJanusCondition AddCondition();

		// Token: 0x06000528 RID: 1320
		void AddCondition(IJanusCondition condition);

		// Token: 0x06000529 RID: 1321
		void AddCondition(LogicalOperator logicalOperator, IJanusCondition condition);

		// Token: 0x0600052A RID: 1322
		void RemoveCondition(IJanusCondition condition);

		// Token: 0x0600052B RID: 1323
		void RemoveConditionAt(int index);

		// Token: 0x0600052C RID: 1324
		void Clear();

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600052D RID: 1325
		IJanusConditionCollection Conditions { get; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600052E RID: 1326
		// (set) Token: 0x0600052F RID: 1327
		bool Enabled { get; set; }
	}
}
