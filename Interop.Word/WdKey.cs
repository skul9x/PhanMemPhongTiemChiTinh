using System;

namespace Word
{
	// Token: 0x0200009D RID: 157
	public enum WdKey
	{
		// Token: 0x04000764 RID: 1892
		wdNoKey = 255,
		// Token: 0x04000765 RID: 1893
		wdKeyShift,
		// Token: 0x04000766 RID: 1894
		wdKeyControl = 512,
		// Token: 0x04000767 RID: 1895
		wdKeyCommand = 512,
		// Token: 0x04000768 RID: 1896
		wdKeyAlt = 1024,
		// Token: 0x04000769 RID: 1897
		wdKeyOption = 1024,
		// Token: 0x0400076A RID: 1898
		wdKeyA = 65,
		// Token: 0x0400076B RID: 1899
		wdKeyB,
		// Token: 0x0400076C RID: 1900
		wdKeyC,
		// Token: 0x0400076D RID: 1901
		wdKeyD,
		// Token: 0x0400076E RID: 1902
		wdKeyE,
		// Token: 0x0400076F RID: 1903
		wdKeyF,
		// Token: 0x04000770 RID: 1904
		wdKeyG,
		// Token: 0x04000771 RID: 1905
		wdKeyH,
		// Token: 0x04000772 RID: 1906
		wdKeyI,
		// Token: 0x04000773 RID: 1907
		wdKeyJ,
		// Token: 0x04000774 RID: 1908
		wdKeyK,
		// Token: 0x04000775 RID: 1909
		wdKeyL,
		// Token: 0x04000776 RID: 1910
		wdKeyM,
		// Token: 0x04000777 RID: 1911
		wdKeyN,
		// Token: 0x04000778 RID: 1912
		wdKeyO,
		// Token: 0x04000779 RID: 1913
		wdKeyP,
		// Token: 0x0400077A RID: 1914
		wdKeyQ,
		// Token: 0x0400077B RID: 1915
		wdKeyR,
		// Token: 0x0400077C RID: 1916
		wdKeyS,
		// Token: 0x0400077D RID: 1917
		wdKeyT,
		// Token: 0x0400077E RID: 1918
		wdKeyU,
		// Token: 0x0400077F RID: 1919
		wdKeyV,
		// Token: 0x04000780 RID: 1920
		wdKeyW,
		// Token: 0x04000781 RID: 1921
		wdKeyX,
		// Token: 0x04000782 RID: 1922
		wdKeyY,
		// Token: 0x04000783 RID: 1923
		wdKeyZ,
		// Token: 0x04000784 RID: 1924
		wdKey0 = 48,
		// Token: 0x04000785 RID: 1925
		wdKey1,
		// Token: 0x04000786 RID: 1926
		wdKey2,
		// Token: 0x04000787 RID: 1927
		wdKey3,
		// Token: 0x04000788 RID: 1928
		wdKey4,
		// Token: 0x04000789 RID: 1929
		wdKey5,
		// Token: 0x0400078A RID: 1930
		wdKey6,
		// Token: 0x0400078B RID: 1931
		wdKey7,
		// Token: 0x0400078C RID: 1932
		wdKey8,
		// Token: 0x0400078D RID: 1933
		wdKey9,
		// Token: 0x0400078E RID: 1934
		wdKeyBackspace = 8,
		// Token: 0x0400078F RID: 1935
		wdKeyTab,
		// Token: 0x04000790 RID: 1936
		wdKeyNumeric5Special = 12,
		// Token: 0x04000791 RID: 1937
		wdKeyReturn,
		// Token: 0x04000792 RID: 1938
		wdKeyPause = 19,
		// Token: 0x04000793 RID: 1939
		wdKeyEsc = 27,
		// Token: 0x04000794 RID: 1940
		wdKeySpacebar = 32,
		// Token: 0x04000795 RID: 1941
		wdKeyPageUp,
		// Token: 0x04000796 RID: 1942
		wdKeyPageDown,
		// Token: 0x04000797 RID: 1943
		wdKeyEnd,
		// Token: 0x04000798 RID: 1944
		wdKeyHome,
		// Token: 0x04000799 RID: 1945
		wdKeyInsert = 45,
		// Token: 0x0400079A RID: 1946
		wdKeyDelete,
		// Token: 0x0400079B RID: 1947
		wdKeyNumeric0 = 96,
		// Token: 0x0400079C RID: 1948
		wdKeyNumeric1,
		// Token: 0x0400079D RID: 1949
		wdKeyNumeric2,
		// Token: 0x0400079E RID: 1950
		wdKeyNumeric3,
		// Token: 0x0400079F RID: 1951
		wdKeyNumeric4,
		// Token: 0x040007A0 RID: 1952
		wdKeyNumeric5,
		// Token: 0x040007A1 RID: 1953
		wdKeyNumeric6,
		// Token: 0x040007A2 RID: 1954
		wdKeyNumeric7,
		// Token: 0x040007A3 RID: 1955
		wdKeyNumeric8,
		// Token: 0x040007A4 RID: 1956
		wdKeyNumeric9,
		// Token: 0x040007A5 RID: 1957
		wdKeyNumericMultiply,
		// Token: 0x040007A6 RID: 1958
		wdKeyNumericAdd,
		// Token: 0x040007A7 RID: 1959
		wdKeyNumericSubtract = 109,
		// Token: 0x040007A8 RID: 1960
		wdKeyNumericDecimal,
		// Token: 0x040007A9 RID: 1961
		wdKeyNumericDivide,
		// Token: 0x040007AA RID: 1962
		wdKeyF1,
		// Token: 0x040007AB RID: 1963
		wdKeyF2,
		// Token: 0x040007AC RID: 1964
		wdKeyF3,
		// Token: 0x040007AD RID: 1965
		wdKeyF4,
		// Token: 0x040007AE RID: 1966
		wdKeyF5,
		// Token: 0x040007AF RID: 1967
		wdKeyF6,
		// Token: 0x040007B0 RID: 1968
		wdKeyF7,
		// Token: 0x040007B1 RID: 1969
		wdKeyF8,
		// Token: 0x040007B2 RID: 1970
		wdKeyF9,
		// Token: 0x040007B3 RID: 1971
		wdKeyF10,
		// Token: 0x040007B4 RID: 1972
		wdKeyF11,
		// Token: 0x040007B5 RID: 1973
		wdKeyF12,
		// Token: 0x040007B6 RID: 1974
		wdKeyF13,
		// Token: 0x040007B7 RID: 1975
		wdKeyF14,
		// Token: 0x040007B8 RID: 1976
		wdKeyF15,
		// Token: 0x040007B9 RID: 1977
		wdKeyF16,
		// Token: 0x040007BA RID: 1978
		wdKeyScrollLock = 145,
		// Token: 0x040007BB RID: 1979
		wdKeySemiColon = 186,
		// Token: 0x040007BC RID: 1980
		wdKeyEquals,
		// Token: 0x040007BD RID: 1981
		wdKeyComma,
		// Token: 0x040007BE RID: 1982
		wdKeyHyphen,
		// Token: 0x040007BF RID: 1983
		wdKeyPeriod,
		// Token: 0x040007C0 RID: 1984
		wdKeySlash,
		// Token: 0x040007C1 RID: 1985
		wdKeyBackSingleQuote,
		// Token: 0x040007C2 RID: 1986
		wdKeyOpenSquareBrace = 219,
		// Token: 0x040007C3 RID: 1987
		wdKeyBackSlash,
		// Token: 0x040007C4 RID: 1988
		wdKeyCloseSquareBrace,
		// Token: 0x040007C5 RID: 1989
		wdKeySingleQuote
	}
}
