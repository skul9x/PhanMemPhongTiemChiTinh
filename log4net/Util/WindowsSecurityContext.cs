using System;
using System.Runtime.InteropServices;
using System.Security.Principal;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x0200003B RID: 59
	public class WindowsSecurityContext : SecurityContext, IOptionHandler
	{
		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00004E05 File Offset: 0x00003E05
		// (set) Token: 0x06000186 RID: 390 RVA: 0x00004E0D File Offset: 0x00003E0D
		public WindowsSecurityContext.ImpersonationMode Credentials
		{
			get
			{
				return this.m_impersonationMode;
			}
			set
			{
				this.m_impersonationMode = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00004E16 File Offset: 0x00003E16
		// (set) Token: 0x06000188 RID: 392 RVA: 0x00004E1E File Offset: 0x00003E1E
		public string UserName
		{
			get
			{
				return this.m_userName;
			}
			set
			{
				this.m_userName = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00004E27 File Offset: 0x00003E27
		// (set) Token: 0x0600018A RID: 394 RVA: 0x00004E2F File Offset: 0x00003E2F
		public string DomainName
		{
			get
			{
				return this.m_domainName;
			}
			set
			{
				this.m_domainName = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (set) Token: 0x0600018B RID: 395 RVA: 0x00004E38 File Offset: 0x00003E38
		public string Password
		{
			set
			{
				this.m_password = value;
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00004E44 File Offset: 0x00003E44
		public void ActivateOptions()
		{
			if (this.m_impersonationMode == WindowsSecurityContext.ImpersonationMode.User)
			{
				if (this.m_userName == null)
				{
					throw new ArgumentNullException("m_userName");
				}
				if (this.m_domainName == null)
				{
					throw new ArgumentNullException("m_domainName");
				}
				if (this.m_password == null)
				{
					throw new ArgumentNullException("m_password");
				}
				this.m_identity = WindowsSecurityContext.LogonUser(this.m_userName, this.m_domainName, this.m_password);
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00004EAF File Offset: 0x00003EAF
		public override IDisposable Impersonate(object state)
		{
			if (this.m_impersonationMode == WindowsSecurityContext.ImpersonationMode.User)
			{
				if (this.m_identity != null)
				{
					return new WindowsSecurityContext.DisposableImpersonationContext(this.m_identity.Impersonate());
				}
			}
			else if (this.m_impersonationMode == WindowsSecurityContext.ImpersonationMode.Process)
			{
				return new WindowsSecurityContext.DisposableImpersonationContext(WindowsIdentity.Impersonate(IntPtr.Zero));
			}
			return null;
		}

		// Token: 0x0600018E RID: 398 RVA: 0x00004EEC File Offset: 0x00003EEC
		private static WindowsIdentity LogonUser(string userName, string domainName, string password)
		{
			IntPtr zero = IntPtr.Zero;
			if (!WindowsSecurityContext.LogonUser(userName, domainName, password, 2, 0, ref zero))
			{
				NativeError lastError = NativeError.GetLastError();
				throw new Exception(string.Concat(new string[]
				{
					"Failed to LogonUser [",
					userName,
					"] in Domain [",
					domainName,
					"]. Error: ",
					lastError.ToString()
				}));
			}
			IntPtr zero2 = IntPtr.Zero;
			if (!WindowsSecurityContext.DuplicateToken(zero, 2, ref zero2))
			{
				NativeError lastError2 = NativeError.GetLastError();
				if (zero != IntPtr.Zero)
				{
					WindowsSecurityContext.CloseHandle(zero);
				}
				throw new Exception("Failed to DuplicateToken after LogonUser. Error: " + lastError2.ToString());
			}
			WindowsIdentity result = new WindowsIdentity(zero2);
			if (zero2 != IntPtr.Zero)
			{
				WindowsSecurityContext.CloseHandle(zero2);
			}
			if (zero != IntPtr.Zero)
			{
				WindowsSecurityContext.CloseHandle(zero);
			}
			return result;
		}

		// Token: 0x0600018F RID: 399
		[DllImport("advapi32.dll", SetLastError = true)]
		private static extern bool LogonUser(string lpszUsername, string lpszDomain, string lpszPassword, int dwLogonType, int dwLogonProvider, ref IntPtr phToken);

		// Token: 0x06000190 RID: 400
		[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
		private static extern bool CloseHandle(IntPtr handle);

		// Token: 0x06000191 RID: 401
		[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern bool DuplicateToken(IntPtr ExistingTokenHandle, int SECURITY_IMPERSONATION_LEVEL, ref IntPtr DuplicateTokenHandle);

		// Token: 0x04000070 RID: 112
		private WindowsSecurityContext.ImpersonationMode m_impersonationMode;

		// Token: 0x04000071 RID: 113
		private string m_userName;

		// Token: 0x04000072 RID: 114
		private string m_domainName = Environment.MachineName;

		// Token: 0x04000073 RID: 115
		private string m_password;

		// Token: 0x04000074 RID: 116
		private WindowsIdentity m_identity;

		// Token: 0x0200003C RID: 60
		public enum ImpersonationMode
		{
			// Token: 0x04000076 RID: 118
			User,
			// Token: 0x04000077 RID: 119
			Process
		}

		// Token: 0x0200003D RID: 61
		private sealed class DisposableImpersonationContext : IDisposable
		{
			// Token: 0x06000192 RID: 402 RVA: 0x00004FCA File Offset: 0x00003FCA
			public DisposableImpersonationContext(WindowsImpersonationContext impersonationContext)
			{
				this.m_impersonationContext = impersonationContext;
			}

			// Token: 0x06000193 RID: 403 RVA: 0x00004FD9 File Offset: 0x00003FD9
			public void Dispose()
			{
				this.m_impersonationContext.Undo();
			}

			// Token: 0x04000078 RID: 120
			private readonly WindowsImpersonationContext m_impersonationContext;
		}
	}
}
