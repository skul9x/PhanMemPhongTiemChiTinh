using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.ReportDefModel;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000004 RID: 4
	[CLSCompliant(true)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	public class AreaFormat : EngineObjectBase
	{
		// Token: 0x06000011 RID: 17 RVA: 0x000022B5 File Offset: 0x000012B5
		internal AreaFormat()
		{
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000022C8 File Offset: 0x000012C8
		private ISCRAreaFormat RasAreaFormat
		{
			get
			{
				return (ISCRAreaFormat)base.RasObject;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000013 RID: 19 RVA: 0x000022E8 File Offset: 0x000012E8
		// (set) Token: 0x06000014 RID: 20 RVA: 0x00002300 File Offset: 0x00001300
		internal ISCRArea RasArea
		{
			get
			{
				return this.m_RasArea;
			}
			set
			{
				if (this.m_RasArea == null)
				{
					this.m_RasArea = value;
				}
				else if (this.m_RasArea != value)
				{
					throw new NotSupportedException();
				}
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002340 File Offset: 0x00001340
		// (set) Token: 0x06000016 RID: 22 RVA: 0x00002360 File Offset: 0x00001360
		public virtual bool EnableHideForDrillDown
		{
			get
			{
				return this.RasAreaFormat.EnableHideForDrillDown;
			}
			set
			{
				ISCRAreaFormat iscrareaFormat = this.RasAreaFormat.Clone(true);
				iscrareaFormat.EnableHideForDrillDown = value;
				this.Modify(iscrareaFormat);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0000238C File Offset: 0x0000138C
		// (set) Token: 0x06000018 RID: 24 RVA: 0x000023AC File Offset: 0x000013AC
		public virtual bool EnableKeepTogether
		{
			get
			{
				return this.RasAreaFormat.EnableKeepTogether;
			}
			set
			{
				ISCRAreaFormat iscrareaFormat = this.RasAreaFormat.Clone(true);
				iscrareaFormat.EnableKeepTogether = value;
				this.Modify(iscrareaFormat);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000023D8 File Offset: 0x000013D8
		// (set) Token: 0x0600001A RID: 26 RVA: 0x000023F8 File Offset: 0x000013F8
		public virtual bool EnableNewPageAfter
		{
			get
			{
				return this.RasAreaFormat.EnableNewPageAfter;
			}
			set
			{
				ISCRAreaFormat iscrareaFormat = this.RasAreaFormat.Clone(true);
				iscrareaFormat.EnableNewPageAfter = value;
				this.Modify(iscrareaFormat);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002424 File Offset: 0x00001424
		// (set) Token: 0x0600001C RID: 28 RVA: 0x00002444 File Offset: 0x00001444
		public virtual bool EnableNewPageBefore
		{
			get
			{
				return this.RasAreaFormat.EnableNewPageBefore;
			}
			set
			{
				ISCRAreaFormat iscrareaFormat = this.RasAreaFormat.Clone(true);
				iscrareaFormat.EnableNewPageBefore = value;
				this.Modify(iscrareaFormat);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002470 File Offset: 0x00001470
		// (set) Token: 0x0600001E RID: 30 RVA: 0x00002490 File Offset: 0x00001490
		public virtual bool EnablePrintAtBottomOfPage
		{
			get
			{
				return this.RasAreaFormat.EnablePrintAtBottomOfPage;
			}
			set
			{
				ISCRAreaFormat iscrareaFormat = this.RasAreaFormat.Clone(true);
				iscrareaFormat.EnablePrintAtBottomOfPage = value;
				this.Modify(iscrareaFormat);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600001F RID: 31 RVA: 0x000024BC File Offset: 0x000014BC
		// (set) Token: 0x06000020 RID: 32 RVA: 0x000024DC File Offset: 0x000014DC
		public virtual bool EnableResetPageNumberAfter
		{
			get
			{
				return this.RasAreaFormat.EnableResetPageNumberAfter;
			}
			set
			{
				ISCRAreaFormat iscrareaFormat = this.RasAreaFormat.Clone(true);
				iscrareaFormat.EnableResetPageNumberAfter = value;
				this.Modify(iscrareaFormat);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000021 RID: 33 RVA: 0x00002508 File Offset: 0x00001508
		// (set) Token: 0x06000022 RID: 34 RVA: 0x00002528 File Offset: 0x00001528
		public virtual bool EnableSuppress
		{
			get
			{
				return this.RasAreaFormat.EnableSuppress;
			}
			set
			{
				ISCRAreaFormat iscrareaFormat = this.RasAreaFormat.Clone(true);
				iscrareaFormat.EnableSuppress = value;
				this.Modify(iscrareaFormat);
			}
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002554 File Offset: 0x00001554
		private void Modify(ISCRAreaFormat newObject)
		{
			object rasObject = base.RasObject;
			base.RasDocument.ReportDefController.ReportAreaController.SetProperty(this.RasArea, 1, newObject);
			base.RasObject = this.RasArea.Format;
			base.EngineObjectFactory.UpdateEngineObject(base.GetType(), rasObject, base.RasObject);
		}

		// Token: 0x04000004 RID: 4
		private ISCRArea m_RasArea = null;
	}
}
