using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000084 RID: 132
	[DefaultMember("Name")]
	[Guid("000C0333-0000-0000-C000-000000000046")]
	[TypeLibType(4288)]
	[ComImport]
	public interface PropertyTest : _IMsoDispObj
	{
		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060004CE RID: 1230
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060004CF RID: 1231
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060004D0 RID: 1232
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060004D1 RID: 1233
		[DispId(2)]
		MsoCondition Condition { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060004D2 RID: 1234
		[DispId(3)]
		object Value { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060004D3 RID: 1235
		[DispId(4)]
		object SecondValue { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060004D4 RID: 1236
		[DispId(5)]
		MsoConnector Connector { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
