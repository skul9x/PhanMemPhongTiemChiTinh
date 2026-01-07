using System;
using System.Runtime.InteropServices;

namespace Leadtools.ImageProcessing
{
	// Token: 0x020002C3 RID: 707
	public class PremultiplyAlphaValuesCommand : RasterCommand
	{
		// Token: 0x06000A00 RID: 2560 RVA: 0x0001A270 File Offset: 0x00019670
		public PremultiplyAlphaValuesCommand([MarshalAs(UnmanagedType.U1)] bool convertToPremultipliedValues)
		{
			this.a = convertToPremultipliedValues;
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x0001A254 File Offset: 0x00019654
		public PremultiplyAlphaValuesCommand()
		{
			this.a = true;
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x0001A218 File Offset: 0x00019618
		public override string ToString()
		{
			return "Premultiply Alpha Values";
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x0001A22C File Offset: 0x0001962C
		// (set) Token: 0x06000A04 RID: 2564 RVA: 0x0001A240 File Offset: 0x00019640
		public bool ConvertToPremultipliedValues
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this.a;
			}
			[param: MarshalAs(UnmanagedType.U1)]
			set
			{
				this.a = value;
			}
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x0001A28C File Offset: 0x0001968C
		protected unsafe override int RunCommand(RasterImage image, IntPtr bitmap, ref RasterImageChangedFlags changedFlags)
		{
			int num = 1;
			_BITMAPHANDLE* ptr = (_BITMAPHANDLE*)bitmap.ToPointer();
			int num2 = *(int*)(ptr + 28L / (long)sizeof(_BITMAPHANDLE));
			int num3 = *(int*)(ptr + 24L / (long)sizeof(_BITMAPHANDLE));
			uint num4 = (uint)(*(int*)(ptr + 32L / (long)sizeof(_BITMAPHANDLE)));
			byte* ptr2 = <Module>.L_LocalAlloc((ulong)((long)image.BytesPerLine), 1UL, 27, (char*)(&<Module>.??_C@_1FG@NGMKOOMA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAP?$AAr?$AAe?$AAm?$AAu?$AAl?$AAt?$AAi?$AAp?$AAl?$AAy?$AAA?$AAl?$AAp?$AAh?$AAa?$AAV?$AAa?$AAl?$AAu?$AAe?$AAs?$AAC@));
			if (ptr2 == null)
			{
				return -1;
			}
			int result;
			try
			{
				<Module>.L_IntAccessBitmap(ptr, null);
				if (this.a)
				{
					for (int i = 0; i < num3; i++)
					{
						ulong num5 = (ulong)num4;
						<Module>.L_GetBitmapRow(ptr, ptr2, i, num5);
						<Module>.L_ConvertToPremultipliedAlpha(num2, ptr2, num4);
						<Module>.L_PutBitmapRow(ptr, ptr2, i, num5);
					}
				}
				else
				{
					for (int j = 0; j < num3; j++)
					{
						ulong num6 = (ulong)num4;
						<Module>.L_GetBitmapRow(ptr, ptr2, j, num6);
						<Module>.L_ConvertFromPremultipliedAlpha(num2, ptr2, num4);
						<Module>.L_PutBitmapRow(ptr, ptr2, j, num6);
					}
				}
				<Module>.L_LocalFree((void*)ptr2, 54, (char*)(&<Module>.??_C@_1FG@NGMKOOMA@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAP?$AAr?$AAe?$AAm?$AAu?$AAl?$AAt?$AAi?$AAp?$AAl?$AAy?$AAA?$AAl?$AAp?$AAh?$AAa?$AAV?$AAa?$AAl?$AAu?$AAe?$AAs?$AAC@));
				<Module>.L_IntReleaseBitmap(ptr, 1, 1);
				result = num;
			}
			finally
			{
				changedFlags |= RasterImageChangedFlags.Data;
			}
			return result;
		}

		// Token: 0x04000B3D RID: 2877
		private bool a;
	}
}
