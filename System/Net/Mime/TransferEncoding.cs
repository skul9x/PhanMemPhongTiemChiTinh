using System;

namespace System.Net.Mime
{
	/// <summary>Specifies the Content-Transfer-Encoding header information for an e-mail message attachment.</summary>
	// Token: 0x02000252 RID: 594
	public enum TransferEncoding
	{
		/// <summary>Encodes data that consists of printable characters in the US-ASCII character set. See RFC 2406 Section 6.7.</summary>
		// Token: 0x04001747 RID: 5959
		QuotedPrintable,
		/// <summary>Encodes stream-based data. See RFC 2406 Section 6.8.</summary>
		// Token: 0x04001748 RID: 5960
		Base64,
		/// <summary>Used for data that is not encoded. The data is in 7-bit US-ASCII characters with a total line length of no longer than 1000 characters. See RFC2406 Section 2.7.</summary>
		// Token: 0x04001749 RID: 5961
		SevenBit,
		// Token: 0x0400174A RID: 5962
		EightBit,
		/// <summary>Indicates that the transfer encoding is unknown.</summary>
		// Token: 0x0400174B RID: 5963
		Unknown = -1
	}
}
