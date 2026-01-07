using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000072 RID: 114
	[TypeLibType(4288)]
	[Guid("000C0361-0000-0000-C000-000000000046")]
	[ComImport]
	public interface AnswerWizardFiles : _IMsoDispObj
	{
		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000416 RID: 1046
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000417 RID: 1047
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000418 RID: 1048
		[DispId(1610809344)]
		object Parent { [DispId(1610809344)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700024D RID: 589
		[DispId(0)]
		string this[[In] int Index]
		{
			[DispId(0)]
			[MethodImpl(MethodImplOptions.InternalCall)]
			[return: MarshalAs(UnmanagedType.BStr)]
			get;
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x0600041A RID: 1050
		[DispId(1610809346)]
		int Count { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x0600041B RID: 1051
		[DispId(1610809347)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Add([MarshalAs(UnmanagedType.BStr)] [In] string FileName);

		// Token: 0x0600041C RID: 1052
		[DispId(1610809348)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([MarshalAs(UnmanagedType.BStr)] [In] string FileName);
	}
}
