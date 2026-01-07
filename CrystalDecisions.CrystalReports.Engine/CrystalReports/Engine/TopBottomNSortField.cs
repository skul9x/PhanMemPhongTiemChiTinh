using System;
using System.Security.Permissions;
using System.Web;
using CrystalDecisions.ReportAppServer.DataDefModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000063 RID: 99
	[AspNetHostingPermission(SecurityAction.InheritanceDemand)]
	[AspNetHostingPermission(SecurityAction.LinkDemand)]
	public class TopBottomNSortField : SortField
	{
		// Token: 0x060003AC RID: 940 RVA: 0x000110DB File Offset: 0x000100DB
		internal TopBottomNSortField()
		{
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x060003AD RID: 941 RVA: 0x000110E8 File Offset: 0x000100E8
		private ISCRTopNSort RasTopNSort
		{
			get
			{
				return (ISCRTopNSort)base.RasObject;
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x060003AE RID: 942 RVA: 0x00011108 File Offset: 0x00010108
		// (set) Token: 0x060003AF RID: 943 RVA: 0x00011128 File Offset: 0x00010128
		public virtual bool EnableDiscardOtherGroups
		{
			get
			{
				return this.RasTopNSort.DiscardOthers;
			}
			set
			{
				ISCRTopNSort iscrtopNSort = (ISCRTopNSort)this.RasTopNSort.Clone(true);
				iscrtopNSort.DiscardOthers = value;
				base.RasDocument.DataDefController.SortController.Modify(this.RasTopNSort, iscrtopNSort);
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x00011170 File Offset: 0x00010170
		// (set) Token: 0x060003B1 RID: 945 RVA: 0x00011190 File Offset: 0x00010190
		public virtual string NotInTopBottomNName
		{
			get
			{
				return this.RasTopNSort.NotInTopBottomName;
			}
			set
			{
				ISCRTopNSort iscrtopNSort = (ISCRTopNSort)this.RasTopNSort.Clone(true);
				iscrtopNSort.NotInTopBottomName = value;
				base.RasDocument.DataDefController.SortController.Modify(this.RasTopNSort, iscrtopNSort);
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x060003B2 RID: 946 RVA: 0x000111D8 File Offset: 0x000101D8
		// (set) Token: 0x060003B3 RID: 947 RVA: 0x000111F8 File Offset: 0x000101F8
		public virtual int NumberOfTopOrBottomNGroups
		{
			get
			{
				return this.RasTopNSort.NIndividualGroups;
			}
			set
			{
				ISCRTopNSort iscrtopNSort = (ISCRTopNSort)this.RasTopNSort.Clone(true);
				iscrtopNSort.NIndividualGroups = value;
				base.RasDocument.DataDefController.SortController.Modify(this.RasTopNSort, iscrtopNSort);
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060003B4 RID: 948 RVA: 0x00011240 File Offset: 0x00010240
		public override SortFieldType SortType
		{
			get
			{
				return SortFieldType.GroupSortField;
			}
		}
	}
}
