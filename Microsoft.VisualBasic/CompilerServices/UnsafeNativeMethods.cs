using System;
using System.ComponentModel;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security;

namespace Microsoft.VisualBasic.CompilerServices
{
	// Token: 0x020000B4 RID: 180
	[SuppressUnmanagedCodeSecurity]
	[ComVisible(false)]
	internal sealed class UnsafeNativeMethods
	{
		// Token: 0x06000619 RID: 1561
		[DllImport("kernel32", CharSet = CharSet.Ansi, ExactSpelling = true, SetLastError = true)]
		internal static extern int LCMapStringA(int Locale, int dwMapFlags, [MarshalAs(UnmanagedType.LPArray)] byte[] lpSrcStr, int cchSrc, [MarshalAs(UnmanagedType.LPArray)] byte[] lpDestStr, int cchDest);

		// Token: 0x0600061A RID: 1562
		[DllImport("kernel32", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern int LCMapString(int Locale, int dwMapFlags, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpSrcStr, int cchSrc, [MarshalAs(UnmanagedType.VBByRefStr)] ref string lpDestStr, int cchDest);

		// Token: 0x0600061B RID: 1563
		[DllImport("oleaut32", CharSet = CharSet.Unicode)]
		internal static extern int VarParseNumFromStr([MarshalAs(UnmanagedType.LPWStr)] [In] string str, int lcid, int dwFlags, [MarshalAs(UnmanagedType.LPArray)] byte[] numprsPtr, [MarshalAs(UnmanagedType.LPArray)] byte[] digits);

		// Token: 0x0600061C RID: 1564
		[DllImport("oleaut32", CharSet = CharSet.Unicode, PreserveSig = false)]
		internal static extern object VarNumFromParseNum([MarshalAs(UnmanagedType.LPArray)] byte[] numprsPtr, [MarshalAs(UnmanagedType.LPArray)] byte[] DigitArray, int dwVtBits);

		// Token: 0x0600061D RID: 1565
		[DllImport("oleaut32", CharSet = CharSet.Unicode, PreserveSig = false)]
		internal static extern void VariantChangeType(out object dest, [In] ref object Src, short wFlags, short vt);

		// Token: 0x0600061E RID: 1566
		[DllImport("user32", CharSet = CharSet.Unicode)]
		internal static extern int MessageBeep(int uType);

		// Token: 0x0600061F RID: 1567
		[DllImport("kernel32", CharSet = CharSet.Unicode, SetLastError = true)]
		internal static extern int SetLocalTime(NativeTypes.SystemTime systime);

		// Token: 0x06000620 RID: 1568
		[DllImport("kernel32", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true, ThrowOnUnmappableChar = true)]
		internal static extern int MoveFile([MarshalAs(UnmanagedType.LPTStr)] [In] string lpExistingFileName, [MarshalAs(UnmanagedType.LPTStr)] [In] string lpNewFileName);

		// Token: 0x06000621 RID: 1569
		[DllImport("kernel32", CharSet = CharSet.Unicode)]
		internal static extern int GetLogicalDrives();

		// Token: 0x06000622 RID: 1570
		[DllImport("Kernel32", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern IntPtr CreateFileMapping(HandleRef hFile, [MarshalAs(UnmanagedType.LPStruct)] NativeTypes.SECURITY_ATTRIBUTES lpAttributes, int flProtect, int dwMaxSizeHi, int dwMaxSizeLow, string lpName);

		// Token: 0x06000623 RID: 1571
		[DllImport("Kernel32", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern IntPtr OpenFileMapping(int dwDesiredAccess, [MarshalAs(UnmanagedType.Bool)] bool bInheritHandle, string lpName);

		// Token: 0x06000624 RID: 1572
		[DllImport("Kernel32", CharSet = CharSet.Auto, SetLastError = true)]
		internal static extern IntPtr MapViewOfFile(HandleRef hFileMapping, int dwDesiredAccess, int dwFileOffsetHigh, int dwFileOffsetLow, int dwNumberOfBytesToMap);

		// Token: 0x06000625 RID: 1573
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
		[DllImport("Kernel32", CharSet = CharSet.Auto, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool UnmapViewOfFile(HandleRef pvBaseAddress);

		// Token: 0x06000626 RID: 1574
		[DllImport("User32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
		internal static extern short GetKeyState(int KeyCode);

		// Token: 0x06000627 RID: 1575
		[DllImport("kernel32", ExactSpelling = true, SetLastError = true)]
		internal static extern IntPtr LocalFree(IntPtr LocalHandle);

		// Token: 0x06000628 RID: 1576
		[DllImport("Kernel32.dll", BestFitMapping = false, CharSet = CharSet.Auto, SetLastError = true)]
		[return: MarshalAs(UnmanagedType.Bool)]
		internal static extern bool GetDiskFreeSpaceEx(string Directory, ref long UserSpaceFree, ref long TotalUserSpace, ref long TotalFreeSpace);

		// Token: 0x06000629 RID: 1577 RVA: 0x00030F04 File Offset: 0x0002FF04
		private UnsafeNativeMethods()
		{
		}

		// Token: 0x04000489 RID: 1161
		public const int MEMBERID_NIL = 0;

		// Token: 0x0400048A RID: 1162
		public const int LCID_US_ENGLISH = 1033;

		// Token: 0x020000B5 RID: 181
		[EditorBrowsable(EditorBrowsableState.Never)]
		public enum tagSYSKIND
		{
			// Token: 0x0400048C RID: 1164
			SYS_WIN16,
			// Token: 0x0400048D RID: 1165
			SYS_MAC = 2
		}

		// Token: 0x020000B6 RID: 182
		[EditorBrowsable(EditorBrowsableState.Never)]
		public struct tagTLIBATTR
		{
			// Token: 0x0400048E RID: 1166
			public Guid guid;

			// Token: 0x0400048F RID: 1167
			public int lcid;

			// Token: 0x04000490 RID: 1168
			public UnsafeNativeMethods.tagSYSKIND syskind;

			// Token: 0x04000491 RID: 1169
			[MarshalAs(UnmanagedType.U2)]
			public short wMajorVerNum;

			// Token: 0x04000492 RID: 1170
			[MarshalAs(UnmanagedType.U2)]
			public short wMinorVerNum;

			// Token: 0x04000493 RID: 1171
			[MarshalAs(UnmanagedType.U2)]
			public short wLibFlags;
		}

		// Token: 0x020000B7 RID: 183
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("00020403-0000-0000-C000-000000000046")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[ComImport]
		public interface ITypeComp
		{
			// Token: 0x0600062A RID: 1578
			[Obsolete("Bad signature. Fix and verify signature before use.", true)]
			void RemoteBind([MarshalAs(UnmanagedType.LPWStr)] [In] string szName, [MarshalAs(UnmanagedType.U4)] [In] int lHashVal, [MarshalAs(UnmanagedType.U2)] [In] short wFlags, [MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeInfo[] ppTInfo, [MarshalAs(UnmanagedType.LPArray)] [Out] System.Runtime.InteropServices.ComTypes.DESCKIND[] pDescKind, [MarshalAs(UnmanagedType.LPArray)] [Out] System.Runtime.InteropServices.ComTypes.FUNCDESC[] ppFuncDesc, [MarshalAs(UnmanagedType.LPArray)] [Out] System.Runtime.InteropServices.ComTypes.VARDESC[] ppVarDesc, [MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeComp[] ppTypeComp, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] pDummy);

			// Token: 0x0600062B RID: 1579
			void RemoteBindType([MarshalAs(UnmanagedType.LPWStr)] [In] string szName, [MarshalAs(UnmanagedType.U4)] [In] int lHashVal, [MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeInfo[] ppTInfo);
		}

		// Token: 0x020000B8 RID: 184
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Guid("00020400-0000-0000-C000-000000000046")]
		[ComImport]
		public interface IDispatch
		{
			// Token: 0x0600062C RID: 1580
			[Obsolete("Bad signature. Fix and verify signature before use.", true)]
			[PreserveSig]
			int GetTypeInfoCount();

			// Token: 0x0600062D RID: 1581
			[PreserveSig]
			int GetTypeInfo([In] int index, [In] int lcid, [MarshalAs(UnmanagedType.Interface)] out UnsafeNativeMethods.ITypeInfo pTypeInfo);

			// Token: 0x0600062E RID: 1582
			[PreserveSig]
			int GetIDsOfNames();

			// Token: 0x0600062F RID: 1583
			[PreserveSig]
			int Invoke();
		}

		// Token: 0x020000B9 RID: 185
		[EditorBrowsable(EditorBrowsableState.Never)]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("00020401-0000-0000-C000-000000000046")]
		[ComImport]
		public interface ITypeInfo
		{
			// Token: 0x06000630 RID: 1584
			[PreserveSig]
			int GetTypeAttr(out IntPtr pTypeAttr);

			// Token: 0x06000631 RID: 1585
			[PreserveSig]
			int GetTypeComp(out UnsafeNativeMethods.ITypeComp pTComp);

			// Token: 0x06000632 RID: 1586
			[PreserveSig]
			int GetFuncDesc([MarshalAs(UnmanagedType.U4)] [In] int index, out IntPtr pFuncDesc);

			// Token: 0x06000633 RID: 1587
			[PreserveSig]
			int GetVarDesc([MarshalAs(UnmanagedType.U4)] [In] int index, out IntPtr pVarDesc);

			// Token: 0x06000634 RID: 1588
			[PreserveSig]
			int GetNames([In] int memid, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] rgBstrNames, [MarshalAs(UnmanagedType.U4)] [In] int cMaxNames, [MarshalAs(UnmanagedType.U4)] out int cNames);

			// Token: 0x06000635 RID: 1589
			[Obsolete("Bad signature, second param type should be Byref. Fix and verify signature before use.", true)]
			[PreserveSig]
			int GetRefTypeOfImplType([MarshalAs(UnmanagedType.U4)] [In] int index, out int pRefType);

			// Token: 0x06000636 RID: 1590
			[Obsolete("Bad signature, second param type should be Byref. Fix and verify signature before use.", true)]
			[PreserveSig]
			int GetImplTypeFlags([MarshalAs(UnmanagedType.U4)] [In] int index, [Out] int pImplTypeFlags);

			// Token: 0x06000637 RID: 1591
			[PreserveSig]
			int GetIDsOfNames([In] IntPtr rgszNames, [MarshalAs(UnmanagedType.U4)] [In] int cNames, out IntPtr pMemId);

			// Token: 0x06000638 RID: 1592
			[Obsolete("Bad signature. Fix and verify signature before use.", true)]
			[PreserveSig]
			int Invoke();

			// Token: 0x06000639 RID: 1593
			[PreserveSig]
			int GetDocumentation([In] int memid, [MarshalAs(UnmanagedType.BStr)] out string pBstrName, [MarshalAs(UnmanagedType.BStr)] out string pBstrDocString, [MarshalAs(UnmanagedType.U4)] out int pdwHelpContext, [MarshalAs(UnmanagedType.BStr)] out string pBstrHelpFile);

			// Token: 0x0600063A RID: 1594
			[Obsolete("Bad signature. Fix and verify signature before use.", true)]
			[PreserveSig]
			int GetDllEntry([In] int memid, [In] System.Runtime.InteropServices.ComTypes.INVOKEKIND invkind, [MarshalAs(UnmanagedType.BStr)] [Out] string pBstrDllName, [MarshalAs(UnmanagedType.BStr)] [Out] string pBstrName, [MarshalAs(UnmanagedType.U2)] [Out] short pwOrdinal);

			// Token: 0x0600063B RID: 1595
			[PreserveSig]
			int GetRefTypeInfo([In] IntPtr hreftype, out UnsafeNativeMethods.ITypeInfo pTypeInfo);

			// Token: 0x0600063C RID: 1596
			[Obsolete("Bad signature. Fix and verify signature before use.", true)]
			[PreserveSig]
			int AddressOfMember();

			// Token: 0x0600063D RID: 1597
			[Obsolete("Bad signature. Fix and verify signature before use.", true)]
			[PreserveSig]
			int CreateInstance([In] ref IntPtr pUnkOuter, [In] ref Guid riid, [MarshalAs(UnmanagedType.IUnknown)] [Out] object ppvObj);

			// Token: 0x0600063E RID: 1598
			[Obsolete("Bad signature. Fix and verify signature before use.", true)]
			[PreserveSig]
			int GetMops([In] int memid, [MarshalAs(UnmanagedType.BStr)] [Out] string pBstrMops);

			// Token: 0x0600063F RID: 1599
			[PreserveSig]
			int GetContainingTypeLib([MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeLib[] ppTLib, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] pIndex);

			// Token: 0x06000640 RID: 1600
			[PreserveSig]
			void ReleaseTypeAttr(IntPtr typeAttr);

			// Token: 0x06000641 RID: 1601
			[PreserveSig]
			void ReleaseFuncDesc(IntPtr funcDesc);

			// Token: 0x06000642 RID: 1602
			[PreserveSig]
			void ReleaseVarDesc(IntPtr varDesc);
		}

		// Token: 0x020000BA RID: 186
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Guid("B196B283-BAB4-101A-B69C-00AA00341D07")]
		[ComImport]
		public interface IProvideClassInfo
		{
			// Token: 0x06000643 RID: 1603
			[return: MarshalAs(UnmanagedType.Interface)]
			UnsafeNativeMethods.ITypeInfo GetClassInfo();
		}

		// Token: 0x020000BB RID: 187
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Guid("00020402-0000-0000-C000-000000000046")]
		[ComImport]
		public interface ITypeLib
		{
			// Token: 0x06000644 RID: 1604
			[Obsolete("Bad signature. Fix and verify signature before use.", true)]
			void RemoteGetTypeInfoCount([MarshalAs(UnmanagedType.LPArray)] [Out] int[] pcTInfo);

			// Token: 0x06000645 RID: 1605
			void GetTypeInfo([MarshalAs(UnmanagedType.U4)] [In] int index, [MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeInfo[] ppTInfo);

			// Token: 0x06000646 RID: 1606
			void GetTypeInfoType([MarshalAs(UnmanagedType.U4)] [In] int index, [MarshalAs(UnmanagedType.LPArray)] [Out] System.Runtime.InteropServices.ComTypes.TYPEKIND[] pTKind);

			// Token: 0x06000647 RID: 1607
			void GetTypeInfoOfGuid([In] ref Guid guid, [MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeInfo[] ppTInfo);

			// Token: 0x06000648 RID: 1608
			[Obsolete("Bad signature. Fix and verify signature before use.", true)]
			void RemoteGetLibAttr([MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.tagTLIBATTR[] ppTLibAttr, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] pDummy);

			// Token: 0x06000649 RID: 1609
			void GetTypeComp([MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeComp[] ppTComp);

			// Token: 0x0600064A RID: 1610
			[Obsolete("Bad signature. Fix and verify signature before use.", true)]
			void RemoteGetDocumentation(int index, [MarshalAs(UnmanagedType.U4)] [In] int refPtrFlags, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] pBstrName, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] pBstrDocString, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] pdwHelpContext, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] pBstrHelpFile);

			// Token: 0x0600064B RID: 1611
			[Obsolete("Bad signature. Fix and verify signature before use.", true)]
			void RemoteIsName([MarshalAs(UnmanagedType.LPWStr)] [In] string szNameBuf, [MarshalAs(UnmanagedType.U4)] [In] int lHashVal, [MarshalAs(UnmanagedType.LPArray)] [Out] IntPtr[] pfName, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] pBstrLibName);

			// Token: 0x0600064C RID: 1612
			[Obsolete("Bad signature. Fix and verify signature before use.", true)]
			void RemoteFindName([MarshalAs(UnmanagedType.LPWStr)] [In] string szNameBuf, [MarshalAs(UnmanagedType.U4)] [In] int lHashVal, [MarshalAs(UnmanagedType.LPArray)] [Out] UnsafeNativeMethods.ITypeInfo[] ppTInfo, [MarshalAs(UnmanagedType.LPArray)] [Out] int[] rgMemId, [MarshalAs(UnmanagedType.LPArray)] [In] [Out] short[] pcFound, [MarshalAs(UnmanagedType.LPArray)] [Out] string[] pBstrLibName);

			// Token: 0x0600064D RID: 1613
			[Obsolete("Bad signature. Fix and verify signature before use.", true)]
			void LocalReleaseTLibAttr();
		}
	}
}
