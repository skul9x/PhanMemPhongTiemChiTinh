using System;
using System.Collections;
using System.Security.Permissions;
using CrystalDecisions.Shared;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000008 RID: 8
	public abstract class ReportSourceFactoryBase : IReportSourceFactory
	{
		// Token: 0x0600004F RID: 79 RVA: 0x000035D0 File Offset: 0x000025D0
		[ReflectionPermission(SecurityAction.Demand, Flags = ReflectionPermissionFlag.NoFlags)]
		public static IReportSourceFactory CreateFactory(string sFactoryClassName)
		{
			IReportSourceFactory result = null;
			try
			{
				Type type = Type.GetType(sFactoryClassName, true);
				object obj = Activator.CreateInstance(type);
				result = (IReportSourceFactory)obj;
			}
			catch
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000050 RID: 80
		public abstract IReportSource CreateReportSource(object objToBind, object objEnterpriseLogon, bool isDesignMode, bool needHTTPCache);

		// Token: 0x06000051 RID: 81
		public abstract IReportSource CreateReportSourceForNavigateTarget(object objToBind, object objEnterpriseLogon, bool isDesignMode, bool needHTTPCache, object objNavigateTargetToBind);

		// Token: 0x06000052 RID: 82
		public abstract IReportSource CreateReportSourceFromViewState(object objEnterpriseLogon, Hashtable viewStateTable);

		// Token: 0x06000053 RID: 83 RVA: 0x00003614 File Offset: 0x00002614
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public virtual string ObjectToString(object session, object obj)
		{
			string result;
			if (obj == null)
			{
				result = null;
			}
			else if (obj is string)
			{
				result = (string)obj;
			}
			else
			{
				result = this.ObjectToStringInternal(session, obj);
			}
			return result;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00003658 File Offset: 0x00002658
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected string ObjectToStringInternal(object session, object obj)
		{
			if (session == null)
			{
			}
			if (obj == null)
			{
			}
			throw new NotSupportedException();
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00003688 File Offset: 0x00002688
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public virtual object StringToObject(string sObject)
		{
			return sObject;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x0000369C File Offset: 0x0000269C
		public static string GetURI(object docID)
		{
			if (docID == null)
			{
			}
			throw new NotSupportedException();
		}
	}
}
