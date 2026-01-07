using System;
using System.Collections;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Security;
using System.Security.Permissions;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <summary>
	///               Provides helpers for the Visual Basic Err object. 
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x020000A4 RID: 164
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class ProjectData
	{
		// Token: 0x0600057E RID: 1406 RVA: 0x0002DD10 File Offset: 0x0002CD10
		private ProjectData()
		{
			this.m_rndSeed = 327680;
			this.m_CachedMSCoreLibAssembly = typeof(int).Assembly;
			this.m_AssemblyData = new Hashtable();
			this.m_numprsPtr = new byte[24];
			this.m_DigitArray = new byte[30];
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0002DD68 File Offset: 0x0002CD68
		internal AssemblyData GetAssemblyData(Assembly assem)
		{
			if (assem == Utils.VBRuntimeAssembly || assem == this.m_CachedMSCoreLibAssembly)
			{
				throw new SecurityException(Utils.GetResourceString("Security_LateBoundCallsNotPermitted"));
			}
			AssemblyData assemblyData = (AssemblyData)this.m_AssemblyData[assem];
			if (assemblyData == null)
			{
				assemblyData = new AssemblyData();
				this.m_AssemblyData[assem] = assemblyData;
			}
			return assemblyData;
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0002DDC0 File Offset: 0x0002CDC0
		internal static ProjectData GetProjectData()
		{
			ProjectData projectData = ProjectData.m_oProject;
			if (projectData == null)
			{
				projectData = new ProjectData();
				ProjectData.m_oProject = projectData;
			}
			return projectData;
		}

		/// <summary>
		///               Performs the work for the Raise method of the Err object. A helper method.
		///           </summary>
		/// <returns>
		///               An <see cref="T:System.Exception" /> object.
		///           </returns>
		/// <param name="hr">
		///               An integer value that identifies the nature of the error. Visual Basic errors are in the range 0–65535; the range 0–512 is reserved for system errors; the range 513–65535 is available for user-defined errors.
		///           </param>
		// Token: 0x06000581 RID: 1409 RVA: 0x0002DDE4 File Offset: 0x0002CDE4
		public static Exception CreateProjectError(int hr)
		{
			ErrObject errObject = Information.Err();
			errObject.Clear();
			int resourceId = errObject.MapErrorNumber(hr);
			return errObject.CreateException(hr, Utils.GetResourceString((vbErrors)resourceId));
		}

		/// <summary>
		///               The Visual Basic compiler uses this helper method to capture exceptions in the Err object.
		///           </summary>
		/// <param name="ex">
		///               The <see cref="T:System.Exception" /> object to be caught.
		///           </param>
		// Token: 0x06000582 RID: 1410 RVA: 0x0002DE14 File Offset: 0x0002CE14
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public static void SetProjectError(Exception ex)
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				Information.Err().CaptureException(ex);
			}
		}

		/// <summary>
		///               The Visual Basic compiler uses this helper method to capture exceptions in the Err object.
		///           </summary>
		/// <param name="ex">
		///               The <see cref="T:System.Exception" /> object to be caught.
		///           </param>
		/// <param name="lErl">
		///               The line number of the exception.
		///           </param>
		// Token: 0x06000583 RID: 1411 RVA: 0x0002DE44 File Offset: 0x0002CE44
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public static void SetProjectError(Exception ex, int lErl)
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				Information.Err().CaptureException(ex, lErl);
			}
		}

		/// <summary>
		///               Performs the work for the Clear method of the Err object. A helper method.
		///           </summary>
		// Token: 0x06000584 RID: 1412 RVA: 0x0002DE78 File Offset: 0x0002CE78
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		public static void ClearProjectError()
		{
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				Information.Err().Clear();
			}
		}

		/// <summary>
		///               Closes all files for the calling assembly and stops the process.
		///           </summary>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" PathDiscovery="*AllFiles*" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000585 RID: 1413 RVA: 0x0002DEA8 File Offset: 0x0002CEA8
		[HostProtection(SecurityAction.LinkDemand, Resources = HostProtectionResource.SelfAffectingProcessMgmt)]
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public static void EndApp()
		{
			FileSystem.CloseAllFiles(Assembly.GetCallingAssembly());
			Environment.Exit(0);
		}

		// Token: 0x04000442 RID: 1090
		internal ErrObject m_Err;

		// Token: 0x04000443 RID: 1091
		internal int m_rndSeed;

		// Token: 0x04000444 RID: 1092
		internal byte[] m_numprsPtr;

		// Token: 0x04000445 RID: 1093
		internal byte[] m_DigitArray;

		// Token: 0x04000446 RID: 1094
		internal Hashtable m_AssemblyData;

		// Token: 0x04000447 RID: 1095
		[ThreadStatic]
		private static ProjectData m_oProject;

		// Token: 0x04000448 RID: 1096
		private Assembly m_CachedMSCoreLibAssembly;
	}
}
