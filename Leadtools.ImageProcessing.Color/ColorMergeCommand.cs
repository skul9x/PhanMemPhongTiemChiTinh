using System;
using Leadtools.Internal;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x0200022B RID: 555
	public class ColorMergeCommand : RasterCommand
	{
		// Token: 0x06000431 RID: 1073 RVA: 0x000071D4 File Offset: 0x000065D4
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			this._destinationImage = null;
			int num = (this.Type == ColorMergeCommandType.Cmyk) ? 4 : 3;
			if (num != image.PageCount)
			{
				return -13;
			}
			_BITMAPHANDLE* ptr = <Module>.@new(284UL, ref <Module>.std.nothrow);
			if (ptr != null)
			{
				LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)ptr, 50, (char*)(&<Module>.??_C@_1DO@NMMKCHEE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAM?$AAe?$AAr?$AAg?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			}
			_BITMAPHANDLE* ptr2 = ptr;
			if (ptr == null)
			{
				return -1;
			}
			ulong num2 = (ulong)((long)num);
			_BITMAPHANDLE** ptr3 = <Module>.new[]((num2 > 2305843009213693951UL) ? ulong.MaxValue : (num2 * 8UL), ref <Module>.std.nothrow);
			if (ptr3 != null)
			{
				LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)ptr3, 54, (char*)(&<Module>.??_C@_1DO@NMMKCHEE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAM?$AAe?$AAr?$AAg?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
			}
			_BITMAPHANDLE** ptr4 = ptr3;
			if (ptr3 == null)
			{
				LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)ptr, 57, (char*)(&<Module>.??_C@_1DO@NMMKCHEE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAM?$AAe?$AAr?$AAg?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				<Module>.delete((void*)ptr);
				return -1;
			}
			HBITMAPLIST__* hList = (HBITMAPLIST__*)image.BitmapList.ToPointer();
			int num3 = 0;
			long num4 = 0L;
			long num5 = (long)num;
			if (0L < num5)
			{
				do
				{
					_BITMAPHANDLE* ptr5 = <Module>.@new(284UL, ref <Module>.std.nothrow);
					if (ptr5 != null)
					{
						LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)ptr5, 73, (char*)(&<Module>.??_C@_1DO@NMMKCHEE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAM?$AAe?$AAr?$AAg?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
					}
					*(long*)(num4 * 8L / (long)sizeof(_BITMAPHANDLE*) + ptr3) = ptr5;
					if (ptr5 == null)
					{
						goto IL_11E;
					}
					LtKrnExports.L_GetBitmapListItem((void*)hList, (uint)num3, (void*)ptr5, 284U);
					num3++;
					num4 += 1L;
				}
				while (num4 < num5);
				goto IL_181;
				IL_11E:
				LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)ptr, 76, (char*)(&<Module>.??_C@_1DO@NMMKCHEE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAM?$AAe?$AAr?$AAg?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				<Module>.delete((void*)ptr);
				long num6 = 0L;
				if (0L < num4)
				{
					do
					{
						_BITMAPHANDLE* ptr6 = *(long*)(num6 * 8L / (long)sizeof(_BITMAPHANDLE*) + ptr3);
						if (ptr6 != null)
						{
							LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)ptr6, 78, (char*)(&<Module>.??_C@_1DO@NMMKCHEE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAM?$AAe?$AAr?$AAg?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
						}
						<Module>.delete((void*)ptr6);
						num6 += 1L;
					}
					while (num6 < num4);
				}
				LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr3, 79, (char*)(&<Module>.??_C@_1DO@NMMKCHEE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAM?$AAe?$AAr?$AAg?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				<Module>.delete[]((void*)ptr3);
				return -1;
			}
			IL_181:
			int result;
			try
			{
				<Module>.LT_Namespace.L_SetMemory<struct\u0020_BITMAPHANDLE>(ptr, 0, 284UL);
				int num7 = <Module>.L_ColorMergeBitmap(ptr, ptr3, 284U, (uint)this.Type);
				if (num7 == 1)
				{
					IntPtr bitmapHandle = new IntPtr((void*)ptr);
					this._destinationImage = RasterImage.CreateFromBitmapHandle(bitmapHandle);
				}
				result = num7;
			}
			finally
			{
				long num8 = 0L;
				if (0L < num5)
				{
					int num9 = 1;
					do
					{
						image.Page = num9;
						image.UpdateCurrentBitmapHandle();
						_BITMAPHANDLE* ptr7 = *(long*)(num8 * 8L / (long)sizeof(_BITMAPHANDLE*) + ptr4);
						if (ptr7 != null)
						{
							LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)ptr7, 102, (char*)(&<Module>.??_C@_1DO@NMMKCHEE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAM?$AAe?$AAr?$AAg?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
						}
						<Module>.delete((void*)ptr7);
						num9++;
						num8 += 1L;
					}
					while (num8 < num5);
				}
				if (ptr4 != null)
				{
					LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr4, 104, (char*)(&<Module>.??_C@_1DO@NMMKCHEE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAM?$AAe?$AAr?$AAg?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				}
				<Module>.delete[]((void*)ptr4);
				if (ptr2 != null)
				{
					LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)ptr2, 105, (char*)(&<Module>.??_C@_1DO@NMMKCHEE@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAM?$AAe?$AAr?$AAg?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp?$AAp?$AA?$AA@));
				}
				<Module>.delete((void*)ptr2);
			}
			return result;
		}

		// Token: 0x06000432 RID: 1074 RVA: 0x00007160 File Offset: 0x00006560
		public ColorMergeCommand(ColorMergeCommandType type)
		{
			this._destinationImage = null;
			this._type = type;
		}

		// Token: 0x06000433 RID: 1075 RVA: 0x0000713C File Offset: 0x0000653C
		public ColorMergeCommand()
		{
			this._destinationImage = null;
			this._type = ColorMergeCommandType.Rgb;
		}

		// Token: 0x06000434 RID: 1076 RVA: 0x00007184 File Offset: 0x00006584
		public override string ToString()
		{
			return "Color Merge";
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00007198 File Offset: 0x00006598
		public RasterImage DestinationImage
		{
			get
			{
				return this._destinationImage;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x000071AC File Offset: 0x000065AC
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x000071C0 File Offset: 0x000065C0
		public ColorMergeCommandType Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x0400054C RID: 1356
		private RasterImage _destinationImage;

		// Token: 0x0400054D RID: 1357
		private ColorMergeCommandType _type;
	}
}
