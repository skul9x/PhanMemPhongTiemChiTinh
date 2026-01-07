using System;
using System.Globalization;

namespace Leadtools.Internal
{
	// Token: 0x0200028C RID: 652
	internal static class KnownColors
	{
		// Token: 0x0600091E RID: 2334 RVA: 0x0000DF54 File Offset: 0x0000D354
		public unsafe static string MatchColor(string colorString, bool* isKnownColor, bool* isNumericColor, bool* isRgb, bool* isRgba)
		{
			string text = colorString.Trim();
			if ((text.Length == 4 || text.Length == 5 || text.Length == 7 || text.Length == 9) && text[0] == '#')
			{
				*isNumericColor = 1;
				*isKnownColor = 0;
				*isRgb = 0;
				*isRgba = 0;
				return text;
			}
			*isNumericColor = 0;
			if (text.StartsWith("sc#", StringComparison.Ordinal))
			{
				*isNumericColor = 0;
				*isKnownColor = 0;
				*isRgb = 0;
				*isRgba = 0;
			}
			if (text.Length >= 5 && text.StartsWith("rgba", StringComparison.Ordinal))
			{
				*isNumericColor = 0;
				*isKnownColor = 0;
				*isRgb = 0;
				*isRgba = 1;
				return text;
			}
			if (text.Length >= 4 && text.StartsWith("rgb", StringComparison.Ordinal))
			{
				*isNumericColor = 0;
				*isKnownColor = 0;
				*isRgb = 1;
				*isRgba = 0;
				return text;
			}
			*isKnownColor = 1;
			return text;
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0000E018 File Offset: 0x0000D418
		public static RasterKnownColor ColorStringToKnownColor(string colorString)
		{
			if (colorString != null)
			{
				string text = colorString.ToUpper(CultureInfo.InvariantCulture);
				switch (text.Length)
				{
				case 3:
					if (text.Equals("RED"))
					{
						return (RasterKnownColor)4294901760U;
					}
					if (text.Equals("TAN"))
					{
						return (RasterKnownColor)4291998860U;
					}
					break;
				case 4:
					switch (text[0])
					{
					case 'A':
						if (text.Equals("AQUA"))
						{
							return (RasterKnownColor)4278255615U;
						}
						break;
					case 'B':
						if (text.Equals("BLUE"))
						{
							return (RasterKnownColor)4278190335U;
						}
						break;
					case 'C':
						if (text.Equals("CYAN"))
						{
							return (RasterKnownColor)4278255615U;
						}
						break;
					case 'G':
						if (text.Equals("GOLD"))
						{
							return (RasterKnownColor)4294956800U;
						}
						if (text.Equals("GRAY"))
						{
							return (RasterKnownColor)4286611584U;
						}
						break;
					case 'L':
						if (text.Equals("LIME"))
						{
							return (RasterKnownColor)4278255360U;
						}
						break;
					case 'M':
						if (text.Equals("MENU"))
						{
							return (RasterKnownColor)4293980400U;
						}
						break;
					case 'N':
						if (text.Equals("NAVY"))
						{
							return (RasterKnownColor)4278190208U;
						}
						break;
					case 'P':
						if (text.Equals("PERU"))
						{
							return (RasterKnownColor)4291659071U;
						}
						if (text.Equals("PINK"))
						{
							return (RasterKnownColor)4294951115U;
						}
						if (text.Equals("PLUM"))
						{
							return (RasterKnownColor)4292714717U;
						}
						break;
					case 'S':
						if (text.Equals("SNOW"))
						{
							return (RasterKnownColor)4294966010U;
						}
						break;
					case 'T':
						if (text.Equals("TEAL"))
						{
							return (RasterKnownColor)4278222976U;
						}
						break;
					}
					break;
				case 5:
					switch (text[0])
					{
					case 'A':
						if (text.Equals("AZURE"))
						{
							return (RasterKnownColor)4293984255U;
						}
						break;
					case 'B':
						if (text.Equals("BEIGE"))
						{
							return (RasterKnownColor)4294309340U;
						}
						if (text.Equals("BLACK"))
						{
							return (RasterKnownColor)4278190080U;
						}
						if (text.Equals("BROWN"))
						{
							return (RasterKnownColor)4289014314U;
						}
						break;
					case 'C':
						if (text.Equals("CORAL"))
						{
							return (RasterKnownColor)4294934352U;
						}
						break;
					case 'G':
						if (text.Equals("GREEN"))
						{
							return (RasterKnownColor)4278222848U;
						}
						break;
					case 'I':
						if (text.Equals("IVORY"))
						{
							return (RasterKnownColor)4294967280U;
						}
						break;
					case 'K':
						if (text.Equals("KHAKI"))
						{
							return (RasterKnownColor)4293977740U;
						}
						break;
					case 'L':
						if (text.Equals("LINEN"))
						{
							return (RasterKnownColor)4294635750U;
						}
						break;
					case 'O':
						if (text.Equals("OLIVE"))
						{
							return (RasterKnownColor)4286611456U;
						}
						break;
					case 'W':
						if (text.Equals("WHEAT"))
						{
							return (RasterKnownColor)4294303411U;
						}
						if (text.Equals("WHITE"))
						{
							return (RasterKnownColor)4294967295U;
						}
						break;
					}
					break;
				case 6:
					switch (text[0])
					{
					case 'B':
						if (text.Equals("BISQUE"))
						{
							return (RasterKnownColor)4294960324U;
						}
						break;
					case 'I':
						if (text.Equals("INDIGO"))
						{
							return (RasterKnownColor)4283105410U;
						}
						break;
					case 'M':
						if (text.Equals("MAROON"))
						{
							return (RasterKnownColor)4286578688U;
						}
						break;
					case 'O':
						if (text.Equals("ORANGE"))
						{
							return (RasterKnownColor)4294944000U;
						}
						if (text.Equals("ORCHID"))
						{
							return (RasterKnownColor)4292505814U;
						}
						break;
					case 'P':
						if (text.Equals("PURPLE"))
						{
							return (RasterKnownColor)4286578816U;
						}
						break;
					case 'S':
						if (text.Equals("SALMON"))
						{
							return (RasterKnownColor)4294606962U;
						}
						if (text.Equals("SIENNA"))
						{
							return (RasterKnownColor)4288696877U;
						}
						if (text.Equals("SILVER"))
						{
							return (RasterKnownColor)4290822336U;
						}
						break;
					case 'T':
						if (text.Equals("TOMATO"))
						{
							return (RasterKnownColor)4294927175U;
						}
						break;
					case 'V':
						if (text.Equals("VIOLET"))
						{
							return (RasterKnownColor)4293821166U;
						}
						break;
					case 'W':
						if (text.Equals("WINDOW"))
						{
							return (RasterKnownColor)4293980400U;
						}
						break;
					case 'Y':
						if (text.Equals("YELLOW"))
						{
							return (RasterKnownColor)4294967040U;
						}
						break;
					}
					break;
				case 7:
					switch (text[0])
					{
					case 'C':
						if (text.Equals("CRIMSON"))
						{
							return (RasterKnownColor)4292613180U;
						}
						break;
					case 'D':
						if (text.Equals("DARKRED"))
						{
							return (RasterKnownColor)4287299584U;
						}
						if (text.Equals("DIMGRAY"))
						{
							return (RasterKnownColor)4285098345U;
						}
						break;
					case 'F':
						if (text.Equals("FUCHSIA"))
						{
							return (RasterKnownColor)4294902015U;
						}
						break;
					case 'H':
						if (text.Equals("HOTPINK"))
						{
							return (RasterKnownColor)4294928820U;
						}
						break;
					case 'M':
						if (text.Equals("MAGENTA"))
						{
							return (RasterKnownColor)4294902015U;
						}
						break;
					case 'O':
						if (text.Equals("OLDLACE"))
						{
							return (RasterKnownColor)4294833638U;
						}
						break;
					case 'S':
						if (text.Equals("SKYBLUE"))
						{
							return (RasterKnownColor)4287090411U;
						}
						break;
					case 'T':
						if (text.Equals("THISTLE"))
						{
							return (RasterKnownColor)4292394968U;
						}
						break;
					}
					break;
				case 8:
				{
					char c = text[0];
					if (c > 'H')
					{
						int num = (int)c;
						if (num != 73)
						{
							if (num != 76)
							{
								if (num != 77)
								{
									if (num == 83)
									{
										if (text.Equals("SEAGREEN"))
										{
											return (RasterKnownColor)4281240407U;
										}
										if (text.Equals("SEASHELL"))
										{
											return (RasterKnownColor)4294964718U;
										}
									}
								}
								else
								{
									if (text.Equals("MENUTEXT"))
									{
										return (RasterKnownColor)4278190080U;
									}
									if (text.Equals("MOCCASIN"))
									{
										return (RasterKnownColor)4294960309U;
									}
								}
							}
							else if (text.Equals("LAVENDER"))
							{
								return (RasterKnownColor)4293322490U;
							}
						}
						else if (text.Equals("INFOTEXT"))
						{
							return (RasterKnownColor)4278190080U;
						}
					}
					else
					{
						int num2 = (int)c;
						if (num2 != 67)
						{
							if (num2 != 68)
							{
								if (num2 != 71)
								{
									if (num2 == 72 && text.Equals("HONEYDEW"))
									{
										return (RasterKnownColor)4293984240U;
									}
								}
								else if (text.Equals("GRAYTEXT"))
								{
									return (RasterKnownColor)4285361517U;
								}
							}
							else
							{
								if (text.Equals("DARKBLUE"))
								{
									return (RasterKnownColor)4278190219U;
								}
								if (text.Equals("DARKCYAN"))
								{
									return (RasterKnownColor)4278225803U;
								}
								if (text.Equals("DARKGRAY"))
								{
									return (RasterKnownColor)4289309097U;
								}
								if (text.Equals("DEEPPINK"))
								{
									return (RasterKnownColor)4294907027U;
								}
							}
						}
						else if (text.Equals("CORNSILK"))
						{
							return (RasterKnownColor)4294965468U;
						}
					}
					break;
				}
				case 9:
					switch (text[0])
					{
					case 'A':
						if (text.Equals("ALICEBLUE"))
						{
							return (RasterKnownColor)4293982463U;
						}
						break;
					case 'B':
						if (text.Equals("BURLYWOOD"))
						{
							return (RasterKnownColor)4292786311U;
						}
						break;
					case 'C':
						if (text.Equals("CADETBLUE"))
						{
							return (RasterKnownColor)4284456608U;
						}
						if (text.Equals("CHOCOLATE"))
						{
							return (RasterKnownColor)4291979550U;
						}
						break;
					case 'D':
						if (text.Equals("DARKGREEN"))
						{
							return (RasterKnownColor)4278215680U;
						}
						if (text.Equals("DARKKHAKI"))
						{
							return (RasterKnownColor)4290623339U;
						}
						break;
					case 'F':
						if (text.Equals("FIREBRICK"))
						{
							return (RasterKnownColor)4289864226U;
						}
						break;
					case 'G':
						if (text.Equals("GAINSBORO"))
						{
							return (RasterKnownColor)4292664540U;
						}
						if (text.Equals("GOLDENROD"))
						{
							return (RasterKnownColor)4292519200U;
						}
						break;
					case 'H':
						if (text.Equals("HIGHLIGHT"))
						{
							return (RasterKnownColor)4281571839U;
						}
						break;
					case 'I':
						if (text.Equals("INDIANRED"))
						{
							return (RasterKnownColor)4291648604U;
						}
						break;
					case 'L':
						if (text.Equals("LAWNGREEN"))
						{
							return (RasterKnownColor)4286381056U;
						}
						if (text.Equals("LIGHTBLUE"))
						{
							return (RasterKnownColor)4289583334U;
						}
						if (text.Equals("LIGHTCYAN"))
						{
							return (RasterKnownColor)4292935679U;
						}
						if (text.Equals("LIGHTGRAY"))
						{
							return (RasterKnownColor)4292072403U;
						}
						if (text.Equals("LIGHTPINK"))
						{
							return (RasterKnownColor)4294948545U;
						}
						if (text.Equals("LIMEGREEN"))
						{
							return (RasterKnownColor)4281519410U;
						}
						break;
					case 'M':
						if (text.Equals("MINTCREAM"))
						{
							return (RasterKnownColor)4294311930U;
						}
						if (text.Equals("MISTYROSE"))
						{
							return (RasterKnownColor)4294960353U;
						}
						break;
					case 'O':
						if (text.Equals("OLIVEDRAB"))
						{
							return (RasterKnownColor)4285238819U;
						}
						if (text.Equals("ORANGERED"))
						{
							return (RasterKnownColor)4294919424U;
						}
						break;
					case 'P':
						if (text.Equals("PALEGREEN"))
						{
							return (RasterKnownColor)4288215960U;
						}
						if (text.Equals("PEACHPUFF"))
						{
							return (RasterKnownColor)4294957753U;
						}
						break;
					case 'R':
						if (text.Equals("ROSYBROWN"))
						{
							return (RasterKnownColor)4290547599U;
						}
						if (text.Equals("ROYALBLUE"))
						{
							return (RasterKnownColor)4282477025U;
						}
						break;
					case 'S':
						if (text.Equals("SCROLLBAR"))
						{
							return (RasterKnownColor)4291348680U;
						}
						if (text.Equals("SLATEBLUE"))
						{
							return (RasterKnownColor)4285160141U;
						}
						if (text.Equals("SLATEGRAY"))
						{
							return (RasterKnownColor)4285563024U;
						}
						if (text.Equals("STEELBLUE"))
						{
							return (RasterKnownColor)4282811060U;
						}
						break;
					case 'T':
						if (text.Equals("TURQUOISE"))
						{
							return (RasterKnownColor)4282441936U;
						}
						break;
					}
					break;
				case 10:
				{
					char c2 = text[0];
					if (c2 > 'P')
					{
						int num3 = (int)c2;
						if (num3 != 83)
						{
							if (num3 != 84)
							{
								if (num3 == 87)
								{
									if (text.Equals("WINDOWTEXT"))
									{
										return (RasterKnownColor)4278190080U;
									}
									if (text.Equals("WHITESMOKE"))
									{
										return (RasterKnownColor)4294309365U;
									}
								}
							}
							else if (text.Equals("THREEDFACE"))
							{
								return (RasterKnownColor)4293980400U;
							}
						}
						else if (text.Equals("SANDYBROWN"))
						{
							return (RasterKnownColor)4294222944U;
						}
					}
					else
					{
						switch (c2)
						{
						case 'A':
							if (text.Equals("AQUAMARINE"))
							{
								return (RasterKnownColor)4286578644U;
							}
							break;
						case 'B':
							if (text.Equals("BACKGROUND"))
							{
								return (RasterKnownColor)4278190080U;
							}
							if (text.Equals("BUTTONFACE"))
							{
								return (RasterKnownColor)4293980400U;
							}
							if (text.Equals("BUTTONTEXT"))
							{
								return (RasterKnownColor)4278190080U;
							}
							if (text.Equals("BLUEVIOLET"))
							{
								return (RasterKnownColor)4287245282U;
							}
							break;
						case 'C':
							if (text.Equals("CHARTREUSE"))
							{
								return (RasterKnownColor)4286578432U;
							}
							break;
						case 'D':
							if (text.Equals("DARKORANGE"))
							{
								return (RasterKnownColor)4294937600U;
							}
							if (text.Equals("DARKORCHID"))
							{
								return (RasterKnownColor)4288230092U;
							}
							if (text.Equals("DARKSALMON"))
							{
								return (RasterKnownColor)4293498490U;
							}
							if (text.Equals("DARKVIOLET"))
							{
								return (RasterKnownColor)4287889619U;
							}
							if (text.Equals("DODGERBLUE"))
							{
								return (RasterKnownColor)4280193279U;
							}
							break;
						case 'G':
							if (text.Equals("GHOSTWHITE"))
							{
								return (RasterKnownColor)4294506751U;
							}
							break;
						case 'L':
							if (text.Equals("LIGHTCORAL"))
							{
								return (RasterKnownColor)4293951616U;
							}
							if (text.Equals("LIGHTGREEN"))
							{
								return (RasterKnownColor)4287688336U;
							}
							break;
						case 'M':
							if (text.Equals("MEDIUMBLUE"))
							{
								return (RasterKnownColor)4278190285U;
							}
							break;
						case 'P':
							if (text.Equals("PAPAYAWHIP"))
							{
								return (RasterKnownColor)4294963157U;
							}
							if (text.Equals("POWDERBLUE"))
							{
								return (RasterKnownColor)4289781990U;
							}
							break;
						}
					}
					break;
				}
				case 11:
				{
					char c3 = text[0];
					if (c3 > 'N')
					{
						int num4 = (int)c3;
						if (num4 != 83)
						{
							if (num4 != 84)
							{
								if (num4 != 87)
								{
									if (num4 == 89 && text.Equals("YELLOWGREEN"))
									{
										return (RasterKnownColor)4288335154U;
									}
								}
								else if (text.Equals("WINDOWFRAME"))
								{
									return (RasterKnownColor)4284769380U;
								}
							}
							else if (text.Equals("TRANSPARENT"))
							{
								return RasterKnownColor.Transparent;
							}
						}
						else
						{
							if (text.Equals("SADDLEBROWN"))
							{
								return (RasterKnownColor)4287317267U;
							}
							if (text.Equals("SPRINGGREEN"))
							{
								return (RasterKnownColor)4278255487U;
							}
						}
					}
					else
					{
						switch (c3)
						{
						case 'C':
							if (text.Equals("CAPTIONTEXT"))
							{
								return (RasterKnownColor)4278190080U;
							}
							break;
						case 'D':
							if (text.Equals("DARKMAGENTA"))
							{
								return (RasterKnownColor)4287299723U;
							}
							if (text.Equals("DEEPSKYBLUE"))
							{
								return (RasterKnownColor)4278239231U;
							}
							break;
						case 'F':
							if (text.Equals("FLORALWHITE"))
							{
								return (RasterKnownColor)4294966000U;
							}
							if (text.Equals("FORESTGREEN"))
							{
								return (RasterKnownColor)4280453922U;
							}
							break;
						case 'G':
							if (text.Equals("GREENYELLOW"))
							{
								return (RasterKnownColor)4289593135U;
							}
							break;
						case 'L':
							if (text.Equals("LIGHTSALMON"))
							{
								return (RasterKnownColor)4294942842U;
							}
							if (text.Equals("LIGHTYELLOW"))
							{
								return (RasterKnownColor)4294967264U;
							}
							break;
						case 'N':
							if (text.Equals("NAVAJOWHITE"))
							{
								return (RasterKnownColor)4294958765U;
							}
							break;
						}
					}
					break;
				}
				case 12:
				{
					int num5 = (int)text[0];
					if (num5 != 65)
					{
						if (num5 != 66)
						{
							if (num5 != 68)
							{
								if (num5 != 76)
								{
									if (num5 == 77)
									{
										if (text.Equals("MEDIUMORCHID"))
										{
											return (RasterKnownColor)4290401747U;
										}
										if (text.Equals("MEDIUMPURPLE"))
										{
											return (RasterKnownColor)4287852763U;
										}
										if (text.Equals("MIDNIGHTBLUE"))
										{
											return (RasterKnownColor)4279834992U;
										}
									}
								}
								else
								{
									if (text.Equals("LIGHTSKYBLUE"))
									{
										return (RasterKnownColor)4287090426U;
									}
									if (text.Equals("LEMONCHIFFON"))
									{
										return (RasterKnownColor)4294965965U;
									}
								}
							}
							else if (text.Equals("DARKSEAGREEN"))
							{
								return (RasterKnownColor)4287609999U;
							}
						}
						else if (text.Equals("BUTTONSHADOW"))
						{
							return (RasterKnownColor)4288716960U;
						}
					}
					else
					{
						if (text.Equals("ACTIVEBORDER"))
						{
							return (RasterKnownColor)4290032820U;
						}
						if (text.Equals("APPWORKSPACE"))
						{
							return (RasterKnownColor)4289440683U;
						}
						if (text.Equals("ANTIQUEWHITE"))
						{
							return (RasterKnownColor)4294634455U;
						}
					}
					break;
				}
				case 13:
				{
					int num6 = (int)text[0];
					if (num6 != 65)
					{
						if (num6 != 68)
						{
							if (num6 != 72)
							{
								if (num6 != 76)
								{
									if (num6 == 80)
									{
										if (text.Equals("PALEGOLDENROD"))
										{
											return (RasterKnownColor)4293847210U;
										}
										if (text.Equals("PALETURQUOISE"))
										{
											return (RasterKnownColor)4289720046U;
										}
										if (text.Equals("PALEVIOLETRED"))
										{
											return (RasterKnownColor)4292571283U;
										}
									}
								}
								else
								{
									if (text.Equals("LIGHTSEAGREEN"))
									{
										return (RasterKnownColor)4280332970U;
									}
									if (text.Equals("LAVENDERBLUSH"))
									{
										return (RasterKnownColor)4294963445U;
									}
								}
							}
							else if (text.Equals("HIGHLIGHTTEXT"))
							{
								return (RasterKnownColor)4294967295U;
							}
						}
						else
						{
							if (text.Equals("DARKSLATEBLUE"))
							{
								return (RasterKnownColor)4282924427U;
							}
							if (text.Equals("DARKSLATEGRAY"))
							{
								return (RasterKnownColor)4281290575U;
							}
							if (text.Equals("DARKGOLDENROD"))
							{
								return (RasterKnownColor)4290283019U;
							}
							if (text.Equals("DARKTURQUOISE"))
							{
								return (RasterKnownColor)4278243025U;
							}
						}
					}
					else if (text.Equals("ACTIVECAPTION"))
					{
						return (RasterKnownColor)4288263377U;
					}
					break;
				}
				case 14:
					switch (text[0])
					{
					case 'B':
						if (text.Equals("BLANCHEDALMOND"))
						{
							return (RasterKnownColor)4294962125U;
						}
						break;
					case 'C':
						if (text.Equals("CORNFLOWERBLUE"))
						{
							return (RasterKnownColor)4284782061U;
						}
						break;
					case 'D':
						if (text.Equals("DARKOLIVEGREEN"))
						{
							return (RasterKnownColor)4283788079U;
						}
						break;
					case 'I':
						if (text.Equals("INACTIVEBORDER"))
						{
							return (RasterKnownColor)4294244348U;
						}
						if (text.Equals("INFOBACKGROUND"))
						{
							return (RasterKnownColor)4294967265U;
						}
						break;
					case 'L':
						if (text.Equals("LIGHTSLATEGRAY"))
						{
							return (RasterKnownColor)4286023833U;
						}
						if (text.Equals("LIGHTSTEELBLUE"))
						{
							return (RasterKnownColor)4289774814U;
						}
						break;
					case 'M':
						if (text.Equals("MEDIUMSEAGREEN"))
						{
							return (RasterKnownColor)4282168177U;
						}
						break;
					}
					break;
				case 15:
					if (text.Equals("MEDIUMSLATEBLUE"))
					{
						return (RasterKnownColor)4286277870U;
					}
					if (text.Equals("MEDIUMTURQUOISE"))
					{
						return (RasterKnownColor)4282962380U;
					}
					if (text.Equals("MEDIUMVIOLETRED"))
					{
						return (RasterKnownColor)4291237253U;
					}
					if (text.Equals("BUTTONHIGHLIGHT"))
					{
						return (RasterKnownColor)4294967295U;
					}
					if (text.Equals("INACTIVECAPTION"))
					{
						return (RasterKnownColor)4290760155U;
					}
					if (text.Equals("THREEDHIGHLIGHT"))
					{
						return (RasterKnownColor)4293125091U;
					}
					break;
				case 16:
					if (text.Equals("THREEDDARKSHADOW"))
					{
						return (RasterKnownColor)4285098345U;
					}
					if (text.Equals("MEDIUMAQUAMARINE"))
					{
						return (RasterKnownColor)4284927402U;
					}
					break;
				case 17:
					if (text.Equals("THREEDLIGHTSHADOW"))
					{
						return (RasterKnownColor)4294967295U;
					}
					if (text.Equals("MEDIUMSPRINGGREEN"))
					{
						return (RasterKnownColor)4278254234U;
					}
					break;
				case 19:
					if (text.Equals("INACTIVECAPTIONTEXT"))
					{
						return (RasterKnownColor)4282601044U;
					}
					break;
				case 20:
					if (text.Equals("LIGHTGOLDENRODYELLOW"))
					{
						return (RasterKnownColor)4294638290U;
					}
					break;
				}
			}
			return RasterKnownColor.UnknownColor;
		}
	}
}
