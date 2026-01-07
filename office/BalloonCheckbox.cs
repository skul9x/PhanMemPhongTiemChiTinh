using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x0200006F RID: 111
	[Guid("000C0328-0000-0000-C000-000000000046")]
	[DefaultMember("Item")]
	[TypeLibType(4288)]
	[ComImport]
	public interface BalloonCheckbox : _IMsoDispObj
	{
		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000428 RID: 1064
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000429 RID: 1065
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x0600042A RID: 1066
		[DispId(0)]
		string Item { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x0600042B RID: 1067
		[DispId(1610809345)]
		string Name { [DispId(1610809345)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x0600042C RID: 1068
		[DispId(1610809346)]
		object Parent { [DispId(1610809346)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x0600042E RID: 1070
		// (set) Token: 0x0600042D RID: 1069
		[DispId(1610809347)]
		bool Checked { [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1610809347)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000430 RID: 1072
		// (set) Token: 0x0600042F RID: 1071
		[DispId(1610809349)]
		string Text { [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(1610809349)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }
	}
}
