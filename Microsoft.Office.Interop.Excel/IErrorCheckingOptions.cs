using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Excel
{
	// Token: 0x020001C6 RID: 454
	[TypeLibType(4112)]
	[Guid("0002445B-0001-0000-C000-000000000046")]
	[ComImport]
	public interface IErrorCheckingOptions
	{
		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x06001FC3 RID: 8131
		[DispId(148)]
		Application Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x06001FC4 RID: 8132
		[DispId(149)]
		XlCreator Creator { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x06001FC5 RID: 8133
		[DispId(150)]
		object Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06001FC6 RID: 8134
		// (set) Token: 0x06001FC7 RID: 8135
		[DispId(2201)]
		bool BackgroundChecking { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x06001FC8 RID: 8136
		// (set) Token: 0x06001FC9 RID: 8137
		[DispId(2202)]
		XlColorIndex IndicatorColorIndex { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x06001FCA RID: 8138
		// (set) Token: 0x06001FCB RID: 8139
		[DispId(2203)]
		bool EvaluateToError { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x06001FCC RID: 8140
		// (set) Token: 0x06001FCD RID: 8141
		[DispId(2204)]
		bool TextDate { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x06001FCE RID: 8142
		// (set) Token: 0x06001FCF RID: 8143
		[DispId(2205)]
		bool NumberAsText { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x06001FD0 RID: 8144
		// (set) Token: 0x06001FD1 RID: 8145
		[DispId(2206)]
		bool InconsistentFormula { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06001FD2 RID: 8146
		// (set) Token: 0x06001FD3 RID: 8147
		[DispId(2207)]
		bool OmittedCells { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06001FD4 RID: 8148
		// (set) Token: 0x06001FD5 RID: 8149
		[DispId(2208)]
		bool UnlockedFormulaCells { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x06001FD6 RID: 8150
		// (set) Token: 0x06001FD7 RID: 8151
		[DispId(2209)]
		bool EmptyCellReferences { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x06001FD8 RID: 8152
		// (set) Token: 0x06001FD9 RID: 8153
		[DispId(2296)]
		bool ListDataValidation { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x06001FDA RID: 8154
		// (set) Token: 0x06001FDB RID: 8155
		[DispId(2675)]
		bool InconsistentTableFormula { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
