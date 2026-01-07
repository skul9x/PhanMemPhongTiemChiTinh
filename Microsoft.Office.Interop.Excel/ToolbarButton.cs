using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000232 RID: 562
	[Guid("0002085E-0000-0000-C000-000000000046")]
	[TypeLibType(4112)]
	[InterfaceType(2)]
	[ComImport]
	public interface ToolbarButton
	{
		// Token: 0x17001376 RID: 4982
		// (get) Token: 0x06002728 RID: 10024
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001377 RID: 4983
		// (get) Token: 0x06002729 RID: 10025
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001378 RID: 4984
		// (get) Token: 0x0600272A RID: 10026
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001379 RID: 4985
		// (get) Token: 0x0600272B RID: 10027
		[DispId(553)]
		bool BuiltIn { [DispId(553)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700137A RID: 4986
		// (get) Token: 0x0600272C RID: 10028
		// (set) Token: 0x0600272D RID: 10029
		[DispId(554)]
		bool BuiltInFace { [DispId(554)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(554)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600272E RID: 10030
		[DispId(551)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Copy([MarshalAs(UnmanagedType.Interface)] [In] Toolbar Toolbar, [In] int Before);

		// Token: 0x0600272F RID: 10031
		[DispId(966)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void CopyFace();

		// Token: 0x06002730 RID: 10032
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x06002731 RID: 10033
		[DispId(562)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Edit();

		// Token: 0x1700137B RID: 4987
		// (get) Token: 0x06002732 RID: 10034
		// (set) Token: 0x06002733 RID: 10035
		[DispId(600)]
		bool Enabled { [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(600)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700137C RID: 4988
		// (get) Token: 0x06002734 RID: 10036
		// (set) Token: 0x06002735 RID: 10037
		[DispId(355)]
		int HelpContextID { [DispId(355)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(355)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700137D RID: 4989
		// (get) Token: 0x06002736 RID: 10038
		// (set) Token: 0x06002737 RID: 10039
		[DispId(360)]
		string HelpFile { [DispId(360)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(360)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700137E RID: 4990
		// (get) Token: 0x06002738 RID: 10040
		[DispId(570)]
		int ID { [DispId(570)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700137F RID: 4991
		// (get) Token: 0x06002739 RID: 10041
		[DispId(561)]
		bool IsGap { [DispId(561)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600273A RID: 10042
		[DispId(637)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Move([MarshalAs(UnmanagedType.Interface)] [In] Toolbar Toolbar, [In] int Before);

		// Token: 0x17001380 RID: 4992
		// (get) Token: 0x0600273B RID: 10043
		// (set) Token: 0x0600273C RID: 10044
		[DispId(110)]
		string Name { [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(110)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001381 RID: 4993
		// (get) Token: 0x0600273D RID: 10045
		// (set) Token: 0x0600273E RID: 10046
		[DispId(596)]
		string OnAction { [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(596)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x0600273F RID: 10047
		[DispId(967)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void PasteFace();

		// Token: 0x17001382 RID: 4994
		// (get) Token: 0x06002740 RID: 10048
		// (set) Token: 0x06002741 RID: 10049
		[DispId(560)]
		bool Pushed { [DispId(560)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(560)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002742 RID: 10050
		[DispId(555)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Reset();

		// Token: 0x17001383 RID: 4995
		// (get) Token: 0x06002743 RID: 10051
		// (set) Token: 0x06002744 RID: 10052
		[DispId(386)]
		string StatusBar { [DispId(386)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(386)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001384 RID: 4996
		// (get) Token: 0x06002745 RID: 10053
		// (set) Token: 0x06002746 RID: 10054
		[DispId(122)]
		int Width { [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(122)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
