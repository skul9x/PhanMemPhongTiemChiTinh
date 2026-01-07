using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000025 RID: 37
	internal class ExchangeMessage : Message
	{
		// Token: 0x06000101 RID: 257 RVA: 0x00004B38 File Offset: 0x00003B38
		static ExchangeMessage()
		{
			string text = Path.Combine(Message.GetDLLPath(), "u2dpost.dll");
			IntPtr value = Message.LoadLibrary(text);
			if (value == IntPtr.Zero)
			{
				string @string = CREngineRes.GetString("IDS_ERROR_EXPORT_DLL_NOT_FOUND");
				throw new ExportException(string.Format(@string, text), EngineExceptionErrorID.ExportDestinationFailed);
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00004B90 File Offset: 0x00003B90
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00004BA8 File Offset: 0x00003BA8
		public virtual ushort DestinationType
		{
			get
			{
				return this.m_DestinationType;
			}
			set
			{
				this.m_DestinationType = value;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00004BB4 File Offset: 0x00003BB4
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00004BCC File Offset: 0x00003BCC
		public virtual string FolderPath
		{
			get
			{
				return this.m_FolderPath;
			}
			set
			{
				this.m_FolderPath = value;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00004BD8 File Offset: 0x00003BD8
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00004BF0 File Offset: 0x00003BF0
		public virtual string Profile
		{
			get
			{
				return this.m_Profile;
			}
			set
			{
				this.m_Profile = value;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00004BFC File Offset: 0x00003BFC
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00004C14 File Offset: 0x00003C14
		public virtual string Password
		{
			get
			{
				return this.m_Password;
			}
			set
			{
				this.m_Password = value;
			}
		}

		// Token: 0x0600010A RID: 266
		[DllImport("u2dpost.dll")]
		private static extern Message.UXError UXDInitialize(uint crVersion);

		// Token: 0x0600010B RID: 267
		[DllImport("u2dpost.dll")]
		private static extern Message.UXError UXDInitExportDestination(IntPtr hWnd, uint destType, IntPtr destOptions, [In] ref UXDFormatInfo formatInfo, out uint destID, out IntPtr destInfo);

		// Token: 0x0600010C RID: 268
		[DllImport("u2dpost.dll")]
		private static extern Message.UXError UXDExportToDestination(uint destID, [In] ref UXDJobInfo jobInfo);

		// Token: 0x0600010D RID: 269
		[DllImport("u2dpost.dll")]
		private static extern Message.UXError UXDTermExportDestination(uint destId, int cancelled);

		// Token: 0x0600010E RID: 270
		[DllImport("u2dpost.dll")]
		private static extern Message.UXError UXDTerminate();

		// Token: 0x0600010F RID: 271 RVA: 0x00004C20 File Offset: 0x00003C20
		protected override IntPtr CreateDestinationOptions()
		{
			UXDPostFolderOptions uxdpostFolderOptions = default(UXDPostFolderOptions);
			uxdpostFolderOptions.structSize = (ushort)Marshal.SizeOf(uxdpostFolderOptions);
			uxdpostFolderOptions.wDestType = this.m_DestinationType;
			uxdpostFolderOptions.pszFolderPath = this.m_FolderPath;
			uxdpostFolderOptions.pszProfile = this.m_Profile;
			uxdpostFolderOptions.pszPassword = this.m_Password;
			IntPtr intPtr = Marshal.AllocCoTaskMem(Marshal.SizeOf(uxdpostFolderOptions));
			Marshal.StructureToPtr(uxdpostFolderOptions, intPtr, false);
			return intPtr;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00004CA1 File Offset: 0x00003CA1
		protected override void DestroyDestinationOptions(IntPtr options)
		{
			Marshal.FreeCoTaskMem(options);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00004CAC File Offset: 0x00003CAC
		public override void Send()
		{
			STACaller stacaller = new STACaller(new ThreadStart(this.SendThreadStart));
			stacaller.Call();
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00004CD4 File Offset: 0x00003CD4
		private void SendThreadStart()
		{
			Message.UXError uxerror = ExchangeMessage.UXDInitialize(0U);
			if (uxerror != Message.UXError.UXNoError)
			{
				ExceptionThrower.ThrowEngineException("IDS_ERROR_INVALIDEXPORTOPTIONS", EngineExceptionErrorID.InvalidExportOptions);
			}
			UXDFormatInfo formatInfo = this.CreateFormatInfo();
			IntPtr intPtr = this.CreateDestinationOptions();
			uint num;
			IntPtr intPtr2;
			uxerror = ExchangeMessage.UXDInitExportDestination(IntPtr.Zero, 0U, intPtr, ref formatInfo, out num, out intPtr2);
			this.DestroyFormatInfo(formatInfo);
			this.DestroyDestinationOptions(intPtr);
			if (uxerror != Message.UXError.UXNoError)
			{
				ExceptionThrower.ThrowEngineException("IDS_ERROR_INVALIDEXPORTOPTIONS", EngineExceptionErrorID.InvalidExportOptions);
			}
			UXDJobInfo jobInfo = this.CreateJobInfo();
			uxerror = ExchangeMessage.UXDExportToDestination(num, ref jobInfo);
			this.DestroyJobInfo(jobInfo);
			if (uxerror != Message.UXError.UXNoError)
			{
				ExceptionThrower.ThrowEngineException("IDS_ERROR_INVALIDEXPORTOPTIONS", EngineExceptionErrorID.InvalidExportOptions);
			}
			uxerror = ExchangeMessage.UXDTermExportDestination(num, 0);
			if (uxerror != Message.UXError.UXNoError)
			{
				ExceptionThrower.ThrowEngineException("IDS_ERROR_INVALIDEXPORTOPTIONS", EngineExceptionErrorID.InvalidExportOptions);
			}
			uxerror = ExchangeMessage.UXDTerminate();
			if (uxerror != Message.UXError.UXNoError)
			{
				ExceptionThrower.ThrowEngineException("IDS_ERROR_INVALIDEXPORTOPTIONS", EngineExceptionErrorID.InvalidExportOptions);
			}
		}

		// Token: 0x04000030 RID: 48
		private const string DLLNAME = "u2dpost.dll";

		// Token: 0x04000031 RID: 49
		private ushort m_DestinationType;

		// Token: 0x04000032 RID: 50
		private string m_FolderPath = null;

		// Token: 0x04000033 RID: 51
		private string m_Profile = null;

		// Token: 0x04000034 RID: 52
		private string m_Password = null;
	}
}
