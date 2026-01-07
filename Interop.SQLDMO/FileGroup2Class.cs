using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x020001F2 RID: 498
	[Guid("10022CC1-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[DefaultMember("DBFiles")]
	[TypeLibType(2)]
	[ComImport]
	public class FileGroup2Class : _FileGroup2, FileGroup2, _FileGroup
	{
		// Token: 0x06002BA3 RID: 11171
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern FileGroup2Class();

		// Token: 0x170015C1 RID: 5569
		// (get) Token: 0x06002BA4 RID: 11172
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015C2 RID: 5570
		// (get) Token: 0x06002BA5 RID: 11173
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015C3 RID: 5571
		// (get) Token: 0x06002BA6 RID: 11174
		// (set) Token: 0x06002BA7 RID: 11175
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015C4 RID: 5572
		// (get) Token: 0x06002BA8 RID: 11176
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015C5 RID: 5573
		// (get) Token: 0x06002BA9 RID: 11177
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015C6 RID: 5574
		// (get) Token: 0x06002BAA RID: 11178
		// (set) Token: 0x06002BAB RID: 11179
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015C7 RID: 5575
		// (get) Token: 0x06002BAC RID: 11180
		[DispId(0)]
		[IndexerName("DBFiles")]
		public virtual extern DBFiles DBFiles { [DispId(0)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015C8 RID: 5576
		// (get) Token: 0x06002BAD RID: 11181
		[DispId(10)]
		public virtual extern int Size { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015C9 RID: 5577
		// (get) Token: 0x06002BAE RID: 11182
		[DispId(11)]
		public virtual extern int ID { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015CA RID: 5578
		// (get) Token: 0x06002BAF RID: 11183
		// (set) Token: 0x06002BB0 RID: 11184
		[DispId(12)]
		public virtual extern bool ReadOnly { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002BB1 RID: 11185
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x06002BB2 RID: 11186
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumObjects();

		// Token: 0x06002BB3 RID: 11187
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults EnumFiles();

		// Token: 0x06002BB4 RID: 11188
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckFilegroup();

		// Token: 0x06002BB5 RID: 11189
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string CheckFilegroupDataOnly();

		// Token: 0x170015CB RID: 5579
		// (get) Token: 0x06002BB6 RID: 11190
		// (set) Token: 0x06002BB7 RID: 11191
		[DispId(13)]
		public virtual extern bool Default { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002BB8 RID: 11192
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckFilegroupWithResult();

		// Token: 0x06002BB9 RID: 11193
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults CheckFilegroupDataOnlyWithResult();

		// Token: 0x170015CC RID: 5580
		// (get) Token: 0x06002BBA RID: 11194
		public virtual extern Application _FileGroup_Application { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015CD RID: 5581
		// (get) Token: 0x06002BBB RID: 11195
		public virtual extern _IVSQLDMOStdObject _FileGroup_Parent { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015CE RID: 5582
		// (get) Token: 0x06002BBC RID: 11196
		// (set) Token: 0x06002BBD RID: 11197
		public virtual extern int _FileGroup_UserData { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170015CF RID: 5583
		// (get) Token: 0x06002BBE RID: 11198
		public virtual extern SQLDMO_OBJECT_TYPE _FileGroup_TypeOf { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015D0 RID: 5584
		// (get) Token: 0x06002BBF RID: 11199
		public virtual extern Properties _FileGroup_Properties { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015D1 RID: 5585
		// (get) Token: 0x06002BC0 RID: 11200
		// (set) Token: 0x06002BC1 RID: 11201
		public virtual extern string _FileGroup_Name { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170015D2 RID: 5586
		// (get) Token: 0x06002BC2 RID: 11202
		public virtual extern DBFiles _FileGroup_DBFiles { [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170015D3 RID: 5587
		// (get) Token: 0x06002BC3 RID: 11203
		public virtual extern int _FileGroup_Size { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015D4 RID: 5588
		// (get) Token: 0x06002BC4 RID: 11204
		public virtual extern int _FileGroup_ID { [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170015D5 RID: 5589
		// (get) Token: 0x06002BC5 RID: 11205
		// (set) Token: 0x06002BC6 RID: 11206
		public virtual extern bool _FileGroup_ReadOnly { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002BC7 RID: 11207
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void _FileGroup_Remove();

		// Token: 0x06002BC8 RID: 11208
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _FileGroup_EnumObjects();

		// Token: 0x06002BC9 RID: 11209
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.Interface)]
		public virtual extern QueryResults _FileGroup_EnumFiles();

		// Token: 0x06002BCA RID: 11210
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _FileGroup_CheckFilegroup();

		// Token: 0x06002BCB RID: 11211
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		public virtual extern string _FileGroup_CheckFilegroupDataOnly();

		// Token: 0x170015D6 RID: 5590
		// (get) Token: 0x06002BCC RID: 11212
		// (set) Token: 0x06002BCD RID: 11213
		public virtual extern bool _FileGroup_Default { [MethodImpl(MethodImplOptions.InternalCall)] get; [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }
	}
}
