using System;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace Leadtools
{
	// Token: 0x02000219 RID: 537
	internal class BitmapHandleSerializer
	{
		// Token: 0x060005A7 RID: 1447 RVA: 0x00001D60 File Offset: 0x00001160
		public unsafe static int Serialize(_BITMAPHANDLE* bitmapHandle, string serializeName, SerializationInfo info, StreamingContext context)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			if (*(long*)(bitmapHandle + 80L / (long)sizeof(_BITMAPHANDLE)) != 0L)
			{
				<Module>.L_StopDithering(bitmapHandle);
			}
			info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_Width"
			}), *(int*)(bitmapHandle + 20L / (long)sizeof(_BITMAPHANDLE)));
			info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_Height"
			}), *(int*)(bitmapHandle + 24L / (long)sizeof(_BITMAPHANDLE)));
			info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_BitsPerPixel"
			}), *(int*)(bitmapHandle + 28L / (long)sizeof(_BITMAPHANDLE)));
			info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_Order"
			}), *(int*)(bitmapHandle + 68L / (long)sizeof(_BITMAPHANDLE)));
			info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_ViewPerspective"
			}), *(int*)(bitmapHandle + 64L / (long)sizeof(_BITMAPHANDLE)));
			BitmapHandleSerializer.a(info, string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_pPalette"
			}), *(long*)(bitmapHandle + 56L / (long)sizeof(_BITMAPHANDLE)), *(int*)(bitmapHandle + 52L / (long)sizeof(_BITMAPHANDLE)));
			int num = BitmapHandleSerializer.a(bitmapHandle, serializeName, info, invariantCulture);
			if (num == 1)
			{
				long value = *(long*)(bitmapHandle + 36L / (long)sizeof(_BITMAPHANDLE));
				info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_CurrentPos"
				}), value);
				info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_CurrentRow"
				}), *(int*)(bitmapHandle + 44L / (long)sizeof(_BITMAPHANDLE)));
				info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_FlagsCompressed"
				}), (uint)(*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE))) >> 8 & 1U);
				info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_FlagsSuperCompressed"
				}), (uint)(*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE))) >> 15 & 1U);
				info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_FlagsDiskMemory"
				}), (uint)(*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE))) >> 2 & 1U);
				info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_FlagsTiled"
				}), (uint)(*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE))) >> 14 & 1U);
				info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_FlagsProgressiveAvailable"
				}), (uint)(*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE))) >> 3 & 1U);
				info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_FlagsInterlaced"
				}), (uint)(*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE))) >> 5 & 1U);
				info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_FlagsWaitUserInput"
				}), (uint)(*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE))) >> 6 & 1U);
				info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_FlagsTransparency"
				}), (uint)(*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE))) >> 7 & 1U);
				info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_FlagsSigned"
				}), (uint)(*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE))) >> 9 & 1U);
				info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_FlagsUseLUT"
				}), (uint)(*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE))) >> 11 & 1U);
				info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_FlagsUsePaintLUT"
				}), (uint)(*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE))) >> 13 & 1U);
				info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_FlagsNoClip"
				}), (uint)(*(ushort*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE) + 2L / (long)sizeof(_BITMAPHANDLE)) & 1));
				info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_DitheringMethod"
				}), (uint)(*(int*)(bitmapHandle + 88L / (long)sizeof(_BITMAPHANDLE))));
				num = BitmapHandleSerializer.c(info, string.Format(invariantCulture, "{0}{1}", new object[]
				{
					serializeName,
					"_pRgnInfo"
				}), bitmapHandle);
				if (num == 1)
				{
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_XResolution"
					}), *(int*)(bitmapHandle + 100L / (long)sizeof(_BITMAPHANDLE)));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_YResolution"
					}), *(int*)(bitmapHandle + 104L / (long)sizeof(_BITMAPHANDLE)));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_Left"
					}), *(int*)(bitmapHandle + 108L / (long)sizeof(_BITMAPHANDLE)));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_Top"
					}), *(int*)(bitmapHandle + 112L / (long)sizeof(_BITMAPHANDLE)));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_Delay"
					}), (uint)(*(int*)(bitmapHandle + 116L / (long)sizeof(_BITMAPHANDLE))));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_Background"
					}), (uint)(*(int*)(bitmapHandle + 120L / (long)sizeof(_BITMAPHANDLE))));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_Transparency"
					}), (uint)(*(int*)(bitmapHandle + 124L / (long)sizeof(_BITMAPHANDLE))));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_DisposalMethod"
					}), (uint)(*(int*)(bitmapHandle + 128L / (long)sizeof(_BITMAPHANDLE))));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_LowBit"
					}), *(int*)(bitmapHandle + 132L / (long)sizeof(_BITMAPHANDLE)));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_HighBit"
					}), *(int*)(bitmapHandle + 136L / (long)sizeof(_BITMAPHANDLE)));
					BitmapHandleSerializer.a(info, string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_pLUT"
					}), *(long*)(bitmapHandle + 140L / (long)sizeof(_BITMAPHANDLE)), *(int*)(bitmapHandle + 148L / (long)sizeof(_BITMAPHANDLE)));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_MinVal"
					}), *(int*)(bitmapHandle + 160L / (long)sizeof(_BITMAPHANDLE)));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_MaxVal"
					}), *(int*)(bitmapHandle + 164L / (long)sizeof(_BITMAPHANDLE)));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_PaintLowBit"
					}), *(int*)(bitmapHandle + 168L / (long)sizeof(_BITMAPHANDLE)));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_PaintHighBit"
					}), *(int*)(bitmapHandle + 172L / (long)sizeof(_BITMAPHANDLE)));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_PaintGamma"
					}), (uint)(*(int*)(bitmapHandle + 176L / (long)sizeof(_BITMAPHANDLE))));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_PaintContrast"
					}), *(int*)(bitmapHandle + 180L / (long)sizeof(_BITMAPHANDLE)));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_PaintIntensity"
					}), *(int*)(bitmapHandle + 184L / (long)sizeof(_BITMAPHANDLE)));
					BitmapHandleSerializer.a(info, string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_pPaintLUT"
					}), *(long*)(bitmapHandle + 188L / (long)sizeof(_BITMAPHANDLE)));
					string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_pOverlaysInfo"
					});
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_Reserved"
					}), (uint)(*(int*)(bitmapHandle + 280L / (long)sizeof(_BITMAPHANDLE))));
					info.AddValue(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_originalFormat"
					}), *(int*)(bitmapHandle + 204L / (long)sizeof(_BITMAPHANDLE)));
					if (*(int*)bitmapHandle > 228)
					{
						BitmapHandleSerializer.a(info, string.Format(invariantCulture, "{0}{1}", new object[]
						{
							serializeName,
							"_pLUT16"
						}), *(long*)(bitmapHandle + 228L / (long)sizeof(_BITMAPHANDLE)), *(int*)(bitmapHandle + 224L / (long)sizeof(_BITMAPHANDLE)));
						BitmapHandleSerializer.a(info, string.Format(invariantCulture, "{0}{1}", new object[]
						{
							serializeName,
							"_pPaintLUT16"
						}), *(long*)(bitmapHandle + 236L / (long)sizeof(_BITMAPHANDLE)));
					}
				}
			}
			return num;
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0000344C File Offset: 0x0000284C
		private unsafe static void a(SerializationInfo A_0, string A_1, tagRGBQUAD* A_2, int A_3)
		{
			IntPtr src = new IntPtr((void*)A_2);
			RasterColor[] value = RasterColor.Convert(src, A_3);
			A_0.AddValue(A_1, value, typeof(RasterColor[]));
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x000034A0 File Offset: 0x000028A0
		private unsafe static void a(SerializationInfo A_0, string A_1, byte* A_2)
		{
			byte[] array = new byte[256];
			ref byte byte& = (array == null) ? 0L : ref array[0];
			try
			{
				<Module>.L_MemoryCopy(ref byte&, (void*)A_2, 256UL);
			}
			catch
			{
				throw;
			}
			A_0.AddValue(A_1, array);
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x000036C8 File Offset: 0x00002AC8
		private unsafe static int c(SerializationInfo A_0, string A_1, _BITMAPHANDLE* A_2)
		{
			int num = 1;
			if (<Module>.L_BitmapHasRgn(A_2) != null)
			{
				num = <Module>.L_GetBitmapRgnData(A_2, null, 0, null);
				if (num >= 0)
				{
					byte[] array = new byte[num];
					ref byte byte& = (array == null) ? 0L : ref array[0];
					try
					{
						num = <Module>.L_GetBitmapRgnData(A_2, null, array.Length, ref byte&);
						if (num >= 0)
						{
							A_0.AddValue(A_1, array);
							num = 1;
						}
					}
					catch
					{
						throw;
					}
				}
				else
				{
					A_0.AddValue(A_1, null);
				}
			}
			else
			{
				A_0.AddValue(A_1, null);
			}
			return num;
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00098E78 File Offset: 0x00098278
		private unsafe static int b(SerializationInfo A_0, string A_1, _BITMAPHANDLE* A_2)
		{
			return 1;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00002710 File Offset: 0x00001B10
		public unsafe static int Deserialize(_BITMAPHANDLE* bitmapHandle, string serializeName, SerializationInfo info, StreamingContext context)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			bool flag = ((info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_FlagsCompressed"
			})) != 0) ? 1 : 0) != 0;
			bool flag2 = ((info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_FlagsSuperCompressed"
			})) != 0) ? 1 : 0) != 0;
			bool flag3 = ((info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_FlagsDiskMemory"
			})) != 0) ? 1 : 0) != 0;
			bool flag4 = ((info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_FlagsTiled"
			})) != 0) ? 1 : 0) != 0;
			uint num;
			if (flag)
			{
				num = 512U;
			}
			else if (flag2)
			{
				num = 1024U;
			}
			else if (flag3)
			{
				num = 128U;
			}
			else
			{
				num = (flag4 ? 4U : 1U);
			}
			int @int = info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_Width"
			}));
			int int2 = info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_Height"
			}));
			int int3 = info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_BitsPerPixel"
			}));
			int int4 = info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_Order"
			}));
			int int5 = info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_ViewPerspective"
			}));
			RasterColor[] src = info.GetValue(string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_pPalette"
			}), typeof(RasterColor[])) as RasterColor[];
			int num2 = 1;
			tagRGBQUAD* ptr = (tagRGBQUAD*)RasterColor.Convert(src).ToPointer();
			try
			{
				num2 = <Module>.L_CreateBitmap(bitmapHandle, 284U, num, (uint)@int, (uint)int2, (uint)int3, (uint)int4, ptr, (uint)int5, null, 0UL);
			}
			finally
			{
				if (ptr != null)
				{
					<Module>.LT_Namespace.DeleteArray<struct\u0020tagRGBQUAD>(510, (char*)(&<Module>.??_C@_1EI@LBDKJFNC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AAH?$AAa?$AAn?$AAd?$AAl?$AAe?$AAS?$AAe?$AAr?$AAi?$AAa?$AAl?$AAi?$AAz?$AAe?$AAr?$AA?4@), ptr);
				}
			}
			bool flag5 = false;
			string text = string.Format(invariantCulture, "{0}{1}", new object[]
			{
				serializeName,
				"_DataIsCompressed"
			});
			SerializationInfoEnumerator enumerator = info.GetEnumerator();
			if (enumerator.MoveNext())
			{
				while (!(enumerator.Name == text))
				{
					if (!enumerator.MoveNext())
					{
						goto IL_2B9;
					}
				}
				flag5 = info.GetBoolean(text);
			}
			IL_2B9:
			if (num2 == 1)
			{
				num2 = BitmapHandleSerializer.a(bitmapHandle, serializeName, info, invariantCulture, flag5);
				if (num2 == 1)
				{
					object[] args = new object[]
					{
						serializeName,
						"_CurrentPos"
					};
					*(long*)(bitmapHandle + 36L / (long)sizeof(_BITMAPHANDLE)) = info.GetInt64(string.Format(invariantCulture, "{0}{1}", args));
					object[] args2 = new object[]
					{
						serializeName,
						"_CurrentRow"
					};
					*(int*)(bitmapHandle + 44L / (long)sizeof(_BITMAPHANDLE)) = info.GetInt32(string.Format(invariantCulture, "{0}{1}", args2));
					int int6 = info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_FlagsProgressiveAvailable"
					}));
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) & -9);
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) | (int6 & 1) << 3);
					int int7 = info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_FlagsInterlaced"
					}));
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) & -33);
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) | (int7 & 1) << 5);
					int int8 = info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_FlagsWaitUserInput"
					}));
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) & -65);
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) | (int8 & 1) << 6);
					int int9 = info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_FlagsTransparency"
					}));
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) & -129);
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) | (int9 & 1) << 7);
					int int10 = info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_FlagsSigned"
					}));
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) & -513);
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) | (int10 & 1) << 9);
					int int11 = info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_FlagsUseLUT"
					}));
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) & -2049);
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) | (int11 & 1) << 11);
					int int12 = info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_FlagsUsePaintLUT"
					}));
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) & -8193);
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) | (int12 & 1) << 13);
					int int13 = info.GetInt32(string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_FlagsNoClip"
					}));
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) & -65537);
					*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) = (*(int*)(bitmapHandle + 48L / (long)sizeof(_BITMAPHANDLE)) | (int13 & 1) << 16);
					*(long*)(bitmapHandle + 80L / (long)sizeof(_BITMAPHANDLE)) = 0L;
					object[] args3 = new object[]
					{
						serializeName,
						"_DitheringMethod"
					};
					*(int*)(bitmapHandle + 88L / (long)sizeof(_BITMAPHANDLE)) = (int)info.GetUInt32(string.Format(invariantCulture, "{0}{1}", args3));
					byte[] array = BitmapHandleSerializer.a(info, string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_pRgnInfo"
					}));
					object[] args4 = new object[]
					{
						serializeName,
						"_XResolution"
					};
					*(int*)(bitmapHandle + 100L / (long)sizeof(_BITMAPHANDLE)) = info.GetInt32(string.Format(invariantCulture, "{0}{1}", args4));
					object[] args5 = new object[]
					{
						serializeName,
						"_YResolution"
					};
					*(int*)(bitmapHandle + 104L / (long)sizeof(_BITMAPHANDLE)) = info.GetInt32(string.Format(invariantCulture, "{0}{1}", args5));
					object[] args6 = new object[]
					{
						serializeName,
						"_Left"
					};
					*(int*)(bitmapHandle + 108L / (long)sizeof(_BITMAPHANDLE)) = info.GetInt32(string.Format(invariantCulture, "{0}{1}", args6));
					object[] args7 = new object[]
					{
						serializeName,
						"_Top"
					};
					*(int*)(bitmapHandle + 112L / (long)sizeof(_BITMAPHANDLE)) = info.GetInt32(string.Format(invariantCulture, "{0}{1}", args7));
					object[] args8 = new object[]
					{
						serializeName,
						"_Delay"
					};
					*(int*)(bitmapHandle + 116L / (long)sizeof(_BITMAPHANDLE)) = (int)info.GetUInt32(string.Format(invariantCulture, "{0}{1}", args8));
					object[] args9 = new object[]
					{
						serializeName,
						"_Background"
					};
					*(int*)(bitmapHandle + 120L / (long)sizeof(_BITMAPHANDLE)) = (int)info.GetUInt32(string.Format(invariantCulture, "{0}{1}", args9));
					object[] args10 = new object[]
					{
						serializeName,
						"_Transparency"
					};
					*(int*)(bitmapHandle + 124L / (long)sizeof(_BITMAPHANDLE)) = (int)info.GetUInt32(string.Format(invariantCulture, "{0}{1}", args10));
					object[] args11 = new object[]
					{
						serializeName,
						"_DisposalMethod"
					};
					*(int*)(bitmapHandle + 128L / (long)sizeof(_BITMAPHANDLE)) = (int)info.GetUInt32(string.Format(invariantCulture, "{0}{1}", args11));
					object[] args12 = new object[]
					{
						serializeName,
						"_LowBit"
					};
					*(int*)(bitmapHandle + 132L / (long)sizeof(_BITMAPHANDLE)) = info.GetInt32(string.Format(invariantCulture, "{0}{1}", args12));
					object[] args13 = new object[]
					{
						serializeName,
						"_HighBit"
					};
					*(int*)(bitmapHandle + 136L / (long)sizeof(_BITMAPHANDLE)) = info.GetInt32(string.Format(invariantCulture, "{0}{1}", args13));
					RasterColor[] array2 = BitmapHandleSerializer.a(info, string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_pLUT"
					}));
					if (array2 != null)
					{
						int num3 = array2.Length;
						if (num3 > 0)
						{
							void* ptr2 = <Module>.L_GlobalAlloc((ulong)((long)num3), 4UL, 562, (char*)(&<Module>.??_C@_1EI@LBDKJFNC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AAH?$AAa?$AAn?$AAd?$AAl?$AAe?$AAS?$AAe?$AAr?$AAi?$AAa?$AAl?$AAi?$AAz?$AAe?$AAr?$AA?4@));
							*(long*)(bitmapHandle + 140L / (long)sizeof(_BITMAPHANDLE)) = ptr2;
							if (ptr2 != null)
							{
								*(int*)(bitmapHandle + 148L / (long)sizeof(_BITMAPHANDLE)) = array2.Length;
								IntPtr dest = new IntPtr(ptr2);
								RasterColor.Convert(array2, dest, *(int*)(bitmapHandle + 148L / (long)sizeof(_BITMAPHANDLE)));
								goto IL_923;
							}
							return -1;
						}
					}
					*(int*)(bitmapHandle + 148L / (long)sizeof(_BITMAPHANDLE)) = 0;
					*(long*)(bitmapHandle + 140L / (long)sizeof(_BITMAPHANDLE)) = 0L;
					IL_923:
					if (*(int*)bitmapHandle > 228)
					{
						RasterColor16[] array3 = BitmapHandleSerializer.a(info, string.Format(invariantCulture, "{0}{1}", new object[]
						{
							serializeName,
							"_pLUT16"
						}));
						if (array3 != null && array3.Length > 0)
						{
							void* ptr3 = <Module>.L_GlobalAlloc((ulong)((long)array2.Length), 8UL, 583, (char*)(&<Module>.??_C@_1EI@LBDKJFNC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AAH?$AAa?$AAn?$AAd?$AAl?$AAe?$AAS?$AAe?$AAr?$AAi?$AAa?$AAl?$AAi?$AAz?$AAe?$AAr?$AA?4@));
							*(long*)(bitmapHandle + 228L / (long)sizeof(_BITMAPHANDLE)) = ptr3;
							if (ptr3 == null)
							{
								return -1;
							}
							*(int*)(bitmapHandle + 224L / (long)sizeof(_BITMAPHANDLE)) = array2.Length;
							IntPtr dest2 = new IntPtr(ptr3);
							RasterColor16.Convert(array3, dest2, *(int*)(bitmapHandle + 224L / (long)sizeof(_BITMAPHANDLE)));
						}
						else
						{
							*(int*)(bitmapHandle + 224L / (long)sizeof(_BITMAPHANDLE)) = 0;
							*(long*)(bitmapHandle + 228L / (long)sizeof(_BITMAPHANDLE)) = 0L;
						}
					}
					object[] args14 = new object[]
					{
						serializeName,
						"_MinVal"
					};
					*(int*)(bitmapHandle + 160L / (long)sizeof(_BITMAPHANDLE)) = info.GetInt32(string.Format(invariantCulture, "{0}{1}", args14));
					object[] args15 = new object[]
					{
						serializeName,
						"_MaxVal"
					};
					*(int*)(bitmapHandle + 164L / (long)sizeof(_BITMAPHANDLE)) = info.GetInt32(string.Format(invariantCulture, "{0}{1}", args15));
					object[] args16 = new object[]
					{
						serializeName,
						"_PaintLowBit"
					};
					*(int*)(bitmapHandle + 168L / (long)sizeof(_BITMAPHANDLE)) = info.GetInt32(string.Format(invariantCulture, "{0}{1}", args16));
					object[] args17 = new object[]
					{
						serializeName,
						"_PaintHighBit"
					};
					*(int*)(bitmapHandle + 172L / (long)sizeof(_BITMAPHANDLE)) = info.GetInt32(string.Format(invariantCulture, "{0}{1}", args17));
					object[] args18 = new object[]
					{
						serializeName,
						"_PaintGamma"
					};
					*(int*)(bitmapHandle + 176L / (long)sizeof(_BITMAPHANDLE)) = (int)info.GetUInt32(string.Format(invariantCulture, "{0}{1}", args18));
					object[] args19 = new object[]
					{
						serializeName,
						"_PaintContrast"
					};
					*(int*)(bitmapHandle + 180L / (long)sizeof(_BITMAPHANDLE)) = info.GetInt32(string.Format(invariantCulture, "{0}{1}", args19));
					object[] args20 = new object[]
					{
						serializeName,
						"_PaintIntensity"
					};
					*(int*)(bitmapHandle + 184L / (long)sizeof(_BITMAPHANDLE)) = info.GetInt32(string.Format(invariantCulture, "{0}{1}", args20));
					ulong num4 = (ulong)(*(long*)(bitmapHandle + 188L / (long)sizeof(_BITMAPHANDLE)));
					if (num4 != 0UL)
					{
						<Module>.L_GlobalFree(num4, 610, (char*)(&<Module>.??_C@_1EI@LBDKJFNC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AAH?$AAa?$AAn?$AAd?$AAl?$AAe?$AAS?$AAe?$AAr?$AAi?$AAa?$AAl?$AAi?$AAz?$AAe?$AAr?$AA?4@));
						*(long*)(bitmapHandle + 188L / (long)sizeof(_BITMAPHANDLE)) = 0L;
					}
					byte* ptr4 = BitmapHandleSerializer.a(info, string.Format(invariantCulture, "{0}{1}", new object[]
					{
						serializeName,
						"_pPaintLUT"
					}));
					*(long*)(bitmapHandle + 188L / (long)sizeof(_BITMAPHANDLE)) = ptr4;
					if (ptr4 != null)
					{
						string.Format(invariantCulture, "{0}{1}", new object[]
						{
							serializeName,
							"_pOverlaysInfo"
						});
						num2 = 1;
						object[] args21 = new object[]
						{
							serializeName,
							"_Reserved"
						};
						*(int*)(bitmapHandle + 280L / (long)sizeof(_BITMAPHANDLE)) = (int)info.GetUInt32(string.Format(invariantCulture, "{0}{1}", args21));
						object[] args22 = new object[]
						{
							serializeName,
							"_originalFormat"
						};
						*(int*)(bitmapHandle + 204L / (long)sizeof(_BITMAPHANDLE)) = info.GetInt32(string.Format(invariantCulture, "{0}{1}", args22));
						if (*(int*)bitmapHandle > 228)
						{
							ulong num5 = (ulong)(*(long*)(bitmapHandle + 236L / (long)sizeof(_BITMAPHANDLE)));
							if (num5 != 0UL)
							{
								<Module>.L_GlobalFree(num5, 622, (char*)(&<Module>.??_C@_1EI@LBDKJFNC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AAH?$AAa?$AAn?$AAd?$AAl?$AAe?$AAS?$AAe?$AAr?$AAi?$AAa?$AAl?$AAi?$AAz?$AAe?$AAr?$AA?4@));
								*(long*)(bitmapHandle + 236L / (long)sizeof(_BITMAPHANDLE)) = 0L;
							}
							object[] args23 = new object[]
							{
								serializeName,
								"_pPaintLUT16"
							};
							*(long*)(bitmapHandle + 236L / (long)sizeof(_BITMAPHANDLE)) = BitmapHandleSerializer.a(info, string.Format(invariantCulture, "{0}{1}", args23));
						}
						if (array != null && array.Length > 0)
						{
							ref byte byte& = ref array[0];
							try
							{
								num2 = <Module>.L_SetBitmapRgnData(bitmapHandle, null, array.Length, ref byte&, 1U);
							}
							catch
							{
								throw;
							}
						}
					}
					else
					{
						num2 = -1;
					}
				}
			}
			return num2;
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0000375C File Offset: 0x00002B5C
		private static byte[] a(SerializationInfo A_0, string A_1)
		{
			return A_0.GetValue(A_1, typeof(byte[])) as byte[];
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0000347C File Offset: 0x0000287C
		private static RasterColor[] a(SerializationInfo A_0, string A_1)
		{
			return A_0.GetValue(A_1, typeof(RasterColor[])) as RasterColor[];
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x00003504 File Offset: 0x00002904
		private unsafe static byte* a(SerializationInfo A_0, string A_1)
		{
			byte[] array = A_0.GetValue(A_1, typeof(byte[])) as byte[];
			byte* ptr = <Module>.L_GlobalAlloc(256UL, 1UL, 675, (char*)(&<Module>.??_C@_1EI@LBDKJFNC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AAH?$AAa?$AAn?$AAd?$AAl?$AAe?$AAS?$AAe?$AAr?$AAi?$AAa?$AAl?$AAi?$AAz?$AAe?$AAr?$AA?4@));
			if (ptr != null)
			{
				ref byte byte& = (array == null) ? 0L : ref array[0];
				try
				{
					byte* ptr2 = ref byte&;
					<Module>.L_MemoryCopy((void*)ptr, (void*)ptr2, 256UL);
				}
				catch
				{
					throw;
				}
			}
			return ptr;
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x00098E78 File Offset: 0x00098278
		private unsafe static int a(SerializationInfo A_0, string A_1, _BITMAPHANDLE* A_2)
		{
			return 1;
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x00003588 File Offset: 0x00002988
		private unsafe static void a(SerializationInfo A_0, string A_1, tagL_RGBQUAD16* A_2, int A_3)
		{
			IntPtr src = new IntPtr((void*)A_2);
			RasterColor16[] value = RasterColor16.Convert(src, A_3);
			A_0.AddValue(A_1, value, typeof(RasterColor16[]));
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x000035DC File Offset: 0x000029DC
		private unsafe static void a(SerializationInfo A_0, string A_1, ushort* A_2)
		{
			ushort[] array = null;
			if (A_2 != null)
			{
				array = new ushort[65536];
				ref ushort uint16& = (array == null) ? 0L : ref array[0];
				try
				{
					<Module>.L_MemoryCopy(ref uint16&, (void*)A_2, 131072UL);
				}
				catch
				{
					throw;
				}
			}
			A_0.AddValue(A_1, array);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x000035B8 File Offset: 0x000029B8
		private static RasterColor16[] a(SerializationInfo A_0, string A_1)
		{
			return A_0.GetValue(A_1, typeof(RasterColor16[])) as RasterColor16[];
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x00003644 File Offset: 0x00002A44
		private unsafe static ushort* a(SerializationInfo A_0, string A_1)
		{
			ushort[] array = A_0.GetValue(A_1, typeof(ushort[])) as ushort[];
			if (array != null)
			{
				ushort* ptr = <Module>.L_GlobalAlloc(65536UL, 2UL, 721, (char*)(&<Module>.??_C@_1EI@LBDKJFNC@?$AA?4?$AA?2?$AAC?$AAo?$AAm?$AAm?$AAo?$AAn?$AA?2?$AAB?$AAi?$AAt?$AAm?$AAa?$AAp?$AAH?$AAa?$AAn?$AAd?$AAl?$AAe?$AAS?$AAe?$AAr?$AAi?$AAa?$AAl?$AAi?$AAz?$AAe?$AAr?$AA?4@));
				if (ptr != null)
				{
					ref ushort uint16& = ref array[0];
					try
					{
						ushort* ptr2 = ref uint16&;
						<Module>.L_MemoryCopy((void*)ptr, (void*)ptr2, 131072UL);
					}
					catch
					{
						throw;
					}
				}
				return ptr;
			}
			return null;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x000019A4 File Offset: 0x00000DA4
		private unsafe static int a(_BITMAPHANDLE* A_0, string A_1, SerializationInfo A_2, CultureInfo A_3)
		{
			int compressOnSerialize = RasterDefaults.CompressOnSerialize ? 1 : 0;
			A_2.AddValue(string.Format(A_3, "{0}{1}", new object[]
			{
				A_1,
				"_DataIsCompressed"
			}), compressOnSerialize);
			uint num = (uint)(*(int*)(A_0 + 32L / (long)sizeof(_BITMAPHANDLE)));
			int num2 = (int)(65536U / num);
			int num3 = (int)(num * (uint)num2);
			int num4 = *(int*)(A_0 + 24L / (long)sizeof(_BITMAPHANDLE));
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = <Module>.L_IntAccessBitmap(A_0, &num7);
			long num9 = (long)compressOnSerialize;
			if (num4 > 0)
			{
				while (num8 == 1)
				{
					if (num4 < num2)
					{
						num2 = num4;
						num3 = *(int*)(A_0 + 32L / (long)sizeof(_BITMAPHANDLE)) * num4;
					}
					byte[] array = new byte[num3];
					ref byte byte& = (array == null) ? 0L : ref array[0];
					try
					{
						if ((*(int*)(A_0 + 48L / (long)sizeof(_BITMAPHANDLE)) & 256) == 0)
						{
							if (<Module>.L_GetBitmapRow(A_0, ref byte&, num5, (ulong)((long)num3)) != (long)num3)
							{
								num8 = -13;
							}
						}
						else
						{
							uint num10 = (uint)(num5 + num2);
							byte* ptr = ref byte&;
							uint num11 = (uint)num5;
							if (num5 < (int)num10)
							{
								while (num8 == 1)
								{
									int num12 = *(int*)(A_0 + 32L / (long)sizeof(_BITMAPHANDLE));
									num8 = ((<Module>.L_GetBitmapRow(A_0, ptr, (int)num11, (ulong)(*(int*)(A_0 + 32L / (long)sizeof(_BITMAPHANDLE)))) != (long)num12) ? -13 : num8);
									ptr = num12 + ptr;
									num11 += 1U;
									if (num11 >= num10)
									{
										break;
									}
								}
							}
						}
					}
					catch
					{
						throw;
					}
					if (num8 == 1)
					{
						string text = string.Format(A_3, "{0}{1}", new object[]
						{
							"_DataChunk",
							num6
						});
						if (num9 == 0L)
						{
							A_2.AddValue(string.Format(A_3, "{0}{1}", new object[]
							{
								A_1,
								text
							}), array, typeof(byte[]));
						}
						else
						{
							byte[] value = BitmapHandleSerializer.b(array);
							A_2.AddValue(string.Format(A_3, "{0}{1}", new object[]
							{
								A_1,
								text
							}), value, typeof(byte[]));
						}
						num5 += num2;
						num4 -= num2;
						num6++;
					}
					if (num4 <= 0)
					{
						break;
					}
				}
			}
			return <Module>.L_IntReleaseBitmap(A_0, num7, num8);
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x00001BC4 File Offset: 0x00000FC4
		private unsafe static int a(_BITMAPHANDLE* A_0, string A_1, SerializationInfo A_2, CultureInfo A_3, [MarshalAs(UnmanagedType.U1)] bool A_4)
		{
			int num = *(int*)(A_0 + 24L / (long)sizeof(_BITMAPHANDLE));
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = <Module>.L_IntAccessBitmap(A_0, &num4);
			if (num > 0)
			{
				while (num5 == 1)
				{
					string text = string.Format(A_3, "{0}{1}", new object[]
					{
						"_DataChunk",
						num3
					});
					byte[] array = A_2.GetValue(string.Format(A_3, "{0}{1}", new object[]
					{
						A_1,
						text
					}), typeof(byte[])) as byte[];
					if (A_4)
					{
						array = BitmapHandleSerializer.a(array);
					}
					int num6 = array.Length;
					int num7 = num6 / *(int*)(A_0 + 32L / (long)sizeof(_BITMAPHANDLE));
					ref byte byte& = (array == null) ? 0L : ref array[0];
					try
					{
						if ((*(int*)(A_0 + 48L / (long)sizeof(_BITMAPHANDLE)) & 256) == 0)
						{
							if (<Module>.L_PutBitmapRow(A_0, ref byte&, num2, (ulong)((long)num6)) != (long)num6)
							{
								num5 = -13;
							}
						}
						else
						{
							uint num8 = (uint)(num7 + num2);
							byte* ptr = ref byte&;
							uint num9 = (uint)num2;
							if (num2 < (int)num8)
							{
								while (num5 == 1)
								{
									uint num10 = (uint)(*(int*)(A_0 + 32L / (long)sizeof(_BITMAPHANDLE)));
									num5 = ((<Module>.L_PutBitmapRow(A_0, ptr, (int)num9, (ulong)(*(int*)(A_0 + 32L / (long)sizeof(_BITMAPHANDLE)))) != (long)num10) ? -13 : num5);
									ptr = num10 + ptr;
									num9 += 1U;
									if (num9 >= num8)
									{
										break;
									}
								}
							}
						}
					}
					catch
					{
						throw;
					}
					if (num5 == 1)
					{
						num2 += num7;
						num -= num7;
						num3++;
						num3 = ((num3 == 11) ? 11 : num3);
					}
					if (num <= 0)
					{
						break;
					}
				}
			}
			return <Module>.L_IntReleaseBitmap(A_0, num4, num5);
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x00001874 File Offset: 0x00000C74
		private static byte[] b(byte[] A_0)
		{
			if (A_0 == null)
			{
				return null;
			}
			if (A_0.Length == 0)
			{
				return new byte[0];
			}
			MemoryStream memoryStream = null;
			DeflateStream deflateStream = null;
			byte[] buffer;
			try
			{
				memoryStream = new MemoryStream();
				deflateStream = new DeflateStream(memoryStream, CompressionMode.Compress);
				deflateStream.Write(A_0, 0, A_0.Length);
				deflateStream.Flush();
				deflateStream.Close();
				buffer = memoryStream.GetBuffer();
			}
			finally
			{
				if (deflateStream != null)
				{
					((IDisposable)deflateStream).Dispose();
				}
				if (memoryStream != null)
				{
					((IDisposable)memoryStream).Dispose();
				}
			}
			return buffer;
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x000018F4 File Offset: 0x00000CF4
		private static byte[] a(byte[] A_0)
		{
			if (A_0 == null)
			{
				return null;
			}
			if (A_0.Length == 0)
			{
				return new byte[0];
			}
			byte[] array = new byte[65536];
			MemoryStream memoryStream = null;
			DeflateStream deflateStream = null;
			MemoryStream memoryStream2 = null;
			byte[] buffer;
			try
			{
				memoryStream = new MemoryStream(A_0);
				deflateStream = new DeflateStream(memoryStream, CompressionMode.Decompress);
				memoryStream2 = new MemoryStream();
				for (;;)
				{
					int num = deflateStream.Read(array, 0, array.Length);
					if (num <= 0)
					{
						break;
					}
					memoryStream2.Write(array, 0, num);
				}
				deflateStream.Close();
				buffer = memoryStream2.GetBuffer();
			}
			finally
			{
				if (memoryStream2 != null)
				{
					((IDisposable)memoryStream2).Dispose();
				}
				if (deflateStream != null)
				{
					((IDisposable)deflateStream).Dispose();
				}
				if (memoryStream != null)
				{
					((IDisposable)memoryStream).Dispose();
				}
			}
			return buffer;
		}
	}
}
