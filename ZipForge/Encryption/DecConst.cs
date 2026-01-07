using System;

namespace ComponentAce.Encryption
{
	// Token: 0x02000009 RID: 9
	public class DecConst
	{
		// Token: 0x0400007C RID: 124
		public const string sProtectionCircular = "Circular Protection detected, Protection Object is invalid.";

		// Token: 0x0400007D RID: 125
		public const string sStringFormatExists = "String Format \"%d\" not exists.";

		// Token: 0x0400007E RID: 126
		public const string sInvalidStringFormat = "Input is not an valid %s Format.";

		// Token: 0x0400007F RID: 127
		public const string sInvalidFormatString = "Input can not be convert to %s Format.";

		// Token: 0x04000080 RID: 128
		public const string sFMT_COPY = "copy Input to Output";

		// Token: 0x04000081 RID: 129
		public const string sFMT_HEX = "Hexadecimal";

		// Token: 0x04000082 RID: 130
		public const string sFMT_HEXL = "Hexadecimal lowercase";

		// Token: 0x04000083 RID: 131
		public const string sFMT_MIME64 = "MIME Base 64";

		// Token: 0x04000084 RID: 132
		public const string sFMT_UU = "UU Coding";

		// Token: 0x04000085 RID: 133
		public const string sFMT_XX = "XX Coding";

		// Token: 0x04000086 RID: 134
		public const string sInvalidKey = "Encryptionkey is invalid";

		// Token: 0x04000087 RID: 135
		public const string sInvalidCRC = "Encrypted Data is corrupt, invalid Checksum";

		// Token: 0x04000088 RID: 136
		public const string sInvalidKeySize = "Length from Encryptionkey is invalid.\r\nKeysize for %s must be to %d-%d bytes";

		// Token: 0x04000089 RID: 137
		public const string sNotInitialized = "%s is not initialized call Init() or InitKey() before.";

		// Token: 0x0400008A RID: 138
		public const string sInvalidMACMode = "Invalid Ciphermode selected to produce a MAC.\r\nPlease use Modes CBC, CTS, CFB, CBCMAC, CFBMAC or CTSMAC for CalcMAC.";

		// Token: 0x0400008B RID: 139
		public const string sCantCalc = "Invalid Ciphermode selected.";

		// Token: 0x0400008C RID: 140
		public const string sInvalidRandomStream = "Invalid Random Data detected.";

		// Token: 0x0400008D RID: 141
		public const string sRandomDataProtected = "Random Data are protected.";

		// Token: 0x0400008E RID: 142
		public const string sBBSnotSeekable = "BBS Generator is not seekable.";

		// Token: 0x0400008F RID: 143
		public const string sBigNumDestroy = "Used Bignums in a BBS Generator can be not destroy.";

		// Token: 0x04000090 RID: 144
		public const string sIndexOutOfRange = "BBS Error: Index out of Range.";

		// Token: 0x04000091 RID: 145
		public const string sBigNumAborted = "BigNum aborted by User.";

		// Token: 0x04000092 RID: 146
		public const string sErrGeneric = "Bignum Generic Error.";

		// Token: 0x04000093 RID: 147
		public const string sErrAsInteger = "BigNum overflow in AsInteger.";

		// Token: 0x04000094 RID: 148
		public const string sErrAsComp = "BigNum overflow in AsComp.";

		// Token: 0x04000095 RID: 149
		public const string sErrAsFloat = "BigNum overflow in AsFloat.";

		// Token: 0x04000096 RID: 150
		public const string sNumberFormat = "BigNum invalid Numberformat for Base %d.\r\nValue: %s";

		// Token: 0x04000097 RID: 151
		public const string sDivByZero = "BigNum division by Zero.";

		// Token: 0x04000098 RID: 152
		public const string sStackIndex = "BigNum Stackindex out of range.";

		// Token: 0x04000099 RID: 153
		public const string sLoadFail = "BigNum invalid data format.";

		// Token: 0x0400009A RID: 154
		public const string sParams = "BigNum parameter error.\r\n%s.";

		// Token: 0x0400009B RID: 155
		public const string sJacobi = "BigNum Jacobi(A, B), B must be >= 3, Odd and B < A";

		// Token: 0x0400009C RID: 156
		public const string sSPPrime = "BigNum IsSPPrime(A, Base), |Base| must be > 1, |A| > |Base| and |A| >= 3";

		// Token: 0x0400009D RID: 157
		public const string sSetPrime = "BigNum SetPrime(Base, Residue, Modulus), Invalid Parameter.\r\n%s.";

		// Token: 0x0400009E RID: 158
		public const string sSetPrimeSize = "Value must be greater 32767";

		// Token: 0x0400009F RID: 159
		public const string sSetPrimeParam = "GCD(Residue, Modulus) must be 1 and Residue < Modulus";

		// Token: 0x040000A0 RID: 160
		public const string sSqrt = "BigNum Sqrt(A) A must be position";

		// Token: 0x040000A1 RID: 161
		public const string sExpMod = "BigNum ExpMod(E, M) M must be positive";

		// Token: 0x040000A2 RID: 162
		public const string sCalcName = "Calculation No %d";

		// Token: 0x040000A3 RID: 163
		public const string sInvalidState = "Invalid Protector State detected.";

		// Token: 0x040000A4 RID: 164
		public const string sIDOutOfRange = "Protector Error: ID is out of Range.";

		// Token: 0x040000A5 RID: 165
		public const string sInvalidZIPData = "Invalid compressed Data detected.";

		// Token: 0x040000A6 RID: 166
		public const string sInvalidChallenge = "Challenge is not an RFC2289 Format.";

		// Token: 0x040000A7 RID: 167
		public const string sInvalidPassword = "Invalid Passphraselength, must be more than 9 Chars.";

		// Token: 0x040000A8 RID: 168
		public const string sInvalidSeed = "Invalid Seed Value in OTPCalc.";

		// Token: 0x040000A9 RID: 169
		public const string sInvalidCalc = "Invalid Parameters in OTPCalc.";

		// Token: 0x040000AA RID: 170
		public const string sInvalidDictionary = "Used Dictionary in %s is invalid.";

		// Token: 0x040000AB RID: 171
		public const string sOTPIdent = "otp-";

		// Token: 0x040000AC RID: 172
		public const string sOTPExt = "ext";

		// Token: 0x040000AD RID: 173
		public const string sOTPWord = "word:";

		// Token: 0x040000AE RID: 174
		public const string sOTPHex = "hex:";

		// Token: 0x040000AF RID: 175
		public const string sSKeyIdent = "s/key";

		// Token: 0x040000B0 RID: 176
		public const int maxBufSize = 4096;
	}
}
