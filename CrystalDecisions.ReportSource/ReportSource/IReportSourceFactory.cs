using System;
using System.Collections;
using System.Security.Permissions;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000005 RID: 5
	public interface IReportSourceFactory
	{
		// Token: 0x06000023 RID: 35
		IReportSource CreateReportSource(object objToBind, object objEnterpriseLogon, bool isDesignMode, bool needHTTPCache);

		// Token: 0x06000024 RID: 36
		IReportSource CreateReportSourceForNavigateTarget(object objToBind, object objEnterpriseLogon, bool isDesignMode, bool needHTTPCache, object objNavigateTargetToBind);

		// Token: 0x06000025 RID: 37
		IReportSource CreateReportSourceFromViewState(object objEnterpriseLogon, Hashtable viewStateTable);

		// Token: 0x06000026 RID: 38
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		string ObjectToString(object session, object obj);

		// Token: 0x06000027 RID: 39
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		object StringToObject(string sObject);
	}
}
