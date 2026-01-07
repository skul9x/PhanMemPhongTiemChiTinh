using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Word
{
	// Token: 0x02000115 RID: 277
	[TypeLibType(4288)]
	[Guid("00020920-0000-0000-C000-000000000046")]
	[ComImport]
	public interface MailMerge
	{
		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x06000974 RID: 2420
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000975 RID: 2421
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000976 RID: 2422
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000977 RID: 2423
		// (set) Token: 0x06000978 RID: 2424
		[DispId(1)]
		WdMailMergeMainDocType MainDocumentType { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000979 RID: 2425
		[DispId(2)]
		WdMailMergeState State { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x0600097A RID: 2426
		// (set) Token: 0x0600097B RID: 2427
		[DispId(3)]
		WdMailMergeDestination Destination { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x0600097C RID: 2428
		[DispId(4)]
		MailMergeDataSource DataSource { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x0600097D RID: 2429
		[DispId(5)]
		MailMergeFields Fields { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x0600097E RID: 2430
		// (set) Token: 0x0600097F RID: 2431
		[DispId(6)]
		int ViewMailMergeFieldCodes { [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(6)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06000980 RID: 2432
		// (set) Token: 0x06000981 RID: 2433
		[DispId(7)]
		bool SuppressBlankLines { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x06000982 RID: 2434
		// (set) Token: 0x06000983 RID: 2435
		[DispId(8)]
		bool MailAsAttachment { [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(8)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x06000984 RID: 2436
		// (set) Token: 0x06000985 RID: 2437
		[DispId(9)]
		string MailAddressFieldName { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x06000986 RID: 2438
		// (set) Token: 0x06000987 RID: 2439
		[DispId(10)]
		string MailSubject { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x06000988 RID: 2440
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateDataSource([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeaderRecord, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object MSQuery, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement1, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Connection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToSource);

		// Token: 0x06000989 RID: 2441
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CreateHeaderSource([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object HeaderRecord);

		// Token: 0x0600098A RID: 2442
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenDataSource([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object LinkToSource, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Connection, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object SQLStatement1);

		// Token: 0x0600098B RID: 2443
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void OpenHeaderSource([MarshalAs(UnmanagedType.BStr)] [In] string Name, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Format, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ConfirmConversions, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object ReadOnly, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object AddToRecentFiles, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object PasswordTemplate, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Revert, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordDocument, [MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object WritePasswordTemplate);

		// Token: 0x0600098C RID: 2444
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Execute([MarshalAs(UnmanagedType.Struct)] [In] [Optional] ref object Pause);

		// Token: 0x0600098D RID: 2445
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Check();

		// Token: 0x0600098E RID: 2446
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EditDataSource();

		// Token: 0x0600098F RID: 2447
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EditHeaderSource();

		// Token: 0x06000990 RID: 2448
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void EditMainDocument();

		// Token: 0x06000991 RID: 2449
		[DispId(111)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void UseAddressBook([MarshalAs(UnmanagedType.BStr)] [In] string Type);
	}
}
