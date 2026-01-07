using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Office
{
	// Token: 0x02000084 RID: 132
	[Guid("000C0333-0000-0000-C000-000000000046")]
	[DefaultMember("Name")]
	[TypeLibType(4288)]
	[ComImport]
	public interface PropertyTest : _IMsoDispObj
	{
		// Token: 0x17000296 RID: 662
		// (get) Token: 0x060004A3 RID: 1187
		[DispId(1610743808)]
		object Application { [DispId(1610743808)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x060004A4 RID: 1188
		[DispId(1610743809)]
		int Creator { [DispId(1610743809)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060004A5 RID: 1189
		[DispId(0)]
		[IndexerName("Name")]
		string Name { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060004A6 RID: 1190
		[DispId(2)]
		MsoCondition Condition { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060004A7 RID: 1191
		[DispId(3)]
		object Value { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060004A8 RID: 1192
		[DispId(4)]
		object SecondValue { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; }

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060004A9 RID: 1193
		[DispId(5)]
		MsoConnector Connector { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; }
	}
}
