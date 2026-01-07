using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Interop.Word
{
	// Token: 0x020002A6 RID: 678
	[Guid("EE95AFE3-3026-4172-B078-0E79DAB5CC3D")]
	[TypeLibType(4288)]
	[ComImport]
	public interface ContentControl
	{
		// Token: 0x17001093 RID: 4243
		// (get) Token: 0x0600204E RID: 8270
		[DispId(1000)]
		Application Application { [DispId(1000)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x0600204F RID: 8271
		[DispId(1001)]
		int Creator { [DispId(1001)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x06002050 RID: 8272
		[DispId(1002)]
		object Parent { [DispId(1002)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x06002051 RID: 8273
		[DispId(1)]
		Range Range { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17001097 RID: 4247
		// (get) Token: 0x06002052 RID: 8274
		// (set) Token: 0x06002053 RID: 8275
		[DispId(2)]
		bool LockContentControl { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001098 RID: 4248
		// (get) Token: 0x06002054 RID: 8276
		// (set) Token: 0x06002055 RID: 8277
		[DispId(3)]
		bool LockContents { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17001099 RID: 4249
		// (get) Token: 0x06002056 RID: 8278
		[DispId(4)]
		XMLMapping XMLMapping { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700109A RID: 4250
		// (get) Token: 0x06002057 RID: 8279
		// (set) Token: 0x06002058 RID: 8280
		[DispId(5)]
		WdContentControlType Type { [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(5)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002059 RID: 8281
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Copy();

		// Token: 0x0600205A RID: 8282
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Cut();

		// Token: 0x0600205B RID: 8283
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Delete([In] bool DeleteContents = false);

		// Token: 0x1700109B RID: 4251
		// (get) Token: 0x0600205C RID: 8284
		[DispId(9)]
		ContentControlListEntries DropdownListEntries { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x1700109C RID: 4252
		// (get) Token: 0x0600205D RID: 8285
		[DispId(10)]
		BuildingBlock PlaceholderText { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x0600205E RID: 8286
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPlaceholderText([MarshalAs(UnmanagedType.Interface)] [In] BuildingBlock BuildingBlock = null, [MarshalAs(UnmanagedType.Interface)] [In] Range Range = null, [MarshalAs(UnmanagedType.BStr)] [In] string Text = "");

		// Token: 0x1700109D RID: 4253
		// (get) Token: 0x0600205F RID: 8287
		// (set) Token: 0x06002060 RID: 8288
		[DispId(12)]
		string Title { [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(12)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700109E RID: 4254
		// (get) Token: 0x06002061 RID: 8289
		// (set) Token: 0x06002062 RID: 8290
		[DispId(13)]
		string DateDisplayFormat { [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(13)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x1700109F RID: 4255
		// (get) Token: 0x06002063 RID: 8291
		// (set) Token: 0x06002064 RID: 8292
		[DispId(15)]
		bool MultiLine { [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(15)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x06002065 RID: 8293
		[DispId(16)]
		ContentControl ParentContentControl { [DispId(16)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x06002066 RID: 8294
		// (set) Token: 0x06002067 RID: 8295
		[DispId(17)]
		bool Temporary { [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(17)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x06002068 RID: 8296
		[DispId(18)]
		string ID { [DispId(18)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; }

		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x06002069 RID: 8297
		[DispId(19)]
		bool ShowingPlaceholderText { [DispId(19)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x170010A4 RID: 4260
		// (get) Token: 0x0600206A RID: 8298
		// (set) Token: 0x0600206B RID: 8299
		[DispId(20)]
		WdContentControlDateStorageFormat DateStorageFormat { [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(20)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010A5 RID: 4261
		// (get) Token: 0x0600206C RID: 8300
		// (set) Token: 0x0600206D RID: 8301
		[DispId(21)]
		WdBuildingBlockTypes BuildingBlockType { [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(21)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010A6 RID: 4262
		// (get) Token: 0x0600206E RID: 8302
		// (set) Token: 0x0600206F RID: 8303
		[DispId(22)]
		string BuildingBlockCategory { [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(22)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010A7 RID: 4263
		// (get) Token: 0x06002070 RID: 8304
		// (set) Token: 0x06002071 RID: 8305
		[DispId(23)]
		WdLanguageID DateDisplayLocale { [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(23)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x06002072 RID: 8306
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void Ungroup();

		// Token: 0x170010A8 RID: 4264
		// (get) Token: 0x06002073 RID: 8307
		// (set) Token: 0x06002074 RID: 8308
		[DispId(25)]
		object DefaultTextStyle { [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(25)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.Struct)] [param: In] set; }

		// Token: 0x170010A9 RID: 4265
		// (get) Token: 0x06002075 RID: 8309
		// (set) Token: 0x06002076 RID: 8310
		[DispId(26)]
		WdCalendarType DateCalendarType { [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(26)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x170010AA RID: 4266
		// (get) Token: 0x06002077 RID: 8311
		// (set) Token: 0x06002078 RID: 8312
		[DispId(27)]
		string Tag { [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(27)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x170010AB RID: 4267
		// (get) Token: 0x06002079 RID: 8313
		// (set) Token: 0x0600207A RID: 8314
		[DispId(28)]
		bool Checked { [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(28)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x0600207B RID: 8315
		[DispId(29)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCheckedSymbol([In] int CharacterNumber, [MarshalAs(UnmanagedType.BStr)] [In] string Font = "");

		// Token: 0x0600207C RID: 8316
		[DispId(30)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetUncheckedSymbol([In] int CharacterNumber, [MarshalAs(UnmanagedType.BStr)] [In] string Font = "");
	}
}
