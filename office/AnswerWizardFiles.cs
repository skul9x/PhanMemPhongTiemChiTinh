using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000072 RID: 114
	[Guid("000C0361-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface AnswerWizardFiles : _IMsoDispObj
	{
		// Token: 0x17000263 RID: 611
		// (get) Token: 0x06000440 RID: 1088
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x06000441 RID: 1089
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x06000442 RID: 1090
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000266 RID: 614
		[DispId(0)]
		string this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x06000444 RID: 1092
		[DispId(1610809346)]
		int Count { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x06000445 RID: 1093
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x06000446 RID: 1094
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.BStr)] [In] string FileName);
	}
}
