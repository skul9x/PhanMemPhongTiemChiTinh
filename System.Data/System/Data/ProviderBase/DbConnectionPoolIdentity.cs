using System;
using System.Data.Common;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C8 RID: 712
	[Serializable]
	internal sealed class DbConnectionPoolIdentity
	{
		// Token: 0x06002B04 RID: 11012 RVA: 0x0011A97C File Offset: 0x00119D7C
		private DbConnectionPoolIdentity(string sidString, bool isRestricted, bool isNetwork)
		{
			this._sidString = sidString;
			this._isRestricted = isRestricted;
			this._isNetwork = isNetwork;
			this._hashCode = ((sidString == null) ? 0 : sidString.GetHashCode());
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06002B05 RID: 11013 RVA: 0x0011A9B8 File Offset: 0x00119DB8
		internal bool IsRestricted
		{
			get
			{
				return this._isRestricted;
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06002B06 RID: 11014 RVA: 0x0011A9CC File Offset: 0x00119DCC
		internal bool IsNetwork
		{
			get
			{
				return this._isNetwork;
			}
		}

		// Token: 0x06002B07 RID: 11015 RVA: 0x0011A9E0 File Offset: 0x00119DE0
		private static byte[] CreateWellKnownSid(WellKnownSidType sidType)
		{
			uint maxBinaryLength = (uint)SecurityIdentifier.MaxBinaryLength;
			byte[] array = new byte[maxBinaryLength];
			if (UnsafeNativeMethods.CreateWellKnownSid((int)sidType, null, array, ref maxBinaryLength) == 0)
			{
				DbConnectionPoolIdentity.IntegratedSecurityError(5);
			}
			return array;
		}

		// Token: 0x06002B08 RID: 11016 RVA: 0x0011AA10 File Offset: 0x00119E10
		public override bool Equals(object value)
		{
			bool flag = this == DbConnectionPoolIdentity.NoIdentity || this == value;
			if (!flag && value != null)
			{
				DbConnectionPoolIdentity dbConnectionPoolIdentity = (DbConnectionPoolIdentity)value;
				flag = (this._sidString == dbConnectionPoolIdentity._sidString && this._isRestricted == dbConnectionPoolIdentity._isRestricted && this._isNetwork == dbConnectionPoolIdentity._isNetwork);
			}
			return flag;
		}

		// Token: 0x06002B09 RID: 11017 RVA: 0x0011AA70 File Offset: 0x00119E70
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlPrincipal)]
		internal static WindowsIdentity GetCurrentWindowsIdentity()
		{
			return WindowsIdentity.GetCurrent();
		}

		// Token: 0x06002B0A RID: 11018 RVA: 0x0011AA84 File Offset: 0x00119E84
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
		private static IntPtr GetWindowsIdentityToken(WindowsIdentity identity)
		{
			return identity.Token;
		}

		// Token: 0x06002B0B RID: 11019 RVA: 0x0011AA98 File Offset: 0x00119E98
		internal static DbConnectionPoolIdentity GetCurrent()
		{
			if (!ADP.IsWindowsNT)
			{
				return DbConnectionPoolIdentity.NoIdentity;
			}
			WindowsIdentity currentWindowsIdentity = DbConnectionPoolIdentity.GetCurrentWindowsIdentity();
			IntPtr windowsIdentityToken = DbConnectionPoolIdentity.GetWindowsIdentityToken(currentWindowsIdentity);
			uint num = 2048U;
			uint num2 = 0U;
			IntPtr intPtr = IntPtr.Zero;
			IntPtr zero = IntPtr.Zero;
			bool flag = Win32NativeMethods.IsTokenRestrictedWrapper(windowsIdentityToken);
			DbConnectionPoolIdentity dbConnectionPoolIdentity = null;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				bool flag2;
				if (!UnsafeNativeMethods.CheckTokenMembership(windowsIdentityToken, DbConnectionPoolIdentity.NetworkSid, out flag2))
				{
					DbConnectionPoolIdentity.IntegratedSecurityError(1);
				}
				RuntimeHelpers.PrepareConstrainedRegions();
				try
				{
				}
				finally
				{
					intPtr = SafeNativeMethods.LocalAlloc(0, (IntPtr)((long)((ulong)num)));
				}
				if (IntPtr.Zero == intPtr)
				{
					throw new OutOfMemoryException();
				}
				if (!UnsafeNativeMethods.GetTokenInformation(windowsIdentityToken, 1U, intPtr, num, ref num2))
				{
					if (num2 > num)
					{
						num = num2;
						RuntimeHelpers.PrepareConstrainedRegions();
						try
						{
						}
						finally
						{
							SafeNativeMethods.LocalFree(intPtr);
							intPtr = IntPtr.Zero;
							intPtr = SafeNativeMethods.LocalAlloc(0, (IntPtr)((long)((ulong)num)));
						}
						if (IntPtr.Zero == intPtr)
						{
							throw new OutOfMemoryException();
						}
						if (!UnsafeNativeMethods.GetTokenInformation(windowsIdentityToken, 1U, intPtr, num, ref num2))
						{
							DbConnectionPoolIdentity.IntegratedSecurityError(2);
						}
					}
					else
					{
						DbConnectionPoolIdentity.IntegratedSecurityError(3);
					}
				}
				currentWindowsIdentity.Dispose();
				IntPtr sid = Marshal.ReadIntPtr(intPtr, 0);
				if (!UnsafeNativeMethods.ConvertSidToStringSidW(sid, out zero))
				{
					DbConnectionPoolIdentity.IntegratedSecurityError(4);
				}
				if (IntPtr.Zero == zero)
				{
					throw ADP.InternalError(ADP.InternalErrorCode.ConvertSidToStringSidWReturnedNull);
				}
				string text = Marshal.PtrToStringUni(zero);
				DbConnectionPoolIdentity lastIdentity = DbConnectionPoolIdentity._lastIdentity;
				if (lastIdentity != null && lastIdentity._sidString == text && lastIdentity._isRestricted == flag && lastIdentity._isNetwork == flag2)
				{
					dbConnectionPoolIdentity = lastIdentity;
				}
				else
				{
					dbConnectionPoolIdentity = new DbConnectionPoolIdentity(text, flag, flag2);
				}
			}
			finally
			{
				if (IntPtr.Zero != intPtr)
				{
					SafeNativeMethods.LocalFree(intPtr);
					intPtr = IntPtr.Zero;
				}
				if (IntPtr.Zero != zero)
				{
					SafeNativeMethods.LocalFree(zero);
					zero = IntPtr.Zero;
				}
			}
			DbConnectionPoolIdentity._lastIdentity = dbConnectionPoolIdentity;
			return dbConnectionPoolIdentity;
		}

		// Token: 0x06002B0C RID: 11020 RVA: 0x0011AC98 File Offset: 0x0011A098
		public override int GetHashCode()
		{
			return this._hashCode;
		}

		// Token: 0x06002B0D RID: 11021 RVA: 0x0011ACAC File Offset: 0x0011A0AC
		private static void IntegratedSecurityError(int caller)
		{
			int hrforLastWin32Error = Marshal.GetHRForLastWin32Error();
			if (1 != caller || -2147023587 != hrforLastWin32Error)
			{
				Marshal.ThrowExceptionForHR(hrforLastWin32Error);
			}
		}

		// Token: 0x04001B7B RID: 7035
		private const int E_NotImpersonationToken = -2147023587;

		// Token: 0x04001B7C RID: 7036
		private const int Win32_CheckTokenMembership = 1;

		// Token: 0x04001B7D RID: 7037
		private const int Win32_GetTokenInformation_1 = 2;

		// Token: 0x04001B7E RID: 7038
		private const int Win32_GetTokenInformation_2 = 3;

		// Token: 0x04001B7F RID: 7039
		private const int Win32_ConvertSidToStringSidW = 4;

		// Token: 0x04001B80 RID: 7040
		private const int Win32_CreateWellKnownSid = 5;

		// Token: 0x04001B81 RID: 7041
		public static readonly DbConnectionPoolIdentity NoIdentity = new DbConnectionPoolIdentity(string.Empty, false, true);

		// Token: 0x04001B82 RID: 7042
		private static readonly byte[] NetworkSid = ADP.IsWindowsNT ? DbConnectionPoolIdentity.CreateWellKnownSid(WellKnownSidType.NetworkSid) : null;

		// Token: 0x04001B83 RID: 7043
		private static DbConnectionPoolIdentity _lastIdentity = null;

		// Token: 0x04001B84 RID: 7044
		private readonly string _sidString;

		// Token: 0x04001B85 RID: 7045
		private readonly bool _isRestricted;

		// Token: 0x04001B86 RID: 7046
		private readonly bool _isNetwork;

		// Token: 0x04001B87 RID: 7047
		private readonly int _hashCode;
	}
}
