using System;

namespace SubSonic
{
	/// <summary>
	/// Summary for the RegexPattern class
	/// </summary>
	// Token: 0x0200003A RID: 58
	public class RegexPattern
	{
		// Token: 0x040001B0 RID: 432
		public const string ALPHA = "[^a-zA-Z]";

		// Token: 0x040001B1 RID: 433
		public const string ALPHA_NUMERIC = "[^a-zA-Z0-9]";

		// Token: 0x040001B2 RID: 434
		public const string ALPHA_NUMERIC_SPACE = "[^a-zA-Z0-9\\s]";

		// Token: 0x040001B3 RID: 435
		public const string CREDIT_CARD_AMERICAN_EXPRESS = "^(?:(?:[3][4|7])(?:\\d{13}))$";

		// Token: 0x040001B4 RID: 436
		public const string CREDIT_CARD_CARTE_BLANCHE = "^(?:(?:[3](?:[0][0-5]|[6|8]))(?:\\d{11,12}))$";

		// Token: 0x040001B5 RID: 437
		public const string CREDIT_CARD_DINERS_CLUB = "^(?:(?:[3](?:[0][0-5]|[6|8]))(?:\\d{11,12}))$";

		// Token: 0x040001B6 RID: 438
		public const string CREDIT_CARD_DISCOVER = "^(?:(?:6011)(?:\\d{12}))$";

		// Token: 0x040001B7 RID: 439
		public const string CREDIT_CARD_EN_ROUTE = "^(?:(?:[2](?:014|149))(?:\\d{11}))$";

		// Token: 0x040001B8 RID: 440
		public const string CREDIT_CARD_JCB = "^(?:(?:(?:2131|1800)(?:\\d{11}))$|^(?:(?:3)(?:\\d{15})))$";

		// Token: 0x040001B9 RID: 441
		public const string CREDIT_CARD_MASTER_CARD = "^(?:(?:[5][1-5])(?:\\d{14}))$";

		// Token: 0x040001BA RID: 442
		public const string CREDIT_CARD_STRIP_NON_NUMERIC = "(\\-|\\s|\\D)*";

		// Token: 0x040001BB RID: 443
		public const string CREDIT_CARD_VISA = "^(?:(?:[4])(?:\\d{12}|\\d{15}))$";

		// Token: 0x040001BC RID: 444
		public const string EMAIL = "^([0-9a-zA-Z]+[-._+&])*[0-9a-zA-Z]+@([-0-9a-zA-Z]+[.])+[a-zA-Z]{2,6}$";

		// Token: 0x040001BD RID: 445
		public const string EMBEDDED_CLASS_NAME_MATCH = "(?<=^_).*?(?=_)";

		// Token: 0x040001BE RID: 446
		public const string EMBEDDED_CLASS_NAME_REPLACE = "^_.*?_";

		// Token: 0x040001BF RID: 447
		public const string EMBEDDED_CLASS_NAME_UNDERSCORE_MATCH = "(?<=^UNDERSCORE).*?(?=UNDERSCORE)";

		// Token: 0x040001C0 RID: 448
		public const string EMBEDDED_CLASS_NAME_UNDERSCORE_REPLACE = "^UNDERSCORE.*?UNDERSCORE";

		// Token: 0x040001C1 RID: 449
		public const string GUID = "[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}";

		// Token: 0x040001C2 RID: 450
		public const string IP_ADDRESS = "^(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$";

		// Token: 0x040001C3 RID: 451
		public const string LOWER_CASE = "^[a-z]+$";

		// Token: 0x040001C4 RID: 452
		public const string NUMERIC = "[^0-9]";

		// Token: 0x040001C5 RID: 453
		public const string SOCIAL_SECURITY = "^\\d{3}[-]?\\d{2}[-]?\\d{4}$";

		// Token: 0x040001C6 RID: 454
		public const string SQL_EQUAL = "\\=";

		// Token: 0x040001C7 RID: 455
		public const string SQL_GREATER = "\\>";

		// Token: 0x040001C8 RID: 456
		public const string SQL_GREATER_OR_EQUAL = "\\>.*\\=";

		// Token: 0x040001C9 RID: 457
		public const string SQL_IS = "\\x20is\\x20";

		// Token: 0x040001CA RID: 458
		public const string SQL_IS_NOT = "\\x20is\\x20not\\x20";

		// Token: 0x040001CB RID: 459
		public const string SQL_LESS = "\\<";

		// Token: 0x040001CC RID: 460
		public const string SQL_LESS_OR_EQUAL = "\\<.*\\=";

		// Token: 0x040001CD RID: 461
		public const string SQL_LIKE = "\\x20like\\x20";

		// Token: 0x040001CE RID: 462
		public const string SQL_NOT_EQUAL = "\\<.*\\>";

		// Token: 0x040001CF RID: 463
		public const string SQL_NOT_LIKE = "\\x20not\\x20like\\x20";

		// Token: 0x040001D0 RID: 464
		public const string STRONG_PASSWORD = "(?=^.{8,255}$)((?=.*\\d)(?=.*[A-Z])(?=.*[a-z])|(?=.*\\d)(?=.*[^A-Za-z0-9])(?=.*[a-z])|(?=.*[^A-Za-z0-9])(?=.*[A-Z])(?=.*[a-z])|(?=.*\\d)(?=.*[A-Z])(?=.*[^A-Za-z0-9]))^.*";

		// Token: 0x040001D1 RID: 465
		public const string UPPER_CASE = "^[A-Z]+$";

		// Token: 0x040001D2 RID: 466
		public const string URL = "^^(ht|f)tp(s?)\\:\\/\\/[0-9a-zA-Z]([-.\\w]*[0-9a-zA-Z])*(:(0-9)*)*(\\/?)([a-zA-Z0-9\\-\\.\\?\\,\\'\\/\\\\\\+&%\\$#_=]*)?$";

		// Token: 0x040001D3 RID: 467
		public const string US_CURRENCY = "^\\$(([1-9]\\d*|([1-9]\\d{0,2}(\\,\\d{3})*))(\\.\\d{1,2})?|(\\.\\d{1,2}))$|^\\$[0](.00)?$";

		// Token: 0x040001D4 RID: 468
		public const string US_TELEPHONE = "^[01]?[- .]?(\\([2-9]\\d{2}\\)|[2-9]\\d{2})[- .]?\\d{3}[- .]?\\d{4}$";

		// Token: 0x040001D5 RID: 469
		public const string US_ZIPCODE = "^\\d{5}$";

		// Token: 0x040001D6 RID: 470
		public const string US_ZIPCODE_PLUS_FOUR = "^\\d{5}((-|\\s)?\\d{4})$";

		// Token: 0x040001D7 RID: 471
		public const string US_ZIPCODE_PLUS_FOUR_OPTIONAL = "^\\d{5}((-|\\s)?\\d{4})?$";
	}
}
