using System;
using System.Globalization;

namespace Leadtools.Forms.Internal
{
	// Token: 0x0200001F RID: 31
	internal static class StringHelper
	{
		// Token: 0x06000106 RID: 262 RVA: 0x000081F0 File Offset: 0x000063F0
		public static string FromString(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				return value.Trim();
			}
			return string.Empty;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00008214 File Offset: 0x00006414
		public static string ToString(string value)
		{
			if (value != null)
			{
				return value.Trim();
			}
			return string.Empty;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00008234 File Offset: 0x00006434
		public static string FromInt32(int value)
		{
			return value.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x00008250 File Offset: 0x00006450
		public static int ToInt32(string value)
		{
			int result;
			if (!int.TryParse(value, out result))
			{
				throw new FormatException(FormsResources.GetString(FormsResources.StringName.InvalidXmlData));
			}
			return result;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00008278 File Offset: 0x00006478
		public static string FromDouble(double value)
		{
			return value.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00008294 File Offset: 0x00006494
		public static double ToDouble(string value)
		{
			double result;
			if (!double.TryParse(value, out result))
			{
				throw new FormatException(FormsResources.GetString(FormsResources.StringName.InvalidXmlData));
			}
			return result;
		}

		// Token: 0x0600010C RID: 268 RVA: 0x000082BC File Offset: 0x000064BC
		public static string FromBoolean(bool value)
		{
			return value.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x000082D8 File Offset: 0x000064D8
		public static bool ToBoolean(string value)
		{
			bool result;
			if (!bool.TryParse(value, out result))
			{
				throw new FormatException(FormsResources.GetString(FormsResources.StringName.InvalidXmlData));
			}
			return result;
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00008300 File Offset: 0x00006500
		public static string FromCharacter(char value)
		{
			return value.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x0000831C File Offset: 0x0000651C
		public static char ToCharacter(string value)
		{
			char result;
			if (!char.TryParse(value, out result))
			{
				throw new FormatException(FormsResources.GetString(FormsResources.StringName.InvalidXmlData));
			}
			return result;
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00008344 File Offset: 0x00006544
		public static string FromPoint(LeadPoint value)
		{
			int a_ = 12;
			if (true)
			{
			}
			return string.Format(CultureInfo.InvariantCulture, <Module>.a("迳웵藷훹\udcfb藽ㇿ缁", a_), new object[]
			{
				value.X,
				value.Y
			});
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000083A0 File Offset: 0x000065A0
		public static LeadPoint ToPoint(string value)
		{
			int[] array2;
			for (;;)
			{
				string[] array = value.Split(new char[]
				{
					','
				});
				array2 = new int[array.Length];
				int num = 0;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (true)
						{
						}
						num2 = 4;
						continue;
					case 1:
						goto IL_75;
					case 2:
						goto IL_73;
					case 3:
						if (num >= array2.Length)
						{
							num2 = 0;
							continue;
						}
						array2[num] = StringHelper.ToInt32(array[num]);
						num++;
						num2 = 1;
						continue;
					case 4:
						if (array2.Length != 2)
						{
							num2 = 2;
							continue;
						}
						goto IL_C1;
					case 5:
						goto IL_75;
					}
					break;
					IL_75:
					num2 = 3;
				}
			}
			IL_73:
			throw new FormatException(FormsResources.GetString(FormsResources.StringName.InvalidXmlData));
			IL_C1:
			return new LeadPoint(array2[0], array2[1]);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x0000847C File Offset: 0x0000667C
		public static string FromRectangle(LeadRect value)
		{
			int a_ = 17;
			if (true)
			{
			}
			return string.Format(CultureInfo.InvariantCulture, <Module>.a("苸쯺胼폾℀砂㐄稆┈⬊瘌㴎氐㼒㔔氖⨘昚", a_), new object[]
			{
				value.X,
				value.Y,
				value.Width,
				value.Height
			});
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000084F8 File Offset: 0x000066F8
		public static LeadRect ToRectangle(string value)
		{
			int[] array2;
			for (;;)
			{
				string[] array = value.Split(new char[]
				{
					','
				});
				array2 = new int[array.Length];
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_6D;
					case 1:
						if (num >= array2.Length)
						{
							num2 = 2;
							continue;
						}
						array2[num] = StringHelper.ToInt32(array[num]);
						num++;
						num2 = 4;
						continue;
					case 2:
						num2 = 5;
						continue;
					case 3:
						goto IL_6B;
					case 4:
						if (true)
						{
						}
						goto IL_6D;
					case 5:
						if (array2.Length != 4)
						{
							num2 = 3;
							continue;
						}
						goto IL_C1;
					}
					break;
					IL_6D:
					num2 = 1;
				}
			}
			IL_6B:
			throw new FormatException(FormsResources.GetString(FormsResources.StringName.InvalidXmlData));
			IL_C1:
			return new LeadRect(array2[0], array2[1], array2[2], array2[3]);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000085D8 File Offset: 0x000067D8
		public static string FromRasterColor(RasterColor value)
		{
			return value.ToString();
		}

		// Token: 0x06000115 RID: 277 RVA: 0x000085F4 File Offset: 0x000067F4
		public static RasterColor ToRasterColor(string value)
		{
			return RasterColorTypeConverter.ConvertFromString(value);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00008608 File Offset: 0x00006808
		public static string FromLogicalPoint(LogicalPoint value)
		{
			int a_ = 13;
			if (true)
			{
			}
			return string.Format(CultureInfo.InvariantCulture, <Module>.a("軴쟶蓸ퟺ\uddfc蓾\u3000縂┄簆㬈瘊", a_), new object[]
			{
				value.X,
				value.Y,
				value.Unit
			});
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00008674 File Offset: 0x00006874
		public static LogicalPoint TOLogicalPoint(string value)
		{
			double[] array3;
			LogicalUnit unit;
			for (;;)
			{
				string[] array = value.Split(new char[]
				{
					','
				});
				int num = 14;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						goto IL_14A;
					case 1:
					{
						if (true)
						{
						}
						string[] array2;
						if (array2.Length != 2)
						{
							num = 3;
							continue;
						}
						array3[num2] = StringHelper.ToDouble(array2[0]);
						num = 10;
						continue;
					}
					case 2:
					{
						string[] array2;
						unit = (LogicalUnit)Enum.Parse(typeof(LogicalUnit), array2[1]);
						num = 7;
						continue;
					}
					case 3:
						goto IL_DF;
					case 4:
						num = 1;
						continue;
					case 5:
						goto IL_14A;
					case 6:
						goto IL_101;
					case 7:
						goto IL_101;
					case 8:
						goto IL_16F;
					case 9:
						if (num2 >= array3.Length)
						{
							num = 8;
							continue;
						}
						num = 12;
						continue;
					case 10:
					{
						string[] array2;
						if (array2.Length == 2)
						{
							num = 2;
							continue;
						}
						goto IL_101;
					}
					case 11:
					{
						string[] array2;
						if (array2.Length == 1)
						{
							num = 4;
							continue;
						}
						goto IL_1E1;
					}
					case 12:
					{
						if (num2 < array3.Length - 1)
						{
							num = 13;
							continue;
						}
						string[] array2 = array[num2].Trim().Split(new char[]
						{
							' '
						});
						num = 11;
						continue;
					}
					case 13:
						array3[num2] = StringHelper.ToDouble(array[num2]);
						num = 6;
						continue;
					case 14:
						if (array.Length != 2)
						{
							num = 15;
							continue;
						}
						array3 = new double[array.Length];
						unit = LogicalUnit.Pixel;
						num2 = 0;
						num = 0;
						continue;
					case 15:
						goto IL_7E;
					}
					break;
					IL_101:
					num2++;
					num = 5;
					continue;
					IL_14A:
					num = 9;
				}
			}
			IL_7E:
			throw new FormatException(FormsResources.GetString(FormsResources.StringName.InvalidXmlData));
			IL_DF:
			goto IL_1E1;
			IL_16F:
			return new LogicalPoint(array3[0], array3[1], unit);
			IL_1E1:
			throw new FormatException(FormsResources.GetString(FormsResources.StringName.InvalidXmlData));
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00008898 File Offset: 0x00006A98
		public static string FromLogicalSize(LogicalSize value)
		{
			int a_ = 7;
			if (true)
			{
			}
			return string.Format(CultureInfo.InvariantCulture, <Module>.a("铮쇰軲\ud9f4ퟶ苸쫺胼\udffe稀㄂砄", a_), new object[]
			{
				value.Width,
				value.Height,
				value.Unit
			});
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00008904 File Offset: 0x00006B04
		public static LogicalSize ToLogicalSize(string value)
		{
			LogicalUnit unit;
			double[] array3;
			for (;;)
			{
				string[] array = value.Split(new char[]
				{
					','
				});
				int num = 13;
				for (;;)
				{
					string[] array2;
					int num2;
					switch (num)
					{
					case 0:
						goto IL_16F;
					case 1:
						unit = (LogicalUnit)Enum.Parse(typeof(LogicalUnit), array2[1]);
						num = 9;
						continue;
					case 2:
						if (array2.Length != 2)
						{
							num = 14;
							continue;
						}
						goto IL_83;
					case 3:
						num = 2;
						continue;
					case 4:
						if (num2 < array3.Length - 1)
						{
							num = 11;
							continue;
						}
						array2 = array[num2].Trim().Split(new char[]
						{
							' '
						});
						num = 8;
						continue;
					case 5:
						goto IL_F9;
					case 6:
						goto IL_7E;
					case 7:
						goto IL_142;
					case 8:
						if (array2.Length != 1)
						{
							num = 3;
							continue;
						}
						goto IL_83;
					case 9:
						goto IL_F9;
					case 10:
						goto IL_142;
					case 11:
						array3[num2] = StringHelper.ToDouble(array[num2]);
						num = 5;
						continue;
					case 12:
						if (array2.Length == 2)
						{
							num = 1;
							continue;
						}
						goto IL_F9;
					case 13:
						if (array.Length != 2)
						{
							num = 6;
							continue;
						}
						array3 = new double[array.Length];
						unit = LogicalUnit.Pixel;
						num2 = 0;
						num = 7;
						continue;
					case 14:
						goto IL_D7;
					case 15:
						if (num2 >= array3.Length)
						{
							num = 0;
							continue;
						}
						num = 4;
						continue;
					}
					break;
					IL_83:
					array3[num2] = StringHelper.ToDouble(array2[0]);
					num = 12;
					continue;
					IL_F9:
					num2++;
					num = 10;
					continue;
					IL_142:
					if (true)
					{
					}
					num = 15;
				}
			}
			IL_7E:
			throw new FormatException(FormsResources.GetString(FormsResources.StringName.InvalidXmlData));
			IL_D7:
			throw new FormatException(FormsResources.GetString(FormsResources.StringName.InvalidXmlData));
			IL_16F:
			return new LogicalSize(array3[0], array3[1], unit);
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00008B2C File Offset: 0x00006D2C
		public static string FromLogicalLength(LogicalLength value)
		{
			int a_ = 13;
			if (true)
			{
			}
			return string.Format(CultureInfo.InvariantCulture, <Module>.a("軴쟶蓸\udbfa蛼컾簀", a_), new object[]
			{
				value.Value,
				value.Unit
			});
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00008B88 File Offset: 0x00006D88
		public static LogicalLength ToLogicalLength(string value)
		{
			LogicalUnit unit;
			double value2;
			for (;;)
			{
				string[] array = value.Split(new char[]
				{
					' '
				});
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_ED;
					case 1:
						goto IL_B8;
					case 2:
						if (array.Length != 2)
						{
							num = 1;
							continue;
						}
						goto IL_59;
					case 3:
						unit = (LogicalUnit)Enum.Parse(typeof(LogicalUnit), array[1].Trim());
						num = 0;
						continue;
					case 4:
						if (array.Length != 1)
						{
							num = 5;
							continue;
						}
						goto IL_59;
					case 5:
						num = 2;
						continue;
					case 6:
						if (array.Length == 2)
						{
							num = 3;
							continue;
						}
						goto IL_EF;
					}
					break;
					IL_59:
					unit = LogicalUnit.Pixel;
					value2 = StringHelper.ToDouble(array[0].Trim());
					num = 6;
				}
			}
			IL_B8:
			if (true)
			{
			}
			throw new FormatException(FormsResources.GetString(FormsResources.StringName.InvalidXmlData));
			IL_ED:
			IL_EF:
			return new LogicalLength(value2, unit);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00008C8C File Offset: 0x00006E8C
		public static string FromLogicalRectangle(LogicalRectangle value)
		{
			int a_ = 18;
			if (true)
			{
			}
			return string.Format(CultureInfo.InvariantCulture, <Module>.a("臹쳻菽⳿∁缃㜅甇☉Ⰻ甍∏漑㠓㘕挗⤙愛㸝嬟ᘡ夣", a_), new object[]
			{
				value.X,
				value.Y,
				value.Width,
				value.Height,
				value.Unit
			});
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00008D18 File Offset: 0x00006F18
		public static LogicalRectangle ToLogicalRectangle(string value)
		{
			double[] array3;
			LogicalUnit unit;
			for (;;)
			{
				string[] array = value.Split(new char[]
				{
					','
				});
				int num = 5;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						goto IL_1C7;
					case 1:
						goto IL_8D;
					case 2:
						goto IL_8D;
					case 3:
						goto IL_88;
					case 4:
					{
						string[] array2;
						if (array2.Length == 1)
						{
							num = 11;
							continue;
						}
						goto IL_14D;
					}
					case 5:
					{
						if (array.Length != 4)
						{
							num = 3;
							continue;
						}
						array3 = new double[array.Length];
						unit = LogicalUnit.Pixel;
						bool flag = true;
						num2 = 0;
						num = 0;
						continue;
					}
					case 6:
						array3[num2] = StringHelper.ToDouble(array[num2]);
						num = 2;
						continue;
					case 7:
					{
						string[] array2;
						array3[num2] = StringHelper.ToDouble(array2[0]);
						unit = (LogicalUnit)Enum.Parse(typeof(LogicalUnit), array2[1]);
						bool flag = true;
						num = 1;
						continue;
					}
					case 8:
						goto IL_8D;
					case 9:
						if (num2 >= array3.Length)
						{
							num = 14;
							continue;
						}
						num = 12;
						continue;
					case 10:
						goto IL_1C7;
					case 11:
					{
						string[] array2;
						array3[num2] = StringHelper.ToDouble(array2[0]);
						bool flag = false;
						num = 8;
						continue;
					}
					case 12:
					{
						if (true)
						{
						}
						if (num2 < array3.Length - 1)
						{
							num = 6;
							continue;
						}
						string[] array2 = array[num2].Trim().Split(new char[]
						{
							' '
						});
						num = 16;
						continue;
					}
					case 13:
					{
						bool flag;
						if (flag)
						{
							num = 15;
							continue;
						}
						goto IL_26B;
					}
					case 14:
						num = 13;
						continue;
					case 15:
						goto IL_128;
					case 16:
					{
						string[] array2;
						if (array2.Length == 2)
						{
							num = 7;
							continue;
						}
						num = 4;
						continue;
					}
					}
					break;
					IL_8D:
					num2++;
					num = 10;
					continue;
					IL_1C7:
					num = 9;
				}
			}
			IL_88:
			throw new FormatException(FormsResources.GetString(FormsResources.StringName.InvalidXmlData));
			IL_128:
			return new LogicalRectangle(array3[0], array3[1], array3[2], array3[3], unit);
			IL_14D:
			throw new FormatException(FormsResources.GetString(FormsResources.StringName.InvalidXmlData));
			IL_26B:
			return LogicalRectangle.FromLTRB(array3[0], array3[1], array3[2], array3[3], unit);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00008FA4 File Offset: 0x000071A4
		public static string FromEnum(Enum value)
		{
			return value.ToString();
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00008FB8 File Offset: 0x000071B8
		public static T ToEnum<T>(string value)
		{
			int a_ = 5;
			Type typeFromHandle = typeof(T);
			if (typeFromHandle.BaseType != typeof(Enum))
			{
				if (true)
				{
				}
				throw new ArgumentException(<Module>.a("맬쿮鳰蛲蛴菶\ud9f8駺飼\udffe渀攂┄猆瀈笊栌⼎䈐樒昔挖簘瘚㌜娞传嘢䠤", a_));
			}
			return (T)((object)Enum.Parse(typeFromHandle, value, true));
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00009018 File Offset: 0x00007218
		public static string FromByteArray(byte[] value)
		{
			if (value != null)
			{
				return Convert.ToBase64String(value);
			}
			return string.Empty;
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00009038 File Offset: 0x00007238
		public static byte[] ToByteArray(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				return Convert.FromBase64String(value);
			}
			return null;
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00009058 File Offset: 0x00007258
		public static string FromDateTime(DateTime value)
		{
			return value.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00009074 File Offset: 0x00007274
		public static DateTime ToDateTime(string value)
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
				{
					DateTime result;
					return result;
				}
				case 2:
				{
					DateTime result;
					if (DateTime.TryParse(value, out result))
					{
						num = 1;
						continue;
					}
					goto IL_43;
				}
				case 3:
					num = 2;
					continue;
				}
				if (true)
				{
				}
				if (string.IsNullOrEmpty(value))
				{
					goto IL_6D;
				}
				num = 3;
			}
			IL_43:
			return DateTime.Now;
			IL_6D:
			return DateTime.Now;
		}

		// Token: 0x06000124 RID: 292 RVA: 0x000090F4 File Offset: 0x000072F4
		public static string FromGuid(Guid value)
		{
			return value.ToString();
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00009110 File Offset: 0x00007310
		public static Guid ToGuid(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				return new Guid(value);
			}
			return Guid.Empty;
		}
	}
}
