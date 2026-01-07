using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SQLDMO
{
	// Token: 0x0200013A RID: 314
	[TypeLibType(2)]
	[Guid("10041500-E260-11CF-AE68-00AA004A34D5")]
	[ClassInterface(0)]
	[ComImport]
	public class CategoryClass : _Category, Category
	{
		// Token: 0x0600149A RID: 5274
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern CategoryClass();

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x0600149B RID: 5275
		[DispId(1)]
		public virtual extern Application Application { [DispId(1)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x0600149C RID: 5276
		[DispId(2)]
		public virtual extern _IVSQLDMOStdObject Parent { [DispId(2)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x0600149D RID: 5277
		// (set) Token: 0x0600149E RID: 5278
		[DispId(3)]
		public virtual extern int UserData { [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(3)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x0600149F RID: 5279
		[DispId(4)]
		public virtual extern SQLDMO_OBJECT_TYPE TypeOf { [DispId(4)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x060014A0 RID: 5280
		[DispId(7)]
		public virtual extern Properties Properties { [DispId(7)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.Interface)] get; }

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x060014A1 RID: 5281
		// (set) Token: 0x060014A2 RID: 5282
		[DispId(9)]
		public virtual extern string Name { [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(9)] [MethodImpl(MethodImplOptions.InternalCall)] [param: MarshalAs(UnmanagedType.BStr)] [param: In] set; }

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x060014A3 RID: 5283
		[DispId(10)]
		public virtual extern int ID { [DispId(10)] [MethodImpl(MethodImplOptions.InternalCall)] get; }

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x060014A4 RID: 5284
		// (set) Token: 0x060014A5 RID: 5285
		[DispId(11)]
		public virtual extern SQLDMO_CATEGORYTYPE_TYPE Type { [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] get; [DispId(11)] [MethodImpl(MethodImplOptions.InternalCall)] [param: In] set; }

		// Token: 0x060014A6 RID: 5286
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Remove();

		// Token: 0x060014A7 RID: 5287
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void BeginAlter();

		// Token: 0x060014A8 RID: 5288
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void DoAlter();

		// Token: 0x060014A9 RID: 5289
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void CancelAlter();

		// Token: 0x060014AA RID: 5290
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		public virtual extern void Refresh();
	}
}
