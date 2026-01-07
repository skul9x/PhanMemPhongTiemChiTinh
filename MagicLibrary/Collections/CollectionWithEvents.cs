using System;
using System.Collections;

namespace Crownwood.Magic.Collections
{
	// Token: 0x02000004 RID: 4
	public class CollectionWithEvents : CollectionBase
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000009 RID: 9 RVA: 0x000020D0 File Offset: 0x000010D0
		// (remove) Token: 0x0600000A RID: 10 RVA: 0x000020E9 File Offset: 0x000010E9
		public event CollectionClear Clearing;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600000B RID: 11 RVA: 0x00002102 File Offset: 0x00001102
		// (remove) Token: 0x0600000C RID: 12 RVA: 0x0000211B File Offset: 0x0000111B
		public event CollectionClear Cleared;

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x0600000D RID: 13 RVA: 0x00002134 File Offset: 0x00001134
		// (remove) Token: 0x0600000E RID: 14 RVA: 0x0000214D File Offset: 0x0000114D
		public event CollectionChange Inserting;

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x0600000F RID: 15 RVA: 0x00002166 File Offset: 0x00001166
		// (remove) Token: 0x06000010 RID: 16 RVA: 0x0000217F File Offset: 0x0000117F
		public event CollectionChange Inserted;

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000011 RID: 17 RVA: 0x00002198 File Offset: 0x00001198
		// (remove) Token: 0x06000012 RID: 18 RVA: 0x000021B1 File Offset: 0x000011B1
		public event CollectionChange Removing;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000013 RID: 19 RVA: 0x000021CA File Offset: 0x000011CA
		// (remove) Token: 0x06000014 RID: 20 RVA: 0x000021E3 File Offset: 0x000011E3
		public event CollectionChange Removed;

		// Token: 0x06000015 RID: 21 RVA: 0x000021FC File Offset: 0x000011FC
		protected override void OnClear()
		{
			if (this.Clearing != null)
			{
				this.Clearing();
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002211 File Offset: 0x00001211
		protected override void OnClearComplete()
		{
			if (this.Cleared != null)
			{
				this.Cleared();
			}
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002226 File Offset: 0x00001226
		protected override void OnInsert(int index, object value)
		{
			if (this.Inserting != null)
			{
				this.Inserting(index, value);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x0000223D File Offset: 0x0000123D
		protected override void OnInsertComplete(int index, object value)
		{
			if (this.Inserted != null)
			{
				this.Inserted(index, value);
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002254 File Offset: 0x00001254
		protected override void OnRemove(int index, object value)
		{
			if (this.Removing != null)
			{
				this.Removing(index, value);
			}
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000226B File Offset: 0x0000126B
		protected override void OnRemoveComplete(int index, object value)
		{
			if (this.Removed != null)
			{
				this.Removed(index, value);
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002284 File Offset: 0x00001284
		protected int IndexOf(object value)
		{
			return base.List.IndexOf(value);
		}
	}
}
