using System;
using System.Data.Common;
using System.Data.ProviderBase;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000280 RID: 640
	internal sealed class PropertyIDSet : DbBuffer
	{
		// Token: 0x060026D4 RID: 9940 RVA: 0x00107214 File Offset: 0x00106614
		internal PropertyIDSet(Guid propertySet, int propertyID) : base(PropertyIDSet.PropertyIDSetAndValueSize)
		{
			this._count = 1;
			IntPtr intPtr = ADP.IntPtrOffset(this.handle, PropertyIDSet.PropertyIDSetSize);
			Marshal.WriteIntPtr(this.handle, 0, intPtr);
			Marshal.WriteInt32(this.handle, ADP.PtrSize, 1);
			intPtr = ADP.IntPtrOffset(this.handle, ODB.OffsetOf_tagDBPROPIDSET_PropertySet);
			Marshal.StructureToPtr(propertySet, intPtr, false);
			Marshal.WriteInt32(this.handle, PropertyIDSet.PropertyIDSetSize, propertyID);
		}

		// Token: 0x060026D5 RID: 9941 RVA: 0x00107294 File Offset: 0x00106694
		internal PropertyIDSet(Guid[] propertySets) : base(PropertyIDSet.PropertyIDSetSize * propertySets.Length)
		{
			this._count = propertySets.Length;
			for (int i = 0; i < propertySets.Length; i++)
			{
				IntPtr ptr = ADP.IntPtrOffset(this.handle, i * PropertyIDSet.PropertyIDSetSize + ODB.OffsetOf_tagDBPROPIDSET_PropertySet);
				Marshal.StructureToPtr(propertySets[i], ptr, false);
			}
		}

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x060026D6 RID: 9942 RVA: 0x001072F4 File Offset: 0x001066F4
		internal int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x040019CF RID: 6607
		private static readonly int PropertyIDSetAndValueSize = ODB.SizeOf_tagDBPROPIDSET + ADP.PtrSize;

		// Token: 0x040019D0 RID: 6608
		private static readonly int PropertyIDSetSize = ODB.SizeOf_tagDBPROPIDSET;

		// Token: 0x040019D1 RID: 6609
		private int _count;
	}
}
