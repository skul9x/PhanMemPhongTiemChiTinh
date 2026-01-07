using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using Leadtools.Internal;

namespace Leadtools.Barcode.Deprecated
{
	// Token: 0x020001F7 RID: 503
	public class BarcodeData
	{
		// Token: 0x0600031A RID: 794 RVA: 0x000054D8 File Offset: 0x000048D8
		internal BarcodeData(IntPtr value)
		{
			this.FromUnmanaged(value);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00005478 File Offset: 0x00004878
		public BarcodeData()
		{
			this._nGroup = 0;
			this._ulType = 0U;
			this._nUnits = 0;
			this._nIndexDuplicate = 0;
			this._nTotalCount = 0;
			this._nDupCount = 0;
			LeadRect empty = LeadRect.Empty;
			this._barLocation = empty;
			this._barcodeData = null;
			this._allocated = false;
			this._nAngle = 0;
		}

		// Token: 0x0600031C RID: 796 RVA: 0x000054F4 File Offset: 0x000048F4
		internal unsafe void FromUnmanaged(IntPtr value)
		{
			_tagBarCodeData* ptr = (_tagBarCodeData*)value.ToPointer();
			this._nGroup = *(int*)(ptr + 4L / (long)sizeof(_tagBarCodeData));
			this._ulType = (uint)(*(int*)(ptr + 8L / (long)sizeof(_tagBarCodeData)));
			this._nUnits = *(int*)(ptr + 12L / (long)sizeof(_tagBarCodeData));
			IntPtr src = new IntPtr((void*)(ptr + 16L / (long)sizeof(_tagBarCodeData)));
			LeadRect barLocation = GeneralConverter.ConvertRect(src);
			this._barLocation = barLocation;
			this._nIndexDuplicate = *(int*)(ptr + 44L / (long)sizeof(_tagBarCodeData));
			this._nTotalCount = *(int*)(ptr + 48L / (long)sizeof(_tagBarCodeData));
			this._nDupCount = *(int*)(ptr + 52L / (long)sizeof(_tagBarCodeData));
			this._flags = (BarcodeDataFlags)(*(int*)(ptr + 56L / (long)sizeof(_tagBarCodeData)));
			this._dataCode = *(int*)(ptr + 60L / (long)sizeof(_tagBarCodeData));
			int num = *(int*)(ptr + 32L / (long)sizeof(_tagBarCodeData));
			if (num > 0 && *(long*)(ptr + 36L / (long)sizeof(_tagBarCodeData)) != 0L)
			{
				byte[] array = new byte[num];
				this._barcodeData = array;
				ref byte dest = (array == null) ? 0L : ref array[0];
				try
				{
					ulong count = (ulong)((long)(*(int*)(ptr + 32L / (long)sizeof(_tagBarCodeData))));
					sbyte* src2 = *(long*)(ptr + 36L / (long)sizeof(_tagBarCodeData));
					LtSystemExports.L_MemoryCopy(ref dest, (void*)src2, count);
				}
				catch
				{
					throw;
				}
			}
			this._nAngle = *(int*)(ptr + 64L / (long)sizeof(_tagBarCodeData));
		}

		// Token: 0x0600031D RID: 797 RVA: 0x00005628 File Offset: 0x00004A28
		internal unsafe void ToUnmanaged(IntPtr value)
		{
			_tagBarCodeData* ptr = (_tagBarCodeData*)value.ToPointer();
			*(int*)ptr = 68;
			*(int*)(ptr + 4L / (long)sizeof(_tagBarCodeData)) = this._nGroup;
			*(int*)(ptr + 8L / (long)sizeof(_tagBarCodeData)) = (int)this._ulType;
			*(int*)(ptr + 12L / (long)sizeof(_tagBarCodeData)) = this._nUnits;
			IntPtr dest = new IntPtr((void*)(ptr + 16L / (long)sizeof(_tagBarCodeData)));
			GeneralConverter.ConvertRect(this._barLocation, dest);
			*(int*)(ptr + 44L / (long)sizeof(_tagBarCodeData)) = this._nIndexDuplicate;
			*(int*)(ptr + 48L / (long)sizeof(_tagBarCodeData)) = this._nTotalCount;
			*(int*)(ptr + 52L / (long)sizeof(_tagBarCodeData)) = this._nDupCount;
			*(int*)(ptr + 56L / (long)sizeof(_tagBarCodeData)) = (int)this._flags;
			*(int*)(ptr + 60L / (long)sizeof(_tagBarCodeData)) = this._dataCode;
			byte[] barcodeData = this._barcodeData;
			if (barcodeData != null)
			{
				int num = barcodeData.Length;
				if (num > 0)
				{
					sbyte* ptr2 = <Module>.new[]((ulong)((long)num), ref <Module>.std.nothrow);
					if (ptr2 != null)
					{
						LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)ptr2, 71, (char*)(&<Module>.??_C@_1DC@NGHKLKKP@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AAD?$AAa?$AAt?$AAa?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
					}
					*(long*)(ptr + 36L / (long)sizeof(_tagBarCodeData)) = ptr2;
					if (ptr2 == null)
					{
						throw new OutOfMemoryException();
					}
					barcodeData = this._barcodeData;
					ref byte byte& = (barcodeData == null) ? 0L : ref barcodeData[0];
					try
					{
						int num2 = this._barcodeData.Length;
						*(int*)(ptr + 32L / (long)sizeof(_tagBarCodeData)) = num2;
						ulong count = (ulong)((long)num2);
						sbyte* src = ref byte&;
						LtSystemExports.L_MemoryCopy(*(long*)(ptr + 36L / (long)sizeof(_tagBarCodeData)), (void*)src, count);
						this._allocated = true;
					}
					catch
					{
						throw;
					}
					goto IL_161;
				}
			}
			*(long*)(ptr + 36L / (long)sizeof(_tagBarCodeData)) = 0L;
			*(int*)(ptr + 32L / (long)sizeof(_tagBarCodeData)) = 0;
			this._allocated = false;
			IL_161:
			*(int*)(ptr + 64L / (long)sizeof(_tagBarCodeData)) = this._nAngle;
		}

		// Token: 0x0600031E RID: 798 RVA: 0x000057C4 File Offset: 0x00004BC4
		internal unsafe void FreeData(IntPtr value)
		{
			if (this._allocated)
			{
				_tagBarCodeData* ptr = (_tagBarCodeData*)value.ToPointer();
				sbyte* ptr2 = *(long*)(ptr + 36L / (long)sizeof(_tagBarCodeData));
				if (ptr2 != null)
				{
					LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr2, 99, (char*)(&<Module>.??_C@_1DC@NGHKLKKP@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AAD?$AAa?$AAt?$AAa?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				}
				<Module>.delete[]((void*)ptr2);
				*(long*)(ptr + 36L / (long)sizeof(_tagBarCodeData)) = 0L;
				this._allocated = false;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600031F RID: 799 RVA: 0x00004E30 File Offset: 0x00004230
		// (set) Token: 0x06000320 RID: 800 RVA: 0x00004E44 File Offset: 0x00004244
		public int Group
		{
			get
			{
				return this._nGroup;
			}
			set
			{
				this._nGroup = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000321 RID: 801 RVA: 0x00004E58 File Offset: 0x00004258
		// (set) Token: 0x06000322 RID: 802 RVA: 0x00004E6C File Offset: 0x0000426C
		public BarcodeSearchTypeFlags SearchType
		{
			get
			{
				return (BarcodeSearchTypeFlags)((ulong)this._ulType);
			}
			set
			{
				this._ulType = (uint)((int)value);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000323 RID: 803 RVA: 0x00004E84 File Offset: 0x00004284
		// (set) Token: 0x06000324 RID: 804 RVA: 0x00004E98 File Offset: 0x00004298
		public BarcodeUnit Unit
		{
			get
			{
				return (BarcodeUnit)this._nUnits;
			}
			set
			{
				this._nUnits = (int)value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000325 RID: 805 RVA: 0x00004EAC File Offset: 0x000042AC
		// (set) Token: 0x06000326 RID: 806 RVA: 0x00004EC4 File Offset: 0x000042C4
		public LeadRect Location
		{
			get
			{
				return this._barLocation;
			}
			set
			{
				this._barLocation = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000327 RID: 807 RVA: 0x00004ED8 File Offset: 0x000042D8
		// (set) Token: 0x06000328 RID: 808 RVA: 0x00004EEC File Offset: 0x000042EC
		public byte[] Data
		{
			get
			{
				return this._barcodeData;
			}
			set
			{
				this._barcodeData = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000329 RID: 809 RVA: 0x00004F00 File Offset: 0x00004300
		public int IndexDuplicate
		{
			get
			{
				return this._nIndexDuplicate;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600032A RID: 810 RVA: 0x00004F14 File Offset: 0x00004314
		public int TotalCount
		{
			get
			{
				return this._nTotalCount;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600032B RID: 811 RVA: 0x00004F28 File Offset: 0x00004328
		public int DuplicateCount
		{
			get
			{
				return this._nDupCount;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600032C RID: 812 RVA: 0x00005814 File Offset: 0x00004C14
		public unsafe bool IsDuplicated
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				_tagBarCodeData tagBarCodeData;
				LtSystemExports.L_MemorySet((void*)(&tagBarCodeData), 0, 68UL);
				IntPtr value = new IntPtr((void*)(&tagBarCodeData));
				this.ToUnmanaged(value);
				byte result;
				try
				{
					int num = <Module>.L_BarCodeIsDuplicated(&tagBarCodeData);
					if (num < 0)
					{
						BarcodeException.CheckErrorCode(num);
					}
					result = ((num != 0) ? 1 : 0);
				}
				finally
				{
					IntPtr value2 = new IntPtr((void*)(&tagBarCodeData));
					this.FreeData(value2);
				}
				return result != 0;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0000588C File Offset: 0x00004C8C
		public unsafe int DuplicatedIndex
		{
			get
			{
				int num = 0;
				if (0 < this._barcodesCollection.Count)
				{
					while (this._barcodesCollection[num] != this)
					{
						num++;
						if (num >= this._barcodesCollection.Count)
						{
							break;
						}
					}
				}
				if (num == this._barcodesCollection.Count)
				{
					return -1;
				}
				_tagBarCodeData* ptr = (_tagBarCodeData*)LtSystemExports.L_LocalAlloc((ulong)((long)this._barcodesCollection.Count), 68UL, 134, (char*)(&<Module>.??_C@_1DC@NGHKLKKP@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AAD?$AAa?$AAt?$AAa?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				int num2 = 0;
				if (0 < this._barcodesCollection.Count)
				{
					do
					{
						IntPtr value = new IntPtr((void*)((byte*)((long)num2 * 68L) + ptr));
						this._barcodesCollection[num2].ToUnmanaged(value);
						num2++;
					}
					while (num2 < this._barcodesCollection.Count);
				}
				int result;
				try
				{
					int num3 = <Module>.L_BarCodeGetFirstDuplicated(ptr, num);
					if (num3 < 0)
					{
						BarcodeException.CheckErrorCode(num3);
					}
					result = num3;
				}
				finally
				{
					int num4 = 0;
					if (0 < this._barcodesCollection.Count)
					{
						do
						{
							IntPtr value2 = new IntPtr((void*)((byte*)((long)num4 * 68L) + ptr));
							this.FreeData(value2);
							num4++;
						}
						while (num4 < this._barcodesCollection.Count);
					}
					LtSystemExports.L_LocalFree((void*)ptr, 150, (char*)(&<Module>.??_C@_1DC@NGHKLKKP@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AAD?$AAa?$AAt?$AAa?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				}
				return result;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00004F3C File Offset: 0x0000433C
		public BarcodeDataFlags Flags
		{
			get
			{
				return this._flags;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600032F RID: 815 RVA: 0x00004F50 File Offset: 0x00004350
		public int DataCode
		{
			get
			{
				return this._dataCode;
			}
		}

		// Token: 0x06000330 RID: 816 RVA: 0x000059C4 File Offset: 0x00004DC4
		public unsafe int GetFirstDuplicatedIndex(int index)
		{
			_tagBarCodeData* ptr = (_tagBarCodeData*)LtSystemExports.L_LocalAlloc((ulong)((long)this._barcodesCollection.Count), 68UL, 156, (char*)(&<Module>.??_C@_1DC@NGHKLKKP@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AAD?$AAa?$AAt?$AAa?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			int num = 0;
			if (0 < this._barcodesCollection.Count)
			{
				do
				{
					IntPtr value = new IntPtr((void*)((byte*)((long)num * 68L) + ptr));
					this._barcodesCollection[num].ToUnmanaged(value);
					num++;
				}
				while (num < this._barcodesCollection.Count);
			}
			int result;
			try
			{
				int num2 = <Module>.L_BarCodeGetFirstDuplicated(ptr, index);
				if (num2 < 0)
				{
					BarcodeException.CheckErrorCode(num2);
				}
				result = num2;
			}
			finally
			{
				int num3 = 0;
				if (0 < this._barcodesCollection.Count)
				{
					do
					{
						IntPtr value2 = new IntPtr((void*)((byte*)((long)num3 * 68L) + ptr));
						this.FreeData(value2);
						num3++;
					}
					while (num3 < this._barcodesCollection.Count);
				}
				LtSystemExports.L_LocalFree((void*)ptr, 173, (char*)(&<Module>.??_C@_1DC@NGHKLKKP@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AAD?$AAa?$AAt?$AAa?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			}
			return result;
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00005AB8 File Offset: 0x00004EB8
		public unsafe int GetNextDuplicated(int index)
		{
			_tagBarCodeData* ptr = (_tagBarCodeData*)LtSystemExports.L_LocalAlloc((ulong)((long)this._barcodesCollection.Count), 68UL, 179, (char*)(&<Module>.??_C@_1DC@NGHKLKKP@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AAD?$AAa?$AAt?$AAa?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			int num = 0;
			if (0 < this._barcodesCollection.Count)
			{
				do
				{
					IntPtr value = new IntPtr((void*)((byte*)((long)num * 68L) + ptr));
					this._barcodesCollection[num].ToUnmanaged(value);
					num++;
				}
				while (num < this._barcodesCollection.Count);
			}
			int result;
			try
			{
				int num2 = <Module>.L_BarCodeGetNextDuplicated(ptr, index);
				if (num2 < 0)
				{
					BarcodeException.CheckErrorCode(num2);
				}
				result = num2;
			}
			finally
			{
				int num3 = 0;
				if (0 < this._barcodesCollection.Count)
				{
					do
					{
						IntPtr value2 = new IntPtr((void*)((byte*)((long)num3 * 68L) + ptr));
						this.FreeData(value2);
						num3++;
					}
					while (num3 < this._barcodesCollection.Count);
				}
				LtSystemExports.L_LocalFree((void*)ptr, 196, (char*)(&<Module>.??_C@_1DC@NGHKLKKP@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAa?$AAr?$AAc?$AAo?$AAd?$AAe?$AAD?$AAa?$AAt?$AAa?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			}
			return result;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00004F64 File Offset: 0x00004364
		public int Angle
		{
			get
			{
				return this._nAngle;
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00005BAC File Offset: 0x00004FAC
		public unsafe static string[] ConvertToStringArray(byte[] data)
		{
			if (data != null && data.Length != 0)
			{
				List<string> list = new List<string>();
				ref byte byte& = ref data[0];
				sbyte* ptr = null;
				sbyte* ptr2 = <Module>.strtok_s(ref byte&, (sbyte*)(&<Module>.??_C@_00CNPNBAHC@?$AA@), &ptr);
				if (ptr2 != null)
				{
					do
					{
						IntPtr ptr3 = new IntPtr((void*)ptr2);
						string item = Marshal.PtrToStringAnsi(ptr3);
						list.Add(item);
						ptr2 = <Module>.strtok_s(null, (sbyte*)(&<Module>.??_C@_00CNPNBAHC@?$AA@), &ptr);
					}
					while (ptr2 != null);
				}
				string[] array = new string[list.Count];
				int num = 0;
				if (0 < list.Count)
				{
					do
					{
						array[num] = list[num];
						num++;
					}
					while (num < list.Count);
				}
				return array;
			}
			return null;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00005C48 File Offset: 0x00005048
		public static byte[] ConvertFromStringArray(string[] data)
		{
			if (data != null && data.Length != 0)
			{
				List<byte[]> list = new List<byte[]>();
				ASCIIEncoding asciiencoding = new ASCIIEncoding();
				int num = 0;
				int num2 = 0;
				if (0 < data.Length)
				{
					do
					{
						byte[] bytes = asciiencoding.GetBytes(data[num2]);
						list.Add(bytes);
						num += bytes.Length + 1;
						num2++;
					}
					while (num2 < data.Length);
				}
				byte[] array = new byte[num];
				int num3 = 0;
				int num4 = 0;
				if (0 < list.Count)
				{
					do
					{
						byte[] array2 = list[num4];
						array2.CopyTo(array, num3);
						num3 += array2.Length + 1;
						num4++;
					}
					while (num4 < list.Count);
				}
				return array;
			}
			return null;
		}

		// Token: 0x040005CA RID: 1482
		private int _nGroup;

		// Token: 0x040005CB RID: 1483
		private uint _ulType;

		// Token: 0x040005CC RID: 1484
		private int _nUnits;

		// Token: 0x040005CD RID: 1485
		private int _nIndexDuplicate;

		// Token: 0x040005CE RID: 1486
		private int _nTotalCount;

		// Token: 0x040005CF RID: 1487
		private int _nDupCount;

		// Token: 0x040005D0 RID: 1488
		private BarcodeDataFlags _flags;

		// Token: 0x040005D1 RID: 1489
		private int _dataCode;

		// Token: 0x040005D2 RID: 1490
		private LeadRect _barLocation;

		// Token: 0x040005D3 RID: 1491
		private byte[] _barcodeData;

		// Token: 0x040005D4 RID: 1492
		private bool _allocated;

		// Token: 0x040005D5 RID: 1493
		internal RasterCollection<BarcodeData> _barcodesCollection;

		// Token: 0x040005D6 RID: 1494
		private int _nAngle;
	}
}
