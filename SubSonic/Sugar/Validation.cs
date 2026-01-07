using System;
using System.Text.RegularExpressions;

namespace SubSonic.Sugar
{
	/// <summary>
	/// Summary for the Validation class
	/// </summary>
	// Token: 0x02000067 RID: 103
	public static class Validation
	{
		/// <summary>
		/// Determines whether the specified eval string contains only alpha characters.
		/// </summary>
		/// <param name="evalString">The eval string.</param>
		/// <returns>
		/// 	<c>true</c> if the specified eval string is alpha; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000555 RID: 1365 RVA: 0x0001A86D File Offset: 0x00018A6D
		public static bool IsAlpha(string evalString)
		{
			return !Regex.IsMatch(evalString, "[^a-zA-Z]");
		}

		/// <summary>
		/// Determines whether the specified eval string contains only alphanumeric characters
		/// </summary>
		/// <param name="evalString">The eval string.</param>
		/// <returns>
		/// 	<c>true</c> if the string is alphanumeric; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000556 RID: 1366 RVA: 0x0001A87D File Offset: 0x00018A7D
		public static bool IsAlphaNumeric(string evalString)
		{
			return !Regex.IsMatch(evalString, "[^a-zA-Z0-9]");
		}

		/// <summary>
		/// Determines whether the specified eval string contains only alphanumeric characters
		/// </summary>
		/// <param name="evalString">The eval string.</param>
		/// <param name="allowSpaces">if set to <c>true</c> [allow spaces].</param>
		/// <returns>
		/// 	<c>true</c> if the string is alphanumeric; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000557 RID: 1367 RVA: 0x0001A88D File Offset: 0x00018A8D
		public static bool IsAlphaNumeric(string evalString, bool allowSpaces)
		{
			if (allowSpaces)
			{
				return !Regex.IsMatch(evalString, "[^a-zA-Z0-9\\s]");
			}
			return Validation.IsAlphaNumeric(evalString);
		}

		/// <summary>
		/// Determines whether the specified eval string contains only numeric characters
		/// </summary>
		/// <param name="evalString">The eval string.</param>
		/// <returns>
		/// 	<c>true</c> if the string is numeric; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000558 RID: 1368 RVA: 0x0001A8A7 File Offset: 0x00018AA7
		public static bool IsNumeric(string evalString)
		{
			return !Regex.IsMatch(evalString, "[^0-9]");
		}

		/// <summary>
		/// Determines whether the specified email address string is valid based on regular expression evaluation.
		/// </summary>
		/// <param name="emailAddressString">The email address string.</param>
		/// <returns>
		/// 	<c>true</c> if the specified email address is valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000559 RID: 1369 RVA: 0x0001A8B7 File Offset: 0x00018AB7
		public static bool IsEmail(string emailAddressString)
		{
			return Regex.IsMatch(emailAddressString, "^([0-9a-zA-Z]+[-._+&])*[0-9a-zA-Z]+@([-0-9a-zA-Z]+[.])+[a-zA-Z]{2,6}$");
		}

		/// <summary>
		/// Determines whether the specified string is lower case.
		/// </summary>
		/// <param name="inputString">The input string.</param>
		/// <returns>
		/// 	<c>true</c> if the specified string is lower case; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600055A RID: 1370 RVA: 0x0001A8C4 File Offset: 0x00018AC4
		public static bool IsLowerCase(string inputString)
		{
			return Regex.IsMatch(inputString, "^[a-z]+$");
		}

		/// <summary>
		/// Determines whether the specified string is upper case.
		/// </summary>
		/// <param name="inputString">The input string.</param>
		/// <returns>
		/// 	<c>true</c> if the specified string is upper case; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600055B RID: 1371 RVA: 0x0001A8D1 File Offset: 0x00018AD1
		public static bool IsUpperCase(string inputString)
		{
			return Regex.IsMatch(inputString, "^[A-Z]+$");
		}

		/// <summary>
		/// Determines whether the specified string is a valid GUID.
		/// </summary>
		/// <param name="guid">The GUID.</param>
		/// <returns>
		/// 	<c>true</c> if the specified string is a valid GUID; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600055C RID: 1372 RVA: 0x0001A8DE File Offset: 0x00018ADE
		public static bool IsGuid(string guid)
		{
			return Regex.IsMatch(guid, "[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}");
		}

		/// <summary>
		/// Determines whether the specified string is a valid US Zip Code, using either 5 or 5+4 format.
		/// </summary>
		/// <param name="zipCode">The zip code.</param>
		/// <returns>
		/// 	<c>true</c> if it is a valid zip code; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600055D RID: 1373 RVA: 0x0001A8EB File Offset: 0x00018AEB
		public static bool IsZIPCodeAny(string zipCode)
		{
			return Regex.IsMatch(zipCode, "^\\d{5}((-|\\s)?\\d{4})?$");
		}

		/// <summary>
		/// Determines whether the specified string is a valid US Zip Code, using the 5 digit format.
		/// </summary>
		/// <param name="zipCode">The zip code.</param>
		/// <returns>
		/// 	<c>true</c> if it is a valid zip code; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600055E RID: 1374 RVA: 0x0001A8F8 File Offset: 0x00018AF8
		public static bool IsZIPCodeFive(string zipCode)
		{
			return Regex.IsMatch(zipCode, "^\\d{5}$");
		}

		/// <summary>
		/// Determines whether the specified string is a valid US Zip Code, using the 5+4 format.
		/// </summary>
		/// <param name="zipCode">The zip code.</param>
		/// <returns>
		/// 	<c>true</c> if it is a valid zip code; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600055F RID: 1375 RVA: 0x0001A905 File Offset: 0x00018B05
		public static bool IsZIPCodeFivePlusFour(string zipCode)
		{
			return Regex.IsMatch(zipCode, "^\\d{5}((-|\\s)?\\d{4})$");
		}

		/// <summary>
		/// Determines whether the specified string is a valid Social Security number. Dashes are optional.
		/// </summary>
		/// <param name="socialSecurityNumber">The Social Security Number</param>
		/// <returns>
		/// 	<c>true</c> if it is a valid Social Security number; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000560 RID: 1376 RVA: 0x0001A912 File Offset: 0x00018B12
		public static bool IsSocialSecurityNumber(string socialSecurityNumber)
		{
			return Regex.IsMatch(socialSecurityNumber, "^\\d{3}[-]?\\d{2}[-]?\\d{4}$");
		}

		/// <summary>
		/// Determines whether the specified string is a valid IP address.
		/// </summary>
		/// <param name="ipAddress">The ip address.</param>
		/// <returns>
		/// 	<c>true</c> if valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000561 RID: 1377 RVA: 0x0001A91F File Offset: 0x00018B1F
		public static bool IsIPAddress(string ipAddress)
		{
			return Regex.IsMatch(ipAddress, "^(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$");
		}

		/// <summary>
		/// Determines whether the specified string is a valid US state either by full name or two letter abbreviation.
		/// </summary>
		/// <param name="stateName">The state name.</param>
		/// <returns>
		/// 	<c>true</c> if valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000562 RID: 1378 RVA: 0x0001A92C File Offset: 0x00018B2C
		public static bool IsUSState(string stateName)
		{
			stateName = stateName.ToUpper();
			if (stateName.Length > 2)
			{
				return !string.IsNullOrEmpty(Strings.USStateNameToAbbrev(stateName));
			}
			return !string.IsNullOrEmpty(Strings.USStateAbbrevToName(stateName));
		}

		/// <summary>
		/// Determines whether the specified string is a valid US phone number using the referenced regex string.
		/// </summary>
		/// <param name="telephoneNumber">The telephone number.</param>
		/// <returns>
		/// 	<c>true</c> if valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000563 RID: 1379 RVA: 0x0001A95C File Offset: 0x00018B5C
		public static bool IsUSTelephoneNumber(string telephoneNumber)
		{
			return Regex.IsMatch(telephoneNumber, "^[01]?[- .]?(\\([2-9]\\d{2}\\)|[2-9]\\d{2})[- .]?\\d{3}[- .]?\\d{4}$");
		}

		/// <summary>
		/// Determines whether the specified string is a valid currency string using the referenced regex string.
		/// </summary>
		/// <param name="currency">The currency string.</param>
		/// <returns>
		/// 	<c>true</c> if valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000564 RID: 1380 RVA: 0x0001A969 File Offset: 0x00018B69
		public static bool IsUSCurrency(string currency)
		{
			return Regex.IsMatch(currency, "^\\$(([1-9]\\d*|([1-9]\\d{0,2}(\\,\\d{3})*))(\\.\\d{1,2})?|(\\.\\d{1,2}))$|^\\$[0](.00)?$");
		}

		/// <summary>
		/// Determines whether the specified string is a valid URL string using the referenced regex string.
		/// </summary>
		/// <param name="url">The URL string.</param>
		/// <returns>
		/// 	<c>true</c> if valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000565 RID: 1381 RVA: 0x0001A976 File Offset: 0x00018B76
		public static bool IsURL(string url)
		{
			return Regex.IsMatch(url, "^^(ht|f)tp(s?)\\:\\/\\/[0-9a-zA-Z]([-.\\w]*[0-9a-zA-Z])*(:(0-9)*)*(\\/?)([a-zA-Z0-9\\-\\.\\?\\,\\'\\/\\\\\\+&%\\$#_=]*)?$");
		}

		/// <summary>
		/// Determines whether the specified string is consider a strong password based on the supplied string.
		/// </summary>
		/// <param name="password">The password.</param>
		/// <returns>
		/// 	<c>true</c> if strong; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000566 RID: 1382 RVA: 0x0001A983 File Offset: 0x00018B83
		public static bool IsStrongPassword(string password)
		{
			return Regex.IsMatch(password, "(?=^.{8,255}$)((?=.*\\d)(?=.*[A-Z])(?=.*[a-z])|(?=.*\\d)(?=.*[^A-Za-z0-9])(?=.*[a-z])|(?=.*[^A-Za-z0-9])(?=.*[A-Z])(?=.*[a-z])|(?=.*\\d)(?=.*[A-Z])(?=.*[^A-Za-z0-9]))^.*");
		}

		/// <summary>
		/// Determines whether the specified string is a valid credit, based on matching any one of the eight credit card strings
		/// </summary>
		/// <param name="creditCard">The credit card.</param>
		/// <returns>
		/// 	<c>true</c> if valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000567 RID: 1383 RVA: 0x0001A990 File Offset: 0x00018B90
		public static bool IsCreditCardAny(string creditCard)
		{
			if (Validation.CreditPassesFormatCheck(creditCard))
			{
				creditCard = Validation.CleanCreditCardNumber(creditCard);
				return Regex.IsMatch(creditCard, "^(?:(?:[3][4|7])(?:\\d{13}))$") || Regex.IsMatch(creditCard, "^(?:(?:[3](?:[0][0-5]|[6|8]))(?:\\d{11,12}))$") || Regex.IsMatch(creditCard, "^(?:(?:[3](?:[0][0-5]|[6|8]))(?:\\d{11,12}))$") || Regex.IsMatch(creditCard, "^(?:(?:6011)(?:\\d{12}))$") || Regex.IsMatch(creditCard, "^(?:(?:[2](?:014|149))(?:\\d{11}))$") || Regex.IsMatch(creditCard, "^(?:(?:(?:2131|1800)(?:\\d{11}))$|^(?:(?:3)(?:\\d{15})))$") || Regex.IsMatch(creditCard, "^(?:(?:[5][1-5])(?:\\d{14}))$") || Regex.IsMatch(creditCard, "^(?:(?:[4])(?:\\d{12}|\\d{15}))$");
			}
			return false;
		}

		/// <summary>
		/// Determines whether the specified string is an American Express, Discover, MasterCard, or Visa
		/// </summary>
		/// <param name="creditCard">The credit card.</param>
		/// <returns>
		/// 	<c>true</c> if valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000568 RID: 1384 RVA: 0x0001AA18 File Offset: 0x00018C18
		public static bool IsCreditCardBigFour(string creditCard)
		{
			if (Validation.CreditPassesFormatCheck(creditCard))
			{
				creditCard = Validation.CleanCreditCardNumber(creditCard);
				return Regex.IsMatch(creditCard, "^(?:(?:[3][4|7])(?:\\d{13}))$") || Regex.IsMatch(creditCard, "^(?:(?:6011)(?:\\d{12}))$") || Regex.IsMatch(creditCard, "^(?:(?:[5][1-5])(?:\\d{14}))$") || Regex.IsMatch(creditCard, "^(?:(?:[4])(?:\\d{12}|\\d{15}))$");
			}
			return false;
		}

		/// <summary>
		/// Determines whether the specified string is an American Express card
		/// </summary>
		/// <param name="creditCard">The credit card.</param>
		/// <returns>
		/// 	<c>true</c> if valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000569 RID: 1385 RVA: 0x0001AA6B File Offset: 0x00018C6B
		public static bool IsCreditCardAmericanExpress(string creditCard)
		{
			if (Validation.CreditPassesFormatCheck(creditCard))
			{
				creditCard = Validation.CleanCreditCardNumber(creditCard);
				return Regex.IsMatch(creditCard, "^(?:(?:[3][4|7])(?:\\d{13}))$");
			}
			return false;
		}

		/// <summary>
		/// Determines whether the specified string is an Carte Blanche card
		/// </summary>
		/// <param name="creditCard">The credit card.</param>
		/// <returns>
		/// 	<c>true</c> if valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600056A RID: 1386 RVA: 0x0001AA8A File Offset: 0x00018C8A
		public static bool IsCreditCardCarteBlanche(string creditCard)
		{
			if (Validation.CreditPassesFormatCheck(creditCard))
			{
				creditCard = Validation.CleanCreditCardNumber(creditCard);
				return Regex.IsMatch(creditCard, "^(?:(?:[3](?:[0][0-5]|[6|8]))(?:\\d{11,12}))$");
			}
			return false;
		}

		/// <summary>
		/// Determines whether the specified string is an Diner's Club card
		/// </summary>
		/// <param name="creditCard">The credit card.</param>
		/// <returns>
		/// 	<c>true</c> if valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600056B RID: 1387 RVA: 0x0001AAA9 File Offset: 0x00018CA9
		public static bool IsCreditCardDinersClub(string creditCard)
		{
			if (Validation.CreditPassesFormatCheck(creditCard))
			{
				creditCard = Validation.CleanCreditCardNumber(creditCard);
				return Regex.IsMatch(creditCard, "^(?:(?:[3](?:[0][0-5]|[6|8]))(?:\\d{11,12}))$");
			}
			return false;
		}

		/// <summary>
		/// Determines whether the specified string is a Discover card
		/// </summary>
		/// <param name="creditCard">The credit card.</param>
		/// <returns>
		/// 	<c>true</c> if valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600056C RID: 1388 RVA: 0x0001AAC8 File Offset: 0x00018CC8
		public static bool IsCreditCardDiscover(string creditCard)
		{
			if (Validation.CreditPassesFormatCheck(creditCard))
			{
				creditCard = Validation.CleanCreditCardNumber(creditCard);
				return Regex.IsMatch(creditCard, "^(?:(?:6011)(?:\\d{12}))$");
			}
			return false;
		}

		/// <summary>
		/// Determines whether the specified string is an En Route card
		/// </summary>
		/// <param name="creditCard">The credit card.</param>
		/// <returns>
		/// 	<c>true</c> if valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600056D RID: 1389 RVA: 0x0001AAE7 File Offset: 0x00018CE7
		public static bool IsCreditCardEnRoute(string creditCard)
		{
			if (Validation.CreditPassesFormatCheck(creditCard))
			{
				creditCard = Validation.CleanCreditCardNumber(creditCard);
				return Regex.IsMatch(creditCard, "^(?:(?:[2](?:014|149))(?:\\d{11}))$");
			}
			return false;
		}

		/// <summary>
		/// Determines whether the specified string is an JCB card
		/// </summary>
		/// <param name="creditCard">The credit card.</param>
		/// <returns>
		/// 	<c>true</c> if valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600056E RID: 1390 RVA: 0x0001AB06 File Offset: 0x00018D06
		public static bool IsCreditCardJCB(string creditCard)
		{
			if (Validation.CreditPassesFormatCheck(creditCard))
			{
				creditCard = Validation.CleanCreditCardNumber(creditCard);
				return Regex.IsMatch(creditCard, "^(?:(?:(?:2131|1800)(?:\\d{11}))$|^(?:(?:3)(?:\\d{15})))$");
			}
			return false;
		}

		/// <summary>
		/// Determines whether the specified string is a Master Card credit card
		/// </summary>
		/// <param name="creditCard">The credit card.</param>
		/// <returns>
		/// 	<c>true</c> if valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x0600056F RID: 1391 RVA: 0x0001AB25 File Offset: 0x00018D25
		public static bool IsCreditCardMasterCard(string creditCard)
		{
			if (Validation.CreditPassesFormatCheck(creditCard))
			{
				creditCard = Validation.CleanCreditCardNumber(creditCard);
				return Regex.IsMatch(creditCard, "^(?:(?:[5][1-5])(?:\\d{14}))$");
			}
			return false;
		}

		/// <summary>
		/// Determines whether the specified string is Visa card.
		/// </summary>
		/// <param name="creditCard">The credit card.</param>
		/// <returns>
		/// 	<c>true</c> if valid; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000570 RID: 1392 RVA: 0x0001AB44 File Offset: 0x00018D44
		public static bool IsCreditCardVisa(string creditCard)
		{
			if (Validation.CreditPassesFormatCheck(creditCard))
			{
				creditCard = Validation.CleanCreditCardNumber(creditCard);
				return Regex.IsMatch(creditCard, "^(?:(?:[4])(?:\\d{12}|\\d{15}))$");
			}
			return false;
		}

		/// <summary>
		/// Cleans the credit card number, returning just the numeric values.
		/// </summary>
		/// <param name="creditCard">The credit card.</param>
		/// <returns></returns>
		// Token: 0x06000571 RID: 1393 RVA: 0x0001AB64 File Offset: 0x00018D64
		public static string CleanCreditCardNumber(string creditCard)
		{
			Regex regex = new Regex("(\\-|\\s|\\D)*", RegexOptions.IgnoreCase | RegexOptions.Singleline);
			return regex.Replace(creditCard, string.Empty);
		}

		/// <summary>
		/// Determines whether the credit card number, once cleaned, passes the Luhn algorith.
		/// See: http://en.wikipedia.org/wiki/Luhn_algorithm
		/// </summary>
		/// <param name="creditCardNumber">The credit card number.</param>
		/// <returns></returns>
		// Token: 0x06000572 RID: 1394 RVA: 0x0001AB8C File Offset: 0x00018D8C
		private static bool CreditPassesFormatCheck(string creditCardNumber)
		{
			creditCardNumber = Validation.CleanCreditCardNumber(creditCardNumber);
			if (Numbers.IsInteger(creditCardNumber))
			{
				int[] array = new int[creditCardNumber.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = (int)Convert.ToInt16(creditCardNumber[i].ToString());
				}
				return Validation.IsValidLuhn(array);
			}
			return false;
		}

		/// <summary>
		/// Determines whether the specified int array passes the Luhn algorith
		/// </summary>
		/// <param name="digits">The int array to evaluate</param>
		/// <returns>
		/// 	<c>true</c> if it validates; otherwise, <c>false</c>.
		/// </returns>
		// Token: 0x06000573 RID: 1395 RVA: 0x0001ABE4 File Offset: 0x00018DE4
		public static bool IsValidLuhn(int[] digits)
		{
			int num = 0;
			bool flag = false;
			for (int i = digits.Length - 1; i >= 0; i--)
			{
				if (flag)
				{
					digits[i] *= 2;
					if (digits[i] > 9)
					{
						digits[i] -= 9;
					}
				}
				num += digits[i];
				flag = !flag;
			}
			return num % 10 == 0;
		}
	}
}
