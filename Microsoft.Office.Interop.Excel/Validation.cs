using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x02000294 RID: 660
	[TypeLibType(4096)]
	[InterfaceType(2)]
	[Guid("0002442F-0000-0000-C000-000000000046")]
	[ComImport]
	public interface Validation
	{
		// Token: 0x17001B09 RID: 6921
		// (get) Token: 0x06003728 RID: 14120
		[DispId(148)]
		Application Application { [DispId(148)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001B0A RID: 6922
		// (get) Token: 0x06003729 RID: 14121
		[DispId(149)]
		XlCreator Creator { [DispId(149)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B0B RID: 6923
		// (get) Token: 0x0600372A RID: 14122
		[DispId(150)]
		object Parent { [DispId(150)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x0600372B RID: 14123
		[DispId(181)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Add([In] XlDVType Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlertStyle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Operator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula2);

		// Token: 0x17001B0C RID: 6924
		// (get) Token: 0x0600372C RID: 14124
		[DispId(1605)]
		int AlertStyle { [DispId(1605)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B0D RID: 6925
		// (get) Token: 0x0600372D RID: 14125
		// (set) Token: 0x0600372E RID: 14126
		[DispId(1606)]
		bool IgnoreBlank { [DispId(1606)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1606)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B0E RID: 6926
		// (get) Token: 0x0600372F RID: 14127
		// (set) Token: 0x06003730 RID: 14128
		[DispId(1607)]
		int IMEMode { [DispId(1607)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1607)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B0F RID: 6927
		// (get) Token: 0x06003731 RID: 14129
		// (set) Token: 0x06003732 RID: 14130
		[DispId(1608)]
		bool InCellDropdown { [DispId(1608)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1608)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06003733 RID: 14131
		[DispId(117)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Delete();

		// Token: 0x17001B10 RID: 6928
		// (get) Token: 0x06003734 RID: 14132
		// (set) Token: 0x06003735 RID: 14133
		[DispId(1609)]
		string ErrorMessage { [DispId(1609)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1609)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001B11 RID: 6929
		// (get) Token: 0x06003736 RID: 14134
		// (set) Token: 0x06003737 RID: 14135
		[DispId(1610)]
		string ErrorTitle { [DispId(1610)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001B12 RID: 6930
		// (get) Token: 0x06003738 RID: 14136
		// (set) Token: 0x06003739 RID: 14137
		[DispId(1611)]
		string InputMessage { [DispId(1611)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1611)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001B13 RID: 6931
		// (get) Token: 0x0600373A RID: 14138
		// (set) Token: 0x0600373B RID: 14139
		[DispId(1612)]
		string InputTitle { [DispId(1612)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1612)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17001B14 RID: 6932
		// (get) Token: 0x0600373C RID: 14140
		[DispId(1579)]
		string Formula1 { [DispId(1579)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17001B15 RID: 6933
		// (get) Token: 0x0600373D RID: 14141
		[DispId(1580)]
		string Formula2 { [DispId(1580)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x0600373E RID: 14142
		[DispId(1581)]
		[MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)]
		void Modify([MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Type, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object AlertStyle, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Operator, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] object Formula2);

		// Token: 0x17001B16 RID: 6934
		// (get) Token: 0x0600373F RID: 14143
		[DispId(797)]
		int Operator { [DispId(797)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B17 RID: 6935
		// (get) Token: 0x06003740 RID: 14144
		// (set) Token: 0x06003741 RID: 14145
		[DispId(1613)]
		bool ShowError { [DispId(1613)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1613)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B18 RID: 6936
		// (get) Token: 0x06003742 RID: 14146
		// (set) Token: 0x06003743 RID: 14147
		[DispId(1614)]
		bool ShowInput { [DispId(1614)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; [DispId(1614)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001B19 RID: 6937
		// (get) Token: 0x06003744 RID: 14148
		[DispId(108)]
		int Type { [DispId(108)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001B1A RID: 6938
		// (get) Token: 0x06003745 RID: 14149
		[DispId(6)]
		bool Value { [DispId(6)] [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall)] get; }
	}
}
