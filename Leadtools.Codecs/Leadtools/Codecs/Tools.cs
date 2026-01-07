using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Leadtools.Internal;

namespace Leadtools.Codecs
{
	// Token: 0x020001CC RID: 460
	internal abstract class Tools
	{
		// Token: 0x060003BE RID: 958 RVA: 0x0001BD48 File Offset: 0x0001B148
		private Tools()
		{
		}

		// Token: 0x060003BF RID: 959 RVA: 0x000165E4 File Offset: 0x000159E4
		public static void Dispose(IDisposable disposable)
		{
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00003264 File Offset: 0x00002664
		[return: MarshalAs(UnmanagedType.U1)]
		public static bool IsFlagged(uint flags, uint flag)
		{
			return (((flags & flag) == flag) ? 1 : 0) != 0;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00003278 File Offset: 0x00002678
		public static uint SetFlag1(uint flags, uint flag, [MarshalAs(UnmanagedType.U1)] bool set)
		{
			if (set)
			{
				flags |= flag;
			}
			else
			{
				flags &= ~flag;
			}
			return flags;
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x000166D8 File Offset: 0x00015AD8
		public unsafe static string CopyString(sbyte* source, ulong length)
		{
			if (source != null && *(sbyte*)source != 0)
			{
				IntPtr ptr = new IntPtr((void*)source);
				return Marshal.PtrToStringAnsi(ptr);
			}
			return string.Empty;
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00016658 File Offset: 0x00015A58
		public unsafe static void CopyString(string source, sbyte* dest, ulong maxLength)
		{
			LtSystemExports.L_MemorySet((void*)dest, 0, maxLength);
			if (!string.IsNullOrEmpty(source))
			{
				byte[] bytes = new ASCIIEncoding().GetBytes(source);
				ref byte byte& = (bytes == null) ? 0L : ref bytes[0];
				try
				{
					ulong num = (ulong)((long)bytes.Length);
					ulong count = (num < maxLength) ? num : maxLength;
					sbyte* src = ref byte&;
					LtSystemExports.L_MemoryCopy((void*)dest, (void*)src, count);
				}
				catch
				{
					throw;
				}
			}
			*(byte*)(maxLength / (ulong)sizeof(sbyte) + dest - 1L / (long)sizeof(sbyte)) = 0;
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x000165FC File Offset: 0x000159FC
		public unsafe static void CopyString(string source, char* dest, ulong maxLength)
		{
			ulong num = maxLength * 2UL;
			LtSystemExports.L_MemorySet((void*)dest, 0, num);
			ref byte ptr = source;
			if (ref ptr != null)
			{
				ptr = (ulong)RuntimeHelpers.OffsetToStringData + ref ptr;
			}
			ref char char_u0020modopt(IsConst)& = ref ptr;
			char* ptr2 = ref char_u0020modopt(IsConst)&;
			if (ptr2 != null)
			{
				ulong num2;
				if ((long)source.Length < (long)maxLength)
				{
					num2 = (ulong)((long)source.Length);
				}
				else
				{
					num2 = maxLength;
				}
				<Module>.wcsncpy_s(dest, maxLength, (char*)ptr2, num2);
			}
			*(dest + num / 2UL - 2L / 2L) = '\0';
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00016700 File Offset: 0x00015B00
		public unsafe static LeadSize[] DimensionToSize(_DIMENSION* dim, uint count)
		{
			if (dim != null && count > 0U)
			{
				LeadSize[] array = new LeadSize[count];
				uint num = 0U;
				if (0U < count)
				{
					_DIMENSION* ptr = dim;
					do
					{
						LeadSize leadSize = new LeadSize(*(int*)ptr, *(int*)(ptr + 4L / (long)sizeof(_DIMENSION)));
						array[(int)num] = leadSize;
						num += 1U;
						ptr += 8L / (long)sizeof(_DIMENSION);
					}
					while (num < count);
				}
				return array;
			}
			return null;
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00016758 File Offset: 0x00015B58
		public unsafe static _DIMENSION* SizeToDimension(LeadSize[] size)
		{
			if (size != null)
			{
				int num = size.Length;
				if (num > 0)
				{
					ulong num2 = (ulong)((long)num);
					_DIMENSION* ptr = <Module>.new[]((num2 > 2305843009213693951UL) ? ulong.MaxValue : (num2 * 8UL), ref <Module>.std.nothrow);
					if (ptr != null)
					{
						LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)ptr, 65, (char*)(&<Module>.??_C@_1DC@GKAKJDFP@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAd?$AAe?$AAc?$AAs?$AAT?$AAo?$AAo?$AAl?$AAs?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
						int num3 = 0;
						if (0 < size.Length)
						{
							_DIMENSION* ptr2 = ptr;
							do
							{
								*(int*)ptr2 = size[num3].Width;
								*(int*)(ptr2 + 4L / (long)sizeof(_DIMENSION)) = size[num3].Height;
								num3++;
								ptr2 += 8L / (long)sizeof(_DIMENSION);
							}
							while (num3 < size.Length);
						}
						return ptr;
					}
					throw new RasterException(RasterExceptionCode.NoMemory);
				}
			}
			return null;
		}
	}
}
