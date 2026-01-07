using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x020000E0 RID: 224
	[TypeLibType(4304)]
	[Guid("00194002-D9C3-11D3-8D59-0050048384E3")]
	[ComImport]
	public interface ILicAgent
	{
		// Token: 0x06000763 RID: 1891
		[DispId(1)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint Initialize([In] uint dwBPC, [In] uint dwMode, [MarshalAs(UnmanagedType.BStr)] [In] string bstrLicSource);

		// Token: 0x06000764 RID: 1892
		[DispId(3)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetFirstName();

		// Token: 0x06000765 RID: 1893
		[DispId(4)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetFirstName([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000766 RID: 1894
		[DispId(5)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetLastName();

		// Token: 0x06000767 RID: 1895
		[DispId(6)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetLastName([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000768 RID: 1896
		[DispId(7)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetOrgName();

		// Token: 0x06000769 RID: 1897
		[DispId(8)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetOrgName([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x0600076A RID: 1898
		[DispId(9)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetEmail();

		// Token: 0x0600076B RID: 1899
		[DispId(10)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetEmail([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x0600076C RID: 1900
		[DispId(11)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetPhone();

		// Token: 0x0600076D RID: 1901
		[DispId(12)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetPhone([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x0600076E RID: 1902
		[DispId(13)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetAddress1();

		// Token: 0x0600076F RID: 1903
		[DispId(14)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAddress1([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000770 RID: 1904
		[DispId(15)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCity();

		// Token: 0x06000771 RID: 1905
		[DispId(16)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCity([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000772 RID: 1906
		[DispId(17)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetState();

		// Token: 0x06000773 RID: 1907
		[DispId(18)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetState([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000774 RID: 1908
		[DispId(19)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCountryCode();

		// Token: 0x06000775 RID: 1909
		[DispId(20)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCountryCode([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000776 RID: 1910
		[DispId(21)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCountryDesc();

		// Token: 0x06000777 RID: 1911
		[DispId(22)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCountryDesc([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000778 RID: 1912
		[DispId(23)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetZip();

		// Token: 0x06000779 RID: 1913
		[DispId(24)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetZip([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x0600077A RID: 1914
		[DispId(25)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint GetIsoLanguage();

		// Token: 0x0600077B RID: 1915
		[DispId(26)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetIsoLanguage([In] uint dwNewVal);

		// Token: 0x0600077C RID: 1916
		[DispId(32)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetMSUpdate();

		// Token: 0x0600077D RID: 1917
		[DispId(33)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetMSUpdate([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x0600077E RID: 1918
		[DispId(34)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetMSOffer();

		// Token: 0x0600077F RID: 1919
		[DispId(35)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetMSOffer([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000780 RID: 1920
		[DispId(36)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetOtherOffer();

		// Token: 0x06000781 RID: 1921
		[DispId(37)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetOtherOffer([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000782 RID: 1922
		[DispId(38)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetAddress2();

		// Token: 0x06000783 RID: 1923
		[DispId(39)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetAddress2([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000784 RID: 1924
		[DispId(40)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint CheckSystemClock();

		// Token: 0x06000785 RID: 1925
		[DispId(41)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		DateTime GetExistingExpiryDate();

		// Token: 0x06000786 RID: 1926
		[DispId(42)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		DateTime GetNewExpiryDate();

		// Token: 0x06000787 RID: 1927
		[DispId(43)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingFirstName();

		// Token: 0x06000788 RID: 1928
		[DispId(44)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingFirstName([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000789 RID: 1929
		[DispId(45)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingLastName();

		// Token: 0x0600078A RID: 1930
		[DispId(46)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingLastName([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x0600078B RID: 1931
		[DispId(47)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingPhone();

		// Token: 0x0600078C RID: 1932
		[DispId(48)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingPhone([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x0600078D RID: 1933
		[DispId(49)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingAddress1();

		// Token: 0x0600078E RID: 1934
		[DispId(50)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingAddress1([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x0600078F RID: 1935
		[DispId(51)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingAddress2();

		// Token: 0x06000790 RID: 1936
		[DispId(52)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingAddress2([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000791 RID: 1937
		[DispId(53)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingCity();

		// Token: 0x06000792 RID: 1938
		[DispId(54)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingCity([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000793 RID: 1939
		[DispId(55)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingState();

		// Token: 0x06000794 RID: 1940
		[DispId(56)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingState([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000795 RID: 1941
		[DispId(57)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingCountryCode();

		// Token: 0x06000796 RID: 1942
		[DispId(58)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingCountryCode([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000797 RID: 1943
		[DispId(59)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBillingZip();

		// Token: 0x06000798 RID: 1944
		[DispId(60)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetBillingZip([MarshalAs(UnmanagedType.BStr)] [In] string bstrNewVal);

		// Token: 0x06000799 RID: 1945
		[DispId(61)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint SaveBillingInfo([In] int bSave);

		// Token: 0x0600079A RID: 1946
		[DispId(64)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int IsCCRenewalCountry([MarshalAs(UnmanagedType.BStr)] [In] string bstrCountryCode);

		// Token: 0x0600079B RID: 1947
		[DispId(65)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetVATLabel([MarshalAs(UnmanagedType.BStr)] [In] string bstrCountryCode);

		// Token: 0x0600079C RID: 1948
		[DispId(66)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		DateTime GetCCRenewalExpiryDate();

		// Token: 0x0600079D RID: 1949
		[DispId(67)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetVATNumber([MarshalAs(UnmanagedType.BStr)] [In] string bstrVATNumber);

		// Token: 0x0600079E RID: 1950
		[DispId(68)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCreditCardType([MarshalAs(UnmanagedType.BStr)] [In] string bstrCCCode);

		// Token: 0x0600079F RID: 1951
		[DispId(69)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCreditCardNumber([MarshalAs(UnmanagedType.BStr)] [In] string bstrCCNumber);

		// Token: 0x060007A0 RID: 1952
		[DispId(70)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCreditCardExpiryYear([In] uint dwCCYear);

		// Token: 0x060007A1 RID: 1953
		[DispId(71)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCreditCardExpiryMonth([In] uint dwCCMonth);

		// Token: 0x060007A2 RID: 1954
		[DispId(72)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint GetCreditCardCount();

		// Token: 0x060007A3 RID: 1955
		[DispId(73)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCreditCardCode([In] uint dwIndex);

		// Token: 0x060007A4 RID: 1956
		[DispId(74)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCreditCardName([In] uint dwIndex);

		// Token: 0x060007A5 RID: 1957
		[DispId(75)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetVATNumber();

		// Token: 0x060007A6 RID: 1958
		[DispId(76)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCreditCardType();

		// Token: 0x060007A7 RID: 1959
		[DispId(77)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCreditCardNumber();

		// Token: 0x060007A8 RID: 1960
		[DispId(78)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint GetCreditCardExpiryYear();

		// Token: 0x060007A9 RID: 1961
		[DispId(79)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint GetCreditCardExpiryMonth();

		// Token: 0x060007AA RID: 1962
		[DispId(80)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int GetDisconnectOption();

		// Token: 0x060007AB RID: 1963
		[DispId(81)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetDisconnectOption([In] int bNewVal);

		// Token: 0x060007AC RID: 1964
		[DispId(82)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessHandshakeRequest([In] int bReviseCustInfo);

		// Token: 0x060007AD RID: 1965
		[DispId(83)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessNewLicenseRequest();

		// Token: 0x060007AE RID: 1966
		[DispId(84)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessReissueLicenseRequest();

		// Token: 0x060007AF RID: 1967
		[DispId(85)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessRetailRenewalLicenseRequest();

		// Token: 0x060007B0 RID: 1968
		[DispId(86)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessReviseCustInfoRequest();

		// Token: 0x060007B1 RID: 1969
		[DispId(87)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessCCRenewalPriceRequest();

		// Token: 0x060007B2 RID: 1970
		[DispId(88)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessCCRenewalLicenseRequest();

		// Token: 0x060007B3 RID: 1971
		[DispId(90)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint GetAsyncProcessReturnCode();

		// Token: 0x060007B4 RID: 1972
		[DispId(91)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int IsUpgradeAvailable();

		// Token: 0x060007B5 RID: 1973
		[DispId(92)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void WantUpgrade([In] int bWantUpgrade);

		// Token: 0x060007B6 RID: 1974
		[DispId(93)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void AsyncProcessDroppedLicenseRequest();

		// Token: 0x060007B7 RID: 1975
		[DispId(94)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GenerateInstallationId();

		// Token: 0x060007B8 RID: 1976
		[DispId(95)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint DepositConfirmationId([MarshalAs(UnmanagedType.BStr)] [In] string bstrVal);

		// Token: 0x060007B9 RID: 1977
		[DispId(96)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		int VerifyCheckDigits([MarshalAs(UnmanagedType.BStr)] [In] string bstrCIDIID);

		// Token: 0x060007BA RID: 1978
		[DispId(97)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		DateTime GetCurrentExpiryDate();

		// Token: 0x060007BB RID: 1979
		[DispId(98)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void CancelAsyncProcessRequest([In] int bIsLicenseRequest);

		// Token: 0x060007BC RID: 1980
		[DispId(100)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetCurrencyDescription([In] uint dwCurrencyIndex);

		// Token: 0x060007BD RID: 1981
		[DispId(101)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint GetPriceItemCount();

		// Token: 0x060007BE RID: 1982
		[DispId(102)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetPriceItemLabel([In] uint dwIndex);

		// Token: 0x060007BF RID: 1983
		[DispId(103)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetPriceItemValue([In] uint dwCurrencyIndex, [In] uint dwIndex);

		// Token: 0x060007C0 RID: 1984
		[DispId(104)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetInvoiceText();

		// Token: 0x060007C1 RID: 1985
		[DispId(105)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetBackendErrorMsg();

		// Token: 0x060007C2 RID: 1986
		[DispId(106)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint GetCurrencyOption();

		// Token: 0x060007C3 RID: 1987
		[DispId(107)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		void SetCurrencyOption([In] uint dwCurrencyOption);

		// Token: 0x060007C4 RID: 1988
		[DispId(108)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		[return: MarshalAs(UnmanagedType.BStr)]
		string GetEndOfLifeHtmlText();

		// Token: 0x060007C5 RID: 1989
		[DispId(109)]
		[MethodImpl(MethodImplOptions.InternalCall)]
		uint DisplaySSLCert();
	}
}
