using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using SubSonic.Utilities;

namespace SubSonic.Sugar
{
	/// <summary>
	/// Summary for the Strings class
	/// </summary>
	// Token: 0x02000076 RID: 118
	public static class Strings
	{
		/// <summary>
		/// Initializes the <see cref="T:SubSonic.Sugar.Strings" /> class.
		/// </summary>
		// Token: 0x06000687 RID: 1671 RVA: 0x0001EF19 File Offset: 0x0001D119
		static Strings()
		{
			Strings.FillEntities();
			Strings.FillUSStates();
		}

		/// <summary>
		/// Strips the last specified chars from a string.
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <param name="removeFromEnd">The remove from end.</param>
		/// <returns></returns>
		// Token: 0x06000688 RID: 1672 RVA: 0x0001EF3C File Offset: 0x0001D13C
		public static string Chop(string sourceString, int removeFromEnd)
		{
			string text = sourceString;
			if (removeFromEnd > 0 && sourceString.Length > removeFromEnd - 1)
			{
				text = text.Remove(sourceString.Length - removeFromEnd, removeFromEnd);
			}
			return text;
		}

		/// <summary>
		/// Strips the last specified chars from a string.
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <param name="backDownTo">The back down to.</param>
		/// <returns></returns>
		// Token: 0x06000689 RID: 1673 RVA: 0x0001EF6C File Offset: 0x0001D16C
		public static string Chop(string sourceString, string backDownTo)
		{
			int num = sourceString.LastIndexOf(backDownTo);
			int num2 = 0;
			if (num > 0)
			{
				num2 = sourceString.Length - num;
			}
			string text = sourceString;
			if (sourceString.Length > num2 - 1)
			{
				text = text.Remove(num, num2);
			}
			return text;
		}

		/// <summary>
		/// Removes the specified chars from the beginning of a string.
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <param name="removeFromBeginning">The remove from beginning.</param>
		/// <returns></returns>
		// Token: 0x0600068A RID: 1674 RVA: 0x0001EFA8 File Offset: 0x0001D1A8
		public static string Clip(string sourceString, int removeFromBeginning)
		{
			string text = sourceString;
			if (sourceString.Length > removeFromBeginning)
			{
				text = text.Remove(0, removeFromBeginning);
			}
			return text;
		}

		/// <summary>
		/// Removes chars from the beginning of a string, up to the specified string
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <param name="removeUpTo">The remove up to.</param>
		/// <returns></returns>
		// Token: 0x0600068B RID: 1675 RVA: 0x0001EFCC File Offset: 0x0001D1CC
		public static string Clip(string sourceString, string removeUpTo)
		{
			int num = sourceString.IndexOf(removeUpTo);
			string text = sourceString;
			if (sourceString.Length > num && num > 0)
			{
				text = text.Remove(0, num);
			}
			return text;
		}

		/// <summary>
		/// Strips the last char from a a string.
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <returns></returns>
		// Token: 0x0600068C RID: 1676 RVA: 0x0001EFFA File Offset: 0x0001D1FA
		public static string Chop(string sourceString)
		{
			return Strings.Chop(sourceString, 1);
		}

		/// <summary>
		/// Strips the last char from a a string.
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <returns></returns>
		// Token: 0x0600068D RID: 1677 RVA: 0x0001F003 File Offset: 0x0001D203
		public static string Clip(string sourceString)
		{
			return Strings.Clip(sourceString, 1);
		}

		/// <summary>
		/// Returns text that is located between the startText and endText tags.
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <param name="startText">The text from which to start the crop</param>
		/// <param name="endText">The endpoint of the crop</param>
		/// <returns></returns>
		// Token: 0x0600068E RID: 1678 RVA: 0x0001F00C File Offset: 0x0001D20C
		public static string Crop(string sourceString, string startText, string endText)
		{
			int num = sourceString.IndexOf(startText, StringComparison.CurrentCultureIgnoreCase);
			if (num == -1)
			{
				return string.Empty;
			}
			num += startText.Length;
			int num2 = sourceString.IndexOf(endText, num, StringComparison.CurrentCultureIgnoreCase);
			if (num2 == -1)
			{
				return string.Empty;
			}
			return sourceString.Substring(num, num2 - num);
		}

		/// <summary>
		/// Removes excess white space in a string.
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <returns></returns>
		// Token: 0x0600068F RID: 1679 RVA: 0x0001F054 File Offset: 0x0001D254
		public static string Squeeze(string sourceString)
		{
			char[] separator = new char[]
			{
				' '
			};
			string[] array = sourceString.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string text in array)
			{
				if (!string.IsNullOrEmpty(text.Trim()))
				{
					stringBuilder.Append(text + " ");
				}
			}
			string text2 = Strings.Chop(stringBuilder.ToString());
			return text2.Trim();
		}

		/// <summary>
		/// Creates a string array based on the words in a sentence
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <returns></returns>
		// Token: 0x06000690 RID: 1680 RVA: 0x0001F0D0 File Offset: 0x0001D2D0
		public static string[] ToWords(string sourceString)
		{
			string text = sourceString.Trim();
			return text.Split(new char[]
			{
				' '
			}, StringSplitOptions.RemoveEmptyEntries);
		}

		/// <summary>
		/// Strips all HTML tags from a string
		/// </summary>
		/// <param name="htmlString">The HTML string.</param>
		/// <returns></returns>
		// Token: 0x06000691 RID: 1681 RVA: 0x0001F0F8 File Offset: 0x0001D2F8
		public static string StripHTML(string htmlString)
		{
			return Strings.StripHTML(htmlString, string.Empty);
		}

		/// <summary>
		/// Strips all HTML tags from a string and replaces the tags with the specified replacement
		/// </summary>
		/// <param name="htmlString">The HTML string.</param>
		/// <param name="htmlPlaceHolder">The HTML place holder.</param>
		/// <returns></returns>
		// Token: 0x06000692 RID: 1682 RVA: 0x0001F108 File Offset: 0x0001D308
		public static string StripHTML(string htmlString, string htmlPlaceHolder)
		{
			string text = Regex.Replace(htmlString, "<(.|\\n)*?>", htmlPlaceHolder);
			text = text.Replace("&nbsp;", string.Empty);
			text = text.Replace("&amp;", "&");
			text = text.Replace("&gt;", ">");
			return text.Replace("&lt;", "<");
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x0001F167 File Offset: 0x0001D367
		[Obsolete("Will be removed in future versions. Use Validation.IsEmail instead")]
		public static bool IsValidEmail(string emailAddressString)
		{
			return Validation.IsEmail(emailAddressString);
		}

		/// <summary>
		/// Convert string to proper case
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <returns></returns>
		// Token: 0x06000694 RID: 1684 RVA: 0x0001F170 File Offset: 0x0001D370
		public static string ToProper(string sourceString)
		{
			return Inflector.ToPascalCase(sourceString);
		}

		/// <summary>
		/// Converts a generic List collection to a single comma-delimitted string.
		/// </summary>
		/// <param name="list">The list.</param>
		/// <returns></returns>
		// Token: 0x06000695 RID: 1685 RVA: 0x0001F185 File Offset: 0x0001D385
		public static string ToDelimitedList(List<string> list)
		{
			return Strings.ToDelimitedList(list, ",");
		}

		/// <summary>
		/// Converts a generic List collection to a single string using the specified delimitter.
		/// </summary>
		/// <param name="list">The list.</param>
		/// <param name="delimiter">The delimiter.</param>
		/// <returns></returns>
		// Token: 0x06000696 RID: 1686 RVA: 0x0001F194 File Offset: 0x0001D394
		public static string ToDelimitedList(List<string> list, string delimiter)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string str in list)
			{
				stringBuilder.Append(str + delimiter);
			}
			string sourceString = stringBuilder.ToString();
			return Strings.Chop(sourceString);
		}

		/// <summary>
		/// Converts an array of strings to a single string using the specified delimitter.
		/// </summary>
		/// <param name="list">The list.</param>
		/// <param name="delimiter">The delimiter.</param>
		/// <returns></returns>
		// Token: 0x06000697 RID: 1687 RVA: 0x0001F200 File Offset: 0x0001D400
		public static string ToDelimitedList(string[] list, string delimiter)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string str in list)
			{
				stringBuilder.Append(str + delimiter);
			}
			string sourceString = stringBuilder.ToString();
			return Strings.Chop(sourceString);
		}

		/// <summary>
		/// Camels to proper.
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <returns></returns>
		// Token: 0x06000698 RID: 1688 RVA: 0x0001F249 File Offset: 0x0001D449
		public static string CamelToProper(string sourceString)
		{
			return Utility.ParseCamelToProper(sourceString);
		}

		/// <summary>
		/// Plurals to singular.
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <returns></returns>
		// Token: 0x06000699 RID: 1689 RVA: 0x0001F251 File Offset: 0x0001D451
		public static string PluralToSingular(string sourceString)
		{
			return Inflector.MakeSingular(sourceString);
		}

		/// <summary>
		/// Singulars to plural.
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <returns></returns>
		// Token: 0x0600069A RID: 1690 RVA: 0x0001F259 File Offset: 0x0001D459
		public static string SingularToPlural(string sourceString)
		{
			return Inflector.MakePlural(sourceString);
		}

		/// <summary>
		/// Make plural when count is not one
		/// </summary>
		/// <param name="number">The number of things</param>
		/// <param name="sourceString">The source string.</param>
		/// <returns></returns>
		// Token: 0x0600069B RID: 1691 RVA: 0x0001F261 File Offset: 0x0001D461
		public static string Pluralize(int number, string sourceString)
		{
			if (number == 1)
			{
				return number + " " + Inflector.MakeSingular(sourceString);
			}
			return number + " " + Inflector.MakePlural(sourceString);
		}

		/// <summary>
		/// Strips the specified input.
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <param name="stripValue">The strip value.</param>
		/// <returns></returns>
		// Token: 0x0600069C RID: 1692 RVA: 0x0001F294 File Offset: 0x0001D494
		public static string Strip(string sourceString, string stripValue)
		{
			if (!string.IsNullOrEmpty(stripValue))
			{
				string[] array = stripValue.Split(new char[]
				{
					','
				});
				for (int i = 0; i < array.Length; i++)
				{
					if (!string.IsNullOrEmpty(sourceString))
					{
						sourceString = Regex.Replace(sourceString, array[i], string.Empty);
					}
				}
			}
			return sourceString;
		}

		/// <summary>
		/// Replaces most non-alpha-numeric chars
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <returns></returns>
		// Token: 0x0600069D RID: 1693 RVA: 0x0001F2E4 File Offset: 0x0001D4E4
		public static string StripNonAlphaNumeric(string sourceString)
		{
			return Utility.StripNonAlphaNumeric(sourceString);
		}

		/// <summary>
		/// Replaces most non-alpha-numeric chars
		/// </summary>
		/// <param name="sourceString">The source string.</param>
		/// <param name="cReplace">The placeholder character to use for replacement</param>
		/// <returns></returns>
		// Token: 0x0600069E RID: 1694 RVA: 0x0001F2EC File Offset: 0x0001D4EC
		public static string StripNonAlphaNumeric(string sourceString, char cReplace)
		{
			return Utility.StripNonAlphaNumeric(sourceString, cReplace);
		}

		/// <summary>
		/// Converts ASCII encoding to Unicode
		/// </summary>
		/// <param name="asciiCode">The ASCII code.</param>
		/// <returns></returns>
		// Token: 0x0600069F RID: 1695 RVA: 0x0001F2F8 File Offset: 0x0001D4F8
		public static string AsciiToUnicode(int asciiCode)
		{
			Encoding utf = Encoding.UTF32;
			byte[] bytes = utf.GetBytes(((char)asciiCode).ToString());
			return utf.GetString(bytes);
		}

		/// <summary>
		/// Converts Text to HTML-encoded string
		/// </summary>
		/// <param name="textString">The text string.</param>
		/// <returns></returns>
		// Token: 0x060006A0 RID: 1696 RVA: 0x0001F324 File Offset: 0x0001D524
		public static string TextToEntity(string textString)
		{
			foreach (KeyValuePair<int, string> keyValuePair in Strings._entityTable)
			{
				textString = textString.Replace(Strings.AsciiToUnicode(keyValuePair.Key), keyValuePair.Value);
			}
			return textString.Replace(Strings.AsciiToUnicode(38), "&amp;");
		}

		/// <summary>
		/// Converts HTML-encoded bits to Text
		/// </summary>
		/// <param name="entityText">The entity text.</param>
		/// <returns></returns>
		// Token: 0x060006A1 RID: 1697 RVA: 0x0001F39C File Offset: 0x0001D59C
		public static string EntityToText(string entityText)
		{
			entityText = entityText.Replace("&amp;", "&");
			foreach (KeyValuePair<int, string> keyValuePair in Strings._entityTable)
			{
				entityText = entityText.Replace(keyValuePair.Value, Strings.AsciiToUnicode(keyValuePair.Key));
			}
			return entityText;
		}

		/// <summary>
		/// Fills the entities.
		/// </summary>
		// Token: 0x060006A2 RID: 1698 RVA: 0x0001F418 File Offset: 0x0001D618
		private static void FillEntities()
		{
			Strings._entityTable.Add(160, "&nbsp;");
			Strings._entityTable.Add(161, "&iexcl;");
			Strings._entityTable.Add(162, "&cent;");
			Strings._entityTable.Add(163, "&pound;");
			Strings._entityTable.Add(164, "&curren;");
			Strings._entityTable.Add(165, "&yen;");
			Strings._entityTable.Add(166, "&brvbar;");
			Strings._entityTable.Add(167, "&sect;");
			Strings._entityTable.Add(168, "&uml;");
			Strings._entityTable.Add(169, "&copy;");
			Strings._entityTable.Add(170, "&ordf;");
			Strings._entityTable.Add(171, "&laquo;");
			Strings._entityTable.Add(172, "&not;");
			Strings._entityTable.Add(173, "&shy;");
			Strings._entityTable.Add(174, "&reg;");
			Strings._entityTable.Add(175, "&macr;");
			Strings._entityTable.Add(176, "&deg;");
			Strings._entityTable.Add(177, "&plusmn;");
			Strings._entityTable.Add(178, "&sup2;");
			Strings._entityTable.Add(179, "&sup3;");
			Strings._entityTable.Add(180, "&acute;");
			Strings._entityTable.Add(181, "&micro;");
			Strings._entityTable.Add(182, "&para;");
			Strings._entityTable.Add(183, "&middot;");
			Strings._entityTable.Add(184, "&cedil;");
			Strings._entityTable.Add(185, "&sup1;");
			Strings._entityTable.Add(186, "&ordm;");
			Strings._entityTable.Add(187, "&raquo;");
			Strings._entityTable.Add(188, "&frac14;");
			Strings._entityTable.Add(189, "&frac12;");
			Strings._entityTable.Add(190, "&frac34;");
			Strings._entityTable.Add(191, "&iquest;");
			Strings._entityTable.Add(192, "&Agrave;");
			Strings._entityTable.Add(193, "&Aacute;");
			Strings._entityTable.Add(194, "&Acirc;");
			Strings._entityTable.Add(195, "&Atilde;");
			Strings._entityTable.Add(196, "&Auml;");
			Strings._entityTable.Add(197, "&Aring;");
			Strings._entityTable.Add(198, "&AElig;");
			Strings._entityTable.Add(199, "&Ccedil;");
			Strings._entityTable.Add(200, "&Egrave;");
			Strings._entityTable.Add(201, "&Eacute;");
			Strings._entityTable.Add(202, "&Ecirc;");
			Strings._entityTable.Add(203, "&Euml;");
			Strings._entityTable.Add(204, "&Igrave;");
			Strings._entityTable.Add(205, "&Iacute;");
			Strings._entityTable.Add(206, "&Icirc;");
			Strings._entityTable.Add(207, "&Iuml;");
			Strings._entityTable.Add(208, "&ETH;");
			Strings._entityTable.Add(209, "&Ntilde;");
			Strings._entityTable.Add(210, "&Ograve;");
			Strings._entityTable.Add(211, "&Oacute;");
			Strings._entityTable.Add(212, "&Ocirc;");
			Strings._entityTable.Add(213, "&Otilde;");
			Strings._entityTable.Add(214, "&Ouml;");
			Strings._entityTable.Add(215, "&times;");
			Strings._entityTable.Add(216, "&Oslash;");
			Strings._entityTable.Add(217, "&Ugrave;");
			Strings._entityTable.Add(218, "&Uacute;");
			Strings._entityTable.Add(219, "&Ucirc;");
			Strings._entityTable.Add(220, "&Uuml;");
			Strings._entityTable.Add(221, "&Yacute;");
			Strings._entityTable.Add(222, "&THORN;");
			Strings._entityTable.Add(223, "&szlig;");
			Strings._entityTable.Add(224, "&agrave;");
			Strings._entityTable.Add(225, "&aacute;");
			Strings._entityTable.Add(226, "&acirc;");
			Strings._entityTable.Add(227, "&atilde;");
			Strings._entityTable.Add(228, "&auml;");
			Strings._entityTable.Add(229, "&aring;");
			Strings._entityTable.Add(230, "&aelig;");
			Strings._entityTable.Add(231, "&ccedil;");
			Strings._entityTable.Add(232, "&egrave;");
			Strings._entityTable.Add(233, "&eacute;");
			Strings._entityTable.Add(234, "&ecirc;");
			Strings._entityTable.Add(235, "&euml;");
			Strings._entityTable.Add(236, "&igrave;");
			Strings._entityTable.Add(237, "&iacute;");
			Strings._entityTable.Add(238, "&icirc;");
			Strings._entityTable.Add(239, "&iuml;");
			Strings._entityTable.Add(240, "&eth;");
			Strings._entityTable.Add(241, "&ntilde;");
			Strings._entityTable.Add(242, "&ograve;");
			Strings._entityTable.Add(243, "&oacute;");
			Strings._entityTable.Add(244, "&ocirc;");
			Strings._entityTable.Add(245, "&otilde;");
			Strings._entityTable.Add(246, "&ouml;");
			Strings._entityTable.Add(247, "&divide;");
			Strings._entityTable.Add(248, "&oslash;");
			Strings._entityTable.Add(249, "&ugrave;");
			Strings._entityTable.Add(250, "&uacute;");
			Strings._entityTable.Add(251, "&ucirc;");
			Strings._entityTable.Add(252, "&uuml;");
			Strings._entityTable.Add(253, "&yacute;");
			Strings._entityTable.Add(254, "&thorn;");
			Strings._entityTable.Add(255, "&yuml;");
			Strings._entityTable.Add(402, "&fnof;");
			Strings._entityTable.Add(913, "&Alpha;");
			Strings._entityTable.Add(914, "&Beta;");
			Strings._entityTable.Add(915, "&Gamma;");
			Strings._entityTable.Add(916, "&Delta;");
			Strings._entityTable.Add(917, "&Epsilon;");
			Strings._entityTable.Add(918, "&Zeta;");
			Strings._entityTable.Add(919, "&Eta;");
			Strings._entityTable.Add(920, "&Theta;");
			Strings._entityTable.Add(921, "&Iota;");
			Strings._entityTable.Add(922, "&Kappa;");
			Strings._entityTable.Add(923, "&Lambda;");
			Strings._entityTable.Add(924, "&Mu;");
			Strings._entityTable.Add(925, "&Nu;");
			Strings._entityTable.Add(926, "&Xi;");
			Strings._entityTable.Add(927, "&Omicron;");
			Strings._entityTable.Add(928, "&Pi;");
			Strings._entityTable.Add(929, "&Rho;");
			Strings._entityTable.Add(931, "&Sigma;");
			Strings._entityTable.Add(932, "&Tau;");
			Strings._entityTable.Add(933, "&Upsilon;");
			Strings._entityTable.Add(934, "&Phi;");
			Strings._entityTable.Add(935, "&Chi;");
			Strings._entityTable.Add(936, "&Psi;");
			Strings._entityTable.Add(937, "&Omega;");
			Strings._entityTable.Add(945, "&alpha;");
			Strings._entityTable.Add(946, "&beta;");
			Strings._entityTable.Add(947, "&gamma;");
			Strings._entityTable.Add(948, "&delta;");
			Strings._entityTable.Add(949, "&epsilon;");
			Strings._entityTable.Add(950, "&zeta;");
			Strings._entityTable.Add(951, "&eta;");
			Strings._entityTable.Add(952, "&theta;");
			Strings._entityTable.Add(953, "&iota;");
			Strings._entityTable.Add(954, "&kappa;");
			Strings._entityTable.Add(955, "&lambda;");
			Strings._entityTable.Add(956, "&mu;");
			Strings._entityTable.Add(957, "&nu;");
			Strings._entityTable.Add(958, "&xi;");
			Strings._entityTable.Add(959, "&omicron;");
			Strings._entityTable.Add(960, "&pi;");
			Strings._entityTable.Add(961, "&rho;");
			Strings._entityTable.Add(962, "&sigmaf;");
			Strings._entityTable.Add(963, "&sigma;");
			Strings._entityTable.Add(964, "&tau;");
			Strings._entityTable.Add(965, "&upsilon;");
			Strings._entityTable.Add(966, "&phi;");
			Strings._entityTable.Add(967, "&chi;");
			Strings._entityTable.Add(968, "&psi;");
			Strings._entityTable.Add(969, "&omega;");
			Strings._entityTable.Add(977, "&thetasym;");
			Strings._entityTable.Add(978, "&upsih;");
			Strings._entityTable.Add(982, "&piv;");
			Strings._entityTable.Add(8226, "&bull;");
			Strings._entityTable.Add(8230, "&hellip;");
			Strings._entityTable.Add(8242, "&prime;");
			Strings._entityTable.Add(8243, "&Prime;");
			Strings._entityTable.Add(8254, "&oline;");
			Strings._entityTable.Add(8260, "&frasl;");
			Strings._entityTable.Add(8472, "&weierp;");
			Strings._entityTable.Add(8465, "&image;");
			Strings._entityTable.Add(8476, "&real;");
			Strings._entityTable.Add(8482, "&trade;");
			Strings._entityTable.Add(8501, "&alefsym;");
			Strings._entityTable.Add(8592, "&larr;");
			Strings._entityTable.Add(8593, "&uarr;");
			Strings._entityTable.Add(8594, "&rarr;");
			Strings._entityTable.Add(8595, "&darr;");
			Strings._entityTable.Add(8596, "&harr;");
			Strings._entityTable.Add(8629, "&crarr;");
			Strings._entityTable.Add(8656, "&lArr;");
			Strings._entityTable.Add(8657, "&uArr;");
			Strings._entityTable.Add(8658, "&rArr;");
			Strings._entityTable.Add(8659, "&dArr;");
			Strings._entityTable.Add(8660, "&hArr;");
			Strings._entityTable.Add(8704, "&forall;");
			Strings._entityTable.Add(8706, "&part;");
			Strings._entityTable.Add(8707, "&exist;");
			Strings._entityTable.Add(8709, "&empty;");
			Strings._entityTable.Add(8711, "&nabla;");
			Strings._entityTable.Add(8712, "&isin;");
			Strings._entityTable.Add(8713, "&notin;");
			Strings._entityTable.Add(8715, "&ni;");
			Strings._entityTable.Add(8719, "&prod;");
			Strings._entityTable.Add(8721, "&sum;");
			Strings._entityTable.Add(8722, "&minus;");
			Strings._entityTable.Add(8727, "&lowast;");
			Strings._entityTable.Add(8730, "&radic;");
			Strings._entityTable.Add(8733, "&prop;");
			Strings._entityTable.Add(8734, "&infin;");
			Strings._entityTable.Add(8736, "&ang;");
			Strings._entityTable.Add(8743, "&and;");
			Strings._entityTable.Add(8744, "&or;");
			Strings._entityTable.Add(8745, "&cap;");
			Strings._entityTable.Add(8746, "&cup;");
			Strings._entityTable.Add(8747, "&int;");
			Strings._entityTable.Add(8756, "&there4;");
			Strings._entityTable.Add(8764, "&sim;");
			Strings._entityTable.Add(8773, "&cong;");
			Strings._entityTable.Add(8776, "&asymp;");
			Strings._entityTable.Add(8800, "&ne;");
			Strings._entityTable.Add(8801, "&equiv;");
			Strings._entityTable.Add(8804, "&le;");
			Strings._entityTable.Add(8805, "&ge;");
			Strings._entityTable.Add(8834, "&sub;");
			Strings._entityTable.Add(8835, "&sup;");
			Strings._entityTable.Add(8836, "&nsub;");
			Strings._entityTable.Add(8838, "&sube;");
			Strings._entityTable.Add(8839, "&supe;");
			Strings._entityTable.Add(8853, "&oplus;");
			Strings._entityTable.Add(8855, "&otimes;");
			Strings._entityTable.Add(8869, "&perp;");
			Strings._entityTable.Add(8901, "&sdot;");
			Strings._entityTable.Add(8968, "&lceil;");
			Strings._entityTable.Add(8969, "&rceil;");
			Strings._entityTable.Add(8970, "&lfloor;");
			Strings._entityTable.Add(8971, "&rfloor;");
			Strings._entityTable.Add(9001, "&lang;");
			Strings._entityTable.Add(9002, "&rang;");
			Strings._entityTable.Add(9674, "&loz;");
			Strings._entityTable.Add(9824, "&spades;");
			Strings._entityTable.Add(9827, "&clubs;");
			Strings._entityTable.Add(9829, "&hearts;");
			Strings._entityTable.Add(9830, "&diams;");
			Strings._entityTable.Add(34, "&quot;");
			Strings._entityTable.Add(60, "&lt;");
			Strings._entityTable.Add(62, "&gt;");
			Strings._entityTable.Add(338, "&OElig;");
			Strings._entityTable.Add(339, "&oelig;");
			Strings._entityTable.Add(352, "&Scaron;");
			Strings._entityTable.Add(353, "&scaron;");
			Strings._entityTable.Add(376, "&Yuml;");
			Strings._entityTable.Add(710, "&circ;");
			Strings._entityTable.Add(732, "&tilde;");
			Strings._entityTable.Add(8194, "&ensp;");
			Strings._entityTable.Add(8195, "&emsp;");
			Strings._entityTable.Add(8201, "&thinsp;");
			Strings._entityTable.Add(8204, "&zwnj;");
			Strings._entityTable.Add(8205, "&zwj;");
			Strings._entityTable.Add(8206, "&lrm;");
			Strings._entityTable.Add(8207, "&rlm;");
			Strings._entityTable.Add(8211, "&ndash;");
			Strings._entityTable.Add(8212, "&mdash;");
			Strings._entityTable.Add(8216, "&lsquo;");
			Strings._entityTable.Add(8217, "&rsquo;");
			Strings._entityTable.Add(8218, "&sbquo;");
			Strings._entityTable.Add(8220, "&ldquo;");
			Strings._entityTable.Add(8221, "&rdquo;");
			Strings._entityTable.Add(8222, "&bdquo;");
			Strings._entityTable.Add(8224, "&dagger;");
			Strings._entityTable.Add(8225, "&Dagger;");
			Strings._entityTable.Add(8240, "&permil;");
			Strings._entityTable.Add(8249, "&lsaquo;");
			Strings._entityTable.Add(8250, "&rsaquo;");
			Strings._entityTable.Add(8364, "&euro;");
		}

		/// <summary>
		/// Converts US State Name to it's two-character abbreviation. Returns null if the state name was not found.
		/// </summary>
		/// <param name="stateName">US State Name (ie Texas)</param>
		/// <returns></returns>
		// Token: 0x060006A3 RID: 1699 RVA: 0x000207B8 File Offset: 0x0001E9B8
		public static string USStateNameToAbbrev(string stateName)
		{
			stateName = stateName.ToUpper();
			foreach (KeyValuePair<string, string> keyValuePair in Strings._USStateTable)
			{
				if (stateName == keyValuePair.Key)
				{
					return keyValuePair.Value;
				}
			}
			return null;
		}

		/// <summary>
		/// Converts a two-character US State Abbreviation to it's official Name Returns null if the abbreviation was not found.
		/// </summary>
		/// <param name="stateAbbrev">US State Name (ie Texas)</param>
		/// <returns></returns>
		// Token: 0x060006A4 RID: 1700 RVA: 0x00020828 File Offset: 0x0001EA28
		public static string USStateAbbrevToName(string stateAbbrev)
		{
			stateAbbrev = stateAbbrev.ToUpper();
			foreach (KeyValuePair<string, string> keyValuePair in Strings._USStateTable)
			{
				if (stateAbbrev == keyValuePair.Value)
				{
					return keyValuePair.Key;
				}
			}
			return null;
		}

		/// <summary>
		/// Fills the US States.
		/// </summary>
		// Token: 0x060006A5 RID: 1701 RVA: 0x00020898 File Offset: 0x0001EA98
		private static void FillUSStates()
		{
			Strings._USStateTable.Add("ALABAMA", "AL");
			Strings._USStateTable.Add("ALASKA", "AK");
			Strings._USStateTable.Add("AMERICAN SAMOA", "AS");
			Strings._USStateTable.Add("ARIZONA ", "AZ");
			Strings._USStateTable.Add("ARKANSAS", "AR");
			Strings._USStateTable.Add("CALIFORNIA ", "CA");
			Strings._USStateTable.Add("COLORADO ", "CO");
			Strings._USStateTable.Add("CONNECTICUT", "CT");
			Strings._USStateTable.Add("DELAWARE", "DE");
			Strings._USStateTable.Add("DISTRICT OF COLUMBIA", "DC");
			Strings._USStateTable.Add("FEDERATED STATES OF MICRONESIA", "FM");
			Strings._USStateTable.Add("FLORIDA", "FL");
			Strings._USStateTable.Add("GEORGIA", "GA");
			Strings._USStateTable.Add("GUAM ", "GU");
			Strings._USStateTable.Add("HAWAII", "HI");
			Strings._USStateTable.Add("IDAHO", "ID");
			Strings._USStateTable.Add("ILLINOIS", "IL");
			Strings._USStateTable.Add("INDIANA", "IN");
			Strings._USStateTable.Add("IOWA", "IA");
			Strings._USStateTable.Add("KANSAS", "KS");
			Strings._USStateTable.Add("KENTUCKY", "KY");
			Strings._USStateTable.Add("LOUISIANA", "LA");
			Strings._USStateTable.Add("MAINE", "ME");
			Strings._USStateTable.Add("MARSHALL ISLANDS", "MH");
			Strings._USStateTable.Add("MARYLAND", "MD");
			Strings._USStateTable.Add("MASSACHUSETTS", "MA");
			Strings._USStateTable.Add("MICHIGAN", "MI");
			Strings._USStateTable.Add("MINNESOTA", "MN");
			Strings._USStateTable.Add("MISSISSIPPI", "MS");
			Strings._USStateTable.Add("MISSOURI", "MO");
			Strings._USStateTable.Add("MONTANA", "MT");
			Strings._USStateTable.Add("NEBRASKA", "NE");
			Strings._USStateTable.Add("NEVADA", "NV");
			Strings._USStateTable.Add("NEW HAMPSHIRE", "NH");
			Strings._USStateTable.Add("NEW JERSEY", "NJ");
			Strings._USStateTable.Add("NEW MEXICO", "NM");
			Strings._USStateTable.Add("NEW YORK", "NY");
			Strings._USStateTable.Add("NORTH CAROLINA", "NC");
			Strings._USStateTable.Add("NORTH DAKOTA", "ND");
			Strings._USStateTable.Add("NORTHERN MARIANA ISLANDS", "MP");
			Strings._USStateTable.Add("OHIO", "OH");
			Strings._USStateTable.Add("OKLAHOMA", "OK");
			Strings._USStateTable.Add("OREGON", "OR");
			Strings._USStateTable.Add("PALAU", "PW");
			Strings._USStateTable.Add("PENNSYLVANIA", "PA");
			Strings._USStateTable.Add("PUERTO RICO", "PR");
			Strings._USStateTable.Add("RHODE ISLAND", "RI");
			Strings._USStateTable.Add("SOUTH CAROLINA", "SC");
			Strings._USStateTable.Add("SOUTH DAKOTA", "SD");
			Strings._USStateTable.Add("TENNESSEE", "TN");
			Strings._USStateTable.Add("TEXAS", "TX");
			Strings._USStateTable.Add("UTAH", "UT");
			Strings._USStateTable.Add("VERMONT", "VT");
			Strings._USStateTable.Add("VIRGIN ISLANDS", "VI");
			Strings._USStateTable.Add("VIRGINIA ", "VA");
			Strings._USStateTable.Add("WASHINGTON", "WA");
			Strings._USStateTable.Add("WEST VIRGINIA", "WV");
			Strings._USStateTable.Add("WISCONSIN", "WI");
			Strings._USStateTable.Add("WYOMING", "WY");
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x00020D41 File Offset: 0x0001EF41
		[Obsolete("Will be removed in future versions. Use Validation.IsAlpha instead")]
		public static bool IsAlpha(string s)
		{
			return Validation.IsAlpha(s);
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x00020D49 File Offset: 0x0001EF49
		[Obsolete("Will be removed in future versions. Use Validation.IsAlphaNumeric instead")]
		public static bool IsAlphaNumeric(string s)
		{
			return Validation.IsAlphaNumeric(s);
		}

		// Token: 0x04000300 RID: 768
		private static readonly Dictionary<int, string> _entityTable = new Dictionary<int, string>();

		// Token: 0x04000301 RID: 769
		private static readonly Dictionary<string, string> _USStateTable = new Dictionary<string, string>();
	}
}
