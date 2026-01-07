using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020001FA RID: 506
	internal abstract class SafeFreeCredentials : SafeHandle
	{
		// Token: 0x06001319 RID: 4889 RVA: 0x00064613 File Offset: 0x00062813
		protected SafeFreeCredentials() : base(IntPtr.Zero, true)
		{
			this._handle = default(SSPIHandle);
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x0600131A RID: 4890 RVA: 0x0006462D File Offset: 0x0006282D
		public override bool IsInvalid
		{
			get
			{
				return base.IsClosed || this._handle.IsZero;
			}
		}

		// Token: 0x0600131B RID: 4891 RVA: 0x00064644 File Offset: 0x00062844
		public static int AcquireCredentialsHandle(SecurDll dll, string package, CredentialUse intent, ref AuthIdentity authdata, out SafeFreeCredentials outCredential)
		{
			int num = -1;
			if (dll == SecurDll.SECURITY)
			{
				outCredential = new SafeFreeCredential_SECURITY();
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					goto IL_52;
				}
				finally
				{
					long num2;
					num = UnsafeNclNativeMethods.SafeNetHandles_SECURITY.AcquireCredentialsHandleW(null, package, (int)intent, null, ref authdata, null, null, ref outCredential._handle, out num2);
				}
				goto IL_2F;
				IL_52:
				if (num != 0)
				{
					outCredential.SetHandleAsInvalid();
				}
				return num;
			}
			IL_2F:
			throw new ArgumentException(SR.GetString("net_invalid_enum", new object[]
			{
				"SecurDll"
			}), "Dll");
		}

		// Token: 0x0600131C RID: 4892 RVA: 0x000646C0 File Offset: 0x000628C0
		public static int AcquireDefaultCredential(SecurDll dll, string package, CredentialUse intent, out SafeFreeCredentials outCredential)
		{
			int num = -1;
			if (dll == SecurDll.SECURITY)
			{
				outCredential = new SafeFreeCredential_SECURITY();
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					goto IL_54;
				}
				finally
				{
					long num2;
					num = UnsafeNclNativeMethods.SafeNetHandles_SECURITY.AcquireCredentialsHandleW(null, package, (int)intent, null, IntPtr.Zero, null, null, ref outCredential._handle, out num2);
				}
				goto IL_31;
				IL_54:
				if (num != 0)
				{
					outCredential.SetHandleAsInvalid();
				}
				return num;
			}
			IL_31:
			throw new ArgumentException(SR.GetString("net_invalid_enum", new object[]
			{
				"SecurDll"
			}), "Dll");
		}

		// Token: 0x0600131D RID: 4893 RVA: 0x0006473C File Offset: 0x0006293C
		public static int AcquireCredentialsHandle(string package, CredentialUse intent, ref SafeSspiAuthDataHandle authdata, out SafeFreeCredentials outCredential)
		{
			int num = -1;
			outCredential = new SafeFreeCredential_SECURITY();
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
			}
			finally
			{
				long num2;
				num = UnsafeNclNativeMethods.SafeNetHandles_SECURITY.AcquireCredentialsHandleW(null, package, (int)intent, null, authdata, null, null, ref outCredential._handle, out num2);
			}
			if (num != 0)
			{
				outCredential.SetHandleAsInvalid();
			}
			return num;
		}

		// Token: 0x0600131E RID: 4894 RVA: 0x00064790 File Offset: 0x00062990
		public unsafe static int AcquireCredentialsHandle(SecurDll dll, string package, CredentialUse intent, ref SecureCredential authdata, out SafeFreeCredentials outCredential)
		{
			int num = -1;
			IntPtr certContextArray = authdata.certContextArray;
			try
			{
				IntPtr certContextArray2 = new IntPtr((void*)(&certContextArray));
				if (certContextArray != IntPtr.Zero)
				{
					authdata.certContextArray = certContextArray2;
				}
				if (dll == SecurDll.SECURITY)
				{
					outCredential = new SafeFreeCredential_SECURITY();
					RuntimeHelpers.PrepareConstrainedRegions();
					try
					{
						goto IL_7F;
					}
					finally
					{
						long num2;
						num = UnsafeNclNativeMethods.SafeNetHandles_SECURITY.AcquireCredentialsHandleW(null, package, (int)intent, null, ref authdata, null, null, ref outCredential._handle, out num2);
					}
				}
				throw new ArgumentException(SR.GetString("net_invalid_enum", new object[]
				{
					"SecurDll"
				}), "Dll");
			}
			finally
			{
				authdata.certContextArray = certContextArray;
			}
			IL_7F:
			if (num != 0)
			{
				outCredential.SetHandleAsInvalid();
			}
			return num;
		}

		// Token: 0x0600131F RID: 4895 RVA: 0x00064844 File Offset: 0x00062A44
		public static int AcquireCredentialsHandle(SecurDll dll, string package, CredentialUse intent, ref SecureCredential2 authdata, out SafeFreeCredentials outCredential)
		{
			int num = -1;
			if (dll == SecurDll.SECURITY)
			{
				outCredential = new SafeFreeCredential_SECURITY();
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
					goto IL_52;
				}
				finally
				{
					long num2;
					num = UnsafeNclNativeMethods.SafeNetHandles_SECURITY.AcquireCredentialsHandleW(null, package, (int)intent, null, ref authdata, null, null, ref outCredential._handle, out num2);
				}
				goto IL_2F;
				IL_52:
				if (num != 0)
				{
					outCredential.SetHandleAsInvalid();
				}
				return num;
			}
			IL_2F:
			throw new ArgumentException(SR.GetString("net_invalid_enum", new object[]
			{
				"SecurDll"
			}), "Dll");
		}

		// Token: 0x04001539 RID: 5433
		internal SSPIHandle _handle;
	}
}
