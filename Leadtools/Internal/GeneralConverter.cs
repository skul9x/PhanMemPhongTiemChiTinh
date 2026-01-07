using System;

namespace Leadtools.Internal
{
	// Token: 0x02000266 RID: 614
	internal static class GeneralConverter
	{
		// Token: 0x060008D0 RID: 2256 RVA: 0x0001EA88 File Offset: 0x0001DE88
		public unsafe static IntPtr ConvertPoint(RasterCollection<LeadPoint> src)
		{
			if (src == null || src.Count <= 0)
			{
				return IntPtr.Zero;
			}
			ulong num = (ulong)((long)src.Count);
			tagPOINT* ptr = <Module>.new[]((num > 2305843009213693951UL) ? ulong.MaxValue : (num * 8UL), ref <Module>.std.nothrow);
			if (ptr != null)
			{
				<Module>.L_ResourceAdd((RESOURCE_TYPE)5, (void*)ptr, 103, (char*)(&<Module>.??_C@_1DM@BBKGANIE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAe?$AAn?$AAe?$AAr?$AAa?$AAl?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAt?$AAe?$AAr?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			}
			IntPtr intPtr = new IntPtr((void*)ptr);
			if (intPtr == IntPtr.Zero)
			{
				throw new RasterException(RasterExceptionCode.NoMemory);
			}
			GeneralConverter.ConvertPoint(src, intPtr);
			return intPtr;
		}

		// Token: 0x060008D1 RID: 2257 RVA: 0x0001EA20 File Offset: 0x0001DE20
		public unsafe static void ConvertPoint(RasterCollection<LeadPoint> src, IntPtr dest)
		{
			if (src != null && src.Count > 0)
			{
				tagPOINT* ptr = (tagPOINT*)dest.ToPointer();
				int num = 0;
				if (0 < src.Count)
				{
					tagPOINT* ptr2 = ptr;
					do
					{
						*(int*)ptr2 = src[num].X;
						LeadPoint leadPoint = src[num];
						*(int*)(ptr2 + 4L / (long)sizeof(tagPOINT)) = leadPoint.Y;
						num++;
						ptr2 += 8L / (long)sizeof(tagPOINT);
					}
					while (num < src.Count);
				}
			}
		}

		// Token: 0x060008D2 RID: 2258 RVA: 0x0001E9CC File Offset: 0x0001DDCC
		public unsafe static void ConvertPoint(IntPtr src, int count, RasterCollection<LeadPoint> dest)
		{
			if (count > 0)
			{
				tagPOINT* ptr = (tagPOINT*)src.ToPointer();
				long num = 0L;
				long num2 = (long)count;
				if (0L < num2)
				{
					do
					{
						long num3 = num * 8L;
						LeadPoint leadPoint = new LeadPoint(*(int*)(num3 / (long)sizeof(tagPOINT) + ptr), *(int*)(ptr + num3 / (long)sizeof(tagPOINT) + 4L / (long)sizeof(tagPOINT)));
						dest.Add(leadPoint);
						num += 1L;
					}
					while (num < num2);
				}
			}
			else
			{
				dest.Clear();
			}
		}

		// Token: 0x060008D3 RID: 2259 RVA: 0x0001E950 File Offset: 0x0001DD50
		public unsafe static IntPtr ConvertPoint(LeadPoint[] src)
		{
			if (src != null)
			{
				int num = src.Length;
				if (num > 0)
				{
					ulong num2 = (ulong)((long)num);
					tagPOINT* ptr = <Module>.new[]((num2 > 2305843009213693951UL) ? ulong.MaxValue : (num2 * 8UL), ref <Module>.std.nothrow);
					if (ptr != null)
					{
						<Module>.L_ResourceAdd((RESOURCE_TYPE)5, (void*)ptr, 59, (char*)(&<Module>.??_C@_1DM@BBKGANIE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAe?$AAn?$AAe?$AAr?$AAa?$AAl?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAt?$AAe?$AAr?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
					}
					IntPtr intPtr = new IntPtr((void*)ptr);
					if (intPtr == IntPtr.Zero)
					{
						throw new RasterException(RasterExceptionCode.NoMemory);
					}
					GeneralConverter.ConvertPoint(src, intPtr);
					return intPtr;
				}
			}
			return IntPtr.Zero;
		}

		// Token: 0x060008D4 RID: 2260 RVA: 0x0001E92C File Offset: 0x0001DD2C
		public static LeadPoint[] ConvertPoint(IntPtr src, int count)
		{
			if (count > 0)
			{
				LeadPoint[] array = new LeadPoint[count];
				GeneralConverter.ConvertPoint(src, array);
				return array;
			}
			return null;
		}

		// Token: 0x060008D5 RID: 2261 RVA: 0x0001E8E0 File Offset: 0x0001DCE0
		public unsafe static void ConvertPoint(IntPtr src, LeadPoint[] dest)
		{
			tagPOINT* ptr = (tagPOINT*)src.ToPointer();
			if (ptr != null)
			{
				int num = 0;
				if (0 < dest.Length)
				{
					tagPOINT* ptr2 = ptr;
					do
					{
						LeadPoint leadPoint = new LeadPoint(*(int*)ptr2, *(int*)(ptr2 + 4L / (long)sizeof(tagPOINT)));
						dest[num] = leadPoint;
						num++;
						ptr2 += 8L / (long)sizeof(tagPOINT);
					}
					while (num < dest.Length);
				}
			}
		}

		// Token: 0x060008D6 RID: 2262 RVA: 0x0001E890 File Offset: 0x0001DC90
		public unsafe static void ConvertPoint(LeadPoint[] src, IntPtr dest)
		{
			tagPOINT* ptr = (tagPOINT*)dest.ToPointer();
			if (src != null)
			{
				int num = 0;
				if (0 < src.Length)
				{
					tagPOINT* ptr2 = ptr;
					do
					{
						*(int*)ptr2 = src[num].X;
						*(int*)(ptr2 + 4L / (long)sizeof(tagPOINT)) = src[num].Y;
						num++;
						ptr2 += 8L / (long)sizeof(tagPOINT);
					}
					while (num < src.Length);
				}
			}
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x0001E864 File Offset: 0x0001DC64
		public unsafe static void ConvertPoint(LeadPoint src, IntPtr dest)
		{
			tagPOINT* ptr = (tagPOINT*)dest.ToPointer();
			*(int*)ptr = src.X;
			*(int*)(ptr + 4L / (long)sizeof(tagPOINT)) = src.Y;
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x0001E840 File Offset: 0x0001DC40
		public unsafe static LeadPoint ConvertPoint(IntPtr src)
		{
			tagPOINT* ptr = (tagPOINT*)src.ToPointer();
			LeadPoint result = new LeadPoint(*(int*)ptr, *(int*)(ptr + 4L / (long)sizeof(tagPOINT)));
			return result;
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x0001EE1C File Offset: 0x0001E21C
		public unsafe static IntPtr ConvertRect(RasterCollection<LeadRect> src)
		{
			if (src == null || src.Count <= 0)
			{
				return IntPtr.Zero;
			}
			ulong num = (ulong)((long)src.Count);
			tagRECT* ptr = <Module>.new[]((num > 1152921504606846975UL) ? ulong.MaxValue : (num * 16UL), ref <Module>.std.nothrow);
			if (ptr != null)
			{
				<Module>.L_ResourceAdd((RESOURCE_TYPE)5, (void*)ptr, 219, (char*)(&<Module>.??_C@_1DM@BBKGANIE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAe?$AAn?$AAe?$AAr?$AAa?$AAl?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAt?$AAe?$AAr?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			}
			IntPtr intPtr = new IntPtr((void*)ptr);
			if (intPtr == IntPtr.Zero)
			{
				throw new RasterException(RasterExceptionCode.NoMemory);
			}
			GeneralConverter.ConvertRect(src, intPtr);
			return intPtr;
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x0001ED80 File Offset: 0x0001E180
		public unsafe static void ConvertRect(RasterCollection<LeadRect> src, IntPtr dest)
		{
			if (src != null && src.Count > 0)
			{
				tagRECT* ptr = (tagRECT*)dest.ToPointer();
				int num = 0;
				if (0 < src.Count)
				{
					tagRECT* ptr2 = ptr + 8L / (long)sizeof(tagRECT);
					do
					{
						LeadRect leadRect = src[num];
						*(int*)(ptr2 - 8L / (long)sizeof(tagRECT)) = leadRect.X;
						LeadRect leadRect2 = src[num];
						*(int*)(ptr2 - 4L / (long)sizeof(tagRECT)) = leadRect2.Y;
						*(int*)ptr2 = src[num].Right;
						LeadRect leadRect3 = src[num];
						*(int*)(ptr2 + 4L / (long)sizeof(tagRECT)) = leadRect3.Bottom;
						num++;
						ptr2 += 16L / (long)sizeof(tagRECT);
					}
					while (num < src.Count);
				}
			}
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x0001ED0C File Offset: 0x0001E10C
		public unsafe static void ConvertRect(IntPtr src, int count, RasterCollection<LeadRect> dest)
		{
			if (count > 0)
			{
				tagRECT* ptr = (tagRECT*)src.ToPointer();
				long num = (long)count;
				if (0L < num)
				{
					tagRECT* ptr2 = ptr + 12L / (long)sizeof(tagRECT);
					ulong num2 = (ulong)num;
					do
					{
						int num3 = *(int*)(ptr2 - 8L / (long)sizeof(tagRECT));
						int num4 = *(int*)(ptr2 - 12L / (long)sizeof(tagRECT));
						LeadRect leadRect = new LeadRect(num4, num3, *(int*)(ptr2 - 4L / (long)sizeof(tagRECT)) - num4, *(int*)ptr2 - num3);
						LeadRect leadRect2 = leadRect;
						dest.Add(leadRect2);
						ptr2 += 16L / (long)sizeof(tagRECT);
						num2 -= 1UL;
					}
					while (num2 > 0UL);
				}
			}
			else
			{
				dest.Clear();
			}
		}

		// Token: 0x060008DC RID: 2268 RVA: 0x0001EC8C File Offset: 0x0001E08C
		public unsafe static IntPtr ConvertRect(LeadRect[] src)
		{
			if (src != null)
			{
				int num = src.Length;
				if (num > 0)
				{
					ulong num2 = (ulong)((long)num);
					tagRECT* ptr = <Module>.new[]((num2 > 1152921504606846975UL) ? ulong.MaxValue : (num2 * 16UL), ref <Module>.std.nothrow);
					if (ptr != null)
					{
						<Module>.L_ResourceAdd((RESOURCE_TYPE)5, (void*)ptr, 170, (char*)(&<Module>.??_C@_1DM@BBKGANIE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAG?$AAe?$AAn?$AAe?$AAr?$AAa?$AAl?$AAC?$AAo?$AAn?$AAv?$AAe?$AAr?$AAt?$AAe?$AAr?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
					}
					IntPtr intPtr = new IntPtr((void*)ptr);
					if (intPtr == IntPtr.Zero)
					{
						throw new RasterException(RasterExceptionCode.NoMemory);
					}
					GeneralConverter.ConvertRect(src, intPtr);
					return intPtr;
				}
			}
			return IntPtr.Zero;
		}

		// Token: 0x060008DD RID: 2269 RVA: 0x0001EC68 File Offset: 0x0001E068
		public static LeadRect[] ConvertRect(IntPtr src, int count)
		{
			if (count > 0)
			{
				LeadRect[] array = new LeadRect[count];
				GeneralConverter.ConvertRect(src, array);
				return array;
			}
			return null;
		}

		// Token: 0x060008DE RID: 2270 RVA: 0x0001EBFC File Offset: 0x0001DFFC
		public unsafe static void ConvertRect(IntPtr src, LeadRect[] dest)
		{
			if (dest != null)
			{
				tagRECT* ptr = (tagRECT*)src.ToPointer();
				int num = 0;
				if (0 < dest.Length)
				{
					tagRECT* ptr2 = ptr + 12L / (long)sizeof(tagRECT);
					do
					{
						int num2 = *(int*)(ptr2 - 8L / (long)sizeof(tagRECT));
						int num3 = *(int*)(ptr2 - 12L / (long)sizeof(tagRECT));
						LeadRect leadRect = new LeadRect(num3, num2, *(int*)(ptr2 - 4L / (long)sizeof(tagRECT)) - num3, *(int*)ptr2 - num2);
						LeadRect leadRect2 = leadRect;
						dest[num] = leadRect2;
						num++;
						ptr2 += 16L / (long)sizeof(tagRECT);
					}
					while (num < dest.Length);
				}
			}
		}

		// Token: 0x060008DF RID: 2271 RVA: 0x0001EB88 File Offset: 0x0001DF88
		public unsafe static void ConvertRect(LeadRect[] src, IntPtr dest)
		{
			if (src != null)
			{
				tagRECT* ptr = (tagRECT*)dest.ToPointer();
				int num = 0;
				if (0 < src.Length)
				{
					tagRECT* ptr2 = ptr + 8L / (long)sizeof(tagRECT);
					do
					{
						*(int*)(ptr2 - 8L / (long)sizeof(tagRECT)) = src[num].X;
						*(int*)(ptr2 - 4L / (long)sizeof(tagRECT)) = src[num].Y;
						*(int*)ptr2 = src[num].Right;
						*(int*)(ptr2 + 4L / (long)sizeof(tagRECT)) = src[num].Bottom;
						num++;
						ptr2 += 16L / (long)sizeof(tagRECT);
					}
					while (num < src.Length);
				}
			}
		}

		// Token: 0x060008E0 RID: 2272 RVA: 0x0001EB44 File Offset: 0x0001DF44
		public unsafe static void ConvertRect(LeadRect src, IntPtr dest)
		{
			tagRECT* ptr = (tagRECT*)dest.ToPointer();
			*(int*)ptr = src.X;
			*(int*)(ptr + 4L / (long)sizeof(tagRECT)) = src.Y;
			*(int*)(ptr + 8L / (long)sizeof(tagRECT)) = src.Right;
			*(int*)(ptr + 12L / (long)sizeof(tagRECT)) = src.Bottom;
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x0001EB0C File Offset: 0x0001DF0C
		public unsafe static LeadRect ConvertRect(IntPtr src)
		{
			tagRECT* ptr = (tagRECT*)src.ToPointer();
			int num = *(int*)(ptr + 4L / (long)sizeof(tagRECT));
			int num2 = *(int*)ptr;
			LeadRect result = new LeadRect(num2, num, *(int*)(ptr + 8L / (long)sizeof(tagRECT)) - num2, *(int*)(ptr + 12L / (long)sizeof(tagRECT)) - num);
			return result;
		}
	}
}
