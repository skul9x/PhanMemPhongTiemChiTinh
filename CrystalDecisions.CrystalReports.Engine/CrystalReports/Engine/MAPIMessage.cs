using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000038 RID: 56
	internal class MAPIMessage : Message
	{
		// Token: 0x060001A2 RID: 418 RVA: 0x00007B68 File Offset: 0x00006B68
		static MAPIMessage()
		{
			string text = Path.Combine(CrystalDecisions.CrystalReports.Engine.Message.GetDLLPath(), "u2dmapi.dll");
			IntPtr value = CrystalDecisions.CrystalReports.Engine.Message.LoadLibrary(text);
			if (value == IntPtr.Zero)
			{
				string @string = CREngineRes.GetString("IDS_ERROR_EXPORT_DLL_NOT_FOUND");
				throw new ExportException(string.Format(@string, text), EngineExceptionErrorID.ExportDestinationFailed);
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00007BC0 File Offset: 0x00006BC0
		// (set) Token: 0x060001A4 RID: 420 RVA: 0x00007BD8 File Offset: 0x00006BD8
		public virtual string To
		{
			get
			{
				return this.m_To;
			}
			set
			{
				this.m_To = value;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00007BE4 File Offset: 0x00006BE4
		// (set) Token: 0x060001A6 RID: 422 RVA: 0x00007BFC File Offset: 0x00006BFC
		public virtual string CC
		{
			get
			{
				return this.m_CC;
			}
			set
			{
				this.m_CC = value;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00007C08 File Offset: 0x00006C08
		// (set) Token: 0x060001A8 RID: 424 RVA: 0x00007C20 File Offset: 0x00006C20
		public virtual string Subject
		{
			get
			{
				return this.m_Subject;
			}
			set
			{
				this.m_Subject = value;
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00007C2C File Offset: 0x00006C2C
		// (set) Token: 0x060001AA RID: 426 RVA: 0x00007C44 File Offset: 0x00006C44
		public virtual string Message
		{
			get
			{
				return this.m_Message;
			}
			set
			{
				this.m_Message = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00007C50 File Offset: 0x00006C50
		// (set) Token: 0x060001AC RID: 428 RVA: 0x00007C68 File Offset: 0x00006C68
		public virtual string UserName
		{
			get
			{
				return this.m_UserName;
			}
			set
			{
				this.m_UserName = value;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060001AD RID: 429 RVA: 0x00007C74 File Offset: 0x00006C74
		// (set) Token: 0x060001AE RID: 430 RVA: 0x00007C8C File Offset: 0x00006C8C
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

		// Token: 0x060001AF RID: 431
		[DllImport("u2dmapi.dll")]
		private static extern Message.UXError UXDInitialize(uint crVersion);

		// Token: 0x060001B0 RID: 432
		[DllImport("u2dmapi.dll")]
		private static extern Message.UXError UXDInitExportDestination(IntPtr hWnd, uint destType, IntPtr destOptions, [In] ref UXDFormatInfo formatInfo, out uint destID, out IntPtr destInfo);

		// Token: 0x060001B1 RID: 433
		[DllImport("u2dmapi.dll")]
		private static extern Message.UXError UXDExportToDestination(uint destID, [In] ref UXDJobInfo jobInfo);

		// Token: 0x060001B2 RID: 434
		[DllImport("u2dmapi.dll")]
		private static extern Message.UXError UXDTermExportDestination(uint destId, int cancelled);

		// Token: 0x060001B3 RID: 435
		[DllImport("u2dmapi.dll")]
		private static extern Message.UXError UXDTerminate();

		// Token: 0x060001B4 RID: 436 RVA: 0x00007C98 File Offset: 0x00006C98
		protected override IntPtr CreateDestinationOptions()
		{
			UXDMAPIOptions uxdmapioptions = default(UXDMAPIOptions);
			uxdmapioptions.structSize = (ushort)Marshal.SizeOf(uxdmapioptions);
			uxdmapioptions.toList = this.m_To;
			uxdmapioptions.ccList = this.m_CC;
			uxdmapioptions.subject = this.m_Subject;
			uxdmapioptions.message = this.m_Message;
			uxdmapioptions.userName = this.m_UserName;
			uxdmapioptions.password = this.m_Password;
			IntPtr intPtr = Marshal.AllocCoTaskMem(Marshal.SizeOf(uxdmapioptions));
			Marshal.StructureToPtr(uxdmapioptions, intPtr, false);
			return intPtr;
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00007D33 File Offset: 0x00006D33
		protected override void DestroyDestinationOptions(IntPtr options)
		{
			Marshal.FreeCoTaskMem(options);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00007D40 File Offset: 0x00006D40
		public override void Send()
		{
			STACaller stacaller = new STACaller(new ThreadStart(this.SendThreadStart));
			stacaller.Call();
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00007D68 File Offset: 0x00006D68
		private void SendThreadStart()
		{
			Message.UXError uxerror = MAPIMessage.UXDInitialize(0U);
			if (uxerror != CrystalDecisions.CrystalReports.Engine.Message.UXError.UXNoError)
			{
				ExceptionThrower.ThrowEngineException("IDS_ERROR_INVALIDEXPORTOPTIONS", EngineExceptionErrorID.InvalidExportOptions);
			}
			UXDFormatInfo formatInfo = this.CreateFormatInfo();
			IntPtr intPtr = this.CreateDestinationOptions();
			uint num;
			IntPtr intPtr2;
			uxerror = MAPIMessage.UXDInitExportDestination(IntPtr.Zero, 0U, intPtr, ref formatInfo, out num, out intPtr2);
			this.DestroyFormatInfo(formatInfo);
			this.DestroyDestinationOptions(intPtr);
			if (uxerror != CrystalDecisions.CrystalReports.Engine.Message.UXError.UXNoError)
			{
				ExceptionThrower.ThrowEngineException("IDS_ERROR_INVALIDEXPORTOPTIONS", EngineExceptionErrorID.InvalidExportOptions);
			}
			UXDJobInfo jobInfo = this.CreateJobInfo();
			uxerror = MAPIMessage.UXDExportToDestination(num, ref jobInfo);
			this.DestroyJobInfo(jobInfo);
			if (uxerror != CrystalDecisions.CrystalReports.Engine.Message.UXError.UXNoError)
			{
				ExceptionThrower.ThrowEngineException("IDS_ERROR_INVALIDEXPORTOPTIONS", EngineExceptionErrorID.InvalidExportOptions);
			}
			uxerror = MAPIMessage.UXDTermExportDestination(num, 0);
			if (uxerror != CrystalDecisions.CrystalReports.Engine.Message.UXError.UXNoError)
			{
				ExceptionThrower.ThrowEngineException("IDS_ERROR_INVALIDEXPORTOPTIONS", EngineExceptionErrorID.InvalidExportOptions);
			}
			uxerror = MAPIMessage.UXDTerminate();
			if (uxerror != CrystalDecisions.CrystalReports.Engine.Message.UXError.UXNoError)
			{
				ExceptionThrower.ThrowEngineException("IDS_ERROR_INVALIDEXPORTOPTIONS", EngineExceptionErrorID.InvalidExportOptions);
			}
		}

		// Token: 0x04000063 RID: 99
		private const string DLLNAME = "u2dmapi.dll";

		// Token: 0x04000064 RID: 100
		private string m_To = null;

		// Token: 0x04000065 RID: 101
		private string m_CC = null;

		// Token: 0x04000066 RID: 102
		private string m_Subject = null;

		// Token: 0x04000067 RID: 103
		private string m_Message = null;

		// Token: 0x04000068 RID: 104
		private string m_UserName = null;

		// Token: 0x04000069 RID: 105
		private string m_Password = null;
	}
}
