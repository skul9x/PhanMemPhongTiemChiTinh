using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020003A8 RID: 936
	internal sealed class DocEvents_EventProvider : DocEvents_Event, IDisposable
	{
		// Token: 0x060048E7 RID: 18663 RVA: 0x00009ECC File Offset: 0x00008ECC
		private void Init()
		{
			UCOMIConnectionPoint ucomiconnectionPoint = null;
			Guid guid = new Guid(new byte[]
			{
				17,
				68,
				2,
				0,
				0,
				0,
				0,
				0,
				192,
				0,
				0,
				0,
				0,
				0,
				0,
				70
			});
			this.m_ConnectionPointContainer.FindConnectionPoint(ref guid, out ucomiconnectionPoint);
			this.m_ConnectionPoint = (UCOMIConnectionPoint)ucomiconnectionPoint;
			this.m_aEventSinkHelpers = new ArrayList();
		}

		// Token: 0x060048E8 RID: 18664 RVA: 0x00009FE0 File Offset: 0x00008FE0
		public void add_PivotTableUpdate(DocEvents_PivotTableUpdateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_PivotTableUpdateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x060048E9 RID: 18665 RVA: 0x0000A070 File Offset: 0x00009070
		public void remove_PivotTableUpdate(DocEvents_PivotTableUpdateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_PivotTableUpdateDelegate != null && ((docEvents_SinkHelper.m_PivotTableUpdateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x060048EA RID: 18666 RVA: 0x0000A170 File Offset: 0x00009170
		public void add_FollowHyperlink(DocEvents_FollowHyperlinkEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_FollowHyperlinkDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x060048EB RID: 18667 RVA: 0x0000A200 File Offset: 0x00009200
		public void remove_FollowHyperlink(DocEvents_FollowHyperlinkEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_FollowHyperlinkDelegate != null && ((docEvents_SinkHelper.m_FollowHyperlinkDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x060048EC RID: 18668 RVA: 0x0000A300 File Offset: 0x00009300
		public void add_Change(DocEvents_ChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_ChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x060048ED RID: 18669 RVA: 0x0000A390 File Offset: 0x00009390
		public void remove_Change(DocEvents_ChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_ChangeDelegate != null && ((docEvents_SinkHelper.m_ChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x060048EE RID: 18670 RVA: 0x0000A490 File Offset: 0x00009490
		public void add_Calculate(DocEvents_CalculateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_CalculateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x060048EF RID: 18671 RVA: 0x0000A520 File Offset: 0x00009520
		public void remove_Calculate(DocEvents_CalculateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_CalculateDelegate != null && ((docEvents_SinkHelper.m_CalculateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x060048F0 RID: 18672 RVA: 0x0000A620 File Offset: 0x00009620
		public void add_Deactivate(DocEvents_DeactivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_DeactivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x060048F1 RID: 18673 RVA: 0x0000A6B0 File Offset: 0x000096B0
		public void remove_Deactivate(DocEvents_DeactivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_DeactivateDelegate != null && ((docEvents_SinkHelper.m_DeactivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x060048F2 RID: 18674 RVA: 0x0000A7B0 File Offset: 0x000097B0
		public void add_Activate(DocEvents_ActivateEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_ActivateDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x060048F3 RID: 18675 RVA: 0x0000A840 File Offset: 0x00009840
		public void remove_Activate(DocEvents_ActivateEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_ActivateDelegate != null && ((docEvents_SinkHelper.m_ActivateDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x060048F4 RID: 18676 RVA: 0x0000A940 File Offset: 0x00009940
		public void add_BeforeRightClick(DocEvents_BeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_BeforeRightClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x060048F5 RID: 18677 RVA: 0x0000A9D0 File Offset: 0x000099D0
		public void remove_BeforeRightClick(DocEvents_BeforeRightClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_BeforeRightClickDelegate != null && ((docEvents_SinkHelper.m_BeforeRightClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x060048F6 RID: 18678 RVA: 0x0000AAD0 File Offset: 0x00009AD0
		public void add_BeforeDoubleClick(DocEvents_BeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_BeforeDoubleClickDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x060048F7 RID: 18679 RVA: 0x0000AB60 File Offset: 0x00009B60
		public void remove_BeforeDoubleClick(DocEvents_BeforeDoubleClickEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_BeforeDoubleClickDelegate != null && ((docEvents_SinkHelper.m_BeforeDoubleClickDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x060048F8 RID: 18680 RVA: 0x0000AC60 File Offset: 0x00009C60
		public void add_SelectionChange(DocEvents_SelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				if (this.m_ConnectionPoint == null)
				{
					this.Init();
				}
				DocEvents_SinkHelper docEvents_SinkHelper = new DocEvents_SinkHelper();
				int dwCookie = 0;
				this.m_ConnectionPoint.Advise((object)docEvents_SinkHelper, out dwCookie);
				docEvents_SinkHelper.m_dwCookie = dwCookie;
				docEvents_SinkHelper.m_SelectionChangeDelegate = A_1;
				this.m_aEventSinkHelpers.Add((object)docEvents_SinkHelper);
			}
		}

		// Token: 0x060048F9 RID: 18681 RVA: 0x0000ACF0 File Offset: 0x00009CF0
		public void remove_SelectionChange(DocEvents_SelectionChangeEventHandler A_1)
		{
			lock (this)
			{
				int count = this.m_aEventSinkHelpers.Count;
				int num = 0;
				if (0 < count)
				{
					DocEvents_SinkHelper docEvents_SinkHelper;
					for (;;)
					{
						docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
						if (docEvents_SinkHelper.m_SelectionChangeDelegate != null && ((docEvents_SinkHelper.m_SelectionChangeDelegate.Equals((object)A_1) ? 1 : 0) & 255) != 0)
						{
							break;
						}
						num++;
						if (num >= count)
						{
							goto IL_D3;
						}
					}
					this.m_aEventSinkHelpers.RemoveAt(num);
					this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
					if (count <= 1)
					{
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
						this.m_ConnectionPoint = null;
						this.m_aEventSinkHelpers = null;
					}
				}
				IL_D3:;
			}
		}

		// Token: 0x060048FA RID: 18682 RVA: 0x0000ADF0 File Offset: 0x00009DF0
		public DocEvents_EventProvider(object A_1)
		{
			this.m_ConnectionPointContainer = (UCOMIConnectionPointContainer)A_1;
		}

		// Token: 0x060048FB RID: 18683 RVA: 0x0000AE18 File Offset: 0x00009E18
		public override void Finalize()
		{
			lock (this)
			{
				try
				{
					if (this.m_ConnectionPoint != null)
					{
						int count = this.m_aEventSinkHelpers.Count;
						int num = 0;
						if (0 < count)
						{
							do
							{
								DocEvents_SinkHelper docEvents_SinkHelper = (DocEvents_SinkHelper)this.m_aEventSinkHelpers[num];
								this.m_ConnectionPoint.Unadvise(docEvents_SinkHelper.m_dwCookie);
								num++;
							}
							while (num < count);
						}
						Marshal.ReleaseComObject(this.m_ConnectionPoint);
					}
				}
				catch (Exception)
				{
				}
			}
		}

		// Token: 0x060048FC RID: 18684 RVA: 0x0000AEDC File Offset: 0x00009EDC
		public void Dispose()
		{
			this.Finalize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x04000929 RID: 2345
		private UCOMIConnectionPointContainer m_ConnectionPointContainer;

		// Token: 0x0400092A RID: 2346
		private ArrayList m_aEventSinkHelpers;

		// Token: 0x0400092B RID: 2347
		private UCOMIConnectionPoint m_ConnectionPoint;
	}
}
