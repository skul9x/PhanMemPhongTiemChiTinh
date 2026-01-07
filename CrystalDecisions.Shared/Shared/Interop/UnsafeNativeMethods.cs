using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;

namespace CrystalDecisions.Shared.Interop
{
	// Token: 0x020000CD RID: 205
	internal class UnsafeNativeMethods
	{
		// Token: 0x060001FF RID: 511
		[DllImport("comdlg32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern bool GetOpenFileName([In] [Out] NativeMethodsWindows.OPENFILENAME_I fileName);

		// Token: 0x06000200 RID: 512
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern IntPtr GetFocus();

		// Token: 0x06000201 RID: 513
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern int GetWindowText(IntPtr hWnd, StringBuilder windowText, int textLength);

		// Token: 0x06000202 RID: 514
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern IntPtr SetFocus(IntPtr hWnd);

		// Token: 0x06000203 RID: 515
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern IntPtr GetParent(IntPtr hWnd);

		// Token: 0x06000204 RID: 516
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, ExactSpelling = true)]
		public static extern bool GetWindowRect(IntPtr hWnd, [In] [Out] ref NativeMethodsWindows.RECT windowRect);

		// Token: 0x06000205 RID: 517
		[DllImport("kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern IntPtr GetModuleHandle(string moduleName);

		// Token: 0x06000206 RID: 518
		[DllImport("user32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		public static extern IntPtr SetWindowLong(IntPtr hWnd, int index, IntPtr newLong);

		// Token: 0x06000207 RID: 519 RVA: 0x00008658 File Offset: 0x00007658
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
		[ReflectionPermission(SecurityAction.Assert, Unrestricted = true)]
		public static object PtrToStructure(IntPtr lparam, Type cls)
		{
			return Marshal.PtrToStructure(lparam, cls);
		}

		// Token: 0x020000CE RID: 206
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("00020401-0000-0000-C000-000000000046")]
		[ComImport]
		public interface ITypeInfo
		{
			// Token: 0x06000209 RID: 521
			[PreserveSig]
			int GetTypeAttr(ref IntPtr typeAttr);

			// Token: 0x0600020A RID: 522
			[PreserveSig]
			int GetTypeComp([MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeComp[] typeComp);

			// Token: 0x0600020B RID: 523
			[PreserveSig]
			int GetFuncDesc([MarshalAs(UnmanagedType.U4)] [In] int index, ref IntPtr funcDesc);

			// Token: 0x0600020C RID: 524
			[PreserveSig]
			int GetVarDesc([MarshalAs(UnmanagedType.U4)] [In] int index, ref IntPtr varDesc);

			// Token: 0x0600020D RID: 525
			[PreserveSig]
			int GetNames(int MemId, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] names, [MarshalAs(UnmanagedType.U4)] [In] int maxNames, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] numNames);

			// Token: 0x0600020E RID: 526
			[PreserveSig]
			int GetRefTypeOfImplType([MarshalAs(UnmanagedType.U4)] [In] int index, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] refType);

			// Token: 0x0600020F RID: 527
			[PreserveSig]
			int GetImplTypeFlags([MarshalAs(UnmanagedType.U4)] [In] int index, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] implTypeFlags);

			// Token: 0x06000210 RID: 528
			[PreserveSig]
			int GetIDsOfNames(IntPtr names, int numNames, IntPtr memId);

			// Token: 0x06000211 RID: 529
			[PreserveSig]
			int Invoke();

			// Token: 0x06000212 RID: 530
			[PreserveSig]
			int GetDocumentation(int memId, ref string name, ref string docString, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] helpContext, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] helpFile);

			// Token: 0x06000213 RID: 531
			[PreserveSig]
			int GetDllEntry(int MemId, NativeMethodsWindows.tagINVOKEKIND invokeKind, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] dllName, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] name, [MarshalAs(UnmanagedType.LPArray)] [Out] short[] ordinal);

			// Token: 0x06000214 RID: 532
			[PreserveSig]
			int GetRefTypeInfo(IntPtr refType, ref UnsafeNativeMethods.ITypeInfo typeInfo);

			// Token: 0x06000215 RID: 533
			[PreserveSig]
			int AddressOfMember();

			// Token: 0x06000216 RID: 534
			[PreserveSig]
			int CreateInstance([In] ref Guid riid, [MarshalAs(UnmanagedType.LPArray)] [Out] object[] ppvObj);

			// Token: 0x06000217 RID: 535
			[PreserveSig]
			int GetMops(int memId, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] mops);

			// Token: 0x06000218 RID: 536
			[PreserveSig]
			int GetContainingTypeLib([MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeLib[] typeLib, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] index);

			// Token: 0x06000219 RID: 537
			[PreserveSig]
			void ReleaseTypeAttr(IntPtr typeAttr);

			// Token: 0x0600021A RID: 538
			[PreserveSig]
			void ReleaseFuncDesc(IntPtr funcDesc);

			// Token: 0x0600021B RID: 539
			[PreserveSig]
			void ReleaseVarDesc(IntPtr varDesc);
		}

		// Token: 0x020000CF RID: 207
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("00020403-0000-0000-C000-000000000046")]
		[ComImport]
		public interface ITypeComp
		{
			// Token: 0x0600021C RID: 540
			void RemoteBind([MarshalAs(UnmanagedType.LPWStr)] [In] string name, [MarshalAs(UnmanagedType.U4)] [In] int hashVal, [MarshalAs(UnmanagedType.U2)] [In] short flags, [MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeInfo[] typeInfo, [MarshalAs(UnmanagedType.LPArray)] [Out] NativeMethodsWindows.tagDESCKIND[] descKind, [MarshalAs(UnmanagedType.LPArray)] [Out] NativeMethodsWindows.tagFUNCDESC[] funcDesc, [MarshalAs(UnmanagedType.LPArray)] [Out] NativeMethodsWindows.tagVARDESC[] varDesc, [MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeComp[] typeComp, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] reserved);

			// Token: 0x0600021D RID: 541
			void RemoteBindType([MarshalAs(UnmanagedType.LPWStr)] [In] string name, [MarshalAs(UnmanagedType.U4)] [In] int hashValue, [MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeInfo[] typeInfo);
		}

		// Token: 0x020000D0 RID: 208
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("00020402-0000-0000-C000-000000000046")]
		[ComImport]
		public interface ITypeLib
		{
			// Token: 0x0600021E RID: 542
			void RemoteGetTypeInfoCount([MarshalAs(UnmanagedType.LPArray)] [Out] int[] typeInfoCount);

			// Token: 0x0600021F RID: 543
			void GetTypeInfo([MarshalAs(UnmanagedType.U4)] [In] int index, [MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeInfo[] typeInfo);

			// Token: 0x06000220 RID: 544
			void GetTypeInfoType([MarshalAs(UnmanagedType.U4)] [In] int Index, [MarshalAs(UnmanagedType.LPArray)] [Out] NativeMethodsWindows.tagTYPEKIND[] typeKind);

			// Token: 0x06000221 RID: 545
			void GetTypeInfoOfGuid([In] ref Guid guid, [MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeInfo[] typeInfo);

			// Token: 0x06000222 RID: 546
			void RemoteGetLibAttr([MarshalAs(UnmanagedType.LPArray)] [Out] NativeMethodsWindows.tagTLIBATTR[] libAttr, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] reserved);

			// Token: 0x06000223 RID: 547
			void GetTypeComp([MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeComp[] typeComp);

			// Token: 0x06000224 RID: 548
			void RemoteGetDocumentation(int Index, [MarshalAs(UnmanagedType.U4)] [In] int flags, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] name, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] docString, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] helpContext, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] helpFile);

			// Token: 0x06000225 RID: 549
			void RemoteIsName([MarshalAs(UnmanagedType.LPWStr)] [In] string nameBuffer, [MarshalAs(UnmanagedType.U4)] [In] int hashValue, [MarshalAs(UnmanagedType.LPArray)] [Out] IntPtr[] name, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] libName);

			// Token: 0x06000226 RID: 550
			void RemoteFindName([MarshalAs(UnmanagedType.LPWStr)] [In] string nameBuffer, [MarshalAs(UnmanagedType.U4)] [In] int hashValue, [MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeInfo[] typeInfo, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] memIds, [MarshalAs(UnmanagedType.LPArray)] [In] [Out] short[] found, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] libName);

			// Token: 0x06000227 RID: 551
			void LocalReleaseTLibAttr();
		}

		// Token: 0x020000D1 RID: 209
		[SuppressUnmanagedCodeSecurity]
		[StructLayout(LayoutKind.Sequential)]
		public class OFNOTIFY
		{
			// Token: 0x04000BBC RID: 3004
			public IntPtr hdr_hwndFrom;

			// Token: 0x04000BBD RID: 3005
			public int hdr_idFrom;

			// Token: 0x04000BBE RID: 3006
			public int hdr_code;

			// Token: 0x04000BBF RID: 3007
			public IntPtr lpOFN;

			// Token: 0x04000BC0 RID: 3008
			public IntPtr pszFile;
		}
	}
}
