using System;
using System.Runtime.InteropServices;

namespace Leadtools.Internal
{
	// Token: 0x0200032D RID: 813
	internal static class MetafileTools
	{
		// Token: 0x06000D66 RID: 3430 RVA: 0x0001EF54 File Offset: 0x0001E354
		public unsafe static byte[] Save(IntPtr hemf)
		{
			if (hemf == IntPtr.Zero)
			{
				return null;
			}
			IntPtr intPtr = hemf;
			HENHMETAFILE__* ptr;
			bool flag;
			if (!(hemf == IntPtr.Zero))
			{
				byte b = (<Module>.GetEnhMetaFileBits((HENHMETAFILE__*)intPtr.ToPointer(), 0U, null) > 0) ? 1 : 0;
				if (b != 0)
				{
					ptr = (HENHMETAFILE__*)hemf.ToPointer();
					flag = false;
					goto IL_69;
				}
			}
			ptr = (HENHMETAFILE__*)MetafileTools.Copy(hemf).ToPointer();
			if (ptr != null)
			{
				<Module>.L_ResourceAdd((RESOURCE_TYPE)3, (void*)ptr, 24, (char*)(&<Module>.??_C@_1DG@LGODFAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAt?$AAa?$AAf?$AAi?$AAl?$AAe?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			}
			flag = true;
			IL_69:
			byte[] array = null;
			uint enhMetaFileBits = <Module>.GetEnhMetaFileBits(ptr, 0U, null);
			if (enhMetaFileBits > 0U)
			{
				ulong num = (ulong)enhMetaFileBits;
				byte* ptr2 = <Module>.L_LocalAlloc(num, 1UL, 32, (char*)(&<Module>.??_C@_1DG@LGODFAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAt?$AAa?$AAf?$AAi?$AAl?$AAe?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				if (ptr2 == null)
				{
					throw new RasterException(RasterExceptionCode.NoMemory);
				}
				try
				{
					<Module>.GetEnhMetaFileBits(ptr, enhMetaFileBits, ptr2);
					array = new byte[enhMetaFileBits];
					ref byte dest = (array == null) ? 0L : ref array[0];
					try
					{
						<Module>.LT_Namespace.L_CopyMemory<unsigned\u0020char,unsigned\u0020char>(ref dest, (byte*)ptr2, num);
					}
					catch
					{
						throw;
					}
				}
				finally
				{
					<Module>.L_LocalFree((void*)ptr2, 46, (char*)(&<Module>.??_C@_1DG@LGODFAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAt?$AAa?$AAf?$AAi?$AAl?$AAe?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				}
			}
			if (flag)
			{
				<Module>.L_WinDeleteEnhMetaFile(ptr, 51, (char*)(&<Module>.??_C@_1DG@LGODFAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAt?$AAa?$AAf?$AAi?$AAl?$AAe?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			}
			return array;
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x0001F088 File Offset: 0x0001E488
		public unsafe static IntPtr Load(byte[] buffer)
		{
			if (buffer != null)
			{
				int num = buffer.Length;
				if (num > 0)
				{
					int num2 = num;
					ulong num3 = (ulong)((long)num2);
					byte* ptr = <Module>.L_LocalAlloc(num3, 1UL, 61, (char*)(&<Module>.??_C@_1DG@LGODFAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAt?$AAa?$AAf?$AAi?$AAl?$AAe?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
					if (ptr == null)
					{
						throw new RasterException(RasterExceptionCode.NoMemory);
					}
					try
					{
						ref byte src = ref buffer[0];
						IntPtr result;
						try
						{
							<Module>.LT_Namespace.L_CopyMemory<unsigned\u0020char,unsigned\u0020char>(ptr, ref src, num3);
							HENHMETAFILE__* ptr2 = <Module>.L_WinSetEnhMetaFileBits((uint)num2, (byte*)ptr, 70, (char*)(&<Module>.??_C@_1DG@LGODFAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAt?$AAa?$AAf?$AAi?$AAl?$AAe?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
							if (ptr2 != null)
							{
								<Module>.L_ResourceRemove((RESOURCE_TYPE)3, (void*)ptr2, 72, (char*)(&<Module>.??_C@_1DG@LGODFAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAt?$AAa?$AAf?$AAi?$AAl?$AAe?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
							}
							IntPtr intPtr = new IntPtr((void*)ptr2);
							result = intPtr;
						}
						catch
						{
							throw;
						}
						return result;
					}
					finally
					{
						<Module>.L_LocalFree((void*)ptr, 78, (char*)(&<Module>.??_C@_1DG@LGODFAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAt?$AAa?$AAf?$AAi?$AAl?$AAe?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
					}
				}
			}
			return IntPtr.Zero;
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x0001F160 File Offset: 0x0001E560
		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe static bool IsEnhancedMetafile(IntPtr hemf)
		{
			return !(hemf == IntPtr.Zero) && ((<Module>.GetEnhMetaFileBits((HENHMETAFILE__*)hemf.ToPointer(), 0U, null) > 0) ? 1 : 0) != 0;
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x0001F190 File Offset: 0x0001E590
		[return: MarshalAs(UnmanagedType.U1)]
		public unsafe static bool Delete(IntPtr hemf)
		{
			if (hemf.ToPointer() != null)
			{
				IntPtr intPtr = hemf;
				int num;
				if (!(hemf == IntPtr.Zero))
				{
					byte b = (<Module>.GetEnhMetaFileBits((HENHMETAFILE__*)intPtr.ToPointer(), 0U, null) > 0) ? 1 : 0;
					if (b != 0)
					{
						num = <Module>.DeleteEnhMetaFile((HENHMETAFILE__*)hemf.ToPointer());
						goto IL_4B;
					}
				}
				num = <Module>.DeleteMetaFile((HMETAFILE__*)hemf.ToPointer());
				IL_4B:
				return num != 0;
			}
			return false;
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0001F1F4 File Offset: 0x0001E5F4
		public unsafe static IntPtr Copy(IntPtr hemf)
		{
			if (hemf == IntPtr.Zero)
			{
				return IntPtr.Zero;
			}
			IntPtr intPtr = hemf;
			if (!(hemf == IntPtr.Zero))
			{
				byte b = (<Module>.GetEnhMetaFileBits((HENHMETAFILE__*)intPtr.ToPointer(), 0U, null) > 0) ? 1 : 0;
				if (b != 0)
				{
					IntPtr result = new IntPtr(<Module>.CopyEnhMetaFileW((HENHMETAFILE__*)hemf.ToPointer(), null));
					return result;
				}
			}
			HMETAFILE__* ptr = (HMETAFILE__*)hemf.ToPointer();
			uint metaFileBitsEx = <Module>.GetMetaFileBitsEx(ptr, 0U, null);
			if (metaFileBitsEx == 0U)
			{
				return IntPtr.Zero;
			}
			byte* ptr2 = <Module>.L_LocalAlloc((ulong)metaFileBitsEx, 1UL, 127, (char*)(&<Module>.??_C@_1DG@LGODFAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAt?$AAa?$AAf?$AAi?$AAl?$AAe?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			if (ptr2 == null)
			{
				throw new RasterException(RasterExceptionCode.NoMemory);
			}
			IntPtr result2;
			try
			{
				if (<Module>.GetMetaFileBitsEx(ptr, metaFileBitsEx, (void*)ptr2) != metaFileBitsEx)
				{
					result2 = IntPtr.Zero;
				}
				else
				{
					HENHMETAFILE__* ptr3 = <Module>.SetWinMetaFileBits(metaFileBitsEx, (byte*)ptr2, null, null);
					if (ptr3 == null)
					{
						HDC__* ptr4 = <Module>.L_WinGetDC(null, 139, (char*)(&<Module>.??_C@_1DG@LGODFAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAt?$AAa?$AAf?$AAi?$AAl?$AAe?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
						ptr3 = <Module>.SetWinMetaFileBits(metaFileBitsEx, (byte*)ptr2, ptr4, null);
						<Module>.L_WinReleaseDC(null, ptr4, 141, (char*)(&<Module>.??_C@_1DG@LGODFAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAt?$AAa?$AAf?$AAi?$AAl?$AAe?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
					}
					IntPtr intPtr2 = new IntPtr((void*)ptr3);
					result2 = intPtr2;
				}
			}
			finally
			{
				<Module>.L_LocalFree((void*)ptr2, 148, (char*)(&<Module>.??_C@_1DG@LGODFAA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAM?$AAe?$AAt?$AAa?$AAf?$AAi?$AAl?$AAe?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			}
			return result2;
		}
	}
}
