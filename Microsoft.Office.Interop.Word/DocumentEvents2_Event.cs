using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020001D3 RID: 467
	[ComVisible(false)]
	[TypeLibType(16)]
	[ComEventInterface(typeof(DocumentEvents2\u0000), typeof(DocumentEvents2_EventProvider\u0000))]
	public interface DocumentEvents2_Event
	{
		// Token: 0x140000A4 RID: 164
		// (add) Token: 0x06001A09 RID: 6665
		// (remove) Token: 0x06001A0A RID: 6666
		event DocumentEvents2_NewEventHandler New;

		// Token: 0x140000A5 RID: 165
		// (add) Token: 0x06001A0B RID: 6667
		// (remove) Token: 0x06001A0C RID: 6668
		event DocumentEvents2_OpenEventHandler Open;

		// Token: 0x140000A6 RID: 166
		// (add) Token: 0x06001A0D RID: 6669
		// (remove) Token: 0x06001A0E RID: 6670
		event DocumentEvents2_CloseEventHandler Close;

		// Token: 0x140000A7 RID: 167
		// (add) Token: 0x06001A0F RID: 6671
		// (remove) Token: 0x06001A10 RID: 6672
		event DocumentEvents2_SyncEventHandler Sync;

		// Token: 0x140000A8 RID: 168
		// (add) Token: 0x06001A11 RID: 6673
		// (remove) Token: 0x06001A12 RID: 6674
		event DocumentEvents2_XMLAfterInsertEventHandler XMLAfterInsert;

		// Token: 0x140000A9 RID: 169
		// (add) Token: 0x06001A13 RID: 6675
		// (remove) Token: 0x06001A14 RID: 6676
		event DocumentEvents2_XMLBeforeDeleteEventHandler XMLBeforeDelete;

		// Token: 0x140000AA RID: 170
		// (add) Token: 0x06001A15 RID: 6677
		// (remove) Token: 0x06001A16 RID: 6678
		event DocumentEvents2_ContentControlAfterAddEventHandler ContentControlAfterAdd;

		// Token: 0x140000AB RID: 171
		// (add) Token: 0x06001A17 RID: 6679
		// (remove) Token: 0x06001A18 RID: 6680
		event DocumentEvents2_ContentControlBeforeDeleteEventHandler ContentControlBeforeDelete;

		// Token: 0x140000AC RID: 172
		// (add) Token: 0x06001A19 RID: 6681
		// (remove) Token: 0x06001A1A RID: 6682
		event DocumentEvents2_ContentControlOnExitEventHandler ContentControlOnExit;

		// Token: 0x140000AD RID: 173
		// (add) Token: 0x06001A1B RID: 6683
		// (remove) Token: 0x06001A1C RID: 6684
		event DocumentEvents2_ContentControlOnEnterEventHandler ContentControlOnEnter;

		// Token: 0x140000AE RID: 174
		// (add) Token: 0x06001A1D RID: 6685
		// (remove) Token: 0x06001A1E RID: 6686
		event DocumentEvents2_ContentControlBeforeStoreUpdateEventHandler ContentControlBeforeStoreUpdate;

		// Token: 0x140000AF RID: 175
		// (add) Token: 0x06001A1F RID: 6687
		// (remove) Token: 0x06001A20 RID: 6688
		event DocumentEvents2_ContentControlBeforeContentUpdateEventHandler ContentControlBeforeContentUpdate;

		// Token: 0x140000B0 RID: 176
		// (add) Token: 0x06001A21 RID: 6689
		// (remove) Token: 0x06001A22 RID: 6690
		event DocumentEvents2_BuildingBlockInsertEventHandler BuildingBlockInsert;
	}
}
