using System;
using System.Runtime.InteropServices;
using Microsoft.Office.Core;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x0200035A RID: 858
	[ClassInterface(ClassInterfaceType.None)]
	[TypeLibType(TypeLibTypeFlags.FHidden)]
	public sealed class DocumentEvents2_SinkHelper : DocumentEvents2
	{
		// Token: 0x060026D3 RID: 9939 RVA: 0x0000B578 File Offset: 0x0000A578
		public void New()
		{
			if (this.m_NewDelegate != null)
			{
				this.m_NewDelegate();
				return;
			}
		}

		// Token: 0x060026D4 RID: 9940 RVA: 0x0000B5A4 File Offset: 0x0000A5A4
		public void Open()
		{
			if (this.m_OpenDelegate != null)
			{
				this.m_OpenDelegate();
				return;
			}
		}

		// Token: 0x060026D5 RID: 9941 RVA: 0x0000B5D0 File Offset: 0x0000A5D0
		public void Close()
		{
			if (this.m_CloseDelegate != null)
			{
				this.m_CloseDelegate();
				return;
			}
		}

		// Token: 0x060026D6 RID: 9942 RVA: 0x0000B5FC File Offset: 0x0000A5FC
		public void Sync(MsoSyncEventType A_1)
		{
			if (this.m_SyncDelegate != null)
			{
				this.m_SyncDelegate(A_1);
				return;
			}
		}

		// Token: 0x060026D7 RID: 9943 RVA: 0x0000B62C File Offset: 0x0000A62C
		public void XMLAfterInsert(XMLNode A_1, bool A_2)
		{
			if (this.m_XMLAfterInsertDelegate != null)
			{
				this.m_XMLAfterInsertDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060026D8 RID: 9944 RVA: 0x0000B660 File Offset: 0x0000A660
		public void XMLBeforeDelete(Range A_1, XMLNode A_2, bool A_3)
		{
			if (this.m_XMLBeforeDeleteDelegate != null)
			{
				this.m_XMLBeforeDeleteDelegate(A_1, A_2, A_3);
				return;
			}
		}

		// Token: 0x060026D9 RID: 9945 RVA: 0x0000B698 File Offset: 0x0000A698
		public void ContentControlAfterAdd(ContentControl A_1, bool A_2)
		{
			if (this.m_ContentControlAfterAddDelegate != null)
			{
				this.m_ContentControlAfterAddDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060026DA RID: 9946 RVA: 0x0000B6CC File Offset: 0x0000A6CC
		public void ContentControlBeforeDelete(ContentControl A_1, bool A_2)
		{
			if (this.m_ContentControlBeforeDeleteDelegate != null)
			{
				this.m_ContentControlBeforeDeleteDelegate(A_1, A_2);
				return;
			}
		}

		// Token: 0x060026DB RID: 9947 RVA: 0x0000B700 File Offset: 0x0000A700
		public void ContentControlOnExit(ContentControl A_1, ref bool A_2)
		{
			if (this.m_ContentControlOnExitDelegate != null)
			{
				this.m_ContentControlOnExitDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x0000B734 File Offset: 0x0000A734
		public void ContentControlOnEnter(ContentControl A_1)
		{
			if (this.m_ContentControlOnEnterDelegate != null)
			{
				this.m_ContentControlOnEnterDelegate(A_1);
				return;
			}
		}

		// Token: 0x060026DD RID: 9949 RVA: 0x0000B764 File Offset: 0x0000A764
		public void ContentControlBeforeStoreUpdate(ContentControl A_1, ref string A_2)
		{
			if (this.m_ContentControlBeforeStoreUpdateDelegate != null)
			{
				this.m_ContentControlBeforeStoreUpdateDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x060026DE RID: 9950 RVA: 0x0000B798 File Offset: 0x0000A798
		public void ContentControlBeforeContentUpdate(ContentControl A_1, ref string A_2)
		{
			if (this.m_ContentControlBeforeContentUpdateDelegate != null)
			{
				this.m_ContentControlBeforeContentUpdateDelegate(A_1, ref A_2);
				return;
			}
		}

		// Token: 0x060026DF RID: 9951 RVA: 0x0000B7CC File Offset: 0x0000A7CC
		public void BuildingBlockInsert(Range A_1, string A_2, string A_3, string A_4, string A_5)
		{
			if (this.m_BuildingBlockInsertDelegate != null)
			{
				this.m_BuildingBlockInsertDelegate(A_1, A_2, A_3, A_4, A_5);
				return;
			}
		}

		// Token: 0x060026E0 RID: 9952 RVA: 0x0000B80C File Offset: 0x0000A80C
		internal DocumentEvents2_SinkHelper()
		{
			this.m_dwCookie = 0;
			this.m_NewDelegate = null;
			this.m_OpenDelegate = null;
			this.m_CloseDelegate = null;
			this.m_SyncDelegate = null;
			this.m_XMLAfterInsertDelegate = null;
			this.m_XMLBeforeDeleteDelegate = null;
			this.m_ContentControlAfterAddDelegate = null;
			this.m_ContentControlBeforeDeleteDelegate = null;
			this.m_ContentControlOnExitDelegate = null;
			this.m_ContentControlOnEnterDelegate = null;
			this.m_ContentControlBeforeStoreUpdateDelegate = null;
			this.m_ContentControlBeforeContentUpdateDelegate = null;
			this.m_BuildingBlockInsertDelegate = null;
		}

		// Token: 0x0400101E RID: 4126
		public DocumentEvents2_NewEventHandler m_NewDelegate;

		// Token: 0x0400101F RID: 4127
		public DocumentEvents2_OpenEventHandler m_OpenDelegate;

		// Token: 0x04001020 RID: 4128
		public DocumentEvents2_CloseEventHandler m_CloseDelegate;

		// Token: 0x04001021 RID: 4129
		public DocumentEvents2_SyncEventHandler m_SyncDelegate;

		// Token: 0x04001022 RID: 4130
		public DocumentEvents2_XMLAfterInsertEventHandler m_XMLAfterInsertDelegate;

		// Token: 0x04001023 RID: 4131
		public DocumentEvents2_XMLBeforeDeleteEventHandler m_XMLBeforeDeleteDelegate;

		// Token: 0x04001024 RID: 4132
		public DocumentEvents2_ContentControlAfterAddEventHandler m_ContentControlAfterAddDelegate;

		// Token: 0x04001025 RID: 4133
		public DocumentEvents2_ContentControlBeforeDeleteEventHandler m_ContentControlBeforeDeleteDelegate;

		// Token: 0x04001026 RID: 4134
		public DocumentEvents2_ContentControlOnExitEventHandler m_ContentControlOnExitDelegate;

		// Token: 0x04001027 RID: 4135
		public DocumentEvents2_ContentControlOnEnterEventHandler m_ContentControlOnEnterDelegate;

		// Token: 0x04001028 RID: 4136
		public DocumentEvents2_ContentControlBeforeStoreUpdateEventHandler m_ContentControlBeforeStoreUpdateDelegate;

		// Token: 0x04001029 RID: 4137
		public DocumentEvents2_ContentControlBeforeContentUpdateEventHandler m_ContentControlBeforeContentUpdateDelegate;

		// Token: 0x0400102A RID: 4138
		public DocumentEvents2_BuildingBlockInsertEventHandler m_BuildingBlockInsertDelegate;

		// Token: 0x0400102B RID: 4139
		public int m_dwCookie;
	}
}
