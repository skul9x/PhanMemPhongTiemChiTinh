using System;
using Leadtools.Internal;

namespace Leadtools.ImageProcessing.Color
{
	// Token: 0x02000231 RID: 561
	public class ColorSeparateCommand : RasterCommand
	{
		// Token: 0x0600044D RID: 1101 RVA: 0x00007960 File Offset: 0x00006D60
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			this._destinationImage = null;
			int num = (this._type == ColorSeparateCommandType.Cmyk) ? 4 : 3;
			int num2 = num;
			ulong num3 = (ulong)((long)num);
			_BITMAPHANDLE** ptr = <Module>.new[]((num3 > 2305843009213693951UL) ? ulong.MaxValue : (num3 * 8UL), ref <Module>.std.nothrow);
			if (ptr != null)
			{
				LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)5, (void*)ptr, 46, (char*)(&<Module>.??_C@_1EE@HHMDDAII@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAS?$AAe?$AAp?$AAa?$AAr?$AAa?$AAt?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp@));
			}
			_BITMAPHANDLE** ptr2 = ptr;
			if (ptr == null)
			{
				return -1;
			}
			long num4 = 0L;
			long num5 = (long)num;
			if (0L < num5)
			{
				do
				{
					_BITMAPHANDLE* ptr3 = <Module>.@new(284UL, ref <Module>.std.nothrow);
					if (ptr3 != null)
					{
						LtSystemExports.L_ResourceAdd((RESOURCE_TYPE)4, (void*)ptr3, 52, (char*)(&<Module>.??_C@_1EE@HHMDDAII@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAS?$AAe?$AAp?$AAa?$AAr?$AAa?$AAt?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp@));
					}
					*(long*)(num4 * 8L / (long)sizeof(_BITMAPHANDLE*) + ptr) = ptr3;
					if (ptr3 == null)
					{
						goto IL_AE;
					}
					num4 += 1L;
				}
				while (num4 < num5);
				goto IL_FD;
				IL_AE:
				long num6 = 0L;
				if (0L < num4)
				{
					do
					{
						_BITMAPHANDLE* ptr4 = *(long*)(num6 * 8L / (long)sizeof(_BITMAPHANDLE*) + ptr);
						if (ptr4 != null)
						{
							LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)ptr4, 56, (char*)(&<Module>.??_C@_1EE@HHMDDAII@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAS?$AAe?$AAp?$AAa?$AAr?$AAa?$AAt?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp@));
						}
						<Module>.delete((void*)ptr4);
						num6 += 1L;
					}
					while (num6 < num4);
				}
				LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr, 57, (char*)(&<Module>.??_C@_1EE@HHMDDAII@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAS?$AAe?$AAp?$AAa?$AAr?$AAa?$AAt?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp@));
				<Module>.delete[]((void*)ptr);
				return -1;
			}
			IL_FD:
			int result;
			try
			{
				int num7 = <Module>.L_ColorSeparateBitmap((_BITMAPHANDLE*)bitmap.ToPointer(), ptr, 284U, (uint)this.Type);
				if (num7 == 1)
				{
					IntPtr bitmapHandle = new IntPtr(*(long*)ptr);
					this._destinationImage = RasterImage.CreateFromBitmapHandle(bitmapHandle);
					for (int i = 1; i < num2; i++)
					{
						IntPtr bitmapHandle2 = new IntPtr(*(long*)((long)i * 8L + ptr2 / 8));
						RasterImage image2 = RasterImage.CreateFromBitmapHandle(bitmapHandle2);
						this._destinationImage.AddPage(image2);
					}
				}
				result = num7;
			}
			finally
			{
				long num8 = 0L;
				if (0L < num5)
				{
					do
					{
						_BITMAPHANDLE* ptr5 = *(long*)(num8 * 8L / (long)sizeof(_BITMAPHANDLE*) + ptr2);
						if (ptr5 != null)
						{
							LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)4, (void*)ptr5, 83, (char*)(&<Module>.??_C@_1EE@HHMDDAII@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAS?$AAe?$AAp?$AAa?$AAr?$AAa?$AAt?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp@));
						}
						<Module>.delete((void*)ptr5);
						num8 += 1L;
					}
					while (num8 < num5);
				}
				if (ptr2 != null)
				{
					LtSystemExports.L_ResourceRemove((RESOURCE_TYPE)5, (void*)ptr2, 84, (char*)(&<Module>.??_C@_1EE@HHMDDAII@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAC?$AAo?$AAl?$AAo?$AAr?$AAS?$AAe?$AAp?$AAa?$AAr?$AAa?$AAt?$AAe?$AAC?$AAo?$AAm?$AAm?$AAa?$AAn?$AAd?$AA?4?$AAc?$AAp@));
				}
				<Module>.delete[]((void*)ptr2);
			}
			return result;
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x000078EC File Offset: 0x00006CEC
		public ColorSeparateCommand(ColorSeparateCommandType type)
		{
			this._destinationImage = null;
			this._type = type;
		}

		// Token: 0x0600044F RID: 1103 RVA: 0x000078C8 File Offset: 0x00006CC8
		public ColorSeparateCommand()
		{
			this._destinationImage = null;
			this._type = ColorSeparateCommandType.Rgb;
		}

		// Token: 0x06000450 RID: 1104 RVA: 0x00007910 File Offset: 0x00006D10
		public override string ToString()
		{
			return "Color Separate";
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x00007924 File Offset: 0x00006D24
		public RasterImage DestinationImage
		{
			get
			{
				return this._destinationImage;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x00007938 File Offset: 0x00006D38
		// (set) Token: 0x06000453 RID: 1107 RVA: 0x0000794C File Offset: 0x00006D4C
		public ColorSeparateCommandType Type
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

		// Token: 0x0400055F RID: 1375
		private RasterImage _destinationImage;

		// Token: 0x04000560 RID: 1376
		private ColorSeparateCommandType _type;
	}
}
