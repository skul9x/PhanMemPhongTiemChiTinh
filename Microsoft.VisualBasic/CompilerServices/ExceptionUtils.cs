using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;

namespace Microsoft.VisualBasic.CompilerServices
{
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000073 RID: 115
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class ExceptionUtils
	{
		// Token: 0x0600039B RID: 923 RVA: 0x00015E50 File Offset: 0x00014E50
		private ExceptionUtils()
		{
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00015E58 File Offset: 0x00014E58
		internal static Exception MakeException1(int hr, string Parm1)
		{
			string text;
			if (hr > 0 && hr <= 65535)
			{
				text = Utils.GetResourceString((vbErrors)hr);
			}
			else
			{
				text = "";
			}
			int num = text.IndexOf("%1", StringComparison.OrdinalIgnoreCase);
			if (num >= 0)
			{
				text = text.Substring(0, num) + Parm1 + text.Substring(checked(num + 2));
			}
			return ExceptionUtils.VbMakeExceptionEx(hr, text);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00015EB0 File Offset: 0x00014EB0
		internal static Exception VbMakeException(int hr)
		{
			string sMsg;
			if (hr > 0 && hr <= 65535)
			{
				sMsg = Utils.GetResourceString((vbErrors)hr);
			}
			else
			{
				sMsg = "";
			}
			return ExceptionUtils.VbMakeExceptionEx(hr, sMsg);
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00015EE4 File Offset: 0x00014EE4
		internal static Exception VbMakeException(Exception ex, int hr)
		{
			Information.Err().SetUnmappedError(hr);
			return ex;
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00015F00 File Offset: 0x00014F00
		internal static Exception VbMakeExceptionEx(int Number, string sMsg)
		{
			bool flag;
			Exception result = ExceptionUtils.BuildException(Number, sMsg, ref flag);
			if (flag)
			{
				Information.Err().SetUnmappedError(Number);
			}
			return result;
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00015F28 File Offset: 0x00014F28
		internal static Exception BuildException(int Number, string Description, ref bool VBDefinedError)
		{
			VBDefinedError = true;
			if (Number == 0)
			{
				return null;
			}
			if (Number == 3 || Number == 20 || Number == 94 || Number == 100)
			{
				return new InvalidOperationException(Description);
			}
			if (Number == 5 || Number == 448 || Number == 446 || Number == 449)
			{
				return new ArgumentException(Description);
			}
			if (Number == 438)
			{
				return new MissingMemberException(Description);
			}
			if (Number == 6)
			{
				return new OverflowException(Description);
			}
			if (Number == 7 || Number == 14)
			{
				return new OutOfMemoryException(Description);
			}
			if (Number == 9)
			{
				return new IndexOutOfRangeException(Description);
			}
			if (Number == 11)
			{
				return new DivideByZeroException(Description);
			}
			if (Number == 13)
			{
				return new InvalidCastException(Description);
			}
			if (Number == 28)
			{
				return new StackOverflowException(Description);
			}
			if (Number == 48)
			{
				return new TypeLoadException(Description);
			}
			if (Number == 53)
			{
				return new FileNotFoundException(Description);
			}
			if (Number == 62)
			{
				return new EndOfStreamException(Description);
			}
			if (Number == 57 || Number == 52 || Number == 54 || Number == 55 || Number == 58 || Number == 59 || Number == 61 || Number == 63 || Number == 67 || Number == 68 || Number == 70 || Number == 71 || Number == 74 || Number == 75)
			{
				return new IOException(Description);
			}
			if (Number == 76 || Number == 432)
			{
				return new FileNotFoundException(Description);
			}
			if (Number == 91)
			{
				return new NullReferenceException(Description);
			}
			if (Number == 422)
			{
				return new MissingFieldException(Description);
			}
			if (Number == 429 || Number == 462)
			{
				return new Exception(Description);
			}
			if (Number == -2147467261)
			{
				return new AccessViolationException();
			}
			VBDefinedError = false;
			return new Exception(Description);
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x000160A8 File Offset: 0x000150A8
		internal static ArgumentException GetArgumentExceptionWithArgName(string ArgumentName, string ResourceID, params string[] PlaceHolders)
		{
			return new ArgumentException(Utils.GetResourceString(ResourceID, PlaceHolders), ArgumentName);
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x000160C4 File Offset: 0x000150C4
		internal static ArgumentNullException GetArgumentNullException(string ArgumentName)
		{
			return new ArgumentNullException(ArgumentName, Utils.GetResourceString("General_ArgumentNullException"));
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x000160E4 File Offset: 0x000150E4
		internal static ArgumentNullException GetArgumentNullException(string ArgumentName, string ResourceID, params string[] PlaceHolders)
		{
			return new ArgumentNullException(ArgumentName, Utils.GetResourceString(ResourceID, PlaceHolders));
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00016100 File Offset: 0x00015100
		internal static DirectoryNotFoundException GetDirectoryNotFoundException(string ResourceID, params string[] PlaceHolders)
		{
			return new DirectoryNotFoundException(Utils.GetResourceString(ResourceID, PlaceHolders));
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0001611C File Offset: 0x0001511C
		internal static FileNotFoundException GetFileNotFoundException(string FileName, string ResourceID, params string[] PlaceHolders)
		{
			return new FileNotFoundException(Utils.GetResourceString(ResourceID, PlaceHolders), FileName);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00016138 File Offset: 0x00015138
		internal static InvalidOperationException GetInvalidOperationException(string ResourceID, params string[] PlaceHolders)
		{
			return new InvalidOperationException(Utils.GetResourceString(ResourceID, PlaceHolders));
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00016154 File Offset: 0x00015154
		internal static IOException GetIOException(string ResourceID, params string[] PlaceHolders)
		{
			return new IOException(Utils.GetResourceString(ResourceID, PlaceHolders));
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00016170 File Offset: 0x00015170
		internal static Win32Exception GetWin32Exception(string ResourceID, params string[] PlaceHolders)
		{
			return new Win32Exception(Marshal.GetLastWin32Error(), Utils.GetResourceString(ResourceID, PlaceHolders));
		}

		// Token: 0x040002E8 RID: 744
		internal const int E_NOTIMPL = -2147467263;

		// Token: 0x040002E9 RID: 745
		internal const int E_NOINTERFACE = -2147467262;

		// Token: 0x040002EA RID: 746
		internal const int E_POINTER = -2147467261;

		// Token: 0x040002EB RID: 747
		internal const int E_ABORT = -2147467260;

		// Token: 0x040002EC RID: 748
		internal const int DISP_E_UNKNOWNINTERFACE = -2147352575;

		// Token: 0x040002ED RID: 749
		internal const int DISP_E_MEMBERNOTFOUND = -2147352573;

		// Token: 0x040002EE RID: 750
		internal const int DISP_E_PARAMNOTFOUND = -2147352572;

		// Token: 0x040002EF RID: 751
		internal const int DISP_E_TYPEMISMATCH = -2147352571;

		// Token: 0x040002F0 RID: 752
		internal const int DISP_E_UNKNOWNNAME = -2147352570;

		// Token: 0x040002F1 RID: 753
		internal const int DISP_E_NONAMEDARGS = -2147352569;

		// Token: 0x040002F2 RID: 754
		internal const int DISP_E_BADVARTYPE = -2147352568;

		// Token: 0x040002F3 RID: 755
		internal const int DISP_E_OVERFLOW = -2147352566;

		// Token: 0x040002F4 RID: 756
		internal const int DISP_E_BADINDEX = -2147352565;

		// Token: 0x040002F5 RID: 757
		internal const int DISP_E_UNKNOWNLCID = -2147352564;

		// Token: 0x040002F6 RID: 758
		internal const int DISP_E_ARRAYISLOCKED = -2147352563;

		// Token: 0x040002F7 RID: 759
		internal const int DISP_E_BADPARAMCOUNT = -2147352562;

		// Token: 0x040002F8 RID: 760
		internal const int DISP_E_PARAMNOTOPTIONAL = -2147352561;

		// Token: 0x040002F9 RID: 761
		internal const int DISP_E_NOTACOLLECTION = -2147352559;

		// Token: 0x040002FA RID: 762
		internal const int DISP_E_DIVBYZERO = -2147352558;

		// Token: 0x040002FB RID: 763
		internal const int TYPE_E_BUFFERTOOSMALL = -2147319786;

		// Token: 0x040002FC RID: 764
		internal const int TYPE_E_INVDATAREAD = -2147319784;

		// Token: 0x040002FD RID: 765
		internal const int TYPE_E_UNSUPFORMAT = -2147319783;

		// Token: 0x040002FE RID: 766
		internal const int TYPE_E_REGISTRYACCESS = -2147319780;

		// Token: 0x040002FF RID: 767
		internal const int TYPE_E_LIBNOTREGISTERED = -2147319779;

		// Token: 0x04000300 RID: 768
		internal const int TYPE_E_UNDEFINEDTYPE = -2147319769;

		// Token: 0x04000301 RID: 769
		internal const int TYPE_E_QUALIFIEDNAMEDISALLOWED = -2147319768;

		// Token: 0x04000302 RID: 770
		internal const int TYPE_E_INVALIDSTATE = -2147319767;

		// Token: 0x04000303 RID: 771
		internal const int TYPE_E_WRONGTYPEKIND = -2147319766;

		// Token: 0x04000304 RID: 772
		internal const int TYPE_E_ELEMENTNOTFOUND = -2147319765;

		// Token: 0x04000305 RID: 773
		internal const int TYPE_E_AMBIGUOUSNAME = -2147319764;

		// Token: 0x04000306 RID: 774
		internal const int TYPE_E_NAMECONFLICT = -2147319763;

		// Token: 0x04000307 RID: 775
		internal const int TYPE_E_UNKNOWNLCID = -2147319762;

		// Token: 0x04000308 RID: 776
		internal const int TYPE_E_DLLFUNCTIONNOTFOUND = -2147319761;

		// Token: 0x04000309 RID: 777
		internal const int TYPE_E_BADMODULEKIND = -2147317571;

		// Token: 0x0400030A RID: 778
		internal const int TYPE_E_SIZETOOBIG = -2147317563;

		// Token: 0x0400030B RID: 779
		internal const int TYPE_E_TYPEMISMATCH = -2147316576;

		// Token: 0x0400030C RID: 780
		internal const int TYPE_E_OUTOFBOUNDS = -2147316575;

		// Token: 0x0400030D RID: 781
		internal const int TYPE_E_IOERROR = -2147316574;

		// Token: 0x0400030E RID: 782
		internal const int TYPE_E_CANTCREATETMPFILE = -2147316573;

		// Token: 0x0400030F RID: 783
		internal const int TYPE_E_CANTLOADLIBRARY = -2147312566;

		// Token: 0x04000310 RID: 784
		internal const int TYPE_E_INCONSISTENTPROPFUNCS = -2147312509;

		// Token: 0x04000311 RID: 785
		internal const int TYPE_E_CIRCULARTYPE = -2147312508;

		// Token: 0x04000312 RID: 786
		internal const int STG_E_INVALIDFUNCTION = -2147287039;

		// Token: 0x04000313 RID: 787
		internal const int STG_E_FILENOTFOUND = -2147287038;

		// Token: 0x04000314 RID: 788
		internal const int STG_E_PATHNOTFOUND = -2147287037;

		// Token: 0x04000315 RID: 789
		internal const int STG_E_TOOMANYOPENFILES = -2147287036;

		// Token: 0x04000316 RID: 790
		internal const int STG_E_ACCESSDENIED = -2147287035;

		// Token: 0x04000317 RID: 791
		internal const int STG_E_INVALIDHANDLE = -2147287034;

		// Token: 0x04000318 RID: 792
		internal const int STG_E_INSUFFICIENTMEMORY = -2147287032;

		// Token: 0x04000319 RID: 793
		internal const int STG_E_NOMOREFILES = -2147287022;

		// Token: 0x0400031A RID: 794
		internal const int STG_E_DISKISWRITEPROTECTED = -2147287021;

		// Token: 0x0400031B RID: 795
		internal const int STG_E_SEEKERROR = -2147287015;

		// Token: 0x0400031C RID: 796
		internal const int STG_E_WRITEFAULT = -2147287011;

		// Token: 0x0400031D RID: 797
		internal const int STG_E_READFAULT = -2147287010;

		// Token: 0x0400031E RID: 798
		internal const int STG_E_SHAREVIOLATION = -2147287008;

		// Token: 0x0400031F RID: 799
		internal const int STG_E_LOCKVIOLATION = -2147287007;

		// Token: 0x04000320 RID: 800
		internal const int STG_E_FILEALREADYEXISTS = -2147286960;

		// Token: 0x04000321 RID: 801
		internal const int STG_E_MEDIUMFULL = -2147286928;

		// Token: 0x04000322 RID: 802
		internal const int STG_E_INVALIDHEADER = -2147286789;

		// Token: 0x04000323 RID: 803
		internal const int STG_E_INVALIDNAME = -2147286788;

		// Token: 0x04000324 RID: 804
		internal const int STG_E_UNKNOWN = -2147286787;

		// Token: 0x04000325 RID: 805
		internal const int STG_E_UNIMPLEMENTEDFUNCTION = -2147286786;

		// Token: 0x04000326 RID: 806
		internal const int STG_E_INUSE = -2147286784;

		// Token: 0x04000327 RID: 807
		internal const int STG_E_NOTCURRENT = -2147286783;

		// Token: 0x04000328 RID: 808
		internal const int STG_E_REVERTED = -2147286782;

		// Token: 0x04000329 RID: 809
		internal const int STG_E_CANTSAVE = -2147286781;

		// Token: 0x0400032A RID: 810
		internal const int STG_E_OLDFORMAT = -2147286780;

		// Token: 0x0400032B RID: 811
		internal const int STG_E_OLDDLL = -2147286779;

		// Token: 0x0400032C RID: 812
		internal const int STG_E_SHAREREQUIRED = -2147286778;

		// Token: 0x0400032D RID: 813
		internal const int STG_E_NOTFILEBASEDSTORAGE = -2147286777;

		// Token: 0x0400032E RID: 814
		internal const int STG_E_EXTANTMARSHALLINGS = -2147286776;

		// Token: 0x0400032F RID: 815
		internal const int CLASS_E_NOTLICENSED = -2147221230;

		// Token: 0x04000330 RID: 816
		internal const int REGDB_E_CLASSNOTREG = -2147221164;

		// Token: 0x04000331 RID: 817
		internal const int MK_E_UNAVAILABLE = -2147221021;

		// Token: 0x04000332 RID: 818
		internal const int MK_E_INVALIDEXTENSION = -2147221018;

		// Token: 0x04000333 RID: 819
		internal const int MK_E_CANTOPENFILE = -2147221014;

		// Token: 0x04000334 RID: 820
		internal const int CO_E_CLASSSTRING = -2147221005;

		// Token: 0x04000335 RID: 821
		internal const int CO_E_APPNOTFOUND = -2147221003;

		// Token: 0x04000336 RID: 822
		internal const int CO_E_APPDIDNTREG = -2147220994;

		// Token: 0x04000337 RID: 823
		internal const int E_ACCESSDENIED = -2147024891;

		// Token: 0x04000338 RID: 824
		internal const int E_OUTOFMEMORY = -2147024882;

		// Token: 0x04000339 RID: 825
		internal const int E_INVALIDARG = -2147024809;

		// Token: 0x0400033A RID: 826
		internal const int CO_E_SERVER_EXEC_FAILURE = -2146959355;
	}
}
